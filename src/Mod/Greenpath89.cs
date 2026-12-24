using UnityEngine;
using A89=HutongGames.PlayMaker.Actions;
using H89=On.HutongGames.PlayMaker.Actions;

namespace OriHall {
public partial class Bridge {
 const string Grove89="Fungus1_20_v02";
 const string Rebuke89="住手，你这粗鲁的小东西！离伟大的左特远点！别逼我拔出「生命终结者」！";
 // A high damage hit or a charm proc must not kill the King before
 // his normal encounter owns the death event. Arena copies are separate.
 static bool RescueIntro89(HealthManager hp){
   if(!hp||hp.name!="Giant Buzzer"||hp.gameObject.scene.name!=Grove89)return false;
   var f=FSMUtility.LocateFSM(hp.gameObject,"Big Buzzer");
   if(!f)return false;
   if(f.ActiveStateName=="Hanging")f.SendEvent("TAKE DAMAGE");
   var st=f.ActiveStateName;
   return st=="Hanging"||st=="Unfurl"||st!=null&&st.StartsWith("Intro ");
 }
 // The Greenpath rescue actor is replaced by a fresh conversation actor.
 // Wait for TALK FINISH, not p.zote (set at the start of the first page).
 void ZoteTalk89(H89.SendEventByName.orig_OnEnter orig,A89.SendEventByName action){
   var f=action.Fsm;
   var npc=enabledOri&&Practice&&action.sendEvent!=null&&action.sendEvent.Value=="TALK FINISH"&&
     f!=null&&f.Name=="Conversation Control"?f.FsmComponent:null;
   orig(action);
   if(npc==null||npc.gameObject.scene.name!=Grove89||Object70(npc.name)!="Zote Buzzer Convo"||
       !PlayerData.instance.zoteRescuedBuzzer||PlayerData.instance.zoteDead||npc==talk89)return;
   var control=FSMUtility.LocateFSM(npc.gameObject,"npc_control");
   var anim=npc.GetComponent<tk2dSpriteAnimator>();
   if(!anim||!control)return;
   talk89=npc;control89=control;actor89=anim;grumpy89=false;
   floor89=anim.transform.position.y;
   edgeL89=.8f;edgeR89=Mathf.Max(anim.transform.position.x+1,GameManager.instance.sceneWidth-.8f);floorStart105=anim.transform.position;
   // Keep the original layer-13 dialogue sensor and the dream target intact.
   // Only this child receives enemy hits. No DamageHero, loot or death effects.
   var obj=new GameObject("Ori | Zote sparring");obj.layer=11;
   obj.transform.SetParent(anim.transform,false);
   var scale=anim.transform.lossyScale;
   obj.transform.localScale=new Vector3(1/Mathf.Abs(scale.x),1/Mathf.Abs(scale.y),1);
   box89=obj.AddComponent<BoxCollider2D>();box89.isTrigger=true;box89.enabled=false;
   spar89=obj.AddComponent<HealthManager>();spar89.hp=Reserve89;
   voice89=anim.gameObject.AddComponent<AudioSource>();voice89.playOnAwake=false;voice89.spatialBlend=0;
   foreach(var state in npc.FsmStates)foreach(var a in state.Actions){
     var one=a as A89.AudioPlayerOneShotSingle;
     if(one!=null&&one.audioPlayer!=null&&one.audioPlayer.Value){
       var src=one.audioPlayer.Value.GetComponent<AudioSource>();
       if(src)voice89.outputAudioMixerGroup=src.outputAudioMixerGroup;
     }
   }
   foreach(var clip in Resources.FindObjectsOfTypeAll<AudioClip>()){
     if(clip.name=="Zote_battle_wound_02")cry89=clip;
     if(clip.name=="zote_land")land89=clip;
     if(clip.name=="zote_get_up")up89=clip;
   }
   readyAt89=voiceAt89=0;phase89=0;velocity89=Vector2.zero;Shape89(true);
 }
 const int Reserve89=1000000;
 PlayMakerFSM talk89,control89;
 tk2dSpriteAnimator actor89;
 AudioSource voice89;
 AudioClip cry89,land89,up89;
 HealthManager spar89;
 BoxCollider2D box89;
 bool grumpy89;
 float floor89,edgeL89,edgeR89,readyAt89,voiceAt89,standAt89;
 Vector2 velocity89;
 enum ZotePhase89{Idle,Air,Down,Rising}
 ZotePhase89 phase89;
 Vector2 floorStart105;
 readonly RaycastHit2D[] terrainZ105=new RaycastHit2D[12];
 bool SurfaceZ105(Vector2 p,Vector2 dir,float length,out float dist){
   int n=Physics2D.RaycastNonAlloc(p,dir,terrainZ105,length,1<<8);
   dist=float.PositiveInfinity;
   for(int i=0;i<n;i++){
     var hit=terrainZ105[i];
     if(!hit.collider||hit.collider.isTrigger||hit.distance<=0||Vector2.Dot(hit.normal,dir)>-.4f)continue;
     dist=Mathf.Min(dist,hit.distance);
   }
   return dist<=length;
 }
 // The sprite pivot is 1.4 units above its feet. Sweep the feet at the
 // current x, not against the height or width of the rescue platform.
 void AirZ105(){
   var at=actor89.transform.position;
   if(!actor89.IsPlaying("Fall"))actor89.PlayFromFrame("Fall",0);
   float remaining=Mathf.Min(.12f,Time.deltaTime);
   while(remaining>0){
     float dt=Mathf.Min(remaining,1f/100);remaining-=dt;
     float dx=velocity89.x*dt,dy=(velocity89.y-16*dt)*dt,d;
     velocity89.y-=32*dt;
     float side=Mathf.Sign(dx);
     if(at.x+dx<edgeL89||at.x+dx>edgeR89){
       at.x=Mathf.Clamp(at.x+dx,edgeL89,edgeR89);velocity89.x*=-.64f;Voice89(land89,.5f);
     }else if(dx!=0&&SurfaceZ105(new Vector2(at.x,at.y-.95f),Vector2.right*side,Mathf.Abs(dx)+.46f,out d)){
       // A solid obstacle blocks travel. Only the room limit reflects a hit.
       at.x+=side*Mathf.Max(0,d-.46f);velocity89.x=0;
     }else at.x+=dx;
     if(dy>0&&SurfaceZ105(new Vector2(at.x,at.y-.38f),Vector2.up,.5f+dy,out d)){
       dy=Mathf.Max(0,d-.5f);velocity89.y=0;
     }
     if(dy<=0&&SurfaceZ105(new Vector2(at.x,at.y-1.4f+.08f),Vector2.down,.08f-dy+.001f,out d)){
       at.y+=.08f-d;floor89=at.y;floorStart105=at;
     }else{
       at.y+=dy;
       if(at.y>0)continue;
       // A scene exit has no floor. Restore the last safe footing.
       at.x=floorStart105.x;at.y=floor89=floorStart105.y;
     }
     velocity89=Vector2.zero;phase89=ZotePhase89.Down;
     // Land contains bounce000..bounce005, including the actual rebound.
     actor89.PlayFromFrame("Land",0);Voice89(land89,.82f);
     readyAt89=Time.time+actor89.CurrentClip.Duration+.72f;
     break;
   }
   actor89.transform.position=at;
 }
 void Shape89(bool up){
   box89.size=up?new Vector2(1.24f,2.12f):new Vector2(1.69f,.93f);
   box89.offset=up?new Vector2(0,-.33f):new Vector2(.13f,-.93f);
 }
 bool CanSpar89(){
   if(!enabledOri||!actor89||!actor89.isActiveAndEnabled||!control89||!talk89||talk89.ActiveStateName!="Idle")return false;
   string st=control89.ActiveStateName;
   return phase89!=ZotePhase89.Idle?st=="Off":st=="Idle"||st=="In Range"||st=="In Range Turns";
 }
 void Voice89(AudioClip clip,float gain){
   if(voice89&&clip)voice89.PlayOneShot(clip,gain);
 }
 Skill zoteHit105=Skill.None;
 void HitZote89(HitInstance hit){
   if(!CanSpar89()||!box89.enabled||hit.DamageDealt<=0)return;
   int amount=Mathf.Clamp(Mathf.RoundToInt(hit.DamageDealt*hit.Multiplier),1,Reserve89/2);
   // Keep the HP delta for the current hit (harvest, bounce and skill VFX).
   // Restore on the next Update without ever entering HK's kill path.
   spar89.hp=Mathf.Max(1,spar89.hp-amount);
   if(hit.Source)FSMUtility.SendEventToGameObject(hit.Source,"HIT LANDED");
   if(hit.MagnitudeMultiplier==0&&(zoteHit105!=Skill.None||phase89!=ZotePhase89.Idle))return;
   if(phase89==ZotePhase89.Idle)control89.SendEvent("NPC CONTROL OFF");
   grumpy89=true;
   float rad=hit.GetActualDirection(spar89.transform)*Mathf.Deg2Rad;
   float strength=Mathf.Clamp(hit.MagnitudeMultiplier,.65f,1.7f);
   bool bash=hit.Source==powerSource&&hit.MagnitudeMultiplier>=1.49f&&hit.AttackType==AttackTypes.Spell;
   velocity89=new Vector2(Mathf.Cos(rad)*(bash?13:6.7f*strength),Mathf.Clamp(6.7f+Mathf.Sin(rad)*(bash?7:4),3,12.5f));
   // Preserve the sword and Bash exactly. Use the actual damage of this
   // strike (including upgrades), never the skill currently on the wheel.
   if(hit.Source==powerSource&&zoteHit105!=Skill.None&&zoteHit105!=Skill.Bash&&hit.MagnitudeMultiplier>0){
     float power=amount/(amount+24f);
     float horizontal=3f+10*power,lift=4.1f+7*power;
     switch(zoteHit105){
       case Skill.Smash:horizontal=12.2f+5*power;lift=10.2f+4*power;break;
       case Skill.Spike:case Skill.Blaze:horizontal=12+7*power;lift=10.7f+4*power;break;
       case Skill.Sentry:horizontal=2.6f+3*power;lift=3.4f+2.5f*power;break;
     }
     float dx=Mathf.Cos(rad);
     if(Mathf.Abs(dx)<.2f)dx=actor89.transform.position.x<Center.x?-1:1;
     velocity89=new Vector2(Mathf.Sign(dx)*horizontal*Mathf.Max(.7f,Mathf.Abs(dx)),lift+1.35f*Mathf.Sin(rad));
     if(phase89==ZotePhase89.Air&&actor89.transform.position.y>floor89+2)
       velocity89.y=Mathf.Min(velocity89.y,Mathf.Sqrt(Mathf.Max(0,64*(floor89+4-actor89.transform.position.y))));
   }
   if(Time.time>=voiceAt89){Voice89(cry89,.96f);voiceAt89=Time.time+.14f;}
   phase89=ZotePhase89.Air;Shape89(false);actor89.PlayFromFrame("Fall",0);
 }
 // Stepping out of the talk radius can issue a late Idle even with
 // npc_control Off. Leave all other actors and the conversation untouched.
 void PoseZ105(On.tk2dSpriteAnimator.orig_Play_tk2dSpriteAnimationClip_float_float orig,
     tk2dSpriteAnimator anim,tk2dSpriteAnimationClip clip,float time,float fps){
   if(phase89!=ZotePhase89.Idle&&anim==actor89&&clip!=null){
     string current=phase89==ZotePhase89.Air?"Fall":phase89==ZotePhase89.Down?"Land":"Stand";
     if(clip.name!=current){
       return;
     }
   }
   orig(anim,clip,time,fps);
 }
 void UpdateZote89(){
   if(!spar89||!box89||!actor89||!control89)return;
   spar89.hp=Reserve89;
   if(!enabledOri&&phase89!=ZotePhase89.Idle)RestoreZote89();
   bool active=CanSpar89();
   box89.enabled=active;
   if(!active||phase89==ZotePhase89.Idle||Time.deltaTime<=0)return;
   if(phase89==ZotePhase89.Air)AirZ105();
   else if(phase89==ZotePhase89.Down&&Time.time>=readyAt89){
     phase89=ZotePhase89.Rising;
     var clip=actor89.GetClipByName("Stand");
     actor89.Play(clip,0,clip.fps*.58f);Voice89(up89,.85f);
     standAt89=Time.time+clip.Duration/.58f;
   }else if(phase89==ZotePhase89.Rising&&Time.time>=standAt89)RestoreZote89();
 }
 void RestoreZote89(){
   var v=actor89.transform.position;v.y=floor89;actor89.transform.position=v;
   phase89=ZotePhase89.Idle;actor89.Play("Idle");Shape89(true);
   control89.SetState("Idle");
 }
}
}
