using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Separate CharacterState timelines. Nothing here inspects a combo,
 // direction chord, hit, previous move, or the identity of a weapon.
 sealed class SpellState133 {
   public Skill kind;
   public int slot,face;
   public bool air,charging,full,fired,glory,waterSetup,started;
   public float time,held,trigger,end;
   public string Clip{get{return charging?"Glow":air?"GlowQuickReleaseAir":"GlowQuickRelease";}}
   // A timeline can have an outstanding event even after its state
   // unsubscribes. The animator samples a playing clip only once.
   public SpellState133 playing159;
   public bool stopped159;
   public void EndSample159(){
     if(playing159!=null)playing159.stopped159=true;
     playing159=null;
   }
   public float SampleTime{get{return playing159==null?time:playing159.time;}}
   public bool WritesVelocity(float value,bool swimming){
     if(charging||fired||Mathf.Approximately(value,0))return false;
     // Turret checks IsPerforming(Swimming) at the time of the callback.
     // Glow reads QuickGlowType selected when entering QuickGlow.
     if(kind==Skill.Sentry&&swimming||kind==Skill.Flash&&waterSetup)return false;
     return true;
   }
 }
 SpellState133 spell133;
 // SeinLogicCycle.GetFlags reads the state before Jump/DoubleJump run.
 // The first update can consume both inputs. Later, Glow stops blocking
 // on its effect event and quick Blaze on leaving its release state.
 // Turret's independent root-motion subscription never sets this flag.
 bool CastingAtJump159(){
   if(skill==Skill.Spike)return !spearReady159;
   if(skill==Skill.Burst&&!castReleased&&castTime>0)return true;
   if(skill==Skill.Heal&&castTime>0)return true;
   var state=spell133;
   if(state==null||!state.started)return false;
   return state.kind==Skill.Flash&&!state.fired||state.kind==Skill.Blaze;
 }
 void SpellOnTakeoff159(){
   var state=spell133;
   if(state==null||state.started||state.charging||state.full||state.air)return;
   // Air/ground presentation is selected when the cast updates after
   // takeoff, even when the input was collected on the floor.
   state.air=true;
   state.trigger=Data135.EffectAir;
   state.end=Data135.ReleaseAir;
 }
 bool RootedBlaze{get{return spell133!=null&&spell133.charging;}}
 static bool Spell133(Skill s){return s==Skill.Sentry||s==Skill.Flash||s==Skill.Blaze;}
 // OnExit leaves the start timeline playing. Losing its binding
 // removes root motion, but its paid event can still enter Releasing.
 SpellState133 detachedTurret159,removedSpell159;
 void UnbindSpell159(){
   var previous=spell133;
   if(!previous.started||previous.charging){CloseSpell133();return;}
   removedSpell159=previous;spell133=null;
 }
 void RecheckBinding159(){
   // Multiple edits of the inventory can happen between logic cycles.
   // Only the loadout seen by the next cycle can remove this provider.
   if(removedSpell159==null||spell133!=null)return;
   int slot=System.Array.IndexOf(slots,removedSpell159.kind);
   if(slot<0)return;
   spell133=removedSpell159;spell133.slot=slot;removedSpell159=null;
 }
 void ResetSpells159(){removedSpell159=detachedTurret159=null;CloseSpell133();}
 void CloseSpell133(){
   if(spell133==null)return;
   spell133.EndSample159();
   if(spell133.charging)ReleaseSound("cast");
   spell133=null;
 }
 void OpenSpell133(Skill s,int index){
   // Turret pays before ChangeState(1). Glow pays when the event runs.
   if(s==Skill.Sentry){
     if(!Spend(SkillCost83(s)))return;
     if(removedSpell159!=null&&removedSpell159.kind==s)removedSpell159=null;
     detachedTurret159=null;
   }
   CloseSpell133();
   int facing=Horizontal!=0?Horizontal:hero.cState.facingRight?1:-1;
   if(wallFace!=0)facing=-wallFace;
   bool air=!hero.cState.onGround;
   int path=0;
   if(s==Skill.Blaze){
     path=BlazePath134(air||!blazePlus,blazePlus,CanSpend(SkillCost83(s)),CanSpend(Wisp.FullBlazeCost));
     if(path==0||path==1&&!Spend(SkillCost83(s)))return;
   }
   spell133=new SpellState133{kind=s,slot=index,face=facing,air=air,waterSetup=hero.cState.swimming,
    charging=path==2,glory=s==Skill.Blaze&&blazePlus&&Charm83(26),
    trigger=air?Data135.EffectAir:Data135.EffectGround,end=air?Data135.ReleaseAir:Data135.ReleaseGround};
   if(s==Skill.Blaze){
     if(path==2)Cue("blazeSpellChargeUp",.38f,"cast");
     flight=bounceClock=0;
   }
   glide=false;
   if(PlantsFeet(s)){
     dashExit=wallGrace=wallExit=clamber=airLock=bounceClock=glideExit=0;
     lipSide=nearSide=wallFace=0;grip=ceiling=dashBump=false;dashBuf=0;
     if(spell133.charging)jumpBuf=0;
     leap=hero.cState.jumping=false;
   }
 }
 void TickSpell133(float dt,ref float x,ref float y,bool ground){
   if(removedSpell159!=null){
     removedSpell159.EndSample159();
     if(removedSpell159.kind==Skill.Sentry&&!removedSpell159.fired)detachedTurret159=removedSpell159;
     if(removedSpell159.kind==Skill.Flash&&flash&&System.Array.IndexOf(slots,Skill.Flash)<0)CloseGlow();
     removedSpell159=null;
   }
   var pending=detachedTurret159;
   if(pending!=null){
     pending.time+=dt;
     if(!pending.fired&&Data135.Reached144(pending.time,pending.trigger,true)){
       pending.fired=true;FireSpell133(pending);
     }
     if(pending.time>=pending.end)detachedTurret159=null;
   }
   var state=spell133;if(state==null)return;
   // The first update enters the release at time zero. Root motion,
   // callbacks and state exit all read this same playback clock.
   if(state.started)state.time+=dt;
   state.started=true;
   if(state.charging){
     bool held=Held(state.slot);
     if(held)state.held+=dt;
     if(!blazePlus||!held||state.held>=FullBlaze){
       state.charging=false;
       state.full=blazePlus&&(state.glory||state.held>=FullBlaze)&&CanSpend(Wisp.FullBlazeCost);
       // The full and quick paths both spend when entering the release,
       // and deliver damage later, on the release timeline's event.
       if(!Spend(state.full?Wisp.FullBlazeCost:SkillCost83(state.kind))){CloseSpell133();return;}
       if(state.full){state.trigger=Data135.BlazeFullEvent;state.end=Data135.BlazeFull;state.air=false;}
       state.time=0;
     }
   }
   if(!state.charging&&!state.fired&&Data135.Reached144(state.time,state.trigger,true)){
     state.fired=true;
     if(!FireSpell133(state)){CloseSpell133();return;}
     if(spell133!=state)return;
   }
   if(state.fired&&state.time>=state.end){CloseSpell133();return;}
   if(skill!=Skill.None||swing!=null)return;
   SetFace(state.face);
   if(state.charging)return;
   // Sharing affects the pose and animator delta only. The new
   // controller keeps its own event and exit times, even on a late bind.
   var playing=detachedTurret159;
   state.playing159=playing!=null&&!playing.stopped159&&!state.full&&playing.Clip==state.Clip?playing:null;
   float t=state.SampleTime;
   SampleMotion133(rig.RootAt(state.Clip,t)-rig.RootAt(state.Clip,Mathf.Max(0,t-dt)),0);
   // The movement modifier is consumed once by CharacterLeftRightMovement.
 }
 bool FireSpell133(SpellState133 state){
   Skill kind=state.kind;bool full=state.full;
   if(kind==Skill.Sentry&&CountSkill(kind)>=Wisp.SentryLimit)return false;
   if(Time.time<cool[(int)kind]||kind==Skill.Flash&&!Spend(SkillCost83(kind)))return false;
   Vector2 at=Center;float wait;
   FireAudio(full,kind);
   if(!OriginalLight(kind))lumina.Burst(at+Vector2.right*(state.face*.42f),9,Tint(kind),4,.26f);
   if(kind==Skill.Blaze){
     KickAt(at,full?3:2,full?1.25f:1);Pad(full?2:1);
     float range=Wisp.BlazeRange*Unit*(full?1.5f:1);
     RangeBurst(full?6238:6637,at,full?.46f:.77f,full?.64f:.68f,full?.50f:.43f);
     Pulse(at,range,.55f,kind,45);Area(at,range,full?Wisp.FullBlaze:Wisp.Blaze,kind,null);
     Shrine101();wait=0;
   }else if(kind==Skill.Flash){
     KickAt(at,.85f);Pad(0);flash=true;flashOn=Time.time;Pulse(at,FlashReach,.43f,kind,22);
     openingHits.Clear();openingFlash=true;pulseAt=Time.time+Wisp.GlowRate;wait=Wisp.GlowLock;
   }else{
     SpawnSentry133(at,state.face);wait=Wisp.MultiDelay;
   }
   cool[(int)kind]=Time.time+wait;return true;
 }
}
}
