using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;

sealed partial class Setup {
 public const string FolderName="OriHallownest-0.9.30";
 public static string Parent=DefaultParent();
 public static string Base {get{return Path.Combine(Parent,FolderName);}}
 public static string Final {get{return Path.Combine(Base,"Game");}}
 public static string ExeDir {get{return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);}}
 public static bool Usable(string s){
  return !String.IsNullOrWhiteSpace(s)&&s.Length<=70&&Path.IsPathRooted(s)&&s.All(c=>c>=32&&c<=126)&&
   !s.StartsWith(@"\\")&&!s.Contains("%")&&!s.Contains("#")&&!s.Contains("?")&&
   !s.Split('\\','/').Any(t=>String.Equals(t,"steamapps",StringComparison.OrdinalIgnoreCase));
 }
 public static void Choose(string folder){
  if(!Usable(folder)||!Directory.Exists(folder))throw new IOException("请选择本机已有的英文目录，长度不超过 70 个字符，避开 Steam 游戏库。");
  folder=Path.GetFullPath(folder);
  if(String.Equals(Path.GetFileName(folder.TrimEnd('\\')),FolderName,StringComparison.OrdinalIgnoreCase))folder=Directory.GetParent(folder).FullName;
  Require(Usable(folder),"请选择简短的英文目录。");
  var d=new DriveInfo(Path.GetPathRoot(folder));
  Require(d.DriveType==DriveType.Fixed&&d.DriveFormat!="FAT32","请使用本机固定磁盘上的 NTFS 或 exFAT 目录。");
  for(var p=new DirectoryInfo(folder);p!=null;p=p.Parent)Real(p.FullName);
  if(Directory.Exists(Path.Combine(folder,FolderName)))Real(Path.Combine(folder,FolderName));
  Parent=folder;
 }
 static string DefaultParent(){
  var dest=new List<string>();
  var local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
  string sys=Path.GetPathRoot(local);
  var roots=DriveInfo.GetDrives().Where(d=>d.DriveType==DriveType.Fixed&&d.IsReady).Select(d=>d.RootDirectory.FullName).ToList();
  string preferred=Path.GetPathRoot(ExeDir);
  if(!String.Equals(sys,preferred,StringComparison.OrdinalIgnoreCase)&&roots.Contains(preferred,StringComparer.OrdinalIgnoreCase))dest.Add(preferred);
  dest.AddRange(roots.Where(d=>!String.Equals(d,sys,StringComparison.OrdinalIgnoreCase)));
  dest.Add(local);dest.Add(sys);
  foreach(var p in dest)if(Usable(p)&&File.Exists(Path.Combine(p,FolderName,@"Game\OriInHallownest.install")))return p;
  foreach(var p in dest)if(Usable(p)&&new DriveInfo(Path.GetPathRoot(p)).AvailableFreeSpace>=7L*1024*1024*1024)return p;
  return Usable(local)?local:sys;
 }
 public string GameVersion,EngineVersion;
 public bool HigherHK,HigherOri;
 public static bool SupportedBuild(string ver,string min) {
  long actual,baseVersion;
  return long.TryParse(ver,out actual)&&long.TryParse(min,out baseVersion)&&actual>=baseVersion;
 }
 static bool NewGameVersion(string version){
  Version v;
  return Version.TryParse(version,out v)&&v>=new Version(1,5,12620)&&v.Major==1;
 }
 void InspectGames(){
  byte[] h=File.ReadAllBytes(Path.Combine(Hollow.Data,"globalgamemanagers"));
  var data=Encoding.ASCII.GetString(h,0,Math.Min(h.Length,32768));
  EngineVersion=Regex.Match(data,@"\b6000\.[0-9]+\.[0-9]+[a-z][0-9]+\b").Value;
  var version=Regex.Matches(data,@"\x00\x00\x00(1\.\d+\.\d{4,}(?:\.\d+)?)\x00").Cast<Match>().Select(x=>x.Groups[1].Value).Distinct().ToList();
  Require(version.Count==1&&NewGameVersion(version[0])&&EngineVersion.Length>0,"需要 Steam 正式版《空洞骑士》1.5.12620 或更高的兼容 Unity 6 版本。请在 Steam 中更新游戏。");
  GameVersion=version[0];HigherHK=Hollow.Build!="22529139"||GameVersion!="1.5.12620";HigherOri=Ori.Build!="5845748";
  Write("HK "+GameVersion+" / Unity "+EngineVersion+" / Ori Steam "+Ori.Build);
 }
 // ApplyApi requires these entries in a verified archive before any
 // installation can be committed. Never stage a third-party patched copy.
 const string ManagedDir=@"hollow_knight_Data\Managed\";
 bool ApiProvides(string key){
  return CI.Equals(key,ManagedDir+"Assembly-CSharp.dll")||
         (GameVersion=="1.5.12620"&&CI.Equals(key,ManagedDir+"TeamCherry.Localization.dll"));
 }
 // Do not treat the known v78 companion files as new game assemblies.
 // Unexpected files on a future game build still require a layout review.
 static readonly HashSet<string> ApiCompanions=new HashSet<string>(StringComparer.OrdinalIgnoreCase){
  "MMHOOK_Assembly-CSharp.dll",
  "MMHOOK_PlayMaker.dll",
  "MMHOOK_TeamCherry.BuildBot.dll",
  "MMHOOK_TeamCherry.Cinematics.dll",
  "MMHOOK_TeamCherry.Localization.dll",
  "MMHOOK_TeamCherry.NestedFadeGroup.dll",
  "MMHOOK_TeamCherry.SharedUtils.dll",
  "MMHOOK_TeamCherry.TK2D.dll",
  "Mono.Cecil.Mdb.dll",
  "Mono.Cecil.Pdb.dll",
  "Mono.Cecil.Rocks.dll",
  "Mono.Cecil.dll",
  "MonoMod.Backports.dll",
  "MonoMod.Core.dll",
  "MonoMod.ILHelpers.dll",
  "MonoMod.RuntimeDetour.dll",
  "MonoMod.Utils.dll",
  "System.ValueTuple.dll",
  "unityscenerepacker.dll"
 };
 void Inputs(){
  foreach(Item x in catalog){
   if(x.Kind=="ori"){
    if(!HigherOri)Check(Ori.Data,x,true);
    else{
     string p=Safe(Ori.Data,x.Name);Require(File.Exists(p),"新版奥日资源布局有变化，请等待兼容更新。\n"+x.Name);Real(p);
    }
   }
   if(x.Kind=="stock"){
    string key=x.Name;
    if(ApiProvides(key)){
     string path=Safe(Hollow.Root,key);
     Require(File.Exists(path),"游戏必要文件缺失，请在 Steam 验证游戏文件。\n"+key);
     Real(path);
     Write("Using verified API in the new copy for "+key);
     continue;
    }
    if(HigherHK){
     var file=new FileInfo(Safe(Hollow.Root,key));
     Require(file.Exists,"新版游戏的文件布局已变动，请等待适配。\n"+key);
     Real(file.FullName);x.Size=file.Length;x.Hash="-";
    }else{
     bool critical=key=="hollow_knight.exe"||key=="UnityPlayer.dll"||key.EndsWith(@"\globalgamemanagers")||key.EndsWith(@"\app.info")||key.EndsWith(@"\Assembly-CSharp.dll")||key.EndsWith(@"\TeamCherry.Localization.dll");
     Check(Hollow.Root,x,critical);
    }
   }
  }
  Require(File.ReadAllText(Path.Combine(Hollow.Data,"app.info"))=="Team Cherry\nHollow Knight","请使用 Steam 官方干净本体。");
  // The source is read-only. CopyStock selects individual paths and never
  // walks Managed\Mods. The validated API supplies its own assemblies.
  if(Directory.Exists(Path.Combine(Hollow.Data,@"Managed\Mods"))||
     File.Exists(Path.Combine(Hollow.Data,@"Managed\MMHOOK_Assembly-CSharp.dll")))
    Write("Existing MODs or interface detected. Keeping them in the source only.");
  if(HigherHK) {
   // Avoid an incomplete copy when a future build changes the asset layout.
   foreach(string p in Directory.GetFiles(Hollow.Data)){
    string n=Path.GetFileName(p);
    if(n.StartsWith("level")||n.EndsWith(".assets")||n.EndsWith(".resS")||n.EndsWith(".resource"))
     Require(installed.ContainsKey(@"hollow_knight_Data\"+n),"游戏增加了资源文件，需更新安装清单。");
   }
   foreach(string p in Directory.GetFiles(Path.Combine(Hollow.Data,"Managed"),"*.dll"))
    Require(installed.ContainsKey(ManagedDir+Path.GetFileName(p))||ApiCompanions.Contains(Path.GetFileName(p)),"游戏程序集出现变化，需更新适配。\n"+Path.GetFileName(p));
  }
 }
}
