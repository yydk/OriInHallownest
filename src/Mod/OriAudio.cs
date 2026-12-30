using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace OriHall {
// PCM is decoded from local Wwise media at build time. Keep only recently
// played clips in Unity. No native sound engine or background process needed.
internal sealed partial class OriSoundBank : IDisposable {
 sealed class Sample {
   public int rate,channels,frames;
   public long offset;
   public AudioClip clip;
   public float last;
   public bool scheduled,unusedWarm;
 }
 sealed class Cue {
   public Sample[] samples;
   public bool loop;
   public int previous=-1;
   public float at=-100;
 }
 sealed class Voice {
   public AudioSource src;
   public string eventName,owner;
   public float gain,start,fade;
   public bool paused;
   public void Clear(){
     src.Stop();src.clip=null;owner=eventName=null;fade=0;paused=false;
   }
 }
 Dictionary<string,Cue> cues=new Dictionary<string,Cue>();
 readonly Voice[] voices=new Voice[26];
 readonly System.Random shuffle=new System.Random();
 readonly byte[] bytes=new byte[65536];
 readonly float[] buffer=new float[32768];
 BinaryReader input;
 int samplesInMemory;
 static Dictionary<string,Cue> Index155(BinaryReader input){
   var cues=new Dictionary<string,Cue>();
   if(System.Text.Encoding.ASCII.GetString(input.ReadBytes(8))!="OriSFX50")throw new InvalidDataException("SFX header");
   int count=input.ReadInt32();
   if(count<1||count>1024)throw new InvalidDataException("SFX count");
   for(int i=0;i<count;i++){
     string key=input.ReadString();
     var cue=new Cue{loop=input.ReadBoolean(),samples=new Sample[input.ReadByte()]};
     if(cue.samples.Length==0)throw new InvalidDataException(key);
     for(int j=0;j<cue.samples.Length;j++){
       var s=new Sample{rate=input.ReadInt32(),channels=input.ReadByte(),frames=input.ReadInt32(),offset=input.BaseStream.Position};
       if(s.rate<8000||s.rate>96000||s.channels<1||s.channels>2||s.frames<=0||s.frames>s.rate*60)throw new InvalidDataException(key);
       input.BaseStream.Position+=2L*s.frames*s.channels;cue.samples[j]=s;
     }
     cues.Add(key,cue);
   }
   if(input.BaseStream.Position!=input.BaseStream.Length)throw new InvalidDataException("SFX size");
   return cues;
 }
 public void Load(GameObject host){
   input=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"ori-sfx.bin")));
   if(!ReadyIndex155()){
     // A slow or unavailable worker cannot hold up the hero. Use the
     // original on-demand path with its own reader and validated offsets.
     indexing155=null;
     cues=Index155(input);
     QueueCommon155();
   }
   int count=cues.Count;
   var bus=new GameObject("Ori | Player SFX");
   bus.transform.SetParent(host.transform,false);
   for(int i=0;i<voices.Length;i++){
     var node=new GameObject("Voice "+i);node.transform.SetParent(bus.transform,false);
     var s=node.AddComponent<AudioSource>();
     s.playOnAwake=false;s.spatialBlend=0;s.dopplerLevel=0;
     voices[i]=new Voice{src=s};
   }
   Bridge.Note("Ori SFX "+count+" cues loaded");
 }
 public void Route(AudioMixerGroup group){
   foreach(var v in voices)v.src.outputAudioMixerGroup=group;
   Bridge.Note("Ori SFX mixer "+(group==null?"none":group.name));
 }
 AudioClip Clip(Sample s,string name){
   s.last=Time.realtimeSinceStartup;
   if(s.clip!=null){s.unusedWarm=false;return s.clip;}
   int size=s.channels*s.frames;
   if(samplesInMemory+size>21000000){
     foreach(var c in cues.Values)foreach(var a in c.samples){
       if(a.clip==null||s.last-a.last<8)continue;
       bool held=false;foreach(var v in voices)if(v.src.clip==a.clip){held=true;break;}
       if(held)continue;
       UnityEngine.Object.Destroy(a.clip);a.clip=null;a.unusedWarm=false;samplesInMemory-=a.frames*a.channels;
     }
   }
   input.BaseStream.Position=s.offset;
   var clip=AudioClip.Create(name,s.frames,s.channels,s.rate,false);
   for(int i=0;i<size;i+=buffer.Length){
     int n=Math.Min(size-i,buffer.Length);
     int got=0;
     while(got<2*n){
       int read=input.Read(bytes,got,2*n-got);if(read<=0)throw new EndOfStreamException();got+=read;
     }
     var f=n==buffer.Length?buffer:new float[n];
     for(int j=0;j<n;j++)f[j]=(short)(bytes[2*j]|(bytes[2*j+1]<<8))*(1f/32768);
     if(!clip.SetData(f,i/s.channels))throw new InvalidDataException("PCM "+name);
   }
   s.clip=clip;samplesInMemory+=size;return clip;
 }
 public void Play(string name,float level,string owner,float gap,float pan){
   Cue c;
   if(!cues.TryGetValue(name,out c)){Bridge.Note("unmapped cue "+name);return;}
   float now=Time.unscaledTime;
   if(now-c.at<gap)return;
   if(c.loop&&owner==null)throw new InvalidOperationException("unowned loop "+name);
   Voice voice=null;float cost=float.MaxValue;
   foreach(var v in voices){
     if(v.eventName==null){voice=v;break;}
     if(v.owner!=null&&v.fade==0)continue;
     float score=v.src.volume/(.10f+Mathf.Max(0,now-v.start));
     if(score<cost){voice=v;cost=score;}
   }
   if(voice==null)return;
   int count=c.samples.Length,k=shuffle.Next(count);
   if(count>1&&c.previous==k)k=(k+1+shuffle.Next(count-1))%count;
   c.previous=k;c.at=now;
   var clip=Clip(c.samples[k],name);
   if(voice.eventName!=null)voice.Clear();
   voice.eventName=name;voice.owner=owner;voice.start=now;voice.gain=level;
   var src=voice.src;src.clip=clip;src.loop=c.loop;src.panStereo=pan;
   src.volume=c.loop?0:level;src.Play();
 }
 public void Stop(string owner,float fade=.065f){
   foreach(var v in voices)if(v.owner==owner&&v.eventName!=null&&v.fade<=0){
     v.fade=v.gain/fade;
   }
 }
 public void Update(bool pause,bool aiming){
   float dt=Mathf.Min(Time.unscaledDeltaTime,.05f);
   foreach(var v in voices){
     if(v.eventName==null)continue;
     bool hold=pause||aiming&&v.owner!="aim";
     if(v.fade>0){
       v.src.volume=Mathf.Max(0,v.src.volume-dt*v.fade);
       if(v.src.volume<.001f||v.paused){v.Clear();continue;}
     }else if(v.src.loop&&!hold)v.src.volume=Mathf.MoveTowards(v.src.volume,v.gain,dt*v.gain*14);
     if(hold!=v.paused){
       v.paused=hold;if(hold)v.src.Pause();else v.src.UnPause();
     }
     if(!hold&&!v.src.isPlaying&&!v.src.loop&&Time.unscaledTime>v.start+.08f)v.Clear();
   }
 }
 public void Silence(){
   foreach(var v in voices)if(v!=null&&v.src!=null&&v.eventName!=null)v.Clear();
 }
 public void Dispose(){
   CancelWarm155();
   Silence();
   foreach(var c in cues.Values)foreach(var a in c.samples)if(a.clip!=null)UnityEngine.Object.Destroy(a.clip);
   cues.Clear();if(input!=null)input.Dispose();
 }
}

public partial class Bridge {
 OriSoundBank playerSfx;
 bool soundFailed;
 HeroController soundHero;
 readonly Dictionary<AudioSource,bool> savedMute=new Dictionary<AudioSource,bool>();
 void RestoreKnight(){
   foreach(var kv in savedMute)if(kv.Key!=null)kv.Key.mute=kv.Value;
   savedMute.Clear();soundHero=null;
 }
 void SoundError(Exception e){
   soundFailed=true;RestoreKnight();
   if(playerSfx!=null)playerSfx.Dispose();
   playerSfx=null;Note("Ori audio unavailable "+e);
 }
 void Quiet(AudioSource src){
   if(src==null||savedMute.ContainsKey(src))return;
   savedMute.Add(src,src.mute);src.mute=true;
 }
 void BindSound(HeroController h){
   if(soundHero==h||soundFailed||!enabledOri||h.cState==null||h.cState.dead)return;
   try{
     RestoreKnight();
     if(playerSfx==null){
       playerSfx=staging155??new OriSoundBank();staging155=null;
       playerSfx.Load(gameObject);
     }
     var controller=h.GetComponent<HeroAudioController>();
     var root=h.GetComponent<AudioSource>();
     var group=controller!=null&&controller.jump!=null?controller.jump.outputAudioMixerGroup:null;
     if(group==null&&root!=null)group=root.outputAudioMixerGroup;
     if(group==null&&h.normalSlash!=null){
       var slash=h.normalSlash.GetComponent<AudioSource>();if(slash!=null)group=slash.outputAudioMixerGroup;
     }
     playerSfx.Route(group);
     // No changes to the HK mixer, listener, enemies, music or room objects.
     // Only own sources used by HeroController and its action sound children.
     Quiet(root);
     if(controller!=null){
       foreach(var src in new[]{controller.softLanding,controller.hardLanding,controller.jump,controller.takeHit,
         controller.backDash,controller.dash,controller.footStepsRun,controller.footStepsWalk,controller.wallslide,
         controller.nailArtCharge,controller.nailArtReady,controller.falling,controller.walljump})Quiet(src);
     }
     var actions=h.transform.Find("Sounds");
     if(actions!=null)foreach(var src in actions.GetComponentsInChildren<AudioSource>(true))
       if(src.name!="Dream Nail")Quiet(src);
     Quiet(h.footStepsRunAudioSource);Quiet(h.footStepsWalkAudioSource);
     var focus=h.transform.Find("Focus Effects/Charge Audio");if(focus!=null)Quiet(focus.GetComponent<AudioSource>());
     var attacks=h.transform.Find("Attacks");
     if(attacks!=null)foreach(var src in attacks.GetComponentsInChildren<AudioSource>(true))Quiet(src);
     soundHero=h;
   }catch(Exception e){SoundError(e);}
 }
 void Cue(string name,float level=.4f,string owner=null,float gap=.045f,float pan=0){
   if(playerSfx==null||!enabledOri||!ready||hero==null||hero.transform.position.y< -150f)return;
   try{playerSfx.Play(name,level,owner,gap,pan);}catch(Exception e){SoundError(e);}
 }
 void AtSound(string name,Vector2 p,float level,float gap=.07f){
   Vector2 d=p-Center;
   Cue(name,level*Mathf.Clamp(1.2f-d.magnitude*.043f,.18f,1),null,gap,Mathf.Clamp(d.x*.042f,-.55f,.55f));
 }
 void ReleaseSound(string owner){if(playerSfx!=null)playerSfx.Stop(owner);}
 void QuietWorld(){
   if(playerSfx!=null)playerSfx.Silence();
   hadGlide=hadWall=hadSlide=hadFall=starVoice=bombVoice=turretVoice=fireVoice=false;
   stepKey=null;
 }
 void StopAudio(){
   if(soundHero!=null||savedMute.Count>0){QuietWorld();RestoreKnight();}
 }
 string FootSurface(){
   switch(PlayerData.instance.environmentType){
    case 1:case 7:return ".grass";
    case 2:return ".bone";
    case 3:case 6:return ".water";
    default:return "";
   }
 }
 bool hadGlide,hadWall,hadSlide,hadFall,starVoice,bombVoice,turretVoice,fireVoice;
 string stepKey;
 int halfCycle,glideSign;
 float nextStep;
 void LandAudio(bool hard){
   if(skill==Skill.Smash&&hammerDown||flight>0||hero.transform.position.y< -150f)return;
   Cue(hard?"oriLongFallImpact":(Mathf.Abs(rb.velocity.x)>7?"oriLandRoll":"oriLand")+FootSurface(),hard?.39f:.23f,null,.16f);
   nextStep=Time.time+.08f;
 }
 void Sustain(ref bool previous,bool on,string owner,string name,float volume){
   if(on==previous)return;previous=on;
   if(on)Cue(name,volume,owner,0);else ReleaseSound(owner);
 }
 void ListenToPose(string key){
   if(playerSfx==null||GameManager.instance.isPaused||wheel||(Aiming&&!LiveLaunch142)||Time.deltaTime<=0)return;
   if(hero.cState.transitioning||!hero.acceptingInput||hero.transform.position.y< -150f)return;
   bool wall=wallFace!=0||ceiling;
   if(hadWall!=wall){Cue(wall?"oriWallClimbEnter_Play":"oriWallClimbExit_Play",wall?.24f:.13f);hadWall=wall;}
   if(glide!=hadGlide){
     Cue(glide?"oriGlideStart_Play":"oriGlideEnd_Play",glide?.32f:.21f);glideSign=axis;
   }else if(glide&&axis!=0&&axis!=glideSign){
     glideSign=axis;Cue("oriGlideMoveLeftRight_Play",.14f,null,.38f);
   }
   Sustain(ref hadGlide,glide,"glide","oriGlideLoop_Play",.13f);
   Sustain(ref hadSlide,key=="WallSlideDown"&&rb.velocity.y<-.4f,"slide","oriWallSlideDown_Play",.12f);
   Sustain(ref hadFall,!glide&&!wall&&key.StartsWith("Fall")&&rb.velocity.y< -16,"fall","oriFall_Play",.115f);
   bool climbing=key=="WallSlideUp"||key=="WallSlideDown"||key=="GrabCeilingMove";
   bool walk=key=="Walk"||key=="CrouchWalk";
   if(climbing||walk||key=="Run"||key=="Jog"){
     int phase=Mathf.FloorToInt(2*rig.CycleTime+.10f);
     if((stepKey!=key||phase!=halfCycle)&&Time.time>=nextStep){
       if(climbing){
         if(key!="WallSlideDown"||grip)Cue(key=="WallSlideDown"?"oriWallClimbDownSteps_Play":"oriWallClimbUpSteps_Play",.19f);
       }else Cue(walk?"oriCrouchFootsteps":"oriFootsteps"+FootSurface(),walk?.125f:.185f);
       nextStep=Time.time+(climbing?.11f:.085f);
     }
     stepKey=key;halfCycle=phase;
   }else stepKey=null;
 }
 void AudioTick(){
   if(!enabledOri||hero==null||!ready||!hero.gameObject.activeInHierarchy||hero.cState==null||hero.cState.dead){StopAudio();return;}
   BindSound(hero);if(playerSfx==null)return;
   bool pause=GameManager.instance.isPaused||wheel;
   if(hero.cState.hazardDeath||hero.cState.hazardRespawning||hero.cState.transitioning){
     if(hadGlide||hadFall||hadSlide||starVoice||bombVoice||turretVoice||fireVoice)QuietWorld();
   }else if(!pause&&(!Aiming||LiveLaunch142)){
     Sustain(ref starVoice,CountSkill(Skill.Star)>0,"star","oriWeaponChakramFlightLoop",.15f);
     Sustain(ref bombVoice,CountSkill(Skill.Burst)>0,"bomb","oriGrenadeLoop_Play",.105f);
     Sustain(ref turretVoice,CountSkill(Skill.Sentry)>0,"turret","spiritSentryExistLoop",.115f);
     Sustain(ref fireVoice,burning.Count>0,"burn","blazeSpellEffectStartEnemy.loop",.072f);
   }
   playerSfx.Update(pause,Aiming&&!LiveLaunch142);
 }
}
}
