using System;
using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
internal sealed partial class SpiritLight {
 public Bridge kit;
 static Color FadeColor(Color c,float a){c.a=a;return c;}
 void Stamp(Vector2 p,float w,float h,float a,Color c,int tex,float u0=0,float u1=1){
   if(c.a<=.003f||w<=.001f||h<=.001f)return;
   var n=new Vector2(Mathf.Cos(a),Mathf.Sin(a));var x=n*w;var y=new Vector2(-n.y,n.x)*h;
   Quad(p-x-y,p-x+y,p+x+y,p+x-y,c,c,tex,u0,.01f,u1,.99f);
 }
 public void Burst(Vector2 p,int count,Color c,float v,float life){
   if(MoonOn)return;
   time=Time.time;
   for(int i=0;i<count;i++){
     var a=Rand()*6.283185f;
     int k=particleCursor;
     Particle(p,new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(v*(.28f+Rand())),.06f+.145f*Rand(),life*(.46f+.77f*Rand()),4);
     motes[k].color=c;
   }
 }
 public void Pool(Vector2 p,float size,Color c,float amount){
   Glow(p-foot,size,size,FadeColor(c,amount));
 }
 public void Flare(Vector2 at,float radius,Color c,float intensity){
   Vector2 p=at-foot;
   Glow(p,radius*2.4f,radius*2.4f,FadeColor(c,intensity*.29f));
   Glow(p,radius,radius,FadeColor(c,intensity*.58f));
   Glow(p,radius*.38f,radius*.38f,FadeColor(Color.white,.61f*intensity));
   Stamp(p,radius*.50f,radius*.50f,time,FadeColor(Color.white,.53f*intensity),8);
 }
 public void Glyph(Vector2 at,float w,float h,float a,Color c,float opacity,int tex){
    Stamp(at-foot,w,h,a,FadeColor(c,opacity),tex);
 }
 public void TrailPart(Vector2 a,Vector2 b,float wA,float wB,Color tint,float start,float end,Vector2 normal=default(Vector2)){
   Vector2 v=b-a;if(v.sqrMagnitude<.000001f)return;
   Vector2 n=normal.sqrMagnitude>.5f?normal:new Vector2(-v.y,v.x).normalized;
   a-=foot;b-=foot;
   for(int j=0;j<2;j++){
     float radius=j==0?4.1f:1f;
     Vector2 l=n*wA*radius,r=n*wB*radius;
     Color hue=j==0?tint:Color.Lerp(tint,Color.white,.54f);
     float opacity=j==0?.34f:.92f;
     Quad(a-l,a+l,b+r,b-r,FadeColor(hue,opacity*start),FadeColor(hue,opacity*end),0,.48f,0,.52f,1);
   }
 }
 public void Flame(Vector2 at,float w,float h,float a,Color c,float opacity){
   // regularSpiritFlameA is one elongated streak with its core at the left.
   float ang=a+Mathf.PI*.5f+.085f*Mathf.Sin(time*10+at.x);
   Vector2 d=new Vector2(Mathf.Cos(ang),Mathf.Sin(ang));
   Stamp(at-foot+d*h*.77f,h,w,ang,FadeColor(c,opacity),11);
 }
 public void Beam(Vector2 a,Vector2 b,float width,Color c,float intensity){
   if((a-b).sqrMagnitude<.00001f)return;
   Line(a-foot,b-foot,width*3.75f,FadeColor(c,intensity*.42f));
   Line(a-foot,b-foot,width,FadeColor(c,intensity));
   Line(a-foot,b-foot,width*.34f,FadeColor(Color.white,intensity*.91f));
 }
}
public partial class Bridge {
 struct Ring {public Vector2 p;public float r,start,life;public Skill kind;}
 struct Pin {public Vector2 p,pivot;public float time;}
 readonly List<Ring> rings=new List<Ring>();
 readonly List<Pin> hammerTrail=new List<Pin>();
 float emit,nextRibbon;
 void Pulse(Vector2 at,float r,float life,Skill k,int n){
   if(lumina.MoonOn)return;
   if(rings.Count>=40)rings.RemoveAt(0);
   rings.Add(new Ring{p=at,r=r,life=life,start=Time.time,kind=k});
   if(r>2.4f&&n>8){
     for(int i=0;i<n;i++)lumina.Burst(at+Polar(i*2.39996f,Mathf.Min(r*.59f,2.45f)*(.23f+.77f*(i%7)/6f)),1,Tint(k),Mathf.Min(12,r*2+1),life+.17f);
   }else lumina.Burst(at,n,Tint(k),Mathf.Min(12,r*3+1),life+.17f);
 }
 void ToolShow(string key,Vector3 origin,Vector3 feet){
   if(gear==null)return;
   gearVisible=false;
   for(int i=0;i<2;i++){
     if(i==toolIndex&&tool!=null&&key==pose&&skill!=Skill.None)gearVisible=gear[i].Show(rig.Hand,tool,toolTime,origin,feet,gearFade,i==0&&hero.cState.onGround,out head,lumina.MoonOn);
     else gear[i].Hide();
   }
   gripPos=rig.Hand.position-origin+feet;
   if(Time.time>=nextRibbon&&gearVisible&&skill==Skill.Smash&&hammer!=null&&hammerClock>=hammer.start-.145f&&hammerClock<=hammer.end+.075f){
     nextRibbon=Time.time+.009f;
     if(hammerTrail.Count==0||Vector2.Distance(hammerTrail[hammerTrail.Count-1].p,DrawHead125)>.10f)hammerTrail.Add(new Pin{p=DrawHead125,pivot=DrawGrip125,time=Time.time});
   }
 }
 internal void ExportHammer(float[] data,int i){
   if(gearVisible&&toolIndex==0&&skill==Skill.Smash&&gear!=null)gear[0].Export(data,i,gearFade);
   else if(gearVisible&&toolIndex==1&&skill==Skill.Arc&&gear!=null)gear[1].Export(data,i,gearFade);
 }
 internal int AppendHammerTrace(float[] data,int index,Vector2 feet,float time){
   if(hammerTrail.Count<2)return index;
   int first=index;
   foreach(var p in hammerTrail){
     float age=time-p.time;if(age>.10001f||age<0||index+SpiritLight.HitFloats>SpiritLight.HitEnd)continue;
     Vector2 tip=p.p-feet,center=p.pivot-feet;
     data[index++]=3639;data[index++]=age;data[index++]=tip.x;data[index++]=tip.y;
     data[index++]=center.x;data[index++]=center.y;
     data[index++]=0;data[index++]=-1000;data[index++]=1000;data[index++]=1;data[index++]=0;data[index++]=0;data[index++]=0;
   }
   return index-first>=2*SpiritLight.HitFloats?index:first;
 }
 void TripleShock(int dir){
   // SeinDoubleJumpPuppet.TrippleJumpAfterShock. The cached local downward
   // velocity fan rotates opposite the direction of propulsion.
   Vector2 origin=Center-Vector2.up*.24f;
   float angle=-dir*.64f;
   if(lumina.MoonOn)RangeBurst(2271,origin,.60f,.46f,.93f,angle);
   else{
     tripleOrigin=origin;tripleAngle=angle;tripleSince=Time.time;
   }
 }
 Vector2 tripleOrigin;
 float tripleSince=-10,tripleAngle;
 void DrawTriple(float t){
   if(t<0||t>=.4f)return;
   float fade=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((t-.10f)/.28f));
   var color=new Color(.34f,.83f,1);
   float size=.4f+8*t;
   lumina.Glyph(tripleOrigin,size,size,tripleAngle,color,fade*.55f,13);
   for(int k=0;k<21;k++){
     Vector2 ray=Polar(tripleAngle+.265f*Mathf.Sin(k*3.71f),1);
     float dist=(13+(k%7)*3)*t;
     var tip=tripleOrigin+ray*dist;
     lumina.TrailPart(tip,tip-ray*Mathf.Min(dist,1.8f),.058f,.012f,color,fade,.12f*fade);
   }
 }
 void DrawLiveTrail(Shot s,Vector2 tip){
    if(lumina.MoonOn||s.path==null||s.path.Count==0)return;
    float age=s.alive?s.age-Time.fixedDeltaTime*(1-Mathf.Clamp01((Time.time-Time.fixedTime)/Time.fixedDeltaTime)):s.age;
    float span=s.bolt?.2f:s.charged?.212f:.16f;
    float fade=TrailFade(s);
    float bright=(s.bolt?(lumina.MoonOn?.48f:1):.68f)*fade;
    float width=(s.bolt?.094f:s.charged?.132f:.092f)*Size85;
    Color hue=s.bolt?new Color(.11f,.91f,1):new Color(.32f,.65f,1);
    float tail=0;
    for(int i=s.path.Count-1;i>=0;i--){
      var pin=s.path[i];float u=Mathf.Clamp01((age-pin.time)/span);
      if(u<=tail)continue;
      float a=1-tail*tail,b=1-u*u;
      lumina.TrailPart(tip,pin.p,width*(1-.68f*tail),width*(1-.68f*u),hue,a*bright,b*bright);
      tip=pin.p;tail=u;if(u>=1)break;
    }
 }
 void DrawShot(Shot s){
    var p=Vector2.Lerp(s.prev,s.p,Mathf.Clamp01((Time.time-Time.fixedTime)/Time.fixedDeltaTime));
    if(s.kind==Skill.Edge){
      if(!lumina.MoonOn){
        var dir=s.v.normalized;
        lumina.BeamTrail83(p-dir*(s.radius*WavePivot83),dir,s.radius,WaveAge83(s),WaveAlpha83(s));
      }
      return;
    }
    if(OriginalLight(s.kind))return;
    if(s.kind==Skill.Arc||s.bolt)DrawLiveTrail(s,p);
    if(s.bolt){lumina.Flare(p,.36f,new Color(.16f,.96f,1),.86f);return;}
    var c=Tint(s.kind);float phase=Time.time;var n=s.v.normalized;float a=Mathf.Atan2(n.y,n.x);
    switch(s.kind){
    case Skill.Star:
      float angle=phase*(s.spin>0?Wisp.HeldSpin:Wisp.Spin)*Mathf.Deg2Rad;
      float size=(s.spin>0&&!s.returning?1.18f:.79f)*Size85;
      lumina.Pool(p,size*2,c,.19f);lumina.Glyph(p,size,size,angle,c,.84f,4);
      lumina.Glyph(p,size*.92f,size*.92f,angle+1,c,.5f,10);
      lumina.Flare(p,size*.38f,c,.39f);break;
    case Skill.Burst:
      if(s.path!=null){
        Vector2 prev=p;
        for(int i=s.path.Count-1;i>=0;i--){
          float age=s.age-s.path[i].time,fade=Mathf.Clamp01(1-age/.30f);
          if(fade<=0)break;
          lumina.Beam(prev,s.path[i].p,.085f*fade,c,fade*fade*.62f);prev=s.path[i].p;
        }
      }
      lumina.Flare(p,(s.charged?.82f:.59f)*Size85,c,.62f);
      for(int j=0;j<6;j++)lumina.Glyph(p,.48f*Size85,.26f*Size85,j*1.0472f+phase*3,c,.22f,s.charged?14:15);
      lumina.Glyph(p,.53f*Size85,.53f*Size85,phase*2,c,.55f,7);
      lumina.Flame(p+Vector2.up*.19f*Size85,.72f*Size85,.94f*Size85,0,c,.87f);
      if(s.charged)lumina.Glyph(p,.93f*Size85,.93f*Size85,-phase*2,Color.white,.42f,7);
      break;
    case Skill.Sentry:
      float k=SourceCurves.At(FeedbackCurves.Twinkle,Mathf.Repeat(s.age,1));
      lumina.Pool(p,1.28f*Size85,c,.23f*k);
      lumina.Flare(p,.42f*Size85,c,.80f*k);
      break;
    case Skill.Spike:
      lumina.Beam(p-n*Mathf.Min(5.4f*Size85,s.travel),p,.202f*Size85,c,.87f);
      lumina.Glyph(p-n*(1.96f*Size85),2.35f*Size85,.75f*Size85,a+Mathf.PI,c,1,6);
      lumina.Flare(p,1.4f*Size85,c,1);break;
    case Skill.Arc:{
      lumina.Glyph(p-n*(.75f*Size85),.91f*Size85,.25f*Size85,a+Mathf.PI,c,1,6);lumina.Flare(p,(s.charged?.68f:.49f)*Size85,c,.78f);break;
    }
    case Skill.Bash:
      lumina.Beam(p-n*1.6f,p,.12f,c,.89f);lumina.Flare(p,.64f,c,.83f);break;
    }
 }
 void DrawCast(float dt){
   var state=this.skill==Skill.None?spell133:null;
   Skill skill=state==null?this.skill:state.kind;
   float hold=state==null?this.hold:state.held;
   bool castReleased=state==null?this.castReleased:!state.charging;
   bool skillFired=state==null?this.skillFired:state.fired;
   if(OriginalLight(skill))return;
   Color c=Tint(skill);Vector2 p=DrawCenter125;
   float time=Time.time,amount=Mathf.Clamp01(hold/.58f);
   if(skill==Skill.Smash){
     if(!gearVisible||lumina.MoonOn)return;
     lumina.Beam(DrawGrip125,DrawHead125,.082f,c,gearFade*.41f);
     lumina.Flare(DrawHead125,.95f+amount*.55f,c,(.32f+amount*.28f)*gearFade);
     if(!lumina.MoonOn&&hammerClock>0&&hammer!=null&&hammerClock>=hammer.start-.12f&&hammerClock<hammer.end)
       lumina.Glyph(DrawHead125,1.35f,1.35f,time*5,c,.47f,8);
     p=DrawHead125;
   }else if(skill==Skill.Arc||skill==Skill.Burst||skill==Skill.Spike){
     p=skill==Skill.Arc&&gearVisible?DrawGrip125+aim*.28f:DrawCenter125+aim*.79f;
     if(skill==Skill.Burst)lumina.Flare(p,.39f+.39f*amount,c,castReleased?.30f:.62f);
     else if(skill==Skill.Arc)lumina.Flare(p,.21f+.17f*amount,c,castReleased?.24f:.33f);
     if(!castReleased){
       if(skill==Skill.Burst){
         var v=BombVelocity();
         for(int i=1;i<=21;i++){
          float t=i*.063f;var pt=Center+v*t-Vector2.up*Wisp.BombGravity*Unit*(t*t*.5f);
          if(!ClearLine(i==1?Center:Center+v*(t-.063f)-Vector2.up*Wisp.BombGravity*Unit*((t-.063f)*(t-.063f)*.5f),pt))break;
          lumina.Flare(pt,.123f,c,1-i*.036f);
         }
       }else{
         Vector2 perp=new Vector2(-aim.y,aim.x);
         float ang=Mathf.Atan2(aim.y,aim.x);
         if(skill==Skill.Spike){
           float f=SpikePhase133;
           var mid=DrawCenter125+Vector2.up*.17f+aim*(1.06f-f*.70f);
           var point=mid+aim*(1.56f+f*.72f);
           var basePt=mid-aim*(1.35f+1.12f*f);
           lumina.Beam(basePt,point,.065f+.035f*f,c,.51f);
           lumina.Beam(point-aim*1.21f,point,.135f,c,.73f);
           lumina.Glyph(point-aim*.76f,1.08f,.44f,ang+Mathf.PI,Color.white,.93f,6);
           lumina.Glyph(point-aim*.63f,1.52f,.52f,ang,c,.46f,21);
           lumina.Flare(point-aim*.4f,.52f,c,.59f);
           lumina.Pool(point-aim*1.15f,2.29f,c,.15f);
           p=point-aim*.5f;
         }else{
           Vector2 bow=DrawCenter125+aim*1.08f;
           if(gearVisible&&Vector2.Distance(DrawHead125,DrawCenter125)<2.2f&&Vector2.Dot(DrawHead125-DrawCenter125,aim)>.83f)bow=Vector2.Lerp(bow,DrawHead125,.45f);
           lumina.Pool(DrawCenter125,2.98f,c,.05f+amount*.04f);
           lumina.Pool(bow,1.45f,c,.07f+amount*.059f);
           lumina.Beam(DrawCenter125-aim*.28f,bow+aim*.52f,.042f,c,.45f);
           for(int j=-1;j<=1;j+=2){
              var tip=bow+perp*j*.83f;
              lumina.Flare(tip,.28f,c,.39f);
              lumina.Beam(tip,DrawCenter125-aim*(amount*.34f),.022f,c,.32f);
           }
           if(gearVisible)lumina.Glyph(bow,.91f,.79f,ang,c,.18f+amount*.11f,21);
           p=bow+aim*.2f;
         }
         for(int j=0;j<8;j++){
            float t=Mathf.Repeat(time*1.7f+j*.381966f,1);
            Vector2 drift=Polar(j*2.4f+t*.85f,2.85f*(1-t));
            lumina.Flare(p+drift,.09f+.08f*t,c,Mathf.Sin(t*3.14159f)*.67f);
         }
       }
     }
   }else if(skill==Skill.Flap){
     // Fallback uses the feather animation and wind motes.
   }else if(skill==Skill.Heal){
     lumina.Pool(p,2.9f,c,.23f);
     lumina.Glyph(p,1.75f,1.75f,-time*3,c,.28f,7);
     for(int i=0;i<6;i++)lumina.Flare(p+Polar(i*1.047f+time*4,1.35f*(1-Mathf.Repeat(castTime,1))),.20f,c,.89f);
   }else{
     if(skill==Skill.Blaze)lumina.Flame(p,1.52f,1.62f,0,c,castReleased?.18f:.55f);
     lumina.Flare(p+Vector2.up*.83f,1.05f+amount*.68f,c,castReleased?.32f:.58f);
   }
   if((skill!=Skill.Smash||!lumina.MoonOn)&&(!skillFired||skill==Skill.Smash)&&Time.time>=emit){lumina.Burst(p,skill==Skill.Arc||skill==Skill.Spike?1:2,c,2.2f,.32f);emit=time+.035f;}
 }
 internal void Illuminate(float dt){
   if(!kitReady||hero==null||hull==null)return;
   // The trace feeds MoonTrail as well. Keep pruning it with either renderer.
   while(hammerTrail.Count>0&&Time.time-hammerTrail[0].time>.10f)hammerTrail.RemoveAt(0);
   if(lumina.MoonOn)return;
   RenderImpacts();DrawTriple(Time.time-tripleSince);
   float time=Time.time;var p=DrawCenter125;
   for(int i=0;i<shots.Count;i++)if(shots[i].alive)DrawShot(shots[i]);
   for(int i=0;i<fadingTrails.Count;i++)DrawLiveTrail(fadingTrails[i],fadingTrails[i].p);
   for(int i=0;i<rings.Count;i++){
     var ring=rings[i];float u=Mathf.Clamp01((time-ring.start)/ring.life);
     float r=ring.r*(1-(1-u)*(1-u)),intensity=(1-u)*(1-u);
     var c=Tint(ring.kind);
     lumina.Glyph(ring.p,r,r,u*1.62f,c,.42f*intensity,7);
     lumina.Glyph(ring.p,r*.96f,r*.96f,-u*2,c,.22f*intensity,13);
     lumina.Pool(ring.p,r*1.53f,c,.13f*intensity);
     lumina.Flare(ring.p,Mathf.Min(1.25f,r+.26f),c,intensity*.39f);
     if(ring.kind==Skill.Blaze||ring.kind==Skill.Burst)
      for(int j=0;j<13;j++)lumina.Flame(ring.p+Polar(j*.48332f,r*.82f),.58f,.94f,-j*.48332f,c,(1-u)*.38f*Mathf.Clamp01(r/2f));
   }
   for(int i=0;!lumina.MoonOn&&i<burning.Count;i++)if(burning[i].hp!=null){
     Vector2 at=burning[i].hp.transform.position;
     lumina.Flame(at+Vector2.up*.4f,1,1.28f,0,Tint(Skill.Blaze),.91f);
     lumina.Pool(at,1.9f,Tint(Skill.Blaze),.47f);
   }
   if(flash||time-flashOff<1.5f){
     float size=GlowRadiusAt(time);
     float peak=flash?Mathf.Clamp01(1-(time-flashOn)/.29f):Mathf.Clamp01(1-Mathf.Abs(time-flashOff-1.31f)/.21f);
     if(!lumina.MoonOn&&peak>0)lumina.Flare(p,.72f+peak*.45f,new Color(.51f,.92f,1),peak*.89f);
     if(!lumina.MoonOn&&size>.01f){
     var c=Tint(Skill.Flash);float a=.94f+.06f*Mathf.Sin(time*4.9f);
     a*=Mathf.Clamp01(size*3);lumina.Pool(p,FlashReach*2*size,c,.047f*a);lumina.Pool(p,4.2f*size,c,.034f);
     lumina.Glyph(p,5.15f*size,5.15f*size,time*.47f,c,.25f,12);
     lumina.Glyph(p,FlashReach*size,FlashReach*size,-time*.36f,c,.20f,13);
     lumina.Flare(p+Vector2.up*1.55f,.49f,c,.46f);
     for(int i=0;i<9;i++)lumina.Flare(p+Polar(2.4f*i+time*.37f,size*(3.97f+.36f*Mathf.Sin(time*1.8f+i))),.078f+.036f*(i%3),c,.55f+.35f*Mathf.Sin(time*3+i));
   }
   }
   if(Aiming&&!lumina.MoonOn){
     var c=Tint(aimMode);var core=p+Vector2.up*.12f;
     float charge=Mathf.Clamp01((Time.unscaledTime-uiSince)*4);
     lumina.Pool(core,1.66f,c,.14f+.056f*charge);
     lumina.Flare(core,.34f,c,.18f);
     if(aimMode==Skill.Launch)lumina.Beam(core-aim*1.38f,core-aim*3.43f,.036f,new Color(.85f,.62f,1),.47f);
     for(int i=0;i<5;i++){
       float k=Mathf.Repeat(Time.unscaledTime*1.9f+i*.2f,1);
       lumina.Flare(core-aim*(.28f+1.36f*k)+Polar(i*2.39f,k*.39f),.10f,c,1-k);
     }
   }else if(flight>0&&!lumina.MoonOn){
     bool jet=flightType==Skill.Launch;
     float fade=jet?LaunchTrail136(flightTotal-flight,flight):Mathf.Min(1,flight*10);
     if(fade>.001f){
       var c=Tint(flightType);var dir=flightDir;
       if(jet){
         float dist=LaunchLength136((p-jetStart).magnitude/Size85,fade)*Size85;
         for(int j=0;j<8;j++){
           float u=j/8f;
           lumina.Beam(p-dir*dist*(u+.125f),p-dir*dist*u,(.43f-u*.32f)*fade,c,(1-u*.61f)*.89f*fade);
         }
       }
       lumina.Glyph(p,2.36f,1.19f,Mathf.Atan2(dir.y,dir.x),Color.white,.83f*fade,21);
       lumina.Flare(p,1.63f,c,.65f*fade);
     }
   }else if(!Aiming&&flight<=0&&(skill!=Skill.None||spell133!=null))DrawCast(dt);
   for(int j=1;!lumina.MoonOn&&j<hammerTrail.Count;j++){
     Pin b=hammerTrail[j];float f=1-(time-b.time)*10;
     // The auxiliary streak should fade into the source curved trail.
     lumina.Beam(hammerTrail[j-1].p,b.p,.26f*f,Tint(Skill.Smash),f*.31f);
   }
 }
}
}
