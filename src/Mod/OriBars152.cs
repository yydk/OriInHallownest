using System.IO;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // WotW enemyHealthBar / genericBossHealthBar. The atlas contains the
 // decoded material layers. The four original mask textures stay separate
 // so damage moves the wipe through a fixed brush stroke, without scaling it.
 const int AtlasW152=2048,AtlasH152=1024;
 Texture2D atlas152;
 Material glow152;
 Rect[] sprites152;
 Mask152[] masks152;
 bool triedBars152;

 sealed class Mask152 {
   readonly int w,h;
   readonly byte[] a;
   public Mask152(BinaryReader input,int width,int height){
     w=input.ReadInt32();h=input.ReadInt32();
     if(w!=width||h!=height)throw new InvalidDataException("bar mask");
     a=input.ReadBytes(w*h);
     if(a.Length!=w*h)throw new EndOfStreamException();
   }
   public float At(float u,float v){
     float x=Mathf.Clamp(u*w-.5f,0,w-1),y=Mathf.Clamp(v*h-.5f,0,h-1);
     int i=(int)x,j=(int)y,l=j*w,r=Mathf.Min(i+1,w-1),t=Mathf.Min(j+1,h-1)*w;
     float low=a[l+i]+(a[l+r]-a[l+i])*(x-i);
     float high=a[t+i]+(a[t+r]-a[t+i])*(x-i);
     return (low+(high-low)*(y-j))*(1f/255);
   }
 }
 bool LoadBars152(){
   if(atlas152!=null)return true;
   if(triedBars152)return false;
   triedBars152=true;
   EndPaint();
   try {
     byte[] pixels;
     using(var input=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"ori-bars152.bin")))){
       if(new string(input.ReadChars(8))!="OriBar03")throw new InvalidDataException("bar atlas");
       sprites152=new Rect[47];
       for(int j=0;j<sprites152.Length;j++){
         int x=input.ReadInt32(),y=input.ReadInt32(),w=input.ReadInt32(),h=input.ReadInt32();
         if(x<1||y<1||w<1||h<1||x>=AtlasW152-w||y>=AtlasH152-h)throw new InvalidDataException("bar UV");
         sprites152[j]=new Rect((float)x/AtlasW152,(float)y/AtlasH152,(float)w/AtlasW152,(float)h/AtlasH152);
       }
       pixels=input.ReadBytes(AtlasW152*AtlasH152*4);
       if(pixels.Length!=AtlasW152*AtlasH152*4)throw new EndOfStreamException();
       masks152=new[]{new Mask152(input,256,256),new Mask152(input,256,128),
                      new Mask152(input,64,64),new Mask152(input,256,128)};
       if(input.BaseStream.Position!=input.BaseStream.Length)throw new InvalidDataException("bar length");
     }
     atlas152=new Texture2D(AtlasW152,AtlasH152,TextureFormat.RGBA32,false);
     atlas152.name="Ori enemy and boss HUD";
     atlas152.wrapMode=TextureWrapMode.Clamp;atlas152.filterMode=FilterMode.Bilinear;
     atlas152.LoadRawTextureData(pixels);atlas152.Apply(false,true);
     var add=Shader.Find("Legacy Shaders/Particles/Additive");
     if(add!=null&&add.isSupported){glow152=new Material(add);glow152.mainTexture=atlas152;}
     Note("WotW health bars ready");
     return true;
   }catch(System.Exception e){
     ReleaseBars152();Note("Enemy HUD unavailable "+e.Message);return false;
   }
 }
 void ReleaseBars152(){
   if(glow152!=null)UnityEngine.Object.Destroy(glow152);
   glow152=null;
   if(atlas152!=null)UnityEngine.Object.Destroy(atlas152);
   atlas152=null;masks152=null;sprites152=null;
 }

 // Re-sampling from the current visual value also handles damage arriving
 // faster than the previous animation. Healing/respawns start a fresh pair.
 static void Values152(Meter80 b,float age,out float fill,out float trail){
   float goal=Mathf.Clamp01((float)b.seen/Mathf.Max(1,b.top));
   if(b.boss){
     fill=goal;
     trail=Mathf.Max(fill,b.trailFrom-.5f*Mathf.Max(0,age-.5f));
   }else{
     float u=Mathf.Clamp01(age/.2f);
     // MaxTransitionCurve has Hermite endpoint slopes 2.3531 and 2.6027.
     float k=u*u*(3-2*u)+.47062f*u*(1-u)*(1-u)+.52054f*u*u*(u-1);
     fill=Mathf.Lerp(b.fillFrom,goal,age/.05f);
     trail=Mathf.Max(fill,Mathf.Lerp(b.trailFrom,goal,k));
   }
 }
 static Rect Frame152(float x,float y,float w,float h){
   return new Rect(x-w*.5f,y-h*.5f,w,h);
 }
 void Strip152(int id,Rect frame,float a,float u0,float u1){
   if(u1<=u0||a<=0)return;
   Rect uv=sprites152[id];
   float l=frame.x+u0*frame.width,r=frame.x+u1*frame.width;
   float x=uv.x+uv.width*u0,z=uv.x+uv.width*u1;
   Paint(atlas152,new Color(1,1,1,a));
   Vtx(l,frame.y,x,uv.yMax);Vtx(r,frame.y,z,uv.yMax);
   Vtx(r,frame.yMax,z,uv.y);Vtx(l,frame.yMax,x,uv.y);
 }
 void TipVertex152(Rect frame,Rect uv,float u,float v,float opacity){
   GL.Color(new Color(1,1,1,opacity));
   Vtx(frame.x+u*frame.width,frame.y+(1-v)*frame.height,uv.x+u*uv.width,uv.y+v*uv.height);
 }
 // Only tessellate the narrow mask boundaries. The rest is a single quad.
 // All layers share one texture/pass. No frame-time texture copies.
 void Edge152(int id,Rect frame,float opacity,int mask,float offset,float lower,float left,float right){
   if(right<=left)return;
   Rect uv=sprites152[id];
   int nx=mask==0?8:16,ny=mask==0?4:8;
   float scale=mask==0?13.180986f:20f;
   Paint(atlas152,Color.white);
   opacity*=bookAlpha87;
   for(int i=0;i<nx;i++){
     float u=left+(right-left)*i/nx,t=left+(right-left)*(i+1)/nx;
     float x=u*scale,y=t*scale,pa=0,pb=0;
     for(int j=0;j<=ny;j++){
       float v=(float)j/ny,s=v+(mask==0?.1f:0);
       float a=masks152[mask].At(x-offset,s)*opacity;
       float b=masks152[mask].At(y-offset,s)*opacity;
       if(mask==2){a*=masks152[3].At(x-lower,v);b*=masks152[3].At(y-lower,v);}
       if(j>0&&a+b+pa+pb>0){
         float prev=(float)(j-1)/ny;
         TipVertex152(frame,uv,u,v,a);TipVertex152(frame,uv,t,v,b);
         TipVertex152(frame,uv,t,prev,pb);TipVertex152(frame,uv,u,prev,pa);
       }
       pa=a;pb=b;
     }
   }
 }
 void Wipe152(int id,Rect frame,float opacity,float value,bool boss){
   if(value<=0||opacity<=0)return;
   if(!boss&&value>=1){Strip152(id,frame,opacity,0,1);return;}
   float offset=(boss?19f:12f)*value,scale=boss?20f:13.180986f;
   // The feathered 28 px inset on the 256 px enemy strip would hide the
   // last sliver on a living HK enemy. Leave a lit pixel inside the ink.
   if(!boss)offset=Mathf.Max(offset,scale*(.112f+1.5f/frame.width)-.51f);
   float tip=offset/scale;
   Strip152(id,frame,opacity,0,tip);
   Edge152(id,frame,opacity,boss?1:0,offset,0,tip,Mathf.Min(1,(offset+1)/scale));
 }
 void Damage152(Rect frame,float fill,float trail,float alpha){
   if(trail<=fill+.00001f)return;
   float lower=fill*19f+.5f,upper=trail*19f;
   float left=lower/20f,right=(upper+1)/20f;
   float mid=(left+right)*.5f;
   float a=Mathf.Min(mid,left+.05f),b=Mathf.Max(mid,right-.05f);
   Edge152(4,frame,alpha,2,upper,lower,left,a);
   Strip152(4,frame,alpha,a,b);
   Edge152(4,frame,alpha,2,upper,lower,b,right);
 }
 // The two healthEnergyFx emitters share waterSplashC's final 34 cells.
 // Use a local sequence so HUD rendering never advances combat's RNG.
 static float Pick152(ref uint state){
   unchecked{state=1664525u*state+1013904223u;}
   return (state>>8)*(1f/16777216f);
 }
 static float Size152(float a){
   // Shuriken size-over-lifetime spline, with its original tangents.
   bool first=a<.25717062f;
   float span=first?.25717062f:.74282938f;
   float t=(first?a:a-.25717062f)/span;
   float y0=first?.47856188f:.65593576f,y1=first?.65593576f:.46479008f;
   float m0=first?1.68111348f:.06418485f,m1=first?.06418485f:-.2969659f;
   return .75f*(y0+(y1-y0)*t*t*(3-2*t)+span*t*(1-t)*((1-t)*m0-t*m1));
 }
 void Energy152(int emitter,float x,float y,float w,float alpha){
   float clock=Time.time*.3f*20;
   int birth=(int)clock;
   for(int i=0;i<40;i++){
     uint state=unchecked((uint)(birth-i)*2654435761u+(uint)(emitter+1)*19237u);
     float life=1+Pick152(ref state),sec=(i+clock-birth)*.05f;
     if(sec>=life)continue;
     float t=sec/life;
     float fade=t<.13823f?t/.13823f:t<.43824f?Mathf.Lerp(1,.19454f,(t-.13823f)/.30001f):.19454f*(1-t)/.56176f;
     float color=Pick152(ref state);
     float red=Mathf.Lerp(.4717f,emitter==0?.61321f:.81132f,color);
     float green=Mathf.Lerp(.07855f,emitter==0?.03305f:.24856f,color);
     float blue=emitter==0?0:.21814f*color;
     float a=Mathf.Clamp01((t-.1706f)/.2147f),b=Mathf.Clamp01((t-.3853f)/.2588f);
     red*=.95755f-.29006f*a-.54574f*b;green*=.99473f+.00527f*a-.54717f*b;blue*=1-.6353f*a-.22529f*b;
     float velocity=10+5*Pick152(ref state),dx=5+5*Pick152(ref state);
     float distance=Mathf.Sqrt(Pick152(ref state))+velocity*sec,arc=Pick152(ref state)*.0174533f;
     float px=x+w*((emitter==0?-.5315f:-.123f)+(distance+dx*sec)*.027594f);
     float py=y-w*(.002042f+distance*arc*.012711f);
     float radius=w*Size152(t)*(7+4*Pick152(ref state))*.5f;
     float rot=Pick152(ref state)*6.2831853f,cs=Mathf.Cos(rot),sn=Mathf.Sin(rot);
     float rw=.027594f*radius,rh=.012711f*radius;
     Rect uv=sprites152[13+(int)(34*Pick152(ref state))];
     Paint(atlas152,new Color(red,green,blue,fade*alpha));
     Vtx(px-rw*(cs+sn),py-rh*(cs-sn),uv.x,uv.yMax);
     Vtx(px+rw*(cs-sn),py-rh*(cs+sn),uv.xMax,uv.yMax);
     Vtx(px+rw*(cs+sn),py+rh*(cs-sn),uv.xMax,uv.y);
     Vtx(px-rw*(cs-sn),py+rh*(cs+sn),uv.x,uv.y);
   }
 }
 void Halo152(float x,float y,float w,float alpha){
   // Keep additive art in its own pass. On machines without that legacy
   // shader use the normal UI pass, leaving the actual HP layers untouched.
   if(glow152!=null){
     EndPaint();
     if(glow152.SetPass(0)){GL.Begin(GL.QUADS);painting=true;activeTex=atlas152;}
   }
   Strip152(6,Frame152(x+.00351f*w,y-.00586f*w,1.4273f*w,.09186f*w),alpha,0,1);
   Strip152(5,Frame152(x-.031f*w,y-.00645f*w,.90605f*w,.05383f*w),alpha*(128f/142),0,1);
   Strip152(5,Frame152(x+.235f*w,y-.00645f*w,.90605f*w,.05383f*w),alpha,0,1);
   Energy152(0,x,y,w,alpha);Energy152(1,x,y,w,alpha);
   EndPaint();
 }
 void Art152(bool boss,float x,float y,float w,float fill,float trail,float alpha){
   if(alpha<=0)return;
   if(!boss){
     Rect small=Frame152(x,y,w,w*.25f);
     Strip152(0,small,alpha,0,1);
     if(trail>fill+.00001f)Wipe152(2,small,alpha,trail,false);
     Wipe152(1,small,alpha,fill,false);
     return;
   }
   // genericBossHealthBar's 4.32 x .46 root, with the three ambient
   // glow transforms behind background, damageBar and healthBar.
   Halo152(x,y,w,alpha);
   Strip152(3,Frame152(x,y,.9875f*w,.04477f*w),alpha,0,1);
   Rect band=Frame152(x,y,w,w*.02662037f);
   Damage152(band,fill,trail,alpha);
   int phase=(int)(Time.time/.24f)%10;
   Wipe152(7+(phase>5?10-phase:phase),band,alpha,fill,true);
 }
}
}
