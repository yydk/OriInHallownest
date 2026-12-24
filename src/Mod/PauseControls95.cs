using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace OriHall {
public partial class Bridge {
 // Keep the pause menu as owner of time, selection and focus. F12 in the
 // field continues to use the independent freeze/resume path.
 CanvasGroup options95;
 float alpha95;
 bool return95,ray95,interact95;
 MenuButton controlsButton98;
 int opened95=-10,unblock95=-10;
 // A standalone Modding.Menu button has no native keyboard-screen event.
 // KeyboardOptionsButton and its pointer and submit handlers stay untouched.
 void OpenControls98(MenuButton btn){
   var gm=GameManager.instance;var ui=UIManager.instance;
   if(setup93||!btn||btn!=controlsButton98||!ui||!kitReady||!ready||!hero||!gm||!gm.isPaused||
      !ui.optionsMenuScreen||!ui.optionsMenuScreen.screenCanvasGroup||!btn.gameObject.activeInHierarchy)return;
   options95=ui.optionsMenuScreen.screenCanvasGroup;
   alpha95=options95.alpha;ray95=options95.blocksRaycasts;interact95=options95.interactable;
   return95=true;opened95=Time.frameCount;
   options95.alpha=0;options95.blocksRaycasts=options95.interactable=false;
   BeginSettings93();
 }
 void Process95(On.InControl.HollowKnightInputModule.orig_Process orig,InControl.HollowKnightInputModule module){
   if(!return95&&Time.frameCount>unblock95)orig(module);
 }
 void Back95(){
   return95=false;unblock95=Time.frameCount+2;
   if(options95){
     options95.alpha=alpha95;options95.interactable=interact95;options95.blocksRaycasts=ray95;
     if(EventSystem.current&&controlsButton98&&controlsButton98.gameObject.activeInHierarchy)EventSystem.current.SetSelectedGameObject(controlsButton98.gameObject);
   }
   options95=null;
 }
}
}
