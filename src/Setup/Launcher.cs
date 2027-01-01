using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Text;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Windows.Forms;
[assembly:AssemblyVersion("0.9.31.0")]
#if MOTION
[assembly:AssemblyTitle("完全奥日手感还原测试版")]
#else
[assembly:AssemblyTitle("奥日×空洞")]
#endif
class OriPlay {
 #if MOTION
 const string mode="-ori-motion137 ",title="完全奥日手感还原测试版 · 0.9.31";
#else
 const string mode="",title="兼容手感测试版 · 0.9.31";
#endif
 static readonly string root=Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
 static string At(string name) {return Path.Combine(root,name);}
 public static string Diagnose(int exitCode,string file) {
  // The Modding API writes its own ModLog.txt. Only use this run's Unity log.
  bool initialized=false;
  if(File.Exists(file))foreach(string line in File.ReadLines(file)){
   if(line.Contains("[Ori] OIH 0.9.31 initialized")||
      (line.Contains("[Ori] Ready ")&&(line.Contains(" vertices, 328 clips,")||line.Contains(" vertices, 332 clips,")))){
     initialized=true;break;
   }
  }
  if(exitCode!=0)return "游戏进程异常结束，退出码为 "+exitCode+"。";
  return initialized?"":"本次未检测到 MOD 加载成功的记录，请检查游戏版本与接口。";
 }
 static void Check() {
  if(File.ReadAllText(At("OriInHallownest.install"))!="OriHallownest/0.9.31/Steam/x64")throw new IOException("找不到正确的安装标记。");
  string app=File.ReadAllText(At(@"hollow_knight_Data\app.info"));
  if(app!="Team Cherry\nOri Hall 0919"&&app!="Team Cherry\nOri Hall 0920"&&
     app!="Team Cherry\nOri Hall 0921"&&app!="Team Cherry\nOri Hall 0922"&&app!="Team Cherry\nOri Hall 0923"&&app!="Team Cherry\nOri Hall 0924"&&app!="Team Cherry\nOri Hall 0925"&&app!="Team Cherry\nOri Hall 0926"&&app!="Team Cherry\nOri Hall 0927"&&app!="Team Cherry\nOri Hall 0928"&&app!="Team Cherry\nOri Hall 0929"&&app!="Team Cherry\nOri Hall 0930"&&app!="Team Cherry\nOri Hall 0931")throw new IOException("独立游戏数据目录校验未通过。");
  foreach(string line in File.ReadAllLines(At("launch.tsv"))){
   var fields=line.Split('\t');string f=At(fields[0]);
   using(var s=File.OpenRead(f))using(var sha=new SHA256CryptoServiceProvider()){
    if(BitConverter.ToString(sha.ComputeHash(s)).Replace("-","").ToLowerInvariant()!=fields[1])throw new IOException("启动文件校验失败\n"+fields[0]);
   }
  }
  foreach(string name in new string[]{"hollow_knight"})
   if(Process.GetProcessesByName(name).Length>0)throw new IOException("请先退出正在运行的游戏。");
  foreach(string name in new string[]{Path.GetDirectoryName(root),root,At("OriSaves"),At("OriLogs"),At("hollow_knight_Data")})
   if((File.GetAttributes(name)&FileAttributes.ReparsePoint)!=0)throw new IOException("请使用独立的实体目录。");
 }
 [STAThread]static int Main(string[] args){
  bool verify=args.Length==1&&args[0]=="--check";
  try{
   using(var gate=new Mutex(false,@"Local\OriHallownest_0931_Play")){
    if(!gate.WaitOne(0))return 3;
    try{
     Check();
     if(verify)return 0;
     if(args.Length!=0)return 2;
     var log=At(@"OriLogs\Player-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".log");
     var info=new ProcessStartInfo(At("hollow_knight.exe"),mode+"-force-d3d11 -logFile \""+log+"\"");
     info.UseShellExecute=false;info.WorkingDirectory=root;
     using(var p=Process.Start(info)){
      p.WaitForExit();
      string issue=Diagnose(p.ExitCode,log);
      if(issue.Length!=0)MessageBox.Show(issue+"\n请保留本次日志，分享前请隐去个人目录。\n"+log,title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
      return p.ExitCode;
     }
    }finally{gate.ReleaseMutex();}
   }
  }catch(Exception ex){
   if(!verify)MessageBox.Show(ex.Message,title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
   return 1;
  }
 }
}

