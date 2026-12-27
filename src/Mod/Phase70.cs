using System;
using System.IO;
using System.Collections;
using System.Reflection;
using UnityEngine;
using GlobalEnums;
namespace OriHall {
public partial class Bridge {
 static bool Flag70(string key){return Array.IndexOf(Environment.GetCommandLineArgs(),key)>=0;}
 bool hall70,col70,journey70,loaded70;
 string home70;
 const string Hall70="GG_Workshop",Trial70="Room_Colosseum_01";
 void Install70(){
   if(Practice){
     hall70=!portable102&&Flag70("-ori-hall");col70=!portable102&&!hall70&&Flag70("-ori-colosseum");
     journey70=portable102||!hall70&&!col70&&Flag70("-ori-journey");
     palace84=!portable102&&journey70&&Flag70("-ori-palace");
     route84=!portable102&&journey70&&!palace84&&Flag70("-ori-route");
     home70=Path.Combine(Directory.GetParent(Application.dataPath).FullName,palace84?"OriPalace":route84?"OriRoute":"OriFull");
     // The practice process never hands off to any of the four platform slots.
     On.GameManager.SaveGame_int_Action1+=PrivateSave70;
     On.GameManager.AwardAchievement+=(orig,gm,key)=>{};
     On.GameManager.ClearSaveFile+=(orig,g,slot,cb)=>{if(cb!=null)cb(false);};
     On.GameManager.LoadGame+=(orig,g,slot,cb)=>{if(cb!=null)cb(false);};
     if(journey70)unlimited=false;
   }
   On.HeroController.DieFromHazard+=Hazard70;
   On.HeroController.Die+=Die70;
 }
 bool OpenArena70(GameManager g){
   if(!hall70&&!col70)return false;
   var p=g.playerData;p.disablePause=false;p.permadeathMode=0;
   p.atBench=false;p.respawnType=1;p.respawnFacingRight=true;
   if(hall70){
    p.enteredGGAtrium=p.hasGodfinder=p.hasDreamNail=p.godseekerUnlocked=p.zoteStatueWallBroken=true;
    // The separate cage uses BossScene.IsUnlockedSelf, not statueStateRadiance.
   // Only the isolated Hall uses this temporary player data.
   if(!p.unlockedBossScenes.Contains("Radiance Boss Scene"))p.unlockedBossScenes.Add("Radiance Boss Scene");
   p.respawnScene=Hall70;p.respawnMarkerName="RestBench (1)";
    foreach(var f in typeof(PlayerData).GetFields(BindingFlags.Public|BindingFlags.Instance))
     if(f.FieldType==typeof(BossStatue.Completion)){
      var state=BossStatue.Completion.None;state.isUnlocked=true;state.hasBeenSeen=true;
      f.SetValue(p,state);
     }
   }else{
    p.seenColosseumTitle=true;
    p.colosseumBronzeOpened=p.colosseumSilverOpened=p.colosseumGoldOpened=true;
    p.colosseumBronzeCompleted=p.colosseumSilverCompleted=p.colosseumGoldCompleted=true;
    p.respawnScene="Room_Colosseum_02";p.respawnMarkerName="RestBench";
   }
   g.BeginSceneTransition(new GameManager.SceneLoadInfo{SceneName=hall70?Hall70:Trial70,EntryGateName="left1",IsFirstLevelForPlayer=true,AlwaysUnloadUnusedAssets=true,WaitForSceneTransitionCameraFade=false,PreventCameraFadeOut=true});
   return true;
 }
 [Serializable] sealed class Journey70 {
   public string kind;
   public int difficulty102,rules105;
   public SaveGameData world;
   public string seat;
   public bool greenpathReturn=false,stationReturn90=false;
   // JsonUtility in HK silently omits nested mod-defined records.
   // Keep the versioned Ori payload as a string beside the native SaveGameData.
   public string equipment;
   [NonSerialized] public GrowthSave81 ori;
 }
 string File70{get{return Path.Combine(home70,"bench.json");}}
 bool protected70,arriving70,revive71,greenpathReturn89,stationReturn90;
 string lastScene70,lastMarker70;
 MapZone lastZone70;
 int lastType103;
 bool lastFacing70,returnSeat70;
 void Anchor70(PlayerData p){
   lastScene70=p.respawnScene;lastMarker70=p.respawnMarkerName;
   lastFacing70=p.respawnFacingRight;lastZone70=p.mapZone;lastType103=p.respawnType;
 }
 static bool AnchorValid103(PlayerData p){
   return p!=null&&p.respawnType>=0&&p.respawnType<=2&&!string.IsNullOrEmpty(p.respawnScene)&&
     !string.IsNullOrEmpty(p.respawnMarkerName)&&Application.CanStreamedLevelBeLoaded(p.respawnScene);
 }
 void RestoreSeat70(GameManager gm){
   if(!returnSeat70)return;
   returnSeat70=false;
   if(!journey70||string.IsNullOrEmpty(lastScene70))return;
   var p=gm.playerData;if(AnchorValid103(p))return;
   p.respawnScene=lastScene70;p.respawnMarkerName=lastMarker70;
   p.respawnFacingRight=lastFacing70;p.respawnType=lastType103;p.mapZone=lastZone70;
 }
 float toggleAt70=-2;
 void ToggleStatue70(){
   if(!hall70||!Usable(hero)||Time.unscaledTime-toggleAt70<1.7f)return;
   BossStatue found=null;float best=4.5f;
   foreach(var statue in FindObjectsOfType<BossStatue>()){
     if(statue.dreamBossScene==null||!statue.DreamStatueState.isUnlocked)continue;
     float d=Vector2.Distance(hero.transform.position,statue.transform.position);
     if(d<best){found=statue;best=d;}
   }
   if(found==null){Tip("靠近有第二形态的雕像");return;}
   toggleAt70=Time.unscaledTime;
   bool alt=!found.UsingDreamVersion;
   bool lever=found.GetComponentInChildren<BossStatueLever>()!=null;
   found.SetDreamVersion(alt,lever,true);
   Tip(alt?"已切换至第二形态":"已切换至第一形态");
   Note("Alternate "+found.name+" "+found.UsingDreamVersion);
 }
 bool BeginJourney70(GameManager g){
   if(!journey70)return false;
   if(palace84&&!File.Exists(File70)&&!File.Exists(File70+".bak")){
     try{PreparePalace84(g);}catch(Exception ex){Note("Could not create palace save "+ex);protected70=true;}
   }
   foreach(string path in new[]{File70,File70+".bak"}){
     if(!File.Exists(path))continue;
     try{
       var save=Read70(path);recovered102=protected70;protected70=false;progress81=save.ori;var p=save.world.playerData;
       PlayerData.instance=g.playerData=p;SceneData.instance=g.sceneData=save.world.sceneData;
       p.profileID=0;p.atBench=false;g.profileID=0;g.inputHandler.RefreshPlayerData();
       Mastery103(p);Refill70(p);p.disablePause=false;p.isInvincible=false;
       Anchor70(p);arriving70=p.respawnType==1;loaded70=true;first=false;Note("Journey restored "+p.respawnScene+" "+p.respawnMarkerName);
       // Two one-time legacy migration points. Future saves use HK's anchor.
       greenpathReturn89=save.greenpathReturn&&route84&&p.respawnScene=="Fungus1_31"&&!p.zoteRescuedBuzzer&&!p.zoteDead;
       stationReturn90=save.stationReturn90&&route84&&p.respawnScene=="Fungus1_37"&&!p.hasWalljump;
       if(greenpathReturn89||stationReturn90)arriving70=false;
       g.ContinueGame();return true;
     }catch(Exception e){Note("Unreadable journey "+path+" "+e.Message);protected70=true;}
   }
   if(portable102&&(protected70||resuming102))return false;
   if(protected70){Note("Keeping unreadable files intact, opening temporary practice.");journey70=false;return false;}
   // Native story intro. No TestRoom or Godhome flags are given to this player.
   loaded70=true;
   if(Seeker105){
     // The native boss rush sets up doors, dream flags, spells and the
     // entrance scene. Extra currency is granted once, never on resume.
     var p=g.playerData;p.AddGGPlayerDataOverrides();
     p.royalCharmState=4;p.charmsOwned=40;p.canOvercharm=true;
     p.geo=6000;p.nailSmithUpgrades=4;p.nailDamage=21;p.permadeathMode=0;
     p.maxHealth=p.maxHealthBase;p.health=p.maxHealth;p.CalculateNotchesUsed();
     // Begin at the native Atrium bench. The intermediate Godseeker
     // conversation requires a separate input before it opens the Atrium.
     p.enteredGGAtrium=true;p.respawnScene="GG_Atrium";p.respawnMarkerName="RestBench";
     p.respawnType=1;p.respawnFacingRight=true;arriving70=false;
     Anchor70(p);g.ContinueGame();return true;
   }
   g.StartNewGame(false,false);return true;
 }
 Journey70 Read70(string path,bool preview=false){
   var j=JsonUtility.FromJson<Journey70>(File.ReadAllText(path));
   if(j!=null&&!string.IsNullOrEmpty(j.equipment))
     j.ori=Newtonsoft.Json.JsonConvert.DeserializeObject<GrowthSave81>(j.equipment);
   if(j==null||(!preview&&j.kind!=JourneyKind84)||(portable102&&!ModeValid105(j,preview))||j.ori==null||(j.ori.version<1||j.ori.version>4)||j.ori.bindings==null||j.ori.bindings.Length!=3||j.ori.gear==null||j.ori.gear.Length!=24||j.ori.levels==null||j.ori.levels.Length!=48||j.world==null||j.world.playerData==null||j.world.sceneData==null||
      j.world.sceneData.geoRocks==null||j.world.sceneData.persistentIntItems==null||j.world.sceneData.persistentBoolItems==null||
      !AnchorValid103(j.world.playerData)||
      j.seat!=j.world.playerData.respawnScene+"/"+j.world.playerData.respawnMarkerName||
      !Application.CanStreamedLevelBeLoaded(j.world.playerData.respawnScene))throw new InvalidDataException("bench data");
   // Map only awards already present on disk. Visiting an area after loading
   // can no longer grant a core. Commit the migration on the next successful save.
   if(!preview&&Growth81&&j.ori.version<4){
     j.ori.creditedBosses97=PreviousAwards97(j.world.playerData);
     j.ori.missedTitles97=j.ori.creditedBosses97&3;
   }
   return j;
 }
 void PrivateSave70(On.GameManager.orig_SaveGame_int_Action1 orig,GameManager gm,int slot,Action<bool> complete){
   // Preserve the native callbacks for events, death and Save & Quit. No
   // practice or portable game is allowed to fall through to a platform slot.
   bool ok=!journey70||!loaded70||Write70(gm,true);
   if(complete!=null)complete(ok);
 }
 // Some Ori pickups bypass the original Get/Save sequence. Coalesce their
 // permanent changes, leaving an explicit HK save synchronous even mid-scene.
 float changed103=-1;
 void Changed103(){
   if(journey70&&loaded70&&!writing70&&!protected70)changed103=Time.unscaledTime;
 }
 void SaveChanges103(PlayerData p){
   if(changed103<0||!journey70||!loaded70||protected70||writing70||Time.unscaledTime-changed103<.45f||
      !growthReady81||Acquiring81||cellPlaying93||!Usable(hero)||p.health<=0||p.atBench||hero.cState.transitioning||
      GameManager.instance.gameState!=GameState.PLAYING||!AnchorValid103(p))return;
   changed103=-1;Write70(GameManager.instance,true);
 }
 GrowthSave81 Current103(){
   RememberDouble137(progress81);
   if(growthReady81)return Snapshot81();
   if(progress81.bindings!=null)return progress81;
   // A new game's opening may save before the rig and its equipment exist.
   var d=new GrowthSave81{version=4,slots=3,bindings=new[]{0,Growth81?-1:2,9},gear=new int[24],levels=new int[48]};
   RememberDouble137(d);FillProgress105(d);return d;
 }
 bool writing70,benchPose70,seatDone70;
 int seatScene70;
 const float benchLift70=.515f;
 float seatStart70,deathAt70=-100f,seatSaved70=-1;
 ulong packedCharms83;
 bool gearDirty84;
 static ulong CharmMask83(PlayerData p){
   ulong mask=0;
   if(p.equippedCharms!=null)foreach(var id in p.equippedCharms)if(id>0&&id<=40)mask|=1UL<<id;
   return mask;
 }
 static bool AtSeat70(PlayerData p){
   return p!=null&&p.atBench&&p.respawnType==1&&p.respawnScene==UnityEngine.SceneManagement.SceneManager.GetActiveScene().name&&
     !string.IsNullOrEmpty(p.respawnMarkerName);
 }
 void Refill70(PlayerData p){
   p.health=p.maxHealth;ResetLife99();energy=pool;
 }
 bool Write70(GameManager g,bool nativeSave=false){
   if(protected70){Tip("独立存档异常，文件已保留");return false;}
   if(writing70)return true;
   var p=g.playerData;
   if(!nativeSave&&(!AtSeat70(p)||p.health<=0||hero==null||hero.cState.dead))return true;
   if(!AnchorValid103(p)||g.sceneData==null||p!=PlayerData.instance||g.sceneData!=SceneData.instance)return false;
   writing70=true;
   try{
    if(!nativeSave)Refill70(p);
    p.playTime=Mathf.Max(p.playTime,g.PlayTime);
    p.version=PublicRuntime.RuntimeVersion();g.SaveLevelState();p.CountGameCompletion();
    if(!nativeSave)RestoreGrowth81();
    var j=new Journey70{kind=JourneyKind84,difficulty102=mode102,rules105=rules105,ori=Current103(),world=new SaveGameData(BindingSave105(p),g.sceneData),seat=p.respawnScene+"/"+p.respawnMarkerName};
    j.equipment=Newtonsoft.Json.JsonConvert.SerializeObject(j.ori);
    Directory.CreateDirectory(home70);
    string path=File70,tmp=path+".new";
    File.WriteAllText(tmp,JsonUtility.ToJson(j),new System.Text.UTF8Encoding(false));
    var test=Read70(tmp);
    if(test.equipment!=j.equipment||test.ori.mask!=j.ori.mask||test.seat!=j.seat||test.world.playerData.geo!=p.geo||test.world.playerData.health!=p.health)throw new InvalidDataException("bench mismatch");
    if(File.Exists(path))File.Replace(tmp,path,recovered102?null:path+".bak");else File.Move(tmp,path);
    recovered102=false;changed103=-1;
    Anchor70(p);
    if(nativeSave){
     return true;
    }
    seatSaved70=Time.unscaledTime;gearDirty84=false;packedCharms83=CharmMask83(p);
    Tip(palace84?"长椅 · 已保存至白宫旅程":Seeker105?"长椅 · 已保存至寻神者":route84?"长椅 · 已保存至成长旅程":"长椅 · 已保存至全能力旅程");Note("Saved journey "+j.seat+" geo="+p.geo);return true;
   }catch(Exception e){Tip("旅程保存失败，已保留上次进度");Note("Journey save failed "+e);return false;}
   finally{writing70=false;}
 }
 int radianceHall86=-1;
 void OpenRadiance86(int handle){
   if(radianceHall86==handle)return;
   var gate=GameObject.Find("Radiance Statue Gate/Cage");
   if(!gate)return;
   var f=FSMUtility.LocateFSM(gate,"Unlock");
   if(!f||f.ActiveStateName!="Can Open"&&f.ActiveStateName!="Opened")return;
   // Only in the isolated practice hall. Use the gate's own already-seen
   // state so the high jump cannot miss the ground-level trigger.
   if(f.ActiveStateName=="Can Open")f.SetState("Opened");
   radianceHall86=handle;
 }
 void Update70(){
   if(hero==null||!ready||hero.cState==null)return;
   var p=PlayerData.instance;
   var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
   if(hall70&&scene.name==Hall70){OpenRadiance86(scene.handle);if(Input.GetKeyDown(KeyCode.F11))ToggleStatue70();}
   int current=scene.handle;
   if(seatScene70!=current){seatScene70=current;seatDone70=benchPose70=false;deathAt70=-100;}
   SaveChanges103(p);
   bool seated=p.atBench&&hero.transform.position.y> -100&&!hero.cState.dead&&!hero.cState.hazardDeath&&hero.gameObject.activeInHierarchy;
   if(!seated){
     if(benchPose70)arriving70=false;
     benchPose70=seatDone70=false;return;
   }
   if(!benchPose70){
    hop71=!arriving70&&!revive71&&!GameManager.instance.RespawningHero;revive71=false;
    packedCharms83=CharmMask83(p);seatTime71=0;benchPose70=true;seatStart70=Time.unscaledTime;ClearWorld();ResetMotor();
    if(enabledOri)Refill70(p);
   }
   seatTime71+=Time.deltaTime;
   // Equipping a charm can follow the initial automatic bench save. Commit
   // at the same bench after the native menu has finished changing notches.
   if(seatDone70&&journey70&&loaded70&&!protected70&&!GameManager.instance.isPaused&&
      AtSeat70(p)&&(gearDirty84||CharmMask83(p)!=packedCharms83)&&Time.unscaledTime-seatSaved70>.7f&&
      (GameManager.instance.inventoryFSM==null||GameManager.instance.inventoryFSM.ActiveStateName=="Closed")){
     if(!Write70(GameManager.instance))seatSaved70=Time.unscaledTime;
   }
   if(!seatDone70&&Time.unscaledTime-seatStart70>.25f&&AtSeat70(p)){
    seatDone70=true;if(enabledOri)Refill70(p);
    if(journey70&&loaded70){
      if(protected70)Tip("备用长椅 · 只读，原文件已保留");
      else if(!arriving70&&seatSaved70<seatStart70-.25f)Write70(GameManager.instance);
    }
   }
 }
 IEnumerator Hazard70(On.HeroController.orig_DieFromHazard orig,HeroController h,HazardType kind,float angle){
   if(!enabledOri||h!=hero||!ready){yield return orig(h,kind,angle);yield break;}
   // Only the SPIKES and ACID switch cases spawn a separate Knight graphic.
   // The original routine still owns invulnerability, damage and the safe marker.
   deathAt70=Time.time;
   if((kind==HazardType.SPIKES||kind==HazardType.ACID&&!PlayerData.instance.hasAcidArmour)&&!h.cState.hazardDeath){
     BeginSpike85(h,angle);
     int previous=requestingShake;
     try{nextShake=0;ActionShake(2);}finally{requestingShake=previous;}
   }
   var e=orig(h,kind==HazardType.SPIKES||kind==HazardType.ACID?HazardType.NON_HAZARD:kind,angle);
   while(e.MoveNext())yield return e.Current;
 }
 GameObject noShade70;
 IEnumerator Die70(On.HeroController.orig_Die orig,HeroController h){
   var gm=GameManager.instance;var zone=gm.GetCurrentMapZone();
   if(!ready||!enabledOri||h!=hero||PlayerData.instance.permadeathMode!=0||
      zone=="DREAM_WORLD"||zone=="GODS_GLORY"||BossSceneController.IsBossScene){
     yield return orig(h);yield break;
   }
   // Run HK's normal OnDeath, controls, camera and respawn coroutine. The
   // separate Knight death FSM would remove Geo and leave a Shade.
   if(noShade70==null){noShade70=new GameObject("Ori | death signal");noShade70.transform.SetParent(transform,false);}
   var signal=h.heroDeathPrefab;
   var it=orig(h);deathAt70=Time.time;
   bool more;
   noShade70.SetActive(false);
   try{h.heroDeathPrefab=noShade70;more=it.MoveNext();}
   finally{h.heroDeathPrefab=signal;noShade70.SetActive(false);}
   if(more){deathPivot103=Center;revive71=PlayerData.instance.respawnType==1;returnSeat70=journey70;arriving70=revive71;yield return it.Current;}
   while(more&&it.MoveNext())yield return it.Current;
 }
 Vector2 deathPivot103;
 // WotW sharedassets2 / seinGenericDeathEffect / characterGlow / 18579.
 static readonly AnimationCurve DeathAlpha103=new AnimationCurve(
   new Keyframe(0,1,.16627936f,.16627936f),new Keyframe(.29807913f,1,-.84280968f,-.84280968f),
   new Keyframe(.45807916f,0,-9.34857655f,-9.34857655f));
 internal Color DeathInk103(Color color){
   if(hero==null||hero.cState==null||!hero.cState.dead)return color;
   float t=Time.time-deathAt70;
   if(t<0||t>=1.25f)return color;
   var result=Color.Lerp(color,new Color(1.62f,1.83f,2f,1),Mathf.Clamp01(t*10));
   result.a=color.a*Mathf.Clamp01(DeathAlpha103.Evaluate(t));
   return result;
 }
 bool Recovery70(HeroController h){
   var s=h.cState;
   return s.hazardRespawning||((s.dead||s.hazardDeath)&&Time.time-deathAt70<(s.dead?1.25f:.46f));
 }
 bool Pose70(HeroController h,ref string key,ref float clock,ref bool loop){
   if(Recovery70(h)){
     if(h.cState.hazardRespawning){key="Crouch";loop=true;clock=-1;}
     else{key="HitToFallBackLong";clock=Mathf.Clamp(Time.time-deathAt70,0,rig.Duration(key));}
     return true;
   }
   if(HopPose96(ref key,ref clock,ref loop))return true;
   if(benchPose70){
     RestPose71(ref key,ref clock,ref loop);
     return true;
   }
   return false;
 }
}
}
