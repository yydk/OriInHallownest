using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Only remove Unity's clone suffix and duplicate index. Sword 1 and Shell, for
 // example, must never be identified by a generic substring like "shot".
 static string Object70(string n){
   int k=n.IndexOf('(');
   if(k>0&&(n.Substring(k).StartsWith("(Clone)")||k+1<n.Length&&char.IsDigit(n[k+1])))n=n.Substring(0,k).TrimEnd();
   return n.StartsWith("Black Knight ")&&n.Length==14?"Black Knight":n;
 }
 static bool Boss70(HealthManager h){
   if(h==null)return false;
   for(var tr=h.transform;tr!=null;tr=tr.parent)
     if(bossNames70.Contains(Object70(tr.name)))return true;
   var ctrl=BossSceneController.Instance;
   if(ctrl!=null&&ctrl.bosses!=null&&System.Array.IndexOf(ctrl.bosses,h)>=0)return true;
   return special!=null&&special.GetValue(h) as UnityEngine.Object!=null;
 }
 static bool CanThrow70(HealthManager h){
   return StageBody71(h);
 }
 static bool Missile70(string n){
   return missileNames70.Contains(n);
 }
 // A hitbox may have its own transform, be attached to a boss rigidbody,
 // or be a child of a pooled projectile. Never transfer the owner's body.
 static GameObject ShotRoot70(Collider2D c,HealthManager owner,out bool spring){
   spring=false;
   if(c==null)return null;
   var limit=owner!=null?owner.transform:null;
   for(var tr=c.transform;tr!=null&&tr!=limit;tr=tr.parent){
     string n=Object70(tr.name);
     if(rotorNames70.Contains(n)){spring=true;return tr.gameObject;}
     if(Missile70(n)){
       if(n=="Spore Bomb"){
         var f=FSMUtility.LocateFSM(tr.gameObject,"Spore Bomb");
         if(!f||!f.enabled||(f.ActiveStateName!="Wait"&&f.ActiveStateName!="Chase"&&f.ActiveStateName!="Ready"))return null;
       }
       if(Firebat86(n)){
         var f=FSMUtility.LocateFSM(tr.gameObject,"Control");
         if(f&&f.ActiveStateName!="Fire")return null;
       }
       var own=tr.GetComponent<Rigidbody2D>();
       if(own==null||own.bodyType==RigidbodyType2D.Static||!own.simulated)return null;
       // A crystal embedded in terrain is a hazard, not a flying shot.
       if(n=="Crystal Shot"&&own.velocity.sqrMagnitude<.04f)return null;
       return tr.gameObject;
     }
     if(springNames70.Contains(n)){
       if(n=="Ring Holder"&&c.name!="Box Big"&&c.name!="Box Small"&&c.name!="Box Up"&&c.name!="Box Impact")return null;
       if(n=="Shot Point"&&(c.attachedRigidbody==null||c.attachedRigidbody.velocity.sqrMagnitude<.04f))return null;
       spring=true;return tr.gameObject;
     }
   }
   return null;
 }
 // A tether (Xero's swords, Hornet's needle...) does not extend the boss' hurtbox.
 // The last slash is a tagged trigger in Control, not an HP hit. Only
 // sword/hammer overlap queries may dispatch the event that trigger awaits.
 static bool FinalStrike87(Collider2D c){
   if(!c||!c.enabled||!c.gameObject.activeInHierarchy||c.gameObject.layer!=11)return false;
   var obj=c.gameObject;
   if(obj.name!="Absolute Radiance"&&obj.name!="Radiance")return false;
   var f=FSMUtility.LocateFSM(obj,"Control");
   if(!f||!f.isActiveAndEnabled||f.ActiveStateName!=(obj.name=="Radiance"?"Ascend Cast":"Death Ready"))return false;
   foreach(var action in f.Fsm.ActiveState.Actions){
     var contact=action as HutongGames.PlayMaker.Actions.Trigger2dEvent;
     if(contact==null||!contact.Enabled||contact.collideTag.Value!="Nail Attack"||contact.sendEvent==null||contact.sendEvent.Name!="FINAL HIT")continue;
     f.SendEvent(contact.sendEvent.Name);
     return true;
   }
   return false;
 }
 static HealthManager HitBody70(Collider2D c){
   if(c==null||!c.enabled||!c.gameObject.activeInHierarchy||Detector80(c))return null;
   var h=c.GetComponentInParent<HealthManager>();
   if(!CombatActive80(h))return null;
   if(c.gameObject==h.gameObject)return h;
   bool spring;
   return ShotRoot70(c,h,out spring)!=null?null:h;
 }
 GameObject HostileShot(Collider2D c,HealthManager owner,out bool spring){
   spring=false;
   if(c==null||c.gameObject.layer==8||c.transform.IsChildOf(hero.transform)||c.transform.IsChildOf(transform))return null;
   var obj=ShotRoot70(c,owner,out spring);
   if(!VisibleShot71(obj)||obj==hero.gameObject||obj==bladeSource)return null;
   for(int j=0;j<deflected.Count;j++)if(deflected[j].go==obj)return null;
   return obj;
 }
 static void Push70(HealthManager h,Vector2 force,float speed){
   if(!CanThrow70(h)||Boss70(h)||force.sqrMagnitude<.0001f||speed<=0)return;
   var body=h.GetComponent<Rigidbody2D>();
   var shape=h.GetComponent<Collider2D>();
   if(body==null||shape==null||!shape.enabled||!body.simulated||body.bodyType==RigidbodyType2D.Static)return;
   var recoil=h.GetComponent<Recoil>();
   Vector2 dir=force.normalized;
   if(recoil!=null&&recoil.isActiveAndEnabled){
     int side=Mathf.Abs(dir.x)>=Mathf.Abs(dir.y)?(dir.x<0?2:0):(dir.y>0?1:3);
     if(!recoil.IsRecoiling)recoil.RecoilByDirection(side,Mathf.Clamp(speed/12f,.45f,2.4f));
     return;
   }
   if(body.bodyType!=RigidbodyType2D.Dynamic)return;
   Vector2 v=dir*speed;
   var cast=Physics2D.BoxCast(shape.bounds.center,shape.bounds.size*.92f,0,dir,speed*Time.fixedDeltaTime+.12f,1<<8);
   if(cast.collider!=null&&!cast.collider.isTrigger)v-=cast.normal*Mathf.Min(0,Vector2.Dot(v,cast.normal));
   body.velocity=v;
 }
}
}
