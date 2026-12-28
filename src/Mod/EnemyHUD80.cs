using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Lifetime follows HealthManager, not the renderer or the current attack.
 // Observe native HP after difficulty scaling; don't touch enemy state.
 sealed class Meter80 {
   public HealthManager hp;
   public Collider2D shape;
   public Renderer view;
   public tk2dSprite sprite;
   public int top,seen,loss;
   public float changed,fillFrom,trailFrom;
   public float touched=-10,appeared=-10;
   public int lastDrawn=-1;
   public float opacity,lastFrame,holdUntil,drainStart;
   public bool boss;
   public string label,delta,title;
 }
 readonly Dictionary<HealthManager,Meter80> health80=new Dictionary<HealthManager,Meter80>();
 readonly List<Meter80> all80=new List<Meter80>(),near80=new List<Meter80>();
 readonly Rect[] placed80=new Rect[32];
 int barMode80=1,drawIndex152,previousMode152;
 float scan80;
 void Register80(HealthManager h){
   if(h==null||health80.ContainsKey(h)||!enabledOri)return;
   // The same Mantis Lord transform carries two HealthManagers. HitTaker
   // dispatches to the first responder, so never show a second, stale bar.
   if(h.GetComponent<HealthManager>()!=h)return;
   string name=Object70(h.name);
   if(excludedNames70.Contains(name)||name.StartsWith("Corpse ")||name=="Head"||name=="Cap Hit"||name=="Shell")return;
   var shape=h.GetComponent<Collider2D>();
   var view=h.GetComponent<Renderer>();
   if(view==null||shape==null||h.gameObject.layer!=11&&h.gameObject.layer!=19)return;
   string title;bool boss=title80.TryGetValue(name,out title);
   string scene=h.gameObject.scene.name??"";
   if(scene.StartsWith("Room_Colosseum")&&name!="Lancer"&&name!="Lobster")boss=false;
   if(boss&&name.StartsWith("Mantis Lord"))title=scene=="GG_Mantis_Lords_V"?"战斗姐妹":"螳螂领主";
   var b=new Meter80{hp=h,shape=shape,view=view,sprite=h.GetComponent<tk2dSprite>(),boss=boss,title=title};
   health80.Add(h,b);all80.Add(b);
 }
 void ScaleMeter80(HealthManager hp,float ratio){
   Meter80 b;
   if(!health80.TryGetValue(hp,out b)||b.top==0)return;
   b.top=Mathf.Max(hp.hp,Mathf.RoundToInt(b.top*ratio));
   b.loss=0;b.seen=0;Sample80(b,hp.hp);
 }
 static void Reveal152(Meter80 b,float now){
   float previous=Mathf.Clamp01((1.4f-(now-b.touched))*5);
   b.appeared=Mathf.Max(b.appeared,now-previous*.1f);
   b.touched=now;
 }
 static float Elapsed152(Meter80 b,float age){
   if(!b.boss)return age;
   // BossHealthbar2 waits for half a second on the gameplay clock.
   // The draining part then follows the unscaled HUD clock.
   float after=Time.time-b.holdUntil;
   if(after<=0)return 0;
   if(b.drainStart<0)b.drainStart=Time.unscaledTime-Mathf.Min(after,Mathf.Max(0,age-.5f));
   return .5f+Mathf.Max(0,Time.unscaledTime-b.drainStart);
 }
 void Sample80(Meter80 b,int hp){
   if(hp<=0||hp==b.seen&&b.top>0)return;
   float now=Time.unscaledTime;
   if(hp>b.top||hp>b.seen){
     b.top=Mathf.Max(b.top,hp);
     b.fillFrom=b.trailFrom=(float)hp/b.top;
     b.loss=0;
   }else{
     float age=now-b.changed;
     Values152(b,Elapsed152(b,age),out b.fillFrom,out b.trailFrom);
     if(age>.10f)b.loss=0;
     b.loss+=b.seen-hp;b.delta="−"+b.loss;
   }
   b.holdUntil=Time.time+.5f;b.drainStart=-1;b.changed=now;Reveal152(b,now);
   b.seen=hp;b.label=(b.boss?b.title+"   ":"")+hp+" / "+b.top;
 }
 void BeforeHit80(GameObject go){
   var hp=go.GetComponentInParent<HealthManager>();
   if(hp==null||hp.hp<=0)return;
   Meter80 b;
   if(!health80.ContainsKey(hp))Register80(hp);
   if(health80.TryGetValue(hp,out b))Sample80(b,hp.hp);
 }
 static bool Live80(Meter80 b){
   if(b.shape==null||!b.shape.enabled||b.view==null||!b.view.enabled||b.view.forceRenderingOff||
      b.sprite!=null&&b.sprite.color.a<.06f||!CombatActive80(b.hp)||PassiveMantis147(b.hp))return false;
   var body=b.shape.attachedRigidbody;
   return body==null||body.simulated;
 }
 readonly Collider2D[] meterContacts80=new Collider2D[256];
 float nextDiscover80;
 void HealthUpdate80(){
   if(Time.unscaledTime<scan80)return;
   scan80=Time.unscaledTime+.105f;
   near80.Clear();var cam=Camera.main;
   // Some pooled bodies or additive-room spawns are already running before
   // the gameplay camera comes up. Refresh just the play area, without a
   // per-frame FindObjectsOfType or dependence on scene handle sign.
   if(cam!=null&&enabledOri&&barMode80!=0&&Time.unscaledTime>=nextDiscover80){
     nextDiscover80=Time.unscaledTime+.35f;
     float h=Mathf.Max(22,cam.orthographicSize*2.4f);
     int n=Physics2D.OverlapBoxNonAlloc(cam.transform.position,new Vector2(h*cam.aspect,h),0,meterContacts80,(1<<11)|(1<<19));
     for(int k=0;k<n;k++){
       var c=meterContacts80[k];
       if(c!=null)Register80(c.GetComponent<HealthManager>());
       meterContacts80[k]=null;
     }
   }
   for(int j=all80.Count-1;j>=0;j--){
     var b=all80[j];
     if(b.hp==null){health80.Remove(b.hp);all80.RemoveAt(j);continue;}
     if(cam==null||!enabledOri||barMode80==0||!b.hp.gameObject.activeInHierarchy)continue;
     var v=cam.WorldToViewportPoint(b.hp.transform.position);
     if(v.z<=0||v.x<-.12f||v.x>1.12f||v.y<-.22f||v.y>1.25f||!Live80(b))continue;
     Sample80(b,b.hp.hp);near80.Add(b);
   }
 }
 void Bar80(Meter80 b,float x,float y,float w,float s,float alpha){
   float age=Time.unscaledTime-b.changed,fill,trail;
   Values152(b,Elapsed152(b,age),out fill,out trail);
   Art152(b.boss,x,y,w,fill,trail,alpha);
   if(barMode80<2)return;
   float size=Mathf.Max(12,s*(b.boss?.021f:.016f));
   var line=b.boss?new Vector2(x+w*.00366f,y+w*.03088f):new Vector2(x,y-w*.066f-size*.61f);
   Word(line+Vector2.one,b.label,size,Alpha(Color.black,alpha));
   Word(line,b.label,size,Alpha(Color.white,alpha));
   if(b.loss>0&&age<.52f){
     float dx=w*.5f+size*1.45f;
     float tx=x+dx+size*1.45f>DisplayWidth?x-dx:x+dx;
     var p=new Vector2(tx,Mathf.Max(.6f*size,y+size*(.12f-age*.9f)));
     float fade=alpha*Mathf.Clamp01((.52f-age)*8);
     Word(p+Vector2.one,b.delta,size,Alpha(Color.black,fade));
     Word(p,b.delta,size,Alpha(new Color(1,.85f,.43f),fade));
   }
 }
 void EnemyHUD80(){
   if(previousMode152!=barMode80){drawIndex152++;previousMode152=barMode80;}
   drawIndex152++;
   if(barMode80==0||near80.Count==0||benchPose70||!LoadBars152())return;
   float s=Dim,now=Time.unscaledTime,cx=DisplayWidth*.5f;
   float wide=Mathf.Min(s*1.08f,DisplayWidth*.82f),step=Mathf.Max(32,s*.069f);
   int placed=0,boss=0;
   // Reserve the entire top stack before placing floating bars, regardless
   // of enemy discovery order. Keep the existing fight/arena predicates.
   foreach(var b in near80){
     if(!b.boss||!Live80(b)||b.hp.hp<=0)continue;
     var p=ScreenPoint(b.shape.bounds.center);
     bool inside=p.x>=0&&p.x<=DisplayWidth&&p.y>=0&&p.y<=Screen.height;
     bool fresh=b.lastDrawn!=drawIndex152-1;
     if(!inside&&fresh)continue;
     // showBar and hideBar both use linear tangents (1s in / .2s out).
     // A dead, inactive or passive arena body is still removed immediately.
     if(fresh)b.opacity=0;
     else b.opacity=Mathf.Clamp01(b.opacity+(now-b.lastFrame)*(inside?1:-5));
     b.lastFrame=now;b.lastDrawn=drawIndex152;
     if(!inside&&b.opacity<=0)continue;
     Sample80(b,b.hp.hp);
     Bar80(b,cx,s*.0625f+step*boss,wide,s,b.opacity);
     if(++boss==4)break;
   }
   float reserved=s*.0625f+(boss-1)*step+wide*(barMode80==2?.05f:.027f);
   foreach(var b in near80){
     if(b.boss||!Live80(b)||b.hp.hp<=0)continue;
     var bounds=b.shape.bounds;
     var p=ScreenPoint(bounds.center);
     if(p.x<0||p.x>DisplayWidth||p.y<0||p.y>Screen.height)continue;
     Sample80(b,b.hp.hp);
     if(b.lastDrawn!=drawIndex152-1)Reveal152(b,now);
     b.lastDrawn=drawIndex152;
     float alpha=barMode80==2?1:Mathf.Clamp01(Mathf.Min((now-b.appeared)*10,(1.4f-(now-b.touched))*5));
     if(alpha<=0)continue;
     float w=Mathf.Max(64,s*.105f);
     float h=w*.158f+(barMode80==2?Mathf.Max(12,s*.016f)*1.25f:0);
     float x=Mathf.Clamp(p.x,w*.55f,DisplayWidth-w*.55f);
     float bottom=Mathf.Min(Screen.height-s*.11f,ScreenPoint(new Vector2(bounds.center.x,bounds.max.y)).y-s*.009f);
     Rect r=new Rect(x-w*.51f,bottom-h,w*1.02f,h);
     for(int k=0;k<placed;k++)if(r.Overlaps(placed80[k])){r.y=placed80[k].y-h-1;k=-1;}
     if(r.y<2||boss>0&&r.y<reserved&&Mathf.Abs(x-cx)<wide*.5f+w*.5f)continue;
     placed80[placed++]=r;Bar80(b,x,r.yMax-w*.079f,w,s,alpha);
     if(placed==placed80.Length)break;
   }
 }
}
}
