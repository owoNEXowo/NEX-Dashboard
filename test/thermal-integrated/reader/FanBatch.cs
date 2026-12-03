using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using LibreHardwareMonitor.Hardware;

namespace NexThermal;

// Only the existing NCT6687D-R case-fan pilot is permitted. Never touch GPU, CPU or pumps.
internal sealed class FanBatch
{
    private readonly Dictionary<string,FanPilot> active = new(StringComparer.Ordinal);
    private bool faulted;
    internal void Release(List<string> notes)
    {
        foreach(var pilot in active.Values) pilot.Release(notes);
        if(notes.Any(n=>n.StartsWith("Fan pilot: restore failed",StringComparison.Ordinal))) faulted=true;
        if(!faulted) active.Clear();
    }

    private static JsonElement[] Parse(string json,long now)
    {
        using var doc=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=8});
        var root=doc.RootElement;
        if(!FanPilot.ValidLease(root.GetProperty("UtcTicks").GetInt64(),now)) throw new ArgumentException("Batch lease expired");
        var entries=root.GetProperty("Requests").EnumerateArray().Select(e=>e.Clone()).ToArray();
        if(entries.Length>6) throw new ArgumentException("Too many case-fan channels");
        var seen=new HashSet<string>(StringComparer.Ordinal);
        foreach(var e in entries)
        {
            string d=e.GetProperty("Duty").GetString()??"", r=e.GetProperty("Rpm").GetString()??"";
            if(!FanPilot.IsCasePair(d,r)||!seen.Add(d)) throw new ArgumentException("Unsupported or duplicate case-fan pair");
            if(e.GetProperty("UtcTicks").GetInt64()!=root.GetProperty("UtcTicks").GetInt64()) throw new ArgumentException("Mismatched batch lease");
            var mode=e.GetProperty("Mode").GetString();
            if(mode=="Fixed"){double v=e.GetProperty("Percent").GetDouble();if(!double.IsFinite(v)||v<0||v>100)throw new ArgumentException("Invalid fixed speed");}
            else if(mode=="Curve"){var p=e.GetProperty("Points").EnumerateArray().ToArray(); FanPilot.Curve(p.Select(v=>v.GetProperty("X").GetDouble()).ToArray(),p.Select(v=>v.GetProperty("Y").GetDouble()).ToArray(),50);}
            else throw new ArgumentException("Invalid case-fan mode");
        }
        return entries;
    }
    internal void Apply(string? json, Computer computer, List<Reading> rows,List<string> notes,bool allowed)
    {
        if(string.IsNullOrEmpty(json)){Release(notes);return;}
        try
        {
            if(faulted||!allowed)throw new ArgumentException("Motherboard unavailable or controller fault; hardware conflict latch requires worker restart");
            var advisory=FanPilot.RunningNames(FanPilot.AdvisoryControllerNames);
            if(advisory.Length>0)notes.Add("Case fan advisory (separate device utilities): "+string.Join("; ",advisory));
            var competing=FanPilot.CompetingController();
            if(competing!=null){Release(notes);notes.Add("Fan pilot: blocked; competing motherboard controller: "+competing);return;}
            var entries=Parse(json,DateTime.UtcNow.Ticks);
            var ids=entries.Select(e=>e.GetProperty("Duty").GetString()!).ToHashSet(StringComparer.Ordinal);
            // Returning a channel to Auto must restore firmware before any remaining writes.
            foreach(var id in active.Keys.Where(id=>!ids.Contains(id)).ToArray())
            {
                var restore=new List<string>();active[id].Release(restore);notes.AddRange(restore);
                if(restore.Any(n=>n.StartsWith("Fan pilot: restore failed",StringComparison.Ordinal))){faulted=true;throw new InvalidOperationException("Firmware restore failed");}
                active.Remove(id);
            }
            // Validate current RPM and sensor identity for every member before starting writes.
            foreach(var e in entries)
            {
                var d=rows.SingleOrDefault(r=>r.Id==e.GetProperty("Duty").GetString()&&r.Kind=="Control");
                var f=rows.SingleOrDefault(r=>r.Id==e.GetProperty("Rpm").GetString()&&r.Kind=="Fan");
                if(d==null||f==null||!FanPilot.ValidRpm(f.Value,active.TryGetValue(d.Id,out var prior)&&prior.ExpectedLowRpm(d.Id))||d.Name!=f.Name||!System.Text.RegularExpressions.Regex.IsMatch(f.Name,@"^System Fan #[1-6]$"))throw new ArgumentException("Missing RPM or mismatched case-fan identity");
                if(e.GetProperty("Mode").GetString()=="Curve"&&!rows.Any(r=>r.Kind=="Temperature"&&r.Id==e.GetProperty("Source").GetString()))throw new ArgumentException("Missing curve temperature");
            }
            // The last spinning case fan must never be stopped by this experimental controller.
            var targets=entries.ToDictionary(e=>e.GetProperty("Duty").GetString()!,e=>FanPilot.RequestedTarget(e,rows),StringComparer.Ordinal);
            foreach(var e in entries)
            {
                var id=e.GetProperty("Duty").GetString()!;
                bool otherAirflow=rows.Any(f=>f.Kind=="Fan" && f.Value>=100 && f.Id!=e.GetProperty("Rpm").GetString() && FanPilot.IsCasePair(f.Id.Replace("/fan/","/control/"),f.Id) && (!targets.TryGetValue(f.Id.Replace("/fan/","/control/"),out var requested)||requested>=35));
                if(!active.TryGetValue(id,out var pilot)){pilot=new FanPilot();active.Add(id,pilot);}
                var response=new List<string>();
                pilot.Apply(e.GetRawText(),computer,rows,response,allowed,otherAirflow);
                notes.AddRange(response);
                if(response.Any(n=>n.Contains("PWM readback disagrees")||n.StartsWith("Fan pilot: restore failed",StringComparison.Ordinal)))faulted=true;
                if(!response.Any(n=>n.StartsWith("Fan pilot: requested",StringComparison.Ordinal))||response.Any(n=>n.StartsWith("Fan pilot: restore failed",StringComparison.Ordinal)))
                    throw new InvalidOperationException("Batch member refused; restoring all case fans");
            }
            notes.Add("Fan batch: acknowledged "+entries.Length+" case channels; verify measured RPM/PWM");
        }
        catch(Exception ex){Release(notes);notes.Add("Fan pilot: rejected; batch: "+ex.Message);}
    }
    internal static void SelfTest()
    {
        long n=DateTime.UtcNow.Ticks;
        string row(string id)=>JsonSerializer.Serialize(new{UtcTicks=n,Duty="/lpc/nct6687dr/0/control/"+id,Rpm="/lpc/nct6687dr/0/fan/"+id,Mode="Fixed",Percent=100});
        string req(params string[] rows)=>"{\"UtcTicks\":"+n+",\"Requests\":["+string.Join(",",rows)+"]}";
        if(Parse(req(row("10"),row("15")),n).Length!=2)throw new Exception("Batch two channels");
        foreach(var bad in new[]{req(row("10"),row("10")),req(row("1")),req(row("0"))})
        {bool rejected=false;try{Parse(bad,n);}catch(ArgumentException){rejected=true;}if(!rejected)throw new Exception("Batch invalid channel accepted");}
        bool expired=false;try{Parse(req(row("10")),n+TimeSpan.FromSeconds(11).Ticks);}catch(ArgumentException){expired=true;}if(!expired)throw new Exception("Batch expired");
    }
}
