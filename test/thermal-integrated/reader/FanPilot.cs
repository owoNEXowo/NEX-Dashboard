using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using LibreHardwareMonitor.Hardware;
namespace NexThermal;

// Deliberately narrow pilot: only positively identified NCT6687D-R case-fan headers.
// This does not control pumps, CPU fans, GPU fans, or unknown hardware.
internal sealed class FanPilot
{
    private IControl? active;
    private string activeId = "";
    private int restartGrace;
    private bool Faulted;
    private float lastCommand = float.NaN;
    private int mismatchSamples;
    private int stopSamples;
    internal static bool IsCasePair(string duty, string rpm) =>
        Regex.IsMatch(duty, @"^/lpc/nct6687dr/[0-9]+/control/1[0-5]$") && rpm == duty.Replace("/control/", "/fan/");
    internal static bool ValidLease(long ticks, long now) => ticks > 0 && ticks <= now && now - ticks <= TimeSpan.FromSeconds(10).Ticks;
    internal static double Curve(double[] x, double[] y, double t)
    {
        if (x.Length != y.Length || x.Length < 2 || x.Length > 30 || !double.IsFinite(t)) throw new ArgumentException("Invalid curve");
        for (int i=0;i<x.Length;i++) if (!double.IsFinite(x[i]) || !double.IsFinite(y[i]) || x[i]<0 || x[i]>110 || y[i]<0 || y[i]>100 || (i>0 && x[i]<=x[i-1])) throw new ArgumentException("Invalid curve point");
        if (t<=x[0]) return y[0];
        for(int i=1;i<x.Length;i++) if(t<=x[i]) return y[i-1]+(y[i]-y[i-1])*(t-x[i-1])/(x[i]-x[i-1]);
        return y[^1];
    }
    internal static double Guard(double target, double cpu, double gpu, double board, double vrm, bool otherAirflow)
    {
        if (!double.IsFinite(target) || target<0 || target>100 || !double.IsFinite(cpu) || cpu<=0 || !double.IsFinite(gpu) || gpu<=0) throw new ArgumentException("Invalid safety input");
        if(cpu>=85 || gpu>=80 || board>=55 || vrm>=85)return 100;
        // Missing board telemetry, or rising temperatures, retain the previous conservative floor.
        if(!double.IsFinite(board) || board<=0 || !double.IsFinite(vrm) || vrm<=0 || cpu>=75 || gpu>=70 || board>=48 || vrm>=75)return Math.Max(70,target);
        // Fan Stop is conditional, never stop the last confirmed source of case airflow.
        if(!otherAirflow && target<35)return 35;
        if(target==0 && (cpu>=65 || gpu>=55 || board>=45 || vrm>=65))return 35;
        return target;
    }
    internal bool ExpectedLowRpm(string duty) => activeId==duty && (lastCommand==0 || restartGrace>0);
    internal static bool ValidRpm(double rpm,bool expectedLow) => double.IsFinite(rpm) && rpm>=0 && (rpm>=100 || expectedLow);
    internal static double RequestedTarget(JsonElement req,List<Reading> rows)
    {
        string mode=req.GetProperty("Mode").GetString()??"";
        if(mode=="Fixed")return req.GetProperty("Percent").GetDouble();
        if(mode!="Curve")throw new ArgumentException("Invalid mode");
        var source=req.GetProperty("Source").GetString();var temp=rows.SingleOrDefault(r=>r.Id==source && r.Kind=="Temperature");if(temp==null)throw new ArgumentException("Temperature source missing");
        var points=req.GetProperty("Points").EnumerateArray().ToArray();return Curve(points.Select(p=>p.GetProperty("X").GetDouble()).ToArray(),points.Select(p=>p.GetProperty("Y").GetDouble()).ToArray(),temp.Value);
    }
    internal static readonly string[] BoardControllerNames = new[]{"FanControl","HWiNFO64","HWiNFO32","LibreHardwareMonitor","OpenHardwareMonitor","SpeedFan","ArgusMonitor","ArmouryCrate"};
    // Afterburner controls GPU fans, which this case-only pilot never writes.
    internal static bool CoolingFeatureName(string name)
    {
        string normalized = Regex.Replace(name, "[^a-zA-Z0-9]", "").ToLowerInvariant();
        return new[]{"userscenario","coolingwizard","aicooling","smartfan","fancontrol","gamingmode","frozenaire","frozenaicom","frozai","frozraicooling","frozra","frozr","silentmode","superbattery"}.Any(normalized.Contains);
    }
    // A generic MSI SDK host is not proof of an active cooling feature. Only
    // consider its installation RGB-only when we can inspect the SDK directory,
    // find Mystic Light, and see no known cooling feature or loaded module.
    internal static string? MsiCoolingConflict()
    {
        var servers = Process.GetProcessesByName("MSI.CentralServer");
        try
        {
            foreach(var p in servers)
            {
                try
                {
                    string? root = Path.GetDirectoryName(p.MainModule?.FileName);
                    if(string.IsNullOrEmpty(root)) return "MSI.CentralServer (SDK path unknown)";
                    var names = Directory.EnumerateFileSystemEntries(root).Select(Path.GetFileName).Where(n=>n!=null).Select(n=>n!).ToArray();
                    var match=names.FirstOrDefault(CoolingFeatureName);
                    if(match!=null)return "MSI.CentralServer (cooling feature: "+match+")";
                    if(!names.Any(n=>Regex.Replace(n,"[^a-zA-Z0-9]","").Contains("MysticLight",StringComparison.OrdinalIgnoreCase)))return "MSI.CentralServer (RGB-only installation not confirmed)";
                    foreach(ProcessModule m in p.Modules)
                    {
                        if(CoolingFeatureName(m.ModuleName))return "MSI.CentralServer (loaded cooling module: "+m.ModuleName+")";
                    }
                }
                catch(Exception){return "MSI.CentralServer (cannot inspect SDK)";}
            }
            return null;
        }
        finally{foreach(var p in servers)p.Dispose();}
    }
    // USB-device utilities and GPU utilities are advisory for this SuperIO-only pilot.
    internal static readonly string[] AdvisoryControllerNames = new[]{"NZXT CAM","iCUE","MSIAfterburner"};
    internal static string[] RunningNames(IEnumerable<string> names)
    {
        var running=new List<string>();
        foreach(var name in names)
        {
            var p=Process.GetProcessesByName(name);
            try {if(p.Length>0)running.Add(name);} finally{foreach(var item in p)item.Dispose();}
        }
        return running.ToArray();
    }
    internal static string? CompetingController()
    {
        var conflicts=RunningNames(BoardControllerNames).ToList();
        var msi=MsiCoolingConflict();
        if(msi!=null)conflicts.Add(msi);
        return conflicts.Count==0?null:string.Join("; ",conflicts);
    }
    private static IEnumerable<ISensor> Sensors(IHardware hardware)
    {
        foreach(var s in hardware.Sensors) yield return s;
        foreach(var h in hardware.SubHardware) foreach(var s in Sensors(h)) yield return s;
    }
    internal void Release(List<string> notes)
    {
        if(active==null)return;
        try{active.SetDefault();notes.Add("Fan pilot: firmware restored for "+activeId);active=null;activeId="";lastCommand=float.NaN;mismatchSamples=0;restartGrace=0;stopSamples=0;}
        catch(Exception ex){Faulted=true;notes.Add("Fan pilot: restore failed: "+ex.GetType().Name);}
    }
    internal void Apply(string? json, Computer computer, List<Reading> rows, List<string> notes, bool allowed, bool otherAirflow)
    {
        if(string.IsNullOrEmpty(json)){Release(notes);return;}
        if(!allowed || Faulted){Release(notes);notes.Add("Fan pilot: blocked; motherboard unavailable or controller fault");return;}
        var competing=CompetingController();
        if(competing!=null){Release(notes);notes.Add("Fan pilot: blocked; competing motherboard controller: "+competing);return;}
        try
        {
            using var doc=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=8});var req=doc.RootElement;
            if(!ValidLease(req.GetProperty("UtcTicks").GetInt64(),DateTime.UtcNow.Ticks)){Release(notes);notes.Add("Fan pilot: rejected; request expired");return;}
            string duty=req.GetProperty("Duty").GetString()??"",rpm=req.GetProperty("Rpm").GetString()??"";
            if(!IsCasePair(duty,rpm))throw new ArgumentException("Unsupported fan pair");
            var d=rows.SingleOrDefault(r=>r.Id==duty && r.Kind=="Control");var f=rows.SingleOrDefault(r=>r.Id==rpm && r.Kind=="Fan");
            if(d==null || f==null || !ValidRpm(f.Value,ExpectedLowRpm(duty)) || d.Name!=f.Name || !Regex.IsMatch(f.Name,@"^System Fan #[1-6]$"))throw new ArgumentException("Fan RPM or identity not confirmed");
            var cpu=rows.Where(r=>r.Kind=="Temperature" && Regex.IsMatch(r.Id,@"^/(amdcpu|intelcpu)/") && Regex.IsMatch(r.Name,"Tctl|Package",RegexOptions.IgnoreCase)).Select(r=>r.Value).DefaultIfEmpty(double.NaN).Max();
            var gpu=rows.Where(r=>r.Kind=="Temperature" && r.Id.StartsWith("/gpu-nvidia/") && r.Name=="GPU Core").Select(r=>r.Value).DefaultIfEmpty(double.NaN).Max();
            double target=RequestedTarget(req,rows);
            string boardPrefix=duty.Substring(0,duty.LastIndexOf("/control/",StringComparison.Ordinal));
            var board=rows.Where(r=>r.Kind=="Temperature" && r.Id.StartsWith(boardPrefix+"/temperature/",StringComparison.Ordinal) && r.Name=="System").Select(r=>r.Value).DefaultIfEmpty(double.NaN).Max();
            var vrm=rows.Where(r=>r.Kind=="Temperature" && r.Id.StartsWith(boardPrefix+"/temperature/",StringComparison.Ordinal) && r.Name=="VRM MOS").Select(r=>r.Value).DefaultIfEmpty(double.NaN).Max();
            var control=computer.Hardware.SelectMany(Sensors).SingleOrDefault(s=>s.Identifier.ToString()==duty && s.SensorType==SensorType.Control)?.Control;
            if(control==null)throw new ArgumentException("No writable controller");
            if(activeId!=duty){Release(notes);if(active!=null)throw new InvalidOperationException("Previous controller was not restored");}
            var guarded=(float)Guard(target,cpu,gpu,board,vrm,otherAirflow);
            if(guarded==0 && control.MinSoftwareValue>0)throw new ArgumentException("Fan Stop not supported by this controller");
            var safe=Math.Max(control.MinSoftwareValue,guarded);
            if(lastCommand==0 && safe>0)restartGrace=2;
            else if(safe>0 && f.Value<100 && restartGrace>0)restartGrace--;
            else if(f.Value>=100)restartGrace=0;
            if(safe>0 && f.Value<100 && restartGrace==0)throw new InvalidOperationException("Fan did not restart or stalled; restoring firmware");
            // Do not repeatedly fight a controller that overwrites our setting.
            if(activeId==duty && float.IsFinite(lastCommand))
            {
                if(Math.Abs(d.Value-lastCommand)>8) mismatchSamples++; else mismatchSamples=0;
                if(mismatchSamples>=2){Faulted=true;throw new InvalidOperationException($"PWM readback disagrees; {duty}: requested {lastCommand:F0}%, measured {d.Value:F0}%, {f.Value:F0} RPM; possible external controller");}
                // PWM zero alone does not establish that the rotor actually stopped.
                if(lastCommand==0 && safe==0 && d.Value<=1 && f.Value>0)stopSamples++;else stopSamples=0;
                if(stopSamples>=4)throw new InvalidOperationException($"Fan Stop not confirmed: {duty} still reports {f.Value:F0} RPM at zero PWM; restoring firmware");
            }
            if(safe<control.MinSoftwareValue || safe>control.MaxSoftwareValue)throw new ArgumentException("Controller range mismatch");
            active=control;activeId=duty; // retain handle even when SetSoftware throws, so restore can be attempted
            if(control.ControlMode!=ControlMode.Software || Math.Abs(control.SoftwareValue-safe)>=1)control.SetSoftware(safe);
            lastCommand=safe;
            if(safe==0 && (d.Value>1 || f.Value>0))notes.Add("Fan stop: awaiting measured zero PWM/RPM | "+duty);
            notes.Add($"Fan pilot: requested {target:F0}% / commanded {safe:F0}% / measured {d.Value:F0}% / {f.Value:F0} RPM | {duty}");
        }catch(Exception ex){Release(notes);notes.Add("Fan pilot: rejected; "+ex.GetType().Name+": "+ex.Message);}
    }
    internal static void SelfTest()
    {
        if(CoolingFeatureName("Mystic Light") || !CoolingFeatureName("User Scenario") || !CoolingFeatureName("API_Cooling Wizard.dll") || !CoolingFeatureName("AI Cooling"))throw new Exception("MSI feature classification");
        if(AdvisoryControllerNames.Any(BoardControllerNames.Contains) || !AdvisoryControllerNames.Contains("NZXT CAM") || BoardControllerNames.Contains("MSI.CentralServer") || !BoardControllerNames.Contains("FanControl"))throw new Exception("Controller scope regression");
        if(!IsCasePair("/lpc/nct6687dr/0/control/15","/lpc/nct6687dr/0/fan/15") || IsCasePair("/lpc/nct6687dr/0/control/1","/lpc/nct6687dr/0/fan/1") || IsCasePair("/lpc/nct6687dr/0/control/15","/lpc/nct6687dr/0/fan/14"))throw new Exception("Fan pair test");
        long n=DateTime.UtcNow.Ticks;if(!ValidLease(n,n)||ValidLease(n-TimeSpan.FromSeconds(11).Ticks,n)||ValidLease(n+1,n))throw new Exception("Lease test");
        if(Curve(new[]{0d,100d},new[]{0d,100d},50)!=50 || Guard(15,50,40,35,45,true)!=15 || Guard(0,50,40,35,45,true)!=0 || Guard(0,50,40,35,45,false)!=35 || Guard(0,66,40,35,45,true)!=35 || Guard(10,76,40,35,45,true)!=70 || Guard(0,90,40,35,45,true)!=100 || Guard(0,50,40,double.NaN,45,true)!=70)throw new Exception("Guard test");
        if(ValidRpm(0,false)||!ValidRpm(0,true)||!ValidRpm(200,false)||ValidRpm(double.NaN,true))throw new Exception("RPM validation test");
        bool invalid=false;try{Curve(new[]{50d,40d},new[]{50d,80d},45);}catch(ArgumentException){invalid=true;}if(!invalid)throw new Exception("Invalid curve accepted");
    }
}
