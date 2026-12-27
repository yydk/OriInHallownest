using UnityEngine;
using GlobalEnums;
using HutongGames.PlayMaker;
using PM83=HutongGames.PlayMaker.Actions;
using PMHook83=On.HutongGames.PlayMaker.Actions;

namespace OriHall {
public partial class Bridge {
 PlayMakerFSM shell83;
 GameObject castParent83;
 float focusPeriod83,slugSpeed83;
 void InstallNative83(){
   On.HeroController.TakeDamage+=FocusHit83;
   PMHook83.GetPlayerDataInt.OnEnter+=HatchCheck83;
   PMHook83.SendMessage.OnEnter+=HatchSpend83;
 }
 void ReleaseNative83(){
   On.HeroController.TakeDamage-=FocusHit83;
   PMHook83.GetPlayerDataInt.OnEnter-=HatchCheck83;
   PMHook83.SendMessage.OnEnter-=HatchSpend83;
   EndShell83();
   if(castParent83!=null)Destroy(castParent83);
 }
 static T Action83<T>(PlayMakerFSM machine,string state) where T:FsmStateAction {
   if(machine==null)return null;
   var s=machine.Fsm.GetState(state);
   if(s!=null)foreach(var a in s.Actions)if(a is T&&a.Enabled)return (T)a;
   return null;
 }
 static float Timing83(PlayMakerFSM spells,string name,float fallback){
   var v=spells==null?null:spells.FsmVariables.FindFsmFloat(name);
   return v!=null&&v.Value>0?v.Value:fallback;
 }
 void StartFocus83(){
   // Keep the HK Focus charm overrides. The default uses the three
   // Meditate state clocks. HK grants masks and pays on a completed heal.
   var spells=hero.spellControl;
   bool quick=Charm83(7),deep=Charm83(34);
   if(quick||deep){
     float perMp=Timing83(spells,quick?"Time Per MP Drain CH":"Time Per MP Drain UnCH",quick?.018f:.027f);
     if(deep){
       var factor=Action83<PM83.FloatMultiply>(spells,"Deep Focus Speed");
       perMp*=factor!=null?factor.multiplyBy.Value:1.65f;
     }
     int count=PlayerData.instance.focusMP_amount;
     float drain=(count>0?count:33)*perMp;
     var wait=Action83<PM83.Wait>(spells,"Focus Heal");
     focusPeriod83=drain+(wait==null?.20f:wait.time.Value);
     healNext=drain+Timing83(spells,"Focus Start Time",.25f);
   }
   nativeFocus134=!quick&&!deep;healClock134=0;healPhase134=0;
   slugSpeed83=0;
   if(Charm83(28)){
     var speed=spells==null?null:spells.Fsm.GetState("Slug Speed");
     if(speed!=null)foreach(var a in speed.Actions){
       var set=a as PM83.SetFloatValue;
       if(set==null||set.floatVariable.Name!="Slug Speed R")continue;
       slugSpeed83=set.floatValue.Value;
       if(!quick)break;
     }
     if(slugSpeed83<=0)slugSpeed83=quick?12:6;
   }
   if(Charm83(5)){
     var obj=hero.transform.Find("Charm Effects/Blocker Shield");
     if(obj!=null)shell83=FSMUtility.LocateFSM(obj.gameObject,"Control");
     TickNative83();
   }
 }
 float MoveFocus83(){
   if(slugSpeed83<=0)return 0;
   crouch=true;
   int dir=Horizontal;
   if(dir!=0&&dir!=sign){sign=dir;SetFace(sign);}
   return dir*slugSpeed83;
 }
 void CompleteFocus83(){
   ReminderDone88("Focus","PROMPT FOCUS END QUICK");
   int n=FocusAmount105;
   for(int i=0;i<n&&!FullHealth;i++)HealMask();
   healNext+=focusPeriod83;
   if(!Charm83(17))return;
   var spells=hero.spellControl;
   var cd=FSMUtility.LocateFSM(hero.gameObject,"Spore Cooldown");
   if(spells==null||cd==null)return;
   var busy=spells.FsmVariables.FindFsmBool("Spore Cooldown");
   if(busy==null||busy.Value)return;
   // The native cooldown resets the flag and plays the matching recharge
   // particles. The cloud itself handles Deep Focus and damage intervals.
   var spawn=Action83<PM83.SpawnObjectFromGlobalPool>(spells,Charm83(10)?"Dung Cloud":"Spore Cloud");
   if(spawn==null||spawn.gameObject.Value==null)return;
   var pos=hero.transform.position;
   if(!spawn.position.IsNone)pos+=spawn.position.Value;
   spawn.gameObject.Value.Spawn(pos);
   busy.Value=true;cd.SendEvent("SPORE ATTACK");
 }
 void EndShell83(){
   if(shell83!=null)shell83.SendEvent("FOCUS END");
   shell83=null;
 }
 void TickNative83(){
   if(shell83==null)return;
   if(skill!=Skill.Heal||!Charm83(5)||hero==null||!hero.gameObject.activeInHierarchy||
      hero.cState.dead||hero.cState.transitioning||hero.cState.hazardDeath||
      !shell83.transform.IsChildOf(hero.transform)){EndShell83();return;}
   if(shell83.ActiveStateName=="Equipped"&&PlayerData.instance.blockerHits>0)shell83.SendEvent("FOCUS START");
 }
 void FocusHit83(On.HeroController.orig_TakeDamage orig,HeroController h,GameObject source,CollisionSide side,int amount,int hazard){
   // Only expose the native focusing flag during HK's damage decision.
   // This preserves Carefree Melody precedence, spikes, recoil and shell HP.
   if(h!=hero||hazard!=1||skill!=Skill.Heal||!Charm83(5)||shell83==null||
      shell83.ActiveStateName!="Focusing"||PlayerData.instance.blockerHits<=0){
     orig(h,source,side,amount,hazard);return;
   }
   bool before=h.cState.focusing;
   int blocks=PlayerData.instance.blockerHits;
   h.cState.focusing=true;
   try{orig(h,source,side,amount,hazard);}
   finally{h.cState.focusing=before;}
   if(PlayerData.instance.blockerHits<blocks){
     var audio=h.GetComponent<AudioSource>();
     if(audio!=null&&audio.mute)ShadowVoice82(h.blockerImpact,1f);
   }
 }

 // Adapt just Hatchling Spawn's two soul operations. The original FSM
 // controls limits, respawn across rooms and the KnightHatchling prefab.
 static bool HatchAction83(FsmStateAction a,string state){
   return a.Fsm!=null&&a.Fsm.Name=="Hatchling Spawn"&&a.State!=null&&a.State.Name==state;
 }
 bool OriHatch83(FsmStateAction a){
   return ready&&hero!=null&&Charm83(22)&&a.Owner!=null&&a.Owner.transform.parent==hero.transform;
 }
 void HatchCheck83(PMHook83.GetPlayerDataInt.orig_OnEnter orig,PM83.GetPlayerDataInt a){
   if(!HatchAction83(a,"Can Hatch?")||a.intName.Value!="MPCharge"||!OriHatch83(a)){orig(a);return;}
   a.storeValue.Value=Mathf.FloorToInt((Training?pool:energy)*33f+.0001f);
   a.Finish();
 }
 void HatchSpend83(PMHook83.SendMessage.orig_OnEnter orig,PM83.SendMessage a){
   if(!HatchAction83(a,"Hatch")||a.functionCall.FunctionName!="TakeMP"||!OriHatch83(a)){orig(a);return;}
   // Companion upkeep never spends health through the Lifeforce shard.
   float cost=a.functionCall.IntParameter.Value/33f;
   if(!Training)energy=Mathf.Max(0,energy-cost);
   a.Finish();
 }
 void BurstFlukes83(Vector2 center,Vector2 velocity,bool fragment){
   if(fragment||!Charm83(11)||hero==null)return;
   // Enter Fireball Cast at Fluke R/L on a private, still inactive copy.
   // Skip the knight's muzzle flash, second camera kick and current facing
   // check. Do not modify a pooled cast that vanilla could later reuse.
   var spawn=Action83<PM83.SpawnObjectFromGlobalPool>(hero.spellControl,Piercing83?"Fireball 2":"Fireball 1");
   if(spawn==null||spawn.gameObject.Value==null)return;
   if(castParent83==null){
     castParent83=new GameObject("Ori | Fluke setup");castParent83.SetActive(false);
     castParent83.transform.SetParent(transform,false);
   }
   var obj=Instantiate(spawn.gameObject.Value,castParent83.transform,false);
   var cast=FSMUtility.LocateFSM(obj,"Fireball Cast");
   bool right=Mathf.Abs(velocity.x)>.01f?velocity.x>0:center.x>=Center.x;
   string entry=right?"Fluke R":"Fluke L";
   var self=cast==null?null:cast.FsmVariables.FindFsmGameObject("Self");
   if(self==null||cast.Fsm.GetState(entry)==null){Destroy(obj);return;}
   self.Value=obj;cast.Fsm.StartState=entry;
   foreach(Transform child in obj.transform)child.gameObject.SetActive(false);
   obj.transform.localPosition=new Vector3(center.x,center.y,hero.transform.position.z);
   obj.transform.localRotation=Quaternion.identity;
   // The original states pick the Crest variant, launch real pooled
   // SpellFlukes and recycle this disposable cast through RecycleSelf.
   obj.SetActive(true);obj.transform.SetParent(null,false);
 }
}
}
