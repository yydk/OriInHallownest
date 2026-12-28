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
   public float changed,trail;
   public bool boss;
   public string label,delta,title;
 }
 readonly Dictionary<HealthManager,Meter80> health80=new Dictionary<HealthManager,Meter80>();
 readonly List<Meter80> all80=new List<Meter80>(),near80=new List<Meter80>();
 readonly Rect[] placed80=new Rect[32];
 int barMode80=0;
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
 void Sample80(Meter80 b,int hp){
   if(hp==b.seen&&b.top>0)return;
   if(hp>b.top||hp>b.seen){
     b.top=Mathf.Max(b.top,hp);b.trail=hp;b.loss=0;
   }else if(hp<b.seen){
     if(Time.time-b.changed>.10f)b.loss=0;
     b.loss+=b.seen-hp;b.delta="−"+b.loss;
     b.trail=Mathf.Max(b.trail,b.seen);b.changed=Time.time;
   }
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
 void Bar80(Meter80 b,float x,float y,float w,float s){
   int hp=b.hp.hp;Sample80(b,hp);
   float age=Time.time-b.changed;
   float h=Mathf.Ceil(s*(b.boss?.0105f:.0065f)),edge=Mathf.Max(1,Mathf.Round(s/800));
   x=Mathf.Round(x);y=Mathf.Round(y);w=Mathf.Round(w);
   if(age>.14f)b.trail=Mathf.Lerp(b.seen,b.trail,Mathf.Exp(-Time.deltaTime*9));
   float left=x-w*.5f;
   Box(left-2*edge,y-2*edge,w+4*edge,h+4*edge,new Color(.02f,.035f,.075f,.93f));
   Box(left-edge,y-edge,w+edge*2,h+edge*2,new Color(.61f,.77f,.89f,.74f));
   Box(left,y,w,h,new Color(.085f,.095f,.16f,.98f));
   Box(left,y,w*Mathf.Clamp01(b.trail/b.top),h,new Color(1,.89f,.74f,.94f));
   float fill=w*hp/b.top;
   Box(left,y,fill,h,b.boss?new Color(.99f,.51f,.21f):new Color(.92f,.34f,.37f));
   Box(left,y,fill,Mathf.Max(edge,h*.32f),new Color(1,.90f,.78f,.5f));
   if(b.boss){
     for(int j=1;j<4;j++)Box(left+w*j*.25f,y,edge,h,new Color(0,0,0,.57f));
   }
   if(barMode80<2)return;
   float size=Mathf.Max(12,s*(b.boss?.021f:.016f));
   Vector2 line=new Vector2(x,y-size*.9f);
   Word(line+new Vector2(1,1),b.label,size,Color.black);
   Word(line,b.label,size,Color.white);
   if(b.loss>0&&age<.52f){
     var p=new Vector2(x+w*.5f+size*1.45f,y+size*(.12f-age*.9f));
     float fade=Mathf.Clamp01((.52f-age)*8);
     Word(p+Vector2.one,b.delta,size,Alpha(Color.black,fade));
     Word(p,b.delta,size,Alpha(new Color(1,.85f,.43f),fade));
   }
 }
 void EnemyHUD80(){
   if(barMode80==0||near80.Count==0||benchPose70)return;
   float s=Dim;int placed=0,boss=0;
   foreach(var b in near80){
     if(!Live80(b))continue;
     var bounds=b.shape.bounds;
     var p=ScreenPoint(bounds.center);
     if(p.x<0||p.x>DisplayWidth||p.y<0||p.y>Screen.height)continue;
     if(b.boss&&boss<4){
       Bar80(b,DisplayWidth*.5f,s*(.061f+.052f*boss++),s*.38f,s);continue;
     }
     if(placed>=placed80.Length)continue;
     float w=Mathf.Max(57,s*.088f),h=barMode80==2?Mathf.Max(22,s*.036f):s*.017f;
     float x=Mathf.Clamp(p.x,w*.61f,DisplayWidth-w*.61f);
     float y=Mathf.Min(Screen.height-s*.11f,ScreenPoint(new Vector2(bounds.center.x,bounds.max.y)).y-s*.017f);
     Rect r=new Rect(x-w*.54f,y-h,w*1.08f,h);
     for(int k=0;k<placed;k++)if(r.Overlaps(placed80[k])){r.y=placed80[k].y-h-1;k=-1;}
     if(r.y<2||boss>0&&r.y<s*(.045f+boss*.052f)&&Mathf.Abs(x-DisplayWidth*.5f)<s*.25f)continue;
     placed80[placed++]=r;Bar80(b,x,r.yMax,w,s);
   }
 }
}
}
