using UnityEngine;

namespace OriHall {
public partial class Bridge {
 int FocusAmount105{get{return (Knight105?1:3)*(Charm83(34)?2:1);}}
 float HarvestAmount105{get{
   float amount=Value84(Hit81.MeleeGain)+(Charm83(20)?Value84(Hit81.Catcher):0)+
     (Charm83(21)?Value84(Hit81.Eater):0)+(Has(36)?Value84(rank[36]==0?Hit81.Catalyst1:Hit81.Catalyst2):0);
   return Knight105?amount*.5f:amount;
 }}

 // Keep the ordinary enemy and projectile tests independent. In particular,
 // a boss's child hurtbox is not a second enemy, and a tether is not a body.
 bool BashBody105(HealthManager h,Collider2D c){return BashBody105(h,c,Knight105);}
 static bool BashBody105(HealthManager h,Collider2D c,bool knight){
   if(!BodyCollider71(h,c)||PassiveMantis147(h))return false;
   if(!knight||!Boss70(h))return true;
   string name=Object70(h.name);
   if(name=="Ghost Warrior Marmu")return true;
   if(name!="Dung Defender"&&name!="White Defender")return false;
   // Both versions play Roll in RJ Launch and Roll End in RJ Unroll.
   // White Defender's Air Dive is a separate attack.
   var f=FSMUtility.LocateFSM(h.gameObject,"Dung Defender");
   if(!f||!f.isActiveAndEnabled)return false;
   switch(f.ActiveStateName){
     case "RJ Launch":case "RJ In Air":case "RJ Bounce":case "RJ Wall":
     case "Ball Hit Up":case "Ball Hit Left":case "Ball Hit Right":return true;
     default:return false;
   }
 }

 // Measure from the hero pivot to the leading vertex in the native strike
 // direction. Use the serialized base scale, not the last charm-scaled swing.
 static float NailExtent105(NailSlash slash,Vector2 dir,float fallback){
   if(!slash)return fallback;
   var poly=slash.GetComponent<PolygonCollider2D>();
   if(!poly)return fallback;
   float span=0;
   var origin=(Vector2)slash.transform.localPosition;
   foreach(Vector2 point in poly.points)
     span=Mathf.Max(span,Vector2.Dot(origin+Vector2.Scale(slash.scale,point+poly.offset),dir));
   return span>0?span:fallback;
 }
 HeroController measured105;
 float upper105,lower105,reachLimit105;
 int peak106;
 Vector2 reachAxis105;
 void SwordRange105(){
   reachLimit105=0;peak106=-1;
   if(!Knight105)return;
   if(measured105!=hero){
     measured105=hero;
     // Fallback distances are from Knight/Attacks in level4 (1.5.78.11833).
     upper105=NailExtent105(hero.upSlash,Vector2.up,2.7387f);
     lower105=NailExtent105(hero.downSlash,Vector2.down,3.6970f);
   }
   bool up=swing==upper||swing==airUp,down=swing==poke;
   reachAxis105=up?Vector2.up:down?Vector2.down:Vector2.right*swordFace;
   // Horizontal attacks share one reach. Vertical cuts keep the 1.05x rule.
   reachLimit105=(up?upper105*1.05f:down?lower105*1.05f:4.4f)*reach83;
   // MoonTrail's origin is above the feet, not the Knight's pivot. Fit the
   // silhouette and capsule radius together, including up and down strikes.
   float bias=reachAxis105.y*(rb.position.y-hull.bounds.min.y-.7f*Size85);
   float outer=lumina.SwordSpan105(trailIndex,out peak106);
   if(up||down)peak106=-1;
   if(outer>.01f)trailSize=(reachLimit105+bias-.55f*Size85*reach83)/outer;
 }
 Vector2 TrimSword105(Vector2 point,float radius){
   float extra=Vector2.Dot(point-rb.position,reachAxis105)+radius-reachLimit105;
   return extra>0?point-reachAxis105*extra:point;
 }
}
internal sealed partial class SpiritLight {
 // Map mirrors the coordinate adjustment used by Fire/Spawn.
 internal float SwordSpan105(int track,out int peak){
   float span=0;peak=-1;int i=0;
   foreach(var point in tracks[track].outer){
     float distance=track==4?point.y+.75f:track==6?-point.y:point.x;
     if(distance>span){span=distance;peak=i;}
     i++;
   }
   return span;
 }
}
}
