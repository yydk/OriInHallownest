using UnityEngine;
using System.Collections.Generic;
namespace OriHall{
internal sealed partial class SpiritLight{
 float slashLife,slashBorn;
 Vector2 slashOrigin;
 int slashType,slashSign;
 static readonly int[] hammerRoot={3506,3577,4477,3711,3712,3412,3578,3566,4477,4478};
 public void SmashTrail(int kind,Vector2 start,int dir){
   float size=kind==9?1.35f:kind==2||kind==8?.88f:kind==4?1.02f:kind==3?.9f:1.06f;
   // Ground slam's timeline contains an 83 ms wind-up before the first trail.
   // UpSwipe is authored at the rig origin. Compensate for the hand-to-head delay in the render pass.
   Effect(hammerRoot[kind],start,dir,size,kind<3||kind>=8?-.9f:-1000,kind==9?.116f:kind==4?-.022f:.014f,kind==0?.71f:kind==4?.79f:1);
   if(kind==9)kind=2;
   slashType=kind;slashSign=dir;slashBorn=Time.time-.014f;slashOrigin=start;
   slashLife=strokes[kind].seconds+Mathf.Min(.30f,strokes[kind].life);
 }
 void RenderSmash(){
   if(slashLife<=0||MoonOn)return;
   float t=time-slashBorn;
   if(t>slashLife){slashLife=0;return;}
   var stroke=strokes[slashType];bool big=slashType==2||slashType==8;
   Vector2 pos=slashOrigin-foot;
   float size=big?1.59f:slashType==3||slashType==4?.88f:1.06f;
   size*=Bridge.Size85;
   float width=stroke.width*Bridge.Size85*(big?.58f:.4f);
   float fade=Mathf.Min(stroke.life*.50f,.26f);
   float end=Mathf.Clamp01(t/stroke.seconds);
   Vector2 last=Vector2.zero,lastSide=Vector2.zero;
   float lf=0;
   Color aura=new Color(.105f,.53f,1),hot=new Color(.26f,.94f,1);
   for(int i=0;i<=N;i++){
     float f=i/(float)N;if(f>end)break;
     Vector2 d=stroke.points[i];d.x*=slashSign;
     Vector2 p=pos+d*size;
     bool floor=slashType<4||slashType==8;
     Vector2 tangent=stroke.points[Mathf.Min(i+1,N)]-stroke.points[Mathf.Max(i-1,0)];
     var normal=new Vector2(-tangent.y,tangent.x*slashSign).normalized;
     float strength=Mathf.Clamp01(1-(t-stroke.seconds*f)/fade);
     strength*=strength*Mathf.Clamp01(f*9)*Mathf.Clamp01((1.05f-f)*5);
     strength*=Mathf.SmoothStep(0,1,Mathf.Clamp01((end-f)*9));
     if(floor)strength*=Mathf.Clamp01(p.y+.49f);
     Vector2 side=normal*width*Mathf.Clamp01(.23f+.87f*strength);
     if(i>0&&strength>.002f){
       float u=f-1f/N;
       Quad(last-lastSide,last+lastSide,p+side,p-side,FadeColor(aura,lf*.72f),FadeColor(aura,strength*.72f),24,u,.005f,f,.995f);
       Quad(last-lastSide*.74f,last+lastSide*.74f,p+side*.74f,p-side*.74f,FadeColor(hot,lf*.36f),FadeColor(hot,strength*.36f),0,.47f,0,.53f,1);
       Quad(last-lastSide*.22f,last+lastSide*.22f,p+side*.22f,p-side*.22f,FadeColor(Color.white,lf*.76f),FadeColor(Color.white,strength*.76f),0,.47f,0,.53f,1);
       if(i%2==0)Glow(p,2.65f,2.65f,FadeColor(aura,strength*.34f));
     }
     lf=strength;last=p;lastSide=side;
   }
 }
 public void Tile(Vector2 pt,float radius,float height,float a,Color c,float opacity,int tex,int id,int grid){
   Vector2 along=new Vector2(Mathf.Cos(a),Mathf.Sin(a));Vector2 x=along*radius,y=new Vector2(-along.y,along.x)*height;
   Vector2 p=pt-foot;
   var tint=FadeColor(c,opacity);float u=(id%grid)/(float)grid,v=(id/grid)/(float)grid;
   Quad(p-x-y,p-x+y,p+x+y,p+x-y,tint,tint,tex,u+.004f,v+.004f,u+1f/grid-.004f,v+1f/grid-.004f);
 }
}
public partial class Bridge{
 sealed class WaveFront{
   public Vector2 at;public int dir,count;
   public float timer;public HashSet<int> hits;
 }
 struct FlashFX{public Vector2 p;public Skill type;public float born,r,life;}
 struct Crystal{public Vector2 at;public float born,scale;public int tile,dir;}
 struct Tail{public Vector2 a,b;public float born;}
 readonly List<WaveFront> fronts=new List<WaveFront>();
 readonly List<Crystal> spikes=new List<Crystal>();
 readonly List<FlashFX> impacts=new List<FlashFX>();
 readonly List<Tail> bolts=new List<Tail>();
 void ResetImpacts(){
   fronts.Clear();spikes.Clear();impacts.Clear();bolts.Clear();hammerTrail.Clear();
   moveClocks135.Clear();linkAt=0;StopShock();
 }
 void BurstAt(Vector2 p,Skill kind,float size,float life){
    if(impacts.Count>=24)impacts.RemoveAt(0);
    impacts.Add(new FlashFX{p=p,type=kind,born=Time.time,r=size,life=life});
    lumina.Burst(p,kind==Skill.Smash?36:17,Tint(kind),size*2.25f,life+.14f);
 }
 void SpearStreak(Vector2 a,Vector2 b){
    if((a-b).sqrMagnitude>.0002f)bolts.Add(new Tail{a=a,b=b,born=Time.time});
 }
 bool FloorPoint(Vector2 sample,float up,float down,out Vector2 ground){
    ground=sample;float best=9999;
    int n=Physics2D.RaycastNonAlloc(sample+Vector2.up*up,Vector2.down,rays,up+down,1<<8);
    for(int i=0;i<n;i++){
      var h=rays[i];
      if(h.collider==null||h.collider.isTrigger||h.normal.y<.48f||h.distance>=best||h.distance<=.0001f)continue;
      best=h.distance;ground=h.point+Vector2.up*.065f;
    }
    return best<9999;
 }
 void GroundImpact(Vector2 point,bool stomp,bool enemy=false){
   Vector2 g=point;
   bool surface=!enemy&&FloorPoint(point,1.24f,2.52f,out g);
   if(!surface)g=point;
   // Air plunge reaches this branch only on landing. Ground slams must
   // hit terrain too. An airborne enemy bounce or a travelling wave cannot.
   if(HammerQuake140(enemy,stomp,surface))DefenderImpact140();
   float r=Size85*(stomp?5.95f:hammer==lowHammer?4.84f:5.4f);
   AtSound(stomp?"oriHammerHitStomp":"oriHammerHitSurfaceSlam",g,.62f);
   if(stomp&&hammerPlus&&!enemy)AtSound("oriHammerHitStompShockwaveExplo",g,.34f);
   KickAt(g,stomp?3:2.55f);Pad(2);HitPause(stomp?.115f:.085f);
   if(lumina.Effect(6694,g,sign,stomp?1.08f:.92f)){
      if(!stomp&&hammer==lowHammer)lumina.Effect(3447,g,sign,1.1f);
   }else{Pulse(g,r,.39f,Skill.Smash,30);BurstAt(g,Skill.Smash,r,.46f);}
   if(stomp&&hammerPlus&&!enemy){
     var hits=new HashSet<int>(smashed);
     for(int i=-1;i<=1;i+=2)fronts.Add(new WaveFront{at=g,dir=i,hits=hits});
   }
 }
 void TickImpact(float dt){
   float time=Time.time;
   for(int i=bolts.Count-1;i>=0;i--)if(time-bolts[i].born>.24f)bolts.RemoveAt(i);
   for(int i=impacts.Count-1;i>=0;i--)if(time-impacts[i].born>impacts[i].life)impacts.RemoveAt(i);
   for(int i=spikes.Count-1;i>=0;i--)if(time-spikes[i].born>.34f)spikes.RemoveAt(i);
   for(int i=fronts.Count-1;i>=0;i--){
      var w=fronts[i];w.timer-=dt;
      if(w.timer>0)continue;w.timer+=1/Tuning.WaveRate;
      Vector2 p;
      if(w.count>=Tuning.WaveCount||!FloorPoint(w.at+Vector2.right*w.dir*Tuning.WaveSpacing*Unit,Tuning.WaveRise+.1f,Tuning.WaveDrop,out p)
        ||!ClearLine(w.at+Vector2.up*1.55f,p+Vector2.up*1.55f)){fronts.RemoveAt(i);continue;}
      w.at=p;w.count++;
      if(w.count==4||w.count==12)AtSound("oriHammerHitStompShockwaveTrail",p,.18f,.10f);
      float scale=(1.1f+.24f*Mathf.Sin(w.count*2.42f))*Mathf.Clamp01((Tuning.WaveCount+3-w.count)/5f);
      if(!lumina.Effect(4901,p,w.dir,1.08f,-.30f)){
        spikes.Add(new Crystal{at=p,born=time,scale=scale*Size85,tile=w.count%4,dir=w.dir});
        lumina.Burst(p,4,Tint(Skill.Smash),5,.26f);
      }
      // Travelling wave follows the terrain; each enemy can only be hit once per landing.
      Area(p+Vector2.up*(.94f*Size85),1.23f*Size85,Wisp.StompWave,Skill.Smash,w.hits);
   }
 }
 void RenderImpacts(){
   float t=Time.time;
   for(int i=0;i<spikes.Count;i++){
     Crystal s=spikes[i];float age=t-s.born;
     float h=(.4f+.6f*Mathf.Clamp01(age/.072f))*s.scale;
     float a=Mathf.Clamp01((.34f-age)*4.8f);
     var c=new Color(.37f,.64f,1);
     var point=s.at+Vector2.up*1.12f*h+Vector2.right*s.dir*.2f;
     lumina.Tile(point,1.53f*h,1.79f*h,-s.dir*.2f,c,a*.9f,16,s.tile,2);
     lumina.Tile(point,1.32f*h,1.60f*h,-s.dir*.28f,Color.white,a*.8f,17,(s.tile+2)%4,2);
     lumina.Beam(s.at,s.at+new Vector2(.64f*s.dir,h*2.04f),h*.12f,c,a*.7f);
     lumina.Pool(point,2.55f,c,.24f*a);
   }
   for(int i=0;i<bolts.Count;i++){
     Tail b=bolts[i];float a=Mathf.Pow(Mathf.Clamp01(1-(t-b.born)/.24f),2);
     var line=b.b-b.a;var n=new Vector2(-line.y,line.x).normalized;var p=b.a;
     for(int k=1;k<=10;k++){
       var dest=b.a+line*(k*.1f)+n*((k==10?0:1)*.135f*Mathf.Sin(k*5.83f+b.born*85.3f));
       lumina.Beam(p,dest,.076f+.060f*a,Tint(Skill.Spike),a*.88f);p=dest;
     }
     lumina.Tile((b.a+b.b)*.5f,2.16f,1.9f,b.born,Color.white,a*.62f,20,i%9,3);
   }
   for(int i=0;i<impacts.Count;i++){
     var e=impacts[i];float u=Mathf.Clamp01((t-e.born)/e.life);
     bool ground=e.type==Skill.Smash;float a=1-u;
     var c=ground?new Color(.42f,.65f,1):e.type==Skill.Spike?new Color(.55f,.5f,1):new Color(.53f,.77f,1);
     float r=e.r*(1-a*a*.89f);
     var p=e.p;
     lumina.Pool(p,r*1.82f,c,.27f*a*a);lumina.Flare(p,e.r*.45f,c,a*a*.92f);
     lumina.Glyph(p,r,r,0,c,a*.63f,18);lumina.Glyph(p,r*1.4f,r*1.4f,.5f,c,.42f*a,19);
     lumina.Glyph(p,r*1.48f,r*.59f,0,Color.white,a*a*.85f,21);
     if(ground||e.type==Skill.Spike){
       lumina.Glyph(p+Vector2.up*(ground?r*.22f:0),r,r,.14f,c,.75f*a,22);
       for(int j=0;j<13;j++){
         float angle=j*2.39996f;
         var dir=Polar(angle,1);if(ground)dir.y=Mathf.Abs(dir.y);
         Vector2 tip=p+dir*r*(.45f+.78f*Mathf.Abs(Mathf.Sin(j*1.7f)));
         lumina.Beam(tip-dir*(a*1.24f+.12f),tip,.038f+.041f*a,c,a*.86f);
       }
       if(e.type==Skill.Spike)lumina.Tile(p,r,r,u,c,a*.86f,20,(int)(u*8.99f),3);
     }
   }
 }
}
}
