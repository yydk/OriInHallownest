using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // In SeinBashAttack.FindClosestAttackHandler a larger BashPriority wins.
 // Among valid targets of the same type, compare distance to Ori. Keyboard
 // profiles keep a single rank and the existing cursor/fallback distances.
 const int Body130=100,Lamp130=50,Projectile130=40;
 struct BashRank130 {
   int priority;
   float distance;
   public BashRank130(bool pad,int kind,float squared){
     priority=pad?kind:0;distance=squared;
   }
   public float LimitFor(bool pad,int kind){
     int candidate=pad?kind:0;
     return candidate==priority?distance:candidate>priority?float.MaxValue:0;
   }
 }
 Vector2 GrabDirection130(){
   if(!PadMode93||aimMode!=Skill.Bash)return AimVector(focus);
   // BashAttackGame starts at angle zero (+Y). Capture and launch are
   // separate decisions. Preserve deliberate right-stick manual aim.
   Vector2 previous=aim.sqrMagnitude>.1f?aim:Vector2.up;
   var stick=Direction93(true);
   if(stick.sqrMagnitude<=Dead93*Dead93){
     var pad=Gamepad93();
     if(pad==null)return previous;
     var dpad=FreeDPad130(pad,false);
     return dpad.sqrMagnitude>0?dpad.normalized:previous;
   }
   // FixedUpdate lerps half the remaining angle. Account for the frozen
   // game clock and varying display refresh, using a 60 Hz reference.
   float from=Mathf.Atan2(-previous.x,previous.y)*Mathf.Rad2Deg;
   float to=Mathf.Atan2(-stick.x,stick.y)*Mathf.Rad2Deg;
   float step=1-Mathf.Pow(.5f,Time.unscaledDeltaTime*60f);
   float a=Mathf.LerpAngle(from,to,step)*Mathf.Deg2Rad;
   return new Vector2(-Mathf.Sin(a),Mathf.Cos(a));
 }
 // SeinGrenadeAttack.UpdateAiming only falls back to a lob inside
 // the quick-throw cone. Keep deliberate high/low throws untouched.
 static Vector2 QuickLob130(Vector2 direction,bool air,float face){
   float degrees=Mathf.Atan2(direction.y,Mathf.Abs(direction.x))*Mathf.Rad2Deg;
   if(degrees<(air?-10f:-45f)||degrees>45f)return direction;
   return new Vector2(face,1).normalized;
 }
}
}
