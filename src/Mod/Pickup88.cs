using System.Collections.Generic;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 const float GetDuration88=3.3666668f;
 Renderer templeActor88;
 PlayMakerFSM templeFilm88,templeLand88;
 float firstFrame88;
 bool started88,played88;
 void ResetTemple88(){
   Mask84(templeActor88,false);templeActor88=null;templeFilm88=templeLand88=null;
   started88=played88=false;
 }
 void BindTemple88(GameObject root){
   var sceneActor=root.transform.Find("Knight Get Fireball");
   if(!sceneActor)return;
   templeFilm88=FSMUtility.LocateFSM(sceneActor.gameObject,"Get Fireball");
   templeActor88=Actor84(templeFilm88,"Knight Cutscene Animator");
   if(templeActor88)templeLand88=FSMUtility.LocateFSM(templeActor88.gameObject,"Check Fall");
 }
 bool TempleFilm88(HeroController h){
   if(!templeFilm88||!templeActor88||!templeFilm88.gameObject.activeInHierarchy||h.cState.dead)return false;
   // The other FSM owns the ground contact, teleport, gate and wake-up.
   // Never expose its Knight material, including during the black transition.
   Mask84(templeActor88,true);
   string st=templeFilm88.ActiveStateName;
   string onLand=templeLand88?templeLand88.ActiveStateName:"";
   if(st!="Start"&&st!="Rumble"&&st!="Get"&&st!="Fall")return false;
   if(st=="Fall"&&onLand!="Fall"&&onLand!="Land")return false;
   if(!started88){firstFrame88=Time.time;started88=true;}
   // Three seconds of lift plus two of rumble. End S1-2511 at the
   // shaman's flash. Sample its full track once at its authored speed.
   float t=Time.time-firstFrame88-(5f-GetDuration88);
   bool falling=st=="Fall";
   string key=falling?(onLand=="Land"?"FallToCrouch":"FallLongLoop"):t<0?"FallIdle":"GetAbility";
   if(key=="GetAbility")played88=true;
   var foot=templeActor88.transform.position-Vector3.up*.82f;
   float clock=key=="GetAbility"?Mathf.Min(t,GetDuration88-.0001f):-1;
   rig.Draw(key,1,key=="FallIdle"||key=="FallLongLoop",Time.deltaTime,stage3D.ModelOrigin(foot),Scale,true,native,false,null,clock,null,0);
   liveLeaf=0;featherRig.Hide();blade.Hide();
   lumina.Draw(foot,native,Time.deltaTime,false);
   stage3D.Show(foot,templeActor88,false,Vector3.zero,lumina.BodyTexture);
   native.forceRenderingOff=true;
   return true;
 }
 sealed class RewardNotice88{
   public string label;
   public Texture2D icon;
 }
 readonly Queue<RewardNotice88> notices88=new Queue<RewardNotice88>();
 float toast88;
 void Notify105(string label,Texture2D icon){
   notices88.Enqueue(new RewardNotice88{label=label,icon=icon});
 }
 void ShardPickup88(int id){
   if(id<=0||id>=gems.Length||gems[id]==null||Reserved(id))return;
   foreach(var n in notices88)if(n.label==gems[id].name)return;
   Notify105(gems[id].name,gemTex[gems[id].tex]);
 }
 void TimeNotices88(){
   if(notices88.Count==0||Acquiring81||wheel||NativeBook84!=null&&NativeBook84.ActiveStateName!="Closed")return;
   if(!hero||!hero.acceptingInput||hero.controlReqlinquished||hero.cState.transitioning||GameManager.instance.isPaused)return;
   // Count visible time only. A shop, the charm banner or the Wings card
   // can still be on screen at the instant the shard enters the collection.
   toast88+=Time.unscaledDeltaTime;
   if(toast88>=3.15f){notices88.Dequeue();toast88=0;return;}
 }
 void DrawNotices88(){
   if(notices88.Count==0||Acquiring81||wheel||NativeBook84!=null&&NativeBook84.ActiveStateName!="Closed")return;
   var entry=notices88.Peek();
   float a=Mathf.Clamp01(Mathf.Min((toast88-.26f)/.19f,(3.15f-toast88)/.46f));
   if(a<=0)return;
   float s=Dim;var p=new Vector2(Mathf.Max(0,DisplayWidth-Screen.width)*.5f+s*.125f,Screen.height-s*.172f);
   string text=entry.label;
   var label=p+Vector2.right*s*(.065f+.014f*text.Length);
   if(entry.icon){
     Mark(icons[17],p,s*.166f,Alpha(navy,.92f*a));
     Mark(entry.icon,p,s*.087f,Alpha(Color.white,a));
   }
   Word(label+new Vector2(1,1),text,s*.028f,Alpha(Color.black,a));
   Word(label,text,s*.028f,Alpha(pearl,a));
 }
}
}
