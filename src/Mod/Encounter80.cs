using UnityEngine;
using GlobalEnums;

namespace OriHall {
public partial class Bridge {
 // Mage's Terrain Block stays enabled when the root box and sprite are off.
 // These are proximity / navigation sensors, never a parent's hurtbox.
 static bool Detector80(Collider2D c){
   var layer=(PhysLayers)c.gameObject.layer;
   return layer==PhysLayers.HERO_DETECTOR||layer==PhysLayers.TERRAIN_DETECTOR||layer==PhysLayers.ENEMY_DETECTOR;
 }
 // Shared by body lookup, delayed damage and target revalidation. Don't use
 // Boss / Bash exclusions or camera visibility to decide who can take damage.
 // Grimm stores damage in a live zero-based counter on the real bat. Adjust HP
 // transfers its negative balance back to the boss on reformation.
 static bool Bat86(HealthManager h){
   if(h==null||h.name!="Real Bat"||h.transform.parent==null||!h.transform.parent.name.Contains("Grimm Bats"))return false;
   var c=h.GetComponent<BoxCollider2D>();var r=h.GetComponent<Renderer>();
   return c&&c.enabled&&r&&r.enabled&&!r.forceRenderingOff;
 }
 // Damage is handled by HealthManager even after the Lords. An actual
 // attack wakes the individual. Do not let aim assistance initiate a fight.
 static bool PassiveMantis147(HealthManager h){
   if(!h||PlayerData.instance==null||!PlayerData.instance.defeatedMantisLords)return false;
   var area=h.gameObject.scene.name;
   if(string.IsNullOrEmpty(area)||!area.StartsWith("Fungus2_"))return false;
   string n=Object70(h.name);
   bool flying=n=="Mantis Flyer Child";
   if(!flying&&n!="Mantis"&&n!="Gate Mantis")return false;
   var control=FSMUtility.LocateFSM(h.gameObject,flying?"Mantis Flyer":"Mantis");
   return !control||!control.isActiveAndEnabled||PassiveState147(flying,control.ActiveStateName);
 }
 static bool PassiveState147(bool flying,string state){
   if(string.IsNullOrEmpty(state)||state=="Init")return true;
   return flying?state=="Rest"||state=="Lord Def?"||state=="Lords Defeated"||state=="Disappear":
      state=="Pause"||state=="Lords Defeated?"||state=="Friendly Idle"||state=="Bow"||state=="Anim";
 }
 // His original Death FSM accepts 15 individual TOOK DAMAGE events.
 // Let real attacks through only while the wounded body is listening.
 static bool Wound103(HealthManager h){
   if(!h||h.hp>0||Object70(h.name)!="Jar Collector")return false;
   var f=FSMUtility.LocateFSM(h.gameObject,"Death");
   if(!f||!f.isActiveAndEnabled||f.ActiveStateName!="Death Wound")return false;
   var c=h.GetComponent<Collider2D>();
   return c&&c.enabled&&!h.isDead&&h.isActiveAndEnabled;
 }
 static int WoundHits103(HealthManager h){
   if(!Wound103(h))return -1;
   var check=FSMUtility.LocateFSM(h.gameObject,"Death").Fsm.GetState("Hit Check");
   if(check!=null)foreach(var action in check.Actions){
     var count=action as HutongGames.PlayMaker.Actions.IntAdd;
     if(count!=null&&count.intVariable!=null)return count.intVariable.Value;
   }
   return 0;
 }
 // HealthManager emits TOOK DAMAGE before subtracting HP. The original
 // phase machine samples one threshold per hit (including the zero check).
 // Accept the next real contact even at the engine's -50 HP floor.
 static string FinalPhase104(HealthManager h){
   if(!h||h.hp>0||h.isDead||!h.isActiveAndEnabled||h.name!="Hollow Knight Boss"||
      h.gameObject.scene.name!="Room_Final_Boss_Core")return null;
   var phase=FSMUtility.LocateFSM(h.gameObject,"Phase Control");
   if(!phase||!phase.isActiveAndEnabled)return null;
   switch(phase.ActiveStateName){
     case "Idle 1":case "Idle 2":case "Idle 3":case "Idle 4":
     case "Music Idle 1":case "Music Idle 2":return phase.ActiveStateName;
   }
   return null;
 }
 static bool CombatActive80(HealthManager h){
   if(h==null||!h.isActiveAndEnabled||h.isDead)return false;
   if(h.hp<=0)return Bat86(h)||Wound103(h)||FinalPhase104(h)!=null;
   var obj=h.gameObject;
   var name=Object70(obj.name);
   bool mage=name=="Mage"||name=="Mage Knight";
   bool arena=(obj.scene.name??"").StartsWith("Room_Colosseum");
   if(!arena&&!mage)return true;
   if(mage){
     // Room_Colosseum_Gold preloads six Mages and two Mage Knights. Their
     // "Wake" states enable the real BoxCollider2D and renderer. Re-read
     // both every time so a teleport or later wave needs no manual reset.
     var body=h.GetComponent<BoxCollider2D>();
     if(body==null||!body.enabled||body.attachedRigidbody!=null&&!body.attachedRigidbody.simulated)return false;
     var f=FSMUtility.LocateFSM(obj,name);
     if(f!=null){
       string state=f.ActiveStateName;
       if(state=="Init"||state=="Sleep"||state=="Manual Sleep"||state=="Tele Away")return false;
     }
   }else if(name=="Lobster"){
     var f=FSMUtility.LocateFSM(obj,"Control");
     if(f!=null&&f.ActiveStateName=="Dormant")return false;
   }
   var view=h.GetComponent<Renderer>();
   if(view==null)view=h.GetComponentInChildren<Renderer>();
   if(view==null||!view.enabled||view.forceRenderingOff)return false;
   var sprite=view.GetComponent<tk2dSprite>();
   return sprite==null||sprite.color.a>=.06f;
 }
}
}
