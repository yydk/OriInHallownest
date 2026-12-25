using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // Only the live swarm uses this contact hazard. Let the original FSM
 // own its lifetime, damage and direction after the short recoil.
 static bool BeeFlight122(string scene,string state){
   return (scene=="Hive_05"||scene=="GG_Hive_Knight")&&state=="Swarm";
 }
 static bool LiveBee122(Collider2D c){
   if(!(c is CircleCollider2D)||!c.enabled||c.gameObject.layer!=11||
      !c.gameObject.activeInHierarchy||Object70(c.name)!="Bee Dropper")return false;
   var go=c.gameObject;
   var body=c.attachedRigidbody;
   if(!body||body.gameObject!=go||!body.simulated)return false;
   var contact=go.GetComponent<DamageHero>();
   var sprite=go.GetComponent<Renderer>();
   if(!contact||!contact.isActiveAndEnabled||!sprite||!sprite.enabled||sprite.forceRenderingOff)return false;
   var f=FSMUtility.LocateFSM(go,"Control");
   return f&&f.isActiveAndEnabled&&BeeFlight122(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,f.ActiveStateName);
 }
 static void PushBee122(Collider2D c,Vector2 dir){
   var recoil=c.GetComponent<Recoil>();
   if(!recoil||!recoil.isActiveAndEnabled||recoil.IsRecoiling||dir.sqrMagnitude<.0001f)return;
   int side=Mathf.Abs(dir.x)>=Mathf.Abs(dir.y)?(dir.x<0?2:0):(dir.y>0?1:3);
   recoil.RecoilByDirection(side,.32f);
 }

 enum Encounter122 { None, Grove, Town, City, Web }
 static Encounter122 Identify122(string scene,string name,string parent,string grandparent,
     bool rescued,bool dead,bool free,bool defeated){
   if(!rescued||dead)return Encounter122.None;
   if(scene==Grove89&&name=="Zote Buzzer Convo")return Encounter122.Grove;
   if(defeated)return Encounter122.None;
   if(scene=="Town"&&name=="Zote Town"&&parent=="_NPCs")return Encounter122.Town;
   if(scene=="Ruins1_06"&&name=="Zote Ruins"&&parent==null)return Encounter122.City;
   if(scene=="Deepnest_33"&&free&&name=="NPC"&&parent=="Faller"&&grandparent=="Zote Deepnest")return Encounter122.Web;
   return Encounter122.None;
 }
 static Encounter122 EncounterOf122(PlayMakerFSM npc){
   var p=PlayerData.instance;
   if(!npc||!npc.gameObject.activeInHierarchy||p==null)return Encounter122.None;
   var parent=npc.transform.parent;
   return Identify122(npc.gameObject.scene.name,Object70(npc.name),parent?parent.name:null,
     parent&&parent.parent?parent.parent.name:null,p.zoteRescuedBuzzer,p.zoteDead,p.zoteRescuedDeepnest,p.zoteDefeated);
 }
 static bool Reply122(Encounter122 who,string key){
   switch(who){
     case Encounter122.Grove:return key=="ZOTE_BUZZER_2";
     case Encounter122.Town:return key=="ZOTE_TOWN_2"||key=="ZOTE_TOWN_REPEAT";
     case Encounter122.City:return key=="ZOTE_CITY_REPEAT";
     case Encounter122.Web:return key=="ZOTE_DEEPNEST_2";
     default:return false;
   }
 }
}
}
