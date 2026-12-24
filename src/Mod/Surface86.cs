using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // The five surface tracks in sharedassets1 all use the waterline as the
 // vertical origin. Swimming, surface contact and exits still belong to HK.
 tk2dSpriteAnimator waterActor86;
 bool SurfaceActive86 {
   get{
     // Blue Lake is a PlayMaker surface region. HK leaves cState.swimming false.
     string clip=waterActor86&&waterActor86.CurrentClip!=null?waterActor86.CurrentClip.name:null;
     return clip!=null&&clip.StartsWith("Surface ");
   }
 }
 int waterSign86;
 bool onWater86,movingWater86;
 float waterSince86;
 string waterKey86;
 void Surface86(ref string key,ref bool face,ref bool loop,ref float clock){
   int dir=Horizontal;
   bool moving=dir!=0||Mathf.Abs(rb.velocity.x)>(movingWater86?.45f:1.5f);
   if(dir==0)dir=moving?(rb.velocity.x>0?1:-1):waterSign86;
   if(dir==0)dir=face?1:-1;
   if(!onWater86||waterKey86==null){
     waterKey86=moving?"SwimSurface":"SwimSurfaceIdle";waterSince86=Time.time;
   }else if(moving&&dir!=waterSign86){
     waterKey86="SwimSurfaceTurn";waterSince86=Time.time;
   }else if(moving!=movingWater86){
     waterKey86=moving?"SwimSurfaceIdleToSurfaceSwim":"SwimSurfaceToSurfaceIdle";waterSince86=Time.time;
   }
   onWater86=true;waterSign86=dir;movingWater86=moving;
   float t=Time.time-waterSince86;
   if(waterKey86!="SwimSurface"&&waterKey86!="SwimSurfaceIdle"&&t>=rig.Duration(waterKey86)){
     waterKey86=moving?"SwimSurface":"SwimSurfaceIdle";waterSince86=Time.time;t=0;
   }
   key=waterKey86;face=dir>0;clock=t;loop=key=="SwimSurface"||key=="SwimSurfaceIdle";
 }
 InvulnerablePulse pulse86;
 float blinkStart86=-1;
 bool Blink86(bool recovering){
   var state=hero.cState;
   // A practice toggle and a paused aiming wheel never produce permanent flicker.
   bool active=!recovering&&!state.dead&&!state.hazardDeath&&!state.transitioning&&
        (state.invulnerable||Time.time<shieldUntil||shadeActive82);
   if(!active){blinkStart86=-1;return false;}
   if(blinkStart86<0)blinkStart86=Time.time;
   float half=pulse86&&pulse86.pulseDuration>0?pulse86.pulseDuration:.075f;
   return Mathf.PingPong((Time.time-blinkStart86)/half,1f)>.54f;
 }
}
}
