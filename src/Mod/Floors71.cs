using System.Collections;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // The gate checks the dash bit, while its Push FSM checks shadowDashing.
 // Expose the same real charge to both, leaving its native Setup intact.
 void GateCollider71(On.ShadowGateColliderControl.orig_FixedUpdate orig,ShadowGateColliderControl gate){
   if(!enabledOri||!ready||hero==null||hero.cState==null||!shadeActive82||
      !hero.cState.shadowDashing||hero.cState.dashing){orig(gate);return;}
   var s=hero.cState;
   try{s.dashing=true;orig(gate);}
   finally{s.dashing=false;}
 }
 // Only the first supporting surface directly below the player can respond.
 // A shock wave, explosion, or landing on an enemy never sends a quake event.
 void DiveFloor71(Collider2D floor,Bounds player,float step){
   if(floor==null||floor.isTrigger||floor.gameObject.layer!=8)return;
   var b=floor.bounds;
   float gap=player.min.y-b.max.y;
   if(gap<-.15f||gap>step+.04f||player.max.x<=b.min.x+.02f||player.min.x>=b.max.x-.02f)return;
   var obj=floor.gameObject;
   var f=FSMUtility.LocateFSM(obj,"quake_floor");
   if(f!=null&&f.isActiveAndEnabled&&f.ActiveStateName=="Solid"){
     // The original floor turns into a trigger. Its own Player contact causes
     // the break, persistent flag, debris and linked events. No global spell.
     f.SendEvent("QUAKE FALL START");
     StartCoroutine(EndDive71(f));
     return;
   }
   var parent=obj.transform.parent;
   if(parent==null||Object70(parent.name)!="mine_1_quake_floor"||!obj.name.StartsWith("Loose Floor"))return;
   var mine=FSMUtility.LocateFSM(parent.gameObject,"Detect Quake");
   if(mine==null||!mine.isActiveAndEnabled||mine.ActiveStateName!="Detect")return;
   // This older room queries the hero once during its contact transition.
   bool before=hero.cState.spellQuake;
   try{hero.cState.spellQuake=true;mine.SendEvent("CONTACT");}
   finally{hero.cState.spellQuake=before;}
 }
 IEnumerator EndDive71(PlayMakerFSM f){
   yield return new WaitForFixedUpdate();
   yield return new WaitForFixedUpdate();
   if(f==null||!f.isActiveAndEnabled)yield break;
   if(f.ActiveStateName=="Transient")f.SendEvent("QUAKE FALL END");
 }
}
}
