using System;
using System.Text;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;

namespace OriHall {
internal sealed class Profile {
 internal const string Motion="完全奥日手感还原测试版.exe",Mod=@"hollow_knight_Data\Managed\Mods\OriInHallownest";
 internal const string Version="0.9.25",Tuning="tuning.txt",Damage=DamageOptions81.FileName;
 internal readonly string game,dir;
 internal readonly string[] original;
 internal readonly Parameters138[] feel,initial;
 internal readonly DamageOptions81 damage,prior;
 readonly Dictionary<string,byte[]> snapshot=new Dictionary<string,byte[]>();
 static readonly UTF8Encoding utf8=new UTF8Encoding(false,true);
 static string Plain(string s){return s.TrimStart('\uFEFF');}
 static void CheckPath(string path){
  for(string p=Path.GetFullPath(path);!String.IsNullOrEmpty(p);p=Path.GetDirectoryName(p)){
   if((File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw new IOException("请选择实际安装目录，不能使用链接路径。");
  }
 }
 internal static string Locate(string root){
  if(File.Exists(Path.Combine(root,"OriInHallownest.install")))return root;
  return Path.Combine(root,"Game");
 }
 void Verify(){
  string marker=Path.Combine(game,"OriInHallownest.install");
  string flag=Path.Combine(dir,"portable.flag");
  if(!File.Exists(marker)||!File.Exists(flag)||!File.Exists(Path.Combine(game,"Play.exe"))||
     !File.Exists(Path.Combine(game,Motion))||!File.Exists(Path.Combine(dir,"OriInHallownest.dll"))||
     File.ReadAllText(marker).Trim()!="OriHallownest/"+Version+"/Steam/x64"||
     File.ReadAllText(flag).Trim()!="Little Spirit "+Version)
   throw new IOException("请选择 0.9.25 独立副本中的 Play.exe。旧版请先运行更新程序。");
  CheckPath(dir);
 }
 internal Profile(string root){
  game=Path.GetFullPath(Locate(root));dir=Path.Combine(game,Mod);Verify();
  foreach(var name in new[]{Tuning,Damage})snapshot[name]=Bytes(name);
  original=snapshot[Tuning]==null?new string[0]:Plain(utf8.GetString(snapshot[Tuning])).Replace("\r\n","\n").TrimEnd('\n').Split('\n');
  initial=ReadFeel(original);feel=ReadFeel(original);
  damage=ReadDamage();prior=ReadDamage();
 }
 byte[] Bytes(string name){
  string path=Path.Combine(dir,name);
  if(Directory.Exists(path))throw new IOException("设置文件被同名目录占用  "+name);
  if(!File.Exists(path))return null;
  CheckPath(path);
  if(new FileInfo(path).Length>1024*1024)throw new IOException(name+" 超过 1 MB，请先检查文件。");
  return File.ReadAllBytes(path);
 }
 static Parameters138[] ReadFeel(string[] lines){return new[]{Parameters138.Parse(lines,false),Parameters138.Parse(lines,true)};}
 DamageOptions81 ReadDamage(){return snapshot[Damage]==null?new DamageOptions81():DamageOptions81.Parse(Plain(utf8.GetString(snapshot[Damage])));}
 internal int DamageCount{get{return (damage.stacking==prior.stacking?0:1)+damage.percent.Where((n,i)=>prior.percent[i]!=n).Count();}}
 internal int Count{get{
  int count=DamageCount;
  for(int i=0;i<2;i++)foreach(var r in Parameters138.rows)if(feel[i][r.id]!=initial[i][r.id])count++;
  return count;
 }}
 string TuningReport(){
  var changes=new Dictionary<string,string>();
  for(int i=0;i<2;i++)foreach(var r in Parameters138.rows){
   if(feel[i][r.id]!=initial[i][r.id])changes.Add(r.Key(i==1),r.Format(feel[i][r.id]));
  }
  var lines=new List<string>();var seen=new HashSet<string>();
  foreach(string line in original){
   string key=Parameters138.KeyOf(line),value;
   if(!changes.TryGetValue(key,out value)){lines.Add(line);continue;}
   int at=line.IndexOf('#');
   lines.Add(line.Substring(0,line.IndexOf('=')+1)+value+(at<0?"":"  "+line.Substring(at)));seen.Add(key);
  }
  foreach(var kv in changes)if(!seen.Contains(kv.Key))lines.Add(kv.Key+"="+kv.Value);
  var test=ReadFeel(lines.ToArray());
  for(int i=0;i<2;i++)foreach(var r in Parameters138.rows)
    if(feel[i][r.id]!=test[i][r.id])throw new IOException("无法准确写入 "+r.title);
  return String.Join("\r\n",lines)+"\r\n";
 }
 static bool Same(byte[] a,byte[] b){return a==null?b==null:b!=null&&a.SequenceEqual(b);}
 void Unmodified(string name){
  if(!Same(Bytes(name),snapshot[name]))throw new IOException(name+" 已被其他程序修改。请重新读取后再编辑。");
 }
 internal string Save(){
  Verify();
  var writes=new Dictionary<string,byte[]>();
  if(Count>DamageCount)writes.Add(Tuning,utf8.GetBytes(TuningReport()));
  if(DamageCount>0){
   string report=damage.Report(DateTime.Now);var check=DamageOptions81.Parse(report);
   if(check.stacking!=damage.stacking||!check.percent.SequenceEqual(damage.percent))throw new IOException("伤害设置校验失败。");
   writes.Add(Damage,utf8.GetBytes(report));
  }
  if(writes.Count==0)return null;
  foreach(var name in snapshot.Keys)Unmodified(name);
  string id=Guid.NewGuid().ToString("N");
  string folder=Path.Combine(dir,"参数备份");
  Directory.CreateDirectory(folder);CheckPath(folder);
  string backup=Path.Combine(folder,DateTime.Now.ToString("yyyyMMdd-HHmmss",CultureInfo.InvariantCulture)+"-"+id.Substring(0,6));
  Directory.CreateDirectory(backup);CheckPath(backup);
  var done=new Stack<string>();
  try{
   foreach(var kv in writes){
    var name=kv.Key;
    if(snapshot[name]!=null)File.WriteAllBytes(Path.Combine(backup,name),snapshot[name]);
    else File.WriteAllText(Path.Combine(backup,name+".未创建"),"修改前使用内置默认值。",utf8);
    File.WriteAllBytes(Path.Combine(backup,name+".new"),kv.Value);
   }
   foreach(var kv in writes){
    string name=kv.Key,path=Path.Combine(dir,name),temp=Path.Combine(backup,name+".new");
    Unmodified(name);
    if(snapshot[name]==null)File.Move(temp,path);else File.Replace(temp,path,null);
    done.Push(name);
    if(!Same(Bytes(name),kv.Value))throw new IOException(name+" 写入校验失败。");
   }
  }catch(Exception err){
   var failed=new List<string>();
   while(done.Count>0){
    string name=done.Pop(),path=Path.Combine(dir,name);
    try{
     if(!Same(Bytes(name),writes[name])){failed.Add(name);continue;}
     if(snapshot[name]==null)File.Move(path,Path.Combine(backup,name+".unused"));
     else{
      var undo=Path.Combine(backup,name+".undo");File.WriteAllBytes(undo,snapshot[name]);File.Replace(undo,path,null);
     }
    }catch{failed.Add(name);}
   }
   if(failed.Count>0)throw new IOException("请从此处恢复 "+String.Join("、",failed)+"\n"+backup,err);
   throw;
  }
  return backup;
 }
}
}
