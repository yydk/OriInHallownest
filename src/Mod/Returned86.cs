using UnityEngine;
namespace OriHall {
// The native Fire state writes its velocity every physics tick. Temporarily
// transfer only the flying object's motion to the mod's swept projectile.
// Unwind on pool return too, even when a room transition retires it first.
sealed class Returned86:MonoBehaviour {
 Rigidbody2D body;
 PlayMakerFSM controller;
 bool simulated,wasOn;
 Vector3 scale;
 Quaternion rotation;
 public bool owned;
 public void Take(Rigidbody2D source,bool bat,Vector2 velocity){
   body=source;controller=FSMUtility.LocateFSM(gameObject,bat?"Control":name.StartsWith("Spore Bomb")?"Spore Bomb":"Fall Barrel Control");
   wasOn=controller&&controller.enabled;scale=transform.localScale;rotation=transform.rotation;
   simulated=source.simulated;
   if(wasOn)controller.enabled=false;
   owned=true;body.velocity=Vector2.zero;body.simulated=false;
   if(bat){
     var s=scale;
     if(Mathf.Abs(velocity.x)>.01f)s.x=-Mathf.Sign(velocity.x)*Mathf.Abs(s.x);
     transform.localScale=s;
     transform.rotation=Quaternion.AngleAxis(Mathf.Atan2(velocity.y,velocity.x)*Mathf.Rad2Deg-(velocity.x<0?180:0),Vector3.forward);
   }
 }
 public void PutBack(){
   if(!owned)return;owned=false;
   if(body)body.simulated=simulated;
   transform.localScale=scale;transform.rotation=rotation;
   if(controller&&wasOn)controller.enabled=true;
 }
 void OnDisable(){PutBack();}
}
public partial class Bridge {
 static bool Firebat86(string s){return s=="Grimm Firebat"||s=="Nightmare Firebat";}
 void DropReturn86(Shot a,bool impact=false){
   if(!a.transfer86||!a.transfer86.owned)return;
   var o=a.original;
   if(impact&&o&&o.activeInHierarchy&&Object70(o.name)=="Spore Bomb"){
     a.transfer86.PutBack();
     var f=FSMUtility.LocateFSM(o,"Spore Bomb");
     if(f&&f.enabled){
       if(a.body)a.body.velocity=Vector2.zero;
       f.SetState("Explode");
       deflected.RemoveAll(q=>q.go==o);a.original=null;a.body=null;a.transfer86=null;return;
     }
   }
   if(o&&o.activeInHierarchy){
     if(ObjectPool.IsSpawned(o))o.Recycle();
     else o.SetActive(false);
   }
   if(a.transfer86)a.transfer86.PutBack();
   deflected.RemoveAll(q=>q.go==o);a.original=null;a.body=null;a.transfer86=null;
 }
}
}
