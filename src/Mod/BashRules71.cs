using System.Collections.Generic;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // Boss identity is independent of bashability: it still protects respawns,
 // prevents direct velocity writes, and leaves the native FSM in control.
 static bool Round71(string state){
   return state=="Inflate"||state=="Deflate"||state=="Balloon"||state=="Balloon Antic"||
     state=="Balloon Tele In"||state=="Balloon Retry"||state=="Fire Pause"||state=="Fire Repeat"||
     state.StartsWith("Fire Low ")||state.StartsWith("Fire Mid ")||state.StartsWith("Fire High ");
 }
 static bool StageBody71(HealthManager h,Collider2D bashBody){
   if(!CombatActive80(h))return false;
   string name=Object70(h.name);
   // The mother takes a child from the cage, sends SPAWN, then reuses it
   // after Death. A pooled child can already have HP and an enabled collider.
   // Only the detached enemy in Chase is a bash target. Keep the shared
   // exclusions for the enemy HUD and for non-bash pushes.
   if(name=="Hatcher Baby Spawner"){
     if(!bashBody||!(bashBody is BoxCollider2D)||bashBody.gameObject!=h.gameObject||
        h.gameObject.layer!=11||!bashBody.enabled||!h.gameObject.activeInHierarchy)return false;
     var control=FSMUtility.LocateFSM(h.gameObject,"Control");
     if(!control||!control.isActiveAndEnabled||control.ActiveStateName!="Chase")return false;
   }else if(excludedNames70.Contains(name))return false;
   if(name=="Parasite Balloon Spawner"){
     var active=FSMUtility.LocateFSM(h.gameObject,"Control");
     if(!active||!active.isActiveAndEnabled||active.ActiveStateName!="Chase - In Sight")return false;
   }
   var root=h.transform;
   bool col=(h.gameObject.scene.name??"").StartsWith("Room_Colosseum");
   for(var t=root;t!=null;t=t.parent){
     string n=Object70(t.name);
     if(fixedNames70.Contains(n)||n=="Lord Fool"||n.StartsWith("Colosseum Cage")||n=="colosseum_main_cage"||
       n=="cage_gate"||n=="Audience"||n=="Spectators"||n=="Corpse"||n.StartsWith("Corpse "))return false;
     if(n=="Grimm Boss"||n=="Nightmare Grimm Boss"){
       var f=FSMUtility.LocateFSM(t.gameObject,"Control");
       if(f!=null&&Round71(f.ActiveStateName??""))return false;
     }
   }
   // CombatActive80 already checked the live arena sprite and wave state.
   if(col)return Mathf.Abs(root.position.z)<=3.5f;
   var view=h.GetComponent<Renderer>();
   if(view!=null){
     if(!view.enabled||view.forceRenderingOff)return false;
     var sprite=h.GetComponent<tk2dSprite>();
     if(sprite!=null&&sprite.color.a<.06f)return false;
   }
   return true;
 }
 static bool BodyCollider71(HealthManager h,Collider2D c){
   if(h==null||c==null||!c.enabled||!c.gameObject.activeInHierarchy)return false;
   int layer=c.gameObject.layer;
   if(layer!=11&&layer!=19)return false;
   if(c.isTrigger&&c.bounds.size.sqrMagnitude>65){
     // Radiance uses a trigger polygon for her body. An animated or scaled
     // body still counts, but large child triggers never inherit this exception.
     if(c.gameObject!=h.gameObject||!(c is PolygonCollider2D))return false;
     string n=Object70(h.name);
     if(n!="Radiance"&&n!="Absolute Radiance")return false;
   }
   if(c.gameObject!=h.gameObject){
     var d=c.GetComponent<DamageHero>();
     if(d==null||!d.isActiveAndEnabled||layer!=11)return false;
   }
   if(c.attachedRigidbody!=null&&!c.attachedRigidbody.simulated)return false;
   if(!StageBody71(h,c))return false;
   if((h.gameObject.scene.name??"").StartsWith("Room_Colosseum")){
     var r=h.GetComponent<Renderer>();
     if(r==null)r=h.GetComponentInChildren<Renderer>();
     if(r==null||!r.enabled||r.forceRenderingOff)return false;
     // Renderer.isVisible is stale until the first render and includes non-game
     // cameras. Check the actual gameplay camera and the live sprite instead.
     var cam=Camera.main;
     if(cam!=null){
       var v=cam.WorldToViewportPoint(r.bounds.center);
       if(v.z<0||v.x<-.04f||v.x>1.04f||v.y<-.07f||v.y>1.07f)return false;
     }
     var b=r.bounds;var point=c.ClosestPoint(b.center);
     if(!b.Contains(new Vector3(point.x,point.y,b.center.z)))return false;
   }
   return true;
 }
 static float BashForce71(HealthManager h){
   if(!Boss70(h))return 1.5f;
   string n=Object70(h.name);
   if(n=="Ghost Warrior Marmu")return 1.4f;
   // MagnitudeMultiplier goes to HK Recoil, including its own terrain sweep.
   // Heavy bosses may react to damage but receive no forced displacement.
   return lightNames70.Contains(n)?.74f:0;
 }
 static bool VisibleShot71(GameObject go){
   if(go==null||!go.activeInHierarchy)return false;
   var renderer=go.GetComponent<Renderer>();
   return renderer==null||renderer.enabled&&!renderer.forceRenderingOff;
 }

 // Only the explicitly placed golden sparks are registered. Scenery and
 // breakable lamp sprites never enter this list.
 sealed class Lamp71 {
   public Renderer part;
   public string tag84;
   public Vector2 At{get{return part.bounds.center;}}
   public bool Live{
     get{
       if(part==null||!part.enabled||part.forceRenderingOff||!part.gameObject.activeInHierarchy)return false;
       var sr=part as SpriteRenderer;
       return (sr==null||sr.sprite!=null&&sr.color.a>.08f)&&part.bounds.size.sqrMagnitude>.01f;
     }
   }
 }
 readonly List<Lamp71> lamps71=new List<Lamp71>();
 int lightScene71=-1;
 float bashScale71=1;
 void Lamps71(){
   var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
   if(lightScene71==scene.handle||!scene.isLoaded)return;
   lamps71.Clear();lightScene71=scene.handle;
   if(scene.name=="Mines_30"||scene.name=="Mines_31"||scene.name.StartsWith("White_Palace_"))AddLights82(scene);
 }
 void FindLamp71(Vector2 p,float radius,Vector2 mouse,bool screen,ref float best,ref Target choice){
   Lamps71();
   foreach(var lamp in lamps71){
     if(!lamp.Live)continue;
     Vector2 at=lamp.At;float d=(p-at).sqrMagnitude;
     if(d>radius*radius)continue;
     float score=screen?(ScreenPoint(at)-mouse).sqrMagnitude:d;
     if(score>=best||!ClearLine(p,at))continue;
     choice=new Target{lamp=lamp,spring=true};best=score;
   }
 }
}
}
