using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Web.Script.Serialization;
using System.Windows.Forms;
namespace NexThermal {
public class Sensor { public string Id,Name,Kind; public double Value; }
public class PointData { public double X{get;set;} public double Y{get;set;} public PointData(){} public PointData(double x,double y){X=x;Y=y;} }
public class Curve {
 public string Name{get;set;} public string Source{get;set;} public List<PointData> Points{get;set;}
 public override string ToString(){return Name;}
}
public class Channel {
 public string Name{get;set;} public string Rpm{get;set;} public string Duty{get;set;} public int Curve{get;set;} public bool Fixed{get;set;} public int Percent{get;set;}
 public override string ToString(){return Name;}
}
public class Profile { public List<Curve> Curves{get;set;} public List<Channel> Channels{get;set;} }
public static class Logic {
 public static double Clamp(double x,double low,double high){return Math.Max(low,Math.Min(high,x));}
 public static Curve NewCurve(string name){return new Curve{Name=name,Source="",Points=new List<PointData>{new PointData(0,40),new PointData(40,40),new PointData(65,65),new PointData(85,100),new PointData(110,100)}};}
 public static double Evaluate(List<PointData> p,double t){if(t<=p[0].X)return p[0].Y;for(int i=1;i<p.Count;i++)if(t<=p[i].X)return p[i-1].Y+(p[i].Y-p[i-1].Y)*(t-p[i-1].X)/(p[i].X-p[i-1].X);return p[p.Count-1].Y;}
 public static bool Valid(Profile p){
  if(p==null||p.Curves==null||p.Channels==null||p.Curves.Count<1||p.Curves.Count>30||p.Channels.Count<1||p.Channels.Count>64)return false;
  foreach(var c in p.Curves){if(c==null||String.IsNullOrWhiteSpace(c.Name)||c.Name.Length>80||c.Points==null||c.Points.Count<2||c.Points.Count>30)return false;double last=-1;foreach(var pt in c.Points){if(pt==null||Double.IsNaN(pt.X)||Double.IsNaN(pt.Y)||pt.X<=last||pt.X<0||pt.X>110||pt.Y<0||pt.Y>100)return false;last=pt.X;}}
  return p.Channels.All(c=>c!=null&&!String.IsNullOrWhiteSpace(c.Name)&&c.Name.Length<=80&&c.Curve>=0&&c.Curve<p.Curves.Count&&c.Percent>=0&&c.Percent<=100);
 }
 public static bool Number(object o,out double n){n=0;if(o==null)return false;var s=Convert.ToString(o,CultureInfo.InvariantCulture).Trim().Replace(",",".");var m=System.Text.RegularExpressions.Regex.Match(s,@"^[-+]?\d+(\.\d+)?");return m.Success&&Double.TryParse(m.Value,NumberStyles.Float,CultureInfo.InvariantCulture,out n)&&!Double.IsNaN(n)&&!Double.IsInfinity(n);}
}
public static class Reader {
 static object Get(Dictionary<string,object> d,string k){object o;return d.TryGetValue(k,out o)?o:null;}
 static void Add(List<Sensor> list,string id,string name,string kind,object val){
  double n;if(String.IsNullOrEmpty(id)||!Logic.Number(val,out n))return;
  if(kind=="Temperature"){if(n< -50||n>160)return;}else if(kind=="Fan"){if(n<0||n>50000)return;}else if(kind=="Control"){if(n<0||n>100)return;}else return;
  list.Add(new Sensor{Id=id,Name=String.IsNullOrEmpty(name)?id:name,Kind=kind,Value=n});
 }
 public static void Walk(object node,List<Sensor> list,int depth){
  if(depth>60)return;var d=node as Dictionary<string,object>;if(d==null)return;
  string id=Convert.ToString(Get(d,"SensorId"));
  if(!String.IsNullOrEmpty(id)){string k=id.Contains("/temperature/")?"Temperature":id.Contains("/fan/")?"Fan":id.Contains("/control/")?"Control":"";Add(list,id,Convert.ToString(Get(d,"Text")),k,Get(d,"RawValue")??Get(d,"Value"));}
  var kids=Get(d,"Children") as System.Collections.IEnumerable;if(kids!=null&&!(kids is string))foreach(var child in kids)Walk(child,list,depth+1);
 }
 public static List<Sensor> Read(){
  var list=new List<Sensor>();
  try{using(var q=new ManagementObjectSearcher(@"root\LibreHardwareMonitor","SELECT Identifier, Name, SensorType, Value FROM Sensor")){q.Options.Timeout=TimeSpan.FromSeconds(2);using(var rows=q.Get())foreach(ManagementObject row in rows){using(row)Add(list,Convert.ToString(row["Identifier"]),Convert.ToString(row["Name"]),Convert.ToString(row["SensorType"]),row["Value"]);}}}catch{}
  if(list.Count==0)try{
   var req=(HttpWebRequest)WebRequest.Create("http://127.0.0.1:8085/data.json");req.Proxy=null;req.AllowAutoRedirect=false;req.Timeout=1500;req.ReadWriteTimeout=1500;
   using(var response=req.GetResponse())using(var stream=new StreamReader(response.GetResponseStream())){
    char[] buffer=new char[4096];int n;var text=new System.Text.StringBuilder();while((n=stream.Read(buffer,0,buffer.Length))>0){if(text.Length+n>4000000)throw new IOException("Sensor response too large");text.Append(buffer,0,n);}
    var js=new JavaScriptSerializer{MaxJsonLength=4000000,RecursionLimit=80};Walk(js.DeserializeObject(text.ToString()),list,0);
   }
  }catch{}
  // Built-in, read-only fallbacks; keep sensor identities distinct.
  if(!list.Any(v=>v.Kind=="Temperature"&&v.Id.StartsWith("/gpu-nvidia/")))try{
   string exe=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"nvidia-smi.exe");
   if(!File.Exists(exe))exe=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"NVIDIA Corporation","NVSMI","nvidia-smi.exe");
   if(File.Exists(exe)){
    var start=new System.Diagnostics.ProcessStartInfo(exe,"--query-gpu=index,name,temperature.gpu,fan.speed --format=csv,noheader,nounits"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
    using(var p=new System.Diagnostics.Process{StartInfo=start}){
     var lines=new List<string>();p.OutputDataReceived+=delegate(object sender,System.Diagnostics.DataReceivedEventArgs e){if(e.Data!=null)lock(lines)lines.Add(e.Data);};p.ErrorDataReceived+=delegate{};
     if(p.Start()){p.BeginOutputReadLine();p.BeginErrorReadLine();if(p.WaitForExit(2200)){p.WaitForExit();if(p.ExitCode==0)foreach(var line in lines){var parts=line.Split(',');if(parts.Length!=4)continue;int i;if(!Int32.TryParse(parts[0].Trim(),out i))continue;string prefix="/nvidia-smi/"+i;Add(list,prefix+"/temperature/0",parts[1].Trim()+" - GPU core","Temperature",parts[2]);Add(list,prefix+"/control/0",parts[1].Trim()+" - reported fan duty","Control",parts[3]);}}else{try{p.Kill();}catch{}}}
    }
   }
  }catch{}
  if(!list.Any(v=>v.Kind=="Temperature"&&(v.Id.StartsWith("/nvme/")||v.Id.StartsWith("/ssd/")||v.Id.StartsWith("/hdd/"))))try{
   using(var q=new ManagementObjectSearcher(@"root\Microsoft\Windows\Storage","SELECT DeviceId, Temperature FROM MSFT_StorageReliabilityCounter")){q.Options.Timeout=TimeSpan.FromSeconds(2);using(var rows=q.Get())foreach(ManagementObject row in rows){using(row){string id=Convert.ToString(row["DeviceId"]);double n;if(!String.IsNullOrEmpty(id)&&Logic.Number(row["Temperature"],out n)&&n>0)Add(list,"/windows-storage/"+id+"/temperature/0","Physical disk "+id+" - temperature","Temperature",n);}}}
  }catch{}
  return list.GroupBy(s=>s.Id).Select(g=>g.First()).OrderBy(s=>s.Id).ToList();
 }
}
public class Graph:Control {
 public Curve Curve;public double? Temperature;public event EventHandler Changed;int grab=-1;
 RectangleF Plot{get{return new RectangleF(54,24,Math.Max(1,Width-80),Math.Max(1,Height-75));}}
 PointF Pixel(PointData p){var r=Plot;return new PointF(r.Left+(float)(p.X*r.Width/110),r.Bottom-(float)(p.Y*r.Height/100));}
 public Graph(){DoubleBuffered=true;ResizeRedraw=true;BackColor=Color.FromArgb(25,21,34);Cursor=Cursors.Cross;MinimumSize=new Size(220,180);}
 protected override void OnPaint(PaintEventArgs e){
  base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;var r=Plot;
  using(var grid=new Pen(Color.FromArgb(58,51,73)))using(var text=new SolidBrush(Color.FromArgb(180,172,198)))using(var accent=new Pen(Color.FromArgb(245,174,225),3))using(var dot=new SolidBrush(Color.FromArgb(245,194,231)))using(var live=new SolidBrush(Color.FromArgb(140,224,192))){
   for(int y=0;y<=100;y+=20){float py=r.Bottom-y*r.Height/100;g.DrawLine(grid,r.Left,py,r.Right,py);g.DrawString(y+"%",Font,text,4,py-8);}
   for(int x=0;x<=110;x+=10){float px=r.Left+x*r.Width/110;g.DrawLine(grid,px,r.Top,px,r.Bottom);g.DrawString(x.ToString(),Font,text,px-9,r.Bottom+6);}
   g.DrawString("Temperature (C)",Font,text,r.Left,r.Bottom+26);if(Curve==null)return;
   var path=Curve.Points.Select(Pixel).ToArray();var area=new List<PointF>(path);area.Add(new PointF(path[path.Length-1].X,r.Bottom));area.Add(new PointF(path[0].X,r.Bottom));using(var fill=new SolidBrush(Color.FromArgb(40,245,174,225)))g.FillPolygon(fill,area.ToArray());
   g.DrawLines(accent,path);for(int i=0;i<path.Length;i++){float z=i==grab?7:5;g.FillEllipse(dot,path[i].X-z,path[i].Y-z,z*2,z*2);}
   if(Temperature.HasValue&&Temperature.Value>=0&&Temperature.Value<=110){var pt=Pixel(new PointData(Temperature.Value,Logic.Evaluate(Curve.Points,Temperature.Value)));using(var marker=new Pen(Color.FromArgb(140,224,192))){marker.DashStyle=DashStyle.Dash;g.DrawLine(marker,pt.X,r.Top,pt.X,r.Bottom);}g.FillEllipse(live,pt.X-7,pt.Y-7,14,14);}
  }
 }
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button!=MouseButtons.Left||Curve==null)return;for(int i=0;i<Curve.Points.Count;i++){var p=Pixel(Curve.Points[i]);if(Math.Abs(p.X-e.X)<=12&&Math.Abs(p.Y-e.Y)<=12){grab=i;Capture=true;Invalidate();break;}}}
 protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(grab<0||Curve==null||grab>=Curve.Points.Count)return;var r=Plot;double lo=grab==0?0:Curve.Points[grab-1].X+1,hi=grab==Curve.Points.Count-1?110:Curve.Points[grab+1].X-1;if(lo>hi)return;Curve.Points[grab].X=Logic.Clamp(Math.Round((e.X-r.Left)*110/r.Width),lo,hi);Curve.Points[grab].Y=Logic.Clamp(Math.Round((r.Bottom-e.Y)*100/r.Height),0,100);Invalidate();if(Changed!=null)Changed(this,EventArgs.Empty);}
 protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);grab=-1;Capture=false;Invalidate();}
 protected override void OnMouseCaptureChanged(EventArgs e){base.OnMouseCaptureChanged(e);if(!Capture){grab=-1;Invalidate();}}
}
public class Choice { public string Id,Label;public override string ToString(){return Label;} }
public class Window:Form {
 readonly string file;Profile profile;List<Sensor> sensors=new List<Sensor>();bool loading,closing;string sensorKey="";
 readonly ListBox channels=new ListBox(),curves=new ListBox();
 readonly TextBox channelName=new TextBox(),curveName=new TextBox();
 readonly ComboBox rpm=new ComboBox(),duty=new ComboBox(),assign=new ComboBox(),source=new ComboBox(),mode=new ComboBox();
 readonly NumericUpDown percent=new NumericUpDown();
 readonly Graph chart=new Graph();readonly Label status=new Label(),reading=new Label(),target=new Label();
 readonly Label cpuSummary=new Label(),gpuSummary=new Label(),diskSummary=new Label();
 readonly ListView telemetry=new ListView();readonly Timer timer=new Timer();readonly BackgroundWorker worker=new BackgroundWorker();
 readonly Color back=Color.FromArgb(22,18,29),panel=Color.FromArgb(34,28,44),fore=Color.FromArgb(231,223,242),pink=Color.FromArgb(245,194,231);
 public Window(string path){
  file=path;profile=LoadProfile();Text="NEX Thermal Center | TEST - READ ONLY";Size=new Size(1190,850);MinimumSize=new Size(900,730);StartPosition=FormStartPosition.CenterScreen;BackColor=back;ForeColor=fore;Font=new Font("Segoe UI",10);
  var main=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,Padding=new Padding(14)};main.RowStyles.Add(new RowStyle(SizeType.Absolute,75));main.RowStyles.Add(new RowStyle(SizeType.Absolute,82));main.RowStyles.Add(new RowStyle(SizeType.Percent,100));main.RowStyles.Add(new RowStyle(SizeType.Absolute,48));Controls.Add(main);
  main.Controls.Add(new Label{Text="NEX  /  Thermal Center\nTEST: preview only - does not change fan or pump speeds",ForeColor=pink,Dock=DockStyle.Fill,Font=new Font("Segoe UI",15,FontStyle.Bold)},0,0);
  var summaries=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=1};
  for(int n=0;n<3;n++)summaries.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.333f));
  Label[] tiles={cpuSummary,gpuSummary,diskSummary};string[] initial={"CPU | N/A","GPU | N/A","Storage | N/A"};
  for(int n=0;n<tiles.Length;n++){tiles[n].Dock=DockStyle.Fill;tiles[n].BackColor=panel;tiles[n].ForeColor=fore;tiles[n].Padding=new Padding(10);tiles[n].Text=initial[n];summaries.Controls.Add(tiles[n],n,0);}
  main.Controls.Add(summaries,0,1);
  var body=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1};body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,335));body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));main.Controls.Add(body,0,2);
  var left=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(8),BackColor=panel};body.Controls.Add(left,0,0);
  LabelFor(left,"Fan channels (preview profiles)");Style(channels,292);channels.Height=90;left.Controls.Add(channels);
  var row=new FlowLayoutPanel{Width=292,Height=38};row.Controls.Add(MakeButton("+ Channel",delegate{AddChannel();}));row.Controls.Add(MakeButton("Delete",delegate{DeleteChannel();}));left.Controls.Add(row);
  LabelFor(left,"Name");Style(channelName,292);left.Controls.Add(channelName);
  LabelFor(left,"Mode");Combo(mode,292);mode.Items.AddRange(new object[]{"Curve","Fixed percent"});left.Controls.Add(mode);
  LabelFor(left,"Fixed preview percent");Style(percent,292);percent.Minimum=0;percent.Maximum=100;left.Controls.Add(percent);
  LabelFor(left,"Assigned curve");Combo(assign,292);left.Controls.Add(assign);
  LabelFor(left,"Actual RPM sensor (read only)");Combo(rpm,292);left.Controls.Add(rpm);
  LabelFor(left,"Actual duty sensor (read only)");Combo(duty,292);left.Controls.Add(duty);
  reading.Width=292;reading.Height=40;reading.ForeColor=fore;left.Controls.Add(reading);
  target.Width=292;target.Height=42;target.ForeColor=pink;left.Controls.Add(target);
  var right=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=5,Padding=new Padding(8,0,0,0)};right.RowStyles.Add(new RowStyle(SizeType.Absolute,60));right.RowStyles.Add(new RowStyle(SizeType.Absolute,65));right.RowStyles.Add(new RowStyle(SizeType.Percent,58));right.RowStyles.Add(new RowStyle(SizeType.Absolute,35));right.RowStyles.Add(new RowStyle(SizeType.Percent,42));body.Controls.Add(right,1,0);
  var curveRow=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};Style(curves,235);curves.Height=52;curveRow.Controls.Add(curves);curveRow.Controls.Add(MakeButton("+ Curve",delegate{AddCurve();}));curveRow.Controls.Add(MakeButton("Delete",delegate{DeleteCurve();}));right.Controls.Add(curveRow,0,0);
  var inputs=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=2};inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,35));inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,65));
  inputs.Controls.Add(new Label{Text="Curve name",ForeColor=fore,Dock=DockStyle.Fill},0,0);inputs.Controls.Add(new Label{Text="Temperature source (actual)",ForeColor=fore,Dock=DockStyle.Fill},1,0);
  Style(curveName,180);curveName.Dock=DockStyle.Fill;inputs.Controls.Add(curveName,0,1);Combo(source,300);source.Dock=DockStyle.Fill;inputs.Controls.Add(source,1,1);right.Controls.Add(inputs,0,1);
  chart.Dock=DockStyle.Fill;right.Controls.Add(chart,0,2);right.Controls.Add(new Label{Text="Drag pink points | Green marker = live temperature and preview output",ForeColor=fore,Dock=DockStyle.Fill},0,3);
  telemetry.Dock=DockStyle.Fill;telemetry.BackColor=panel;telemetry.ForeColor=fore;telemetry.View=View.Details;telemetry.FullRowSelect=true;telemetry.GridLines=true;telemetry.Columns.Add("Sensor",230);telemetry.Columns.Add("Value",105);telemetry.Columns.Add("Hardware ID",260);right.Controls.Add(telemetry,0,4);
  var bottom=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2};bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,150));status.Dock=DockStyle.Fill;status.Text="Waiting for local sensors...";bottom.Controls.Add(status,0,0);bottom.Controls.Add(MakeButton("Save preview",delegate{SaveProfile();}),1,0);main.Controls.Add(bottom,0,3);
  channels.SelectedIndexChanged+=delegate{LoadChannel();};curves.SelectedIndexChanged+=delegate{LoadCurve();};channelName.MaxLength=80;curveName.MaxLength=80;
  channelName.TextChanged+=delegate{if(!loading&&CurrentChannel!=null&&!String.IsNullOrWhiteSpace(channelName.Text)){CurrentChannel.Name=channelName.Text;RefreshNames(channels);}};
  curveName.TextChanged+=delegate{if(!loading&&CurrentCurve!=null&&!String.IsNullOrWhiteSpace(curveName.Text)){CurrentCurve.Name=curveName.Text;RefreshNames(curves);BindAssign();}};
  mode.SelectedIndexChanged+=delegate{if(!loading&&CurrentChannel!=null){CurrentChannel.Fixed=mode.SelectedIndex==1;UpdateValues();}};
  percent.ValueChanged+=delegate{if(!loading&&CurrentChannel!=null){CurrentChannel.Percent=(int)percent.Value;UpdateValues();}};
  assign.SelectedIndexChanged+=delegate{if(!loading&&CurrentChannel!=null&&assign.SelectedIndex>=0){CurrentChannel.Curve=assign.SelectedIndex;UpdateValues();}};
  rpm.SelectedIndexChanged+=delegate{if(!loading&&CurrentChannel!=null){CurrentChannel.Rpm=Selected(rpm);UpdateValues();}};
  duty.SelectedIndexChanged+=delegate{if(!loading&&CurrentChannel!=null){CurrentChannel.Duty=Selected(duty);UpdateValues();}};
  source.SelectedIndexChanged+=delegate{if(!loading&&CurrentCurve!=null){CurrentCurve.Source=Selected(source);UpdateValues();}};chart.Changed+=delegate{UpdateValues();};
  worker.DoWork+=delegate(object sender,DoWorkEventArgs e){e.Result=Reader.Read();};worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){if(closing)return;sensors=e.Error==null&&!e.Cancelled?(List<Sensor>)e.Result:new List<Sensor>();UpdateSensors();};
  timer.Interval=2500;timer.Tick+=delegate{if(!worker.IsBusy)worker.RunWorkerAsync();};Shown+=delegate{timer.Start();if(!worker.IsBusy)worker.RunWorkerAsync();};FormClosing+=delegate{closing=true;timer.Stop();};Rebind(0,0);
 }
 void Style(Control c,int w){c.Width=w;c.BackColor=back;c.ForeColor=fore;}
 void Combo(ComboBox c,int w){Style(c,w);c.DropDownStyle=ComboBoxStyle.DropDownList;}
 void LabelFor(FlowLayoutPanel p,string s){p.Controls.Add(new Label{Text=s,Width=292,Height=22,ForeColor=fore,Margin=new Padding(3,8,3,0)});}
 Button MakeButton(string t,EventHandler click){var b=new Button{Text=t,AutoSize=true,Height=32,FlatStyle=FlatStyle.Flat,ForeColor=pink,BackColor=panel};b.FlatAppearance.BorderColor=Color.FromArgb(95,65,112);b.Click+=click;return b;}
 Curve CurrentCurve{get{return curves.SelectedIndex>=0&&curves.SelectedIndex<profile.Curves.Count?profile.Curves[curves.SelectedIndex]:null;}}
 Channel CurrentChannel{get{return channels.SelectedIndex>=0&&channels.SelectedIndex<profile.Channels.Count?profile.Channels[channels.SelectedIndex]:null;}}
 Profile LoadProfile(){try{if(File.Exists(file)&&new FileInfo(file).Length<1000000){var p=new JavaScriptSerializer().Deserialize<Profile>(File.ReadAllText(file));if(Logic.Valid(p))return p;}}catch{}return new Profile{Curves=new List<Curve>{Logic.NewCurve("CPU preview"),Logic.NewCurve("GPU preview")},Channels=new List<Channel>{new Channel{Name="Channel 1 (unassigned)",Curve=0,Percent=50},new Channel{Name="Channel 2 (unassigned)",Curve=1,Percent=50}}};}
 void SaveProfile(){try{if(!Logic.Valid(profile))throw new IOException("Invalid profile");Directory.CreateDirectory(Path.GetDirectoryName(file));string temp=file+".tmp";File.WriteAllText(temp,new JavaScriptSerializer().Serialize(profile));if(File.Exists(file))File.Replace(temp,file,null);else File.Move(temp,file);MessageBox.Show(this,"Preview saved. No hardware settings changed.","NEX TEST");}catch(Exception e){MessageBox.Show(this,e.Message,"Save failed");}}
 void RefreshNames(ListBox list){int i=list.SelectedIndex;if(i<0)return;bool old=loading;loading=true;try{list.Items[i]=list.Items[i];list.SelectedIndex=i;}finally{loading=old;}}
 void Rebind(int a,int b){loading=true;try{channels.Items.Clear();foreach(var c in profile.Channels)channels.Items.Add(c);curves.Items.Clear();foreach(var c in profile.Curves)curves.Items.Add(c);channels.SelectedIndex=Math.Min(a,channels.Items.Count-1);curves.SelectedIndex=Math.Min(b,curves.Items.Count-1);}finally{loading=false;}LoadChannel();LoadCurve();}
 void AddChannel(){if(profile.Channels.Count>=64)return;profile.Channels.Add(new Channel{Name="Channel "+(profile.Channels.Count+1),Curve=0,Percent=50});Rebind(profile.Channels.Count-1,Math.Max(0,curves.SelectedIndex));}
 void DeleteChannel(){int i=channels.SelectedIndex;if(i<0||profile.Channels.Count<=1)return;profile.Channels.RemoveAt(i);Rebind(Math.Max(0,i-1),Math.Max(0,curves.SelectedIndex));}
 void AddCurve(){if(profile.Curves.Count>=30)return;profile.Curves.Add(Logic.NewCurve("Curve "+(profile.Curves.Count+1)));Rebind(Math.Max(0,channels.SelectedIndex),profile.Curves.Count-1);}
 void DeleteCurve(){int i=curves.SelectedIndex;if(i<0||profile.Curves.Count<=1)return;if(profile.Channels.Any(c=>c.Curve==i)){MessageBox.Show(this,"Assign channels to another curve first.","NEX TEST");return;}profile.Curves.RemoveAt(i);foreach(var c in profile.Channels)if(c.Curve>i)c.Curve--;Rebind(Math.Max(0,channels.SelectedIndex),Math.Max(0,i-1));}
 string Selected(ComboBox b){var c=b.SelectedItem as Choice;return c==null?"":c.Id;}
 void BindSensor(ComboBox box,string kind,string id){box.Items.Clear();box.Items.Add(new Choice{Id="",Label="Not assigned"});foreach(var s in sensors.Where(x=>x.Kind==kind))box.Items.Add(new Choice{Id=s.Id,Label=s.Name+" | "+s.Id});int i=0;for(int n=1;n<box.Items.Count;n++)if(((Choice)box.Items[n]).Id==id)i=n;if(i==0&&!String.IsNullOrEmpty(id)){box.Items.Add(new Choice{Id=id,Label="Unavailable | "+id});i=box.Items.Count-1;}box.SelectedIndex=i;}
 void BindAssign(){bool old=loading;loading=true;try{assign.Items.Clear();foreach(var c in profile.Curves)assign.Items.Add(c.Name);if(CurrentChannel!=null)assign.SelectedIndex=CurrentChannel.Curve;}finally{loading=old;}}
 void LoadChannel(){if(loading||CurrentChannel==null)return;loading=true;try{var c=CurrentChannel;channelName.Text=c.Name;mode.SelectedIndex=c.Fixed?1:0;percent.Value=c.Percent;BindAssign();BindSensor(rpm,"Fan",c.Rpm);BindSensor(duty,"Control",c.Duty);}finally{loading=false;}UpdateValues();}
 void LoadCurve(){if(loading||CurrentCurve==null)return;loading=true;try{curveName.Text=CurrentCurve.Name;BindSensor(source,"Temperature",CurrentCurve.Source);chart.Curve=CurrentCurve;}finally{loading=false;}UpdateValues();}
 double? Value(string id,string kind){var s=sensors.FirstOrDefault(x=>x.Id==id&&x.Kind==kind);return s==null?(double?)null:s.Value;}
 string Format(double? n,string unit){return n.HasValue?n.Value.ToString("0.#",CultureInfo.CurrentCulture)+" "+unit:"N/A";}
 double? Preview(Curve c){var temp=Value(c.Source,"Temperature");return temp.HasValue?Logic.Evaluate(c.Points,temp.Value):(double?)null;}
 void UpdateValues(){var c=CurrentChannel;var cv=CurrentCurve;if(c!=null){percent.Enabled=c.Fixed;assign.Enabled=!c.Fixed;reading.Text="Actual: "+Format(Value(c.Rpm,"Fan"),"RPM")+" | "+Format(Value(c.Duty,"Control"),"%");double? output=c.Fixed?(double?)c.Percent:Preview(profile.Curves[c.Curve]);target.Text="Preview target: "+Format(output,"%")+" (not applied)";}chart.Temperature=cv==null?null:Value(cv.Source,"Temperature");chart.Invalidate();}
 bool IsCpu(Sensor s){return s.Id.StartsWith("/amdcpu/")||s.Id.StartsWith("/intelcpu/")||s.Id.StartsWith("/cpu/");}
 bool IsGpu(Sensor s){return s.Id.StartsWith("/gpu")||s.Id.StartsWith("/nvidia-smi/");}
 bool IsDisk(Sensor s){return s.Id.StartsWith("/nvme/")||s.Id.StartsWith("/ssd/")||s.Id.StartsWith("/hdd/")||s.Id.StartsWith("/windows-storage/");}
 string TempSummary(IEnumerable<Sensor> input){var a=input.ToArray();return a.Length==0?"N/A":String.Join(" | ",a.Take(2).Select(v=>v.Name+": "+Format(v.Value,"C")));}
 void UpdateSummaries(){
  var temps=sensors.Where(v=>v.Kind=="Temperature");
  var cpu=temps.Where(IsCpu);var gpu=temps.Where(IsGpu);var disks=temps.Where(IsDisk);
  var pkg=cpu.FirstOrDefault(v=>v.Name.IndexOf("Tctl",StringComparison.OrdinalIgnoreCase)>=0||v.Name.IndexOf("Package",StringComparison.OrdinalIgnoreCase)>=0);
  var core=gpu.FirstOrDefault(v=>v.Name.IndexOf("core",StringComparison.OrdinalIgnoreCase)>=0);var hot=gpu.FirstOrDefault(v=>v.Name.IndexOf("hot spot",StringComparison.OrdinalIgnoreCase)>=0||v.Name.IndexOf("hotspot",StringComparison.OrdinalIgnoreCase)>=0);
  cpuSummary.Text="CPU\n"+(pkg==null?TempSummary(cpu):pkg.Name+": "+Format(pkg.Value,"C"))+"\nHotspot: "+Format(cpu.Where(v=>v.Name.IndexOf("hotspot",StringComparison.OrdinalIgnoreCase)>=0||v.Name.IndexOf("hot spot",StringComparison.OrdinalIgnoreCase)>=0).Select(v=>(double?)v.Value).FirstOrDefault(),"C");
  gpuSummary.Text="GPU\nCore: "+Format(core==null?(double?)null:core.Value,"C")+"\nHot spot: "+Format(hot==null?(double?)null:hot.Value,"C");
  diskSummary.Text="STORAGE\n"+TempSummary(disks);
 }
 void UpdateSensors(){UpdateSummaries();string key=String.Join("|",sensors.Select(s=>s.Id+"="+s.Name));if(key!=sensorKey){sensorKey=key;LoadChannel();LoadCurve();}telemetry.BeginUpdate();try{telemetry.Items.Clear();foreach(var s in sensors){var item=new ListViewItem(s.Name);item.SubItems.Add(Format(s.Value,s.Kind=="Temperature"?"C":s.Kind=="Fan"?"RPM":"%"));item.SubItems.Add(s.Id);telemetry.Items.Add(item);}}finally{telemetry.EndUpdate();}status.Text=sensors.Count==0?"No live sensors. An existing compatible local provider is required.":sensors.Count+" live read-only sensors | "+DateTime.Now.ToString("HH:mm:ss");UpdateValues();}
}
public static class App {
 public static void Run(string path){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);using(var w=new Window(path))Application.Run(w);}
 public static void SelfTest(){var c=Logic.NewCurve("test");if(Logic.Evaluate(c.Points,52.5)!=52.5||Logic.Evaluate(c.Points,-1)!=40||Logic.Evaluate(c.Points,120)!=100)throw new Exception("Interpolation failed");double n;if(!Logic.Number("65,2 C",out n)||Math.Abs(n-65.2)>0.001||Logic.Number("N/A",out n))throw new Exception("Parsing failed");var list=new List<Sensor>();Reader.Walk(new JavaScriptSerializer().DeserializeObject("{\"Children\":[{\"SensorId\":\"/amdcpu/0/temperature/0\",\"Text\":\"CPU Package\",\"Value\":\"65.2 C\"},{\"SensorId\":\"/gpu/0/temperature/1\",\"Text\":\"GPU Hot Spot\",\"Value\":\"N/A\"},{\"SensorId\":\"/nvme/0/temperature/0\",\"Text\":\"SSD\",\"Value\":\"40 C\"}]}"),list,0);if(list.Count!=2||list[0].Value!=65.2||list[1].Value!=40)throw new Exception("Sensor fixture failed");var p=new Profile{Curves=new List<Curve>{c},Channels=new List<Channel>{new Channel{Name="Fan",Curve=0,Percent=50}}};if(!Logic.Valid(p))throw new Exception("Valid profile rejected");c.Points[1].X=c.Points[0].X;if(Logic.Valid(p))throw new Exception("Invalid curve accepted");}
}
}
