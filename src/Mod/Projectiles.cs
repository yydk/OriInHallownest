using System;
using GlobalEnums;
using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 sealed class Shot{
    public Skill kind;
    public Vector2 p,v,prev,offset;
    public List<Pin> path;
    public Target victim;
    public int shotNumber;
    public Vector2 bend;
    public float ended,burstWait134,burstAge134;
    public float turn,starScale=1;
    public float power,age,life,radius=.17f*Size85,gravity,next,travel,spin,returnSpeed;
    public bool explosive,charged,returning,alive=true,redirected,bolt;
    public int hits,slot,salvo;
    public bool fragment,split,linked,fractures,remote,rapid;
    public float disperseAt;
    public bool mirror,piercing83;
    public Target spinTarget;
    public bool upgraded134,spinEdge134,released134,spun134,wallBack134;
    public float previousPath134,spinLeft134,wallDelay134;
    public bool caught137;
    public Dictionary<int,float> starHits134;
    public GameObject original;public Rigidbody2D body;public Returned86 transfer86;
    public HashSet<int> touched=new HashSet<int>();
 }
 sealed class Burn {
   public HealthManager hp;
   public float left,next,step,power;
   public Burn(HealthManager target,bool blaze){
     hp=target;left=blaze?Wisp.BurnLength:Wisp.FireDuration;
     next=step=blaze?Wisp.BurnStep:Wisp.FireInterval;power=blaze?Wisp.Burn:Wisp.Fire;
   }
 }
 readonly List<Shot> shots=new List<Shot>(48);
 readonly List<Burn> burning=new List<Burn>(32);
 readonly Collider2D[] areaBuffer=new Collider2D[160];
 readonly HashSet<int> areaSet=new HashSet<int>();
 readonly RaycastHit2D[] sweepBuffer=new RaycastHit2D[96];
 GameObject powerSource;
 Shot NewShot(Skill s,Vector2 p,Vector2 v,float dmg,float life){
   Shot a=new Shot{kind=s,p=p,prev=p,v=v,power=dmg,life=life};
   shots.Add(a);return a;
 }
 int CountSkill(Skill s){
   int count=0;for(int i=0;i<shots.Count;i++)if(shots[i].alive&&shots[i].kind==s&&!shots[i].bolt&&!shots[i].fragment)count++;return count;
 }
 bool ExplodeEarlier(){
   // Only the compatibility controller retains an early detonation edge.
   // Native UpdateNormal checks parent age on this press only.
   bool yes=false;
   for(int i=shots.Count-1;i>=0;i--){
     var a=shots[i];
     if(a.kind!=Skill.Burst||a.fragment||!a.alive)continue;
     if(a.age<Wisp.RemoteDelay)continue;
     a.remote=false;yes=true;
     if(a.age>=Wisp.RemoteDelay)EndShot(a,true);
   }
   if(yes)cool[(int)Skill.Burst]=Time.time+.1f;
   return yes;
 }
 void Ignite(HealthManager hp,int type){
   int source=FireSource134(type);
   if(source<0||hp==null||hp.hp<=0)return;
   burning.Add(new Burn(hp,source==1));
 }
 bool HitSkill(HealthManager hp,Vector2 from,Vector2 point,float damage,Skill s,Vector2 dir,bool tick=false,bool burstChain=false,Hit81? channel=null){
   if(!CombatActive80(hp))return false;
   if(damage<=0){
     // GrenadeBurst can carry a damage type with zero direct damage.
     // Do not send a fabricated nail hit or bypass an HK block.
     if(damage!=0||s!=Skill.Burst||tick||!burstChain||hp.IsInvincible||hp.isDead||hp.hp<=0||
        !NormalEnemy(hp)||!ClearLine(from,point))return false;
     Ignite(hp,15);return true;
   }
   if(powerSource==null){
    powerSource=new GameObject("Ori | spirit attack");powerSource.transform.SetParent(transform,false);
    powerSource.layer=bladeSource.layer;
   }
   bool melee=s==Skill.Smash;
   powerSource.transform.position=new Vector3(from.x,from.y,hero.transform.position.z);
   int initial=hp.hp;
   int amount=SkillDamage81(s,damage,tick,damage,channel,hp);
   float rotation=Mathf.Repeat(Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg,360);
   HitInstance hit=new HitInstance{Source=powerSource,// Keep hammer contact, recoil, upgrades and energy gain. Use the game's
      // spell channel on shielded targets, without ignoring invulnerability.
      AttackType=melee&&!hp.CompareTag("Spell Vulnerable")?AttackTypes.Nail:AttackTypes.Spell,
      DamageDealt=amount,Direction=rotation,Multiplier=1f,MagnitudeMultiplier=tick?0:melee?1.25f*Heavy83:s==Skill.Bash?BashForce71(hp):.65f,
      // HK still checks the existing hit timer and directional blocks in Hit().
      // A turret bolt or periodic tick is consumed once. Do not give this
      // victim a fresh 200 ms lockout that swallows the next shot or attack.
      CircleDirection=false,IgnoreInvulnerable=tick||s==Skill.Sentry||burstChain};
   // A lethal hit normally asks the HK death emitter for a second freeze.
   // Suppress only this enemy's synchronous request while resolving Blaze.
   var death=s==Skill.Blaze&&NormalEnemy(hp)?hp.GetComponent<EnemyDeathEffects>():null;
   bool killFreeze=death!=null&&death.doKillFreeze;
   if(killFreeze)death.doKillFreeze=false;
   Skill previousZote105=zoteHit105;
   if(hp==spar89)zoteHit105=s;
   try{
     int finishing=WoundHits103(hp);string phase104=FinalPhase104(hp);
     if(!Deliver(hp.gameObject,hit)||hp!=null&&hp.hp>=initial&&(finishing<0||finishing==WoundHits103(hp))&&(phase104==null||phase104==FinalPhase104(hp)))return false;
   }finally{zoteHit105=previousZote105;if(killFreeze&&death!=null)death.doKillFreeze=true;}
   if(melee)Harvest();
   if(!tick&&(s==Skill.Blaze||s==Skill.Burst))Ignite(hp,s==Skill.Blaze?57:15);
   StrikeAudio(point,s,tick);
   if(!tick)HitFeedback(point,s);
   // MeleeComboMoveHammerSimple.DamageEffectProvider -> FindVFX(1000).
   // Stomp and its shock waves carry their own impact.
   if(melee&&lumina.MoonOn&&skill==Skill.Smash&&!(hammerDown&&castAir)){
     Vector2 center=hp!=null?(Vector2)hp.transform.position:point;
     Vector2 at=Vector2.MoveTowards(point,center,Source62.HammerHitTowardCenter*Unit);
     RangeBurst(6026,at,JumpUnit85,1.25f,1,Angle44(dir));
   }
   if(!tick)StartImpact(point,s);
   else if(OriginalLight(s))RangeBurst(s==Skill.Flash?3610:2649,point,s==Skill.Flash?.51f:.45f,.24f,.75f);
   else lumina.Burst(point,5,Tint(s),3,.32f);
   return true;
 }
 void StartImpact(Vector2 p,Skill s){
   if(s==Skill.Burst)RangeBurst(2649,p,.65f,.27f);
   if(s==Skill.Flash)RangeBurst(3610,p,.87f,.36f);
   Pulse(p,s==Skill.Smash?2.7f:1.35f,.205f,s,s==Skill.Smash?19:9);
 }
 int Area(Vector2 pos,float radius,float dmg,Skill s,HashSet<int> set,bool tick=false,bool burstChain=false,Hit81? channel=null,bool sentryExpiry=false){
   if(s==Skill.Smash)radius*=tune138[Tune138.HammerRange];
   else if(s==Skill.Burst)radius*=tune138[Tune138.BurstRadius];
   else if(s==Skill.Blaze)radius*=tune138[Tune138.BlazeRadius];
   else if(s==Skill.Spike)radius*=tune138[Tune138.SpikeRadius];
   else if(s==Skill.Arc)radius*=tune138[Tune138.ArrowRadius];
   if(set==null){areaSet.Clear();set=areaSet;}
   if(s==Skill.Smash&&Has(44))ParryNear(pos,radius);
   int count=Physics2D.OverlapCircleNonAlloc(pos,radius,areaBuffer);
   int n=0;
   for(int i=0;i<count;i++){
    var c=areaBuffer[i];if(c==null||c.gameObject.layer==13)continue;
    if(s==Skill.Smash&&EnemyBlade140(c))continue;
    if(s==Skill.Smash&&skill==Skill.Smash&&set==smashed){
      if(FinalStrike87(c))return n+1;
      if(HammerScenery81(c,dmg))continue;
    }
    if(c.gameObject.layer==8)continue;
    var hp=HitBody70(c);if(hp==null||sentryExpiry&&PassiveMantis147(hp))continue;
    int id=hp.GetInstanceID();if(set.Contains(id))continue;
    Vector2 pt=c.ClosestPoint(pos);
    // Enemy contacts follow the visible volume, even across a step.
    // Destructible scenery remains on its own side of solid geometry.
    if(s==Skill.Arc&&hp.IsInvincible&&hp.name.StartsWith("Blocker"))continue;
    if((s==Skill.Arc||c.gameObject.layer==(int)PhysLayers.INTERACTIVE_OBJECT)&&!ClearLine(pos,pt,c))continue;
    set.Add(id);
    Vector2 dir=(Vector2)c.bounds.center-pos;
    if(s==Skill.Smash)dir=hammerUp?Vector2.up:hammerDown?Vector2.down:Forward;
    if(HitSkill(hp,pos,pt,dmg,s,dir,tick,burstChain,channel))n++;
   }
   return n;
 }
 void Wind(Vector2 from,Vector2 forward){
   RangeBurst(6881,from+forward*.43f,.73f,.945f,.98f,0,forward.x);
   int n=Physics2D.OverlapCircleNonAlloc(from,10*Unit*tune138[Tune138.FlapRange],targets);areaSet.Clear();
   for(int i=0;i<n;i++){
     var c=targets[i];if(c==null||c.gameObject.layer==13||c.gameObject.layer==8)continue;
     Vector2 d=(Vector2)c.bounds.center-from;float dist=d.magnitude;
     if(Vector2.Dot(d.normalized,forward)<.48f)continue;
     bool spring;var hp=c.GetComponentInParent<HealthManager>();var projectile=HostileShot(c,hp,out spring);
     if(spring)continue;
     if(projectile!=null){
       if(!areaSet.Add(projectile.GetInstanceID()))continue;
       Redirect(projectile,c,forward);
     }else if(hp!=null&&HitBody70(c)==hp&&areaSet.Add(hp.GetInstanceID()))
       Push(hp,forward+Vector2.up*.27f,SourceCurves.At(windStrength,dist/(Unit*tune138[Tune138.FlapRange])));
     else continue;
     AtSound("oriLeafKnockback_Play",c.ClosestPoint(from),.22f,.18f);
     RangeBurst(5776,c.ClosestPoint(from),.87f,.33f,.9f,0,forward.x);
   }
   for(int i=0;i<shots.Count;i++){
    var a=shots[i];if(a.alive&&a.kind==Skill.Burst&&(a.p-from).sqrMagnitude<100*tune138[Tune138.FlapRange]*tune138[Tune138.FlapRange]&&Vector2.Dot((a.p-from).normalized,forward)>.48f)a.v=forward*26+Vector2.up*9;
   }
   for(int k=0;k<4;k++)Pulse(from+forward*(1.4f*k+.8f),1.8f+k*.55f,.25f+k*.064f,Skill.Flap,9);
 }
 Vector2 Nearest(Vector2 from,float max,Vector2 forward,float cosine){
   int n=Physics2D.OverlapCircleNonAlloc(from,max,targets);
   float best=max*max;Vector2 result=Vector2.zero;
   for(int i=0;i<n;i++){
     var c=targets[i];if(c==null||c.gameObject.layer==13||c.gameObject.layer==8)continue;
     var hp=HitBody70(c);if(hp==null||PassiveMantis147(hp))continue;
     Vector2 d=(Vector2)c.bounds.center-from;
     if(d.sqrMagnitude>=best||Vector2.Dot(forward,d.normalized)<cosine||!ClearLine(from,c.bounds.center,c))continue;
     best=d.sqrMagnitude;result=d;
   }
   return result;
 }
 void SentryTick(Shot a){
   if(ExpireTurret134(a.age,a.life)){EndShot(a,true);return;}
   if(a.age>=a.life-Wisp.Warning&&a.age-Time.fixedDeltaTime<a.life-Wisp.Warning)AtSound("spiritSentryEndAntic",a.p,.22f);
   a.p=a.offset+new Vector2(.065f*Mathf.Sin(a.age*3.2f),.105f*Mathf.Sin(a.age*5));
   if(a.age<a.next)return;
   var target=SentryTarget(a.p);
   a.next=a.age+.08f;if(target==null)return;
   ShootBolt(a,target);
   bool end=++a.salvo>=Wisp.Shots;
   if(end)a.salvo=0;
   a.next=a.age+TurretInterval134(end,Wisp.BurstDelay,Wisp.ShotDelay,SentryRate);
   if(OriginalLight(a.kind))RangeBurst(2612,a.p,.62f,.13f,.75f);else lumina.Burst(a.p,4,Tint(a.kind),4,.27f);
 }
 void ReturnStar(Shot s,bool wall=false){
   if(s.returning)return;
   s.returning=true;s.wallBack134|=wall;
   if(wall)s.wallDelay134=.2f;
   s.returnSpeed=Chakram134.StartSpeed(s.wallBack134,s.v.magnitude,0);
   if(s.wallBack134)s.v=Vector2.zero;
 }
 void StartSpin134(Shot s){
   s.returning=false;s.spun134=true;s.released134=false;s.spinLeft134=Wisp.SpinTime;
   AtSound("oriWeaponChakramSpinInPlace",s.p,.32f);RangeBurst(3463,s.p,.35f,.27f,.64f);
 }
 void StarTick(Shot s,float dt){
   // One state per step, followed by the common projectile integrator.
   bool edge=Chakram134.TrySpin(s.upgraded134,s.spun134,false,s.spinEdge134);
   s.spinEdge134=false;
   if(s.spun134&&!s.returning){
     var t=s.spinTarget;
     var d=t!=null&&t.Valid?t.At-s.p:Vector2.zero;
     float range=d.magnitude/Unit;
     if(range>Wisp.StarNear||t!=null&&!t.Valid)s.spinTarget=null;
     s.v=d.normalized*(Chakram134.Follow(range)*Unit);
     s.starScale=Physics134.Scale(s.starScale,2,dt*20);
     s.turn=Mathf.Repeat(s.turn+dt*Mathf.Deg2Rad*Wisp.HeldSpin,Mathf.PI*2);
     s.spin+=dt;
     if(Chakram134.Expire(ref s.spinLeft134,dt))ReturnStar(s);
     return;
   }
   if(!s.returning){
     float left=Chakram134.Remaining(Wisp.StarDistance*Unit,s.previousPath134);
     Vector2 n=s.v.normalized;
     var near=left>0?Nearest(s.p,left,n,Mathf.Cos(Wisp.StarCone*Mathf.Deg2Rad)):Vector2.zero;
     if(near.sqrMagnitude>.0001f)n=Vector2.Lerp(n,near.normalized,Wisp.StarTurn*dt).normalized;
     float progress=s.previousPath134/(Wisp.StarDistance*Unit);
     s.v=n*Wisp.StarSpeed*Unit*SourceCurves.At(starVelocity,progress);
     s.turn=Mathf.Repeat(s.turn+dt*Mathf.Deg2Rad*Wisp.Spin,Mathf.PI*2);
     if(slots[s.slot]!=Skill.Star||!Held(s.slot))s.released134=true;
     if(edge){StartSpin134(s);return;}
     // Forward samples its curve before adding the last displacement.
     s.previousPath134=s.travel;
     if(Chakram134.EndForward(s.previousPath134,Wisp.StarDistance*Unit,0)==4)ReturnStar(s);
     return;
   }
   if(edge){StartSpin134(s);return;}
   if(s.wallDelay134>0)s.wallDelay134-=dt;
   s.turn=Mathf.Repeat(s.turn+dt*Mathf.Deg2Rad*Wisp.Spin,Mathf.PI*2);
   s.starScale=Physics134.Scale(s.starScale,1,dt*8);
   var to=Center-s.p;s.returnSpeed=Physics134.ReturnSpeed(s.returnSpeed,dt,Wisp.ReturnAccel*Unit,Wisp.ReturnTop*Unit);
   if(s.wallDelay134<=0&&to.magnitude<=.64f*Size85+s.returnSpeed*dt){
    // Keep the last inbound segment available for this tick's melee sweep only.
    if(Has(44)&&(swing!=null||skill==Skill.Smash||queued)){
      s.p=Vector2.MoveTowards(s.p,Center,s.returnSpeed*dt);s.caught137=true;
    }
    Cue("oriWeaponChakramCatch",.33f);s.alive=false;RangeBurst(7226,Center,1.18f,.42f);Pulse(Center,1.4f,.24f,s.kind,10);
    if(skill==Skill.None&&!queued&&swing==null&&flight<=0&&dashTime<=0&&Mathf.Abs(rb.velocity.x)<1){
     skill=Skill.Star;skillSlot=s.slot;castReleased=skillFired=true;castTime=0;castEnd=.29f;catching=true;
    }return;
   }
   s.v=to.normalized*s.returnSpeed;
 }
 void ShotTick(Shot a,float dt){
   a.prev=a.p;a.age+=dt;
   if(a.kind==Skill.Edge){TickElegy83(a,dt);return;}
   if(a.kind==Skill.Sentry&&!a.bolt){SentryTick(a);return;}
   if(a.kind==Skill.Star||a.kind==Skill.Burst||a.kind==Skill.Arc||a.bolt){
     if(a.path==null)a.path=new List<Pin>(32);
     while(a.path.Count>0&&a.age-a.path[0].time>.39f)a.path.RemoveAt(0);
     a.path.Add(new Pin{p=a.p,time=a.age-dt});
     if(a.kind==Skill.Star){StarTick(a,dt);if(!a.alive)return;}
   }
   if(a.kind==Skill.Bash&&(!a.original||!a.original.activeInHierarchy||a.transfer86&&!a.transfer86.owned)){
     a.original=null;a.body=null;a.alive=false;return;
   }
   if(a.bolt){BoltTick(a,dt);return;}
   a.v.y-=a.gravity*dt;
   var d=a.v*dt;
   float distance=d.magnitude;Vector2 dir=distance>.0001f?d/distance:Vector2.up;
   bool disperse=a.disperseAt>0&&a.age>=a.disperseAt;
   if(disperse){distance*=Mathf.Clamp01(1-(a.age-a.disperseAt)/dt);d=dir*distance;}
   Vector2 end=a.p+d;
   int n=Physics2D.CircleCastNonAlloc(a.p,a.radius,dir,sweepBuffer,Mathf.Max(distance,.003f));
   float stop=distance+.01f;bool blocked=false;Collider2D wall88=null;
   for(int i=0;i<n;i++){
     var hit=sweepBuffer[i];if(hit.collider==null||hit.collider.isTrigger||hit.collider.gameObject.layer!=8)continue;
     if(a.kind==Skill.Arc&&OpenBody88(hit.collider)!=null)continue;
     if(a.kind==Skill.Star&&a.wallDelay134>0)continue;
     if(hit.distance<stop){
       wall88=hit.collider;stop=hit.distance;blocked=true;end=a.p+dir*stop;
     }
   }
   HealthManager victim=null;Vector2 contact=end;
   for(int i=0;i<n;i++){
     var hit=sweepBuffer[i];var c=hit.collider;
     if(c==null||c.gameObject.layer==8||c.gameObject.layer==13||hit.distance>stop||blocked&&hit.distance>=stop)continue;
     var hp=HitBody70(c);
     if(hp==null||hp.gameObject==a.original||a.touched.Contains(hp.GetInstanceID()))continue;
     bool elder=a.kind==Skill.Arc&&hp.name.StartsWith("Blocker")&&FSMUtility.LocateFSM(hp.gameObject,"Blocker Control");
     if(elder&&hp.IsInvincible)continue;
     if(!elder&&(a.kind==Skill.Arc||a.kind==Skill.Star)&&!ClearLine(a.p,c.ClosestPoint(a.p+dir*hit.distance),c))continue;
     if(a.kind==Skill.Arc&&a.piercing83&&c.gameObject.layer!=(int)PhysLayers.INTERACTIVE_OBJECT){
       // stop is the nearest solid terrain, found before looking at enemies.
       // An arrow may meet multiple hurtboxes on a single physics tick.
       ArrowPass83(a,hp,c.ClosestPoint(a.p+dir*hit.distance),dir);
       continue;
     }
     if(a.kind==Skill.Star){
       if(a.starHits134==null)a.starHits134=new Dictionary<int,float>();
       int victimId=hp.GetInstanceID();float ready;
       if(a.starHits134.TryGetValue(victimId,out ready)&&!AllowHit134(a.age-ready,.2f))continue;
       var damage=a.hits==0?Wisp.Star1:a.hits==1?Wisp.Star2:a.hits==2?Wisp.Star3:Wisp.Star4;
       if(HitSkill(hp,a.p,hit.point,damage,Skill.Star,dir)){
         a.hits++;
         a.starHits134[victimId]=a.age; // DamageDealer #21931, independent HK victims
         a.spinTarget=hp!=null&&hp.hp>0?new Target{hp=hp,col=c}:null;
         if(Chakram134.Contact(a.returning?4:a.spun134?3:1,a.upgraded134,a.released134))StartSpin134(a);
         if(hp==null||hp.hp<=0)RangeBurst(3464,hit.point,.55f,.41f);
         else RangeBurst(7226,hit.point,.63f,.22f);
       }else if(!a.returning&&hp!=null&&hp.IsInvincible&&hp.name.StartsWith("Blocker")&&
                FSMUtility.LocateFSM(hp.gameObject,"Blocker Control")){
         // DamageResultType.Blocked is distinct from Ignored and HK hit cooldown.
         ReturnStar(a);
       }
       continue;
     }
     stop=hit.distance;victim=hp;contact=c.ClosestPoint(a.p+dir*stop);end=a.p+dir*stop;
   }
   if(a.kind==Skill.Arc&&victim==null&&blocked)WoodHit88(Plank88(wall88),end,dir,true);
   a.travel+=Vector2.Distance(a.p,end);a.p=end;
   if(a.kind==Skill.Star&&blocked){
     if(!a.returning){
       AtSound("oriWeaponChakramHit.oriHitBlocked",end,.28f);
       RangeBurst(7226,end,1,.31f);
       if(!a.spun134)ReturnStar(a,true);
     }else EndShot(a,false);
     return;
   }
   if(a.kind==Skill.Spike&&!lumina.MoonOn)SpearStreak(a.prev,end);
   if(a.kind==Skill.Bash&&a.original!=null){
     var pos=a.p+a.offset;
     if(a.body!=null&&!a.transfer86){a.body.velocity=a.v;a.body.position=pos;}
     else a.original.transform.position=new Vector3(pos.x,pos.y,a.original.transform.position.z);
   }
   if(victim!=null&&a.kind!=Skill.Burst){
     a.touched.Add(victim.GetInstanceID());
     if(a.kind==Skill.Arc&&a.split)CollectArrow(a,victim,contact,dir);
     else if(HitSkill(victim,a.prev,contact,a.power,a.kind,dir,false,false,a.kind==Skill.Bash?(Hit81?)Hit81.ReturnShot:null)){a.hits++;if(a.kind==Skill.Arc&&a.linked)ArcJump(victim,contact,a.power);}
   }
   if(a.remote&&a.age+.00001f>=Wisp.RemoteDelay){EndShot(a,true);return;}
   if(disperse&&victim==null&&!blocked){
     EndShot(a,false);
     if(lumina.MoonOn)RangeBurst(5207,a.p,.43f,.31f,.88f,Angle44(a.v));
     else BurstAt(a.p,Skill.Arc,.85f,.18f);
     return;}
   if(blocked||victim!=null||a.age>=a.life){EndShot(a,!a.piercing83||blocked||victim!=null);return;}
   if(a.travel>85){EndShot(a,false);return;}
   if(!OriginalLight(a.kind))lumina.Burst(a.p,a.kind==Skill.Spike?5:a.bolt?1:2,Tint(a.kind),1.75f,.24f);
 }
 void EndShot(Shot a,bool effect){
   if(!a.alive)return;a.alive=false;KeepTrail(a);
   if(a.transfer86)DropReturn86(a,effect);
   if(a.kind==Skill.Bash&&a.original!=null){
     if(a.body!=null)a.body.velocity=a.v;
     deflected.RemoveAll(entry=>entry.go==a.original);
     // Only retire a confirmed hostile projectile, never a boss, a fixed hazard or an enemy.
     if(a.original.GetComponentInParent<HealthManager>()==null&&a.original.GetComponentInChildren<HealthManager>()==null&&Missile70(Object70(a.original.name))&&a.original.activeInHierarchy){
       // ObjectPool.Recycle destroys unpooled objects. Reusable scene shots
       // such as HiveKnightStinger need to stay around for the next volley.
       if(ObjectPool.IsSpawned(a.original))a.original.Recycle();
       else a.original.SetActive(false);
     }
   }
   if(!effect)return;
   if(a.kind==Skill.Arc&&a.piercing83)AtSound("oriBowArrowHit.oriHitSurface",a.p,.4f);
   else if(a.bolt||a.hits>0||a.age<a.life||a.kind==Skill.Spike||a.kind==Skill.Burst||a.kind==Skill.Sentry&&!a.bolt)ShotAudio(a);
   float r=1.25f;
   if(a.kind==Skill.Burst){
     if(a.charged&&!a.fragment)BurstFlukes83(a.p,a.v,false);
     r=(a.fragment?3:a.fractures?6:a.charged||a.redirected?4.5f:2.8f)*Unit;
     GrenadeBurst(a,r);
   }
   else if(a.kind==Skill.Arc&&a.charged&&!a.split){r=2.4f*Size85;Area(a.p,r,Wisp.Arrow,a.kind,a.touched);}
   else if(a.kind==Skill.Spike){
      bolts.Clear();
      r=(a.explosive?3.9f*SpearExpansion:1.08f)*Size85;
      if(a.explosive){
        Area(a.p,r,Wisp.Spike*.45f,a.kind,a.touched);
        if(!lumina.MoonOn)BurstAt(a.p,Skill.Spike,3.95f*SpearExpansion*Size85,.42f);
      }
   }
   else if(a.kind==Skill.Sentry&&!a.bolt){
     // SpiritTurret.Explode copies ExplosionDamage (#17825) into #19032.
     r=2*Unit;a.power=0;GrenadeBurst(a,r);
   }
   if(!a.fragment)ShotFeedback(a);
   if(OriginalLight(a.kind))HitSpell(a);
   else Pulse(a.p,r,.32f,a.kind,r>2?23:7);
 }
 void WorldTick(float dt,bool ground){
   if(ground||wallFace!=0)launchUsed=false;
   TickImpact(dt);TickShards(dt);TickGrenades();
   for(int i=fadingTrails.Count-1;i>=0;i--)if(TrailFade(fadingTrails[i])<=0)fadingTrails.RemoveAt(i);
   for(int i=deflected.Count-1;i>=0;i--)if(deflected[i].go==null||!deflected[i].go.activeInHierarchy||deflected[i].until<Time.time)deflected.RemoveAt(i);
   if(flash){
     energy=Mathf.Max(0,energy-Drain134(dt,Wisp.GlowDrain*CostFactor));
     if(Training)energy=pool;
     if(energy<=0)CloseGlow();
     else if(openingFlash){
       Area(Center,FlashReach*GlowRadiusAt(Time.time),Wisp.Glow,Skill.Flash,openingHits);
       if(Time.time-flashOn>=.25f){openingFlash=false;openingHits.Clear();}
     }
     else if(Time.time>=pulseAt){
       pulseAt=Time.time+Wisp.GlowRate;Area(Center,FlashReach*GlowRadiusAt(Time.time),Wisp.GlowTick,Skill.Flash,null,true);
       Pulse(Center,FlashReach*GlowRadiusAt(Time.time),.74f,Skill.Flash,10);
     }
   }
   for(int i=burning.Count-1;i>=0;i--){
     var b=burning[i];
     if(b.hp==null||b.hp.hp<=0||!b.hp.gameObject.activeInHierarchy){burning.RemoveAt(i);continue;}
     if(BurnStep134(ref b.next,ref b.left,b.step,dt)){
       Vector2 p=b.hp.transform.position;HitSkill(b.hp,p,p,b.power,Skill.Blaze,Vector2.up,true);
     }
     if(b.left<=0)burning.RemoveAt(i);
   }
   for(int i=shots.Count-1;i>=0;i--){
     var a=shots[i];
     a.caught137=false;
     try{if(a.alive)ShotTick(a,dt);}catch(Exception e){a.alive=false;DropReturn86(a);if(kitWarn++<5)Note("isolated projectile "+e.Message);}
     if(!a.alive&&!a.caught137)shots.RemoveAt(i);
   }
   for(int i=rings.Count-1;i>=0;i--)if(Time.time-rings[i].start>rings[i].life)rings.RemoveAt(i);
 }
}
}
