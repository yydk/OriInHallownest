using System;
using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 readonly Dictionary<int,Texture2D> gemTex=new Dictionary<int,Texture2D>();
 bool panelOpen{get{return paneActive84;}}
 bool prevP,pointerActive,priorVisibility,unfocused,upgradePage,prevLeft,prevRight,prevSwitch;
 CursorLockMode priorLock;
 int focusId=9,plusIndex,underMouse=-1,lastSetKey;
 float selectPulse,panelUntil;
 string panelMessage;
 static readonly Color pearl=new Color(.84f,.94f,1),ice=new Color(.32f,.77f,1),dimText=new Color(.51f,.65f,.82f);
 float PageSize{get{return Mathf.Min(Screen.height,DisplayWidth/1.67f);}}
 Vector2 At(float x,float y){return new Vector2(DisplayWidth*.5f+x*PageSize,Screen.height*.5f+(y-.5f)*PageSize);}
 // Eight worn sockets over a staggered collection, like Charms.
 const float rail87=-.275f;
 static readonly int[] rows87={0,7,14,21,27};
 int Row87(int j){return j<rows87[1]?0:j<rows87[2]?1:j<rows87[3]?2:3;}
 Vector2 Socket(int j){return At(rail87+(j-3.5f)*.111f,.288f);}
 Vector2 Grid(int j){
   int r=Row87(j),n=rows87[r+1]-rows87[r];
   return At(rail87+(j-rows87[r]-(n-1)*.5f)*.110f,.528f+r*.099f);
 }
 Vector2 UpgradeAt(int i){return At((i-2)*.254f,.41f);}
 Vector2 SetButton(int i){return At(-.35f+i*.075f,.405f);}
 Vector2 Pointer{
   get{
     return new Vector2(Input.mousePosition.x+(DisplayWidth-Screen.width)*.5f,Screen.height-Input.mousePosition.y);
   }
 }
 void RestorePointer(){
   if(!pointerActive||!PointerMode93&&!setup93&&!paneActive84&&!ShopOpen84)return;
   Cursor.lockState=priorLock;Cursor.visible=priorVisibility;pointerActive=false;
 }
 void UpdatePointer(){
   var gm=GameManager.instance;
   if(unfocused||!ready||!enabledOri||hero==null||gm==null||gm.isPaused||hero.cState==null||hero.cState.dead||
      hero.cState.transitioning||!hero.gameObject.activeInHierarchy||!paneActive84&&!ownsClock&&hero.controlReqlinquished){RestorePointer();return;}
   if(!pointerActive){
     priorVisibility=Cursor.visible;priorLock=Cursor.lockState;pointerActive=true;
   }
   if(Cursor.lockState!=CursorLockMode.None)Cursor.lockState=CursorLockMode.None;
   if(Cursor.visible)Cursor.visible=false;
 }
 void PointerHUD(){
   if(!return95&&(!pointerActive||!PointerMode93&&!setup93&&!paneActive84&&!ShopOpen84)||return95&&Cursor.visible)return;
   var pos=Pointer;
   if(pos.x<0||pos.y<0||pos.x>DisplayWidth||pos.y>Screen.height)return;
   float w=Mathf.Clamp(Dim*.033f,18,56);
   Mark(icons[17],pos+new Vector2(.29f,.32f)*w,w*1.70f,Alpha(ice,.33f));
   RectMark(gemTex[1116],pos.x-w*.04f,pos.y-w*.04f,w,w,Color.white);
 }
 void PanelTip(string msg){panelMessage=msg;panelUntil=Time.unscaledTime+1.45f;}
 void OpenPage(){
   if(skill!=Skill.None&&!castReleased)StopSkill();
   prevLeft=PadMode93?Input.GetMouseButton(0):Key(KeyCode.Mouse0);
   prevRight=PadMode93?Input.GetMouseButton(1):Key(KeyCode.Mouse1);
   prevSwitch=ShardTab131;lastSetKey=0;BeginNavigation87();
   panelUntil=0;underMouse=-1;selectPulse=Time.unscaledTime;
 }
 bool Near(Vector2 p,float d){return (Pointer-p).sqrMagnitude<d*d*PageSize*PageSize;}
 bool ShardTab131{get{return PadMode93?PadMenu131(InControl.InputControlType.Action3,false):Key(KeyCode.Tab);}}
 int ShardPreset131(){
   if(!PadMode93||upgradePage)return 0;
   if(PadMenu131(InControl.InputControlType.Action4,true))return 1;
   return PadMenu131(InControl.InputControlType.LeftStickButton,true)?-1:0;
 }
 void PanelControls(){
   bool l=Input.GetMouseButton(0),r=Input.GetMouseButton(1),tab=ShardTab131;
   bool left=l&&!prevLeft,right=r&&!prevRight,swap=tab&&!prevSwitch;
   prevLeft=l;prevRight=r;prevSwitch=tab;
   if(swap||left&&Near(At(.486f,upgradePage?.87f:.790f),.08f)){
     upgradePage=!upgradePage;underMouse=-1;selectPulse=Time.unscaledTime;confirm87=Action87;
     if(PadMode93)keyboard87=true;
     return;
   }
   if(Back131)return;
   int step=ShardPreset131();
   if(step!=0){
     if(BenchOnly88()){preset=(preset+step+3)%3;ActivateSet();navSlot87=-1;SaveBuild();PanelTip("已切换到配装 "+(preset+1));}return;
   }
   if(!upgradePage&&PadMenu131(InControl.InputControlType.RightStickButton,true)){ChangeLevel(focusId);return;}
   if(Navigate87(left,right))return;
   int key=Key(KeyCode.Alpha1)?1:Key(KeyCode.Alpha2)?2:Key(KeyCode.Alpha3)?3:0;
   int pick=key!=lastSetKey?key-1:-1;lastSetKey=key;
   int over=-1;
   if(upgradePage){
     for(int i=0;i<5;i++)if(Near(UpgradeAt(i),.102f)){
       plusIndex=i;over=upgradeSkills[i];
       if((left||right)&&journey70){PanelTip(GearTip91(over,i));}
       else if(left||right){Upgrade(over,!Upgraded(over));SaveBuild();selectPulse=Time.unscaledTime;}
       break;
     }
   }else{
     for(int i=0;i<3;i++)if(left&&Near(SetButton(i),.036f))pick=i;
     if(pick>=0&&pick!=preset){
       if(!BenchOnly88())return;
       preset=pick;ActivateSet();navSlot87=-1;SaveBuild();PanelTip("已切换到配装 "+(pick+1));return;
     }
     if(!LockCharms105)for(int j=0;j<Capacity81;j++)if(sockets[j]!=0&&Near(Socket(j),.05f)){over=sockets[j];navSlot87=j;}
     for(int j=0;j<shardOrder.Length;j++)if(Near(Grid(j),.048f)){over=shardOrder[j];navSlot87=-1;}
     if(over>0){
       focusId=over;
       if(left){ToggleGem(over);if(navSlot87>=0&&sockets[navSlot87]==0)navSlot87=-1;}else if(right)ChangeLevel(over);
     }
   }
   if(over>0&&over!=underMouse)selectPulse=Time.unscaledTime;
   underMouse=over;
 }
 void PageWords(float x,float y,string value,float size,Color color){
   Word(At(x,y),value,size*PageSize,color);
 }
 void LightLine(float x,float y,float width){
   float s=PageSize;Vector2 at=At(x,y);
   for(int i=0;i<3;i++){
     float h=(.028f-i*.009f)*s;
     RectMark(icons[17],at.x-width*s*.5f,at.y-h*.5f,width*s,h,i==2?pearl:ice);
   }
 }
 void IconGlow(Vector2 center,float w){
   float t=Time.unscaledTime;
   Mark(icons[17],center,w*1.91f,Alpha(ice,.74f));
   SpinGlow(4,center,w*1.24f,t*.94f,new Color(.26f,.67f,1,.95f));
   SpinGlow(2,center,w*1.47f,-t*.37f,new Color(.42f,.78f,1,.9f));
 }
 void Jewel(int id,Vector2 p,float w,bool focus,bool socket){
   bool worn=id!=0&&Has(id),vacant=id==0,locked=!Found81(id);
   if(focus){w*=1.14f+.05f*Mathf.Clamp01(1-(Time.unscaledTime-selectPulse)*6);IconGlow(p,w);}
   Mark(disk,p,w*.93f,new Color(.033f,.071f,.14f,.96f));
   if(vacant){
     Mark(gemTex[156],p,w*1.01f,Alpha(ice,.88f));SpinGlow(0,p,w*1.02f,0,Alpha(ice,.52f));return;
   }
   if(locked){
     Mark(gemTex[156],p,w,Alpha(ice,.56f));
     Mark(gemTex[772],p,w*.79f,Alpha(pearl,focus||socket?.96f:.65f));
     return;
   }
   Gem g=gems[id];
   var bright=worn&&!socket&&!focus?new Color(.28f,.53f,.82f,.72f):Color.white;
   int levels=g.values.Length;
   int ring=shardFrames[levels-1][rank[id]+1];
   Mark(icons[17],p,w*1.6f,Alpha(sky,focus?.49f:socket?.34f:worn?.08f:.19f));
   Mark(gemTex[ring],p,w,bright);
   if(!worn||socket||focus)SpinGlow(0,p,w*1.03f,.12f,Alpha(pearl,socket?.85f:.69f));
   Mark(gemTex[g.tex],p,w*.87f,bright);
 }
 void GemPage(){
   float s=PageSize;int count=0;
   for(int i=0;i<8;i++){
     if(LockCharms105||i>=Capacity81){Mark(gemTex[156],Socket(i),s*.077f,Alpha(dimText,.4f));Word(Socket(i),"锁",.017f*s,dimText);continue;}
     if(sockets[i]!=0)count++;
     Jewel(sockets[i],Socket(i),s*.095f,i==navSlot87,true);
   }
   PageWords(-.597f,.399f,LockCharms105?"碎片已封印":"已装备   "+count+" / "+Capacity81,.024f,pearl);
   PageWords(-.437f,.401f,"配装",.022f,dimText);
   for(int i=0;i<3;i++){
     var at=SetButton(i);bool active=i==preset;
     Mark(gemTex[active?1425:156],at,s*.055f,active?Color.white:dimText);
     Word(at,(i+1).ToString(),s*.021f,active?Color.white:dimText);
   }
   PageWords(.014f,.401f,journey70&&!LockLife105&&!LockEnergy105?"基础生命 "+(StartLife93+lifeParts83)+"/"+LimitLife105+"   基础能量 "+(StartEnergy93+energyParts83)+"/"+LimitEnergy105:"生命 "+Life.ToString("0.#")+" / "+MaxLife+"    能量 "+energy.ToString("0.#")+" / "+pool,.018f,dimText);
   for(int j=0;j<shardOrder.Length;j++){
      int gem=shardOrder[j];Jewel(gem,Grid(j),s*.083f,navSlot87<0&&gem==focusId,false);
   }
   float x=.486f;
   int id=focusId;var g=gems[id];
   Jewel(id,At(x,.35f),s*.164f,false,true);
   if(!Found81(id)){PageWords(x,.493f,"未获得",.036f,pearl);PageWords(x,.59f,ShardClue93(id),.020f,ice);return;}
   PageWords(x,.493f,g.name,.037f,Color.white);
   PageWords(x,.551f,(Has(id)?"已装备":"未装备")+(g.values.Length>1?"     "+(rank[id]+1)+" / "+g.values.Length:""),.022f,ice);
   var lines=GemText(id).Split('\n');
   float lineStart=.648f-(lines.Length-1)*.019f;
   for(int k=0;k<lines.Length;k++)PageWords(x,lineStart+.038f*k,lines[k],Mathf.Min(.024f,.477f/Mathf.Max(lines[k].Length,1)),pearl);
 }
 void UpgradesPage(){
   float s=PageSize;
   for(int i=0;i<5;i++){
     int id=upgradeSkills[i];Vector2 p=UpgradeAt(i);bool yes=Upgraded(id);
     float d=s*(i==plusIndex?.184f:.157f);
     if(i==plusIndex)IconGlow(p,d);
     if(!CanUse81(id)){Mark(gemTex[156],p,d,dimText);Mark(gemTex[772],p,d*.72f,pearl);continue;}
     Mark(disk,p,d*.91f,navy);Mark(gemTex[yes?1227:50],p,d,Color.white);
     Mark(icons[id],p,d*.73f,Color.white);
     Word(p-Vector2.up*s*.156f,skillNames[id],s*.025f,pearl);
     Word(p+Vector2.up*s*.147f,yes?"Ⅱ":"Ⅰ",s*.029f,yes?sky:dimText);
   }
   int picked=upgradeSkills[plusIndex];bool upgraded=Upgraded(picked);
   LightLine(0,.643f,.53f);
   if(!CanUse81(picked)){PageWords(0,.705f,"未解锁",.037f,pearl);PageWords(0,.787f,trail81[picked],.024f,ice);return;}
   PageWords(0,.705f,upgraded?upgradeNames[plusIndex]:skillNames[picked]+" Ⅰ",.038f,Color.white);
   PageWords(0,.787f,journey70&&!upgraded?Next91(plusIndex):upgraded?(picked==1&&Plunge83?"下砸穿过敌人直至落地，产生冲击波并短暂无敌。":plusInfo[plusIndex]):normalInfo[plusIndex],.024f,pearl);
 }
 void PageHUD(){
   if(upgradePage)UpgradesPage();else GemPage();
   PageWords(.486f,upgradePage?.87f:.790f,(upgradePage?"精灵碎片   ":"技能升级   ")+(PadMode93?"X":Label93(16)),.023f,ice);
   string tip=PadMode93?(upgradePage?(journey70?"A 查看强化来源    X 返回碎片    B 关闭":"A 切换强化    X 返回碎片    B 关闭"):"A 装卸    Y 下一套    按左杆 上一套    按右杆 等级    B 关闭"):
     !PointerMode93?(upgradePage?"用方向键查看强化来源":Label93(4)+" 装备或卸下     1 – 3 切换配装") :upgradePage?(journey70?"指向技能查看强化来源":"左键切换强化等级"):journey70&&!palace84?"左键装备或卸下      1 – 3 切换配装      萨鲁巴商店升级":"左键装备或卸下      右键切换等级      1 – 3 切换配装";
   if(!upgradePage&&!PlayerData.instance.atBench)tip="坐在长椅上才能更换精灵碎片和配装";
   PageWords(0,.943f,panelUntil>Time.unscaledTime?panelMessage:tip,.0205f,pearl);
 }

}
}
