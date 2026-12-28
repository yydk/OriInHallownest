using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 sealed class Volley {
   public HealthManager hp;
   public Vector2 pt,dir;
   public float due,damage;
   public int id;
   public bool link,charged;
 }
 sealed class JumpArc {
   public float damage,due;
   public Vector2 point;
   public readonly HashSet<int> struck=new HashSet<int>();
 }
 int volleyID;
 // Keep combat samples separate from Hollow Knight's loot random state.
 readonly System.Random arrowRandom=new System.Random();
 float ArrowVariation(float magnitude){return ((float)arrowRandom.NextDouble()*2f-1f)*magnitude;}
 readonly List<Volley> queuedArrows=new List<Volley>();
 readonly List<JumpArc> arcs=new List<JumpArc>();
 void FireBow(Vector2 origin,Vector2 dir,float speed,bool full){
   bool split=Has(9);int id=++volleyID;
   int count=split?Mathf.RoundToInt(Val(9)*2+1-Val(9,4)):1;
   float power=(full?Wisp.ChargedArrow:Has(14)?Wisp.Rapid:Wisp.Arrow)*(split?Val(9,2):1);
   for(int j=0;j<count;j++){
     float theta=Angle44(dir)+(split?(j-.5f*(count-1))*Val(9,1)*Mathf.Deg2Rad:0);
     Vector2 v=new Vector2(Mathf.Cos(theta),Mathf.Sin(theta))*speed;
     var arrow=NewShot(Skill.Arc,origin,v,power,1.45f);
     arrow.rapid=Has(14)&&!full;arrow.shotNumber=j;arrow.piercing83=Piercing83;
     // BowArrow.Release samples each arrow's lifetime separately.
     if(split)arrow.disperseAt=Val(9,3)*(1+ArrowVariation(Source62.LifetimeDeviation));
     arrow.gravity=Wisp.ArrowGravity*Unit;arrow.charged=full;arrow.radius=(full?.34f:.16f)*Size85*tune138[Tune138.ArrowRadius];
     arrow.split=split;arrow.salvo=id;arrow.linked=Has(47);
   }
 }
 void CollectArrow(Shot a,HealthManager hp,Vector2 p,Vector2 dir){
   // Fold simultaneous contacts into one native HitInstance. Five independent
   // calls here would drop arrows 2-5 to HealthManager's per-hit evasiveness.
   foreach(var v in queuedArrows)if(v.hp==hp&&v.id==a.salvo){v.damage+=a.power;return;}
   // A through-contact is not a terminal blast. Starting an area hit here
   // would consume a neighbour's hit window before its own arrows resolve.
   queuedArrows.Add(new Volley{hp=hp,pt=p,dir=dir,due=Time.time+.032f,id=a.salvo,damage=a.power,link=a.linked,charged=a.charged&&!a.piercing83});
 }
 void ArcJump(HealthManager first,Vector2 p,float dmg){
   var chain=new JumpArc{damage=dmg,due=Time.time+Val(47,3),point=p};
   if(first!=null)chain.struck.Add(first.GetInstanceID());
   arcs.Add(chain);
 }
 bool ContinueArc(JumpArc a){
   float r=Val(47);int n=Physics2D.OverlapCircleNonAlloc(a.point,r,targets);
   float best=r*r;Vector2 p=a.point;HealthManager selected=null;
   for(int j=0;j<n;j++){
     var c=targets[j];HealthManager hp;
     if(!EnemyBody(c,out hp)||PassiveMantis147(hp)||a.struck.Contains(hp.GetInstanceID()))continue;
     Vector2 q=c.bounds.center;float d=(q-a.point).sqrMagnitude;
     if(d>=best)continue;
     best=d;selected=hp;p=q;
   }
   if(selected==null)return false;
   a.struck.Add(selected.GetInstanceID());Vector2 delta=p-a.point;
   if(lumina.MoonOn)RangeBurst(2492,p,JumpUnit85,.65f,1,Angle44(delta));
   HitSkill(selected,a.point,p,a.damage*Val(47,a.struck.Count==2?1:2),Skill.Arc,delta.normalized);
   a.point=p;a.due=Time.time+Val(47,3);
   return a.struck.Count<5;
 }
 // SeinGrenadeAttack.GrenadeFractureEffect -> 5762, GrenadeFractured ->
 // 2345 -> SpiritGrenade 18383 -> Explosion 3028. Both bursts have a
 // 0.2 s overlap window, with one independent target set per explosion.
 readonly List<Shot> grenadeBursts=new List<Shot>(6);
 void BurstContacts134(Shot a){
   Area(a.p,a.radius,a.power,Skill.Burst,a.touched,false,true,a.fragment?Hit81.Fragment:a.charged?Hit81.GrenadeFull:Hit81.Grenade,a.kind==Skill.Sentry);
 }
 void GrenadeBurst(Shot a,float radius){
   a.radius=radius;a.burstAge134=0;a.burstWait134=0;
   BurstContacts134(a);
   grenadeBursts.Add(a);
   if(a.fractures)Fracture(a);
 }
 void TickGrenades(){
   float dt=Time.fixedDeltaTime;
   for(int j=grenadeBursts.Count-1;j>=0;j--){
     var a=grenadeBursts[j];
     a.burstAge134+=dt;a.burstWait134-=dt;
     if(a.burstAge134>=.2f){grenadeBursts.RemoveAt(j);continue;}
     if(!BurstWindow134(a.burstAge134,.2f,a.burstWait134))continue;
     BurstContacts134(a);a.burstWait134=.1f;
   }
 }
 void Fracture(Shot parent){
   // SpawnFracturedGrenades works on the live world velocity. For a slow
   // projectile it adds forward and upward speed before rotating the fan.
   int count=(int)Val(46,2);
   float side=parent.p.x>=Center.x?1:-1;
   Vector2 v=parent.v/Unit;
   float lift=Val(46,1)-v.magnitude;
   if(lift>0){
     v+=v.normalized*5+Vector2.up*lift;
     if(Mathf.Abs(v.x)<1)v.x=side*2;
   }
   float power=Wisp.Burst*Val(46);
   for(int j=0;j<count;j++){
     float degrees=j*Val(46,3)*((j&1)==0?1:-1)-7*side;
     float theta=Angle44(v)+degrees*Mathf.Deg2Rad;
     Vector2 speed=new Vector2(Mathf.Cos(theta),Mathf.Sin(theta))*v.magnitude*Unit;
     Shot piece=NewShot(Skill.Burst,parent.p,speed,power,4);
     piece.fragment=true;piece.gravity=Wisp.BombGravity*Unit;piece.radius=.145f*Size85;
   }
 }
 // MeleeComboMoveSword.TryToDealDamage / Hammer.OnHammerHeadDamageTriggerEnter
 // use the contact's side to mirror the move's own KickbackDirection.
 Vector2 KickDirection(Vector2 contact,bool heavy){
   Vector2 k;
   if(!heavy){
     if(swing==upper||swing==airUp)k=new Vector2(Source62.UpX,Source62.UpY);
     else if(swing==poke)k=new Vector2(Source62.PokeX,Source62.PokeY);
     else if(swing==low||chain==4)k=new Vector2(Source62.FinishX,Source62.FinishY);
     else k=new Vector2(Source62.SwordX,Source62.SwordY);
   }else if(hammerUp)k=new Vector2(Source62.HammerUpX,Source62.HammerUpY);
   else if(hammerDown&&castAir)return (contact-Center).normalized;
   else if(hammerDown)k=new Vector2(Source62.HammerLowX,Source62.HammerLowY);
   else if(castAir){
     k=hammerStep==2?new Vector2(Source62.AirCX,Source62.AirCY):hammerStep==1?
       new Vector2(Source62.AirBX,Source62.AirBY):new Vector2(Source62.AirAX,Source62.AirAY);
   }else k=hammerStep==2?new Vector2(Source62.HammerCX,Source62.HammerCY):hammerStep==1?
       new Vector2(Source62.HammerBX,Source62.HammerBY):new Vector2(Source62.HammerAX,Source62.HammerAY);
   k.x*=contact.x<Center.x?-1:1;
   return k.normalized;
 }
 bool ParryShot(Collider2D c,bool heavy=false){
   if(c==null)return false;
   bool spring;GameObject bullet=HostileShot(c,c.GetComponentInParent<HealthManager>(),out spring);
   if(bullet==null||spring)return false;
   Vector2 point=c.bounds.center;
   Vector2 dir=KickDirection(point,heavy);
   if(dir.sqrMagnitude<.01f)dir=hero.cState.facingRight?Vector2.right:Vector2.left;
   Redirect(bullet,c,dir,true);
   ResetMovement100();
   RangeBurst(2565,point,JumpUnit85,.75f,1,Angle44(dir));
   AtSound(heavy?"oriHammerHit.oriHitBlocked":"oriSwordHit.oriHitSurface",point,.26f,.08f);
   return true;
 }
 void ParryNear(Vector2 pos,float r){
   int count=Physics2D.OverlapCircleNonAlloc(pos,r,targets);
   for(int j=0;j<count;j++)ParryShot(targets[j],true);
 }
 void ResetShardEffects(){
   arcs.Clear();queuedArrows.Clear();openingHits.Clear();openingFlash=false;
   UndoToughness();updateTough=0;revived.RemoveWhere(i=>i==null);
 }
 float updateTough;
 void TickShards(float dt){
   if(Has(4)&&Time.time>=updateTough){
     updateTough=Time.time+1.6f;
     int n=Physics2D.OverlapCircleNonAlloc(Center,28,targets);
     for(int i=0;i<n;i++){HealthManager hp;if(EnemyBody(targets[i],out hp))Toughen(hp);}
   }
   for(int i=queuedArrows.Count-1;i>=0;i--){
     var v=queuedArrows[i];if(Time.time<v.due)continue;
     queuedArrows.RemoveAt(i);
     if(HitSkill(v.hp,v.pt-v.dir,v.pt,v.damage,Skill.Arc,v.dir)&&v.link)ArcJump(v.hp,v.pt,v.damage);
     if(v.charged)Area(v.pt,1.65f*Size85,Wisp.Arrow*.5f,Skill.Arc,v.hp==null?null:new HashSet<int>{v.hp.GetInstanceID()});
   }
   for(int i=arcs.Count-1;i>=0;i--)if(Time.time>=arcs[i].due&&!ContinueArc(arcs[i]))arcs.RemoveAt(i);
 }
}
}
