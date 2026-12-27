using System;
using System.Linq;
using UnityEngine;
using HutongGames.PlayMaker;
using H96=On.HutongGames.PlayMaker.Actions;
using A96=HutongGames.PlayMaker.Actions;
namespace OriHall {
public partial class Bridge {
 // Delay only a native request to leave a sleeping bench. The three states
 // still do their normal facing, pause check, wake and unlock in that order.
 sealed class SitUp96:FsmStateAction {
   public Bridge owner;
   public override void OnEnter(){
     if(!owner||!owner.enabledOri||!owner.benchPose70||owner.palette96||!owner.Sleeping96||
        GameManager.instance.isPaused||!owner.BookClosed96){Finish();return;}
     owner.waking96=true;owner.wakeAt96=Time.time;
   }
   public override void OnUpdate(){
     if(!owner||!owner.waking96||Time.time-owner.wakeAt96>=.62f)Finish();
   }
 }
 PlayMakerFSM bench96;
 bool palette96,waking96;
 int selected96;
 float wakeAt96,hopAt96=-10;
 bool Sleeping96{get{return !hop71||seatTime71>=6.8f;}}
 bool BookClosed96{get{return !NativeBook84||NativeBook84.ActiveStateName=="Closed";}}
 bool BenchKeys96{get{return enabledOri&&ready&&benchPose70&&bench96&&bench96.ActiveStateName=="Resting"&&
    !waking96&&PlayerData.instance.atBench&&BookClosed96&&!setup93&&!Acquiring81;}}
 void BenchState96(H96.SetPlayerDataBool.orig_OnEnter orig,A96.SetPlayerDataBool a){
   if(HoldArt100(a)){a.Finish();return;}
   string key=a.boolName.Value;
   bool track=journey70&&loaded70&&!writing70&&a.value.Value&&!string.IsNullOrEmpty(key)&&
      (key.StartsWith("has")||key.StartsWith("got")||key.IndexOf("defeat",System.StringComparison.OrdinalIgnoreCase)>=0||
       key.IndexOf("opened",System.StringComparison.OrdinalIgnoreCase)>=0||key.StartsWith("killed")||
       key.StartsWith("unlocked")||key.EndsWith("Gate")||key.EndsWith("Lever"))&&
       !PlayerData.instance.GetBool(key);
   orig(a);
   if(track&&PlayerData.instance.GetBool(key))Changed103();
   if(!Practice||a.Fsm==null||a.Fsm.Name!="Bench Control"||a.boolName.Value!="atBench")return;
   if(a.State.Name=="Get Off"&&bench96==a.Fsm.FsmComponent){
     if(enabledOri&&waking96)hopAt96=Time.time;
     waking96=false;return;
   }
   if(a.State.Name!="Resting")return;
   bench96=a.Fsm.FsmComponent;waking96=false;hopAt96=-10;
   foreach(var name in new[]{"Get Up","Get Left","Get Right"}){
     var s=a.Fsm.GetState(name);
     if(s==null||s.Actions.OfType<SitUp96>().Any())continue;
     var sit=new SitUp96{owner=this};sit.Init(s);
     s.Actions=s.Actions.Concat(new FsmStateAction[]{sit}).ToArray();
   }
 }
 bool HopPose96(ref string key,ref float clock,ref bool loop){
   if(!bench96||!hero||hero.cState.dead||hero.cState.transitioning||hero.cState.recoiling)return false;
   float t=Time.time-hopAt96;
   if(waking96||(t>=.31f&&t<.47f&&axis==0&&hero.cState.onGround)){
     key="Crouch";loop=true;
     float u=Mathf.Clamp01((Time.time-wakeAt96)/.62f);
     clock=rig.Duration(key)*Mathf.Lerp(.12f,.36f,u);return true;
   }
   if(t<0||t>=.31f||skill!=Skill.None||spell133!=null||swing!=null||leap||dashTime>0)return false;
   key=t<.22f?"JumpIdle":"FallToCrouch";
   clock=t<.22f?rig.Duration(key)*(.06f+t*3.7f):(t-.22f)*2;loop=false;return true;
 }
 void HopFoot96(ref Vector3 foot){
   if(!bench96||hero.cState.dead||hero.cState.transitioning)return;
   float k=waking96?0:Mathf.Clamp01((Time.time-hopAt96)/.31f);
   if(k>=1||leap||dashTime>0)return;
   foot.y+=benchLift70*(1-k)+.43f*4*k*(1-k);
   if(bench96.gameObject.scene.name=="Ruins1_02")foot.x-=.17f*(1-k);
 }
 void BenchTick96(){
   if(!bench96||!hero||hero.cState==null||hero.cState.dead||hero.cState.transitioning||!enabledOri){
     waking96=false;hopAt96=-10;return;
   }
   if(waking96&&Time.time-wakeAt96>2.5f)waking96=false;
 }
 void BenchHUD96(){if(BookClosed96)Banner95();}
}
}
