using System;
using UnityEngine;
using GlobalEnums;
using TMProOld;
namespace OriHall {
public partial class Bridge {
 // Lookup by ability, never by the original Knight action. A swap can
 // change two live keys, and Q is the way back to an unequipped skill.
 int Slot88(Skill s){return Array.IndexOf(slots,s);}
 string Key88(Skill s){int i=Slot88(s);return i<0?Label93(11):slotNames[i];}
 string Equip88(Skill s){return "按住 "+Label93(11)+"，将"+skillNames[(int)s]+"放入"+string.Join("、",slotNames)+"。";}
 string Action88(Skill s){
   if(Slot88(s)<0)return Equip88(s);
   string k=Key88(s);
   switch(s){
     case Skill.Edge:return "按"+k+"挥剑，配合 "+Label93(2)+" 或 "+Label93(3)+" 向上或向下劈砍。";
     case Skill.Heal:return Joni83?"乔尼的祝福使再生失效。":"在地面按住 "+k+"，消耗能量恢复生命。";
     case Skill.Arc:return Has(14)?"按住 "+k+" 连续射击。":"按住 "+k+" 瞄准，松开射出灵箭。";
     case Skill.Smash:return "在空中按住 "+Label93(3)+"，再按 "+k+" 向下重砸。";
     case Skill.Spike:return "按住 "+k+" 瞄准，松开掷出光矛。";
     case Skill.Star:return "按 "+k+" 掷出回旋的星刃。";
     case Skill.Burst:return "按住 "+k+" 瞄准，松开掷出火球。";
     case Skill.Blaze:return blazePlus?"按 "+k+" 引燃周围，按住可蓄力。":"按 "+k+" 引燃周围的敌人。";
     case Skill.Flash:return "按 "+k+" 点亮周围，再按一次熄灭。";
     case Skill.Sentry:return "按 "+k+" 召唤哨兵，自动攻击敌人。";
     case Skill.Launch:return "按住 "+k+" 瞄准，松开飞出，"+Label93(8)+"取消。";
     default:return "按 "+k+" 使用"+skillNames[(int)s]+"。";
   }
 }
 string GiftLine88(Gift81 g,bool second){
   if(repeatGift105)return second?"":Already105;
   string key=currentGift81;
   if((key=="fireballLevel"&&Growth81)||key=="bomb84"||key=="flare84"||key=="quakeLevel"||
      key=="hasSuperDash"&&Growth81||key=="screamLevel"||key=="hasUpwardSlash"||
      key=="hasCyclone"||key=="hasDashSlash"){
     Skill s=(Skill)g.icon;
     if(!second)return Action88(s);
     if(key=="fireballLevel")return Slot88(s)<0?"按住技能键瞄准，松开射出灵箭。":"蓄力能让灵箭更具威力。";
     if(key=="flare84")return "持续消耗能量，灼伤附近的敌人。";
     if(key=="hasCyclone"&&!Growth81)return "再次按技能键，让星刃在原处旋转。";
     if(key=="hasDashSlash"&&!Growth81)return "命中后爆炸，伤害周围的敌人。";
   }
   if(key=="screamLevel2"&&Growth81&&!second)return Action88(Skill.Blaze);
   return Template93(second?g.second:g.first);
 }
 string Hint88(Skill s,string normal){
   return Slot88(s)<0?"装备"+skillNames[(int)s]:normal;
 }
 string Lesson88(string key,string original){
   switch(key){
     case "PROMPT_FOCUS":return DreamFocus89?"吸收梦境":Hint88(Skill.Heal,"再生");
     case "PROMPT_ATTACK":return Hint88(Skill.Edge,"挥剑");
     case "PROMPT_FIREBALL":return Hint88(Skill.Arc,"精灵之弓");
     case "PROMPT_SUPERDASH":return Hint88(Skill.Launch,"炮弹跳跃");
     case "PROMPT_FOCUS_EXPLAINER1A":return "用光剑击中敌人可恢复能量。";
     case "PROMPT_FOCUS_EXPLAINER1B":return "收集足够的能量后";
     case "PROMPT_FOCUS_EXPLAINER2":return Slot88(Skill.Heal)<0?Equip88(Skill.Heal):"使用再生恢复生命。";
     case "GET_FIREBALL_1":return Action88(Skill.Arc);
     case "GET_FIREBALL_2":return "蓄力能让灵箭更具威力。";
     case "GET_FIREBALL2_1":return "精灵之弓可以贯穿敌人。";
     case "GET_FIREBALL2_2":return Action88(Skill.Arc);
     case "GET_QUAKE_1":case "GET_QUAKE2_1":return Action88(Skill.Smash);
     case "GET_QUAKE_2":return "落地时发出冲击波。";
     case "GET_QUAKE2_2":return "可以砸穿敌人，落地后短暂无敌。";
     case "GET_SCREAM_1":case "GET_SCREAM2_1":return Action88(Skill.Blaze);
     case "GET_SCREAM_2":case "GET_SCREAM2_2":return "击中敌人可持续造成灼烧伤害。";
     case "GET_SUPERDASH_1":return Action88(Skill.Launch);
     case "GET_SUPERDASH_2":return Template93("瞄准时可按右键取消。");
     case "GET_CYCLONE_1":return Action88(Skill.Star);
     case "GET_DSLASH_1":return Action88(Skill.Sentry);
     case "GET_GSLASH_1":return Action88(Skill.Spike);
     case "GET_CYCLONE_2":return "星刃飞出后会自动返回。";
     case "GET_DSLASH_2":return "哨兵会自动攻击附近的敌人。";
     case "GET_GSLASH_2":return "直接命中可造成强力一击。";
     case "GET_DREAMGATE_1":return Template93("按住 S 和 Y 建立梦之门。");
     case "GET_DREAMGATE_2":return Template93("按住 W 和 Y 传送到梦之门。");
     case "GET_DREAMNAIL_1":case "GET_DREAMNAILUPGRADE_1":return Template93("按住 Y 蓄力，向前挥动梦之钉。");
     case "GET_SHADOWDASH_1":return Template93("按 Ctrl 或鼠标中键发动暗影冲刺。");
     case "GET_DASH_1":return Template93("按 Ctrl 或鼠标中键冲刺。");
     case "GET_WALLJUMP_1":return Template93("贴墙时按空格蹬离墙面。");
     case "GET_DOUBLEJUMP_1":return Template93("跳跃后在空中再按一次空格。");
     case "SHOP_DESC_LANTERN":return Growth81?original+"<br><br>购买后恢复闪光能力，使用时消耗能量。":original;
     case "INV_NAME_SPELL_FOCUS":return "再生";
     case "INV_DESC_SPELL_FOCUS":return Action88(Skill.Heal)+"<br><br>光剑击中敌人时恢复能量。";
     case "INV_NAME_SPELL_FIREBALL1":case "INV_NAME_SPELL_FIREBALL2":return "精灵之弓";
     case "INV_DESC_SPELL_FIREBALL1":case "INV_DESC_SPELL_FIREBALL2":return Action88(Skill.Arc)+"<br><br>蓄力能让灵箭更具威力。"+(Piercing83?"灵箭可以穿过敌人。":"");
     case "INV_NAME_SPELL_QUAKE1":case "INV_NAME_SPELL_QUAKE2":return "精灵之锤";
     case "INV_DESC_SPELL_QUAKE1":case "INV_DESC_SPELL_QUAKE2":return Action88(Skill.Smash)+(Plunge83?"<br><br>穿过敌人，落地后短暂无敌。":"");
     case "INV_NAME_SPELL_SCREAM1":case "INV_NAME_SPELL_SCREAM2":return "烈焰";
     case "INV_DESC_SPELL_SCREAM1":case "INV_DESC_SPELL_SCREAM2":return Action88(Skill.Blaze);
     case "INV_NAME_ART_CYCLONE":return "精灵之星";
     case "INV_NAME_ART_UPPER":return "哨兵";
     case "INV_NAME_ART_DASH":return "光矛";
     case "INV_DESC_ART_CYCLONE":return Action88(Skill.Star);
     case "INV_DESC_ART_UPPER":return Action88(Skill.Sentry);
     case "INV_DESC_ART_DASH":return Action88(Skill.Spike);
     case "INV_NAME_SUPERDASH":return "炮弹跳跃";
     case "INV_DESC_SUPERDASH":return Action88(Skill.Launch);
     case "INV_DESC_DOUBLEJUMP":return Template93("在空中再按空格跳跃。坐在长椅上装备三段跳碎片后，可多跳一次。");
     case "INV_DESC_WALLJUMP":return Template93("按住方向键攀爬，按空格蹬离墙面。");
     case "INV_DESC_DASH":return Template93("在地面或空中按 Ctrl 或鼠标中键冲刺。");
     case "INV_DESC_DREAMGATE":return Template93("按住 S 和 Y 建立梦之门。按住 W 和 Y 传送到梦之门。");
     default:return original;
   }
 }
 PlayMakerFSM reminder88;
 TextMeshPro reminderText88;
 string reminderState88;
 bool lessonDirty88;
 Transform lifted88;
 Vector3 home88;
 void ResetLesson88(){
   if(lifted88)lifted88.localPosition=home88;
   lifted88=null;
 }
 void LessonTick88(){
   if(!enabledOri||!reminder88||!reminder88.isActiveAndEnabled||reminder88.ActiveStateName=="Idle"){
     if(lifted88)ResetLesson88();
     return;
   }
   if(!lifted88&&hudCamera){
     lifted88=reminder88.transform;home88=lifted88.localPosition;
     lifted88.position+=Vector3.up*(hudCamera.orthographicSize*.17f);
   }
   if(lessonDirty88&&reminder88.ActiveStateName==reminderState88)RefreshLesson88();
 }
 void CaptureLesson88(HutongGames.PlayMaker.Actions.SetTextMeshProText a){
   if(!enabledOri||!Practice||a.Fsm==null||a.Fsm.Name!="Display"||a.Fsm.Owner==null||a.Fsm.Owner.name!="Control Reminder")return;
   var obj=a.Fsm.GetOwnerDefaultTarget(a.gameObject);
   if(!obj)return;
   reminder88=a.Fsm.FsmComponent;reminderText88=obj.GetComponent<TextMeshPro>();reminderState88=a.State.Name;lessonDirty88=true;
 }
 void RefreshLesson88(){
   if(!reminder88||!reminder88.isActiveAndEnabled||reminder88.ActiveStateName!=reminderState88)return;
   lessonDirty88=false;
   var tap=reminder88.transform.Find("Txt Tap");
   if(tap){
     var text=tap.GetComponent<TextMeshPro>();
     if(text)text.text=(reminderState88=="Fireball"&&Slot88(Skill.Arc)<0||
       reminderState88=="Attack"&&Slot88(Skill.Edge)<0)?"按住":"轻按";
   }
   if(reminderText88){
     string key=reminderState88=="Fireball"?"PROMPT_FIREBALL":reminderState88=="Focus"?"PROMPT_FOCUS":
       reminderState88=="Attack"?"PROMPT_ATTACK":reminderState88=="Superdash"?"PROMPT_SUPERDASH":null;
     if(key!=null)reminderText88.text=Lesson88(key,reminderText88.text);
   }
   foreach(var b in reminder88.GetComponentsInChildren<ActionButtonIcon>())if(b.isActiveAndEnabled)b.RefreshButtonIcon();
 }
 void ReminderDone88(string name,string evt){
   if(reminder88&&reminder88.isActiveAndEnabled&&reminder88.ActiveStateName==name)reminder88.SendEvent(evt);
 }
 void Button88(On.ActionButtonIconBase.orig_GetButtonIcon orig,ActionButtonIconBase b,HeroActionButton action){
   orig(b,action);
   if(!enabledOri||!Practice||!b||!UIManager.instance)return;
   var parent=b.transform.parent;
   if(!parent)return;
   bool reminder=parent.name=="Control Reminder",item=parent.name=="Item Control";
   bool card=parent.name.StartsWith("UI Msg Get Item",StringComparison.Ordinal);
   if(!reminder&&!item&&!card)return;
   var sr=b.GetComponent<SpriteRenderer>();var skins=UIManager.instance.uiButtonSkins;
   if(!sr||!skins)return;
   string cap=null;
   if(item)switch(b.name){
     case "IconQuake":cap=Key88(Skill.Smash);break;
     case "IconSlash":cap=Key88(Skill.Edge);break;
     case "IconFireball":cap=Key88(Skill.Arc);break;
     case "IconScream":cap=Key88(Skill.Blaze);break;
     case "IconFocus":cap=Key88(Skill.Heal);break;
     case "IconGreatSlash":cap=Key88(Skill.Spike);break;
     case "IconDashSlash":cap=Key88(Skill.Sentry);break;
     case "IconCycloneSlash":cap=Key88(Skill.Star);break;
   }
   if(cap==null)switch(action){
     case HeroActionButton.CAST:
       if(!reminder)return;
       if(DreamFocus89){cap=Label93(12);break;}
       var f=FSMUtility.LocateFSM(parent.gameObject,"Display");
       cap=Key88(f&&(f.ActiveStateName=="Fireball"||f.ActiveStateName=="Fireball JA"||f.ActiveStateName=="Japanese?")?Skill.Arc:Skill.Heal);break;
     case HeroActionButton.ATTACK:cap=Key88(Skill.Edge);break;
     case HeroActionButton.SUPER_DASH:cap=Key88(Skill.Launch);break;
     case HeroActionButton.DREAM_NAIL:cap=Label93(12);break;
     case HeroActionButton.DASH:cap=Label93(9);break;
     case HeroActionButton.JUMP:cap=Label93(4);break;
     case HeroActionButton.UP:cap=Label93(2);break;
     case HeroActionButton.DOWN:cap=Label93(3);break;
     default:return;
   }
   bool mouse=cap=="左键",wide=cap.Length>1;
   if(!mouse&&!b.label)return;
   sr.sprite=mouse?skins.leftMouseButton:wide?skins.rectangleKey:skins.squareKey;
   if(b.label){
     if(b.textContainer){b.textContainer.width=wide?1.685f:.7f;b.textContainer.height=wide?.7f:.8f;}
     b.label.fontSizeMin=wide?3:3.35f;b.label.fontSizeMax=wide?7:9.5f;
     b.label.text=mouse?"":cap=="空格"?"Space":cap;
   }
 }
}
}
