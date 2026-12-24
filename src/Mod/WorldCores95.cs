using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using H95=On.HutongGames.PlayMaker.Actions;
using A95=HutongGames.PlayMaker.Actions;
namespace OriHall {
public partial class Bridge {
 readonly Texture2D[] coreArt95=new Texture2D[2];
 readonly Sprite[] corePic95=new Sprite[2];
 bool coreFail95;
 bool CoreSession103{get{return Practice&&(!journey70||loaded70);}}
 bool CoreRoute95{get{return enabledOri&&CoreSession103;}}
 Texture2D CoreTexture95(bool blue){
   int id=blue?1:0;
   if(coreFail95)return null;
   if(coreArt95[id])return coreArt95[id];
   try{
     using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"core95.bin")))){
       if(System.Text.Encoding.ASCII.GetString(r.ReadBytes(8))!="OriCore5")throw new InvalidDataException("core header");
       for(int i=0;i<2;i++){
         int key=r.ReadInt32(),w=r.ReadInt32();
         if(w!=256||key!=(i==0?283:190))throw new InvalidDataException("core texture");
         var t=new Texture2D(w,w,TextureFormat.DXT5,false);
         t.name=i==0?"lifeCellPickup":"energyContainerPickupLarge";t.wrapMode=TextureWrapMode.Clamp;
         t.LoadRawTextureData(r.ReadBytes(w*w));t.Apply(false,true);coreArt95[i]=t;
         var s=Sprite.Create(t,new Rect(0,0,w,w),Vector2.one*.5f,w/1.55f,0,SpriteMeshType.FullRect);
         s.name="Ori "+t.name;corePic95[i]=s;
       }
     }
   }catch(Exception ex){Note("core95 load "+ex.Message);coreFail95=true;return null;}
   return coreArt95[id];
 }
 // A mask's colour is decided by the NEXT reward on this route, including
 // masks that fill in the remaining energy upgrades. Preview is read-only.
 static int Masks95(PlayerData p){return Mathf.Clamp((p.maxHealthBase-5)*4+Mathf.Clamp(p.heartPieces,0,4),0,16);}
 int BlueMasks95(int masks){return Growth81?masks/5:(masks*6+8)/16;}
 bool Blue95(bool vessel){
   return IsBlue105(PlayerData.instance,vessel);
 }
 string CoreText95(string key){
   bool vessel=key.StartsWith("SHOP_DESC_SOULORBS_")||key=="INV_NAME_SOULORBS_1";
   bool mask=key.StartsWith("SHOP_DESC_HEARTPIECE_")||key=="INV_NAME_HEARTPIECE_1";
   if(!vessel&&!mask||!CoreRoute95||UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="Room_shop")return null;
   bool blue=Blue95(vessel);
   if(key.StartsWith("INV_NAME_"))return (blue?"能量核心":"生命核心")+(Knight105&&Growth81?"碎片":"");
   if(MaxRoute105)return (blue?"能量":"生命")+"上限已满，不能再增加了。购买后仍计入收集进度。";
   if(Knight105&&Growth81)return blue?"每集齐三枚能量核心碎片，能量上限增加一格。":"每集齐四枚生命核心碎片，生命上限增加一格。";
   return blue?"凝聚着精灵之光的核心。取得时，奥日的能量上限增加一格，并回满能量。":"蕴藏着森林生机的核心。取得时，奥日的生命上限增加一格，并回满生命。";
 }
 sealed class GemView95 {
   public SpriteRenderer sr;public Sprite original;
   public Vector3 scale;public bool vessel,shop;public MeshRenderer glow;
   public int color=-1;
 }
 readonly List<GemView95> views95=new List<GemView95>();
 void AddView95(SpriteRenderer r,bool vessel,bool shop){
   if(!r||!r.sprite||!CoreSession103)return;
   for(int k=0;k<views95.Count;k++)if(views95[k].sr==r){RefreshCore95(views95[k]);return;}
   var v=new GemView95{sr=r,original=r.sprite,scale=r.transform.localScale,vessel=vessel,shop=shop};
   views95.Add(v);RefreshCore95(v);
 }
 void RefreshCore95(GemView95 v){
   var sr=v.sr;
   if(!sr)return;
   int ix=CoreRoute95&&CoreTexture95(false)?(Blue95(v.vessel)?1:0):-1;
   if(ix==v.color&&(ix<0||sr.sprite==corePic95[ix]))return;
   v.color=ix;
   sr.sprite=ix<0?v.original:corePic95[ix];
   if(ix<0){
     sr.transform.localScale=v.scale;
     if(v.glow)Destroy(v.glow.gameObject);v.glow=null;return;
   }
   // Match visible diameters. The energy texture has a wider transparent border.
   float factor=v.shop?(ix==1?2.08f:1.2f):(ix==1?2.02f:1.05f);
   sr.transform.localScale=Vector3.one*(factor/Mathf.Max(.01f,Mathf.Abs(sr.transform.parent.lossyScale.x)));
   if(LoadLights82()){
     if(!v.glow){
       v.glow=Ray82(sr.transform,0,3.45f,Color.white);
       v.glow.gameObject.layer=sr.gameObject.layer;
       v.glow.sortingLayerID=sr.sortingLayerID;v.glow.sortingOrder=sr.sortingOrder-1;
       v.glow.transform.localPosition=Vector3.forward*.012f;
     }
     var prop=new MaterialPropertyBlock();
     prop.SetColor("_TintColor",ix==1?new Color(.055f,.36f,.86f,.72f):new Color(.33f,.73f,.04f,.69f));
     v.glow.SetPropertyBlock(prop);
   }
 }
 sealed class CoreControl95{
   public PlayMakerFSM f;
   public HutongGames.PlayMaker.FsmState state;
   public HutongGames.PlayMaker.FsmStateAction[] all,only;
   public bool active,nest;
   public void Swap(bool on){
     if(on==active)return;
     state.Actions=on?only:all;
     active=on;
   }
 }
 readonly List<CoreControl95> controls95=new List<CoreControl95>();
 void TickCore95(){
   RefreshPickups97(false);MaskPieces103();
   for(int i=controls95.Count-1;i>=0;i--){
     var c=controls95[i];if(!c.f){controls95.RemoveAt(i);continue;}
     c.Swap(CoreRoute95);
   }
   for(int i=views95.Count-1;i>=0;i--){
     var v=views95[i];if(!v.sr){views95.RemoveAt(i);continue;}
     RefreshCore95(v);
     if(v.glow&&v.sr.gameObject.activeInHierarchy){
       v.glow.enabled=v.sr.enabled&&!v.sr.forceRenderingOff&&v.sr.color.a>.14f;
       v.glow.transform.localScale=Vector3.one*(v.color==1?.54f:1f)*((v.shop?3.35f:3.65f)+.25f*Mathf.Sin(3.7f*Time.time));
     }
   }
 }
 static bool Fragment95(string fsm){return fsm=="Heart Container Control"||fsm=="Vessel Fragment Control";}
 void RegisterCore95(H95.Trigger2dEventLayer.orig_OnEnter orig,A95.Trigger2dEventLayer a){
   if(a.Fsm!=null)TrackPickup97(a.Owner,a.Fsm.Name);
   if(CoreSession103&&a.Fsm!=null&&Fragment95(a.Fsm.Name)&&a.State.Name=="Idle"&&a.Owner){
     // PlayMaker continues iterating the current array even after SetState.
     // Limit only this object's Get array BEFORE its trigger can fire.
     var component=a.Fsm.FsmComponent;
     var state=a.Fsm.GetState("Get");
     var first=state!=null&&state.Actions.Length>0?state.Actions[0] as A95.SetPlayerDataBool:null;
     bool nest=first!=null&&first.boolName.Value=="vesselFragStagNest"&&a.Fsm.Name=="Vessel Fragment Control";
     int sound=nest?1:0;
     if(state!=null&&state.Actions.Length>sound&&state.Actions[sound] is A95.AudioStop&&
        a.Fsm.GetState("Activated")!=null&&(nest||component.FsmVariables.FindFsmBool("Activated")!=null&&
        a.Owner.GetComponent<PersistentBoolItem>())&&!controls95.Exists(c=>c.f==component)){
       var control=new CoreControl95{f=component,state=state,nest=nest,all=state.Actions,only=new[]{state.Actions[sound]}};
       controls95.Add(control);control.Swap(CoreRoute95);
     }
     bool vessel=a.Fsm.Name=="Vessel Fragment Control";
     foreach(var r in a.Owner.GetComponentsInChildren<SpriteRenderer>(true))
       if(r.name.StartsWith("Sprite"))AddView95(r,vessel,false);
   }
   orig(a);
 }
 void GiveCore95(bool vessel,bool instant){
   var p=PlayerData.instance;var gm=GameManager.instance;
   bool blue=Blue95(vessel);
   if(vessel){
     p.SetBool("vesselFragmentCollected",true);
     gm.StoryRecord_soulPiece();
     int n=p.vesselFragments+1;
     p.SetInt("vesselFragments",n>=3?0:n);
     if(n>=3&&p.MPReserveMax<p.MPReserveCap){p.AddToMaxMPReserve(33);gm.StoryRecord_maxSoulUp();}
   }else{
     p.SetBool("heartPieceCollected",true);
     gm.StoryRecord_heartPiece();
     int n=p.heartPieces+1;
     p.SetInt("heartPieces",n>=4?0:n);
     if(n>=4&&p.maxHealthBase<p.maxHealthCap){p.AddToMaxHealth(1);gm.StoryRecord_maxHealthUp();}
   }
   // Both counters already have their final values, even on a rollover.
   // Queue the existing single Ori effect now. Its motor waits for real ground.
   if(portable102)CoreNotice105(p,vessel,blue);
   if(journey70&&growthReady81)Sync83(p,false,true);
   else if(!journey70&&kitReady)QueueCell93(vessel,(vessel^Has(5))?energy:Life);
   Changed103();
 }
 // In 1.5.78 AudioStop is the first action in both map Get states. Preserve
 // all entrance conditions and persistent IDs, leave before the control lock,
 // gravity change, knight animation, sound, shake or fragment UI can run.
 void TakeMap95(H95.AudioStop.orig_OnEnter orig,A95.AudioStop a){
   if(SoulPickup96(a)){orig(a);return;}
   if(!CoreRoute95||a.Fsm==null||!Fragment95(a.Fsm.Name)||a.State.Name!="Get"||!a.Owner){orig(a);return;}
   var f=a.Fsm.FsmComponent;var activated=f.FsmVariables.FindFsmBool("Activated");
   var save=a.Owner.GetComponent<PersistentBoolItem>();
   var entry=controls95.Find(c=>c.f==f&&c.active);
   if(entry==null){orig(a);return;}
   if(entry.nest){
     // Stag Nest persists through a global flag, without a PersistentBoolItem.
     if(!PlayerData.instance.vesselFragStagNest){
       PlayerData.instance.SetBool("vesselFragStagNest",true);
       GiveCore95(true,false);
     }
   }else if(activated!=null&&save&&!activated.Value){
     activated.Value=true;save.SaveState();
     GiveCore95(a.Fsm.Name=="Vessel Fragment Control",false);
   }
   f.SetState("Activated");
 }
 void QuietHealth96(H95.Tk2dPlayAnimationWithEvents.orig_OnEnter orig,A95.Tk2dPlayAnimationWithEvents a){
   if(enabledOri&&ready&&hero&&a.Fsm!=null&&a.Fsm.Name=="health_display"&&
      (a.State.Name=="Break?"||a.State.Name=="Heal?"||a.State.Name=="Max Heal Anim")){
     a.Finish();
     if(a.animationCompleteEvent!=null)a.Fsm.Event(a.animationCompleteEvent);
     return;
   }
   orig(a);
 }
 SpriteRenderer[] maskParts103;
 void MaskPieces103(bool clear=false){
   if(maskParts103==null||maskParts103.Length==0||!maskParts103[0]){
     if(clear||!nativeHudCamera115)return;
     var owner=nativeHudCamera115.Find("Inventory/Inv/Inv_Items/Heart Pieces");
     if(!owner)return;
     maskParts103=owner.GetComponentsInChildren<SpriteRenderer>(true);
   }
   foreach(var r in maskParts103)if(r&&r.name.StartsWith("Pieces "))r.forceRenderingOff=!clear&&enabledOri;
 }
 void Orb103(On.InvVesselFragments.orig_OnEnable orig,InvVesselFragments v){
   orig(v);if(!enabledOri)return;
   if(v.self)v.self.sprite=v.backboardSprite;
   if(v.piece1)v.piece1.sprite=v.emptySprite;
   if(v.piece2)v.piece2.sprite=v.emptySprite;
   if(v.full)v.full.sprite=v.emptySprite;
 }
 void TakeInstant95(H95.CreateObject.orig_OnEnter orig,A95.CreateObject a){
   var prefab=a.gameObject==null?null:a.gameObject.Value;
   // This emitter is spawned outside Hud Canvas/Health, even with all
   // masks hidden. Only suppress the health display's cosmetic clone.
   if(enabledOri&&ready&&hero&&prefab&&prefab.name=="HP Up Particles"&&a.Fsm!=null&&a.Fsm.Name=="health_display"){
     a.Finish();return;
   }
   if(!CoreRoute95||!prefab||prefab.name!="Heart Piece Instant"&&prefab.name!="Vessel Fragment Instant"){orig(a);return;}
   // The normal sale skips the region's Regain Control state. In vanilla
   // that work belongs to the last frame of the fragment UI we replace.
   var region=a.Fsm!=null&&a.Fsm.Name=="Confirm Control"?GameObject.Find("Shop Region"):null;
   var owner=region?FSMUtility.LocateFSM(region,"Shop Region"):null;
   bool shopping=owner&&owner.ActiveStateName=="Shop Up"&&hero&&hero.controlReqlinquished;
   // The Seer also delegates control restoration to the vanilla fragment UI.
   // Finish her dialogue normally. Leave all reward flags and text to her FSM.
   var conversation=a.Fsm!=null&&a.Fsm.Name=="Conversation Control"&&a.Owner&&a.Owner.name=="Dream Moth"&&
     (a.State.Name=="Get Vessel Frag"||a.State.Name=="Get Mask Frag")?a.Fsm.FsmComponent:null;
   if(conversation)owner=FSMUtility.LocateFSM(a.Owner,"npc_control");
   bool locked=hero&&hero.controlReqlinquished&&(shopping||conversation&&owner);
   GiveCore95(prefab.name=="Vessel Fragment Instant",true);a.Finish();
   if(locked)StartCoroutine(LeaveReward95(owner,hero,conversation));
 }
 System.Collections.IEnumerator LeaveReward95(PlayMakerFSM owner,HeroController buyer,PlayMakerFSM conversation){
   // Let the original sale or dialogue close before invoking its own release path.
   yield return null;
   if(conversation){
     float until=Time.unscaledTime+1.5f;
     while(conversation&&conversation.ActiveStateName!="Idle"&&Time.unscaledTime<until)yield return null;
   }
   if(!owner||!owner.isActiveAndEnabled||!buyer||buyer!=hero||!buyer.controlReqlinquished||
      buyer.cState.transitioning||buyer.cState.dead||buyer.cState.hazardDeath||buyer.cState.hazardRespawning||
      !PlayerData.instance.disablePause)yield break;
   string state=conversation?"Convo End":"Regain Control";
   if(owner.Fsm.GetState(state)!=null)owner.SetState(state);
 }
 // Scene switches often set Activated on the item FSM rather than
 // PlayerData. Allow the whole trigger chain to finish before saving.
 void Activated103(H95.SetBoolValue.orig_OnEnter orig,A95.SetBoolValue a){
   if(journey70&&loaded70&&!writing70&&a.boolVariable!=null&&a.boolVariable.Name=="Activated"&&
      !a.boolVariable.Value&&a.boolValue.Value&&a.Owner){
     var item=a.Owner.GetComponent<PersistentBoolItem>();
     if(item&&!item.semiPersistent)Changed103();
   }
   orig(a);
 }
 void InstallCores95(){
   H95.SetBoolValue.OnEnter+=Activated103;
   On.AreaTitleController.DoPlay+=ReadyArea98;
   On.AreaTitleController.VisitPause+=Revisit97;
   H95.SetPlayerDataBool.OnEnter+=BenchState96;
   H95.Tk2dPlayAnimationWithEvents.OnEnter+=QuietHealth96;
   H95.Trigger2dEvent.OnEnter+=ArmSoul96;
   H95.AudioStop.OnEnter+=TakeMap95;
   On.InvVesselFragments.OnEnable+=Orb103;
   H95.Trigger2dEventLayer.OnEnter+=RegisterCore95;
   H95.CreateObject.OnEnter+=TakeInstant95;
 }
 void ReleaseCores95(){
   On.AreaTitleController.DoPlay-=ReadyArea98;
   On.AreaTitleController.VisitPause-=Revisit97;
   RefreshPickups97(true);
   foreach(var c in controls95)if(c.f)c.Swap(false);
   controls95.Clear();
   H95.SetBoolValue.OnEnter-=Activated103;
   H95.SetPlayerDataBool.OnEnter-=BenchState96;
   H95.Tk2dPlayAnimationWithEvents.OnEnter-=QuietHealth96;
   H95.Trigger2dEvent.OnEnter-=ArmSoul96;
   H95.AudioStop.OnEnter-=TakeMap95;
   On.InvVesselFragments.OnEnable-=Orb103;MaskPieces103(true);
   H95.Trigger2dEventLayer.OnEnter-=RegisterCore95;
   H95.CreateObject.OnEnter-=TakeInstant95;
   foreach(var v in views95)if(v.sr){
     v.sr.sprite=v.original;v.sr.transform.localScale=v.scale;
     if(v.glow)Destroy(v.glow.gameObject);
   }
   views95.Clear();
   foreach(var s in corePic95)if(s)Destroy(s);
   foreach(var t in coreArt95)if(t)Destroy(t);
 }
}
}
