using UnityEngine;
namespace OriHall {
public partial class Bridge {
 readonly Collider2D[] near86=new Collider2D[80];
 bool CloseTarget133(float drive){
   Vector2 p=Center;
   int n=Physics2D.OverlapCircleNonAlloc(p,2.5f*Unit,near86);
   for(int i=0;i<n;i++){
     var c=near86[i];if(!c||c.gameObject.layer==13||c.gameObject.layer==8)continue;
     Vector2 d=(Vector2)c.bounds.center-p;
     if(Motion133.Near(d.x,d.y,drive,Unit)&&HitBody70(c)!=null&&ClearLine(p,c.ClosestPoint(p),c))return true;
   }
   return false;
 }
 readonly RaycastHit2D[] below133=new RaycastHit2D[32];
 bool DownTarget133(float distance){
   Vector2 p=Center;
   int n=Physics2D.CircleCastNonAlloc(p,.75f*Unit,Vector2.down,below133,distance*Unit);
   for(int i=0;i<n;i++){
     var c=below133[i].collider;
     if(!c||c.gameObject.layer==13||c.bounds.center.y>=p.y||HitBody70(c)==null)continue;
     if(ClearLine(p,c.ClosestPoint(p),c))return true;
   }
   return false;
 }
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

 // Velocity sampled by the current aiming state, excluding additive root motion.
 Vector2 aimSpeed135;

}
}
