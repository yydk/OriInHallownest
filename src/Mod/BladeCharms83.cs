using GlobalEnums;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 static float Reach83(bool pride,bool longer){
   return pride?(longer?1.40f:1.25f):longer?1.15f:1f;
 }
 float Heavy83{get{return Charm83(15)?1.75f:1f;}}
 void ArrowPass83(Shot a,HealthManager hp,Vector2 point,Vector2 dir){
   if(!a.touched.Add(hp.GetInstanceID()))return;
   bool landed=a.split||HitSkill(hp,a.p,point,a.power,Skill.Arc,dir);
   if(a.split)CollectArrow(a,hp,point,dir);
   else if(landed&&a.linked)ArcJump(hp,point,a.power);
   if(landed)a.hits++;
   // Keep the live arrow and its continuous trail. Only replay the original
   // impact prefab at each distinct target, never the projectile's EndShot.
   AtSound(landed?"oriBowArrowHit":"oriBowArrowHit.oriHitBlocked",point,.4f,.032f);
   if(lumina.MoonOn)RangeBurst(a.charged?6028:6031,point,a.charged?.79f:.69f,.45f);
   else lumina.Impact(point,landed);
 }

 // The front ribbon of 5006 (MoonTrail 21901) spans local x=2.2..6.8,
 // y=-2.4..3.5. Keep the brightest part centred on the moving hurt volume.
 const float WavePivot83=5.1f,WaveSpan83=5.9f;
 void Elegy83(Move m){
   if(!FullHealth&&!(FuryThreshold83&&Charm83(6)))return;
   Vector2 dir=m==poke?Vector2.down:m==upper||m==airUp?Vector2.up:Vector2.right*swordFace;
   Vector2 origin=Center;
   if(dir.y==0&&hero.cState.onGround)origin.y+=.64f*Size85;
   var wave=NewShot(Skill.Edge,origin,dir*36f*Size85,Ratio84(Hit81.Elegy)*SwordDamage81(1),.48f);
   wave.radius=.58f*Size85*(Charm83(13)?1.35f:1f);
 }
 readonly RaycastHit2D[] beamHits83=new RaycastHit2D[64];
 GameObject beamSource83;
 // Elegy already snapshots the rounded sword damage with Strength.
 float BeamFactor87(HealthManager hp){
   return damage81.stacking==0?AttackFactor(hp):AttackFactor(hp,Strength87)/Strength87;
 }
 void TickElegy83(Shot a,float dt){
   // Give the sword's leading edge priority at close range.
   const float delay=.05f;
   if(a.age<=delay)return;
   Vector2 dir=a.v.normalized;
   float distance=a.v.magnitude*Mathf.Min(dt,a.age-delay);
   int surfaces=Physics2D.RaycastNonAlloc(a.p,dir,beamHits83,distance,1<<8);
   bool blocked=false;
   for(int j=0;j<surfaces;j++){
     var wall=beamHits83[j];
     if(wall.collider==null||wall.collider.isTrigger||wall.distance>distance)continue;
     blocked=true;distance=wall.distance;
   }
   float height=WaveSpan83*a.radius;
   Vector2 size=new Vector2(1.52f*a.radius,height);
   int n=Physics2D.CapsuleCastNonAlloc(a.p,size,CapsuleDirection2D.Vertical,dir.x==0?90:0,dir,beamHits83,distance);
   for(int i=0;i<n;i++){
     var c=beamHits83[i].collider;
     if(c==null||c.gameObject.layer==8||c.gameObject.layer==13||c.gameObject.layer==(int)PhysLayers.INTERACTIVE_OBJECT)continue;
     HealthManager hp=HitBody70(c);
     if(hp==null||a.touched.Contains(hp.GetInstanceID()))continue;
     Vector2 point=c.ClosestPoint(a.p+dir*beamHits83[i].distance);
     if(!ClearLine(a.p,point,c))continue;
     a.touched.Add(hp.GetInstanceID());
     if(beamSource83==null){
       beamSource83=new GameObject("Ori | Elegy");beamSource83.transform.SetParent(transform,false);
       beamSource83.layer=bladeSource.layer;
     }
     beamSource83.transform.position=new Vector3(a.p.x,a.p.y,hero.transform.position.z);
     float angle=Angle44(dir);
     var hit=new HitInstance{Source=beamSource83,AttackType=AttackTypes.NailBeam,
       DamageDealt=Mathf.Max(1,Mathf.RoundToInt(a.power*BeamFactor87(hp))),
       Direction=Mathf.Repeat(angle*Mathf.Rad2Deg,360),Multiplier=1,MagnitudeMultiplier=Heavy83,
       CircleDirection=false,IgnoreInvulnerable=true};
     int before=hp.hp;
     if(!Deliver(hp.gameObject,hit)||hp!=null&&hp.hp>=before)continue;
     if(lumina.MoonOn)RangeBurst(6030,point,.76f,.56f,.76f,angle);
     else lumina.Impact(point,true);
     AtSound("oriSwordHit",point,.24f,.06f);
   }
   a.p+=dir*distance;
   if(blocked||a.age>=a.life)a.alive=false;
 }
 // Use the light.bin spline in the existing non-Moon renderer as well.
 static float WaveAge83(Shot a){return .091f;}
 static float WaveAlpha83(Shot a){
   return Mathf.SmoothStep(0,1,(a.age-.05f)/.055f)*Mathf.SmoothStep(0,1,(a.life-a.age)/.12f);
 }
 static void DrawElegy83(Shot a,Vector2 local,float[] data,ref int index){
   Vector2 dir=a.v.normalized;
   RangedDraw(data,ref index,5006,local-dir*(WavePivot83*a.radius),WaveAge83(a),a.radius,
     dir.y*Turn90,WaveAlpha83(a),dir.x<0?-1:1);
 }
}
internal sealed partial class SpiritLight {
 readonly Wave fallbackBeam83=new Wave();
 public void BeamTrail83(Vector2 origin,Vector2 dir,float size,float age,float opacity){
   if(opacity<=.001f)return;
   var w=fallbackBeam83;var t=tracks[0];
   w.track=0;w.since=time-age;w.anchor=origin;w.size=size;w.emitted=N;
   Vector2 normal=dir.x==0?new Vector2(-dir.y,0):Vector2.up;
   for(int k=0;k<=N;k++){
     w.a[k]=(t.outer[k].x*dir+t.outer[k].y*normal)*size;
     w.b[k]=(t.inner[k].x*dir+t.inner[k].y*normal)*size;
     w.visibility[k]=opacity;
   }
   Trail(w,false);
 }
}
}
