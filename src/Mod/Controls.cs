using UnityEngine;
using GlobalEnums;
using InControl;
namespace OriHall {
public partial class Bridge {
 bool lastMouse,lastJump,lastDash;
 bool Key(KeyCode k){
  return Action93(k,false);
 }
 bool Mouse {get{return !Aiming&&!wheel&&!Key(KeyCode.Q)&&SwordHeld;}}
 bool DashKey {get{return Key(KeyCode.LeftControl)||Key(KeyCode.RightControl)||Key(KeyCode.Mouse2);}}
 int Horizontal {get{return (Key(KeyCode.D)?1:0)-(Key(KeyCode.A)?1:0);}}
 int Vertical {get{return (Key(KeyCode.W)?1:0)-(Key(KeyCode.S)?1:0);}}
 // KeyCode.Y is the legacy logical slot for Dream Nail. Its physical
 // binding is profile-specific (G / W / RS) and used for the ritual too.
 bool DreamKey98{get{return Key(KeyCode.Y);}}
 bool DreamFocus89{get{
   if(!hero||!hero.spellControl)return false;
   var v=hero.spellControl.FsmVariables.FindFsmBool("Dream Focus");
   return v!=null&&v.Value;
 }}
 // Override only this gameplay action set; menus and stored settings stay untouched.
 void Bindings(On.InControl.PlayerAction.orig_UpdateBindings orig,PlayerAction a,ulong tick,float dt){
  var gm=GameManager.instance;
  // HK maps A to Cast. Native bindings used to take over between scenes and
  // leave a pressed cast on the first frame of the new room. Claim these actions
  // throughout loading, even before the replacement actor is attached.
  var actions=a.Owner as HeroActions;
  if(enabledOri&&ready&&actions!=null&&gm!=null&&(gm.gameState==GameState.PLAYING||gm.isPaused)&&
      gm.inputHandler!=null&&actions==gm.inputHandler.inputActions)Context131(gm,tick);
  if((setup93||Time.frameCount<=muteThrough93)&&actions!=null&&gm!=null&&!gm.isPaused&&gm.gameState==GameState.PLAYING){
    a.CommitWithValue(0,tick,dt);return;
  }
  if(enabledOri&&(ready||Practice)&&actions!=null&&
     (a==actions.cast||a==actions.quickCast||a==actions.focus)&&
     (gm==null||gm.gameState!=GameState.MAIN_MENU)){
    // The Knight's own spell key is never a fallback while Ori owns movement.
    // The additional binding is allowed only during the native ritual.
    bool allow=!cellPlaying93&&!(PadMode93&&book131)&&ready&&hero!=null&&hero.cState!=null&&gm!=null&&gm.inputHandler!=null&&
       gm.inputHandler.inputActions==actions&&gm.gameState==GameState.PLAYING&&!gm.isPaused&&
       !hero.cState.transitioning&&!hero.cState.hazardDeath&&!hero.cState.dead&&
       a.EnabledInHierarchy&&actions.Enabled&&!wheel&&!Aiming&&!Key(KeyCode.Q);
    bool pressed=false;
    if(allow&&a!=actions.quickCast&&DreamFocus89){
      int slot=Slot88(Skill.Heal);
      pressed=DreamKey98||(slot>=0&&Held(slot));
    }
    a.CommitWithValue(pressed?1f:0f,tick,dt);
    return;
  }
  if(!enabledOri||!ready||hero==null||gm==null||gm.isPaused||gm.gameState!=GameState.PLAYING||gm.inputHandler==null||
      !a.EnabledInHierarchy||a.Owner==null||!a.Owner.Enabled||a.Owner!=gm.inputHandler.inputActions){
    orig(a,tick,dt);return;
  }
  var p=gm.inputHandler.inputActions;
  bool on;
  int nav;
  if(cellPlaying93)on=false;
  else if(paneActive84&&a==p.quickMap)on=false;
  else if((a==p.left||a==p.right||a==p.up||a==p.down)&&opened131&&
          ((nav=PanelPad130(Panel130.Book))!=0||PadMode93)){
    on=nav==(a==p.left?-1:a==p.right?1:a==p.up?-2:2);
  }
  else if(book131&&PadMode93&&(a==p.left||a==p.right||a==p.up||a==p.down||a==p.openInventory||
          a==p.quickMap||a==p.attack||a==p.dash||a==p.evade||a==p.superDash||a==p.dreamNail))on=false;
  else if(book131&&PadMode93&&a==p.jump)on=opened131&&Accept131;
  else if((wheel||Aiming||Key(KeyCode.Q))&&(a==p.left||a==p.right||a==p.up||a==p.down||a==p.jump||a==p.attack||a==p.dash||a==p.evade||a==p.focus||a==p.cast||a==p.quickCast||a==p.superDash||a==p.dreamNail))on=false;
  else if(a==p.openInventory)on=!wheel&&!Aiming&&!Key(KeyCode.Q)&&Key(KeyCode.I);
  else if(a==p.quickMap)on=!wheel&&!Aiming&&!Key(KeyCode.Q)&&Key(KeyCode.Tab);
  else if(a==p.left)on=Key(KeyCode.A);
  else if(a==p.right)on=Key(KeyCode.D);
  else if(a==p.up)on=Key(KeyCode.W);
  else if(a==p.down)on=Key(KeyCode.S);
  else if(a==p.jump)on=Key(KeyCode.Space);
  else if(a==p.dash||a==p.evade)on=DashKey;
  else if(a==p.attack)on=Key(KeyCode.Mouse0)&&!Usable(hero)&&hero.controlReqlinquished;
  else if(a==p.cast||a==p.focus||a==p.quickCast)on=false;
  else if(a==p.superDash)on=!journey70&&Key(KeyCode.T);
  else if(a==p.dreamNail)on=DreamKey98&&!DreamFocus89;
  else {orig(a,tick,dt);return;}
  a.CommitWithValue(on?1f:0f,tick,dt);
 }
 void ReadInput(On.HeroController.orig_LookForQueueInput orig,HeroController h){
  if(!Usable(h)){orig(h);return;}
  bool open=wheel||Aiming||Key(KeyCode.Q);
  bool j=!open&&Key(KeyCode.Space),d=DashKey,m=Mouse;
  bool down=m&&!lastMouse;
    down|=!open&&SwordPressed;
  if(j&&!lastJump)jumpBuf=Buffer;
  // A press is consumed by a single combo update, including a rejected press.
  // Capture once. Evaluate against the move that owns this tick,
  // after the other press edges have been read, never against last frame.
  if(Edge135(lastDash,d,open))dashBuf=Buffer;
  if(!open&&down)PressSword();
  lastMouse=m;lastJump=j;lastDash=d;
  suppress=true;
  try{orig(h);}finally{suppress=false;}
 }
}
}
