using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Security.Principal;
using LibreHardwareMonitor.Hardware;

namespace NexThermal;

internal sealed record Reading(string Id, string Name, string Kind, double Value);
internal sealed record Snapshot(Reading[] Sensors, string[] Diagnostics);
internal static class Program
{
    static bool OtherControllerActive()
    {
        foreach (var name in new[] {"FanControl", "HWiNFO64", "HWiNFO32", "LibreHardwareMonitor", "OpenHardwareMonitor"})
        {
            var processes = Process.GetProcessesByName(name);
            try { if (processes.Length != 0) return true; }
            finally { foreach (var p in processes) p.Dispose(); }
        }
        return false;
    }

    static void Collect(IHardware hw, List<Reading> rows, List<string> notes, int depth)
    {
        if (depth > 8) return;
        try { hw.Update(); }
        catch (Exception ex) { notes.Add(hw.Name + ": " + ex.GetType().Name + ": " + ex.Message); return; }
        int count = 0;
        foreach (var sensor in hw.Sensors)
        {
            if (sensor.SensorType != SensorType.Temperature && sensor.SensorType != SensorType.Fan && sensor.SensorType != SensorType.Control) continue;
            if (sensor.Value is not float v || !float.IsFinite(v)) continue;
            if (sensor.SensorType == SensorType.Temperature && (v <= 0 || v > 160)) continue;
            if (sensor.SensorType == SensorType.Fan && (v < 0 || v > 50000)) continue;
            if (sensor.SensorType == SensorType.Control && (v < 0 || v > 100)) continue;
            rows.Add(new Reading(sensor.Identifier.ToString(), sensor.Name, sensor.SensorType.ToString(), v)); count++;
        }
        notes.Add(hw.HardwareType + " / " + hw.Name + ": " + count + " valid direct sensors");
        foreach (var child in hw.SubHardware) Collect(child, rows, notes, depth + 1);
    }

    static int Main(string[] args)
    {
        if (args.Contains("--self-test"))
        {
            FanPilot.SelfTest();
            FanBatch.SelfTest();
            var fixture = new Snapshot(new[] { new Reading("/cpu/0/temperature/0","CPU Package","Temperature",56.4) },new[] {"fixture"});
            var decoded = JsonSerializer.Deserialize<Snapshot>(JsonSerializer.Serialize(fixture));
            if (decoded?.Sensors.Length != 1 || decoded.Sensors[0].Value != 56.4) return 1;
            // Resolve the actual library and its runtime, without opening hardware on CI.
            var computer = new Computer();
            if (typeof(Computer).Assembly.GetName().Version?.Major != 0) return 2;
            Console.WriteLine("NEX thermal protocol and library load passed.");
            return 0;
        }
        Computer? current = null;
        var pilot = new FanBatch();
        bool pilotEnabled = args.Contains("--case-fan-pilot");
        bool boardEnabled = false;
        try
        {
            string? line;
            while ((line = Console.ReadLine()) != null)
            {
                if (line == "quit") break;
                if (line != "read" && !(pilotEnabled && line.StartsWith("read ", StringComparison.Ordinal) && line.Length <= 16389)) continue;
                string? command = line.Length > 5 ? line.Substring(5) : null;
                var rows = new List<Reading>();
                var notes = new List<string> { ".NET " + Environment.Version + " / LHM " + typeof(Computer).Assembly.GetName().Version };
                try
                {
                    using var identity = WindowsIdentity.GetCurrent();
                    bool admin = new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
                    notes.Add("Sensor reader administrator: " + admin);
                    bool allowBoard = admin && !OtherControllerActive();
                    if (current == null || boardEnabled != allowBoard)
                    {
                        if (current != null) { pilot.Release(notes); current.Close(); current = null; }
                        boardEnabled = allowBoard;
                        current = new Computer { IsCpuEnabled = true, IsGpuEnabled = true, IsStorageEnabled = true, IsMotherboardEnabled = boardEnabled };
                        current.Open();
                    }
                    notes.Add(boardEnabled ? "Motherboard monitoring enabled" : "Motherboard monitoring skipped: administrator access required or another monitoring/controller app is active");
                    foreach (var hw in current.Hardware) Collect(hw, rows, notes, 0);
                    if (pilotEnabled) { notes.Add("Fan pilot protocol: 2"); notes.Add("Fan range protocol: 1"); pilot.Apply(command, current, rows, notes, admin && boardEnabled); }
                }
                catch (Exception ex)
                {
                    notes.Add("Provider error: " + ex.GetType().Name + ": " + ex.Message);
                    pilot.Release(notes);
                    try { current?.Close(); } catch { }
                    current = null;
                }
                Console.WriteLine(JsonSerializer.Serialize(new Snapshot(rows.ToArray(),notes.ToArray())));
                Console.Out.Flush();
            }
            return 0;
        }
        finally { pilot.Release(new List<string>()); try { current?.Close(); } catch { } }
    }
}
