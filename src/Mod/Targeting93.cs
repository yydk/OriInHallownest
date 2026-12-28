using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Sharedassets2: 19428 (bow), 19253 (spike), 19852/21980 (star),
 // 18146 (grenade). Angles here are degrees. Distances in the selector
 // and times passed to CalculateArcForceForKnownTime are in Ori units.
 enum Pick93 {Draw,Snap,Spike,Star,Grenade}
 const float Dead93=.4f;
 static readonly float[] grenadeTime93={0,.1f,.03222222254f,.03222222254f,90,3,.03222222254f,.03222222254f};
 readonly Collider2D[] bodies93=new Collider2D[512];
 Collider2D lock93;
 Vector2 remembered93,free93,spikePoint93;
 float memoryTime93=-10,angular93;
 bool enteredCharge93;
 int aimScene93;
 void Remember93(){
   if(!assist94||!enabledOri||!ready||hero==null||hero.cState==null||ownsClock||!Usable(hero))return;
   if(aimScene93!=kitScene){memoryTime93=-10;aimScene93=kitScene;}
   Vector2 d=Direction93(false);
   if(d.magnitude>.1f){remembered93=d.normalized;memoryTime93=Time.time;}
 }
 Vector2 AimInput93(){
   if(PointerMode93){
     var camera=Camera.main;
     if(camera){
       var p=Input.mousePosition;p.z=hero.transform.position.z-camera.transform.position.z;
       Vector2 delta=(Vector2)camera.ScreenToWorldPoint(p)-Center;
       if(delta.magnitude>.001f*Unit)return delta.normalized;
     }
   }
   Vector2 input=Direction93(true);
   return input.magnitude>Dead93?input.normalized:Vector2.zero;
 }
 static Vector2 Force93(Vector2 delta,float gravity,float seconds){
   return delta/seconds+Vector2.up*(gravity*.5f*seconds);
 }
 static Vector2 Arrow93(Vector2 delta,float speed){
   float t=delta.magnitude/speed;
   return t>0?Force93(delta,Wisp.ArrowGravity*Unit,t):Vector2.zero;
 }
 static Vector2 Grenade93(Vector2 delta){
   float seconds=SourceCurves.At(grenadeTime93,delta.magnitude/Unit);
   return Force93(delta,Wisp.BombGravity*Unit,seconds);
 }
 bool FlightClear93(Vector2 delta,Collider2D c){
   // WillRayHitEnemy tests the arc in 1/60 s segments up to TimeToTarget.
   var velocity=Grenade93(delta);float t=SourceCurves.At(grenadeTime93,delta.magnitude/Unit);
   Vector2 from=Center,a=from;
   for(int step=1;step<=Mathf.CeilToInt(t*60);step++){
     float u=Mathf.Min(t,step/60f);
     Vector2 b=from+u*velocity-Vector2.up*(.5f*Wisp.BombGravity*Unit*u*u);
     RaycastHit2D hit;var probe=b;
     if(blade.ClipToTerrain(a,ref probe,out hit)&&hit.collider!=c&&hit.distance<=(b-a).magnitude)return false;
     a=b;
   }
   return true;
 }
 bool Live93(Collider2D col){
   HealthManager hp;
   return col&&EnemyBody(col,out hp)&&!hp.IsInvincible&&!PassiveMantis147(hp);
 }
 Collider2D Find93(Pick93 kind,Vector2 reference){
   if(!assist94)return null;
   var cam=Camera.main;if(!cam||reference.sqrMagnitude==0)return null;
   var from=Center;
   float z=hero.transform.position.z-cam.transform.position.z;
   var lo=cam.ViewportToWorldPoint(new Vector3(0,0,z));
   var hi=cam.ViewportToWorldPoint(new Vector3(1,1,z));
   int count=Physics2D.OverlapAreaNonAlloc(lo,hi,bodies93);
   float best=float.PositiveInfinity;Collider2D winner=null;
   for(int i=0;i<count;i++){
     var c=bodies93[i];
     if(!Live93(c))continue;
     var p=c.bounds.center;
     if(p.x<lo.x||p.x>hi.x||p.y<lo.y||p.y>hi.y)continue;
     Vector2 delta=(Vector2)p-from;
     float dist=delta.magnitude/Unit;
     if(dist<=0)continue;
     float angle=Vector2.Angle(reference,delta);
     float score=dist;
     switch(kind){
       case Pick93.Draw:if(angle>80f*.5f)continue;break;
       case Pick93.Snap:if(angle>45f*.5f)continue;score=angle;break;
       case Pick93.Star:if(angle>60f*.5f||dist>Wisp.StarDistance)continue;break;
       case Pick93.Spike:
         if(dist>Wisp.SpikeRange||Vector2.Dot(delta,reference)<=0)continue;
         score=10*angle+5*dist;break;
       case Pick93.Grenade:
         if(dist<=2||dist>=30||Mathf.Sign(delta.x)!=Mathf.Sign(reference.x))continue;
         break;
     }
     if(score>=best)continue;
     if(kind==Pick93.Grenade?!FlightClear93(delta,c):!ClearLine(from,p,c))continue;
     winner=c;best=score;
   }
   return winner;
 }
 Vector2 AxisOrFace93(bool star){
   var d=Direction93(true);
   return d.sqrMagnitude>=(star?.25f:Dead93)?d.normalized:hero.cState.facingRight?Vector2.right:Vector2.left;
 }
 void SpikeTarget93(Vector2 input){
   if(input.sqrMagnitude==0){
     if(Time.time-memoryTime93<1)input=remembered93;
     else{
       float radians=-18*Mathf.Deg2Rad;
       input=new Vector2((hero.cState.facingRight?1:-1)*Mathf.Cos(radians),Mathf.Sin(radians));
     }
   }
   lock93=Find93(Pick93.Spike,input);
   spikePoint93=Center+input*(Wisp.SpikeRange*Unit);
 }
 Vector2 SpikeVector93(){
   if(!assist94)return aim*(Wisp.SpikeRange*Unit);
   return (Live93(lock93)?(Vector2)lock93.bounds.center:spikePoint93)-Center;
 }
 Vector2 Opening93(Skill s){
   lock93=null;angular93=0;enteredCharge93=false;
   if(!assist94||s!=Skill.Arc&&s!=Skill.Spike&&s!=Skill.Star&&s!=Skill.Burst)return AimVector(Center);
   var input=AimInput93();
   free93=input.sqrMagnitude>0?input:hero.cState.facingRight?Vector2.right:Vector2.left;
   if(s==Skill.Spike){
     SpikeTarget93(input);enteredCharge93=castAir;
     return SpikeVector93().normalized;
   }
   if(s==Skill.Arc){
     lock93=Find93(Pick93.Draw,AxisOrFace93(false));
     return lock93?Arrow93((Vector2)lock93.bounds.center-Center,Wisp.ArrowMin*Unit).normalized:free93;
   }
   if(s==Skill.Star){
     lock93=Find93(Pick93.Star,AxisOrFace93(true));
     if(lock93)return ((Vector2)lock93.bounds.center-Center).normalized;
   }
   return free93;
 }
 Vector2 Track93(float dt){
   if(!assist94)return AimVector(Center);
   var input=AimInput93();
   if(input.sqrMagnitude>0)free93=input;
   if(skill==Skill.Spike){
     if(!enteredCharge93&&castTime>=Wisp.SpikeBack){SpikeTarget93(input);enteredCharge93=true;}
     else if(enteredCharge93&&input.sqrMagnitude>0)SpikeTarget93(input);
     var to=SpikeVector93().normalized;
     return Vector2.Lerp(aim,to,dt/.05f).normalized;
   }
   if(skill!=Skill.Arc)return free93;
   bool draw=hold<PullEnd||rapidBow;
   if(draw){
     // Each rapid shot starts a new draw even though the input remains held.
     // EnterDrawState picks a fresh visible target. Do not inherit a lock
     // from the pose between volleys when that target leaves the cone.
     bool nextVolley=rapidBow&&rapidStarted&&castTime+.00001f>=rapidNext;
     if(nextVolley||!Live93(lock93))lock93=Find93(Pick93.Draw,AxisOrFace93(false));
   }else{
     if(input.sqrMagnitude==0)free93=aim;
     lock93=Find93(Pick93.Snap,free93);
   }
   float speed=DrawSpeed134(hold-PullEnd,Wisp.ArrowMin,Wisp.ArrowMax,Source62.AimSeconds,Source62.AimCriticalSeconds);
   var goal=lock93?Arrow93((Vector2)lock93.bounds.center-Center,speed*Unit).normalized:free93;
   if(draw)return goal;
   float a=Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg;
   float b=Mathf.Atan2(goal.y,goal.x)*Mathf.Rad2Deg;
   float angle=Mathf.SmoothDampAngle(a,b,ref angular93,Wisp.AimChange*(PointerMode93?.5f:1),Mathf.Infinity,dt)*Mathf.Deg2Rad;
   return new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
 }
 void QuickGrenade93(){
   // BeginAiming writes scheme == Controller. Keyboard and KeyboardAndMouse
   // do not enter this branch. Long throws preserve the player's own aim.
   if(!assist94||!PadMode93||!QuickWindow134(hold,Wisp.QuickThrow))return;
   float face=wallFace!=0?-wallFace:hero.cState.facingRight?1:-1;
   lock93=Find93(Pick93.Grenade,Vector2.right*face);
   if(lock93)aim=Grenade93((Vector2)lock93.bounds.center-Center).normalized;
   else aim=QuickLob130(aim,castAir,face);
 }
}
}
