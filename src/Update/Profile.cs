using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Text.RegularExpressions;

sealed partial class Update {
 const string Title="奥日×空洞 · 升级到 0.9.31";
 const string Entry="Play.exe",Subfolder="Game",Identify="OriInHallownest.install";
 const string Guide="支持 0.9.19、0.9.20、0.9.21、0.9.22、0.9.23、0.9.24、0.9.25、0.9.26、0.9.27、0.9.28、0.9.29、0.9.30 一键安装版。0.9.28 至 0.9.30 沿用已校验的血条，更早版本需要本机 Steam 版《精灵与萤火意志》。\n请在下一步选择平时用来启动 MOD 的 Game\\Play.exe。\n也可将本程序放到 Play.exe 旁边再双击。";
 const string Help="请使用原版一键安装程序创建的独立副本。若是 0.9.18 或更早的手动版，请另行完整安装，保留并备份旧档。";
 const string Done="仍从原来的 Game\\OriSaves 读取进度，四个槽位均保留。";
 const string Launch="launch.tsv",Receipt="installation.tsv";
 static readonly string[] Locks={ "OriHallownest_Update",
  "OriHallownest_0919_Play","OriHallownest_0920_Play","OriHallownest_0921_Play","OriHallownest_0922_Play","OriHallownest_0923_Play","OriHallownest_0924_Play","OriHallownest_0925_Play","OriHallownest_0926_Play","OriHallownest_0927_Play","OriHallownest_0928_Play","OriHallownest_0929_Play","OriHallownest_0930_Play","OriHallownest_0931_Play",
  "OriHallownest_0919_Install","OriHallownest_0920_Install","OriHallownest_0921_Install","OriHallownest_0922_Install","OriHallownest_0923_Install","OriHallownest_0924_Install","OriHallownest_0925_Install","OriHallownest_0926_Install","OriHallownest_0927_Install","OriHallownest_0928_Install","OriHallownest_0929_Install","OriHallownest_0930_Install","OriHallownest_0931_Install"};
 static readonly string[] Startup={"hollow_knight.exe","UnityPlayer.dll",@"hollow_knight_Data\globalgamemanagers",App,Core,
  @"hollow_knight_Data\Managed\MMHOOK_Assembly-CSharp.dll",Dll,Mod+"Moon45.native",Flag};
 static void ErrorIf(bool bad,string name){Require(!bad,"程序文件与标准安装记录不符，已停止更新。\n"+name);}
 static byte[] Lines(string[] rows,bool bom){
  var bytes=Encoding.UTF8.GetBytes(String.Join("\r\n",rows)+"\r\n");
  return bom?Encoding.UTF8.GetPreamble().Concat(bytes).ToArray():bytes;
 }
 void Inspect(){
  Require(Directory.Exists(PathOf("OriSaves"))&&Directory.Exists(PathOf("OriLogs")),"独立目录不完整。");
  string id=TextOf(Identify);
  detected=Versions.Keys.SingleOrDefault(v=>id=="OriHallownest/"+v+"/Steam/x64");
  Require(detected!=null,"无法识别安装版本，已停止更新。");
  var pair=Versions[detected];
  ErrorIf(Hash(PathOf(Entry))!=pair[0],Entry);
  ErrorIf(Hash(PathOf(Dll))!=pair[1],Dll);
  ErrorIf(TextOf(Flag)!="Little Spirit "+detected+"\r\n",Flag);
  string profile=TextOf(App);
  // Prior upgrades retain the original profile. Do not accept a
  // future or unknown profile. Both receipts must still match it.
  ErrorIf(!Versions.Keys.Any(v=>new Version(v)<=new Version(detected)&&
      profile=="Team Cherry\nOri Hall "+v.Replace(".","")),App);

  string[] launch=File.ReadAllLines(PathOf(Launch),Encoding.ASCII);
  bool hasBars=detected=="0.9.28"||detected=="0.9.29"||detected=="0.9.30"||detected==Current;
  bool hasRun=detected=="0.9.26"||detected=="0.9.27"||hasBars;
  string[] startup=hasRun?Startup.Concat(new[]{RunFile}).ToArray():Startup;
  if(hasBars)startup=startup.Concat(new[]{Bars}).ToArray();
  ErrorIf(launch.Length!=startup.Length,Launch);
  var checkedHashes=new Dictionary<string,string>(CI);
  for(int i=0;i<launch.Length;++i){
   string key=startup[i],hash=Hash(PathOf(key));
   ErrorIf(launch[i]!=key+"\t"+hash,key);
   checkedHashes.Add(key,hash);
  }
  // Read filenames in the receipt as data. Never resolve an arbitrary path from it.
  var indexes=new Dictionary<string,int>(CI);
  string[] receipt=File.ReadAllLines(PathOf(Receipt),Encoding.UTF8);
  for(int i=0;i<receipt.Length;++i){
   string[] r=receipt[i].Split('\t');long len;
   ErrorIf(r.Length!=4||indexes.ContainsKey(r[1])||!long.TryParse(r[2],out len)||
    !Regex.IsMatch(r[3],"^[a-f0-9]{64}$"),Receipt);
   indexes.Add(r[1],i);
  }
  ErrorIf(indexes.Count<1800,Receipt);
  bool hasEditor=detected=="0.9.25"||hasRun;
  bool hasMotion=detected=="0.9.24"||hasEditor;
  ErrorIf(indexes.ContainsKey(Bars)!=hasBars,Bars);
  ErrorIf(indexes.ContainsKey(RunFile)!=hasRun,RunFile);
  ErrorIf(indexes.ContainsKey(Motion)!=hasMotion,Motion);
  ErrorIf(indexes.ContainsKey(Editor)!=hasEditor,Editor);
  var expected=startup.Concat(new[]{Entry,Identify,Launch});
  if(hasMotion)expected=expected.Concat(new[]{Motion});
  if(hasEditor)expected=expected.Concat(new[]{Editor});
  foreach(string key in expected){
   ErrorIf(!indexes.ContainsKey(key),Receipt);
   var r=receipt[indexes[key]].Split('\t');string hash;
   if(!checkedHashes.TryGetValue(key,out hash))hash=Hash(PathOf(key));
   ErrorIf(r[3]!=hash||r[2]!=new FileInfo(PathOf(key)).Length.ToString(),key);
  }
  foreach(var item in Runtime){
   string key=Mod+item.Key;
   ErrorIf(!indexes.ContainsKey(key),key);
   string[] r=receipt[indexes[key]].Split('\t');
   ErrorIf(r[3]!=item.Value||r[2]!=new FileInfo(PathOf(key)).Length.ToString(),key);
  }
  if(hasRun)Require(checkedHashes[RunFile]==RunHash,"后撤冲刺动作文件校验失败。");
  if(hasBars)Require(checkedHashes[Bars]==BarsHash&&receipt[indexes[Bars]].StartsWith("generate\t",StringComparison.Ordinal),"血条资源校验失败。");
  if(detected==Current){
   Require(Hash(PathOf(Editor))==Digest(Resource("editor")),"参数调整工具校验失败。");
   Require(Hash(PathOf(Motion))==Digest(Resource("motion")),"测试版入口校验失败。");
   return;
  }
  if(hasMotion){
   string priorMotion=detected=="0.9.30"?"75efbf753d16e704100ef6abd6c925dce5b687cdaac75b1987a78096d572fda3":
      detected=="0.9.29"?"46ed665dd4e90d22b51d95658044ab6554ae8aa47707b3a14fc4f24e7b4e1db0":
      hasBars?"840ee35eaf3c47651b11812f06d67ccd41d86fb193e71e88e9d4e7651c8390ad":
      detected=="0.9.27"?"6586d79af5d8380fe759886bcf5ef56181b0d0c80bed3a04076088b85f07a43b":hasRun?"30233e467fa9fdfef9f4941056eaa61572b50d04256cfdeacd0b5e5c511f57c1":
      hasEditor?"5fd5ab469b8589c815c61ce2bac2b07f3265de043b268ad6c3a410807a0763b1":"2ce23a2847038cc39b7f492db7cebcfe412c1ca98a4478dbce6efa15cc05084b";
   ErrorIf(Hash(PathOf(Motion))!=priorMotion,Motion);
   Plan(Motion,Resource("motion"));
  }else PlanNew(Motion,"motion");
  if(hasEditor){
   string priorEditor=detected=="0.9.30"?"0bc873a171edb86ff9e4963d09b4e4d600ede514ca626943c375aaa28610f9a6":
      detected=="0.9.29"?"ab1c908baf37ec2f2947226864805adbdee0ac8f0f5c998c63a8f0f882957b31":
      hasBars?"b09ba8d1fa4542ced5dcde2cdc21b6b847f9d7882b6a175eb7db7442ae53b5f7":
      detected=="0.9.27"?"4b7d7a2956c3a6c9b9d3f1b7d96556737f83a025ddd07b5c83b1ce661727b53c":hasRun?"18f65ad1ec4188f9b3d814247e5287ca99f979484e6f3b5e69fe2075befc12b2":
      "caca8c79b5b5689057c2cade886246fe016927cd5e794147e2270df2ffae9918";
   ErrorIf(Hash(PathOf(Editor))!=priorEditor,Editor);
   Plan(Editor,Resource("editor"));
  }else PlanNew(Editor,"editor");
  if(!hasBars)CheckFree(Bars);
  string rig=null;
  if(!hasRun){
   CheckFree(RunFile);rig=PathOf(Mod+"ori.bin");
   ErrorIf(Hash(rig)!=Runtime["ori.bin"],Mod+"ori.bin");
  }
  // Inspection and --check never unpack tools or change the installation.
  // After confirmation, validate all newly generated assets before Apply.
  complete=delegate{
   string source=hasBars?null:LocateSource();
   if(!hasRun){
    byte[] tracks=Backwards.Read(source,rig);
    Require(tracks.Length==359750&&Digest(tracks)==RunHash,"后撤冲刺动作校验失败。请核对《精灵与萤火意志》的游戏版本。");
    order.Add(RunFile);after.Add(RunFile,tracks);
    launch=launch.Concat(new[]{RunFile+"\t"+RunHash}).ToArray();
   }
   if(!hasBars){
    byte[] bars=ReadBars(source);
    order.Add(Bars);after.Add(Bars,bars);
    launch=launch.Concat(new[]{Bars+"\t"+BarsHash}).ToArray();
   }
   Plan(Entry,Resource("play"));
   Plan(Dll,Resource("mod"));
   Plan(Flag,Encoding.ASCII.GetBytes("Little Spirit "+Current+"\r\n"));
   foreach(var key in new[]{Dll,Flag})launch[Array.IndexOf(Startup,key)]=key+"\t"+Digest(after[key]);
   Plan(Launch,Lines(launch,false));
   byte[] marker=Encoding.ASCII.GetBytes("OriHallownest/"+Current+"/Steam/x64");
   foreach(string key in order.Where(NewFile)){
    indexes.Add(key,receipt.Length);
    Array.Resize(ref receipt,receipt.Length+1);
    receipt[receipt.Length-1]=((key==RunFile||key==Bars)?"generate":"include")+"\t"+key+"\t";
   }
   foreach(var key in order.Concat(new[]{Identify})){
    int i=indexes[key];byte[] data=key==Identify?marker:after[key];
    string kind=(key==RunFile||key==Bars)?"generate":"include";
    ErrorIf(!receipt[i].StartsWith(kind+"\t"+key+"\t",StringComparison.Ordinal),key);
    receipt[i]=kind+"\t"+key+"\t"+data.Length+"\t"+Digest(data);
   }
   Plan(Receipt,Lines(receipt,true));
   Plan(Identify,marker);
   ErrorIf(Digest(after[Entry])!=Versions[Current][0]||Digest(after[Dll])!=Versions[Current][1],"更新包");
  };
 }
}