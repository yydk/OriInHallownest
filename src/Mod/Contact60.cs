using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 const float SpearExpansion=2f;
 // Full brightness rim is ~335 px from the player at 720p, 43.2 px per unit.
 float FlashReach{get{return 8.64f*Size85*tune138[Tune138.FlashRadius];}}
 bool openingFlash,hammerBraked,slamHit;
 readonly HashSet<int> openingHits=new HashSet<int>();
 readonly RaycastHit2D[] hammerSweep=new RaycastHit2D[64];
 bool EnemyBody(Collider2D c,out HealthManager hp){
   hp=null;
   if(c==null||c.gameObject.layer==8||c.gameObject.layer==13||c.gameObject.layer==22||
      c.transform.IsChildOf(hero.transform)||c.isTrigger&&c.bounds.size.sqrMagnitude>65)return false;
   hp=HitBody70(c);
   return hp!=null;
 }
 bool ContactSlam(float dt,ref float y){
   var b=hull.bounds;var origin=Center;
   float depth=b.extents.y+.16f;
   int n=Physics2D.BoxCastNonAlloc(origin,new Vector2(Mathf.Max(b.size.x,1.46f*Size85*tune138[Tune138.HammerRange]),.16f),0,Vector2.down,hammerSweep,depth-y*dt);
   float first=9999,floor=9999;Vector2 point=origin;Collider2D hit=null,support=null;
   for(int i=0;i<n;i++){
     var h=hammerSweep[i];var c=h.collider;
     if(c==null)continue;
     if(c.gameObject.layer==8&&!c.isTrigger){if(h.distance<floor){floor=h.distance;support=c;}continue;}
     HealthManager hp;
     if(h.distance>=first||c.bounds.min.y>=origin.y)continue;
     if(EnemyBody(c,out hp)){
       if(diving83&&c.gameObject.layer!=(int)GlobalEnums.PhysLayers.INTERACTIVE_OBJECT)continue;
     }else if(!HardBounce81(c))continue;
     if(!ClearLine(origin,c.ClosestPoint(origin),c))continue;
     first=h.distance;point=h.point;hit=c;
   }
   // Projectiles can cross the descending hammer between physics ticks.
   // Limit the swept contact to the first blocking surface, even for a
   // scrambled BoxCastNonAlloc result. Never deflect through a floor.
   if(Has(44)){
     float end=Mathf.Min(Mathf.Min(first,floor),depth-y*dt);
     for(int j=0;j<n;j++){
       var h=hammerSweep[j];var c=h.collider;
       if(c!=null&&h.distance<=end&&c.gameObject.layer!=8&&c.bounds.min.y<origin.y&&ClearLine(origin,c.ClosestPoint(origin),c))
         ParryShot(c,true);
     }
     if(shots.Count>0)CutShots100(origin,Vector2.down*end,.73f*Size85*tune138[Tune138.HammerRange],true);
   }
   if(diving83){
     // The cast is not ordered. Resolve the nearest floor or hard surface
     // before accepting any body. Share the hit list with the landing/waves.
     float limit=Mathf.Min(first,floor);
     for(int i=0;i<n;i++){
       var h=hammerSweep[i];var c=h.collider;HealthManager hp;
       if(c==null||h.distance>=limit||c.bounds.min.y>=origin.y||
          c.gameObject.layer==(int)GlobalEnums.PhysLayers.INTERACTIVE_OBJECT||!EnemyBody(c,out hp))continue;
       var target=c.ClosestPoint(origin);
       if(!ClearLine(origin,target,c)||!smashed.Add(hp.GetInstanceID()))continue;
       if(HitSkill(hp,origin,target,Wisp.HammerSlam,Skill.Smash,Vector2.down))
         RangeBurst(6026,target,JumpUnit85,1.25f,1,-Turn90);
     }
   }
   if(hit==null||first>=floor){DiveFloor71(support,b,-y*dt);return false;}
   // Stop at the top face even at the 60-unit/s plunge speed. The floor
   // branch must never run afterwards, including when the target dies.
   float travel=Mathf.Max(0,first-depth);
   if(travel>0)rb.position+=Vector2.down*travel;
   y=0;peakDown=drop=0;castReleased=slamHit=true;shortDrop=false;castTime=0;castEnd=ReboundLength;
   if(point==Vector2.zero)point=Center+Vector2.down*b.extents.y;
   if(Spike71(hit)||HardSurface81(hit))SpikeSound80(hit,point);
   ReleaseSound("cast");GroundImpact(point,true,true);
   Area(point,4.3f*Size85,Wisp.HammerSlam,Skill.Smash,smashed);
   SetPose("HammerAirSlamLandBounce",0,false,"HammerAirSlamLandBounce");
   return true;
 }
 // 19347 -> 19812 -> 20292 -> 17731. Draw() removes the root offset
 // from the skin, so apply it exactly once to the actual player collider.
 const float ReboundLength=.38f,ReboundRate=(35f/60f)/ReboundLength;
 void ReboundStep(float dt,ref float y){
   float t=Mathf.Min(castTime,ReboundLength)*ReboundRate;
   float delta=rig.RootAt("HammerAirSlamLandBounce",t).y
              -rig.RootAt("HammerAirSlamLandBounce",Mathf.Max(0,t-ReboundRate*dt)).y;
   if(delta>0&&Roof(hull.bounds)){StopSkill();y=0;return;}
   y=delta*.30f*Unit/dt;
   SetPose("HammerAirSlamLandBounce",t,false,"HammerAirSlamLandBounce");
   gearFade=Mathf.Clamp01((castEnd-castTime)*9);
   if(castTime>=castEnd)StopSkill();
 }
}
}
