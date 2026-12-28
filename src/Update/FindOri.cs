using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.Windows.Forms;

sealed partial class Update {
 const string RunFile=Mod+"run144.bin";
 const string RunHash="b4909bd6436b1ddfa50e80c1577948bc649c99f01858d8651ee7441d0aad0eed";
 bool interactive;
 readonly List<string> Libraries=new List<string>();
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
 }
 byte[] ReadFrom(string dir,string rig){
  string data=Path.Combine(dir,"oriwotw_Data");
  Require(File.Exists(Path.Combine(dir,"oriwotw.exe"))&&Directory.Exists(data),"请选择《精灵与萤火意志》的游戏目录。");
  Real(dir);Real(data);
  foreach(var file in new[]{"sharedassets1.assets","resources.assets"})Real(Path.Combine(data,file));
  var b=Backwards.Read(data,rig);
  Require(Digest(b)==RunHash,"游戏文件版本与动作不匹配。");
  return b;
 }
 byte[] ReadMotion(string rig){
  const string help="需要从本机 Steam 版《精灵与萤火意志》补充四段动作。请核对安装位置和版本。";
  string error="";
  try{ScanSteam();}catch(IOException ex){error=ex.Message;}catch(UnauthorizedAccessException ex){error=ex.Message;}
  foreach(string library in Libraries){
   try{
    string acf=Path.Combine(library,@"steamapps\appmanifest_1057090.acf");
    if(!File.Exists(acf))continue;
    string info=File.ReadAllText(acf),name=Field(info,"installdir");
    long version;
    if(Field(info,"appid")!="1057090"||Field(info,"StateFlags")!="4"||
       !long.TryParse(Field(info,"buildid"),out version)||version<5845748||
       String.IsNullOrWhiteSpace(name)||name=="."||name==".."||name.IndexOfAny(Path.GetInvalidFileNameChars())>=0)continue;
    return ReadFrom(Path.Combine(library,@"steamapps\common",name),rig);
   }catch(IOException ex){error=ex.Message;}catch(UnauthorizedAccessException ex){error=ex.Message;}
    catch(InvalidDataException ex){error=ex.Message;}
  }
  if(!interactive)throw new IOException(help+"\n"+error);
  using(var dlg=new OpenFileDialog()){
   dlg.Title="请选择 Steam 版《精灵与萤火意志》的 oriwotw.exe";
   dlg.Filter="精灵与萤火意志|oriwotw.exe";dlg.RestoreDirectory=true;
   if(dlg.ShowDialog()!=DialogResult.OK)throw new IOException("已取消，未修改游戏文件。");
   return ReadFrom(Path.GetDirectoryName(dlg.FileName),rig);
  }
 }
}
