using UnityEngine;
using ActiveScene125=UnityEngine.SceneManagement.SceneManager;
namespace OriHall {
public partial class Bridge {
 Rigidbody2D lastBody125;
 Vector2 before125;
 double at125;
 int scene125;
 // A drawing-only context. Remains false during input, motor and damage.
 bool presenting125;
 Vector3 original125;
 Vector2 offset125;
 internal Vector3 PhysicalModel125(Vector3 incoming){return presenting125?original125:incoming;}
 Vector2 DrawCenter125 {get{return Center+offset125;}}
 Vector2 DrawHead125 {get{return head+offset125;}}
 Vector2 DrawGrip125 {get{return gripPos+offset125;}}

 void FixedUpdate(){
   if(!enabledOri||!ready||!rb){lastBody125=null;return;}
   lastBody125=rb;before125=rb.position;at125=Time.fixedTimeAsDouble;
   scene125=ActiveScene125.GetActiveScene().handle;
 }

 Vector3 DisplayFoot125(Vector3 foot, Bounds b, HeroController h,bool scripted){
   if(scripted||!rb||!hull.enabled||h.cState.dead||
      h.cState.hazardDeath||h.cState.hazardRespawning||h.cState.transitioning||
      rb.transform!=h.transform||hull.transform!=h.transform||hull.attachedRigidbody!=rb||
      !rb.simulated||rb.interpolation==RigidbodyInterpolation2D.None||
      Time.fixedDeltaTime<=0)return foot;
   Vector2 current=rb.position;
   Transform t=h.transform;
   Vector2 display=t.position;
   Vector2 local=t.TransformVector((Vector3)hull.offset);
   Vector2 delta=display-current;
   if(!MotionAxes125.Local(delta.x,delta.y))return foot;
   bool paired=lastBody125==rb&&scene125==ActiveScene125.GetActiveScene().handle&&at125==Time.fixedTimeAsDouble;
   if(paired&&!MotionAxes125.Local(current.x-before125.x,current.y-before125.y))return foot;
   double phase=(Time.timeAsDouble-Time.fixedTimeAsDouble)/Time.fixedDeltaTime;
   Vector3 p=foot;
   p.x=MotionAxes125.Translate(foot.x,b.center.x,current.x,display.x,local.x,before125.x,phase,paired);
   p.y=MotionAxes125.Translate(foot.y,b.center.y,current.y,display.y,local.y,before125.y,phase,paired);
   float x=Mathf.Abs(p.x-foot.x),y=Mathf.Abs(p.y-foot.y);
   float k=MotionAxes125.Limit(x,y);
   if(k<=0)return foot;
   if(k<1){p.x=foot.x+(p.x-foot.x)*k;p.y=foot.y+(p.y-foot.y)*k;}
   return p;
 }
}
}