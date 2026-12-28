using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Separate CharacterState timelines. Nothing here inspects a combo,
 // direction chord, hit, previous move, or the identity of a weapon.
 sealed class SpellState133 {
   public Skill kind;
   public int slot,face;
   public bool air,charging,full,fired,glory,waterSetup;
   public float time,held,trigger,end;
   public string Clip{get{return charging?"Glow":air?"GlowQuickReleaseAir":"GlowQuickRelease";}}
   public float SampleTime{get{return time;}}
   public bool WritesVelocity(float value,bool swimming){
     if(charging||fired||Mathf.Approximately(value,0))return false;
     // Turret checks IsPerforming(Swimming) at the time of the callback.
     // Glow reads QuickGlowType selected when entering QuickGlow.
     if(kind==Skill.Sentry&&swimming||kind==Skill.Flash&&waterSetup)return false;
     return true;
   }
 }
 SpellState133 spell133;
 bool RootedBlaze{get{return spell133!=null&&spell133.charging;}}
 static bool Spell133(Skill s){return s==Skill.Sentry||s==Skill.Flash||s==Skill.Blaze;}
 void CloseSpell133(){
   if(spell133==null)return;
   if(spell133.charging)ReleaseSound("cast");
   spell133=null;
 }
 void OpenSpell133(Skill s,int index){
   // Turret pays before ChangeState(1). Glow pays when the event runs.
   if(s==Skill.Sentry&&!Spend(SkillCost83(s)))return;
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
     lipSide=nearSide=wallFace=0;grip=ceiling=dashBump=false;jumpBuf=dashBuf=0;
     leap=hero.cState.jumping=false;
   }
 }
 void TickSpell133(float dt,ref float x,ref float y,bool ground){
   var state=spell133;if(state==null)return;
   state.time+=dt;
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
