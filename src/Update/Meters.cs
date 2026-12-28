using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

sealed partial class Update {
 const string Bars=Mod+"ori-bars152.bin";
 const string BarsHash="98b9aca1110798056761b1a98119a5ff67a3485b4ca64449e1f3ef4bc019db70";
 const int BarsSize=8524568;
 Action complete;

 // The archive holds only the reader, recipe and its Python dependencies.
 // Do not use Python, DLLs or startup files from the selected game.
 static void UnpackReader(string dir){
  using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("reader"))
  using(var zip=new ZipArchive(stream,ZipArchiveMode.Read)){
   foreach(var e in zip.Entries){
    var name=e.FullName.Replace('/','\\');
    var file=Path.GetFullPath(Path.Combine(dir,name));
    Require(!Path.IsPathRooted(name)&&file.StartsWith(dir+"\\",StringComparison.OrdinalIgnoreCase),"提取工具路径无效。");
    string parent=Path.GetDirectoryName(file);
    Directory.CreateDirectory(parent);
    for(string p=parent;p.Length>=dir.Length;p=Path.GetDirectoryName(p))Real(p);
    using(var input=e.Open())
    using(var output=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
     input.CopyTo(output);Require(output.Length==e.Length,"提取组件不完整。");
    }
   }
  }
 }
 static void ClearReader(string dir){
  Real(dir);
  foreach(string file in Directory.GetFiles(dir)){Real(file);File.Delete(file);}
  foreach(string child in Directory.GetDirectories(dir))ClearReader(child);
  Directory.Delete(dir,false);
 }
 byte[] ReadBars(string source){
  var dir=Path.Combine(Path.GetFullPath(Path.GetTempPath()),"OIH-"+Guid.NewGuid().ToString("N"));
  Require(!Directory.Exists(dir)&&!File.Exists(dir),"临时目录已存在，请重试。");
  Directory.CreateDirectory(dir);Real(dir);
  Form status=null;
  try{
   if(interactive){
    status=new Form{Text=Title,Width=465,Height=133,StartPosition=FormStartPosition.CenterScreen,
        ControlBox=false,FormBorderStyle=FormBorderStyle.FixedDialog};
    status.Controls.Add(new Label{Left=20,Top=15,Width=410,Height=36,
       Text="正在从本机《精灵与萤火意志》提取血条并校验。\n请稍候，完成后将自动更新程序文件。"});
    status.Controls.Add(new ProgressBar{Left=20,Top=58,Width=406,Height=14,Style=ProgressBarStyle.Marquee});
    status.Show();status.Refresh();
   }
   UnpackReader(dir);
   var pi=new ProcessStartInfo(Path.Combine(dir,"python.exe"),"-B -X utf8 meters.py \""+source+"\"");
   pi.UseShellExecute=false;pi.CreateNoWindow=true;pi.WorkingDirectory=dir;
   var env=pi.EnvironmentVariables;
   foreach(string key in new[]{"PYTHONPATH","PYTHONHOME","PYTHONUSERBASE","PYTHONSTARTUP","PYTHONINSPECT",
       "PYTHONOPTIMIZE","VIRTUAL_ENV","CONDA_PREFIX","PYTHONEXECUTABLE"})env.Remove(key);
   var system=Environment.GetFolderPath(Environment.SpecialFolder.System);
   env["PATH"]=system+";"+Directory.GetParent(system).FullName;
   env["TEMP"]=env["TMP"]=dir;env["PYTHONNOUSERSITE"]="1";env["PYTHONUTF8"]="1";
   using(var job=Process.Start(pi)){
    while(!job.WaitForExit(150))if(status!=null)Application.DoEvents();
    Require(job.ExitCode==0,"血条提取未完成。请检查本机 Steam 版《精灵与萤火意志》游戏文件及临时目录空间。");
   }
   string outFile=Path.Combine(dir,Path.GetFileName(Bars));Real(outFile);
   Require(new FileInfo(outFile).Length==BarsSize,"血条文件长度不匹配。");
   byte[] data=File.ReadAllBytes(outFile);
   Require(Digest(data)==BarsHash,"血条资源校验失败，未修改游戏。");
   return data;
  }finally{
   if(status!=null)status.Dispose();
   ClearReader(dir);
  }
 }
}
