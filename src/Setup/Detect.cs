using System;
using System.IO;
using Microsoft.Win32;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Globalization;
using System.Threading;
using System.IO.Compression;
using System.Threading.Tasks;

sealed class App {
 public string Name,Id,Build,Root,Manifest,Library;
 public string Data { get { return Path.Combine(Root,Id=="367520"?"hollow_knight_Data":"oriwotw_Data"); } }
}
sealed class Item {
 public string Kind,Name,Hash;
 public long Size;
 public Item(string line){
  string[] x=line.Split('\t');Kind=x[0];Name=x[1].Replace('/','\\');Size=long.Parse(x[2]);Hash=x[3];
 }
}
sealed partial class Setup {
 public const string Mod=@"hollow_knight_Data\Managed\Mods\OriInHallownest";
 public const string Label="Ori Hall 0931", Marker="OriHallownest/0.9.31/Steam/x64";
 static readonly StringComparer CI=StringComparer.OrdinalIgnoreCase;
 public readonly List<string> Libraries=new List<string>();
 public App Hollow,Ori;
 public string LastLog;
 public string Mode="";
 public Action<int,string> Report=delegate{};
 Stopwatch Clock=Stopwatch.StartNew();
 string LogId;
 object logGate=new object();
 List<Item> catalog=new List<Item>();
 Dictionary<string,Item> installed=new Dictionary<string,Item>(CI);
 public Dictionary<string,double> Times=new Dictionary<string,double>();
 public long Extracted;
 static Stream Resource(string key) {
  Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream(key);
  if(s==null)throw new InvalidDataException("安装包缺少组件 "+key);
  return s;
 }
 static void Require(bool ok,string reason){ if(!ok)throw new InvalidDataException(reason); }
 static string Safe(string root,string name) {
  Require(!string.IsNullOrEmpty(name)&&!Path.IsPathRooted(name)&&name.IndexOf(':')==-1&&!(name.Replace('/','\\').Split('\\').Any(x=>x==".."||x=="."||x=="")),"无效文件名 "+name);
  string p=Path.GetFullPath(Path.Combine(root,name));
  Require(p.StartsWith(Path.GetFullPath(root).TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase),"目标路径超出测试目录");
  return p;
 }
 static void Real(string path) {
  Require((File.GetAttributes(path)&FileAttributes.ReparsePoint)==0,"为保护现有文件，不能使用链接目录或文件\n"+path);
 }
 static string Hash(string path) {
  using(var sha=new SHA256CryptoServiceProvider())
  using(var fs=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,1024*512,FileOptions.SequentialScan)){
   return BitConverter.ToString(sha.ComputeHash(fs)).Replace("-","").ToLowerInvariant();
  }
 }
 static void Check(string dir,Item item,bool hash) {
  string path=Safe(dir,item.Name);
  var file=new FileInfo(path);
  Require(file.Exists&&file.Length==item.Size,"文件缺失或大小有变化\n"+path);
  Real(path);
  if(hash&&item.Hash!="-")Require(Hash(path)==item.Hash,"文件校验未通过\n"+path);
 }
 void NoGame(){
  foreach(var app in new[]{Hollow,Ori}){
   string name=app==Hollow?"hollow_knight":"oriwotw";
   string source=Path.Combine(app.Root,name+".exe");
   foreach(var proc in Process.GetProcessesByName(name))using(proc){
    string path;
    try{path=proc.MainModule.FileName;}catch(InvalidOperationException){continue;}
    catch(System.ComponentModel.Win32Exception){throw new IOException("无法核对游戏位置，请先退出游戏。");}
    if(CI.Equals(path,source))throw new IOException("请先退出正在运行的 Steam 游戏，再开始安装。");
   }
  }
 }
 // The 1.5.12620 Windows depot has 1,785 files. Only 1,783 are required.
 // The legacy Config.ini is user data and is absent from clean Steam installs.
 // Neither of the two informational text files participates in runtime checks.
 static readonly string[] OptionalNotes={
  @"hollow_knight_Data\Plugins\Steamworks.NET.txt",
  @"hollow_knight_Data\StreamingAssets\StreamingAssets.txt"
 };
 static bool IgnoreStock(Item x){
  return x.Kind=="stock"&&(CI.Equals(x.Name,@"hollow_knight_Data\Config.ini")||OptionalNotes.Contains(x.Name,CI));
 }
 public void StartLog(string mode){
  Choose(Parent);
  if(!Directory.Exists(Base))Directory.CreateDirectory(Base);
  Real(Base);
  string logs=Path.Combine(Base,"Logs");
  Directory.CreateDirectory(logs);Real(logs);
  LogId=Path.Combine(logs,DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));
  LastLog=LogId+".log";
  using(File.Open(LastLog,FileMode.CreateNew,FileAccess.Write)){}
  using(var reader=new StreamReader(Resource("files"),Encoding.UTF8)){
   string line;
   while((line=reader.ReadLine())!=null) {
    Item x=new Item(line);
    if(IgnoreStock(x))continue;
    catalog.Add(x);
    if(x.Kind!="ori")installed[x.Name]=x;
    if(x.Kind=="generate")Extracted+=x.Size;
   }
  }
  Require(catalog.Count(x=>x.Kind=="stock")==1783&&catalog.Count(x=>x.Kind=="generate")==21,"安装清单损坏");
  Write("Ori Hall 0931 0.9.31 | two motion profiles | "+mode+" | "+DateTime.Now.ToString("O"));
  Write("Target "+Final);
 }
 public void Write(string text) {
  if(LastLog!=null)lock(logGate)File.AppendAllText(LastLog,Clock.Elapsed.TotalSeconds.ToString("F3",CultureInfo.InvariantCulture)+"  "+text+"\r\n",Encoding.UTF8);
 }
 void Timed(string name,int percent,string label,Action action){
  Report(percent,label);Write("BEGIN "+name);
  var timer=Stopwatch.StartNew();action();timer.Stop();
  Times[name]=Math.Round(timer.Elapsed.TotalSeconds,3);
  Write("END "+name+" = "+Times[name]+" s");
 }
 static string Field(string text,string key){
  var m=Regex.Match(text,"\""+Regex.Escape(key)+"\"\\s+\"([^\"]*)\"",RegexOptions.IgnoreCase);
  return m.Success?m.Groups[1].Value.Replace(@"\\",@"\"):null;
 }
 void Library(string path) {
  if(String.IsNullOrWhiteSpace(path))return;
  path=Path.GetFullPath(path.Replace('/','\\')).TrimEnd('\\');
  if(Directory.Exists(Path.Combine(path,"steamapps"))&&!Libraries.Contains(path,CI))Libraries.Add(path);
 }
 void ScanSteam(){
  Libraries.Clear();
  var roots=new List<string>();
  foreach(string path in new string[]{@"HKEY_CURRENT_USER\Software\Valve\Steam",@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam",@"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam"}){
   foreach(string key in new string[]{"SteamPath","InstallPath"}) {
    string v=Registry.GetValue(path,key,null)as string;
    if(!string.IsNullOrEmpty(v))roots.Add(v);
   }
  }
  roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam"));
  foreach(string root in roots.Distinct(CI))Library(root);
  foreach(string root in Libraries.ToArray()){
   foreach(string vdf in new string[]{@"steamapps\libraryfolders.vdf",@"config\libraryfolders.vdf"}){
    var file=Path.Combine(root,vdf);if(!File.Exists(file))continue;
    foreach(string line in File.ReadLines(file)){
     var m=Regex.Match(line,"^\\s*\"(?:path|[0-9]+)\"\\s+\"([^\"]+)\"",RegexOptions.IgnoreCase);
     if(m.Success){
      var p=m.Groups[1].Value.Replace(@"\\",@"\");
      if(Path.IsPathRooted(p))Library(p);
     }
    }
   }
  }
  Write("Steam libraries "+String.Join(" | ",Libraries));
 }
 App Find(string appid,string name,string build,string exe){
  List<string> found=new List<string>();
  foreach(var lib in Libraries){
   string file=Path.Combine(lib,"steamapps","appmanifest_"+appid+".acf");
   if(!File.Exists(file))continue;
   string info=File.ReadAllText(file),sub=Field(info,"installdir"),id=Field(info,"appid"),ver=Field(info,"buildid"),state=Field(info,"StateFlags");
   if(id!=appid||String.IsNullOrEmpty(sub))continue;
   string dir=Safe(Path.Combine(lib,@"steamapps\common"),sub);
   found.Add(ver+" / "+dir);
   Write(name+" app="+id+" build="+ver+" state="+state+" "+dir);
   if(!SupportedBuild(ver,build)||state!="4"||!File.Exists(Path.Combine(dir,exe)))continue;
   Real(dir);
   Require(!dir.StartsWith(Base+"\\",StringComparison.OrdinalIgnoreCase)&&!Base.StartsWith(dir+"\\",StringComparison.OrdinalIgnoreCase),"安装目录与来源重叠。");
   return new App{Id=id,Name=name,Build=ver,Root=dir,Manifest=file,Library=lib};
  }
  throw new IOException(found.Count==0?"未找到 Steam 版《"+name+"》，请检查安装状态。":"《"+name+"》版本或更新状态不匹配，请使用 Steam 正式分支并更新至不低于构建 "+build+"。\n"+String.Join("\n",found));
 }
 public string HollowInput="",OriInput="";
 public string DiscoveryError="";
 public const string Help="在 Steam 库中右键游戏 → 管理 → 浏览本地文件。按 Alt+D、Ctrl+C 复制地址，粘贴到对应栏。";
 App Locate(string id,string name,string min,string exe,string path){
  if(String.IsNullOrWhiteSpace(path))return Find(id,name,min,exe);
  path=Environment.ExpandEnvironmentVariables(path.Trim().Trim('"').Trim());
  Require(Path.IsPathRooted(path)&&!path.StartsWith(@"\\"),"请填写《"+name+"》本机安装目录。");
  string dir=Path.GetFullPath(path);
  if(CI.Equals(Path.GetFileName(dir),exe))dir=Path.GetDirectoryName(dir);
  dir=dir.TrimEnd('\\');
  string data=Path.GetFileNameWithoutExtension(exe)+"_Data";
  if(CI.Equals(Path.GetFileName(dir),data))dir=Path.GetDirectoryName(dir);
  Require(Directory.Exists(dir)&&File.Exists(Path.Combine(dir,exe))&&File.Exists(Path.Combine(dir,data,"globalgamemanagers")),"《"+name+"》路径不正确，请选择包含 "+exe+" 的文件夹。");
  Real(dir);Real(Path.Combine(dir,exe));Real(Path.Combine(dir,data));Real(Path.Combine(dir,data,"globalgamemanagers"));
  Require(!dir.StartsWith(Base+"\\",StringComparison.OrdinalIgnoreCase)&&!Base.StartsWith(dir+"\\",StringComparison.OrdinalIgnoreCase)&&!CI.Equals(dir,Base),"来源和安装位置不能重叠。");
  var common=Directory.GetParent(dir);
  string mf=null,library=null,build=min;
  if(common!=null&&common.Parent!=null&&CI.Equals(common.Name,"common")&&CI.Equals(common.Parent.Name,"steamapps")){
   string file=Path.Combine(common.Parent.FullName,"appmanifest_"+id+".acf");
   if(File.Exists(file)){
    var info=File.ReadAllText(file);
    string ver=Field(info,"buildid");
    Require(Field(info,"appid")==id&&CI.Equals(Field(info,"installdir"),Path.GetFileName(dir))&&Field(info,"StateFlags")=="4"&&SupportedBuild(ver,min),"《"+name+"》清单与目录不匹配、版本过低或尚未更新完成。请在 Steam 检查安装状态。");
    mf=file;library=common.Parent.Parent.FullName;build=ver;
   }
  }
  if(mf==null){
   // With no manifest, only accept the tested layout. Inputs() and final fingerprints are still required.
   Write(name+" manual path without manifest; using tested file fingerprints.");
  }
  Write(name+" manual "+dir+" / "+(mf==null?"fingerprint check":build));
  return new App{Id=id,Name=name,Root=dir,Manifest=mf,Library=library,Build=build};
 }
 public void DiscoverPaths(){
  Hollow=null;Ori=null;DiscoveryError="";
  if(String.IsNullOrWhiteSpace(HollowInput)||String.IsNullOrWhiteSpace(OriInput)){
   try{ScanSteam();}catch(Exception e){Write("Auto detection failed: "+e.Message);}
  }
  try{Hollow=Locate("367520","空洞骑士","22529139","hollow_knight.exe",HollowInput);}
  catch(Exception e){DiscoveryError=e.Message;}
  try{Ori=Locate("1057090","精灵与萤火意志","5845748","oriwotw.exe",OriInput);}
  catch(Exception e){if(DiscoveryError=="")DiscoveryError=e.Message;}
 }
 public void Detect(){
  Timed("detection",3,"正在核对 Steam 游戏位置",delegate{
   DiscoverPaths();
   Require(Hollow!=null&&Ori!=null,DiscoveryError+"\n\n"+Help);
   Real(Hollow.Data);Real(Ori.Data);InspectGames();
  });
 }
}
