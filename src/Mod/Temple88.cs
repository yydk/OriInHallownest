using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // HK's Blocker owns both a hurtbox and an identically sized solid body.
 // Its separate Attack Range drives Close and FAR. Keep its rear edge,
 // height, animation, attack timings and external wake range intact.
 void ElderRange88(HealthManager h){
   if(!enabledOri||!h||!h.name.StartsWith("Blocker")||!FSMUtility.LocateFSM(h.gameObject,"Blocker Control"))return;
   var t=h.transform.Find("Attack Range");var body=h.GetComponent<BoxCollider2D>();
   var box=t?t.GetComponent<BoxCollider2D>():null;
   if(!body||!box||!box.isTrigger)return;
   float mid=t.InverseTransformPoint(body.transform.TransformPoint(body.offset)).x;
   float d=box.offset.x-mid,extra=(Mathf.Abs(d)+box.size.x*.5f)*.55f;
   box.size+=Vector2.right*extra;
   box.offset+=Vector2.right*(Mathf.Sign(d)*extra*.5f);
 }
 static HealthManager OpenBody88(Collider2D terrain){
   if(terrain.name!="Terrain Block")return null;
   var h=terrain.GetComponentInParent<HealthManager>();
   if(!h||h.IsInvincible||!h.name.StartsWith("Blocker")||!FSMUtility.LocateFSM(h.gameObject,"Blocker Control"))return null;
   return HitBody70(h.GetComponent<Collider2D>())==h?h:null;
 }
 // Some plank meshes extend past the breakable's interaction box. Only
 // pair the exact Hero Solid with its own intact, hittable parent.
 static Breakable Plank88(Collider2D c){
   if(!c)return null;
   if(c.gameObject.layer==8&&c.name!="Hero Solid")return null;
   if(c.gameObject.layer!=8&&!c.name.StartsWith("Plank Solid"))return null;
   var wood=c.GetComponentInParent<Breakable>();
   if(!wood||!wood.isActiveAndEnabled||!wood.name.StartsWith("Plank Solid"))return null;
   var box=wood.GetComponent<Collider2D>();
   return box&&box.enabled?wood:null;
 }
 void WoodHit88(Breakable wood,Vector2 point,Vector2 dir,bool arrow){
   if(!wood)return;
   var src=bladeSource;
   if(arrow){
     var parent=wood.transform.parent;
     var f=parent?FSMUtility.LocateFSM(parent.gameObject,"Spell Destroy"):null;
     if(f&&f.isActiveAndEnabled&&f.ActiveStateName=="Idle")f.SendEvent("SPELL");
     if(!wood||!wood.gameObject.activeInHierarchy)return;
   }else if(!struck.Add(wood.GetInstanceID()))return;
   var hit=new HitInstance{Source=src,AttackType=arrow?AttackTypes.Spell:AttackTypes.Nail,
     Direction=Mathf.Repeat(Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg,360),DamageDealt=1,Multiplier=1,MagnitudeMultiplier=1};
   if(!Deliver(wood.gameObject,hit))return;
   if(!arrow)AtSound("oriSwordHit.oriHitDestructable",point,.245f,.085f);
 }
 void CutUnderfoot88(){
   var b=hull.bounds;
   var hit=Physics2D.Raycast(b.center,Vector2.down,b.extents.y+.22f,1<<8);
   if(hit.collider)WoodHit88(Plank88(hit.collider),hit.point,Vector2.down,false);
 }
}
}
