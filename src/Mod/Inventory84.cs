using UnityEngine;
using PM84=HutongGames.PlayMaker;
using A84=HutongGames.PlayMaker.Actions;
using H84=On.HutongGames.PlayMaker.Actions;
namespace OriHall {
public partial class Bridge {
 // Inventory Control in 1.5.78 has four numeric slots and three matching
 // loops (destination and both neighbouring headings). Extra pages use
 // the same transitions, heading logic and fades as the item pane.
 GameObject shardPane84,colorPane99;
 SpriteRenderer colorFade99;
 Transform colorCursor99;
 int paneIndex99;
 bool paneActive84,paneSelector84,paneFromClosed84;
 bool IsBook84(PM84.FsmStateAction a){
   return enabledOri&&Practice&&a.Fsm!=null&&a.Fsm.Name=="Inventory Control"&&
     GameManager.instance!=null&&a.Fsm.FsmComponent==GameManager.instance.inventoryFSM;
 }
 void InitPane84(){
   H84.IntSwitch.OnEnter+=PageSwitch84;
   H84.SetGameObject.OnEnter+=PageTarget84;
   H84.SetIntValue.OnEnter+=PageNumber84;
   Camera.onPostRender+=RenderPane84;
   Camera.onPostRender+=ShowBundle84;Camera.onPostRender+=FallbackGift84;
   On.ShopItemStats.OnEnable+=Bundle84;
 }
 void ReleasePane84(){
   H84.IntSwitch.OnEnter-=PageSwitch84;
   H84.SetGameObject.OnEnter-=PageTarget84;
   H84.SetIntValue.OnEnter-=PageNumber84;
   Camera.onPostRender-=RenderPane84;
   Camera.onPostRender-=ShowBundle84;Camera.onPostRender-=FallbackGift84;
   On.ShopItemStats.OnEnable-=Bundle84;
   if(shardPane84!=null)Destroy(shardPane84);
   if(colorPane99!=null)Destroy(colorPane99);
 }
 GameObject CreatePage99(string name,GameObject shared,PlayMakerFSM book,out SpriteRenderer rule,out Transform cursor){
   var pane=new GameObject(name);
   pane.layer=shared.layer;pane.transform.SetParent(shared.transform.parent,false);
   pane.transform.localPosition=shared.transform.localPosition;pane.SetActive(false);
   var fade=pane.AddComponent<FadeGroup>();
   MakeTrim87(fade,book,out rule,out cursor);
   fade.texts=new TMProOld.TextMeshPro[0];fade.animators=new InvAnimateUpAndDown[0];
   return pane;
 }
 void PageSwitch84(H84.IntSwitch.orig_OnEnter orig,A84.IntSwitch a){
   if(!IsBook84(a)){orig(a);return;}
   string state=a.State.Name;
   if(state!="Check Current Pane"&&state!="Loop Through"&&state!="Check L Pane"&&state!="Check R Pane"){orig(a);return;}
   if(shardPane84==null){
     var shared=a.Fsm.FsmComponent.FsmVariables.GetFsmGameObject("Inventory Pane").Value;
     if(shared==null){orig(a);return;}
     shardPane84=CreatePage99("Ori Shards",shared,a.Fsm.FsmComponent,out divider87,out selector87);
     colorPane99=CreatePage99("Ori Colors",shared,a.Fsm.FsmComponent,out colorFade99,out colorCursor99);
     colorFade99.forceRenderingOff=true;
     if(!markerFailed83)LoadFace85();
     selected96=Mathf.Clamp(progress81.color,0,hues84.Length-1);
   }
   if(a.intVariable.Value==-1)a.intVariable.Value=5;
   else if(a.intVariable.Value>=6)a.intVariable.Value=0;
   paneIndex99=a.intVariable.Value;
   paneSelector84=paneIndex99==4||paneIndex99==5;
   paneFromClosed84=paneSelector84&&state=="Check Current Pane";
   if(!paneSelector84){orig(a);return;}
   a.Fsm.Event("INV");a.Finish();
 }
 void PageTarget84(H84.SetGameObject.orig_OnEnter orig,A84.SetGameObject a){
   if(paneSelector84&&shardPane84!=null&&IsBook84(a)&&(a.State.Name=="Next Inv"||a.State.Name=="Open inv")&&a.variable.Name=="Current Pane"&&a.gameObject.Value!=null&&a.gameObject.Value.name=="Inv"){
     a.variable.Value=paneIndex99==5?colorPane99:shardPane84;a.Finish();return;
   }
   orig(a);
 }
 void PageNumber84(H84.SetIntValue.orig_OnEnter orig,A84.SetIntValue a){
   if(paneFromClosed84&&IsBook84(a)&&a.State.Name=="Open inv"){
     a.intVariable.Value=paneIndex99;a.Finish();return;
   }
   orig(a);
 }
 PlayMakerFSM NativeBook84{get{return GameManager.instance!=null?GameManager.instance.inventoryFSM:null;}}
 void PaneTick84(){
   if(!Practice||!kitReady||!ready)return;
   var f=NativeBook84;
   bool p=Key(KeyCode.P),tap=p&&!prevP;prevP=p;
   var current=enabledOri&&f!=null&&f.ActiveStateName=="Opened"?f.FsmVariables.GetFsmGameObject("Current Pane").Value:null;
   bool colors=current&&current==colorPane99;
   bool active=colors||(current&&current==shardPane84);
   if(enabledOri&&!journey70&&tap&&f&&hero&&!Aiming&&!wheel&&!GameManager.instance.isPaused){
     if(active){f.SendEvent("CLOSE");paneActive84=false;return;}
     if(f.ActiveStateName=="Closed"&&hero.CanOpenInventory()){
       PlayerData.instance.currentInvPane=4;f.SendEvent("BUTTON PRESSED");return;
     }
   }
   if(!active){paneActive84=palette96=false;return;}
   if(!paneActive84||palette96!=colors){
     paneActive84=true;palette96=colors;upgradePage=false;
     Note("pane115 open "+(colors?"colors":"shards")+" clock="+(pageClock115!=null)+" scale="+Time.timeScale);
     if(colors)OpenColors99();else OpenPage();
     return;
   }
   if(PauseOverBook115())return;
   if(colors){ColorKeys99(f);return;}
   if(Input.GetMouseButton(0)&&!prevLeft){
     for(int i=-1;i<=1;i+=2)if(Near(At(i*.798f,.48f),.068f)||Near(At(i*.797f,.094f),.056f)){
       prevLeft=true;f.SendEvent(i<0?"MOVE PANE L":"MOVE PANE R");return;
     }
   }
   PanelControls();PositionTrim87();
 }
 static bool PauseOverBook115(){
   var menu=UIManager.instance;
   return menu&&(menu.uiState==GlobalEnums.UIState.PAUSED||menu.uiState==GlobalEnums.UIState.OPTIONS);
 }
 void RenderPane84(Camera cam){
   if(!enabledOri||!kitReady||cam==null||cam!=hudCamera||NativeBook84==null||PauseOverBook115())return;
   RenderPage99(shardPane84,divider87,false);RenderPage99(colorPane99,colorFade99,true);
 }
 void RenderPage99(GameObject pane,SpriteRenderer rule,bool colors){
   if(!pane||!pane.activeInHierarchy||!rule)return;
   // During transitions use the native fade. An open page must not depend
   // on a decorative rule being enabled, especially with a paused clock.
   bool settled=paneActive84&&palette96==colors&&NativeBook84.ActiveStateName=="Opened"&&
       NativeBook84.FsmVariables.GetFsmGameObject("Current Pane").Value==pane;
   float alpha=settled?1f:rule.enabled?rule.color.a:0f;
   if(alpha<=.001f)return;
   GL.PushMatrix();
   try{
     UIReady();GL.LoadPixelMatrix(0,DisplayWidth,Screen.height,0);
     var hud=GameCameras.instance.hudCamera;
     var d=hud.WorldToViewportPoint(pane.transform.position)-hud.WorldToViewportPoint(pane.transform.parent.position);
     d=Vector3.Scale(d,new Vector3(Screen.height*hud.aspect,Screen.height,0));
     GL.MultMatrix(Matrix4x4.Translate(new Vector3(d.x,-d.y,0)));
     bookAlpha87=alpha;
     if(colors)ColorHUD99();else PageHUD();
     if(paneActive84&&palette96==colors)PointerHUD();
   }finally{EndPaint();GL.PopMatrix();bookAlpha87=1;}
 }

}
}
