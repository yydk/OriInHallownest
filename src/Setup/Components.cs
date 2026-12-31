using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.IO.Compression;
using System.Net;
using System.Web.Script.Serialization;
using System.Linq;

sealed partial class Setup {
 const string API="moddingapi.v78.windows.zip";
 const string ApiHash="2215288bdff23f2cd5df4df1af81da09238c67bef4318ea61bc132523d19b4f0";
 const string Sound="vgmstream-win64.zip";
 const string SoundHash="692d45070852a35c1fa42726aa3c9de528e44eec925d37d99b1074256b99a229";
 const string ApiBase="https://github.com/hk-modding/api/releases/download/";
 const string SoundURL="https://github.com/vgmstream/vgmstream/releases/download/r2168/"+Sound;
 public class Archive { public string name {get;set;} public string digest {get;set;} }
 public class Release { public string tag_name {get;set;} public Archive[] assets {get;set;} }
 string sdk;
 static WebClient Client(){
  var c=new WebClient();
  c.Headers[HttpRequestHeader.UserAgent]="OriInHallownest-Installer/0.9.30";
  c.Encoding=Encoding.UTF8;
  return c;
 }
 string Fetch(string url,string filename,string sha) {
  string dest=Safe(scratch,filename),sidecar=Safe(ExeDir,filename);
  if(File.Exists(sidecar)){
   Real(sidecar);File.Copy(sidecar,dest,false);Write("Using adjacent "+filename);
  }else{
   Write("HTTPS "+url);
   try{using(var c=Client())c.DownloadFile(url,dest);}
   catch(WebException){throw new IOException("无法下载 "+filename+"。请检查 GitHub 连接，或按发布说明把官方 ZIP 原样放在安装器旁再重试。");}
  }
  Require(Hash(dest)==sha,"官方组件校验失败，请核对或重新下载 "+filename);
  return dest;
 }
 void Components(){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  string tag="1.5.12620-78",name=API,hash=ApiHash;
  if(GameVersion!="1.5.12620"){
   Release[] choices;
   try{
    using(var c=Client()){
     var raw=c.DownloadString("https://api.github.com/repos/hk-modding/api/releases?per_page=30");
     choices=new JavaScriptSerializer{MaxJsonLength=4194304}.Deserialize<Release[]>(raw);
    }
   }catch(Exception){throw new IOException("无法查询新版《空洞骑士》对应的官方 Modding API，请检查 GitHub 连接。");}
   hash=null;
   foreach(var item in choices){
    Match m=Regex.Match(item.tag_name??"","^"+Regex.Escape(GameVersion)+@"-([0-9]{2,5})$");
    if(!m.Success||int.Parse(m.Groups[1].Value)<78||item.assets==null)continue;
    string file="moddingapi.v"+m.Groups[1].Value+".windows.zip";
    var a=item.assets.FirstOrDefault(q=>q.name==file&&Regex.IsMatch(q.digest??"", "^sha256:[a-f0-9]{64}$"));
    if(a==null)continue;
    name=file;tag=item.tag_name;hash=a.digest.Substring(7);break;
   }
   Require(hash!=null,"尚未找到与游戏 "+GameVersion+" 匹配、可校验的 Windows Modding API。请等待接口更新。");
  }
  Write("API "+tag);
  sdk=Fetch(ApiBase+tag+"/"+name,name,hash);
  string vgm=Fetch(SoundURL,Sound,SoundHash),folder=Safe(Engine,"vgmstream");
  Directory.CreateDirectory(folder);
  using(var zip=new ZipArchive(File.OpenRead(vgm),ZipArchiveMode.Read)){
   foreach(var e in zip.Entries){
    if(e.Name=="vgmstream-cli.exe"||e.Name.EndsWith(".dll")||e.Name=="COPYING"){
     using(var input=e.Open())using(var target=File.Open(Safe(folder,e.Name),FileMode.CreateNew,FileAccess.Write))input.CopyTo(target);
    }
   }
  }
  Require(File.Exists(Safe(folder,"vgmstream-cli.exe")),"音频解码器文件不完整。");
 }
 void Record(string name,string kind){
  string path=Safe(stage,name);
  installed[name]=new Item(kind+"\t"+name+"\t"+new FileInfo(path).Length+"\t"+Hash(path));
 }
 void ApplyApi(){
  var found=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  using(var zip=new ZipArchive(File.OpenRead(sdk),ZipArchiveMode.Read)){
   foreach(var e in zip.Entries){
    if(!(e.Name.EndsWith(".dll")||e.Name.EndsWith(".xml")))continue;
    Require(e.FullName==e.Name&&found.Add(e.Name),"Modding API 文件布局异常。");
    string key=@"hollow_knight_Data\Managed\"+e.Name;
    string path=Safe(stage,key);
    if(File.Exists(path))Real(path);
    using(var src=e.Open())using(var dest=new FileStream(path,FileMode.Create,FileAccess.Write,FileShare.None))src.CopyTo(dest);
    Record(key,"api");
   }
  }
  foreach(var item in catalog.Where(x=>x.Kind=="stock"&&ApiProvides(x.Name)))
   Require(found.Contains(Path.GetFileName(item.Name))&&installed[item.Name].Kind=="api","已校验的社区接口缺少组件，安装已停止。\n"+item.Name);
  Require(found.Contains("Assembly-CSharp.dll")&&found.Contains("MMHOOK_Assembly-CSharp.dll")&&found.Contains("MMHOOK_TeamCherry.TK2D.dll"),"Modding API 缺少所需组件。");
 }
 void PrepareProfile(){
  foreach(var key in new[]{@"hollow_knight_Data\app.info",@"hollow_knight_Data\globalgamemanagers"}){
   string file=Safe(stage,key);
   Real(file);var data=File.ReadAllBytes(file);
   string text=Encoding.ASCII.GetString(data);
   string marker=key.EndsWith("app.info")?"Team Cherry\nHollow Knight":"Team Cherry\0\r\0\0\0Hollow Knight";
   int pos=text.IndexOf(marker,StringComparison.Ordinal);
   Require(pos>=0&&pos==text.LastIndexOf(marker,StringComparison.Ordinal)&&Label.Length==13,"游戏数据布局变化，无法建立独立存档。");
   Encoding.ASCII.GetBytes(Label).CopyTo(data,pos+marker.Length-13);
   File.WriteAllBytes(file,data);Record(key,"isolate");
  }
  Directory.CreateDirectory(Safe(stage,"OriSaves"));Directory.CreateDirectory(Safe(stage,"OriLogs"));
  ApplyApi();
  Unpack("payload",stage,false);
  foreach(var entry in catalog.Where(x=>x.Kind=="generate")){
   var dest=Safe(stage,entry.Name);
   File.Move(Safe(Engine,Path.GetFileName(dest)),dest);
  }
  var startup=new[]{"hollow_knight.exe","UnityPlayer.dll",@"hollow_knight_Data\globalgamemanagers",@"hollow_knight_Data\app.info",@"hollow_knight_Data\Managed\Assembly-CSharp.dll",@"hollow_knight_Data\Managed\MMHOOK_Assembly-CSharp.dll",Mod+@"\OriInHallownest.dll",Mod+@"\Moon45.native",Mod+@"\portable.flag",Mod+@"\run144.bin",Mod+@"\ori-bars152.bin"};
  File.WriteAllLines(Safe(stage,"launch.tsv"),startup.Select(k=>k+"\t"+installed[k].Hash),Encoding.ASCII);
  Record("launch.tsv","include");
  var receipt=installed.Values.Select(x=>x.Kind+"\t"+x.Name+"\t"+x.Size+"\t"+x.Hash);
  File.WriteAllLines(Safe(stage,"installation.tsv"),receipt,Encoding.UTF8);
  Write("Independent OriSaves, separate Unity profile. No imported saves.");
 }
 void ReadInstalled(){
  Real(Final);string p=Safe(Final,"installation.tsv");Real(p);
  Require(File.ReadAllText(Safe(Final,"OriInHallownest.install"))==Marker,"已有其他安装，未覆盖。");
  var used=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(string row in File.ReadAllLines(p)){
   var item=new Item(row);Safe(Final,item.Name);
   if(IgnoreStock(item))continue;
   Require(used.Add(item.Name)&&Regex.IsMatch(item.Hash,"^[a-f0-9]{64}$"),"安装记录有误。");
   if(!installed.ContainsKey(item.Name)||installed[item.Name].Kind=="stock")installed[item.Name]=item;
  }
  Require(used.SetEquals(installed.Keys)&&used.Contains("launch.tsv")&&used.Contains(@"hollow_knight_Data\Managed\MMHOOK_Assembly-CSharp.dll"),"安装记录不完整，未改动原文件。");
 }
}
