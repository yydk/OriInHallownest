using System;
using System.IO;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using Modding.Menu;
using Slot102=UnityEngine.UI.SaveSlotButton;
using HookSlot102=On.UnityEngine.UI.SaveSlotButton;
using State102=UnityEngine.UI.SaveSlotButton.SaveFileStates;
namespace OriHall {
public partial class Bridge {
 bool portable102,resuming102,recovered102,starting102;
 int mode102,pending102,rules105,chosen105;
 bool Seeker105{get{return portable102&&mode102==4;}}
 bool MaxRoute105{get{return portable102&&(mode102==1||mode102==2||mode102==4);}}
 bool Knight105{get{return portable102&&rules105==2;}}
 // Slots through .14 use 1/2 for full and 3 for growth. Keep that field
 // stable. A missing rules field means the original Ori balance.
 bool ModeValid105(Journey70 j,bool preview){
   int m=j.difficulty102;
   return m>=1&&m<=4&&j.rules105>=0&&j.rules105<=2&&(m!=4||j.rules105!=0)&&
     j.kind==(m==3?"OriRoute1":"OriFull1")&&(preview||
     m==mode102&&Mathf.Max(1,j.rules105)==rules105);
 }
 readonly int[] cardRules105=new int[5];
 string root102;
 readonly int[] cards102=new int[5];
 static readonly string[] modes102={"","成长路线","全能力路线","寻神者"};
 static string RouteName105(int mode){return modes102[mode==3?1:mode==4?3:2];}
 static readonly FieldInfo stats102=typeof(Slot102).GetField("saveStats",BindingFlags.Instance|BindingFlags.NonPublic);
 string Path102(int n){
   if(n<1||n>4)throw new InvalidDataException("slot");
   return Path.Combine(root102,"Slot"+n);
 }
 void InstallProfiles102(){
   root102=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"OriSaves");
   home70=Path102(1);
   InstallBindings105();
   On.UIManager.UIGoToProfileMenu+=Back105;
   On.UIManager.UIReturnToProfileMenu+=Return105;
   HookSlot102.Prepare+=Prepare102;
   HookSlot102.OnEnable+=Enable116;
   HookSlot102.OnSubmit+=Submit102;
   HookSlot102.ClearSaveFile+=Clear102;
   On.StartGameEventTrigger.IsFulfilled+=AllModes102;
   On.UIManager.StartNewGame+=Start102;
   On.GameManager.HasSaveFile+=Exists102;
   UnityEngine.SceneManagement.SceneManager.activeSceneChanged+=Switch102;
   StartCoroutine(Title102());
 }
 void ReleaseProfiles102(){
   if(!portable102)return;
   ReleaseBindings105();
   On.UIManager.UIGoToProfileMenu-=Back105;
   On.UIManager.UIReturnToProfileMenu-=Return105;
   HookSlot102.Prepare-=Prepare102;
   HookSlot102.OnEnable-=Enable116;
   HookSlot102.OnSubmit-=Submit102;
   HookSlot102.ClearSaveFile-=Clear102;
   On.StartGameEventTrigger.IsFulfilled-=AllModes102;
   On.UIManager.StartNewGame-=Start102;
   On.GameManager.HasSaveFile-=Exists102;
   UnityEngine.SceneManagement.SceneManager.activeSceneChanged-=Switch102;
 }
 void Switch102(Scene prev,Scene nextScene){
   if(nextScene.name!="Menu_Title")return;
   changed103=-1;starting102=loaded70=arriving70=returnSeat70=false;pending102=mode102=rules105=chosen105=0;
   if(UIManager.instance)foreach(var s in Buttons102(UIManager.instance))if(s)s.ClearCache();
 }
 static Slot102[] Buttons102(UIManager m){return new[]{m.slotOne,m.slotTwo,m.slotThree,m.slotFour};}
 bool AllModes102(On.StartGameEventTrigger.orig_IsFulfilled orig,StartGameEventTrigger t){return true;}
 bool Occupied102(int n){
   string p=Path.Combine(Path102(n),"bench.json");return File.Exists(p)||File.Exists(p+".bak");
 }
 void Exists102(On.GameManager.orig_HasSaveFile orig,GameManager g,int slot,Action<bool> done){
   if(done!=null)done(slot>=1&&slot<=4&&Occupied102(slot));
 }
 Journey70 Peek102(int n){
   string file=Path.Combine(Path102(n),"bench.json");
   foreach(string p in new[]{file,file+".bak"})if(File.Exists(p)){
     try{
       var j=Read70(p,true);
       if(p!=file)Note("profile116 using backup for "+n);
       return j;
     }catch(Exception ex){Note("Unreadable slot "+n+" "+Path.GetFileName(p)+" "+ex.Message);}
   }
   return null;
 }
 // 12620 starts UIManager and caches native Empty states before API 78
 // finishes preloading. A cached native state is not proof of an empty Ori slot.
 readonly Slot102[] owners116=new Slot102[5];
 readonly State102[] states116=new State102[5];
 Journey70 ReadCard116(Slot102 slot,bool repaint){
   int n=1+(int)slot.saveSlot;
   if(n<1||n>4)return null;
   var before=slot.saveFileState;
   bool taken=Occupied102(n);
   var j=taken?Peek102(n):null;
   SaveStats stats=null;
   var state=taken?State102.Corrupted:State102.Empty;
   cards102[n]=cardRules105[n]=0;
   if(j!=null){
     var p=j.world.playerData;
     stats=new SaveStats(p.maxHealth,p.geo,p.mapZone,p.playTime,0,0,false,0,false);
     cards102[n]=j.difficulty102;cardRules105[n]=Mathf.Max(1,j.rules105);
     state=State102.LoadedStats;
   }
   stats102.SetValue(slot,stats);
   slot.saveFileState=states116[n]=state;owners116[n]=slot;
   if(repaint&&slot.isActiveAndEnabled&&slot.state!=Slot102.SlotState.CLEAR_PROMPT)
     slot.ShowRelevantModeForSaveFileState();
   Note("profile116 slot="+n+" "+before+" -> "+state+(j==null?"":" seat="+j.seat+" geo="+j.world.playerData.geo));
   return j;
 }
 bool Stale116(Slot102 slot){
   int n=1+(int)slot.saveSlot;
   return n>=1&&n<=4&&(owners116[n]!=slot||states116[n]!=slot.saveFileState||
       slot.saveFileState==State102.LoadedStats&&stats102.GetValue(slot)==null);
 }
 void Prime116(UIManager m){
   if(!m||!portable102||starting102)return;
   foreach(var b in Buttons102(m))if(b&&b.state!=Slot102.SlotState.CLEAR_PROMPT)
     ReadCard116(b,false);
 }
 void Enable116(HookSlot102.orig_OnEnable orig,Slot102 slot){
   // Populate saveStats before the native OnEnable presents it.
   if(portable102&&!starting102&&Stale116(slot))ReadCard116(slot,false);
   orig(slot);
 }
 void Prepare102(HookSlot102.orig_Prepare orig,Slot102 slot,GameManager gm,bool reload){
   if(!reload&&!Stale116(slot)&&slot.saveFileState!=State102.NotStarted)return;
   ReadCard116(slot,true);
 }
 void Submit102(HookSlot102.orig_OnSubmit orig,Slot102 slot,BaseEventData data){
   if(starting102||slot.state==Slot102.SlotState.CLEAR_PROMPT)return;
   int n=1+(int)slot.saveSlot;
   if(n<1||n>4)return;
   // Re-open the file on submit even if an earlier native callback changed
   // the button. Neither an unreadable primary nor a lone backup is vacant.
   var j=ReadCard116(slot,false);
   if(j!=null){
     rules105=Mathf.Max(1,j.rules105);Begin102(n,j.difficulty102,true);return;
   }
   if(slot.saveFileState!=State102.Empty||Occupied102(n)){
     if(slot.isActiveAndEnabled)slot.ShowRelevantModeForSaveFileState();
     return;
   }
   pending102=n;chosen105=0;UIManager.instance.UIGoToPlayModeMenu();Layer105(0);
 }
 void Start102(On.UIManager.orig_StartNewGame orig,UIManager menu,bool steel,bool gods){
   if(pending102<1||pending102>4||Occupied102(pending102))return;
   if(starting102||Time.frameCount==layerFrame105)return;
   if(chosen105==0){Layer105(gods?3:steel?2:1);return;}
   if(gods)return;
   rules105=steel?2:1;
   Begin102(pending102,chosen105==1?3:chosen105==3?4:1,false);
 }
 void Begin102(int n,int mode,bool resume){
   if(starting102||resume!=Occupied102(n))return;
   var gm=GameManager.instance;var ui=UIManager.instance;
   starting102=true;resuming102=resume;home70=Path102(n);mode102=mode;pending102=0;
   gm.profileID=0;journey70=true;route84=mode==3;
   growthReady81=protected70=recovered102=arriving70=loaded70=first=false;
   greenpathReturn89=stationReturn90=seatDone70=returnSeat70=gearDirty84=false;
   lastScene70=lastMarker70=null;seatSaved70=-1;
   changed103=-1;progress81=new GrowthSave81();shown81.Clear();waiting81.Clear();ResetLife99();PrepareLoadout105();
   slots[0]=Skill.Edge;slots[1]=Skill.Arc;slots[2]=Skill.Heal;
   enabledOri=true;unlimited=false;
   Note("Little Spirit start slot="+n+" mode="+mode+" growth="+Growth81+" continue="+resume);
   ui.ContinueGame();
   if(!resume)ui.StartCoroutine(ui.HideCurrentMenu());
   if(!BeginJourney70(gm)){starting102=false;chosen105=0;ui.UIGoToProfileMenu();}
 }
 void Clear102(HookSlot102.orig_ClearSaveFile orig,Slot102 slot){
   if(starting102||slot.state!=Slot102.SlotState.CLEAR_PROMPT)return;
   int n=1+(int)slot.saveSlot;
   try{
     string dir=Path102(n);
     if(Directory.Exists(dir)){
       if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)throw new IOException("linked slot");
       string archive=Path.Combine(root102,"Archived");
       Directory.CreateDirectory(archive);
       Directory.Move(dir,Path.Combine(archive,"Slot"+n+"-"+DateTime.UtcNow.ToString("yyyyMMddHHmmssfff")));
     }
     cards102[n]=cardRules105[n]=0;slot.ClearCache();slot.saveFileState=states116[n]=State102.Empty;owners116[n]=slot;
   }catch(Exception e){Note("Could not archive slot "+n+" "+e.Message);}
   slot.ShowRelevantModeForSaveFileState();
 }
 GameObject titleRoot106;
 readonly Text[] labels102=new Text[4],details102=new Text[4];
 static readonly string[] explain102={"","奥日将在旅途中逐渐解锁能力。","奥日在初始具有本体全部能力。","奥日具有本体全部能力和所有护符。"};
 static readonly string[] difficulty105={"","奥日难度","空洞骑士难度"};
 static readonly string[] explain105={"","奥日每次恢复3格血量，后期最高血量上限和能量上限\n为20格，拥有较大的攻击范围。",
   "奥日每次恢复1格血量，后期最高血量上限9格，\n能量上限为6格，拥有较小的攻击范围。\n大多数首领的本体不可被猛击，攻击时回复的能量较少。"};
 int layerFrame105=-1;
 Text caption105;
 readonly Text[] rulesText105=new Text[4];
 readonly Selectable[] starts105=new Selectable[4];
 readonly Vector2[] oldPos105=new Vector2[4];
 Selectable back105;
 bool InSecond105(UIManager m){return !starting102&&pending102>0&&chosen105>0&&m.playModeMenuScreen&&m.playModeMenuScreen.gameObject.activeInHierarchy;}
 void Back105(On.UIManager.orig_UIGoToProfileMenu orig,UIManager m){
   if(InSecond105(m)){Layer105(0);return;}
   Prime116(m);orig(m);
 }
 void Return105(On.UIManager.orig_UIReturnToProfileMenu orig,UIManager m){
   if(InSecond105(m)){Layer105(0);return;}orig(m);
 }
 void Layer105(int choice){
   layerFrame105=Time.frameCount;
   int last=chosen105;chosen105=choice;
   bool two=choice!=0;
   if(!starts105[3])return;
   starts105[3].gameObject.SetActive(!two);
   int n=two?2:3;
   for(int i=1;i<=3;i++){
     var b=starts105[i];var r=(RectTransform)b.transform;
     r.anchoredPosition=oldPos105[i]+Vector2.up*(two?(i==1?-42:-180):0);
     details102[i].gameObject.SetActive(!two);
     if(i<3)rulesText105[i].gameObject.SetActive(two);
     Navigation nav=b.navigation;nav.mode=Navigation.Mode.Explicit;
     nav.selectOnUp=i==1?back105:starts105[i-1];
     nav.selectOnDown=i>=n?back105:starts105[i+1];b.navigation=nav;
   }
   if(back105){
     var nav=back105.navigation;nav.mode=Navigation.Mode.Explicit;
     nav.selectOnUp=starts105[n];nav.selectOnDown=starts105[1];back105.navigation=nav;
   }
   Titles105();
   if(EventSystem.current)EventSystem.current.SetSelectedGameObject(starts105[two?1:Mathf.Clamp(last,1,3)].gameObject);
 }
 void Titles105(){
   bool two=chosen105>0;
   Caption102(caption105,two?modes102[chosen105]+" · 选择难度":"选择路线");
   for(int i=1;i<=(two?2:3);i++){
     Caption102(labels102[i],two?difficulty105[i]:modes102[i]);
     Caption102(two?rulesText105[i]:details102[i],two?explain105[i]:explain102[i]);
   }
 }
 static void Caption102(Text t,string text){
   if(!t)return;
   if(MenuResources.NotoSerifCJKSCRegular&&t.font!=MenuResources.NotoSerifCJKSCRegular)t.font=MenuResources.NotoSerifCJKSCRegular;
   if(t.text!=text)t.text=text;
 }
 IEnumerator Title102(){
   UIManager old=null;Slot102[] buttons=null;
   while(portable102){
     var ui=UIManager.instance;
     if(ui&&UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="Menu_Title"&&ui.mainMenuScreen&&ui.playModeMenuScreen){
       if(old!=ui||titleRoot106!=ui.mainMenuScreen.gameObject){
         old=ui;buttons=Buttons102(ui);Prime116(ui);BuildTitle102(ui);
       }
       if(ui.playModeMenuScreen.gameObject.activeInHierarchy){
         Titles105();
       }
       if(ui.saveProfileScreen&&ui.saveProfileScreen.gameObject.activeInHierarchy)foreach(var b in buttons){
         if(!b||starting102||b.state==Slot102.SlotState.CLEAR_PROMPT)continue;
         if(Stale116(b))ReadCard116(b,true);
         if(b.saveFileState!=State102.LoadedStats||!b.completionText)continue;
         var label=b.completionText;
         if(MenuResources.NotoSerifCJKSCRegular)label.font=MenuResources.NotoSerifCJKSCRegular;
         label.resizeTextForBestFit=true;label.resizeTextMinSize=15;
         int i=1+(int)b.saveSlot;
         if(cards102[i]!=0)label.text=RouteName105(cards102[i])+" · "+(cardRules105[i]==2?"空洞":"奥日");
       }
       yield return null;
     }else yield return new WaitForSecondsRealtime(.25f);
   }
 }
 void BuildTitle102(UIManager ui){
   titleRoot106=ui.mainMenuScreen.gameObject;
   foreach(var t in ui.playModeMenuScreen.GetComponentsInChildren<Text>(true))if(t.name=="Title")caption105=t;
   foreach(var b in ui.playModeMenuScreen.GetComponentsInChildren<Selectable>(true))if(b.name=="ApplyButton")back105=b;
   foreach(var a in ui.playModeMenuScreen.GetComponentsInChildren<StartGameEventTrigger>(true)){
     int k=a.bossRush?3:a.permaDeath?2:1;
     starts105[k]=a.GetComponent<Selectable>();oldPos105[k]=((RectTransform)a.transform).anchoredPosition;
     foreach(var t in a.GetComponentsInChildren<Text>(true)){
       if(t.name=="Text")labels102[k]=t;
       if(t.name=="DescriptionText"){
         if(k<3){
           var obj=new GameObject("Difficulty Description",typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
           obj.layer=t.gameObject.layer;obj.transform.SetParent(a.transform,false);
           Text desc=rulesText105[k]=obj.GetComponent<Text>();
           desc.raycastTarget=false;desc.color=Color.white;desc.alignment=TextAnchor.MiddleCenter;
           desc.fontSize=32;desc.lineSpacing=1.14f;
           desc.horizontalOverflow=HorizontalWrapMode.Overflow;desc.verticalOverflow=VerticalWrapMode.Overflow;
           desc.rectTransform.sizeDelta=new Vector2(1050,175);
           desc.rectTransform.anchoredPosition=new Vector2(155,k==1?-107:-113);
           obj.SetActive(false);
         }
         details102[k]=t;t.resizeTextForBestFit=true;t.resizeTextMinSize=24;t.resizeTextMaxSize=33;
       }
     }
   }
 }
}
}
