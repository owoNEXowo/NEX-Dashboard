using System;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
namespace NexThermal {
 public static class Setup {
  [STAThread]
  public static int Main(string[] args) {
   try {
    if(Array.IndexOf(args,"--self-test")>=0){App.SelfTest();return 0;}
    string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NexDashboardThermalTest");
    string installed=Path.Combine(root,"NexThermal.exe");
    string self=Path.GetFullPath(Assembly.GetExecutingAssembly().Location);
    bool smoke=Array.IndexOf(args,"--ui-smoke")>=0;
    if(smoke){using(var w=new Window(Path.Combine(Path.GetTempPath(),"NexThermalSmoke-"+Guid.NewGuid()+".json"))){w.CreateControl();if(w.Controls.Count==0)throw new Exception("Window construction failed");}return 0;}
    if(!String.Equals(self,installed,StringComparison.OrdinalIgnoreCase)){
     if(MessageBox.Show("Install NEX Thermal Center TEST for your Windows account?\n\nRead-only sensor monitoring and curve preview. The installed NEX Dashboard and cooling settings will not change.\n\nNo PowerShell policy changes, drivers or administrator privileges are required.","NEX Thermal Center TEST",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return 0;
     Directory.CreateDirectory(root);
     string staged=Path.Combine(root,"NexThermal-"+Guid.NewGuid().ToString("N")+".exe");
     try{
      File.Copy(self,staged);
      if(File.Exists(installed))File.Replace(staged,installed,null);else File.Move(staged,installed);
     }finally{if(File.Exists(staged))File.Delete(staged);}
     try{
      string programs=Environment.GetFolderPath(Environment.SpecialFolder.Programs);
      if(!String.IsNullOrEmpty(programs)){
       Type shellType=Type.GetTypeFromProgID("WScript.Shell");
       if(shellType!=null){
        object shell=Activator.CreateInstance(shellType);object shortcut=null;
        try{
         shortcut=shellType.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{Path.Combine(programs,"NEX Thermal Center TEST.lnk")});
         Type t=shortcut.GetType();
         t.InvokeMember("TargetPath",BindingFlags.SetProperty,null,shortcut,new object[]{installed});
         t.InvokeMember("WorkingDirectory",BindingFlags.SetProperty,null,shortcut,new object[]{root});
         t.InvokeMember("Description",BindingFlags.SetProperty,null,shortcut,new object[]{"NEX read-only thermal preview"});
         t.InvokeMember("Save",BindingFlags.InvokeMethod,null,shortcut,null);
        }finally{if(shortcut!=null&&Marshal.IsComObject(shortcut))Marshal.FinalReleaseComObject(shortcut);if(Marshal.IsComObject(shell))Marshal.FinalReleaseComObject(shell);}
       }
      }
     }catch{}
     // Launch the exact executable that was installed, using normal Windows checks.
     Process.Start(new ProcessStartInfo(installed){UseShellExecute=true,WorkingDirectory=root});
     return 0;
    }
    bool created;
    using(var mutex=new Mutex(true,@"Local\NexThermalCenterPreview",out created)){
     if(!created){MessageBox.Show("Thermal Center is already open.","NEX TEST");return 0;}
     try{App.Run(Path.Combine(root,"preview.json"));}finally{mutex.ReleaseMutex();}
    }
    return 0;
   }catch(Exception e){
    if(Array.IndexOf(args,"--self-test")>=0||Array.IndexOf(args,"--ui-smoke")>=0){Console.Error.WriteLine(e);return 1;}
    MessageBox.Show(e.Message,"NEX Thermal Center - setup failed",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;
   }
  }
 }
}
