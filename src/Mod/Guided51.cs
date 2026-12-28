using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // StandardSpiritFlameProjectile, sharedassets2 18194, keys at 360.
 // Signed lobes place consecutive shots on opposite sides of the target line.
 static readonly float[] turretBend={
   0,0,14.452122f,14.452122f,
   .30621865f,1.9890546f,.39843464f,.39843464f,
   1,0,-5.8589659f,-5.8589659f};
 const float boltFlight=.20f;
 readonly List<Shot> fadingTrails=new List<Shot>(20);
 Target SentryTarget(Vector2 from){
   int n=Physics2D.OverlapCircleNonAlloc(from,Wisp.SentryRange*Size85*tune138[Tune138.SentryRange],targets);
   float best=Wisp.SentryRange*Wisp.SentryRange*Size85*Size85*tune138[Tune138.SentryRange]*tune138[Tune138.SentryRange];
   Collider2D chosen=null;HealthManager enemy=null;
   for(int i=0;i<n;i++){
     var c=targets[i];if(c==null||c.gameObject.layer==8||c.gameObject.layer==13||c.gameObject.layer==22||c.transform.IsChildOf(hero.transform))continue;
     var hp=HitBody70(c);
     if(!CombatActive80(hp)||PassiveMantis147(hp))continue;
     // Prefer the body's collider over a large AI wake-up trigger.
     if(c.isTrigger&&c.bounds.size.sqrMagnitude>80)continue;
     var dist=((Vector2)c.bounds.center-from).sqrMagnitude;
     if(dist>=best)continue;
     best=dist;chosen=c;enemy=hp;
   }
   return chosen==null?null:new Target{hp=enemy,col=chosen};
 }
 void ShootBolt(Shot source,Target target){
   Vector2 d=target.At-source.p;
   float distance=d.magnitude;
   source.v=d.normalized;
   float duration=Mathf.Clamp(distance/Mathf.Max(8,SourceCurves.At(turretVelocity,distance)),.105f,boltFlight);
   var bolt=NewShot(Skill.Sentry,source.p,d/duration,Wisp.ShotDamage,duration);
   bolt.bolt=true;bolt.offset=source.p;bolt.victim=target;bolt.radius=.22f*Size85;
   bool high=(source.shotNumber++&1)!=0;
   Vector2 normal=new Vector2(-source.v.y,source.v.x);
   if(normal.y<0)normal=-normal;
   float spread=Mathf.Min(1.55f*Size85,distance*.153f);
   bolt.bend=normal*(high?spread:-spread*.73f);
   AtSound("spiritSentryProjectileFly",source.p,.225f,.052f);
 }
 void BoltTick(Shot a,float dt){
   // The bolt only resolves against its locked target. A platform, a second
   // enemy crossing the arc or the turret expiring cannot consume this hit.
   var target=a.victim;
   if(target==null||!target.Valid||PassiveMantis147(target.hp)){EndShot(a,false);return;}
   Vector2 dest=target.At;
   float u=Mathf.Clamp01(a.age/a.life);
   a.p=Vector2.Lerp(a.offset,dest,u)+a.bend*SourceCurves.At(turretBend,u);
   Vector2 delta=a.p-a.prev;
   a.v=delta/dt;a.travel+=delta.magnitude;
   if(u<1)return;
   if(HitSkill(target.hp,a.prev,dest,a.power,Skill.Sentry,delta.normalized))a.hits++;
   EndShot(a,true);
 }
 static void DrawFlightTrail(Shot a,Vector2 local,Vector2 feet,float blend,float[] data,ref int index,ref int pathSlot){
   if(pathSlot>=SpiritLight.PathCount||a.path==null||a.path.Count==0)return;
   float age=Mathf.Max(0,a.age-Time.fixedDeltaTime*(1-blend));
   if(age<.002f)return;
   float fade=TrailFade(a),theta=Angle44(a.v);
   int begin=index;
   if(a.bolt){
     RangedDraw(data,ref index,2460,local,age,.76f,theta,fade);
   }else{
     // Reuse a steady-state particle frame after the initial fill. Particle
     // age is measured against real positions, not the cache's X coordinate.
     RangedDraw(data,ref index,7515,local,LoopTail(age,.25f,.39f),1,theta,fade);
   }
   if(begin==index)return;
   SampleHistory(a,local,feet,blend,data,pathSlot);
   data[index-7]=++pathSlot;
   data[index-2]=Mathf.Min(age,a.bolt?.20f:a.charged?.205f:.156f);
   data[index-1]=a.alive?0:Mathf.Clamp01((Time.time-a.ended)/TrailLife(a));
 }
 void KeepTrail(Shot a){
   if(a.path==null||a.path.Count<2||(!a.bolt&&a.kind!=Skill.Arc))return;
   a.ended=Time.fixedTime;
   if(fadingTrails.Count>=20)fadingTrails.RemoveAt(0);
   fadingTrails.Add(a);
 }
 static float TrailLife(Shot a){return a.bolt?.105f:a.charged?.17f:.125f;}
 static float TrailFade(Shot a){
   return a.alive?1:1-Mathf.SmoothStep(0,1,Mathf.Clamp01((Time.time-a.ended)/TrailLife(a)));
 }
}
}
