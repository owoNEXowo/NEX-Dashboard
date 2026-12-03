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
    private string faultReason="";
    private string reservedAirflowId="";
    internal void Release(List<string> notes)
    {
        foreach(var pilot in active.Values) pilot.Release(notes);
        var failed=notes.FirstOrDefault(n=>n.StartsWith("Fan pilot: restore failed",StringComparison.Ordinal));
        if(failed!=null){faulted=true;if(faultReason.Length==0)faultReason=failed;}
        if(!faulted) active.Clear();
        reservedAirflowId="";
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
            if(faulted)throw new ArgumentException("Hardware conflict latch; repair/restart required. Original fault: "+faultReason);
            if(!allowed)throw new ArgumentException("Motherboard unavailable; no writes permitted");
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
                if(restore.Any(n=>n.StartsWith("Fan pilot: restore failed",StringComparison.Ordinal))){faulted=true;faultReason=string.Join("; ",restore);throw new InvalidOperationException("Firmware restore failed");}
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
            var spinning=rows.Where(f=>f.Kind=="Fan" && f.Value>=100 && FanPilot.IsCasePair(f.Id.Replace("/fan/","/control/"),f.Id)).Select(f=>f.Id.Replace("/fan/","/control/")).Where(id=>rows.Any(d=>d.Id==id && d.Kind=="Control")).ToArray();
            reservedAirflowId=ReserveAirflow(targets,spinning,reservedAirflowId);
            if(reservedAirflowId.Length>0)notes.Add("Fan batch: minimum airflow reserved on "+reservedAirflowId);
            foreach(var e in entries.OrderBy(e=>e.GetProperty("Duty").GetString()==reservedAirflowId?0:1))
            {
                var id=e.GetProperty("Duty").GetString()!;
                // Only count an already spinning channel that will remain spinning.
                // A reserved channel must have verified PWM before other channels can stop.
                bool otherAirflow=spinning.Any(other=>other!=id &&
                    (!targets.TryGetValue(other,out var requested)||requested>=35||
                     (other==reservedAirflowId && rows.Any(d=>d.Id==other && d.Kind=="Control" && d.Value>=34))));
                if(!active.TryGetValue(id,out var pilot)){pilot=new FanPilot();active.Add(id,pilot);}
                var response=new List<string>();
                pilot.Apply(e.GetRawText(),computer,rows,response,allowed,otherAirflow);
                notes.AddRange(response);
                var failure=response.FirstOrDefault(n=>n.Contains("PWM readback disagrees")||n.StartsWith("Fan pilot: restore failed",StringComparison.Ordinal));
                if(failure!=null){faulted=true;if(faultReason.Length==0)faultReason=failure;}
                if(!response.Any(n=>n.StartsWith("Fan pilot: requested",StringComparison.Ordinal))||response.Any(n=>n.StartsWith("Fan pilot: restore failed",StringComparison.Ordinal)))
                    throw new InvalidOperationException("Batch member refused; "+string.Join("; ",response)+"; restoring all case fans");
            }
            notes.Add("Fan batch: acknowledged "+entries.Length+" case channels; verify measured RPM/PWM");
        }
        catch(Exception ex){Release(notes);notes.Add("Fan pilot: rejected; batch: "+ex.Message);}
    }
    internal static string ReserveAirflow(Dictionary<string,double> targets,string[] spinning,string previous)
    {
        if(spinning.Any(id=>!targets.TryGetValue(id,out var target)||target>=35))return "";
        if(spinning.Contains(previous)&&targets.ContainsKey(previous))return previous;
        return spinning.Where(targets.ContainsKey).OrderBy(id=>id,StringComparer.Ordinal).FirstOrDefault()??"";
    }
    internal static void SelfTest()
    {
        var targets=new Dictionary<string,double>{{"a",0},{"b",0}};
        if(ReserveAirflow(targets,new[]{"a","b"},"")!="a" || ReserveAirflow(targets,new[]{"a","b"},"b")!="b" || ReserveAirflow(targets,new[]{"a","c"},"")!="" || ReserveAirflow(targets,Array.Empty<string>(),"")!="")throw new Exception("Airflow reservation");
        targets["b"]=50;if(ReserveAirflow(targets,new[]{"a","b"},"a")!="")throw new Exception("Unneeded airflow reservation");
        long n=DateTime.UtcNow.Ticks;
        string row(string id)=>JsonSerializer.Serialize(new{UtcTicks=n,Duty="/lpc/nct6687dr/0/control/"+id,Rpm="/lpc/nct6687dr/0/fan/"+id,Mode="Fixed",Percent=100});
        string req(params string[] rows)=>"{\"UtcTicks\":"+n+",\"Requests\":["+string.Join(",",rows)+"]}";
        if(Parse(req(row("10"),row("15")),n).Length!=2)throw new Exception("Batch two channels");
        foreach(var bad in new[]{req(row("10"),row("10")),req(row("1")),req(row("0"))})
        {bool rejected=false;try{Parse(bad,n);}catch(ArgumentException){rejected=true;}if(!rejected)throw new Exception("Batch invalid channel accepted");}
        bool expired=false;try{Parse(req(row("10")),n+TimeSpan.FromSeconds(11).Ticks);}catch(ArgumentException){expired=true;}if(!expired)throw new Exception("Batch expired");
    }
}
