using UnityEngine;
namespace OriHall {
public partial class Bridge {
 readonly Collider2D[] near86=new Collider2D[80];
 bool DrivesInto86(Collider2D c){
    if(c==null||!c.enabled||c.gameObject.layer==8||c.gameObject.layer==13||Detector80(c)||
       c.transform.IsChildOf(hero.transform)||c.transform.IsChildOf(transform))return false;
    var damage=c.GetComponentInParent<DamageHero>();
    if(damage!=null&&damage.isActiveAndEnabled&&damage.damageDealt>0&&damage.hazardType==1){
       foreach(var re in deflected)if(re.go&&c.transform.IsChildOf(re.go.transform))return false;
       return true;
    }
    var h=HitBody70(c);
    if(h!=null&&c.gameObject.layer==11&&h.gameObject==c.gameObject)return true;
    bool spring;
    return HostileShot(c,c.GetComponentInParent<HealthManager>(),out spring)!=null;
 }
 // Sweep just the extra motion a weapon supplies. An intentional walk,
 // gravity and attacks whose purpose is contact keep their own behaviour.
 Vector2 GuardDrive86(Vector2 extra,Vector2 manual,float dt){
   float length=extra.magnitude*dt;
   if(length<.00001f||!hull||!hull.enabled)return extra;
   var box=hurtBox&&hurtBox.enabled?hurtBox:hull;
   var b=box.bounds;
   Vector2 dir=extra.normalized,here=b.center;
   float free=length,carry=Mathf.Max(0,Vector2.Dot(manual,dir)*dt);
   const float gap=.13f;
   int n=Physics2D.BoxCastNonAlloc(here,b.size,0,dir,hammerSweep,length+carry+gap);
   for(int i=0;i<n;i++){
     var h=hammerSweep[i];var c=h.collider;
     if(c==null||!DrivesInto86(c))continue;
     Vector2 delta=c.ClosestPoint(here)-here;
     if(delta.sqrMagnitude<.00001f)delta=(Vector2)c.bounds.center-here;
     if(Vector2.Dot(delta,dir)<=0)continue;
     free=Mathf.Min(free,Mathf.Max(0,h.distance-gap-carry));
   }
   // Incoming moving hitboxes can cross the swing path inside one fixed step.
   // Project the relative motion onto the actual closest surface, not a sensor.
   if(free>0&&box.enabled){
     int count=Physics2D.OverlapBoxNonAlloc(here,(Vector2)b.size+Vector2.one*(2*(length+carry+gap+1.6f)),0,near86);
     for(int i=0;i<count;i++){
       var c=near86[i];var other=c.attachedRigidbody;
       if(!other||other==rb||other.velocity.sqrMagnitude<.01f||!DrivesInto86(c))continue;
       var sep=box.Distance(c);
       if(!sep.isValid||sep.isOverlapped)continue;
       Vector2 normal=(sep.pointB-sep.pointA).normalized;
       float toward=Vector2.Dot(dir,normal);
       if(toward<.12f)continue;
       float room=sep.distance+Vector2.Dot(other.velocity-manual,normal)*dt-gap;
       free=Mathf.Min(free,Mathf.Max(0,room/toward));
     }
   }
   return extra*(free/length);
 }
 float LimitStep71(float drive,float dt,float walking,ref bool braked){
   if(braked&&drive*(swing!=null?swordFace:sign)>0)return 0;
   float amount=GuardDrive86(new Vector2(drive,0),new Vector2(walking,0),dt).x;
   if(drive*(swing!=null?swordFace:sign)>0&&Mathf.Abs(drive-amount)>.01f)braked=true;
   return amount;
 }

 int earlySlot86=-1;
 Vector2 airCarry86;
 const float startAir86=.08f, coast86=.22f;
 static bool InFlightCharge86(Skill s){return s==Skill.Blaze||s==Skill.Spike;}
 void AirBuffer86(){
   if(earlySlot86<0)return;
   int slot=earlySlot86;
   if(!Held(slot)||!InFlightCharge86(slots[slot])||Aiming||wheel){earlySlot86=-1;return;}
   if(flight>0&&flightTotal-flight+.0001f<startAir86)return;
   earlySlot86=-1;UseSlot(slot);
 }
 void Coast86(float dt,bool ground,ref float x,ref float y){
   if(airCarry86==Vector2.zero||castReleased||skill!=Skill.Arc&&!InFlightCharge86(skill))return;
   if(ground||castTime>=coast86){airCarry86=Vector2.zero;return;}
   Vector2 drift=GuardDrive86(airCarry86*(1-Mathf.SmoothStep(0,1,castTime/coast86)),Vector2.zero,dt);
   if(drift.sqrMagnitude<.0001f)airCarry86=Vector2.zero;
   x=drift.x;
   if(airCarry86.y!=0)y=drift.y+Mathf.Min(y,0)*Mathf.Clamp01(castTime/coast86);
 }
}
}
