using System;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Visual contact only. Grounded hands use the existing PushAgainstWall
 // loop, independent of wall jump and Sticky. Never enter the climbing motor.
 static bool PushPlane147(float normalX,int side,float gap){
   return normalX*side<-.90f&&gap>=-.045f&&gap<=.06f;
 }
 bool HandAtWall147(Bounds b,int side,float y,out float reach){
   reach=0;
   int count=Physics2D.RaycastNonAlloc(new Vector2(b.center.x,b.min.y+y),Vector2.right*side,
     rays,b.extents.x+.06f,1<<8);
   for(int i=0;i<count;i++){
     var hit=rays[i];var c=hit.collider;
     if(!c||c.isTrigger||!PushPlane147(hit.normal.x,side,hit.distance-b.extents.x))continue;
     var damage=c.GetComponent<DamageHero>();
     if(damage&&damage.isActiveAndEnabled&&damage.damageDealt>0||c.GetComponent<NonSlider>())return false;
     reach=hit.distance;
     return true;
   }
   return false;
 }
 bool PushWall147(HeroController h,int side,out float align){
   align=0;
   if(!h.cState.onGround||h.cState.transitioning||leap||axis*side<0||!Usable(h)||
      (States135()&Data135.BlockPushAgainstWall)!=0||!hull.enabled)return false;
   // Both palms must face solid terrain. Reject curb edges and seams
   // between different planes. Authored fingertips reach .42 to .46.
   var b=hull.bounds;
   float low,high;
   if(!HandAtWall147(b,side,.51f*Scale,out low)||!HandAtWall147(b,side,.80f*Scale,out high)||
      Mathf.Abs(low-high)>.06f)return false;
   align=side*Mathf.Clamp((low+high)*.5f-.40f*Scale,-.14f,.14f);
   return true;
 }
 int liveLeaf;
 // Local playback only. Approximately three steps per second at full speed.
 static float CrouchRate145(float speed){
   return speed>.45f?Mathf.Clamp(speed/3f,.45f,2.2f):1f;
 }
 internal void ExportActor(float[] data,int i,Vector3 foot){
   if(rig==null||stage3D==null)return;
   Vector3 origin=stage3D.ModelOrigin(PhysicalModel125(foot));
   data[i++]=1;data[i++]=liveLeaf;
   i=rig.PoseMatrices(data,i,origin);
   if(liveLeaf!=0)featherRig.PoseMatrices(data,i,origin);
 }
 void Hide(){
   if(gear!=null){gear[0].Hide();gear[1].Hide();}
   if(rig!=null)rig.Hide();if(featherRig!=null)featherRig.Hide();
   if(stage3D!=null)stage3D.Hide();if(blade!=null)blade.Hide();if(lumina!=null)lumina.Hide();
   if(bladeContact!=null)bladeContact.enabled=false;
 }
 // During a room drop HK keeps the player locked and onGround=false for a while
 // after contact. Detect the touchdown independently without stealing control.
 float arrival,entrySpeed,entryFall;
 int entryScene;
 void ObserveLanding(HeroController h){
   int scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
   if(scene!=entryScene||h.cState.dead||h.cState.hazardDeath||h.cState.hazardRespawning){
      arrival=entrySpeed=entryFall=0;entryScene=scene;
   }
   float dt=Time.deltaTime;
   if(arrival>0){
     arrival-=dt;
     if(Usable(h)&&(axis!=0||jumped!=0||swing!=null||dashTime>0))arrival=0;
     return;
   }
   if(Usable(h)){entrySpeed=entryFall=0;return;}
   float speed=-rb.velocity.y;
   if(speed>2){
     entrySpeed=Mathf.Max(speed,entrySpeed);entryFall+=Mathf.Min(dt,.05f)*speed;
   }else if(entrySpeed>11&&entryFall>2.5f&&h.CheckTouchingGround()){
     LandAudio(true);arrival=.66f;entrySpeed=entryFall=0;
   }else if(speed<-.5f)entrySpeed=entryFall=0;
 }
 void LateUpdate(){
   if(broken)return;
   try{
     var h=HeroController.SilentInstance;
     if(!setup93&&!Acquiring81&&Input.GetKeyDown(KeyCode.F6)){
       enabledOri=!enabledOri;if(!enabledOri){CancelCells93();ClearWorld();StopAudio();RestorePointer();}ResetMotor();hitTime=0;banner=Time.realtimeSinceStartup+1.6f;
     }
     LessonTick88();CompassTick83(h);RefreshBoxes85();
     if(h==null||!h.gameObject.activeInHierarchy||h.cState==null||!enabledOri){
       RestoreFilm84();dreamRoom84=-1;if(native!=null)native.forceRenderingOff=false;
       Hide();return;
     }
     Bind(h);if(!ready)return;BindSound(h);
     if(ReplaceDummy84(h))return;
     var s=h.cState;
     bool recovery=Recovery70(h);
     stand87=challengeYaw89=0;string scenePose=Act87(h);
     if(!recovery&&!Acquiring81&&(!native.enabled||s.dead||s.hazardDeath||!hull.enabled&&scenePose==null)){
       native.forceRenderingOff=s.dead;Hide();return;
     }
     ObserveLanding(h);
     bool face=s.facingRight;float wallAlign147=0;
     bool swim86=(SurfaceActive86||s.swimming||h.inAcid)&&!recovery&&!s.dead;
     if(!swim86)onWater86=false;
     gaitNext134=null;gaitWeight134=0;
     float speed=Mathf.Abs(rb.velocity.x);bool loop=false;float rate=1f,clock=-1f;
     string key="Idle",weapon=null;bool live=false;float bladeFrame=frame;
     if(hitTime>0&&Usable(h)&&(axis!=0||leap||dashTime>0||wallFace!=0))hitTime=0;
     if(AcquirePose81(ref key,ref clock,ref loop)||Pose70(h,ref key,ref clock,ref loop)){}
     else if(scenePose!=null){Present87(scenePose,ref key,ref loop,ref clock);}
     else if(s.recoiling||s.recoilFrozen||hitTime>0){
       key=hitTime>0?hurtKey:"Hurt";
       if(hitTime>0){face=hurtRight;clock=hitDuration-hitTime;}
     }else if(swim86){Surface86(ref key,ref face,ref loop,ref clock);}
     else if(DreamPose82(h,ref key,ref clock,ref weapon,ref bladeFrame,ref live)){}
     else if((Aiming||flight>0||skill!=Skill.None&&swing==null)&&pose!=null){
       if(skill==Skill.Arc&&!castReleased)BowPose(Mathf.Clamp(Time.time-Time.fixedTime,0,Time.fixedDeltaTime));
       key=pose;clock=poseTime;loop=poseLoop;face=sign>0;
     }else if(spell133!=null&&swing==null&&skill==Skill.None){
       key=spell133.Clip;clock=spell133.SampleTime;loop=spell133.charging;face=spell133.face>0;
     }else if(bounceClock>0){key="BounceJumpA";clock=Data135.BounceMotion-bounceClock;}
     else if(arrival>0){
       key="FallToCrouch";clock=Mathf.Min(.45f,(.66f-arrival)*1.23f);
     }else if(entryFall>3f&&rb.velocity.y<-.1f){key="FallLongLoop";loop=true;
     }else if(s.focusing){key="HealLoop";loop=true;}
     else if(swing!=null){
       key=weapon=swing.key;clock=frame/60f;face=swordFace>0;
       if(swing==poke&&frame>=9){
        if(frame<15){key="SwordAttackDownLoop";clock=(frame-9)%4/60f;}
        else {key="SwordAttackDownAirTestResolve";clock=(frame-15)/60f;}
       }
       live=frame>=swing.first-2&&frame<swing.last+2;
     }else if(impactMove!=null&&impactAge<.067f){
       face=impactSign>0;weapon=impactMove;live=true;
       bladeFrame=impactFrame+impactAge*60;
       key=impactMove==poke.key?"SwordAttackDownLoop":impactMove;
       clock=impactMove==poke.key?impactAge:bladeFrame/60;
       impactAge+=Time.deltaTime;
     }
     else if((dashTime>0||s.dashing||s.superDashing)&&wallFace==0&&!ceiling&&clamber<=0){
       if(dashTime>0)rate=DashClipClock144(1);
       key=DashKey135;
       if(dashTime>0)clock=DashClipClock144(dashAge);
       if(!s.dashing&&!s.superDashing)face=DashFacing144>0;
     }else if(clamber>0){key="EdgeClamber";face=kickSide>0;rate=2.3f;}
     else if(ceiling){
       if(ceilingAge<.09f)key="JumpToGrabCeilingMove";
       else {key=speed>.5f?"GrabCeilingMove":"GrabCeilingIdle";loop=true;}
     }else if(wallFace!=0||s.wallSliding){
       face=wallFace>0;
       if(wallFace!=0&&grip){
        if(Vertical>0){key="WallSlideUp";loop=true;rate=Mathf.Lerp(.82f,1.15f,Mathf.Clamp01(rb.velocity.y/(8*TravelUnit)));}
        else if(Vertical<0){key="WallSlideDown";loop=true;rate=1.45f;}
        else if(rig.Current=="WallSlideDown"||rig.Current=="SlideDownToGrabWallIdle"&&rig.Age<.2f)key="SlideDownToGrabWallIdle";
        else {key="GrabWall";loop=true;}
       }else if(wallAge<.16f){key=jumped==2&&wallAge<.063f?"DoubleJumpToWall":"WallSlideDownIn";rate=1.7f;}
       else {key="WallSlideDown";loop=true;}
     }else if(glide){
       if(glideAge<.14f){key=jumped==2?(speed>1?"DoubleJumpToGlideMove":"DoubleJumpToGlide"):"FallToGlideMove";rate=2f;}
       else {key=speed>1?"GlideMove":"Glide";loop=true;}
     }else if(crouch){
       key=speed>.45f?"CrouchWalk":"Crouch";loop=true;rate=CrouchRate145(speed);
     }else if(landing>0&&hardLand&&((landing>.18f)||speed<.7f)){
       key="FallToCrouch";clock=(.34f-landing)*1.24f;
     }else if(dashExit>0){
       key=dashBump?"DashForwardWallHit":!s.onGround?"AirDashForwardToFall":axis==0?"DashForwardToIdle":"DashForwardToRun";
     }else if(tailTime>0&&axis==0){key=tail;face=swordFace>0;}
     else if(entrySpeed==0&&!Usable(h)&&Mathf.Abs(rb.velocity.y)<.05f&&h.CheckTouchingGround()){key=speed>1?"Walk":"Idle";loop=true;}
     else if(!s.onGround&&!s.transitioning){
       if(wallExit>0)key=detach>0?"GrabCeilingIdleToFall":"WallSlideDownToFall";
       else if(glideExit>0)key="GlideToFall";
       else if(jumped==4&&leapAge<.55f)key="BounceJumpA";
       else if(jumped==2&&leapAge<.68f)key=speed>.65f?"DoubleJump":"DoubleJumpIdle";
       else if(jumped==3&&leapAge<.59f){
        key=axis*kickSide<0&&leapAge>.15f?"WallJumpTowards":(wallAnim%2==0?"WallJumpAwayB":"WallJumpAway");
        if(leapAge<.15f)face=kickSide>0;
       }else if((jumped==1&&leapAge<.62f)||rb.velocity.y>.18f){
         key=crouchJump?"CrouchJump":speed<.6f?"JumpIdle":jumpSeq==2?"JumpB":jumpSeq==0?"JumpC":"Jump";
       }else {
         bool longFall=rb.velocity.y< -30;
         key=longFall?"FallIdleLong":"FallIdle";gaitNext134=longFall?"FallLongLoop":"Fall";loop=true;
         gaitWeight134=Mathf.Clamp01(speed/(Source62.AirSpeed*TravelUnit));
         float span=Mathf.Lerp(rig.Duration(key),rig.Duration(gaitNext134),gaitWeight134);
         rate=rig.Duration(key)/Mathf.Max(.001f,span);
       }
     }else if(PushWall147(h,face?1:-1,out wallAlign147)){key="PushAgainstWall";loop=true;}
     else if(turnTime>0){key="RunTurn";}
     else if(landing>.01f){key=speed>1?"FallToRun":"FallToCrouch";rate=speed>1?1.15f:2.7f;}
     else if(speed>.3f||Rapid71)GroundPose71(speed,ref key,ref rate,ref loop,ref clock,ref face);
     else if(s.lookingUp||Vertical>0)key="IdleUp";
     else if(rig.Current=="Run"||rig.Current=="Jog"||rig.Current=="JogFast"||rig.Current=="RunToIdle"&&rig.Age<.72f)key="RunToIdle";
     else loop=true;
     if(hitTime>0)hitTime=Mathf.Max(0,hitTime-Time.deltaTime);
     var box=hull.bounds;var foot=new Vector3(box.center.x,box.min.y,h.transform.position.z);
     if(!hull.enabled&&(recovery||scenePose!=null))foot=h.transform.position-Vector3.up*1.41f;
     if(ritual90){lastLift96=Height90();foot.y+=lastLift96;DrawAbsorb90(foot);}
     if(benchPose70&&!recovery){
       foot.y+=SeatLift71();
       // Leave the right half of Quirrel's seat to him, including sleep blend.
       if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="Ruins1_02")
         foot.x-=.17f*(hop71?Mathf.Clamp01(seatTime71/.49f):1f);
     }
     else if(!recovery)HopFoot96(ref foot);
     if(swim86&&key.StartsWith("SwimSurface"))foot.y+=.17f;
     // Match the hand reach of the climbing poses to the narrower terrain hull.
     if(wallFace!=0&&swing==null)foot.x-=wallFace*(key=="WallSlideUp"?.29f:.20f)*Size85;
     if(key=="PushAgainstWall")foot.x+=wallAlign147;
     var origin=stage3D.ModelOrigin(foot);
     rig.Draw(key,rate,loop,Aiming?Mathf.Min(Time.unscaledDeltaTime,.05f):Time.deltaTime,origin,Scale,face,native,false,null,clock,stand87>0?"Idle":gaitNext134!=null?gaitNext134:key==pose?pose2:null,stand87>0?stand87:gaitNext134!=null?gaitWeight134:aimMix,challengeYaw89);
     ListenToPose(key);
     // Keep the original rig, weapon sockets, hit tests and gameplay foot.
     // Rebase only projected pixels, retaining all pre-existing pose offsets.
     Vector3 paint125=DisplayFoot125(foot,box,h,recovery||ritual90||benchPose70||scenePose!=null||Acquiring81);
     original125=foot;offset125=(Vector2)(paint125-foot);presenting125=true;
     try{
       ToolShow(key,origin,foot);
       liveLeaf=key=="Glide"||key=="GlideMove"?4945:key=="Leaf"||key=="LeafAir"?7161:0;
       if(liveLeaf!=0)featherRig.Draw(key,rate,loop,Time.deltaTime,origin,Scale,face,native,false,rig);
       else featherRig.Hide();
       float swordLimit=reachLimit105>0?reachLimit105+reachAxis105.y*(rb.position.y-foot.y):0;
       blade.Render(rig.Hand,rig.Palm,weapon,bladeFrame,live,face?1:-1,origin,foot,lumina.MoonOn,reachAxis105,swordLimit);
       Vector3 pan=Vector3.zero;
       bool blink86=Blink86(recovery);
       lumina.Draw(paint125,native,Time.deltaTime,blink86);
       stage3D.Show(paint125,native,blink86,pan,lumina.BodyTexture);
     }finally{
       presenting125=false;offset125=Vector2.zero;
     }
     native.forceRenderingOff=true;
   }catch(Exception e){Transient(e);}
 }
 void OnGUI(){
   if(Time.realtimeSinceStartup<banner)GUI.Box(new Rect(25,25,230,36),enabledOri?"ORI   /   ON":"ORI   /   OFF");
 }
}
}
