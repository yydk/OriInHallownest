using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Windows.Forms;

[assembly:AssemblyVersion("0.9.31.0")]
[assembly:AssemblyTitle("奥日×空洞 0.9.31 更新")]
sealed partial class Update {
 const string Mod=@"hollow_knight_Data\Managed\Mods\OriInHallownest\";
 const string Dll=Mod+"OriInHallownest.dll", Flag=Mod+"portable.flag";
 const string App=@"hollow_knight_Data\app.info", Core=@"hollow_knight_Data\Managed\Assembly-CSharp.dll";
 const string Current="0.9.31";
 static readonly StringComparer CI=StringComparer.OrdinalIgnoreCase;
 readonly string root;
 readonly List<string> order=new List<string>();
 readonly Dictionary<string,byte[]> before=new Dictionary<string,byte[]>(CI),after=new Dictionary<string,byte[]>(CI);
 readonly List<Mutex> gates=new List<Mutex>();
 string detected,backup;
 static void Require(bool ok,string msg){if(!ok)throw new InvalidDataException(msg);}
 static void Real(string f){
  Require((File.GetAttributes(f)&FileAttributes.ReparsePoint)==0,"请使用独立的实体目录，不能通过链接更新。");
 }
 Update(string input){
  root=Path.GetFullPath(input).TrimEnd('\\');
  Require(!root.StartsWith(@"\\")&&root.Length>3&&Directory.Exists(root),"请在本机选择已经安装的游戏目录。");
  for(var d=new DirectoryInfo(root);d!=null;d=d.Parent){
   Real(d.FullName);
   Require(!CI.Equals(d.Name,"steamapps")&&!CI.Equals(d.Name,"OriSaves")&&
    !CI.Equals(d.Name,"Saves"),"请选择独立安装目录，避开 Steam 游戏库和存档目录。");
  }
 }
 // Only program-owned names and a fixed list of runtime files reach the filesystem.
 string PathOf(string key){
  string path=root;
  foreach(string piece in key.Split('\\')){
   Require(piece.Length!=0&&piece!="."&&piece!=".."&&piece.IndexOfAny(Path.GetInvalidFileNameChars())<0,"程序文件名异常。");
   path=Path.Combine(path,piece);Real(path);
  }
  return path;
 }
 static string Hex(byte[] hash){return BitConverter.ToString(hash).Replace("-","").ToLowerInvariant();}
 static string Digest(byte[] data){using(var h=SHA256.Create())return Hex(h.ComputeHash(data));}
 static string Hash(string file){
  using(var h=SHA256.Create())using(var s=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read,262144,FileOptions.SequentialScan))return Hex(h.ComputeHash(s));
 }
 static byte[] Resource(string key){
  using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(key))
  using(var ms=new MemoryStream()){s.CopyTo(ms);return ms.ToArray();}
 }
 byte[] Read(string key){
  string f=PathOf(key);Require(new FileInfo(f).Length<=4194304,"程序文件大小异常，已停止更新。");
  return File.ReadAllBytes(f);
 }
 string TextOf(string key){
  using(var s=new StreamReader(new MemoryStream(Read(key)),new UTF8Encoding(false,true)))return s.ReadToEnd();
 }
 const string Motion="完全奥日手感还原测试版.exe";
 const string Editor="奥日参数调整.exe";
 bool NewFile(string key){return !before.ContainsKey(key);}
 void CheckFree(string key){
  var name=Path.Combine(root,key);
  Require(!File.Exists(name)&&!Directory.Exists(name),"以下文件名已被占用，请先核对该文件。\n"+key);
 }
 void PlanNew(string key,string resource){
  CheckFree(key);order.Add(key);after.Add(key,Resource(resource));
 }
 void Plan(string key,byte[] data){
  order.Add(key);before.Add(key,Read(key));after.Add(key,data);
 }
 static void WriteNew(string path,byte[] bytes){
  using(var s=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
   s.Write(bytes,0,bytes.Length);s.Flush(true);
  }
  Require(Hash(path)==Digest(bytes),"写入校验失败。");
 }
 static void Idle(){
  foreach(var p in Process.GetProcessesByName("hollow_knight"))using(p)throw new IOException("《空洞骑士》还在运行，请先退出游戏。");
 }
 void Lock(){
  foreach(string id in Locks){
   var gate=new Mutex(false,@"Local\"+id);
   bool ok=false;try{ok=gate.WaitOne(0);}catch(AbandonedMutexException){ok=true;}
   if(!ok){gate.Dispose();throw new IOException("请先退出游戏、启动器和其他安装或更新程序。");}
   gates.Add(gate);
  }
  Idle();
 }
 void Release(){
  foreach(var m in gates){m.ReleaseMutex();m.Dispose();}
 }
 void CheckFiles(){
  foreach(string key in order){
   if(NewFile(key)){CheckFree(key);continue;}
   Require(Hash(PathOf(key))==Digest(before[key]),"程序文件已变化，请重新打开更新器。");
   using(var f=new FileStream(PathOf(key),FileMode.Open,FileAccess.ReadWrite,FileShare.None)){}
  }
 }
 void Apply(){
  Idle();CheckFiles();
  string id=Guid.NewGuid().ToString("N").Substring(0,10);
  backup=Path.Combine(root,"OriUpdate-"+detected+"-"+id);
  Require(!Directory.Exists(backup),"备份目录被占用。");
  Directory.CreateDirectory(backup);Real(backup);
  var journal=new StringBuilder();
  foreach(string key in order){
   string name=Path.GetFileName(key);
   WriteNew(Path.Combine(backup,name+".new"),after[key]);
   if(NewFile(key))journal.AppendLine("created\t"+key+"\t"+Digest(after[key]));
   else journal.AppendLine(name+".prev\t"+key+"\t"+Digest(before[key]));
  }
  WriteNew(Path.Combine(backup,"original.tsv"),Encoding.UTF8.GetBytes(journal.ToString()));
  CheckFiles();Idle();
  var moved=new List<string>();
  try{
   foreach(string key in order){
    string where=NewFile(key)?Path.Combine(root,key):PathOf(key),stem=Path.Combine(backup,Path.GetFileName(key));
    Real(backup);
    if(NewFile(key)){
     CheckFree(key);
     File.Move(stem+".new",where);moved.Add(key);
     Require(Hash(PathOf(key))==Digest(after[key]),"新入口校验失败。");
     continue;
    }
    Require(Hash(where)==Digest(before[key]),"原文件发生变化。");
    File.Move(where,stem+".prev");moved.Add(key);
    File.Move(stem+".new",where);
    Require(Hash(PathOf(key))==Digest(after[key]),"更新结果校验失败。");
   }
   var check=new Update(root);
   check.Inspect();
   Require(check.detected==Current,"版本校验失败。");
  }catch(Exception ex){
   bool restored=true;
   moved.Reverse();
   foreach(string key in moved)try{
    string where=Path.Combine(root,key),stem=Path.Combine(backup,Path.GetFileName(key));
    Real(backup);Real(Path.GetDirectoryName(where));
    if(File.Exists(where)){
     Require(Hash(PathOf(key))==Digest(after[key]),"文件被占用。");
     File.Move(where,stem+".failed");
    }
    if(NewFile(key))continue;
    File.Move(stem+".prev",where);
    Require(Hash(PathOf(key))==Digest(before[key]),"还原失败。");
   }catch{restored=false;}
   throw new IOException(ex.Message+(restored?"\n原程序文件已恢复。":"\n程序文件未能完全恢复，请保留备份目录并停止启动游戏。")+"\n"+backup);
  }
 }
 static string Choose(){
  string here=Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
  foreach(string path in new[]{here,Path.Combine(here,Subfolder)})
   if(File.Exists(Path.Combine(path,Entry))&&File.Exists(Path.Combine(path,Identify)))return path;
  MessageBox.Show(Guide,Title,MessageBoxButtons.OK,MessageBoxIcon.Information);
  using(var dlg=new OpenFileDialog()){
   dlg.Title="请选择原来的 "+Entry;dlg.Filter=Entry+"|"+Entry;
   dlg.CheckFileExists=true;dlg.RestoreDirectory=true;
   if(dlg.ShowDialog()!=DialogResult.OK)return null;
   Require(CI.Equals(Path.GetFileName(dlg.FileName),Entry),"请选择 "+Entry);
   return Path.GetDirectoryName(dlg.FileName);
  }
 }
 [STAThread]static int Main(string[] args){
  bool ui=args.Length==0;
  if(!ui&&(args.Length!=2||(args[0]!="--check"&&args[0]!="--apply")))return 2;
  try{
   if(ui)Application.EnableVisualStyles();
   string dir=ui?Choose():args[1];
   if(dir==null)return 0;
   var p=new Update(dir);
   try{
    p.interactive=ui;p.Lock();p.Inspect();
    if(p.detected==Current){
     if(ui)MessageBox.Show("已是 "+Current+"，无需重复升级。\n"+p.root,Title);
     return 0;
    }
    if(!ui&&args[0]=="--check")return 0;
    if(ui&&MessageBox.Show("将 "+p.detected+" 升级到 "+Current+"\n"+p.root+
     "\n\n两个入口都优化了锤炮切，修复光剑击中不可借力的荆棘时错误刷新空中行动次数的问题。\n"+
     (p.detected=="0.9.28"||p.detected=="0.9.29"||p.detected=="0.9.30"?"沿用已校验的血条资源。":"本次需要从本机 Steam 版《精灵与萤火意志》提取血条。")+
     "保留原有存档、按键和调参。\n\n确认升级这份游戏吗？",Title,
     MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return 0;
    p.complete();p.Apply();
    if(ui)MessageBox.Show("已升级至 "+Current+"。兼容手感测试版使用 "+Entry+"，另有 "+Motion+" 和 "+Editor+"。\n"+
      Done+"\n\n原程序文件已备份到\n"+p.backup,Title,MessageBoxButtons.OK,MessageBoxIcon.Information);
    return 0;
   }finally{p.Release();}
  }catch(Exception e){
   string msg=e.Message+"\n\n"+Help;
   if(ui)MessageBox.Show(msg,Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
   else Console.Error.WriteLine(msg);
   return 1;
  }
 }
}