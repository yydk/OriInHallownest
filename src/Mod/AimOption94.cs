using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using Modding.Menu;
using Modding.Menu.Config;

namespace OriHall {
public partial class Bridge {
 // Persist the preference independently of the active journey and input profile.
 bool assist94=true;
 MenuOptionHorizontal row94;
 Font menuFont94;
 string AimFile94{get{
   return Path.Combine(PublicRuntime.Folder,"aim94.cfg");
 }}
 bool ReadAim94(){
   try{return !File.Exists(AimFile94)||File.ReadAllText(AimFile94).Trim()!="0";}
   catch(Exception ex){Note("aim94 read "+ex.Message);return true;}
 }
 void ApplyAim94(bool active){
   assist94=active;
   // A paused draw can still have a previous target, including after a room change.
   lock93=null;angular93=0;memoryTime93=-10;
   if(skill==Skill.Spike)spikePoint93=Center+aim*Wisp.SpikeRange*Unit;
   if(skill==Skill.Arc||skill==Skill.Burst||skill==Skill.Spike)free93=aim;
   try{
     var file=AimFile94;string tmp=file+".tmp";
     File.WriteAllText(tmp,active?"1":"0");
     if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);
   }catch(Exception ex){Note("aim94 save "+ex.Message);Tip("辅助瞄准设置仅在本次游戏中有效");}
 }
 void InstallAim94(){
   assist94=ReadAim94();
   UIManager.EditMenus+=AddOption94;
   On.InControl.HollowKnightInputModule.Process+=Process95;
 }
 void AddOption94(){
   try{
     var ui=UIManager.instance;
     if(!ui||!ui.optionsMenuScreen)return;
     var page=ui.optionsMenuScreen;
     var list=page.GetComponent<MenuButtonList>();
     if(!list||!page.content||page.content.transform.Find("OriAimWrapper94"))return;
     var style=HorizontalOptionStyle.VanillaStyle;
     style.Size=new RelVector2(new Vector2(418,60));
     style.LabelTextSize=style.ValueTextSize=45;
     var area=new ContentArea(page.content.gameObject,new SingleContentLayout(new Vector2(.5f,.5f)));
     area.AddWrappedItem("OriAimWrapper94",delegate(ContentArea content){
       content.AddHorizontalOption("OriAim94",new HorizontalOptionConfig{
         Label="辅助瞄准",Options=new[]{"关闭","开启"},Style=style,
         ApplySetting=delegate(MenuSetting s,int value){ApplyAim94(value==1);},
         RefreshSetting=delegate(MenuSetting s,bool apply){s.optionList.SetOptionTo(assist94?1:0);},
         CancelAction=delegate(MenuSelectable s){ui.UILeaveOptionsMenu();}
       },out row94);
     });
     // Use a Chinese font even when the Modding API uses Trajan for Mods.
     var font=MenuResources.NotoSerifCJKSCRegular;
     if(!font){
       if(!menuFont94)menuFont94=Font.CreateDynamicFontFromOSFont(new[]{"SimSun","Microsoft YaHei UI","SimHei"},45);
       font=menuFont94;
     }
     foreach(var t in row94.GetComponentsInChildren<Text>(true)){
       if(font)t.font=font;
       t.rectTransform.anchoredPosition=new Vector2(0,10);
     }
     if(Practice){
       var keys=new ContentArea(page.content.gameObject,new SingleContentLayout(new Vector2(.5f,.5f)));
       keys.AddWrappedItem("OriControlsWrapper98",delegate(ContentArea content){
         content.AddMenuButton("OriControls98",new MenuButtonConfig{
           Label="奥日操作设置",Style=MenuButtonStyle.VanillaStyle,Proceed=false,
           SubmitAction=OpenControls98,CancelAction=delegate(MenuSelectable s){ui.UILeaveOptionsMenu();}
         },out controlsButton98);
       });
       foreach(var t in controlsButton98.GetComponentsInChildren<Text>(true))if(font)t.font=font;
       // Keep the visual order identical to MenuButtonList navigation. The
       // footer lives outside the list, so reserve a row of clearance for it.
       var wrapper=controlsButton98.transform.parent;
       wrapper.SetSiblingIndex(row94.transform.parent.GetSiblingIndex());
       var column=page.content.GetComponent<VerticalLayoutGroup>();
       if(column)column.spacing-=9f;
       var grid=page.content.GetComponent<GridLayoutGroup>();
       if(grid)grid.spacing-=new Vector2(0,9);
       var keysNav=controlsButton98.navigation;keysNav.mode=Navigation.Mode.Explicit;controlsButton98.navigation=keysNav;
       list.AddSelectableEnd(controlsButton98,1);
     }
     var nav=row94.navigation;nav.mode=Navigation.Mode.Explicit;row94.navigation=nav;
     row94.menuSetting.RefreshValueFromGameSettings();
     list.AddSelectableEnd(row94,1);
     // An inactive menu cannot run SelectDelayed. Start builds the list when opened.
     if(list.isActiveAndEnabled)list.RecalculateNavigation();
     Note("aim94 options ready "+assist94);
   }catch(Exception e){Note("aim94 options error "+e);}
 }
 void ReleaseAim94(){
   UIManager.EditMenus-=AddOption94;
   On.InControl.HollowKnightInputModule.Process-=Process95;
   if(return95)Back95();
   if(menuFont94)Destroy(menuFont94);
 }
}
}
