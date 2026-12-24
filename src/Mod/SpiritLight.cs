using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace OriHall {
// The two edge splines, animation lengths, shader UVs, original atlas planes,
// trail fading and emitter parameters come from the prefabs in light-sources.json.
internal sealed partial class SpiritLight {
 const int N=48;
 public readonly float Radius,Restart;
 public sealed class AirRule {
  public float x,y,gravity,up,down,plusUp,plusDown;
  public AirRule(BinaryReader r){
    x=r.ReadSingle();y=r.ReadSingle();gravity=r.ReadSingle();
    up=r.ReadSingle();down=r.ReadSingle();plusUp=r.ReadSingle();plusDown=r.ReadSingle();
  }
 }
 public readonly AirRule[] air=new AirRule[6];
 public readonly AirRule launch;
 sealed class Track {
   public float duration,innerTime,life,thickness,visibleUntil;
   public int innerId;
   public Vector4 uv;
   public Color color,emission;
   public readonly float[] opacity=new float[65];
   public readonly Vector2[] outer=new Vector2[N+1],inner=new Vector2[N+1];
   public Track(BinaryReader r){
     r.ReadInt32();r.ReadInt32();r.ReadInt32();innerId=r.ReadInt32();
     duration=r.ReadSingle();innerTime=r.ReadSingle();life=r.ReadSingle();thickness=r.ReadSingle();
     uv=new Vector4(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
     color=new Color(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
     emission=new Color(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
     for(int k=0;k<65;k++){
       opacity[k]=r.ReadSingle();
       if(opacity[k]>0)visibleUntil=duration+life*Math.Min(k+1,64)/64f;
     }
     for(int k=0;k<=N;k++)outer[k]=new Vector2(r.ReadSingle(),r.ReadSingle());
     for(int k=0;k<=N;k++)inner[k]=new Vector2(r.ReadSingle(),r.ReadSingle());
   }
   public float Fade(float age){
    if(age<0||age>=life)return 0;
    float u=age/life*64;int k=Math.Min(63,(int)u);
    return Mathf.Lerp(opacity[k],opacity[k+1],u-k);
   }
 }
 sealed class Plane {
   public byte[] data; public int w,h;
   public Plane(BinaryReader r){
     w=r.ReadInt32();h=r.ReadInt32();data=r.ReadBytes(w*h);
     if(data.Length!=w*h)throw new EndOfStreamException();
   }
   public Texture2D Texture(){
     var texture=new Texture2D(w,h,TextureFormat.RGBA32,false);
     var pixels=new Color32[data.Length];
     for(int j=0;j<pixels.Length;j++)pixels[j]=new Color32(255,255,255,data[j]);
     texture.SetPixels32(pixels);texture.Apply();return texture;
   }
   public float At(float x,float y){
     int ix=(int)(Mathf.Repeat(x,1)*w),iy=(int)(Mathf.Repeat(y,1)*h);
     return data[Math.Min(h-1,iy)*w+Math.Min(w-1,ix)]/255f;
   }
 }
 sealed class Source {
   public float distance,life,speed,min,max;
   public Source(BinaryReader r){distance=r.ReadSingle();life=r.ReadSingle();speed=r.ReadSingle();min=r.ReadSingle();max=r.ReadSingle();}
 }
 sealed class Wave {
   public int track,sign,emitted;
   public float since,size;
   public bool active,follow,vertical,original;
   public Vector2 anchor,drift;
   public readonly Vector2[] a=new Vector2[N+1],b=new Vector2[N+1];
   public readonly float[] visibility=new float[N+1];
 }
 struct Mote {
   public Vector2 start,v;
   public float t,life,width,phase;
   public int tile,kind;
   public Color color;
 }
 readonly Track[] tracks=new Track[7];
 readonly Plane[] masks=new Plane[8];
 readonly Source dust,shards;
 readonly Wave[] waves=new Wave[10];
 readonly Mote[] motes=new Mote[384];
 readonly Mesh mesh;
 readonly MeshRenderer renderer;
 readonly List<Vector3> points=new List<Vector3>(9600);
 readonly List<Color32> colors=new List<Color32>(9600);
 readonly List<Vector2> texUV=new List<Vector2>(9600);
 readonly List<int> indices=new List<int>(14400);
 readonly Rect[] rect;
 int waveCursor,particleCursor,scene;
 Wave attack;
 float time,accum;
 readonly int shardStep;
 bool positioned;
 Vector2 foot,previous;
 readonly System.Random rng=new System.Random(12347);
 readonly SpiritBlade sword;
 float Rand(){return (float)rng.NextDouble();}
 public SpiritLight(Transform owner,int layer,SpiritBlade s){
   sword=s;
   using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"light.bin")))){
    if(System.Text.Encoding.ASCII.GetString(r.ReadBytes(9))!="OriLight3"||r.ReadInt32()!=tracks.Length)throw new InvalidDataException("light.bin header");
    for(int i=0;i<tracks.Length;i++)tracks[i]=new Track(r);
    for(int i=0;i<masks.Length;i++)masks[i]=new Plane(r);
    Radius=r.ReadSingle();Restart=r.ReadSingle();
    for(int i=0;i<air.Length;i++)air[i]=new AirRule(r);
    launch=new AirRule(r);
    dust=new Source(r);shards=new Source(r);
    if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("light.bin size");
   }
   shardStep=Mathf.Max(1,Mathf.RoundToInt(3/Mathf.Max(.1f,shards.distance)));
   for(int i=0;i<waves.Length;i++)waves[i]=new Wave();
   var atlas=new Texture2D(2,2,TextureFormat.RGBA32,true);
   var set=new Texture2D[25];for(int i=0;i<4;i++)set[i]=masks[i].Texture();
   using(var file=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"glyph.bin"))))
    for(int i=4;i<16;i++)set[i]=new Plane(file).Texture();
   ReadWisp(set);
   rect=atlas.PackTextures(set,8,4096,true);
   foreach(var tex in set)UnityEngine.Object.Destroy(tex);
   atlas.name="Ori / emission atlas";atlas.wrapMode=TextureWrapMode.Clamp;atlas.filterMode=FilterMode.Trilinear;
   var sh=Shader.Find("Legacy Shaders/Particles/Additive");
   if(sh==null||!sh.isSupported)sh=Shader.Find("Sprites/Default");
   var material=new Material(sh);material.mainTexture=atlas;
   if(material.HasProperty("_TintColor"))material.SetColor("_TintColor",new Color(.46f,.46f,.5f,.75f));
   var go=new GameObject("Ori | MoonTrail and motes");go.layer=layer;go.transform.SetParent(owner,false);
   mesh=new Mesh();mesh.name="MoonTrail | emission";mesh.MarkDynamic();
   go.AddComponent<MeshFilter>().sharedMesh=mesh;
   renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;
   renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
   renderer.enabled=false;
   moon.Start(owner,layer);
   Bridge.Note("MoonTrail: "+sh.name+" "+atlas.width+"x"+atlas.height+" radius="+Radius+" restart="+Restart);
 }
 public void Hide(){
   moon.Clear();
   renderer.enabled=false;positioned=false;accum=0;
   for(int i=0;i<waves.Length;i++)waves[i].active=false;
   Array.Clear(motes,0,motes.Length);slashLife=0;
 }
 static Vector2 Map(Vector2 p,int type,float size,bool vertical,int sign){
   if(type==4){p.x+=.50f;p.y+=.75f;}
   if(vertical)p=new Vector2(p.y,-p.x);
   return new Vector2(p.x*sign,p.y)*size+Vector2.up*(.70f*Bridge.Size85);
 }
 // Use the very same clipped samples as the visible primary trail. Keep its
 // origin in world space so walking forward cannot extend the reach twice.
 public int Front(float age){
   return Mathf.Clamp(Mathf.FloorToInt(N*age/tracks[attack.track].duration),0,N);
 }
 public Vector2 Edge(int knot,Vector2 pos){
   return attack.anchor+(attack.follow?(pos-attack.anchor)*.70f:Vector2.zero)+attack.a[knot];
 }
 public void Fire(int type,float size,bool vertical,int sign,Vector2 pos,bool follow){
   attack=waves[waveCursor%waves.Length];
   Spawn(type,size,vertical,sign,pos,follow);
   if(type==0||type==2)Spawn(type+1,size,vertical,sign,pos,follow);
   int root=type==0?5006:type==2?6972:type==4?3585:type==5?3519:3518;
   Vector2 origin=pos+Vector2.up*(.70f*Bridge.Size85);
   if(type==4)origin+=new Vector2(.5f*sign,.75f)*size;
   // Draw the complete arc over ledges. Only Combat.Sweep resolves
   // attack contacts and line of sight against the actual terrain.
   BeginMoon(root,origin,sign,size,-1000,attack.since,attack,1);
 }
 void Spawn(int type,float size,bool vertical,int sign,Vector2 pos,bool follow){
   var w=waves[waveCursor];waveCursor=(waveCursor+1)%waves.Length;var t=tracks[type];
   w.original=MoonOn;w.track=type;w.sign=sign;w.size=size;w.vertical=vertical;w.emitted=-1;
   w.anchor=pos;w.drift=Vector2.zero;w.active=true;w.follow=follow;w.since=Time.time-Time.fixedDeltaTime*.42f;
   for(int i=0;i<=N;i++){
     var outer=Map(t.outer[i],type,size,vertical,sign);
     var inside=Map(t.inner[i],type,size,vertical,sign);
     if(t.innerId==0){
       var direction=(outer-Vector2.up*(.7f*Bridge.Size85)).normalized;
       inside=outer-direction*t.thickness*size*.68f;
     }
     w.a[i]=outer;w.b[i]=inside;w.visibility[i]=1;
   }
 }
 void Particle(Vector2 pos,Vector2 v,float width,float life,int kind){
   int k=particleCursor;particleCursor=(particleCursor+1)%motes.Length;
   motes[k]=new Mote{start=pos,v=v,width=width,life=life,t=time,phase=Rand()*6.28f,tile=rng.Next(4),kind=kind};
 }
 public void Impact(Vector2 at,bool enemy){
   time=Time.time;
   Particle(at,Vector2.zero,enemy?2.7f:1.22f,.145f,3);
   int count=enemy?14:5;
   for(int j=0;j<count;j++){
     float a=6.283185f*Rand();var v=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(2+Rand()*(enemy?11:6));
     Particle(at,v,.13f+Rand()*.13f,.18f+Rand()*.30f,2);
   }
 }
 void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color left,Color right,int tex,float u0,float v0,float u1,float v1,float bottomAlpha=1f,float topAlpha=1f){
   int i=points.Count;
   var r=rect[tex];
   float x0=r.x+u0*r.width,x1=r.x+u1*r.width,y0=r.y+v0*r.height,y1=r.y+v1*r.height;
   points.Add(a);points.Add(b);points.Add(c);points.Add(d);
   texUV.Add(new Vector2(x0,y0));texUV.Add(new Vector2(x0,y1));texUV.Add(new Vector2(x1,y1));texUV.Add(new Vector2(x1,y0));
   var bottomLeft=left;bottomLeft.a*=bottomAlpha;left.a*=topAlpha;
   var bottomRight=right;bottomRight.a*=bottomAlpha;right.a*=topAlpha;
   colors.Add(bottomLeft);colors.Add(left);colors.Add(right);colors.Add(bottomRight);
   indices.Add(i);indices.Add(i+1);indices.Add(i+2);indices.Add(i);indices.Add(i+2);indices.Add(i+3);
 }
 void Glow(Vector2 p,float w,float h,Color c){
   if(c.a<.003f)return;
   var x=Vector2.right*w;var y=Vector2.up*h;
   Quad(p-x-y,p-x+y,p+x+y,p+x-y,c,c,0,0,0,1,1);
 }
 void Line(Vector2 a,Vector2 b,float width,Color c){
   if(c.a<.003f)return;
   var dir=(b-a).normalized;var n=new Vector2(-dir.y,dir.x)*width;
   Quad(a-n,a+n,b+n,b-n,c,c,0,.48f,0,.52f,1);
 }
 static Color Azure(float a){return new Color(.27f,.65f,1f,a);}
 static Color Pearl(float a){return new Color(.86f,.96f,1,a);}
 static Color Cold(float a){return new Color(.34f,.62f,1,a);}
 void RenderMotes(float dt,Vector2 pos,Vector2 movement){
   // Compatibility renderer only. The original idle emitter is inactive.
   float dist=movement.magnitude;
   accum+=dt*8f+dist*dust.distance;
   while(accum>=1f){
     accum-=1f;
     float j=Rand()*6.28f;
     var a=pos-movement*Rand()+new Vector2(Mathf.Cos(j)*.56f,Mathf.Sin(j)*.62f);
     var v=new Vector2(Mathf.Cos(j)*(.58f+Rand()*1.1f),.33f+Rand()*1.18f);
     Particle(a,v,Mathf.Lerp(dust.min,dust.max,Rand())*.245f,Mathf.Min(dust.life,.56f+Rand()*.76f),0);
   }
   for(int i=0;i<motes.Length;i++){
     var m=motes[i];float age=time-m.t;
     if(age<0||age>=m.life)continue;
     float u=age/m.life,alpha=(1-u)*(1-u);
     Vector2 p=m.start-foot;
     if(m.kind==3){
       Glow(p,m.width,m.width,Azure(.58f*alpha));Glow(p,m.width*.5f,m.width*.5f,Pearl(.85f*alpha));
       Glow(p,m.width*1.3f,.10f,Pearl(alpha));continue;
     }
     float drag=m.kind==0?.8f:3.1f;
     p+=m.v*((1-Mathf.Exp(-age*drag))/drag);
     p.x+=Mathf.Sin(age*9f+m.phase)*age*.13f;
     p.y+=age*age*(m.kind==0?.13f:-1.88f);
     float pulse=.76f+.24f*Mathf.Sin(m.phase+age*19);
     float a0=pulse*(1-u)*(m.kind==0?Mathf.Min(1,age*8f):1f);
     float w=m.width*Mathf.Lerp(.71f,.18f,u);
     if(m.kind==4){
       var tint=m.color;tint.a=a0;
       Glow(p,w*5,w*5,FadeColor(tint,.54f*a0));
       Line(p,p-m.v*(.041f*(1-u)),.62f*w,tint);
       Stamp(p,w,w,m.phase+age*3,FadeColor(Color.Lerp(tint,Color.white,.4f),a0),8);
       continue;
     }
     if(m.kind==2)Line(p,p-m.v*.041f*(1-u),w*.65f,Pearl(alpha));
     Glow(p,w*4.2f,w*4.2f,m.kind==0?Cold(.56f*a0):Azure(.66f*a0));
     float angle=m.phase+age;var x=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*w;var y=new Vector2(-x.y,x.x);
     float tu=(m.tile%2)*.5f,tv=(m.tile/2)*.5f;var color=Pearl(a0*(m.kind==0?1.85f:1.45f));
     Quad(p-x-y,p-x+y,p+x+y,p+x-y,color,color,2,tu+.02f,tv+.02f,tu+.48f,tv+.48f);
     Glow(p,w*.86f,w*.86f,Cold(a0*1.10f));
   }
 }
 void Trail(Wave w,bool onGPU){
   var t=tracks[w.track];float age=time-w.since;
   if(age<0)return;
   if(age>t.visibleUntil){w.active=false;return;}
   if(w.follow&&age<=t.duration+Time.fixedDeltaTime)w.drift=(foot-w.anchor)*.70f;
   Vector2 pivot=w.anchor+w.drift-foot;
   bool haze=w.track==1||w.track==3;
   bool lance=w.track>=5;
   int front=Mathf.Min(N,(int)(age/t.duration*N));
   if(!haze&&!onGPU){
    for(int i=w.emitted+1;i<=front;i++){
      if(i%shardStep==0&&w.visibility[i]>.1f){
       var a=w.a[i];var b=w.b[i];
       var outward=(a-new Vector2(0,.7f*Bridge.Size85)).normalized;
       float angle=Rand()*Mathf.PI*2;
       var velocity=(outward*.50f+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle)))*shards.speed*(.40f+Rand()*.81f);
       var point=foot+pivot+Vector2.Lerp(a,b,Rand()*.48f)+outward*(Rand()-.43f)*.97f;
       Particle(point,velocity,Mathf.Lerp(shards.min,shards.max,Rand())*(.43f+Rand()*.36f),(.45f+Rand()*.55f)*shards.life,1);
      }
    }
    w.emitted=front;
   }
   if(onGPU){w.emitted=front;return;}
   Vector2 prevA=Vector2.zero,prevB=Vector2.zero,prevC=Vector2.zero,prevWidth=Vector2.zero;
   float prevF=0;
   for(int k=0;k<=front;k++){
     float u=k/(float)N,elapsed=age-u*t.duration;
     float intensity=t.Fade(elapsed)*w.visibility[k];
     float taper=Mathf.Clamp01(Mathf.Sin(u*Mathf.PI)*1.25f);
     intensity*=Mathf.Sqrt(taper);
     if(!lance)intensity*=Mathf.Clamp01((front-k+1)*.45f);
     var a=pivot+w.a[k];
     float inner=Mathf.Min(N,k*t.duration/t.innerTime);
     int idx=Mathf.Min((int)inner,N-1);
     var b=pivot+Vector2.Lerp(w.b[idx],w.b[idx+1],inner-idx);
     Vector2 tangent=t.outer[Math.Min(N,k+1)]-t.outer[Math.Max(0,k-1)];
     if(w.vertical)tangent=new Vector2(tangent.y,-tangent.x);
     tangent.x*=w.sign;
     Vector2 normal=new Vector2(-tangent.y,tangent.x).normalized;
     float distortion=masks[5].At(u*1.9f+age*.5f,.4f+age*.5f)-.5f;
     float pattern=masks[4].At(.12f+.9f*u,.10f+elapsed*.8f);
     float mask=masks[6].At(.5f,u);
     float falloff=masks[7].At(.5f,.07f+.92f*u);
     float factor=Mathf.Clamp01(.72f+.18f*pattern+.07f*mask+.06f*falloff);
     float f=intensity*factor;
     var c=Vector2.Lerp(a,b,lance?.5f:.105f)+normal*(distortion*(lance?.021f:.063f));
     float width=lance?.158f:Mathf.Clamp((a-b).magnitude*.142f,.110f,.46f);
     var side=normal*width*(.04f+.96f*Mathf.Sin(u*Mathf.PI))*(1+distortion*.18f);
     if(k!=0&&(f>.001f||prevF>.001f)){
       float su=t.uv.x*(u-1f/N)+t.uv.z,sv=t.uv.x*u+t.uv.z;
       // UBER's source sheet is rotated in the trail material.
       float power=haze?.31f:lance?.46f:.58f;
       var l=Vector2.Lerp(prevB,prevA,.74f);var r=Vector2.Lerp(b,a,.74f);
       float mid=t.uv.w+t.uv.y*.74f;
       var left=Azure(prevF*power);var right=Azure(f*power);
       Quad(prevB,l,r,b,left,right,lance?3:1,su,t.uv.w,sv,mid,0,1);
       Quad(l,prevA,a,r,left,right,lance?3:1,su,mid,sv,t.uv.w+t.uv.y,1,0);
       if(!haze){
        // A wide strip folds over itself at the narrowest part of the B spline.
        // Stamp the source glow along it instead and keep just the thin core continuous.
        if(k%2==0){
          float glowSize=(side.magnitude+prevWidth.magnitude)*2.95f;
          var hue=new Color(.44f+t.emission.r*.70f,.24f+t.emission.g*.37f,1,f*.26f);
          Glow(c,glowSize,glowSize,hue);
        }
        Quad(prevC-prevWidth*2.15f,prevC+prevWidth*2.15f,c+side*2.15f,c-side*2.15f,Pearl(prevF*.84f),Pearl(f*.84f),0,.49f,0,.51f,1);
        Quad(prevC-prevWidth,prevC+prevWidth,c+side,c-side,Pearl(prevF),Pearl(f),0,.49f,0,.51f,1);
        Quad(prevC-prevWidth*.66f,prevC+prevWidth*.66f,c+side*.66f,c-side*.66f,Cold(prevF*.72f),Cold(f*.72f),0,.49f,0,.51f,1);
       }
     }
     if(k%6==3&&f>.01f){
       float r=haze?3.9f:3.25f;
       Glow(c,r,r,Azure(f*(haze?.060f:.112f)));
       if(!haze&&k%12==3){
         Glow(c,.94f,.94f,Pearl(f*.25f));
         Glow(c,.06f,.62f,Pearl(f*.56f));
         if(!lance){
           // Sample the source electrical sheet along the actual moving edge.
           float spark=Mathf.Clamp01(1-elapsed/.118f)*f;
           float turn=Mathf.Atan2(tangent.y,tangent.x);
           int tile=(k/12+Mathf.FloorToInt(age*46))%9;
           Tile(c+foot,1.55f,1.26f,turn,Pearl(1),.67f*spark,20,tile,3);
           Glow(c,3.9f,3.25f,Azure(.21f*spark));
         }
       }
     }
     prevF=f;prevA=a;prevB=b;prevC=c;prevWidth=side;
   }
   if(!haze&&front>1){
    var p=pivot+w.a[front];float pulse=t.Fade(age-t.duration*front/N)*w.visibility[front];
    float flash=Mathf.Max(0,1-age/(t.duration+.114f));
    Glow(p,3.7f,3.7f,Azure(.48f*flash*pulse));
    Stamp(p,1.21f,1.47f,age*7,Pearl(.67f*flash*pulse),21);
    Glow(p,.98f,.98f,Pearl(.71f*flash*pulse));
    Glow(p,1.18f,.08f,Pearl(.82f*flash*pulse));
   }
 }
 public void Draw(Vector3 feet,Renderer source,float dt,bool blink){
   time=Time.time;
   int now=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
   if(now!=scene||positioned&&((Vector2)feet-previous).sqrMagnitude>64){Hide();scene=now;}
   foot=feet;
   Vector2 step=positioned?foot-previous:Vector2.zero;
   previous=foot;positioned=true;
   points.Clear();colors.Clear();texUV.Clear();indices.Clear();
   Vector2 center=new Vector2(0,.89f);
   float pulse=.93f+.07f*Mathf.Sin(time*3.2f);
   if(!blink&&!MoonOn){
     Glow(center,1.80f,1.88f,Cold(.125f*pulse));Glow(center,1.16f,1.37f,Azure(.118f*pulse));
     Glow(center,.49f,.78f,Cold(.076f*pulse));
   }
   if(sword.Visible&&!MoonOn){
     Vector2 start=sword.Start,end=sword.End;
     float power=sword.Brightness;
     Line(start,end,.7f,Azure(.45f*power));Line(start,end,.20f,Pearl(.63f*power));
     Glow(Vector2.Lerp(start,end,.35f),1.57f,1.57f,Azure(.25f*power));
     Glow(end,.56f,.56f,Pearl(.42f*power));
   }
   for(int j=0;j<waves.Length;j++){
     var a=waves[j];if(a.active&&a.follow&&time-a.since<=tracks[a.track].duration+Time.fixedDeltaTime)a.drift=(foot-a.anchor)*.70f;
   }
   bool rendered=moon.Draw(time,feet,source,kit,sword);
   for(int i=0;i<waves.Length;i++)if(waves[i].active){
     Trail(waves[i],rendered&&waves[i].original);
   }
   RenderSmash();if(kit!=null)kit.Illuminate(dt);
   if(!rendered)RenderMotes(dt,foot+center,step);
   renderer.enabled=!rendered&&points.Count>0;
   if(renderer.enabled){
     mesh.Clear(true);mesh.SetVertices(points);mesh.SetUVs(0,texUV);mesh.SetColors(colors);
     mesh.SetTriangles(indices,0,false);mesh.bounds=new Bounds(Vector3.zero,new Vector3(84,84,4));
     renderer.sortingLayerID=source.sortingLayerID;renderer.sortingOrder=source.sortingOrder;
     renderer.transform.position=feet+Vector3.back*.045f;
   }
 }
}
}
