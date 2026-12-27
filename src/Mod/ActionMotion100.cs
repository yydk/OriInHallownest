using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 bool coast100;
 float driveY100;
 // SpiritGrenade.OnRecieveDamage tests Deflector, redirects along the
 // normalized kickback, and calls SeinLogicCycle.ResetMovementAbilities.
 // Our projectiles are simulated directly and have no HK Collider2D.
 readonly HashSet<Shot> cutShots100=new HashSet<Shot>();
 static float PointSegment133(Vector2 p,Vector2 a,Vector2 ab){
   float l=ab.sqrMagnitude;
   return (p-a-(l>.000001f?Mathf.Clamp01(Vector2.Dot(p-a,ab)/l):0)*ab).sqrMagnitude;
 }
 static float Cross133(Vector2 a,Vector2 b){return a.x*b.y-a.y*b.x;}
 static bool CutIntersects133(Vector2 a,Vector2 ab,Vector2 p,Vector2 q,float radius){
   Vector2 dir=q-p;float d=Cross133(ab,dir);
   if(Mathf.Abs(d)>.000001f){
     float s=Cross133(p-a,dir)/d,t=Cross133(p-a,ab)/d;
     if(s>=0&&s<=1&&t>=0&&t<=1)return true;
   }
   float limit=radius*radius;
   return PointSegment133(p,a,ab)<=limit||PointSegment133(q,a,ab)<=limit||
     PointSegment133(a,p,dir)<=limit||PointSegment133(a+ab,p,dir)<=limit;
 }
 // Moving stick and moving target. Interpolate both endpoints between
 // valid samples of one stroke, after the usual reach clamp.
 bool priorBlade137;
 Vector2 priorHand137,priorTip137;
 static bool Sweep137(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Vector2 p,Vector2 q,float radius){
   float distance=Mathf.Max((c-a).magnitude,(d-b).magnitude);
   int steps=Mathf.Clamp(Mathf.CeilToInt(distance/Mathf.Max(.05f,radius*.5f)),1,24);
   for(int i=0;i<=steps;i++){
     float t=(float)i/steps;
     Vector2 h=Vector2.Lerp(a,c,t),tip=Vector2.Lerp(b,d,t);
     if(PointSegment133(Vector2.Lerp(p,q,t),h,tip-h)<=radius*radius)return true;
   }
   return false;
 }
 void CutShots100(Vector2 hand,Vector2 line,float radius,bool heavy=false,bool primary=false){
   if(!Has(44)||!heavy&&swing==null)return;
   for(int i=0;i<shots.Count;i++){
     var a=shots[i];
     bool star=a.kind==Skill.Star;
     if((!a.alive&&!a.caught137)||(!star&&a.kind!=Skill.Burst)||cutShots100.Contains(a))continue;
     float reach=radius+a.radius*(star?Mathf.Max(1,a.starScale):1);
     if(!CutIntersects133(hand,line,a.prev,a.p,reach)&&
        !(primary&&priorBlade137&&Sweep137(priorHand137,priorTip137,hand,hand+line,a.prev,a.p,reach)))continue;
     if(!ClearLine(Center,a.p))continue;
     cutShots100.Add(a);
     if(!heavy){
       if(Aerial71(swing))hitEnemy=true;
       ContactResponse135(swing);
     }
     ResetMovement100();
     var dir=KickDirection(a.p,heavy);
     if(dir.sqrMagnitude<.0001f)dir=Vector2.up;
     // A chakram remains on its own travel, spin or return controller.
     // A stationary target is still a contact and grants the refresh.
     if(!star){
       float speed=a.v.magnitude*Val(44);
       a.v=new Vector2(Physics134.Deflect(speed,dir.x),Physics134.Deflect(speed,dir.y));
       if(a.path!=null)a.path.Clear();
       a.travel=0;
     }
     RangeBurst(2565,a.p,JumpUnit85,.75f,1,Angle44(dir));
     AtSound("oriSwordHit.oriHitSurface",a.p,.26f,.08f);
   }
   if(primary){priorHand137=hand;priorTip137=hand+line;priorBlade137=true;}
 }
 void ResetMovement100(){
   // SeinLogicCycle.ResetMovementAbilities does not publish the separate
   // SeinCharacter.ResetAirLimits event subscribed to by melee moves.
   doubleSpent=dashSpent=launchUsed=false;dashCD=0;
 }
}
}
