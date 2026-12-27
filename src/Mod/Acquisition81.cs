using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMProOld;
using A81 = HutongGames.PlayMaker.Actions;
using Hook81 = On.HutongGames.PlayMaker.Actions;

namespace OriHall {
public partial class Bridge {
 sealed class Gift81 {
   public readonly string item,title,first,second;
   public readonly int icon;
   public Gift81(string item,int icon,string title,string first,string second){
     this.item=item;this.icon=icon;this.title=title;this.first=first;this.second=second;
   }
 }
 // Icon indices 0..12 refer to the original Ori wheel. Negative indices
 // select a Spirit Shard texture from the original shard atlas.
 static readonly Dictionary<string,Gift81> gifts81=new Dictionary<string,Gift81>{
   {"fireballLevel",new Gift81("Fireball",-26,"能量容器","奥日的能量上限增加一格。","继续收集容器碎片，可进一步增加能量。")},
   {"hasDash",new Gift81("Dash",12,"生命与能量","与大黄蜂的战斗让你更加强大。","生命和能量上限各增加一格。")},
   {"hasWalljump",new Gift81("Walljump",0,"攀爬与蹬墙","贴墙按上攀爬，按空格蹬墙。","获得精灵碎片「吸力」，装备后可自动吸附墙面。")},
   {"quakeLevel",new Gift81("Quake",1,"震荡猛击","在空中按住 S 和猛锤向下重砸。","砸中地面时，冲击波向两侧扩散。")},
   {"hasSuperDash",new Gift81("Super Dash",-26,"能量容器","奥日的能量上限增加一格。","借助金色光点和炮弹跳跃返回。")},
   {"hasDoubleJump",new Gift81("Double Jump",-2,"三段跳","装备后可以在空中再跳两次。","打开背包，翻至精灵碎片页。")},
   {"screamLevel",new Gift81("Scream",6,"充能烈焰","按住技能键为烈焰蓄力。","蓄满后引爆，灼烧更远的敌人。")},
   {"quakeLevel2",new Gift81("Quake 2",1,"重锤坠击","向下重砸可以穿过敌人，直至落地。","落地后短暂无敌。")},
   {"fireballLevel2",new Gift81("Fireball2",2,"贯穿箭","精灵之弓射出的箭可以穿过敌人。","每个目标都会受到伤害，地形仍可挡箭。")},
   {"screamLevel2",new Gift81("Scream 2",6,"烈焰强化","烈焰爆发的伤害大幅提高。","蓄满时的威力尤为强大。")},
   {"hasDashSlash",new Gift81("NA GSlash",3,"爆炸长矛","光矛命中时会爆炸。","爆炸会伤害目标周围的敌人。")},
   {"hasUpwardSlash",new Gift81("NA Dash",8,"哨兵加速","哨兵的攻击更加迅捷。","密集的飞弹会追击附近的敌人。")},
   {"hasCyclone",new Gift81("NA Cyclone",4,"回旋星驻留","掷出精灵之星后再按一次技能键。","星星会在原地旋转，连续攻击敌人。")}
 };
 readonly List<string> waiting81=new List<string>();
 readonly HashSet<string> shown81=new HashSet<string>();
 readonly Dictionary<TextMeshPro,string> missing81=new Dictionary<TextMeshPro,string>();
 GameObject template81,card81;
 PlayMakerFSM message81,giftOwner81;
 string currentGift81,giftOwnerState81,lastCardState81;
 float acquireClock81,waitClock81,searchAt81,stalled81;
 int roomGift81;
 bool ourLock81,openedGift81;
 Sprite giftIcon81;
 bool Acquiring81{get{return currentGift81!=null;}}
 bool GiftMode81{get{
   return journey70;
 }}
 void InstallAcquisition81(){
   SetupGifts84();
   Hook81.Wait.OnEnter+=MasterWait100;
   Hook81.SetFsmString.OnEnter+=ItemMessage81;
   Hook81.ListenForMenuActions.OnUpdate+=Choice90;
   Hook81.SetTextMeshProText.OnEnter+=Caption81;
 }
 // Attack normally means cancel in a native yes/no dialogue. Route only
 // the mouse edge, before the selection index can be replaced with "No".
 void Choice90(Hook81.ListenForMenuActions.orig_OnUpdate orig,A81.ListenForMenuActions a){
   var gm=GameManager.instance;
   if(enabledOri&&ready&&hero&&gm&&!gm.isPaused&&gm.inputHandler!=null&&Key(KeyCode.Mouse0)&&
      a.Fsm!=null&&a.Fsm.Name=="ui_list_button_listen"&&a.Owner&&a.Owner.name=="UI List"&&
      a.submitPressed!=null&&a.Owner.transform.parent&&
      (a.Owner.transform.parent.name=="Text YN"||a.Owner.transform.parent.name=="Confirm")){
     var actions=gm.inputHandler.inputActions;
     if(actions.attack.WasPressed||Down93(KeyCode.Mouse0)){
       a.Fsm.Event(a.eventTarget,a.submitPressed);return;
     }
   }
   orig(a);
 }
 void Acquire81(string key){
   if(!GiftMode81||!enabledOri||!gifts81.ContainsKey(key)||shown81.Contains(key)||waiting81.Contains(key))return;
   waiting81.Add(key);
 }
 bool AcquirePose81(ref string key,ref float clock,ref bool loop){
   if(cellPlaying93){key="GetItem";loop=false;clock=Mathf.Min(cellTime93,37.999f/60);return true;}
   if(!Acquiring81)return false;
   if(ritual90){
     loop=openedGift81&&ending90<0;
     key=ending90>=0?"GetAbilityBEnd":loop?"GetAbilityBLoop":"GetAbilityBStart";
     clock=acquireClock81-(ending90>=0?ending90:loop?Raise90:0);return true;
   }
   if(currentGift81=="screamLevel2"&&giftOwner81&&giftOwner81==altar101){key="Idle";loop=true;clock=-1;return true;}
   if(played88&&currentGift81=="fireballLevel"){key="OriSleepLoop";loop=true;clock=-1;return true;}
   key=openedGift81?"Idle":"GetAbility";loop=openedGift81;clock=openedGift81?-1:acquireClock81;
   return true;
 }
 // Every large pickup in this build sets Msg Control.Item immediately after
 // CreateUIMsgGetItem. Delay that exact instance before its first Start.
 void ItemMessage81(Hook81.SetFsmString.orig_OnEnter orig,A81.SetFsmString a){
   orig(a);
   if(!enabledOri||!GiftMode81||a.variableName==null||a.variableName.Value!="Item"||
      a.fsmName==null||a.fsmName.Value!="Msg Control"||a.setValue==null)return;
   string key=null;
   foreach(var p in gifts81)if(p.Value.item!=null&&p.Value.item==a.setValue.Value){key=p.Key;break;}
   if(key==null)return;
   var obj=a.Fsm.GetOwnerDefaultTarget(a.gameObject);
   if(obj==null||!obj.name.StartsWith("UI Msg Get Item"))return;
   var f=FSMUtility.LocateFSM(obj,"Msg Control");
   if(f==null)return;
   var owner=a.Fsm.FsmComponent;
   // Never suppress a native prompt if we cannot signal its exact caller.
   if(owner==null||a.State==null)return;
   if(DeferLesson100(owner,a.State.Name,key,obj))return;
   if(journey70&&key=="hasDoubleJump"){
     WingsReward105();
   }else if(journey70&&!Growth81&&!MaxRoute105&&(key=="hasWalljump"||key=="hasDash"||key=="hasSuperDash"||key=="fireballLevel")){
     shown81.Add(key);
     waiting81.Remove(key);
   }
   if(shown81.Contains(key)){
     if(obj==card81)return;
     // A second source can grant a power already awarded by a boss. Ignore
     // the late native card from the same presentation, including Wings.
     if(portable102&&key!="hasDoubleJump"&&key!=currentGift81)Notify105(Already105,null);
     // Advance only this pickup after skipping its duplicate reward.
     obj.SetActive(false);Destroy(obj);StartCoroutine(ResumeGiftOwner81(owner,a.State.Name));return;
   }
   if(Acquiring81)return;
   obj.SetActive(false);
   giftOwner81=owner;giftOwnerState81=a.State.Name;
   BeginGift81(key,obj,f,false);
 }
 IEnumerator ResumeGiftOwner81(PlayMakerFSM owner,string state){
   // Allow the standard Done / GET ITEM MSG END action to advance its caller.
   // A skipped or externally destroyed card never runs Done. In that case
   // notify only the still-waiting pickup, never broadcast into other FSMs.
   yield return null;
   if(owner!=null&&owner.isActiveAndEnabled&&owner.ActiveStateName==state){
     owner.SendEvent("GET ITEM MSG END");
   }
 }
 void BeginGift81(string key,GameObject obj,PlayMakerFSM f,bool own){
   // HK often sets the world flag just before opening the card. Only the
   // earlier Ori award or a full starting loadout makes this a duplicate.
   repeatGift105=MaxRoute105||portable102&&shown81.Contains(key);
   waiting81.Remove(key);shown81.Add(key);currentGift81=key;
   card81=obj;message81=f;ourLock81=own;
   lastCardState81=null;stalled81=0;
   openedGift81=false;acquireClock81=waitClock81=0;
   if(!own&&key=="fireballLevel"&&played88&&templeActor88)acquireClock81=GetDuration88;
   // The upgraded Blaze has already played its acquisition at the altar.
   if(!own&&key=="screamLevel2"&&giftOwner81&&giftOwner81==altar101)acquireClock81=GetDuration88;
   Begin90(key);
   roomGift81=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
   if(own)hero.RelinquishControl();
 }
 void Caption81(Hook81.SetTextMeshProText.orig_OnEnter orig,A81.SetTextMeshProText a){
   if(!Acquiring81||message81==null||a.Fsm!=message81.Fsm){CaptureLesson88(a);orig(a);return;}
   var target=a.Fsm.GetOwnerDefaultTarget(a.gameObject);
   var text=target!=null?target.GetComponent<TextMeshPro>():null;
   if(text==null){orig(a);return;}
   if(!text.font.HasCharacter('击')&&text.font.fallbackFontAssets!=null)
     foreach(var f in text.font.fallbackFontAssets)
       if(f!=null&&f.characterDictionary!=null&&f.HasCharacter('击')){text.font=f;break;}
   var g=Pair137?pair137:gifts81[currentGift81];
   switch(target.name){
    case "Item Name":text.text=g.title;break;
    case "Item Name Prefix":text.text=Growth81||repeatGift105?Prefix84(currentGift81,g):g.icon==-2?"获得精灵碎片":g.icon==-26||currentGift81=="hasDash"?"上限提升":"能力升级";break;
    case "Press":text.text="";break;
    case "Msg 1":case "Msg 2":
     var margin=text.margin;margin.x=margin.z=0;text.margin=margin;
     text.alignment=TextAlignmentOptions.Center;
     text.rectTransform.anchoredPosition=new Vector2(0,target.name=="Msg 1"?-3.38f:-4.72f);
     text.text=GiftLine88(g,target.name=="Msg 2");break;
    default:orig(a);return;
   }
   // HK's bundled chinese_body atlas omits 拍、炮、箭、蹬、锤. A TMP
   // fallback submesh does not follow color_fader on this particular prefab.
   // Substitute only an affected line, keeping the native anchor and fade.
   foreach(char ch in text.text)if(!text.font.HasCharacter(ch)){
     if(missing81.Count==0)Camera.onPostRender+=RenderMissing81;
     missing81[text]=text.text;text.text="";break;
   }
   a.Finish();
 }
 void RenderMissing81(Camera cam){
   if(cam==null||cam!=hudCamera||!Acquiring81||card81==null||GameCameras.instance==null)return;
   var hud=GameCameras.instance.hudCamera;if(hud==null)return;
   GL.PushMatrix();
   try{
     UIReady();GL.LoadPixelMatrix(0,DisplayWidth,Screen.height,0);
     foreach(var pair in missing81){
       var label=pair.Key;
       if(label==null||!label.gameObject.activeInHierarchy||label.color.a<=.001f)continue;
       Vector3 pt=hud.WorldToScreenPoint(label.transform.position);
       var at=new Vector2(pt.x+(DisplayWidth-Screen.width)*.5f,Screen.height-pt.y);
       Word(at,pair.Value,Dim*(label.name=="Item Name"?.064f:.028f),label.color);
     }
   }finally{EndPaint();GL.PopMatrix();}
 }
 bool missingCard101;
 void ShowGift81(){
   var g=Pair137?pair137:gifts81[currentGift81];openedGift81=true;
   // Decide once. Unity also compares destroyed cards equal to null on dismissal.
   missingCard101=card81==null||message81==null;
   if(missingCard101)return;
   var icon=card81.transform.Find("Icon");
   var sr=icon==null?null:icon.GetComponent<SpriteRenderer>();
   Texture2D tex=null;
   if((Growth81||MaxRoute105)&&currentGift81=="hasWalljump")tex=null;
   else if(Trio91)tex=icons[12];
   else if(g.icon<0)gemTex.TryGetValue(gems[-g.icon].tex,out tex);
   else if(icons!=null)tex=icons[g.icon];
   if(sr!=null&&tex!=null){
     float span=sr.sprite==null?3.1f:Mathf.Clamp(Mathf.Max(sr.sprite.bounds.size.x,sr.sprite.bounds.size.y),2.6f,4.25f);
     giftIcon81=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),new Vector2(.5f,.5f),Mathf.Max(tex.width,tex.height)/span,0,SpriteMeshType.FullRect);
     sr.sprite=giftIcon81;
     if(Trio91&&wingsArt90&&dashArt90)AddTrio91(sr,span);
   }
   var button=card81.transform.Find("Button");
   if(button!=null)button.localScale=Vector3.zero;
   // This card is in Chinese even if HK is configured in another language.
   // Use each original label's bundled Chinese font and retain its own fader.
   TMP_FontAsset zh=null;
   if(TMP_Settings.fallbackFontAssets!=null)foreach(var f in TMP_Settings.fallbackFontAssets){
     if(f!=null&&f.characterDictionary!=null&&f.HasCharacter('击')){zh=f;break;}
   }
   foreach(var c in card81.GetComponentsInChildren<ChangeFontByLanguage>(true)){
     var label=c.GetComponent<TextMeshPro>();
     if(label==null)continue;
     c.enabled=false;
     if(zh!=null)label.font=zh;
     else if(c.fontZH!=null)label.font=c.fontZH;
   }
   card81.SetActive(true);
 }
 bool Trio91{get{return (Growth81||MaxRoute105)&&currentGift81=="hasDash";}}
 readonly Gift81 pair137=new Gift81("Dash",12,"猛击与冲刺","与强敌的战斗让你恢复了更多能力。","按住右键猛击，按 Ctrl 冲刺。");
 bool Pair137{get{return Trio91&&StartWithDouble137;}}
 SpriteRenderer center91;
 readonly SpriteRenderer[] sides91=new SpriteRenderer[2];
 readonly Sprite[] sideArt91=new Sprite[2];
 void AddTrio91(SpriteRenderer sr,float span){
   center91=sr;
   sr.transform.localScale*=.82f;
   for(int i=Pair137?1:0;i<2;i++){
     var tex=i==0?wingsArt90:dashArt90;
     var node=new GameObject(i==0?"Ori | double jump":"Ori | dash");
     node.layer=sr.gameObject.layer;node.transform.SetParent(sr.transform,false);
     node.transform.localPosition=new Vector3((i==0?-1:1)*span*1.06f,0,0);
     var r=sides91[i]=node.AddComponent<SpriteRenderer>();
     r.sharedMaterial=sr.sharedMaterial;r.sortingLayerID=sr.sortingLayerID;r.sortingOrder=sr.sortingOrder;
     r.sprite=sideArt91[i]=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),new Vector2(.5f,.5f),Mathf.Max(tex.width,tex.height)/span,0,SpriteMeshType.FullRect);
     r.color=Color.clear;
   }
 }
 void ClearTrio91(){
   center91=null;
   for(int i=0;i<2;i++){
     if(sides91[i])Destroy(sides91[i].gameObject);
     if(sideArt91[i])Destroy(sideArt91[i]);
     sides91[i]=null;sideArt91[i]=null;
   }
 }
 void EndGift81(bool interrupted){
   if(ritual90&&!interrupted&&!Finish90())return;
   FinishLesson100(interrupted);
   if(!interrupted)Changed103();
   Close90(interrupted);ClearTrio91();LeaveSoul96();
   if(missing81.Count>0){Camera.onPostRender-=RenderMissing81;missing81.Clear();}
   if(!ourLock81&&!interrupted&&giftOwner81!=null)StartCoroutine(ResumeGiftOwner81(giftOwner81,giftOwnerState81));
   giftOwner81=null;giftOwnerState81=null;
   if(card81!=null&&ourLock81)Destroy(card81);
   if(card81!=null&&!ourLock81&&!card81.activeSelf)card81.SetActive(true);
   if(giftIcon81!=null)Destroy(giftIcon81);
   if(ourLock81&&hero!=null&&hero.cState!=null&&hero.controlReqlinquished&&!hero.cState.dead&&!hero.cState.transitioning&&
      !hero.cState.hazardDeath&&!hero.cState.hazardRespawning&&roomGift81==UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle)
     hero.RegainControl();
   giftIcon81=null;message81=null;card81=null;currentGift81=null;repeatGift105=missingCard101=ourLock81=openedGift81=false;
 }
 void FindGift81(){
   if(template81!=null||Time.unscaledTime<searchAt81)return;
   searchAt81=Time.unscaledTime+1.5f;
   foreach(var f in Resources.FindObjectsOfTypeAll<PlayMakerFSM>()){
     if(f!=null&&f.FsmName=="Msg Control"&&f.name=="UI Msg Get Item"&&!f.gameObject.scene.IsValid()){
       template81=f.gameObject;return;
     }
   }
 }
 void StartExtraGift81(string key){
   FindGift81();
   GameObject obj=null;PlayMakerFSM f=null;
   if(template81!=null){
     obj=Instantiate(template81,Vector3.zero,Quaternion.identity);obj.SetActive(false);
     f=FSMUtility.LocateFSM(obj,"Msg Control");
     if(f!=null){
       f.FsmVariables.GetFsmString("Item").Value=gifts81[key].item??"Dash";
       // Additional rewards reuse the native art, typography, sounds and
       // input, but never save or finish another pickup's waiting event.
       foreach(var state in f.FsmStates)foreach(var action in state.Actions){
         var send=action as A81.SendEventByName;
         if(send!=null&&send.sendEvent!=null&&send.sendEvent.Value=="GET ITEM MSG END")send.Enabled=false;
         var msg=action as A81.SendMessage;
         if(msg!=null&&msg.functionCall!=null&&(msg.functionCall.FunctionName=="SaveGame"||msg.functionCall.FunctionName=="StoryRecord_acquired"))msg.Enabled=false;
       }
     }
   }
   BeginGift81(key,obj,f,true);
 }
 void UpdateAcquisition81(){
   if(!Acquiring81&&lesson100!=null&&WaitLesson100())return;
   if(!Acquiring81&&waiting81.Count==0)return;
   if(!GiftMode81||!enabledOri||!ready||hero==null||hero.cState==null||hero.cState.dead||hero.cState.hazardDeath||
      Acquiring81&&roomGift81!=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle){
     if(Acquiring81)EndGift81(true);return;
   }
   if(GameManager.instance.isPaused||ShopOpen84)return;
   if(!Acquiring81){
     if(Usable(hero)&&hero.cState.onGround&&!ownsClock&&!PlayerData.instance.atBench&&skill==Skill.None&&swing==null&&dashTime<=0){
       waitClock81+=Time.unscaledDeltaTime;
       // Do not cover Hornet's escape. A fast cloak pickup may show the same
       // pending gift first, using its own UI and resumption event.
       if(waitClock81>(Growth81&&waiting81[0]=="hasDash"?2.25f:.35f))StartExtraGift81(waiting81[0]);
     }else waitClock81=0;
     return;
   }
   if(center91)foreach(var r in sides91)if(r){r.enabled=center91.enabled;r.color=center91.color;}
   acquireClock81+=Time.unscaledDeltaTime;
   if(taking96==1&&acquireClock81>=(ritual90?3.56f:1.66f)){CutShort96();return;}
   if(ritual90&&ending90>=0){EndGift81(false);return;}
   if(ritual90&&!sentBoom90&&acquireClock81>=5.18333f){sentBoom90=true;Sound90(1,.58f);}
   if(!openedGift81){
     if(acquireClock81>=(ritual90?Raise90:GetDuration88)){Award96();ShowGift81();}
     return;
   }
   if(card81==null||message81==null){
     if(!UsingFallback84||acquireClock81>(ritual90?Raise90+.36f:3.75f)&&Confirm93)EndGift81(false);
     return;
   }
   string state=message81.ActiveStateName;
   if(state=="Detect"){
     stalled81=0;
     if(Confirm93)
       message81.SendEvent("PRESS");
   }else{
     // Never time out the user's reading time. All other states are brief
     // native transitions, not input states.
     if(lastCardState81!=state){lastCardState81=state;stalled81=0;}
     else stalled81+=Time.deltaTime;
   }
   if(card81==null||message81==null||!card81.activeInHierarchy||!message81.isActiveAndEnabled||stalled81>16){
     Note("gift81 interrupted transition "+currentGift81+" "+state);
     Destroy(card81);card81=null;EndGift81(false);
   }
 }
}
}
