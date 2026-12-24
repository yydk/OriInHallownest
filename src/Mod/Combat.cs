using System;
using System.Collections.Generic;
using UnityEngine;
using GlobalEnums;

namespace OriHall {
public partial class Bridge {
 // 60 Hz, end exclusive. Identical animations can use different combo windows.
 sealed class Move {
  public readonly string key,tail;
  public readonly int end,first,last,link,from,to,early,late;
  public Move(string k,int n,int a,int b,int l,int u,int v,int e,int r,string t){
   key="Sword"+k;end=n;first=a;last=b;link=l;from=u;to=v;early=e;late=r;tail=t==null?null:"Sword"+t;
  }
 }
 static readonly Move[] groundChain={
  new Move("AttackE",28,6,12,18,0,28,6,15,"AttackEresolve"),
  new Move("AttackB",25,5,10,17,0,25,5,13,"AttackBresolve"),
  new Move("AttackE",28,6,12,18,0,24,6,15,"AttackEresolve"),
  new Move("AttackB",25,5,10,17,0,25,0,10,"AttackBresolve"),
  new Move("AttackC",26,4,13,21,9,21,8,17,"AttackCresolve")
 };
 static readonly Move[] airChain={
  new Move("AttackAirE",25,6,11,15,0,24,0,9,"AttackAirEToFallIdle"),
  new Move("AttackAirB",25,6,12,14,0,25,0,10,"AttackAirBToIdle"),
  new Move("AttackAirE",25,6,11,15,0,24,0,10,"AttackAirEToFallIdle"),
  new Move("AttackAirB",25,6,12,16,0,24,0,9,"AttackAirBToIdle"),
  new Move("AttackAirC",25,5,16,20,0,25,0,11,"AttackAirCToIdle")
 };
 static readonly Move upper=new Move("AttackUp",34,13,23,26,14,34,7,24,"AttackUpResolve"),
  airUp=new Move("AttackUpAir",30,11,18,21,0,30,7,19,"AttackUpAirResolve"),
  low=new Move("AttackDown",29,8,19,23,9,21,6,21,"AttackDownResolve"),
  poke=new Move("AttackDownAirTest",22,8,16,18,9,22,0,17,null),
  juggle=new Move("AttackAirE",25,6,11,14,0,24,0,10,"AttackAirEToFallIdle");
 Move swing;
 SpiritBlade blade;
 SpiritLight lumina;
 SpiritLight.AirRule airMotion;
 int trailIndex,misses;
 float trailSize,airRestart;
 bool hitEnemy,lockApplied,chainHit;
 GameObject bladeSource;
 CapsuleCollider2D bladeContact;
 Vector2 groundContact81;
 bool pendingGround81;
 readonly Collider2D[] found=new Collider2D[64];
 readonly HashSet<int> struck=new HashSet<int>();
 float nextAirUp;
 int chain,swordFace,sampleAt,queuedDir,queuedX;
 bool queued,bounced;
 float nextFloorSword,linkAt;
 float reach83,quickRatio83;
 bool steadySword83,steadyContact83;
  // Keep native weapon timing. Extend recovery, including movement cancels.
  bool LinkReady{get{return Time.time+.0001f>=linkAt;}}
 float frame,rootSpeed,tailTime,hitTime,hitDuration;
 float impactAge,impactFrame;
 string impactMove;
 int impactSign;
 string tail,hurtKey;
 bool hurtRight;
 const float Scale=1.24f*Size85;
 void Arm(HeroController h){
   if(blade==null){
    blade=new SpiritBlade(transform,h.gameObject.layer);
    lumina=new SpiritLight(transform,h.gameObject.layer,blade);
   }
   if(bladeSource==null){
    bladeSource=new GameObject("Ori Spirit Edge");
    bladeSource.transform.SetParent(transform,false);
    bladeContact=bladeSource.AddComponent<CapsuleCollider2D>();
    bladeContact.isTrigger=true;bladeContact.direction=CapsuleDirection2D.Horizontal;bladeContact.enabled=false;
   }
   if(h.normalSlash!=null){bladeSource.layer=h.normalSlash.gameObject.layer;bladeSource.tag=h.normalSlash.gameObject.tag;}
 }
 void PressSword(){
   if(dashTime>.105f||clamber>.16f||swing==null&&!LinkReady)return;
   if(Vertical==0&&hero.cState.onGround&&Time.time<nextFloorSword)return;
   if(Vertical==0&&!hero.cState.onGround&&airRestart>0)return;
   if(swing!=null&&(frame<swing.from||frame>=swing.to))return;
   queued=true;queuedDir=Vertical;queuedX=Horizontal;
 }
 void EndSword(bool recovery){
   sharedMotion100=false;cutShots100.Clear();
   if(swing!=null&&recovery&&swing.tail!=null){tail=swing.tail;tailTime=swing==upper?.05f:.18f;}
   else tailTime=0;
   swing=null;airMotion=null;queued=false;frame=0;chain=-1;
   if(bladeContact!=null)bladeContact.enabled=false;

 }
 void ClearCombat(){
   EndSword(false);rootSpeed=0;impactMove=null;ResetAirCombo();
 }
 void ResetAirCombo(){airRestart=0;misses=0;chainHit=false;}
 void StartSword(bool ground){
   LeaveDash100();cutShots100.Clear();sharedMotion100=Casting100;
   impactMove=null;
   ReminderDone88("Attack","DOWN");
   Move previous=swing;
   int next=chain+1;
   bool advance=previous!=null&&chain>=0&&next<5&&
     (ground?previous==groundChain[chain]:previous==airChain[chain]||previous==juggle);
   chain=-1;
   if(queuedDir>0)swing=ground?upper:airUp;
   else if(queuedDir<0)swing=ground?low:poke;
   else {
    chain=advance?next:0;
    swing=ground?groundChain[chain]:previous==upper?juggle:airChain[chain];
   }
   swordFace=queuedX!=0?queuedX:(previous!=null?swordFace:hero.cState.facingRight?1:-1);
   if(wallFace!=0)swordFace=-wallFace;
   SetFace(swordFace);wallFace=0;grip=false;ceiling=false;clamber=0;
   airMotion=ground||chain<0?null:lumina.air[swing==juggle?5:chain];
   if(!advance)chainHit=false;
   if(airMotion!=null){leap=hero.cState.jumping=false;}
   touchedSpike80=swordBrake71=shroomStep71=hitEnemy=lockApplied=false;
   trailIndex=swing==upper||swing==airUp?4:swing==poke?6:chain<0||chain==4?5:chain%2==0?0:2;
   // Retain the trail proportions. Normalize the reach to the Hallownest rig.
   trailSize=trailIndex<=4?Unit:trailIndex==6?.99f*Size85:
     (swing==low?.74f:ground?.80f:.69f)*Size85;
   // NailSlash.StartSlash uses 1.40 with both charms. The sweep and the
   // MoonTrail must take their scale from the very same attack snapshot.
   reach83=Reach83(Charm83(13),Charm83(18));trailSize*=reach83;
   SwordRange105();
   steadySword83=Charm83(14);steadyContact83=false;
   // Quick Slash reduces Ori's combo delays by 20%. The hit frames stay fixed.
   quickRatio83=Charm83(32) ? 0.80f : 1f;
   sampleAt=swing.first;frame=0;queued=bounced=false;
   if(swing==airUp){
     leap=hero.cState.jumping=false;
     nextAirUp=Time.time+Mathf.Max(airUp.last,(airUp.link+Tuning.AirUpperExtraFrames)*quickRatio83)/60f;
   }
   // Only compress the gap. Finish all damage samples at the authored 60 Hz.
   linkAt=Time.time+Mathf.Max(swing.last/60f,(swing.link/60f+(chain>=0?linkDelay:0))*quickRatio83);
   if(swing==groundChain[4])nextFloorSword=Time.time+Mathf.Max(swing.last/60f,(swing.end/60f+Tuning.FloorGap)*quickRatio83);
   tailTime=hitTime=turnTime=landing=dashExit=wallExit=glideExit=0;
   glide=false;struck.Clear();pendingGround81=hitSurface=false;
   Cue(swing==upper||swing==airUp?"oriSwordAttackUp":swing==poke?"oriSwordAttackDownPoke":chain==4?"oriSwordAttackCharge":"oriSwordAttackBasic",chain==4?.42f:.33f);bladeContact.enabled=false;
 }
 bool MayCancel {get{return swing==null||frame<swing.early||frame>=swing.late||hitEnemy&&airMotion!=null;}}
 void SwordTick(float dt,bool ground){
   tailTime-=dt;
   if(ground)ResetAirCombo();
   else airRestart=Mathf.Max(0,airRestart-dt);
   if(queued&&queuedDir==0&&(ground?Time.time<nextFloorSword:airRestart>0))queued=false;
   // Keep a buffered upward input until the repeat is allowed. Do not
   // slow a switch to a forward/downward swing or the ground launcher.
   if(ground)nextAirUp=0;
   bool repeatReady=queuedDir<=0||ground||Time.time+.0001f>=nextAirUp;
   if(queued&&repeatReady&&MeleeWindow100&&LinkReady&&(swing==null||frame>=(quickRatio83<1?swing.last:swing.link)))StartSword(ground);
   else if(swing!=null&&frame>=swing.end&&!queued)EndSword(true);
   else if(!queued&&LinkReady&&axis!=0&&((swing==groundChain[0]&&frame>=25)||(swing==groundChain[1]&&frame>=13)))EndSword(false);
 }
 void AttackStep(float dt,ref float x,ref float y,ref bool ground){
   var m=swing;if(m==null)return;
   float old=frame;frame=Mathf.Min(m.end,frame+dt*60f);
   SetFace(swordFace);
   if(m!=poke){
    var diff=rig.RootAt(m.key,frame/60f)-rig.RootAt(m.key,old/60f);
    float drive=Mathf.Clamp(diff.z*Unit*(m==upper?lumina.launch.x:airMotion==null?1f:airMotion.x)/dt,-16f,22f)*swordFace;
    // Suppress the clip's backward root drift, never the player's input,
    // damage recoil or the upward bounce of a down strike.
    if(steadySword83){
      if(drive*swordFace<0)drive=0;
      if(steadyContact83&&x*swordFace<0&&axis*swordFace>=0)x=0;
    }else if(ground||m==upper)x=Mathf.MoveTowards(x,0,dt*54f);
    drive=LimitStep71(drive,dt,x,ref swordBrake71);
    rootSpeed=drive;x+=drive;
    if(sharedMotion100){
     Root100(m.key,old/60f,frame/60f,ref y,ref ground,dt);
     if(m==upper&&diff.y>.0005f&&frame>9){
       driveY100=GuardDrive86(Vector2.up*(diff.y*Unit*lumina.launch.y/dt),new Vector2(x,y),dt).y;
       y+=driveY100;
     }
    }else if(!ground&&airMotion!=null){
     // The air-forward moves have zero vertical root multiplier. Apply the
     // entry impulse only once, then let gravity keep integrating while cutting.
     if(old==0){
       float entering=y+airMotion.gravity*Unit*dt;
       bool rising=entering>.01f;
       y=entering*(rising?airMotion.up:airMotion.down)+(rising?airMotion.plusUp:airMotion.plusDown)*Unit-airMotion.gravity*Unit*dt;
     }
    }else if(m==airUp&&!ground){
     // Discard the aerial clip's upward root motion, even on the first cut.
     if(old==0)y=Mathf.Clamp(y,-1.65f,0);
     if(frame<12)y=Mathf.Max(y,-1.65f);
    }else if(m==upper&&diff.y>.0005f&&frame>9){
     if(ground)LeaveFloor();
     ground=false;wasGround=false;coyote=0;leap=false;hero.cState.jumping=false;
     // groundUp carries its own vertical root scale, distinct from the
     // subsequent aerial forward swings. Keep the original rise on takeoff.
     y=GuardDrive86(Vector2.up*(diff.y*Unit*lumina.launch.y/dt),new Vector2(x,0),dt).y;
    }else if(!ground&&frame<m.last&&m!=airUp&&m!=upper){
     y=Mathf.Max(y,-2.1f);
    }
   }else if(!ground&&!bounced&&frame>=8&&frame<m.last)y=Mathf.Min(y,-10f*Unit);

   if(frame>=m.last)bladeContact.enabled=false;
   while(swing==m&&sampleAt<=frame&&sampleAt<m.last){
    Sweep(m,sampleAt++);
    if(!Usable(hero)||swing!=m)return;
   }
   // A floor directly below spikes can be registered one sample before
   // their own hitbox. Prefer the original rejection sound for that cut.
   if(pendingGround81&&(sampleAt>=m.last||bounced)){
     pendingGround81=false;
     if(!touchedSpike80&&!bounced)AtSound("oriSwordHit.oriHitSurface",groundContact81,.19f,.14f);
   }
   if(frame>=m.last)bladeContact.enabled=false;
   if(airMotion!=null&&!ground&&!lockApplied&&frame>=m.last){
     lockApplied=true;
     if(!hitEnemy)misses++;
     if((!chainHit&&chain==4)||misses>=5){
       // No new forward attack during recovery + the first move's cooldown.
       airRestart=((m.end-frame)/60f+lumina.Restart)*quickRatio83;misses=0;
       if(queuedDir==0)queued=false;
     }
   }
   if(bounced){
    // Physics rebounds immediately. Keep the contact pose visible for a few ticks.
    impactAge=0;impactMove=m.key;impactSign=swordFace;impactFrame=m==poke?9:20;
    y=11.4f*Unit;ground=wasGround=false;LeaveFloor();
    leap=false;jumped=4;leapAge=0;doubleSpent=dashSpent=false;
    coyote=0;landing=0;EndSword(false);
    if(shroomStep71){hero.ShroomBounce();y=rb.velocity.y;shroomStep71=false;}
   }
 }
 void Sweep(Move m,int f){
   var b=hull.bounds;Vector2 foot=new Vector2(b.center.x,b.min.y);
   Vector2 hand,tip;blade.Line(m.key,f,swordFace,foot,Scale,out hand,out tip);
   tip=hand+(tip-hand)*reach83;
   bool vertical=false;
   if(f==m.first)Shake(chain==4?.081f:.044f,.112f);
   if(f==m.first)lumina.Fire(trailIndex,trailSize,vertical,swordFace,foot,!hero.cState.onGround||m==upper);
   if(f==m.first&&Charm83(35))Elegy83(m);
   // Sweep the original stick radius and the leading illuminated part of the
   // authored MoonTrail. Both share the same terrain test & per-move hit set.
   bool forward=trailIndex!=4&&trailIndex!=6&&!vertical;
   bool back=forward&&(tip.x-foot.x)*swordFace<.1f;
   if(!back)CheckCut(m,f,hand,tip,reachLimit105>0?.55f*Size85*reach83:lumina.Radius*Unit,foot,true);
   else bladeContact.enabled=false;
   if(swing!=m)return;
   float age=(f-m.first)/60f+Time.fixedDeltaTime*.42f;
   int j0=f==m.first?0:lumina.Front(age-1f/60f)+1;
   int j1=f==m.last-1?48:lumina.Front(age);
   var start=foot+Vector2.up*(.7f*Size85);
   // Include the peak even when the three-point stride would skip over it.
   for(int j=j0;j<=j1&&swing==m;j=j==j1?j+1:Math.Min(j1,j<peak106?Math.Min(j+3,peak106):j+3)){
    var edge=lumina.Edge(j,foot);
    if(forward&&(edge.x-foot.x)*swordFace<.05f)continue;
    Vector2 a=start+Vector2.ClampMagnitude(edge-start,.52f*Size85);
    CheckCut(m,f,a,edge,.55f*Size85*reach83,foot,false);
   }
 }
 void CheckCut(Move m,int f,Vector2 hand,Vector2 tip,float radius,Vector2 foot,bool primary){
   if(reachLimit105>0){
    hand=TrimSword105(hand,radius);tip=TrimSword105(tip,radius);
   }
   var b=hull.bounds;
   Vector2 line=tip-hand,center=(hand+tip)*.5f;
   float width=radius*2f;
   var size=new Vector2(line.magnitude+width,width);
   float angle=Mathf.Atan2(line.y,line.x)*Mathf.Rad2Deg;
   if(primary){
    // The visual edge can extend beyond a ledge. Scenery contacts are
    // dispatched at the visible, unobstructed strike point in NailContact81.
    Vector2 contactTip=tip;RaycastHit2D surface;
    if(blade.ClipToTerrain(hand,ref contactTip,out surface)){
     if(!hitSurface){
       hitSurface=true;groundContact81=surface.point;
       pendingGround81=!touchedSpike80&&!Spike71(surface.collider)&&!NailListener81(surface.collider);
     }
     contactTip=Vector2.MoveTowards(contactTip,hand,radius);
    }
    Vector2 contact=(hand+contactTip)*.5f,contactSize=new Vector2((contactTip-hand).magnitude+width,width);
    bladeSource.transform.SetPositionAndRotation(new Vector3(contact.x,contact.y,hero.transform.position.z),Quaternion.Euler(0,0,angle));
    bladeContact.size=contactSize;
    if(m==low&&f==m.first&&hero.cState.onGround)CutUnderfoot88();
   }
   if(Has(44))CutShots100(hand,line,radius);
   int count=Physics2D.OverlapCapsuleNonAlloc(center,size,CapsuleDirection2D.Horizontal,angle,found,~(1<<hero.gameObject.layer));
   for(int i=0;i<count&&swing==m;i++){
    var c=found[i];if(c==null||c.transform.IsChildOf(hero.transform))continue;
    // HK's spike layer is normally ignored by nail-on-nail checks.
    if(Spike71(c)||c.gameObject.layer==17&&HardSurface81(c)){SpikeCut71(c,m,b,foot);continue;}
    if(c.gameObject.layer==bladeSource.layer&&!NailListener81(c))continue;
    if(Has(44)&&ParryShot(c))continue;
    var target=c.gameObject;
    // Respect the collision matrix used by the knight's attack. In particular,
    // an enemy's large AI wake-up or detection trigger is not its hurtbox.
    if(target.layer==13||Physics2D.GetIgnoreLayerCollision(bladeSource.layer,target.layer))continue;
    if(FinalStrike87(c)){chainHit=hitEnemy=true;return;}
    HealthManager hp=HitBody70(c);
    if(hp==null&&c.GetComponentInParent<HealthManager>()!=null)continue;
    var responder=c.GetComponentInParent<IHitResponder>() as Component;
    var layer=(PhysLayers)target.layer;
    bool interactive=layer==PhysLayers.INTERACTIVE_OBJECT;
    if(hp==null&&responder==null&&layer!=PhysLayers.ENEMIES&&!interactive&&!NailListener81(c))continue;
    int id=hp!=null?hp.GetInstanceID():responder!=null?responder.GetInstanceID():target.GetInstanceID();
    if(struck.Contains(id))continue;
    Vector2 pt=c.ClosestPoint(b.center);
    if(trailIndex!=4&&trailIndex!=6&&(pt.x-foot.x)*swordFace<-.54f)continue;
    var sight=pt;RaycastHit2D obstacle;
    if((hp==null||interactive)&&blade.ClipToTerrain(b.center,ref sight,out obstacle)&&obstacle.collider!=c&&(sight-pt).sqrMagnitude>.01f)continue;
    struck.Add(id);
    bool down=m==poke;
    float angleHit=down?270f:m==upper||m==airUp?90f:swordFace>0?0f:180f;
    int damage=SwordDamage81(1,hp);
    var shroom=c.GetComponent<BounceShroom>();
    if(shroom!=null&&shroom.active){
      if(down&&!shroomStep71){shroomStep71=bounced=true;shroom.BounceLarge(true);Refresh71("shroom");}
      else if(!down)shroom.BounceLarge(false);
      continue;
    }
    var no=c.GetComponent<NonBouncer>();
    bool bounce=down&&(no==null||!no.active)&&(hp!=null||layer==PhysLayers.ENEMIES||interactive);
    bool trueBat86=hp!=null&&hp.hp<=0&&Bat86(hp);
    int wound103=WoundHits103(hp);string phase104=FinalPhase104(hp);
    int oldHp=hp==null?-1:hp.hp;
    var hit=new HitInstance{Source=bladeSource,AttackType=AttackTypes.Nail,DamageDealt=damage,Direction=angleHit,Multiplier=1f,
      MagnitudeMultiplier=hp!=null?Heavy83:1f,CircleDirection=false,IgnoreInvulnerable=false};
    // Send a typed hit, just like native damage. A raw TAKE DAMAGE event can
    // enter a PlayMaker state without the source its GetMidPoint action needs.
    bool grassHit=target.name.IndexOf("grass",StringComparison.OrdinalIgnoreCase)>=0;
    bool hard=hp==null&&HardSurface81(c);
    if(hard){SpikeSound80(c,pt);if(bounce)Refresh71("armor");}
    if(hp==null&&NailListener81(c))hit.Source=NailContact81(c,pt,angleHit,damage);
    if((hp!=null||responder!=null)&&!Deliver(target,hit,responder as Breakable))continue;
    // Restore on airborne enemy hits, not on misses or ordinary scenery.
    bool enemyHit=(trueBat86||oldHp>0)&&(hp==null||hp.hp<oldHp)||wound103>=0&&wound103!=WoundHits103(hp)||phase104!=null&&phase104!=FinalPhase104(hp);
    if(enemyHit){steadyContact83=true;Harvest();Shake(chain==4?.15f:.092f,.135f);ActionShake(chain==4?2:1);Pad(0);}
    if(Aerial71(m)&&(enemyHit||oldHp>0&&BodyCollider71(hp,c)))
      Refresh71("enemy");
    if(!lumina.MoonOn)lumina.Impact(pt,enemyHit);
    else if(enemyHit)RangeBurst(6030,pt,JumpUnit85,1.25f,1,angleHit*Mathf.Deg2Rad);
    if(!hard&&(hp!=null||responder!=null))AtSound(enemyHit?"oriSwordHit":oldHp>0?"oriSwordHit.oriHitBlocked":"oriSwordHit.oriHitDestructable",pt,enemyHit?.39f:grassHit?.135f:.245f,.085f);
    if(bounce)bounced=true;
   }
 }
 void Damage(On.HeroController.orig_TakeDamage orig,HeroController h,GameObject source,CollisionSide side,int amount,int hazard){
   if(h!=hero||!enabledOri||!ready){orig(h,source,side,amount,hazard);return;}
   if(Aiming||wheel||Deflects(source,hazard))return;
   var pd=PlayerData.instance;var s=h.cState;
   float before=Life+BlueLife99;
   var incoming=source!=null?source.GetComponentInParent<HealthManager>():null;
   attacker=incoming;receiving=true;
   bool frozen=s.recoilFrozen||s.recoiling;
   bool right=s.facingRight,back=right?side==CollisionSide.left:side==CollisionSide.right;
   float original=h.RECOIL_VELOCITY;
   try{
    if(hazard==1)h.RECOIL_VELOCITY=(amount>1?15f:10f)*Unit*(Charm83(4)?.72f:1f);
    requestingShake=-1;
    orig(h,source,side,amount,hazard);
   }finally{requestingShake=0;receiving=false;attacker=null;h.RECOIL_VELOCITY=original;}
   float lost=Points99(before-Life-BlueLife99);
   if(lost>0&&hazard==1&&!s.dead)Retaliate(incoming,lost);
   if(Training&&lost>0&&!s.dead)Refill();
   if(lost<=0&&(frozen||(!s.recoilFrozen&&!s.recoiling)))return;
   hurtKey=(s.onGround?"HitToIdle":"HitToFall")+(back?"Back":"")+(lost>1?"Long":"");
   if(lost>0){Cue(lost>1?"oriBadlyHurt_Play":"oriHurt_Play",.48f);HurtKick(lost>1);}
   hurtRight=right;hitTime=hitDuration=(lost>1?.65f:.50f)*(Charm83(4)?.75f:1f);
   ResetMotor();if(blade!=null)blade.Hide();
 }
}
}
