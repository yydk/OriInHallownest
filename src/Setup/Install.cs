using System;
using System.IO;
using System.Text;
using System.IO.Compression;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

sealed partial class Setup {
 string token=Guid.NewGuid().ToString("N"),scratch,stage;
 string Engine {get {return Path.Combine(scratch,"tools");}}
 static void Unpack(string key,string dir,bool unused) {
  using(var blob=Resource(key))
  using(var zip=new ZipArchive(blob,ZipArchiveMode.Read)){
   foreach(var entry in zip.Entries){
    var path=Safe(dir,entry.FullName);
    Directory.CreateDirectory(Path.GetDirectoryName(path));
    using(var input=entry.Open())
    using(var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None,131072)){
     input.CopyTo(output);Require(output.Position==entry.Length,"安装组件不完整 "+entry.FullName);
    }
   }
  }
 }
 static string Quote(string value){return "\""+value+"\"";}
 void MakeAssets(){
  var pi=new ProcessStartInfo(Safe(Engine,"python.exe"),"-B -X utf8 generate.py "+Quote(Ori.Data));
  pi.WorkingDirectory=Engine;
  pi.UseShellExecute=false;pi.CreateNoWindow=true;
  pi.RedirectStandardOutput=pi.RedirectStandardError=true;
  pi.StandardOutputEncoding=pi.StandardErrorEncoding=Encoding.UTF8;
  var env=pi.EnvironmentVariables;
  foreach(string k in new string[]{"PYTHONHOME","PYTHONPATH","PYTHONSTARTUP","NODE_OPTIONS","NODE_PATH","VIRTUAL_ENV","CONDA_PREFIX","PYTHONUSERBASE","PYTHONINSPECT","PYTHONOPTIMIZE","PYTHONEXECUTABLE"})env.Remove(k);
  string sys=Environment.GetFolderPath(Environment.SpecialFolder.System);
  env["PATH"]=sys+";"+Directory.GetParent(sys).FullName;
  env["TEMP"]=env["TMP"]=Engine;env["PYTHONNOUSERSITE"]="1";
  env["PYTHONDONTWRITEBYTECODE"]="1";env["PYTHONUTF8"]="1";
  using(var job=new Process()){
   job.StartInfo=pi;
   job.OutputDataReceived+=delegate(object sender,DataReceivedEventArgs e){
    if(e.Data==null)return;
    Write(e.Data);
    switch(e.Data){
     case "> motion": Report(21,"正在生成角色、羽毛和武器动作，同时提取音效");break;
     case "> icons": Report(36,"正在生成碎片、图标和界面资源");break;
     case "> meters": Report(38,"正在从本机生成小怪和首领血条");break;
     case "> effects": Report(40,"正在组装着色器、贴图和特效");break;
     case "> audio": Report(44,"正在汇总本机音效");break;
     case "> verify": Report(46,"正在核对动作与生成文件");break;
    }
   };
   job.ErrorDataReceived+=delegate(object sender,DataReceivedEventArgs e){if(e.Data!=null)Write("ERROR "+e.Data);};
   job.Start();job.BeginOutputReadLine();job.BeginErrorReadLine();job.WaitForExit();
   if(job.ExitCode!=0){
    foreach(string n in new[]{"build.log","sound.log"}){
     var file=Path.Combine(Engine,n);if(File.Exists(file))Write(n+"\n"+String.Join("\n",File.ReadAllLines(file).Reverse().Take(12).Reverse()));
    }
    throw new IOException("本机资源提取或核验失败。详细原因见安装日志。");
   }
  }
  var backwards=Backwards.Read(Ori.Data,Safe(Engine,"ori.bin"));
  using(var output=new FileStream(Safe(Engine,"run144.bin"),FileMode.CreateNew,FileAccess.Write,FileShare.None))
    output.Write(backwards,0,backwards.Length);
  Check(Engine,new Item("generate\trun144.bin\t359750\tb4909bd6436b1ddfa50e80c1577948bc649c99f01858d8651ee7441d0aad0eed"),true);
  File.Copy(Safe(Engine,"runtime.json"),LogId+"-extraction.json",false);
  Write("Reconstructed 21 runtime assets ("+Extracted+" bytes), checked against 0.9.31.");
 }
 // Preserve small text notices when present, outside the mandatory receipt.
 // Never follow links, synthesize a legacy config, or write to the Steam tree.
 void CopyOptionalNotes(){
  foreach(string name in OptionalNotes){
   try{
    string src=Safe(Hollow.Root,name),dest=Safe(stage,name);
    Real(Hollow.Root);Real(Hollow.Data);Real(Path.GetDirectoryName(src));
    var info=new FileInfo(src);
    if(!info.Exists||info.Length>65536)continue;
    Real(src);
    Directory.CreateDirectory(Path.GetDirectoryName(dest));
    Real(Path.GetDirectoryName(dest));
    File.Copy(src,dest,false);
   }catch(InvalidDataException){Write("Skipped linked note "+name);}
    catch(IOException){Write("Skipped optional note "+name);}
    catch(UnauthorizedAccessException){Write("Skipped optional note "+name);}
   }
 }
 void CopyStock(){
  NoGame();
  long total=0,expected=catalog.Where(x=>x.Kind=="stock"&&!ApiProvides(x.Name)).Sum(x=>x.Size);int files=0,previous=-1;
  var parents=new HashSet<string>(CI);
  foreach(var entry in catalog.Where(x=>x.Kind=="stock"&&!ApiProvides(x.Name))){
   string src=Safe(Hollow.Root,entry.Name),dest=Safe(stage,entry.Name);
   string srcDir=Path.GetDirectoryName(src);
   if(parents.Add(srcDir)){
    for(var d=new DirectoryInfo(srcDir);d!=null&&d.FullName.Length>=Hollow.Root.Length;d=d.Parent)Real(d.FullName);
    Directory.CreateDirectory(Path.GetDirectoryName(dest));
   }
   Real(src);
   File.Copy(src,dest,false);if(entry.Hash=="-")entry.Hash=Hash(src);
   ++files;total+=entry.Size;
   int progress=Math.Min(74,48+(int)(total*26/Math.Max(1L,expected)));
   if(progress!=previous){
    previous=progress;
    Report(progress,"正在复制独立游戏本体   "+(total/1048576)+" / "+(expected/1048576)+" MiB");
   }
  }
  CopyOptionalNotes();
  Write("Full physical copy "+files+" files, "+total+" bytes");
 }
 void Verify(string root,bool full,bool fresh){
  Real(root);Real(Safe(root,"OriSaves"));Real(Safe(root,"OriLogs"));
  string marker=Safe(root,"OriInHallownest.install");
  Require(File.Exists(marker)&&File.ReadAllText(marker)==Marker,"目标目录已被占用。为保护已有内容，本次未覆盖文件。");
  var parents=new HashSet<string>(CI);
  foreach(var entry in installed.Values){
   var parent=Path.GetDirectoryName(Safe(root,entry.Name));
   if(parents.Add(parent))for(var d=new DirectoryInfo(parent);d!=null&&d.FullName.Length>=root.Length;d=d.Parent)Real(d.FullName);
  }
  int count=0,hashed=0;
  var pending=installed.Values.OrderByDescending(x=>x.Size).ToArray();
  try{
   Parallel.ForEach(pending,new ParallelOptions{MaxDegreeOfParallelism=3},entry=>{
    if(!fresh&&entry.Name.EndsWith(@"\tuning.txt"))return;
    bool hash=full||entry.Kind!="stock"||entry.Name=="hollow_knight.exe"||entry.Name=="UnityPlayer.dll";
    Check(root,entry,hash);
    if(hash)Interlocked.Increment(ref hashed);
    int done=Interlocked.Increment(ref count);
    if(done%95==0)Report(78+done*18/pending.Length,"正在验证独立副本   "+done+" / "+pending.Length);
   });
  }catch(AggregateException ex){throw ex.Flatten().InnerExceptions.First();}
  if(fresh)Require(!Directory.EnumerateFileSystemEntries(Safe(root,"OriSaves")).Any(),"新存档目录异常。");
  Write("Verified files="+count+", SHA256="+hashed+", all 23 assets matched; full="+full);
 }
 // The starter belongs to the player as soon as the new directory goes live.
 // Keep it out of installation.tsv and launch.tsv so it can change or be deleted.
 static void SeedPalace(string freshRoot){
  Real(freshRoot);
  string saves=Safe(freshRoot,"OriSaves");
  Real(saves);
  Require(!Directory.EnumerateFileSystemEntries(saves).Any(),"新存档目录已被占用，已停止写入。");
  string slot=Safe(saves,"Slot4");
  Directory.CreateDirectory(slot);Real(slot);
  string file=Safe(slot,"bench.json");
  using(var input=Resource("WhitePalace"))
  using(var output=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
   input.CopyTo(output);
   Require(output.Position==input.Length,"白宫存档写入不完整。");
  }
  Real(file);
  Require(Hash(file)=="7666c6474a989a2b23055b380574dbb4d290e18850f9f26e1a0eb30a9236c2e4","白宫存档校验失败。");
 }
 void DeleteTransient(string dir){
  string path=Path.GetFullPath(dir);
  if(path!=Path.Combine(Base,".tmp-"+token)&&path!=Path.Combine(Base,".stage-"+token))throw new IOException("无效临时目录");
  if(!Directory.Exists(path))return;
  Real(Base);Real(path);
  var stack=new Stack<string>();stack.Push(path);
  while(stack.Count!=0){
   foreach(string f in Directory.EnumerateFileSystemEntries(stack.Pop())){
    Real(f);Require(Path.GetFullPath(f).StartsWith(path+"\\",StringComparison.OrdinalIgnoreCase),"临时目录边界异常");
    if(Directory.Exists(f))stack.Push(f);
   }
  }
  Directory.Delete(path,true);
 }
 void Clean(string dir){
  if(dir==null||!Directory.Exists(dir))return;
  try{DeleteTransient(dir);}catch(Exception e){Write("临时目录保留 "+dir+" "+e.Message);}
 }
 public void Run(string action){
  using(var mutex=new Mutex(false,@"Local\OriHallownest_0931_Install")){
   bool locked=false;
   try{
    try{locked=mutex.WaitOne(0);}catch(AbandonedMutexException){locked=true;}
    Require(locked,"另一个安装程序正在运行。");
    Detect();
    if(action=="--detect"){Mode="detect";Timed("source_check",10,"核对版本与游戏数据",Inputs);return;}
    if(Directory.Exists(Final)){
     Mode="reuse";ReadInstalled();
     Timed("reuse_check",77,"检查已有独立副本",delegate{Verify(Final,action=="--full-verify",false);});
     Write("Existing installation, skipped extraction and copy. No settings or saves written.");return;
    }
    Require(action=="--install","找不到已完成的独立安装。");
    Mode="install";
    NoGame();
    Require(!File.Exists(Final),"安装目标已被占用。");
    string profile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),@"AppData\LocalLow\Team Cherry",Label);
    if(Directory.Exists(profile))Real(profile);
    Require(new DriveInfo(Path.GetPathRoot(Base)).AvailableFreeSpace>=7L*1024*1024*1024,"安装盘需要至少 7 GiB 的可用空间。");
    Timed("source_check",6,"正在校验游戏版本与关键文件",Inputs);
    scratch=Path.Combine(Base,".tmp-"+token);stage=Path.Combine(Base,".stage-"+token);
    Require(!Directory.Exists(scratch)&&!Directory.Exists(stage),"临时目录已被占用。");
    Directory.CreateDirectory(scratch);Directory.CreateDirectory(stage);Real(scratch);Real(stage);
    Timed("unpack",11,"正在准备内置提取工具",delegate{Unpack("engine",Engine,false);});
    Timed("dependencies",16,"正在获取并校验社区组件",Components);
    Timed("extraction",19,"正在读取本机《精灵与萤火意志》",MakeAssets);
    Timed("copy",48,"正在复制《空洞骑士》",CopyStock);
    Timed("install",75,"正在安装社区接口并隔离存档",PrepareProfile);
    Timed("verify",78,"正在校验游戏文件和全部 MOD 资源",delegate{Verify(stage,true,true);});
    Timed("finish",98,"正在完成安装",delegate{
     NoGame();Real(Base);Real(stage);
     Require(!File.Exists(Final)&&!Directory.Exists(Final),"目标目录出现变动，保留原有内容。");
     SeedPalace(stage);
     Write("Fresh MOD profile only: OriSaves/Slot4/bench.json verified.");
     Directory.Move(stage,Final);stage=null;
     Clean(scratch);scratch=null;
    });
   }finally{
    Clean(scratch);Clean(stage);
    if(locked)mutex.ReleaseMutex();
   }
  }
 }
 public void Finish(bool ok){
  double total=Math.Round(Clock.Elapsed.TotalSeconds,3);
  Times["total"]=total;
  if(LastLog==null)return;
  var journal=new {
   success=ok, mode=Mode, setup="0.9.31", steamLibraries=Libraries, hollowKnight=Hollow, wotw=Ori,
   destination=Final, generatedBytes=Mode=="install"&&ok?Extracted:0, seconds=Times, gameStarted=false
  };
  File.WriteAllText(LogId+".json",new JavaScriptSerializer().Serialize(journal),new UTF8Encoding(false));
  Write((ok?"OK":"FAILED")+" total="+total+" s");
  Report(ok?100:0,ok?"已完成":"已停止");
 }
}
