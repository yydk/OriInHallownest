using System;
using System.Collections.Generic;
using UnityEngine;
using Modding;
using BenchTest83=HutongGames.PlayMaker.Actions.PlayerDataBoolTest;
using BenchHook83=On.HutongGames.PlayMaker.Actions.PlayerDataBoolTest;
namespace OriHall {
public partial class Bridge {
 bool Charm83(int id){
   var p=PlayerData.instance;
   if(!enabledOri||p==null)return false;
   if(LockCharms105&&(id!=36||p.royalCharmState<4))return false;
   switch(id){
     case 1:return p.equippedCharm_1;
     case 2:return p.equippedCharm_2;
     case 3:return p.equippedCharm_3;
     case 4:return p.equippedCharm_4;
     case 5:return p.equippedCharm_5;
     case 6:return p.equippedCharm_6;
     case 7:return p.equippedCharm_7;
     case 8:return p.equippedCharm_8;
     case 9:return p.equippedCharm_9;
     case 10:return p.equippedCharm_10;
     case 11:return p.equippedCharm_11;
     case 12:return p.equippedCharm_12;
     case 13:return p.equippedCharm_13;
     case 14:return p.equippedCharm_14;
     case 15:return p.equippedCharm_15;
     case 16:return p.equippedCharm_16&&AllowsShade87(p);
     case 17:return p.equippedCharm_17;
     case 18:return p.equippedCharm_18;
     case 19:return p.equippedCharm_19;
     case 20:return p.equippedCharm_20;
     case 21:return p.equippedCharm_21;
     case 22:return p.equippedCharm_22;
     case 23:return p.equippedCharm_23&&!p.brokenCharm_23;
     case 24:return p.equippedCharm_24&&!p.brokenCharm_24;
     case 25:return p.equippedCharm_25&&!p.brokenCharm_25;
     case 26:return p.equippedCharm_26;
     case 27:return p.equippedCharm_27;
     case 28:return p.equippedCharm_28;
     case 29:return p.equippedCharm_29;
     case 30:return p.equippedCharm_30;
     case 31:return p.equippedCharm_31;
     case 32:return p.equippedCharm_32;
     case 33:return p.equippedCharm_33;
     case 34:return p.equippedCharm_34;
     case 35:return p.equippedCharm_35;
     case 36:return p.equippedCharm_36;
     case 37:return p.equippedCharm_37;
     case 38:return p.equippedCharm_38;
     case 39:return p.equippedCharm_39;
     case 40:return p.equippedCharm_40;
     default:return false;
   }
 }
 bool practicePierce83=true,practicePlunge83=true;
 bool Piercing83{get{return journey70?MaxRoute105||PlayerData.instance.fireballLevel>=2:practicePierce83;}}
 bool Plunge83{get{return journey70?MaxRoute105||PlayerData.instance.quakeLevel>=2:practicePlunge83;}}
 bool Joni83{get{return Charm83(27);}}
 bool FuryThreshold83{get{return Life<=Mathf.Max(1,MaxLife*Val(28,1))+.00001f;}}
 float heart83,soul83;
 void InstallCharms83(){
   VoidHooks87(true);
   On.CameraTarget.Update+=FollowSlam101;
   On.HutongGames.PlayMaker.Actions.Tk2dPlayAnimationWithEvents.OnEnter+=TopAnimation101;
   On.PlayerData.UpdateBlueHealth+=Blue83;
   On.HutongGames.PlayMaker.Actions.AudioPlaySimple.OnEnter+=CompanionSound83;
   ModHooks.LanguageGetHook+=Text83;
   On.ActionButtonIconBase.GetButtonIcon+=Button88;
   BenchHook83.OnEnter+=PracticeBench83;
 }
 void ReleaseCharms83(){
   VoidHooks87(false);
   On.CameraTarget.Update-=FollowSlam101;
   On.HutongGames.PlayMaker.Actions.Tk2dPlayAnimationWithEvents.OnEnter-=TopAnimation101;
   On.PlayerData.UpdateBlueHealth-=Blue83;
   On.HutongGames.PlayMaker.Actions.AudioPlaySimple.OnEnter-=CompanionSound83;
   ModHooks.LanguageGetHook-=Text83;
   On.ActionButtonIconBase.GetButtonIcon-=Button88;
   BenchHook83.OnEnter-=PracticeBench83;
 }
 // A native AudioPlaySimple with no one-shot uses its source's own clip
 // and then incorrectly calls PlayOneShot(null). Leave other actions alone.
 void CompanionSound83(On.HutongGames.PlayMaker.Actions.AudioPlaySimple.orig_OnEnter orig,HutongGames.PlayMaker.Actions.AudioPlaySimple a){
   if(!enabledOri||a.Owner==null||a.oneShotClip!=null&&a.oneShotClip.Value!=null){orig(a);return;}
   var root=a.Owner.transform;
   while(root!=null){
     string name=root.name;
     if(name.StartsWith("Weaverling")||name.StartsWith("Grimmchild")||name.StartsWith("Orbit Shield"))break;
     root=root.parent;
   }
   if(root==null){orig(a);return;}
   var obj=a.Fsm.GetOwnerDefaultTarget(a.gameObject);
   var source=obj==null?null:obj.GetComponent<AudioSource>();
   if(source!=null){
     if(!source.isPlaying)source.Play();
     if(!a.volume.IsNone)source.volume=a.volume.Value;
   }
   a.Finish();
 }
 void Blue83(On.PlayerData.orig_UpdateBlueHealth orig,PlayerData p){
   orig(p);
   // orig_UpdateBlueHealth restores charm 8 and 9 only. The Knight HUD
   // normally adds Joni's converted masks in a later PlayMaker sequence.
   if(enabledOri&&p==PlayerData.instance&&p.equippedCharm_27&&p.maxHealth==1&&p.joniHealthBlue>0)
     p.healthBlue=Mathf.Max(p.healthBlue,CharmBlue83+p.joniHealthBlue);
   if(p==PlayerData.instance&&LockLife105)TrimLife105(p);
 }
 void PracticeBench83(BenchHook83.orig_OnEnter orig,BenchTest83 a){
   if(IsBook84(a)&&a.State.Name=="Single Pane?"&&a.isTrue!=null){a.Fsm.Event(a.isTrue);a.Finish();return;}
   // The HUD still runs its normal last-mask recovery even while hidden.
   // Keep just the independent ten-second Ori clock while transformed.
   if(enabledOri&&a.Fsm!=null&&a.Fsm.Name=="Hive Health Regen"&&a.boolName!=null&&a.boolName.Value=="equippedCharm_29"){
     a.Fsm.Event("NORMAL");
     a.Finish();return;
   }
   orig(a);
 }
 void PracticeCharms83(PlayerData p){
   p.hasCharm=true;p.charmSlots=11;p.charmsOwned=40;p.canOvercharm=true;
   for(int i=1;i<=40;i++)p.SetBool("gotCharm_"+i,true);
   p.hasLantern=true;p.screamLevel=2;
   p.royalCharmState=4;p.grimmChildLevel=4;p.charmCost_36=0;p.equippedCharm_36=true;
   if(!p.equippedCharms.Contains(36))p.EquipCharm(36);
   p.fragileHealth_unbreakable=p.fragileGreed_unbreakable=p.fragileStrength_unbreakable=true;
   // Former practice loadouts used slots 5 and 23 as stand-ins for native
   // charms. Recognise the old layout once, without writing to the player's file.
   try{
     if(System.IO.File.Exists(GemPath)){
       var rows=System.IO.File.ReadAllLines(GemPath);
       int active;
       if(rows.Length==7&&rows[0]=="OriShards1"&&int.TryParse(rows[1],out active)&&active>=0&&active<3){
         var old=Numbers(rows[4+active],8);
         if(Array.IndexOf(old,5)>=0){p.equippedCharm_16=true;p.EquipCharm(16);}
         if(Array.IndexOf(old,23)>=0){p.equippedCharm_30=true;p.EquipCharm(30);}
         p.CalculateNotchesUsed();
       }
     }
   }catch(Exception e){Note("practice loadout "+e.Message);}
 }
 void CharmsTick83(){
   if(!ready||!kitReady||!enabledOri||hero==null||hero.cState==null||!hero.gameObject.activeInHierarchy||hero.cState.dead||
      hero.cState.transitioning||hero.cState.hazardDeath||GameManager.instance.isPaused||ownsClock)return;
   var p=PlayerData.instance;
   CheckVoid87(p);
   if(Practice&&!journey70&&Input.GetKeyDown(KeyCode.F2)){
     practicePlunge83=practicePierce83=!practicePierce83;
     p.hasLantern=practicePlunge83;
     var sm=GameManager.instance.sm;
     if(sm!=null&&sm.darknessLevel>0&&!sm.noLantern&&hero.vignetteFSM!=null){
       hero.SetDarkness(sm.darknessLevel);hero.vignetteFSM.SendEvent("RESET");
     }
     p.screamLevel=practicePlunge83?2:0;
     Tip(practicePlunge83?"练习 · 贯穿箭、下砸穿敌、强化烈焰和灯笼":"练习 · 关闭法术进阶与灯笼");
   }
   if(Practice&&!journey70&&Input.GetKeyDown(KeyCode.F4)){
     p.grimmChildLevel=p.grimmChildLevel==5?4:5;
     hero.CharmUpdate();PlayMakerFSM.BroadcastEvent("CHARM EQUIP CHECK");
     Tip(p.grimmChildLevel==5?"护符 · 无忧旋律":"护符 · 格林之子");
   }
   float dt=Time.deltaTime;
   if(!Charm83(29))heart83=0;
   else if((heart83+=dt)>=10){
     heart83-=10;
     if(!FullHealth&&!Joni83)HealMask();
     else if(Joni83&&Life<MaxLife)HealBlue83();
   }
   if(!Charm83(36)||p.royalCharmState!=3)soul83=0;
   else if((soul83+=dt)>=2){
     soul83-=2;if(energy<pool){GainEnergy(Value84(Hit81.King));energyFlash=Time.time+.22f;}
   }
 }
 string Text83(string key,string sheet,string original){
   if(grumpy89&&talk89&&enabledOri&&sheet=="Zote"&&key=="ZOTE_BUZZER_2"&&
       talk89.gameObject.scene.name==Grove89)return Rebuke89;
   if(enabledOri&&Practice&&(key=="CHARM_DESC_36"||key=="CHARM_DESC_36_B"||key=="CHARM_DESC_36_C")&&PlayerData.instance!=null&&PlayerData.instance.royalCharmState>=4)return VoidText87;
   if(paneSelector84&&enabledOri&&key=="PANE_INVENTORY")return paneIndex99==5?"精灵之色":"精灵碎片";
   if(journey70&&key!=null)original=MarketText84(key,sheet,original);
   if(enabledOri&&Practice&&key!=null&&(sheet=="Prompts"||sheet=="UI"))original=Lesson88(key,original);
   if(!enabledOri||String.IsNullOrEmpty(key)||!key.StartsWith("CHARM_DESC_",StringComparison.Ordinal))return original;
   // Keep native lore and variant-specific notices (broken / unbreakable).
   if(key=="CHARM_DESC_36_C")return VoidText87;
   if(key=="CHARM_DESC_36_B"||key=="CHARM_DESC_36"&&PlayerData.instance!=null&&PlayerData.instance.royalCharmState==3)
     return "象征着高等生灵之间联合的圣洁护符。持有者能从中缓慢汲取能量。<br><br>能打开通往出生地的道路。";
   if(key=="CHARM_DESC_25_G"||key=="CHARM_DESC_25_BROKEN"||key=="CHARM_DESC_25"){
     string strength="增强精灵之刃和精灵之锤的威力。";
     int split=original==null?-1:original.IndexOf("<br>",StringComparison.Ordinal);
     return split<0?strength:strength+original.Substring(split);
   }
   int id;
   if(!int.TryParse(key.Substring(11),out id))return original;
   switch(id){
     case 3:return Effect109(original,"受到伤害时恢复能量。");
     case 5:return "再生时，坚硬的外壳会保护持有者。<br><br>外壳承受过多伤害后会破碎，在长椅上休息可使其复原。";
     case 7:return Effect109(original,"加快再生，让持有者更快地治愈伤口。");
     case 11:return Effect109(original,"蓄满的光之爆裂炸开时，会释放一群幼小的吸虫。");
     case 13:return Effect109(original,"大大增加精灵之刃的攻击范围。");
     case 14:return "减轻精灵之刃击中敌人时的后坐力，让持有者能站稳脚步，持续挥砍。";
     case 15:return Effect109(original,"增强近战攻击的力量，将敌人击退得更远。");
     case 17:return Effect109(original,"再生时散出孢子云，持续伤害附近的敌人。");
     case 18:return "增加精灵之刃的攻击范围，让持有者能从更远处劈砍敌人。";
     case 20:return Effect109(original,"用精灵之刃或精灵之锤击中敌人时，能恢复更多能量。");
     case 21:return Effect109(original,"用精灵之刃或精灵之锤击中敌人时，能恢复大量能量。");
     case 22:return "从持有者身上汲取能量，孕育出保护它的幼崽。";
     case 26:return Effect109(original,"轻按即可射出蓄满的灵箭或火球，也能释放蓄满的强化烈焰。");
     case 27:return Effect109(original,"持有者能承受更多伤害，却无法通过再生治愈自己。");
     case 28:return Effect109(original,"再生时可以缓慢移动，避开敌人的攻击。");
     case 29:return Effect109(original,"即使不使用再生，持有者的伤口也会慢慢愈合。");
     case 30:return Effect109(original,"加快梦之钉的蓄力，击中敌人时能恢复更多能量。");
     case 31:return Effect109(original,"让持有者能更频繁地冲刺，也能借炮弹跳跃飞得更远。");
     case 32:return Effect109(original,"让持有者能更快地挥动精灵之刃。");
     case 33:return Effect109(original,"减少施展能力所需的能量。");
     case 34:return Effect109(original,"再生需要更长时间，却能恢复更多生命。");
     case 35:return Effect109(original,"生命全满时，挥动精灵之刃会射出剑气。");
     case 37:return Effect109(original,"使持有者跑得更快，攀爬也更迅捷。");
     default:return original;
   }
 }
 static string Effect109(string original,string effect){
   // Hollow Knight separates the story and the effect with a blank line.
   int split=original==null?-1:original.IndexOf("<br><br>",StringComparison.Ordinal);
   return split>0?original.Substring(0,split+8)+effect:effect;
 }
}
}
