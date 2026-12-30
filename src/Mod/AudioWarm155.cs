using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using Clock155=System.Diagnostics.Stopwatch;

namespace OriHall {
internal sealed partial class OriSoundBank {
 // Read a validated index and individual samples, never keep the 134 MiB
 // archive resident. Only one worker and one not-yet-published clip at a time.
 const int MaxSample155=512*1024, MaxWarm155=10*1024*1024;
 const int Block155=32768;
 static readonly string[] common155={
  "oriJump","oriLand","oriFootsteps","oriSwordAttackBasic","oriDoubleJump",
  "oriDash_Play","oriSwordAttackUp","oriSwordAttackDownPoke",
  "oriLongFallImpact","oriCrouchFootsteps"
 };
 sealed class Request155 {
   internal string key;
   internal Sample sample;
   internal Request155(string name,Sample s){key=name;sample=s;}
 }
 sealed class Decoder155 {
   readonly byte[] raw=new byte[Block155*2];
   internal readonly float[][] blocks=new float[MaxSample155/Block155][];
   internal bool Read(string path,long offset,int count){
     // File IO and integer conversion only. Nothing referencing Unity state.
     using(var stream=File.OpenRead(path)){
       stream.Position=offset;
       for(int pos=0;pos<count;pos+=Block155){
         int n=Math.Min(Block155,count-pos),index=pos/Block155;
         int got=0;
         while(got<2*n){
           int len=stream.Read(raw,got,2*n-got);
           if(len<=0)throw new EndOfStreamException();
           got+=len;
         }
         var f=blocks[index];
         if(f==null||f.Length!=n)f=blocks[index]=new float[n];
         for(int j=0;j<n;j++)f[j]=(short)(raw[2*j]|(raw[2*j+1]<<8))*(1f/32768);
       }
     }
     return true;
   }
 }
 string path155;
 Task<Dictionary<string,Cue>> indexing155;
 Task<bool> reading155;
 readonly Queue<Request155> queue155=new Queue<Request155>();
 Request155 active155;
 Decoder155 decoder155;
 int reserved155,position155;
 AudioClip constructing155;
 bool stopped155;
 internal void Begin155(string folder){
   string file=path155=Path.Combine(folder,"ori-sfx.bin");
   indexing155=Task.Run(delegate{
     try{using(var r=new BinaryReader(File.OpenRead(file)))return Index155(r);}
     catch(Exception){return null;}
   });
 }
 bool ReadyIndex155(){
   if(cues.Count!=0)return true;
   if(indexing155==null||!indexing155.IsCompleted)return false;
   var done=indexing155;indexing155=null;
   var bank=done.Result;
   if(bank==null)return false;
   cues=bank;
   QueueCommon155();
   return true;
 }
 void QueueCommon155(){foreach(string name in common155)RequestAudio155(name);}
 internal void StartPlan155(){
   // Reserve against the current loadout, not every loadout since boot.
   // A worker in flight only owns its decoder. Pump checks the new plan.
   queue155.Clear();reserved155=0;
   foreach(var c in cues.Values)foreach(var s in c.samples)s.scheduled=false;
   QueueCommon155();
 }
 internal void EndPlan155(){
   // A clip is no longer speculative as soon as Play selects it. From
   // then on it follows the existing age / active voice eviction rules.
   foreach(var c in cues.Values)foreach(var s in c.samples){
     if(s.scheduled||!s.unusedWarm||s.clip==null)continue;
     UnityEngine.Object.Destroy(s.clip);s.clip=null;s.unusedWarm=false;
     samplesInMemory-=s.frames*s.channels;
   }
 }
 internal void RequestAudio155(string key){
   Cue e;
   if(stopped155||path155==null||!cues.TryGetValue(key,out e))return;
   foreach(var s in e.samples){
     int count=s.frames*s.channels;
     if(s.scheduled||count>MaxSample155||count+reserved155>MaxWarm155)continue;
     s.scheduled=true;
     reserved155+=count;
     if(s.clip!=null||active155!=null&&active155.sample==s)continue;
     queue155.Enqueue(new Request155(key,s));
   }
 }
 void Drop155(){
   if(constructing155!=null)UnityEngine.Object.Destroy(constructing155);
   constructing155=null;reading155=null;active155=null;position155=0;
 }
 internal void CancelWarm155(){
   stopped155=true;
   queue155.Clear();indexing155=null;decoder155=null;
   Drop155();
 }
 internal void Pump155(){
   if(stopped155||!ReadyIndex155())return;
   // One clip at most per rendered frame. Limit main-thread work further
   // for long variants, without changing playback or the movement clock.
   if(active155!=null){
     if(!reading155.IsCompleted)return;
     Sample s=active155.sample;int count=s.frames*s.channels;
     if(!s.scheduled||s.clip!=null||!reading155.Result||samplesInMemory+count>21000000){
       Drop155();
     }else{
       long start=Clock155.GetTimestamp();
       if(constructing155==null){
         constructing155=AudioClip.Create(active155.key,s.frames,s.channels,s.rate,false);
         if(constructing155==null)throw new InvalidOperationException("preparing "+active155.key);
       }
       for(int i=0;i<4&&position155<count;i++){
         float[] block=decoder155.blocks[position155/Block155];
         if(!constructing155.SetData(block,position155/s.channels))throw new InvalidDataException(active155.key);
         position155+=block.Length;
         if((Clock155.GetTimestamp()-start)*2000>=Clock155.Frequency)break;
       }
       if(position155<count)return;
       s.unusedWarm=true;s.clip=constructing155;
       s.last=Time.realtimeSinceStartup;
       samplesInMemory+=count;
       constructing155=null;Drop155();
     }
   }
   while(queue155.Count!=0){
     var job=queue155.Dequeue();
     if(job.sample.clip!=null)continue;
     active155=job;
     if(decoder155==null)decoder155=new Decoder155();
     var decoder=decoder155;string file=path155;
     long offset=job.sample.offset;int size=job.sample.channels*job.sample.frames;
     reading155=Task.Run(delegate{
       try{return decoder.Read(file,offset,size);}
       catch(Exception){return false;}
     });
     return;
   }
   decoder155=null;
 }
}

public partial class Bridge {
 OriSoundBank staging155;
 int queuedSkills155=-1,knownSkills155=-1;
 string surface155;
 float nextCheck155;
 bool warmDisabled155;
 void StartAudio155(){
   try{staging155=new OriSoundBank();staging155.Begin155(PublicRuntime.Folder);}
   catch(Exception e){StopWarm155(e);}
 }
 void StopWarm155(Exception e){
   warmDisabled155=true;
   if(staging155!=null)staging155.CancelWarm155();
   if(playerSfx!=null)playerSfx.CancelWarm155();
   Note("SFX using normal on-demand playback: "+e.Message);
 }
 static readonly string[][] skillStarts155={
  new[]{"oriSwordHit","oriSwordHit.oriHitSurface"},
  new[]{"oriHammerAttackPrepare","oriHammerAttackBasic","oriHammerAttackRoundhouse"},
  new[]{"oriBowDraw","oriBowLoose"}, new[]{"oriSpearJump","oriSpearCharge"},
  new[]{"oriWeaponChakramThrow"},new[]{"oriGrenadeAimStart_Play","oriGrenadeThrow_Play"},
  new[]{"blazeSpellChargeUp"},new[]{"quickGlowExplosionStart"},
  new[]{"spiritSentrySpawn"},new[]{"meditateSpellCharge"},
  new[]{"oriLeafWind_Play","oriGlideStart_Play"},
  new[]{"oriUpgradedBashStart_Play","oriUpgradedBashLoop_Play","oriUpgradedBashEnd_Play"},
  new[]{"oriBashStart_Play","oriBashLoop_Play","oriBashEnd_Play"}
 };
 void QueueCurrent155(OriSoundBank bank){
   string now=FootSurface();
   int mask=0;
   for(int j=0;j<slots.Length;j++)if(CanUse81((int)slots[j]))mask|=1<<(int)slots[j];
   // Detect a newly learned ability even if the wheel has not been changed.
   // A full-ability save starts by warming its equipped skills only.
   int learned=0;
   if(Growth81)for(int j=0;j<skillStarts155.Length;j++)if(CanUse81(j))learned|=1<<j;
   if(CanUse81((int)Skill.Bash))mask|=1<<(int)Skill.Bash;
   if(Learned81(Wall81))mask|=1<<15;
   if(mask==queuedSkills155&&surface155==now&&learned==knownSkills155)return;
   int fresh=knownSkills155<0?0:learned&~knownSkills155;
   knownSkills155=learned;queuedSkills155=mask;surface155=now;
   bank.StartPlan155();
   bank.RequestAudio155("oriFootsteps"+now);bank.RequestAudio155("oriJump"+now);
   bank.RequestAudio155("oriLand"+now);bank.RequestAudio155("oriLandRoll"+now);
   for(int j=0;j<skillStarts155.Length;j++)
     if((mask&(1<<j))!=0)foreach(string key in skillStarts155[j])bank.RequestAudio155(key);
   if((mask&(1<<15))!=0){
     bank.RequestAudio155("oriWallJump");bank.RequestAudio155("oriWallJumpAwayA");
     bank.RequestAudio155("oriWallClimbEnter_Play");bank.RequestAudio155("oriWallClimbExit_Play");
   }
   for(int j=0;j<skillStarts155.Length;j++)
     if((fresh&(1<<j))!=0)foreach(string key in skillStarts155[j])bank.RequestAudio155(key);
   bank.EndPlan155();
 }
 void PumpAudio155(){
   if(warmDisabled155||soundFailed)return;
   var bank=playerSfx??staging155;
   if(bank==null)return;
   try{
     if(playerSfx!=null&&growthReady81&&kitReady&&hero!=null&&Time.unscaledTime>=nextCheck155){
       nextCheck155=Time.unscaledTime+.25f;
       QueueCurrent155(bank);
     }
     bank.Pump155();
   }catch(Exception e){StopWarm155(e);}
 }
}
}
