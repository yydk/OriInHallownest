using System;
using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Modding;

namespace OriHall {
public static class PublicRuntime {
 public static string Folder {get;private set;}
 static string game;
 internal static string RuntimeVersion(){return game;}
 public static void Install(string folder,string version){
  Folder=folder;game=version;
  var go=new GameObject("Ori | Hallownest");
  UnityEngine.Object.DontDestroyOnLoad(go);
  var host=go.AddComponent<Bridge>();
  host.Install();
 }
}
public partial class Bridge:MonoBehaviour {
 public static bool Practice;
 public static void Note(string s){
   Debug.Log("[Ori] "+s);
 }
 partial void InstallPlayer();
 partial void TestStart();
 partial void TestTick();
 public void Install(){

  Practice=Array.IndexOf(Environment.GetCommandLineArgs(),"-ori-practice")>=0||Flag70("-ori-journey")||Flag70("-ori-colosseum")||Flag70("-ori-hall");
  TestStart();
  StartAudio155();
  portable102=true;
  Practice|=portable102;
  ReadControls93();InstallAim94();InstallCores95();
  Install70();
  if(Practice){
   On.GameManager.ReadyForRespawn += EnterTown;
   if(portable102)InstallProfiles102();else StartCoroutine(PracticeStart());
  }
  InstallPlayer();
  Note("loaded practice="+Practice+" portable="+portable102);
 }
 bool first;
 IEnumerator PracticeStart(){
  while(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="Menu_Title")yield return null;
  yield return new WaitForSecondsRealtime(1.8f);
  var gm=GameManager.instance;
  gm.profileID=0;
  if(BeginJourney70(gm))yield break;
  if(!journey70){
    var p=gm.playerData;
    p.hasDash=p.hasShadowDash=p.canShadowDash=p.hasDreamNail=true;
    PracticeCharms83(p);
  }
  gm.playerData.SetBool("openingCreditsPlayed",true);
  gm.playerData.SetBool("visitedDirtmouth",true);
  first=true;
  Note("practice start");
  gm.ContinueGame();
 }
 void EnterTown(On.GameManager.orig_ReadyForRespawn orig,GameManager gm,bool isFirst) {
   if(isFirst&&stationReturn90){
    stationReturn90=false;
    gm.BeginSceneTransition(new GameManager.SceneLoadInfo{SceneName="Fungus3_02",Visualization=GameManager.SceneLoadVisualizations.ContinueFromSave,EntryGateName="right2",IsFirstLevelForPlayer=true,AlwaysUnloadUnusedAssets=true,WaitForSceneTransitionCameraFade=false,PreventCameraFadeOut=true});
    return;
  }
  if(isFirst&&greenpathReturn89){
     greenpathReturn89=false;
     gm.BeginSceneTransition(new GameManager.SceneLoadInfo{SceneName="Fungus1_32",Visualization=GameManager.SceneLoadVisualizations.ContinueFromSave,EntryGateName="top1",IsFirstLevelForPlayer=true,AlwaysUnloadUnusedAssets=true,WaitForSceneTransitionCameraFade=false,PreventCameraFadeOut=true});
     return;
   }
   if(!first||!isFirst){if(!isFirst)RestoreSeat70(gm);orig(gm,isFirst);return;}
   first=false;
  if(OpenArena70(gm))return;
   Note("Town entry");
   gm.playerData.SetBool("openingCreditsPlayed",true);gm.playerData.SetBool("visitedDirtmouth",true);gm.playerData.SetBool("disablePause",false);
   gm.playerData.respawnScene="Town";gm.playerData.respawnMarkerName="RestBench";gm.playerData.respawnType=1;
   gm.BeginSceneTransition(new GameManager.SceneLoadInfo{SceneName="Town",EntryGateName="left1",IsFirstLevelForPlayer=true,AlwaysUnloadUnusedAssets=true,WaitForSceneTransitionCameraFade=false,PreventCameraFadeOut=true});
 }
 void Update(){ TestTick();PumpAudio155();try{if(SettingsTick93())return;BenchTick96();PaneTick84();GrowthTick81();TickCore95();KitUpdate();Update70();CharmsTick83();UpdateZote89();}catch(Exception ex){KitFault(ex);} }
}
}
