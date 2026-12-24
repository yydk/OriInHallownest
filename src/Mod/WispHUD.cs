using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
internal sealed partial class SpiritLight {
 public Texture2D orbs;
 public Rect[] cells;
 sealed class Stroke{
    public float seconds,width,life;
    public readonly Vector2[] points=new Vector2[N+1];
 }
 readonly Stroke[] strokes=new Stroke[9];
 void ReadWisp(Texture2D[] set){
   using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"wisp.bin")))){
     if(System.Text.Encoding.ASCII.GetString(r.ReadBytes(7))!="WispV41")throw new InvalidDataException("wisp.bin");
     Texture2D[] sheet=new Texture2D[75];
     for(int i=0;i<50;i++){
       int w=r.ReadInt32(),h=r.ReadInt32();
       var t=new Texture2D(w,h,TextureFormat.RGBA32,false);
       t.LoadRawTextureData(r.ReadBytes(w*h*4));t.Apply();sheet[i]=t;
     }
     // The first 25 frames are energy. Keep the exact life leaves,
     // veins, highlights and alpha from the second set for blue masks.
     for(int i=25;i<50;i++){
       var src=sheet[i];var recolor=new Texture2D(src.width,src.height,TextureFormat.RGBA32,false);
       Color32[] pixels=src.GetPixels32();
       for(int j=0;j<pixels.Length;j++){
         var c=pixels[j];
         pixels[j]=new Color32(c.b,(byte)((c.g*2+c.r)/3),c.g,c.a);
       }
       recolor.SetPixels32(pixels);recolor.Apply();sheet[i+25]=recolor;
     }
     orbs=new Texture2D(2,2,TextureFormat.RGBA32,true);
     cells=orbs.PackTextures(sheet,5,2048,true);orbs.filterMode=FilterMode.Trilinear;orbs.wrapMode=TextureWrapMode.Clamp;
     foreach(var t in sheet)UnityEngine.Object.Destroy(t);
     for(int i=16;i<25;i++)set[i]=new Plane(r).Texture();
     for(int i=0;i<2;i++){
       if(r.ReadInt32()!=128||r.ReadInt32()!=128)throw new InvalidDataException("displacement");
       // WispV41 keeps two RG displacement maps between the planes and strokes.
       // Preserve the layout for the original HUD without creating a ripple.
       if(r.BaseStream.Length-r.BaseStream.Position<128*128*2)throw new EndOfStreamException("displacement");
       r.BaseStream.Seek(128*128*2,SeekOrigin.Current);
     }
     for(int i=0;i<strokes.Length;i++){
       var t=new Stroke{seconds=r.ReadSingle(),width=r.ReadSingle(),life=r.ReadSingle()};
       for(int j=0;j<=N;j++)t.points[j]=new Vector2(r.ReadSingle(),r.ReadSingle());
       strokes[i]=t;
     }
     if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("wisp.bin size");
   }
 }
}
public partial class Bridge {
 bool unlimited=true,hammerPlus=true,spearPlus=true;
 bool Training{get{
   return enabledOri&&unlimited;
 }}
 string notice;
 float noticeUntil,nextHUD,noticeAt95;
 int hintIcon95=-1;
 readonly List<Renderer> mutedHUD=new List<Renderer>();
 Transform savedHUD;
 Transform nativeHudCamera115;
 static readonly string[] status115={"Health","Soul Orb"};
 void BindStatus115(){
   var gc=GameCameras.instance;
   if(!gc||!gc.hudCamera)return;
   var cam=gc.hudCamera.transform;
   Transform canvas=gc.hudCanvas?gc.hudCanvas.transform:null;
   if(!canvas||!canvas.IsChildOf(cam)||!canvas.Find("Health")||!canvas.Find("Soul Orb"))
     canvas=cam.Find("Anchor TL/Hud Canvas Offset/Hud Canvas");
   if(!canvas)canvas=cam.Find("Hud Canvas");
   if(!canvas||!canvas.Find("Health")||!canvas.Find("Soul Orb"))return;
   nativeHudCamera115=cam;savedHUD=canvas;
 }
 readonly Texture2D[] bindingsGlow=new Texture2D[5];
 void LoadOrbs(){
   nextHUD=0;
   using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"ori-hud.bin")))){
     if(System.Text.Encoding.ASCII.GetString(r.ReadBytes(8))!="OriHUD50")throw new InvalidDataException("ori-hud.bin");
     for(int i=0;i<bindingsGlow.Length;i++){
       int w=r.ReadInt32(),h=r.ReadInt32();
       var tex=new Texture2D(w,h,TextureFormat.RGBA32,true);
       // The immediate HUD pass multiplies the texture's RGB by vertex colour.
       byte[] mask=r.ReadBytes(w*h);var pixels=new Color32[w*h];
       for(int j=0;j<pixels.Length;j++)pixels[j]=new Color32(255,255,255,mask[j]);
       tex.SetPixels32(pixels);tex.Apply(true,true);
       tex.filterMode=FilterMode.Trilinear;tex.wrapMode=TextureWrapMode.Clamp;
       bindingsGlow[i]=tex;
     }
   }
 }
 void SpinGlow(int id,Vector2 p,float d,float phase,Color color){
   Vector2 a=Polar(phase,d*.5f),b=new Vector2(a.y,-a.x);
   Paint(bindingsGlow[id],color);
   Vtx(p.x-a.x-b.x,p.y-a.y-b.y,0,1);Vtx(p.x-a.x+b.x,p.y-a.y+b.y,1,1);
   Vtx(p.x+a.x+b.x,p.y+a.y+b.y,1,0);Vtx(p.x+a.x-b.x,p.y+a.y-b.y,0,0);
 }
 void BoundOrb(Vector2 p,float d,int slot,int n,bool lit){
    float t=Time.unscaledTime,phase=t*1.32f+slot*2.32f;
    float pulse=.94f+.06f*Mathf.Sin(phase*1.86f);
    Color cold=new Color(.12f,.54f,1);
    Mark(disk,p,d*.964f,new Color(.015f,.076f,.232f,.68f));
    SpinGlow(3,p,d*1.66f,phase*.32f,Alpha(cold,(lit?.74f:.48f)*pulse));
    Mark(bindingsGlow[1],p,d*1.68f,new Color(.18f,.55f,1,.68f));
    SpinGlow(0,p,d*1.06f,-phase*.34f,new Color(.26f,.64f,1,.87f));
    SpinGlow(2,p,d*1.13f,phase*.72f,new Color(.36f,.8f,1,lit?.64f:.37f));
    SpinGlow(4,p,d*1.25f,phase,new Color(.5f,.94f,1,lit?1:.68f));
    Mark(icons[17],p,d*1.12f,Alpha(sky,lit?.76f:.32f));
    Mark(icons[n],p,d*.84f,Color.white);
 }

 void Refill(){
   energy=pool;ResetLife99();
   var p=PlayerData.instance;
   if(p!=null&&p.health>0&&p.health<p.maxHealth)p.health=p.maxHealth;
   if(p!=null&&Joni83)p.healthBlue=Mathf.Max(p.healthBlue,MaxLife-Spare-1);
 }
 void HideOriginal(bool hide){
   if(!hide||savedHUD==null){
     for(int i=0;i<mutedHUD.Count;i++)if(mutedHUD[i]!=null)mutedHUD[i].forceRenderingOff=false;
     mutedHUD.Clear();savedHUD=nativeHudCamera115=null;nextHUD=0;
     if(!hide)return;
   }
   if(Time.unscaledTime<nextHUD)return;
   nextHUD=Time.unscaledTime+.52f;
   bool binding=savedHUD==null;
   if(binding)BindStatus115();
   if(!savedHUD)return;
   foreach(string path in status115){
     Transform root=savedHUD.Find(path);if(root==null)continue;
     foreach(var r in root.GetComponentsInChildren<Renderer>(true))if(!r.forceRenderingOff){
       if(!mutedHUD.Contains(r))mutedHUD.Add(r);r.forceRenderingOff=true;
     }
   }
   if(binding)Note("hud115 masks and soul hidden, renderers="+mutedHUD.Count+" parent="+savedHUD.parent.name);
 }
 void ToggleMeter80(){
   barMode80=(barMode80+2)%3;scan80=0;
   Tip(barMode80==2?"敌人血条 · 生命和伤害":barMode80==1?"敌人血条 · 简洁":"敌人血条 · 关闭");
 }
 void TrainUpdate(){
   bool local=enabledOri&&ready&&hero!=null&&hero.gameObject.activeInHierarchy&&hero.cState!=null&&!hero.cState.dead;
   // Never unmask HK's health during Die(), where the body is hidden
   // until the camera has finished the fade to the respawn scene.
   HideOriginal(enabledOri&&ready&&(hero!=null||savedHUD!=null));
   if(!local){StopShock();return;}
   if(!GameManager.instance.isPaused){
     if(Input.GetKeyDown(KeyCode.F3))ToggleMeter80();
     if(Input.GetKeyDown(KeyCode.F5))ReloadSettings81();
     if(Input.GetKeyDown(KeyCode.F10)&&lumina!=null)Tip(lumina.ToggleMoon()?"技能 · 奥日原版着色器":"技能 · 兼容光效");
     if(Input.GetKeyDown(KeyCode.F7)){unlimited=!unlimited;Tip(Training?"测试模式 · 满生命和满能量":"测试模式已关闭");}
     if(!journey70&&Input.GetKeyDown(KeyCode.F8)){hammerPlus=!hammerPlus;SaveBuild();Tip(hammerPlus?"精灵之锤 Ⅱ · 震荡波":"精灵之锤 Ⅰ",1);}
     if(!journey70&&Input.GetKeyDown(KeyCode.F9)){spearPlus=!spearPlus;SaveBuild();Tip(spearPlus?"光矛 Ⅱ · 爆裂":"光矛 Ⅰ",3);}
   }
   if(Training)Refill();
   UpdateShock();
 }
 void Tip(string s,int icon=-1){
   if(notice!=s||Time.unscaledTime>=noticeUntil-.33f)noticeAt95=Time.unscaledTime;
   notice=s;hintIcon95=icon;noticeUntil=Time.unscaledTime+2.25f;
 }
 void LowMana95(){
   Tip("能量不足",-2);
 }
 void Banner95(){
   float now=Time.unscaledTime;
   if(now>=noticeUntil||string.IsNullOrEmpty(notice)||wheel||Acquiring81||paneActive84)return;
   float a=Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min((now-noticeAt95)/.23f,(noticeUntil-now)/.47f)));
   if(a<=0)return;
   float s=Dim;
   var p=new Vector2(Mathf.Max(0,DisplayWidth-Screen.width)*.5f+s*.125f,Screen.height-s*(notices88.Count>0?.275f:.172f));
   float px=Mathf.Clamp(s*.0275f,13f,Mathf.Min(s*.031f,DisplayWidth*.41f/notice.Length));
   int size=Mathf.RoundToInt(px);
   language.RequestCharactersInTexture(notice,size,FontStyle.Normal);
   int length=0;CharacterInfo ci;
   foreach(char ch in notice)if(language.GetCharacterInfo(ch,out ci,size))length+=ci.advance;
   var pic=hintIcon95==-2?CoreTexture95(true):hintIcon95>=0?icons[hintIcon95]:null;
   if(pic){
     Mark(icons[17],p,s*.154f,Alpha(navy,.82f*a));Mark(pic,p,s*.072f,Alpha(Color.white,a));
     p.x+=s*.053f;
   }else p.x-=s*.033f;
   p.x+=length*.5f;
   Word(p+new Vector2(1,1),notice,size,Alpha(Color.black,.98f*a));
   Word(p,notice,size,Alpha(pearl,a));
 }
 void OrbRow(bool mana,float fraction,float x,float y,float d){
   bool cyan=!mana&&Joni83;
   Color light=cyan?new Color(.10f,.88f,1):mana?new Color(.12f,.55f,1):new Color(.53f,1,.065f);
   float dir=mana?-1:1;
   float left=x+dir*3.01f*d;
   float t=Time.unscaledTime;
   int count=mana?(int)pool:MaxLife;
   for(int j=0;j<count;j++){
     float sz=(1-Mathf.Min(j,19)*.0215f)*d*Mathf.Min(1,22f/count);
     if(j>0&&j%5==0)left+=dir*d*.51f;
     float full=Mathf.Clamp01(fraction*count-j);
     float power=.89f+.11f*Mathf.Sin(t*3.4f+j*.91f);
     Vector2 pos=new Vector2(left,y+Mathf.Sin(t*1.85f+j*.73f)*d*.024f);
     PulseCell93(mana,j,count,pos,d,light,ref sz,ref full);
     if(sz<=0)continue;
     if(full>0)Mark(icons[17],pos,sz*2.22f,Alpha(light,(.38f+.16f*power)*full));
     Mark(disk,pos,sz*.80f,Alpha(navy,.78f));
     Rect r=lumina.cells[(mana?0:cyan?50:25)+Mathf.Min(j,19)];
     float u=pos.x-sz*.5f,v=pos.y-sz*.5f;
     if(full>.001f){
       Paint(lumina.orbs,cyan?new Color(.70f,1,1):mana?new Color(.75f,.9f,1):new Color(.95f,1,.75f));
       float top=v+sz*(1-full),uv=Mathf.Lerp(r.yMin,r.yMax,full);
       Vtx(u,top,r.xMin,uv);Vtx(u+sz,top,r.xMax,uv);Vtx(u+sz,v+sz,r.xMax,r.yMin);Vtx(u,v+sz,r.xMin,r.yMin);
       var hi=pos+new Vector2(-sz*.16f,-sz*.14f);
       Mark(icons[17],hi,sz*.91f,Alpha(light,.28f*power*full));
       if(j<2||mana&&energyFlash>Time.time)Mark(icons[16],hi,sz*.8f,Alpha(Color.white,.42f*power*full));
     }
     FlashCell93(mana,j,count,pos,d);
     left+=dir*(sz*.966f);
   }
 }
 void VitalHUD(){
   float s=Dim,d=Mathf.Min(s*.0515f,DisplayWidth*.037f);
   float x=DisplayWidth*.5f,y=Screen.height-s*.045f;
   float orb=d*.568f;
   OrbRow(true,energy/pool,x,y,orb);
   OrbRow(false,Mathf.Clamp01((float)Life/MaxLife),x,y,orb);
   // Blue masks are temporary native HP. Keep the green life fraction
   // unchanged and place one blue Orb per mask above its first cell, using identical spacing.
   float blue=BlueLife99;
   if(blue>0){
     float left=x+3.01f*orb;
     for(int i=0;i<Mathf.Min(blue,10);i++){
       if(i>0&&i%5==0)left+=orb*.51f;
       var q=new Vector2(left,y-1.02f*orb);
       float cell=orb*(1-i*.0215f);left+=cell*.966f;
       float part=Mathf.Clamp01(blue-i);
       Mark(icons[17],q,orb*1.62f,new Color(.12f,.76f,1,.59f*part));
       Rect uv=lumina.cells[50+i];
       float r=cell*.5f;
       Paint(lumina.orbs,new Color(.70f,1,1));
       float top=q.y+r-2*r*part,v=Mathf.Lerp(uv.yMin,uv.yMax,part);
       Vtx(q.x-r,top,uv.xMin,v);Vtx(q.x+r,top,uv.xMax,v);
       Vtx(q.x+r,q.y+r,uv.xMax,uv.yMin);Vtx(q.x-r,q.y+r,uv.xMin,uv.yMin);
     }
     if(blue>10)Word(new Vector2(left+.55f*orb,y-orb),"+"+(blue-10).ToString("0.#"),orb*.7f,ice);
   }
   // Draw all three halos behind the buttons so one never veils a neighbour's glyph.
   for(int i=0;i<3;i++){
     var p=new Vector2(x+(i-1)*.575f*d,y+(i==1?-.94f:0)*d);
     Mark(bindingsGlow[1],p,d*2.48f,new Color(.06f,.38f,1,.74f));
     SpinGlow(3,p,1.70f*d,Time.unscaledTime*.43f+i*2,new Color(.06f,.45f,1,.44f));
   }
   for(int i=0;i<3;i++){
     int n=(int)slots[i];var p=new Vector2(x+(i-1)*.575f*d,y+(i==1?-.94f:0)*d);
     if(n<0){Mark(disk,p,d*.8f,navy);Word(p,slotNames[i],d*.30f,ice);continue;}
     bool lit=skill==slots[i]||swing!=null&&n==0||bindPing[i]>Time.unscaledTime||flash&&n==7||Aiming&&aimMode==slots[i];
     BoundOrb(p,d,i,n,lit);
     if(cool[n]>Time.time||!CanSpend(SkillCost83((Skill)n))&&!(flash&&n==7))Mark(disk,p,d*.93f,new Color(.02f,.035f,.08f,.56f));
     var tag=p+new Vector2(0,d*.49f);float h=d*.40f,w=Mathf.Clamp(slotNames[i].Length*.29f,.4f,1.19f)*d;
     Box(tag.x-.5f*w,tag.y-.5f*h,w,h,Alpha(sky,.77f));Box(tag.x-.5f*w+1,tag.y-.5f*h+1,w-2,h-2,navy);
     Word(tag,slotNames[i],d*Mathf.Min(.285f,.52f/slotNames[i].Length),Color.white);
   }
   Banner95();
 }
}
}
