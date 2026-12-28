using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // These objects keep their HK controllers and their own collision rules.
 enum Return146 { None, Thorn, Shell, Core, Seeker }
 static Return146 Kind146(string label,int layer){
   if(layer==17&&label=="Spike Ball")return Return146.Thorn;
   if(layer==26&&label=="Corpse Jellyfish")return Return146.Core;
   if(layer==11){
     if(label=="Lil Jellyfish")return Return146.Seeker;
     if(label=="Jellyfish"||label=="Jellyfish GG")return Return146.Shell;
   }
   return Return146.None;
 }
 static bool ActiveReturn146(Return146 k,string state){
   switch(k){
    case Return146.Thorn:return state=="Idle";
    case Return146.Core:return state=="State 1";
    case Return146.Seeker:return state=="Startle"||state=="Chase";
    case Return146.Shell:return !string.IsNullOrEmpty(state);
    default:return false;
   }
 }
 static bool ReadyReturn146(Return146 k,Collider2D c,HealthManager hp){
   if(!c||!c.enabled||!c.gameObject.activeInHierarchy)return false;
   var body=c.attachedRigidbody;
   if(!body||body.gameObject!=c.gameObject||!body.simulated||body.bodyType==RigidbodyType2D.Static)return false;
   if(k==Return146.Shell||k==Return146.Seeker){
     if(!hp||hp.gameObject!=c.gameObject||hp.hp<=0||hp.isDead)return false;
   }
   if(k==Return146.Thorn&&!FSMUtility.ContainsFSM(c.gameObject,"damages_enemy"))return false;
   var control=FSMUtility.LocateFSM(c.gameObject,k==Return146.Thorn?"spike ball control":
       k==Return146.Core?"corpse":k==Return146.Seeker?"Lil Jelly":"Jellyfish");
   return control&&control.isActiveAndEnabled&&ActiveReturn146(k,control.ActiveStateName)&&
       (k!=Return146.Thorn||control.FsmVariables.FindFsmGameObject("Nail Object")!=null);
 }
 // Give GetFsmFloat the normal nail sender without creating an extra physical
 // strike. The ball handles its own 22-unit throw, damage, gravity and sounds.
 void ReturnThorn146(Collider2D c,Vector2 direction){
   var f=FSMUtility.LocateFSM(c.gameObject,"spike ball control");
   if(!f||f.ActiveStateName!="Idle")return;
   var obj=f.FsmVariables.FindFsmGameObject("Nail Object");
   if(obj==null)return;
   var sender=FreeNail146();
   sender.Aim146(Angle146(direction));
   obj.Value=sender.gameObject;
   f.SendEvent("NAIL");
 }
 static float Angle146(Vector2 direction){
   return Mathf.Repeat(Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg,360);
 }
 bool BladeThorn146(Collider2D c,Move move,Vector2 origin,Vector2 foot){
   if(c.gameObject.layer!=17||Object70(c.name)!="Spike Ball")return false;
   if(!ReadyReturn146(Return146.Thorn,c,null))return true;
   int id=c.gameObject.GetInstanceID();
   if(struck.Contains(id))return true;
   var at=c.ClosestPoint(origin);
   if(trailIndex!=4&&trailIndex!=6&&(at.x-foot.x)*swordFace<-.54f||!ClearLine(origin,at,c))return true;
   struck.Add(id);
   var dir=move==poke?Vector2.down:move==upper||move==airUp?Vector2.up:Vector2.right*swordFace;
   ReturnThorn146(c,dir);
   if(Has(44))ResetMovement100();
   return true;
 }
 // On a nail contact this projectile receives COLLIDE, not NAIL.
 // Its own FSM decides when to create the pooled explosion. Don't hit
 // the explosion or take ownership of the bomb after a successful redirect.
 bool BladeSpore147(Collider2D c,Move move,Vector2 origin,Vector2 foot){
   if(c.gameObject.layer!=17||Object70(c.name)!="Spore Bomb")return false;
   var body=c.attachedRigidbody;
   if(!c.enabled||!c.gameObject.activeInHierarchy||!body||body.gameObject!=c.gameObject||
      !body.simulated||body.bodyType==RigidbodyType2D.Static)return true;
   var control=FSMUtility.LocateFSM(c.gameObject,"Spore Bomb");
   if(!control||!control.isActiveAndEnabled)return true;
   var state=control.ActiveStateName;
   bool impact=state=="Wait"||state=="Chase";
   if(!impact&&state!="Ready")return true;
   int id=c.gameObject.GetInstanceID();
   if(struck.Contains(id))return true;
   var at=c.ClosestPoint(origin);
   if(trailIndex!=4&&trailIndex!=6&&(at.x-foot.x)*swordFace<-.54f||!ClearLine(origin,at,c))return true;
   struck.Add(id);
   // NailSlash tests downwards recoil independently of the bomb's
   // transition. The live fuse is bounceable too. A gas cloud is not.
   var no=move==poke?c.GetComponent<NonBouncer>():null;
   bool pogo=move==poke&&(no==null||!no.active);
   bool redirected=Has(44)&&ParryShot(c);
   if(pogo){
     if(!redirected)Refresh71("spore");
     ContactResponse135(move);
   }
   if(!redirected&&impact)control.SendEvent("COLLIDE");
   return true;
 }
 void ReturnBash146(Target t,Vector2 direction){
   if(!ReadyReturn146(t.return146,t.col,t.hp))return;
   switch(t.return146){
    case Return146.Thorn:ReturnThorn146(t.col,direction);return;
    case Return146.Shell:
     // One ordinary nail hit. EnemyDeathEffectsBubble chooses and launches
     // the corpse. Never hit the resulting corpse or spawn another mine.
     Deliver(t.hp.gameObject,new HitInstance{
       Source=bladeSource,AttackType=AttackTypes.Nail,Direction=Angle146(direction),
       DamageDealt=SwordDamage81(1,t.hp),Multiplier=1f,MagnitudeMultiplier=1f,
       CircleDirection=false,IgnoreInvulnerable=false});
     return;
    case Return146.Core:
    case Return146.Seeker:
     // Single impulse at the native horizontal corpse launch speed. ChaseObjectV2
     // can immediately steer back. No hit, artificial lifetime or parry list.
     t.col.attachedRigidbody.velocity=direction.normalized*35f;
     return;
   }
 }
 // Invulnerability alone does not block a projectile's HeroBox enter event.
 // Own one pair only. Never change a collision already ignored by the game.
 Collider2D heldShot146,heldBox146;
 bool thrown146,advanced146;
 float throwTick146;
 void GuardBash146(Target t){
   if(t==null||(t.return146!=Return146.Seeker&&t.return146!=Return146.Thorn))return;
   RestorePair146();
   if(!hurtBox||!hurtBox.enabled||!t.col||Physics2D.GetIgnoreCollision(t.col,hurtBox))return;
   Physics2D.IgnoreCollision(t.col,hurtBox,true);
   heldShot146=t.col;heldBox146=hurtBox;thrown146=false;
 }
 void ThrowPair146(Target t){
   if(heldShot146&&t!=null&&t.col==heldShot146){
     throwTick146=Time.fixedTime;thrown146=true;advanced146=false;
   }
 }
 void CheckPair146(){
   if(!thrown146)return;
   if(!heldShot146||!heldBox146||!heldShot146.enabled||!heldBox146.enabled||
      !heldShot146.gameObject.activeInHierarchy||!heldBox146.gameObject.activeInHierarchy||
      Time.fixedTime-throwTick146>=Data135.BashInvincible||
      (advanced146&&!heldShot146.bounds.Intersects(heldBox146.bounds)))RestorePair146();
   // Called at the beginning of FixedUpdate, before collision detection.
   // A swept crossing can start with two disjoint boxes.
   else advanced146=true;
 }
 void RestorePair146(){
   if(heldShot146&&heldBox146&&heldShot146.gameObject.activeInHierarchy&&heldBox146.gameObject.activeInHierarchy)
     Physics2D.IgnoreCollision(heldShot146,heldBox146,false);
   heldShot146=heldBox146=null;thrown146=false;
 }
}
}
