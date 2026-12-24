using UnityEngine;
using A100=HutongGames.PlayMaker.Actions;
using H100=On.HutongGames.PlayMaker.Actions;
namespace OriHall {
public partial class Bridge {
 // These are the save keys actually written in the three Get Msg states.
 // NA Dash is hasUpwardSlash. NA GSlash is hasDashSlash.
 static string Teacher100(PlayMakerFSM f){
   if(!f||f.FsmName!="Conversation Control")return null;
   switch(f.gameObject.scene.name){
     case "Room_nailmaster_03":return f.name=="NM Oro NPC"?"hasUpwardSlash":null;
     case "Room_nailmaster_02":return f.name=="NM Sheo NPC"?"hasDashSlash":null;
     case "Room_nailmaster":return f.name=="NM Mato NPC"?"hasCyclone":null;
   }
   return null;
 }
 PlayMakerFSM teacher100;
 string lesson100;
 int room100;
 void MasterWait100(H100.Wait.orig_OnEnter orig,A100.Wait a){
   if(enabledOri&&GiftMode81&&a.State!=null&&a.State.Name=="Cinematic End"&&Teacher100(a.Fsm.FsmComponent)!=null){
     a.Finish();return; // FINISHED -> Get Msg. Leave the original one-second fade intact.
   }
   orig(a);
 }
 bool HoldArt100(A100.SetPlayerDataBool a){
   if(!enabledOri||!GiftMode81||a.State==null||a.State.Name!="Get Msg"||a.value==null||!a.value.Value||a.boolName==null)return false;
   var f=a.Fsm.FsmComponent;
   var key=Teacher100(f);
   if(key==null||PlayerData.instance.GetBool(key))return false;
   if(a.boolName.Value!=key&&a.boolName.Value!="hasNailArt")return false;
   teacher100=f;lesson100=key;room100=f.gameObject.scene.handle;
   return true;
 }
 bool DeferLesson100(PlayMakerFSM owner,string state,string key,GameObject obj){
   if(state!="Get Msg"||owner!=teacher100||lesson100!=key)return false;
   // The film waits behind the blanker until its own message completes.
   // Resume just this NPC, then open our own card after its closing animation.
   obj.SetActive(false);Destroy(obj);
   StartCoroutine(ResumeGiftOwner81(owner,state));
   return true;
 }
 bool WaitLesson100(){
   if(!teacher100||!enabledOri||!GiftMode81||!hero||hero.cState==null||hero.cState.dead||
      room100!=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle){
     lesson100=null;teacher100=null;return false;
   }
   if(teacher100.ActiveStateName=="Idle"&&Usable(hero)&&!GameManager.instance.isPaused&&!ownsClock)
     StartExtraGift81(lesson100);
   return true;
 }
 static void Mastery103(PlayerData p){
   // The skipped UI Msg Get Item normally checks all three arts.
   // Sly still handles the basement, conversation and grant of charm 26.
   if(p==null||!p.hasCyclone||!p.hasDashSlash||!p.hasUpwardSlash)return;
   if(!p.hasNailArt)p.SetBool("hasNailArt",true);
   if(!p.hasAllNailArts)p.SetBool("hasAllNailArts",true);
 }
 void FinishLesson100(bool interrupted){
   if(lesson100==null||lesson100!=currentGift81)return;
   if(!interrupted&&teacher100&&room100==UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle){
     var gm=GameManager.instance;
     gm.SetPlayerDataBool(lesson100,true);
     gm.SetPlayerDataBool("hasNailArt",true);
     Mastery103(gm.playerData);
     Sync83(PlayerData.instance,false);
   }else shown81.Remove(lesson100);
   lesson100=null;teacher100=null;
 }
}
}
