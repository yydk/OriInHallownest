using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using GlobalEnums;
namespace OriHall {
public partial class Bridge {
 enum Skill { None=-1,Edge,Smash,Arc,Spike,Star,Burst,Blaze,Flash,Sentry,Heal,Flap,Launch,Bash }
 // These indices are the original texture order in kit.py.
 static readonly string[] skillNames={"精灵之刃","精灵之锤","精灵之弓","光矛","精灵之星","光之爆裂","烈焰","闪光","哨兵","再生","拍打","炮弹跳跃","猛击"};
 static readonly string[] help={
 "连续点按挥剑，W 上挑，S 下刺","连按挥锤。W 上挑，S 重砸","按住瞄准并蓄力，松开射箭","地面后跳，空中短暂停留，瞄准后掷出","投出回旋星，去程或回程再按可悬停一次","地面蓄力可借力，空中点投或按住瞄准","点按引燃周围敌人，长按扩大火圈","再次施放可关闭持续伤害的光环","召唤蝴蝶哨兵，自动追击敌人","按住再生，恢复生命","挥动羽毛，吹开敌人并弹回飞弹","按住瞄准，松开向所选方向发射","锁定附近目标，松开向箭头方向弹射"};
 static readonly float[] costs={0,0,Wisp.ArrowCost,Wisp.SpikeCost,Wisp.StarCost,Wisp.BurstCost,Wisp.BlazeCost,Wisp.GlowCost,Wisp.SentryCost,Wisp.HealCost,0,0,0};
 static readonly Color[] tone={new Color(.72f,.48f,1),new Color(.26f,.72f,1),new Color(.39f,.96f,1),new Color(.6f,.59f,1),new Color(.46f,1,.86f),new Color(1,.56f,.1f),new Color(1,.25f,.055f),new Color(1,.8f,.29f),new Color(.7f,.48f,1),new Color(.30f,1,.55f),new Color(.4f,.87f,1),new Color(.18f,.78f,1),new Color(.31f,.95f,1)};
 static Color Tint(Skill s){return tone[Mathf.Max(0,(int)s)];}
 readonly Skill[] slots={Skill.Edge,Skill.Arc,Skill.Heal};
 float pool{get{
   if(LockEnergy105)return 2;
   int value=Has(5)?BaseLife83:BaseEnergy83;
   return portable102?Mathf.Min(LimitEnergy105,value):value;
 }}
 float energy=Wisp.Cap,energyFlash;
 float[] cool=new float[13];
 float[] bindPing=new float[3];
 Texture2D[] icons;
 Gear[] gear;
 Skill skill=Skill.None;
 int skillSlot=-1,sign=1,kitScene=-1,kitWarn;
 float castTime,castEnd,releaseAt,hold,releasePower,healNext;
 bool catching,castAir,castReleased,skillFired,flash,kitReady,gearVisible;
 float pulseAt;
 Vector2 aim=Vector2.right,head,gripPos;
 string pose,tool,pose2;
 float aimMix;
 float poseTime,toolTime;
 bool poseLoop;
 int toolIndex;
 bool wheel;
 int hover=-1,blockMask,prevButtons,stopTaps;
 float uiSince;
 // The game combines this factor with hit slowdown, menus and focus.
 // Release only our factor. A snapshot of Time.timeScale may already be stale.
 TimeManager.TimeControlInstance clock138;
 bool prevCancel86;
 bool ownsClock,prevQ,prevBash,prevEsc,wasCursor,bashWaiting;
 float bashPressedAt;
 const float BashInputWindow=.50f;
 CursorLockMode wasLock;
 Vector2 focus;
 Vector2 Center{get{return hull.bounds.center;}}
 bool Held(int i){
   return i==0?Key(KeyCode.Mouse0):i==1?Key(KeyCode.E)||Key(KeyCode.Mouse3):i==2&&(Key(KeyCode.R)||Key(KeyCode.Mouse4));
 }
 bool SwordHeld{get{for(int i=0;i<3;i++)if(slots[i]==Skill.Edge&&(blockMask&(1<<i))==0&&Held(i))return true;return false;}}
 bool SwordPressed{get{for(int i=0;i<3;i++)if(slots[i]==Skill.Edge&&(blockMask&(1<<i))==0&&
  (i==0?Down93(KeyCode.Mouse0):i==1?Down93(KeyCode.E)||Down93(KeyCode.Mouse3):Down93(KeyCode.R)||Down93(KeyCode.Mouse4)))return true;return false;}}
 void LoadKit(HeroController h){
  if(kitReady)return;
  gear=Gear.Load(transform,h.gameObject.layer);
  icons=new Texture2D[23];
  using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"kit.bin")))){
    if(System.Text.Encoding.ASCII.GetString(r.ReadBytes(7))!="OriKit2")throw new InvalidDataException("kit.bin");
    for(int i=0;i<icons.Length;i++){
      int w=r.ReadInt32(),v=r.ReadInt32();
      var t=new Texture2D(w,v,TextureFormat.DXT5,false);
      t.LoadRawTextureData(r.ReadBytes(w*v));t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;t.Apply(false,true);
      icons[i]=t;
    }
    if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("kit.bin size");
  }
  gear[0].Texture(icons[21]);gear[1].Texture(icons[22]);
  lumina.kit=this;LoadOrbs();LoadBars152();
  if(!portable102)LoadSlots();ReloadFeel();ReloadDamage81();LoadShards();
  var overlay=new GameObject("Ori | equipment HUD");overlay.transform.SetParent(transform,false);
  hudCamera=overlay.AddComponent<Camera>();hudCamera.cullingMask=0;hudCamera.depth=5000;
  hudCamera.clearFlags=CameraClearFlags.Nothing;hudCamera.allowHDR=false;hudCamera.allowMSAA=false;
  hudCamera.useOcclusionCulling=false;hudCamera.orthographic=true;
  Camera.onPostRender+=AbilityGUI;kitReady=true;Note("12 slots / Bash / Gear loaded");
 }
 string SlotPath{get{return Path.Combine(PublicRuntime.Folder,"bindings.txt");}}
 void LoadSlots(){
  try{
   if(!File.Exists(SlotPath))return;
   var a=File.ReadAllText(SlotPath).Trim().Split(',');if(a.Length!=3)return;
   var tmp=new HashSet<int>();foreach(var s in a){int n;if(!int.TryParse(s,out n)||n<0||n>=12||!tmp.Add(n))return;}
   for(int i=0;i<3;i++)slots[i]=(Skill)int.Parse(a[i]);
  }catch(Exception e){Note("bindings "+e.Message);}
 }
 void Choose(int i,int index){
  if(index<0||index>=12||!CanUse81(index))return;
  int previous=Array.IndexOf(slots,(Skill)index);
  if(previous>=0)slots[previous]=slots[i];
  slots[i]=(Skill)index;
  Rebind135();
  bindPing[i]=Time.unscaledTime+.35f;RefreshLesson88();
  // Swapping slots keeps the aura. Only removing Flash from the loadout
  // ends its drain, loop sound and hit checks. The last glow still collapses.
  if(Array.IndexOf(slots,Skill.Flash)<0){
    if(flash&&(removedSpell159==null||removedSpell159.kind!=Skill.Flash))CloseGlow();
  }
  int starSlot=Array.IndexOf(slots,Skill.Star);
  foreach(var shot in shots)if(shot.kind==Skill.Star&&shot.alive){
    if(starSlot<0){shot.released134=true;shot.spinEdge134=false;}
    else shot.slot=starSlot;
  }
  blockMask|=prevButtons&(1<<i);
  if(journey70){if(growthReady81&&AtSeat70(PlayerData.instance))gearDirty84=true;return;}
  try{File.WriteAllText(SlotPath,(int)slots[0]+","+(int)slots[1]+","+(int)slots[2]);}catch(Exception e){Note(e.Message);}
 }
 void FreezeClock(){
   if(ownsClock)return;
   EndHitPause();wasCursor=Cursor.visible;wasLock=Cursor.lockState;
   clock138=TimeManager.CreateTimeControl(0f,(TimeManager.TimeControlInstance.Type)0);
   uiSince=Time.unscaledTime;ownsClock=true;
   Cursor.lockState=CursorLockMode.None;Cursor.visible=false;
 }
 void ResumeClock(){
   if(!ownsClock)return;
   var clock=clock138;clock138=null;ownsClock=false;
   try{if(clock!=null)clock.Release();}
   finally{Cursor.lockState=wasLock;Cursor.visible=wasCursor;blockMask|=prevButtons;}
 }
 void CloseAim(){if(!thrown146)RestorePair146();if(LiveLaunch142)blockMask|=prevButtons;ShopOpen84=false;bashWaiting=false;if(Aiming){ReleaseSound("aim");EndAimPad();}ResumeClock();wheel=false;aimMode=Skill.None;aimTarget=null;hover=-1;}
 void OnDestroy(){if(staging155!=null)staging155.Dispose();ReleaseBars152();RemoveClash140();RestorePair146();ReleaseProfiles102();On.HutongGames.PlayMaker.Actions.Wait.OnEnter-=MasterWait100;ReleaseCores95();ReleaseAim94();ReleaseCells93();ReleaseSoul85();ReleaseBoxes85();ReleasePane84();ReleaseInterface83();ReleaseTree90();ReleaseLights82();ReleaseDream82();ReleaseShade82();ResumeClock();ReleaseShards();ReleaseShakes();StopAudio();if(playerSfx!=null)playerSfx.Dispose();ReleaseRumble();if(lumina!=null)lumina.ReleaseMoon();Camera.onPostRender-=AbilityGUI;HideOriginal(false);StopShock();}
 void OnDisable(){ClearClash140();RestorePair146();StopSettings93(true);CancelCells93();ResetLesson88();ResetSpells159();StopAudio();CloseAim();RestorePointer();HideOriginal(false);StopShock();}
 void OnApplicationFocus(bool yes){unfocused=!yes;if(!yes){unboundAim166=resetLaunchOnContact166=false;ResetCombo144();pendingMelee142=-1;StopSettings93(true);bashWaiting=false;stopTaps=0;if(ownsClock||LiveLaunch142){CloseAim();StopSkill();CloseSpell133();}RestorePointer();}}
 void KitFault(Exception e){
   StopSettings93(false);
   CloseAim();StopSkill();ResetSpells159();
   if(kitWarn++<5)Note("isolated skill error "+e);
 }
 void ResetKitAction(){
   RestorePair146();
   hammerExited166=true;resetLaunchOnContact166=false;
   ResetCombo144();pendingMelee142=-1;stopTaps=0;CloseAim();StopSkill();ResetSpells159();flight=bounceClock=pullTime=0;glideLock=0;launchUsed=false;
 }
 void StopSkill(){
   unboundAim166=false;
   ExitHammer166();
   if(hammerClash140)CloseClash140();
   if(skill==Skill.Flap&&castTime<castEnd)flapActive144=false;
   if(skill==Skill.Burst&&!castReleased&&refundable144>0)
     energy=Mathf.Min(pool,energy+refundable144);
   prepaid144=false;refundable144=0;
   slowBow134=slowAirAim133=false;
   aimSpeed135=Vector2.zero;CancelAudio();
   lock93=null;skill=Skill.None;skillSlot=-1;castTime=hold=castEnd=0;pose=tool=pose2=null;aimMix=0;poseLoop=skillFired=castReleased=false;gearVisible=false;
   catching=false;hammerQueued=false;hammerStep=-1;gearFade=1;
   if(gear!=null){gear[0].Hide();gear[1].Hide();}
 }
 void ClearWorld(){
   ClearClash140();
   ResetKitAction();QuietWorld();ResetImpacts();foreach(var a in shots)if(a.transfer86)DropReturn86(a);shots.Clear();fadingTrails.Clear();ResetShardEffects();burning.Clear();grenadeBursts.Clear();tripleSince=-10;rings.Clear();deflected.Clear();
   flash=false;flashOff=-10;bashHint=null;bashNext=scanNext=0;Array.Clear(cool,0,cool.Length);shieldUntil=0;
   if(lumina!=null)lumina.Hide();
 }
 void KitUpdate(){
   if(!kitReady)return;
   int scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
   if(scene!=kitScene){ClearWorld();kitScene=scene;}
   Remember93();TickNative83();TickHitPause();TrainUpdate();AudioTick();UpdatePointer();HealthUpdate80();
   int pressed=0;
   for(int i=0;i<3;i++)if(Held(i))pressed|=1<<i;
   blockMask&=pressed;int tapped=pressed&~prevButtons&~blockMask;prevButtons=pressed;
   int pending=stopTaps;stopTaps=0;
   bool cancel86=Key(KeyCode.Mouse1)&&!prevCancel86;prevCancel86=Key(KeyCode.Mouse1);
   bool q=Key(KeyCode.Q),b=CanUse81(12)&&(Key(KeyCode.Mouse1)||Key(KeyCode.F)),esc=Key(KeyCode.Escape);
   bool qDown=q&&!prevQ,bDown=b&&!prevBash,escaped=esc&&!prevEsc;prevQ=q;prevBash=b;prevEsc=esc;
   if(esc||unfocused||ownsClock||!enabledOri||hero==null||!Usable(hero)||GameManager.instance.isPaused||
      (bashWaiting&&(Time.time-bashPressedAt>=BashInputWindow||!CanUse81(12))))bashWaiting=false;
   if(!enabledOri||hero==null||!ready||hero.cState==null||!hero.gameObject.activeInHierarchy||hero.cState.dead||hero.cState.transitioning||hero.cState.hazardDeath){
     if(ownsClock||LiveLaunch142||unboundAim166||spell133!=null||removedSpell159!=null||detachedTurret159!=null||flash||shots.Count>0||burning.Count>0||rings.Count>0||flight>0)ClearWorld();
     if(hero!=null&&hero.cState!=null&&hero.cState.dead){energy=pool;ResetLife99();}
     return;
   }
   if(escaped||!Usable(hero)||GameManager.instance.isPaused){
     unboundAim166=resetLaunchOnContact166=false;
     ResetCombo144();pendingMelee142=-1;
     if(LiveLaunch142)LeaveAim142();else if(ownsClock){CloseAim();StopSkill();}return;
   }
   if(ShopInput84())return;
   if(paneActive84)return;
   if(wheel){
     if(!q){CloseAim();return;}
     hover=SelectSector();
     for(int i=0;i<3;i++)if((tapped&(1<<i))!=0)Choose(i,hover);
     return;
   }
   if(aimMode==Skill.Launch&&cancel86){
     // Consume both held inputs. No release, resource, cooldown, or auto-bash.
     LeaveAim142();stopTaps=0;return;
   }
   if(Aiming){UpdateAim(b);return;}
   if(pauseEnd>0){
     stopTaps=tapped!=0?tapped:pending;
     if(bDown)prevBash=false;
     return;
   }
   if(Time.timeScale<.001f)return;
   if(tapped==0)tapped=pending;
   if(qDown){
     
     SuspendCombo166();pendingMelee142=-1;choice93=step93=0;guides93=wheelCross131=wheelStick131=false;wheel=true;FreezeClock();hover=SelectSector();return;
   }
   // The button edge starts one gameplay-time window. Releasing does
   // not cancel it and holding cannot renew it. Lock consumes the press.
   if(bDown&&!unfocused){bashPressedAt=Time.time;bashWaiting=true;}
   bool acquire=bashWaiting&&!CastLock&&(States135()&Block135(Skill.Bash))==0&&Time.time>=bashNext;
   if(CanUse81(12)&&(acquire||Time.time>=scanNext)){scanNext=Time.time+.063f;bashHint=FindBash();}
   if(acquire&&bashHint!=null){bashWaiting=false;StartAim(Skill.Bash,bashHint,-1);return;}
   if(acquire&&bDown){
     Cue("oriBashNoTarget_Play",.22f);
     if(lumina.MoonOn)RangeBurst(2729,Center,.34f,.23f,.46f);
   }
   for(int i=0;i<3;i++)if((tapped&(1<<i))!=0&&slots[i]!=Skill.Edge){if(!Collect144(i))UseSlot(i);if(Aiming)return;}
 }
 Vector2 AimVector(Vector2 from){
   if(!PointerMode93){
     Vector2 direction=Direction93(true);
     if(direction.sqrMagnitude>.0625f)return direction.normalized;
     if(Aiming&&aim.sqrMagnitude>.1f)return aim.normalized;
     return hero.cState.facingRight?Vector2.right:Vector2.left;
   }
   var cam=Camera.main;Vector2 d=Vector2.zero;
   if(cam!=null){
    var pt=cam.WorldToScreenPoint(new Vector3(from.x,from.y,hero.transform.position.z));
    d=(Vector2)Input.mousePosition-(Vector2)pt;
   }
   if(d.sqrMagnitude<225||Input.mousePosition.x<1&&Input.mousePosition.y<1)d=new Vector2(Horizontal,Vertical);
   return d.sqrMagnitude<.1f?(hero.cState.facingRight?Vector2.right:Vector2.left):d.normalized;
 }
 bool CanSpend(float amount){
   float due=amount*CostFactor;
   return Training||energy+.0001f>=due||Has(27)&&Life>Mathf.CeilToInt(due-energy-.0001f);
 }
 bool Spend(float amount){
   if(Training){energy=pool;return true;}
   if(!CanSpend(amount)){Cue("oriChargeFlameNotEnoughEnergy_Play",.23f,null,.32f);LowMana95();return false;}
   float due=amount*CostFactor;
   if(energy+.0001f<due)PayLife(Mathf.CeilToInt(due-energy-.0001f));
   energy=Mathf.Max(0,energy-due);return true;
 }
 void Harvest(){
   GainEnergy(HarvestAmount105);energyFlash=Time.time+.28f;
   lumina.Burst(Center,8,Tint(Skill.Arc),2.7f,.38f);
 }
 bool Deliver(GameObject target,HitInstance hit,Breakable wood=null){
   if(target==null)return false;
   BeforeHit80(target);
   // Match DamageEnemies.DoDamage. HitTaker only dispatches IHitResponder.
   // Boss encounter scripts wait for TAKE DAMAGE before the HP change.
   HealthManager puff=null;int before=0;
   bool gruz89=target.name=="Giant Fly"&&target.scene.name=="Crossroads_04";
   if(hit.DamageDealt>0&&!gruz89){
     var receiver=target.GetComponentInParent<HealthManager>();
     if(receiver!=null){
       FlyingHalf101(receiver);
       if(receiver.name.StartsWith("Inflater")){puff=receiver;before=receiver.hp;}
       FSMUtility.SendEventToGameObject(receiver.gameObject,"TAKE DAMAGE");
       if(!receiver||!target)return false;
     }
   }
   if(gruz89&&hit.DamageDealt>0){
     var fly=FSMUtility.LocateFSM(target,"Big Fly Control");
     if(fly!=null){
       string st=fly.ActiveStateName;
       // Outside Battle Range, the native controller deliberately stays invincible.
       if(st=="Invincible"||st=="Init")return false;
       if(st=="Sleep"){
         fly.SendEvent("TAKE DAMAGE");st=fly.ActiveStateName;
       }
       // Let Wake finish registering the room and closing its gates before
       // allowing the first lethal hit. Never set defeat or gate flags here.
       if(st=="Sleep"||st=="Wake Sound"||st=="Wake"){
         var hp=target.GetComponent<HealthManager>();
         if(hp!=null&&hit.DamageDealt*hit.Multiplier>=hp.hp)return false;
       }
     }
   }
   // HitTaker defaults to the collider and two ancestors. Our per-swing
   // key has already resolved a Breakable, sometimes one level higher.
   // Include that exact component; keep the default for all other hits.
   int depth=3;
   if(wood!=null&&wood.gameObject!=target){
     int n=1;Transform p=target.transform;
     while(p!=null&&p!=wood.transform){p=p.parent;n++;}
     if(p)depth=Math.Max(depth,n);
   }
   try{HitTaker.Hit(target,hit,depth);if(puff)Inflate101(puff,before);return true;}
   catch(Exception e){if(kitWarn++<5)Note("isolated receiver "+(target!=null?target.name:"pooled")+" "+e.Message);return false;}
 }
}
}
