using System;
using UnityEngine;
using InControl;
using K=UnityEngine.KeyCode;
using Pad93=InControl.InputControlType;
namespace OriHall {
public partial class Bridge {
 // Keep the two retired spell slots on disk for old three-profile files.
 // The visible layout has eight rows per column; the last two bind map and pack.
 static int ControlIndex98(int n){return n<14?n:n+2;}
 int selected93,record93=-1;
 string hint93;
 bool waitNeutral93;
 Vector2 oldPointer93;
 // Use the same unscaled HUD as the radial wheel. Controller navigation is
 // always available, even if a profile has just exchanged two controls.
 void SelectProfile93(int n){
   profile93=(n+3)%3;record93=-1;Labels93();hint93=null;
 }
 void Assign93(int index,int binding){
   int[] set=Active93;
   int old=Array.IndexOf(set,binding);
   if(old>=0)set[old]=set[index];
   set[index]=binding;record93=-1;Labels93();
   hint93=old>=0&&old!=14&&old!=15&&old!=index?"已与「"+actionNames93[old]+"」交换按键":"已设置 "+actionNames93[index];
 }
 void StopSettings93(bool save){
   if(!setup93)return;
   setup93=false;record93=-1;muteThrough93=Time.frameCount+2;
   if(save){if(!SaveControls93())Tip("这次设置仅在本次游戏中有效");}
   else ReadControls93();
   Labels93();if(return95)Back95();else ResumeClock();jumpBuf=dashBuf=0;lastJump=lastDash=lastMouse=false;
 }
 void BeginSettings93(){
   setup93=true;record93=-1;selected93=0;hint93=null;oldPointer93=Pointer;
   step93=0;waitNeutral93=false;
   if(!return95)FreezeClock();jumpBuf=dashBuf=0;bashWaiting=false;
 }
 bool ButtonAt93(float x,float y,float w,float h){
   var pt=Pointer-At(x,y);
   return Mathf.Abs(pt.x)<PageSize*w*.5f&&Mathf.Abs(pt.y)<PageSize*h*.5f;
 }
 void Listen93(){
   if(PadMode93){
     var pad=Gamepad93();if(pad==null)return;
     int dir=Cardinal130(pad.LeftStickRight.Value-pad.LeftStickLeft.Value,
                          pad.LeftStickUp.Value-pad.LeftStickDown.Value,0);
     if(waitNeutral93){
       if(dir!=0)return;
       for(int i=4;i<pad93.Length;i++)if(PadButton93(pad93[i],false))return;
       waitNeutral93=false;return;
     }
     for(int i=4;i<pad93.Length;i++)if(PadButton93(pad93[i],true)){
       Assign93(record93,(int)pad93[i]);waitNeutral93=true;return;
     }
     if(dir!=0){
       Assign93(record93,(int)pad93[dir==-1?0:dir==1?1:dir==-2?2:3]);
       waitNeutral93=true;
     }
   }else if(Input.anyKeyDown){
     foreach(K k in rawKeys93)if(Bindable93(k)&&Input.GetKeyDown(k)){Assign93(record93,(int)k);return;}
     hint93="功能键留作系统操作，请换一个按键";
   }
 }
 bool SettingsTick93(){
   var gm=GameManager.instance;
   if(!kitReady||!ready||(!enabledOri&&!return95)||!hero||hero.cState==null||!gm||gm.isPaused!=return95||unfocused||
      hero.cState.transitioning||hero.cState.dead||hero.cState.hazardDeath||!hero.gameObject.activeInHierarchy){
     if(setup93)StopSettings93(true);return false;
   }
   bool open=Input.GetKeyDown(K.F12)||PadOpen93();
   if(!setup93){
   if(!open||!Usable(hero)||ownsClock||paneActive84||PlayerData.instance.atBench||skill!=Skill.None||spell133!=null||swing!=null||Time.timeScale<=0)return false;
     BeginSettings93();return true;
   }
   if(return95){
     if(!options95||!options95.gameObject.activeInHierarchy){StopSettings93(true);return true;}
     options95.alpha=0;
     if(Time.frameCount<=opened95+1)return true;
   }else Time.timeScale=0;
   if(open||Input.GetKeyDown(K.Escape)){
     if(record93>=0){record93=-1;hint93=null;return true;}
     StopSettings93(true);return true;
   }
   if(record93>=0){Listen93();return true;}
   int dir=PanelPad130(Panel130.Settings);
   if(dir!=0)oldPointer93=Pointer;
   if(dir==0)waitNeutral93=false;
   int move=PrevDir93(waitNeutral93?0:dir);
   // A mapped keyboard may also produce the original arrow key.
   bool left=move==-1||dir==0&&Input.GetKeyDown(K.LeftArrow);
   bool right=move==1||dir==0&&Input.GetKeyDown(K.RightArrow);
   bool up=move==-2||dir==0&&Input.GetKeyDown(K.UpArrow);
   bool down=move==2||dir==0&&Input.GetKeyDown(K.DownArrow);
   if(PadButton93(Pad93.Action2,true)){StopSettings93(true);return true;}
   if(PadButton93(Pad93.LeftBumper,true))SelectProfile93(profile93-1);
   if(Input.GetKeyDown(K.Tab)||PadButton93(Pad93.RightBumper,true))SelectProfile93(profile93+1);
   if(up||down)selected93=(selected93/8)*8+(selected93%8+(up?7:1))%8;
   if(left||right)selected93=(selected93+8)%16;
   bool click=Input.GetMouseButtonDown(0),choose=Input.GetKeyDown(K.Return)||PadButton93(Pad93.Action1,true);
   if(click){
     for(int j=0;j<3;j++)if(ButtonAt93((j-1)*.39f,.194f,.37f,.058f)){SelectProfile93(j);return true;}
     if(ButtonAt93(.45f,.864f,.27f,.056f)){StopSettings93(true);return true;}
   }
   if(click&&ButtonAt93(-.45f,.864f,.27f,.056f)||Input.GetKeyDown(K.Delete)||PadButton93(Pad93.Action4,true)){
     layouts93[profile93]=Defaults93(profile93);Labels93();hint93="已恢复当前方案的默认键位";return true;
   }
   if(click||(Pointer-oldPointer93).sqrMagnitude>1){
     oldPointer93=Pointer;
     for(int j=0;j<16;j++)if(ButtonAt93(j<8?-.3f:.3f,.282f+j%8*.061f,.56f,.051f)){
       selected93=j;if(click)choose=true;
     }
   }
   if(choose){record93=ControlIndex98(selected93);waitNeutral93=true;hint93=null;}
   return true;
 }
 void PanelButton93(float x,float y,float w,float h,string caption,bool lit){
   float s=PageSize;Vector2 p=At(x,y);
   Box(p.x-w*s*.5f,p.y-h*s*.5f,w*s,h*s,lit?new Color(.13f,.45f,.64f,.81f):new Color(.05f,.14f,.24f,.82f));
   if(lit)Box(p.x-w*s*.5f,p.y+h*s*.5f-2,w*s,2,ice);
   if(caption!=null)PageWords(x,y,caption,.024f,lit?Color.white:pearl);
 }
 void DrawSettings93(){
   float s=PageSize;
   Box(0,0,DisplayWidth,Screen.height,new Color(.003f,.012f,.043f,.93f));
   Mark(icons[17],At(0,.11f),s*1.9f,new Color(.08f,.31f,.54f,.38f));
   PageWords(0,.10f,"奥 日 操 作 设 置",.043f,Color.white);
   for(int j=0;j<3;j++)PanelButton93((j-1)*.39f,.194f,.37f,.058f,modes93[j],j==profile93);
   for(int j=0;j<16;j++){
     float x=j<8?-.3f:.3f,y=.282f+j%8*.061f;
     PanelButton93(x,y,.558f,.049f,null,j==selected93);
     string name=PadMode93&&ControlIndex98(j)==16?"快捷地图":actionNames93[ControlIndex98(j)];
     PageWords(x-.105f,y,name,.021f,j==selected93?Color.white:pearl);
     string cap=ControlIndex98(j)==record93?"等待输入":Label93(ControlIndex98(j));
     PageWords(x+.148f,y,cap,Mathf.Min(.022f,.205f/cap.Length),ControlIndex98(j)==record93?Color.yellow:ice);
   }
   PageWords(0,.788f,record93>=0?(hint93??(PadMode93?"按下手柄按键或推动左摇杆，按 View 取消":"按下键盘或鼠标按键，Esc 取消")):
     hint93??(PadMode93?(Gamepad93()==null?"尚未检测到手柄，连接后按任意手柄键":selected93==12?
       "按住 "+Label93(12)+" 蓄力梦钉，配合下 / 上建立或传送到梦之门":"左杆移动，右杆瞄准。背包用十字键四向选择，A 确认，B 返回"):
     PointerMode93?"移动鼠标瞄准，按住轮盘键选择技能":"配合方向键瞄准，按住轮盘键时用左右键逐项选择"),.022f,sky);
   PanelButton93(-.45f,.864f,.27f,.056f,"恢复默认",false);
   PageWords(0,.864f,"重复绑定会交换两个操作",.019f,dimText);
   PanelButton93(.45f,.864f,.27f,.056f,"保存并返回",true);
   PageWords(0,.941f,"Tab / LB、RB 切换方案     回车 / A 改键     Delete / Y 恢复     Esc / B / View 返回",.019f,pearl);
 }
}
}
