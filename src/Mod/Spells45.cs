using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // Hermite keys from ChakramProjectile (21980) and SpiritTurret (21976).
 static readonly float[] starVelocity={0,.868276536f,.818170726f,.818170726f,
   .600163639f,1,.0108043756f,-4.32080173f,1,.150000006f,-.282357782f,-.282357782f};
 static readonly float[] turretVelocity={0,0,16.9995f,0, 2.6f,18.5f,11.2363f,11.2363f, 4,40,15.3571f,15.3571f};
 static readonly float[] windStrength={0,15,-.008f,-.008f,19.874f,1.094f,-1.275f,-1.275f};
 static readonly float[] glowIn={0,0,5.074f,5.074f,.4f,1,0,0};
 static readonly float[] glowOut={0,1,0,0,.117f,.89f,-.028f,-.028f,.282f,.957f,-.112f,-.112f,.411f,.778f,-.194f,-.194f,.622f,.908f,0,0,1.5f,.003f,-1.853f,-1.853f};
 float flashOn,flashOff=-10,initialGlow,initialRadius;
 bool cancelledGlow;
 const float FullBlaze=MoveData133.BlazeCharge;
 internal Vector2 UpperOffset(Vector2 anchor,float age){
   Vector2 baseShift=Vector2.down*.79f;
   if(skill!=Skill.Smash||hammer!=skyHammerUp)return baseShift;
   return baseShift+Vector2.ClampMagnitude(Center-anchor,1.85f)*Mathf.Clamp01((.35f-age)*10f);
 }
 void CloseGlow(){
    if(!flash)return;
    ReleaseSound("glow");Cue("quickGlowExplosionEnd",.35f);
    initialGlow=SourceCurves.At(glowIn,Time.time-flashOn);
    initialRadius=GlowRadiusAt(Time.time);cancelledGlow=energy>0;
    flashOff=Time.time;flash=false;Pulse(Center,2,.2f,Skill.Flash,12);
 }
 float GlowRadiusAt(float time){
    if(flash)return SourceCurves.At(FeedbackCurves.GlowOpen,Mathf.Max(0,time-flashOn));
    return Mathf.Clamp01(initialRadius*SourceCurves.At(cancelledGlow?FeedbackCurves.GlowCancel:FeedbackCurves.GlowEnd,time-flashOff));
 }
 // The history is independent of the repeating burst particle cache. Points
 // are local to the interpolated ball, newest first, every 1/75 second.
 static void SampleHistory(Shot ball,Vector2 local,Vector2 feet,float blend,float[] data,int slot){
   int off=SpiritLight.PathBase+slot*SpiritLight.PathFloats;
   float now=Mathf.Max(0,ball.age-Time.fixedDeltaTime*(1-blend));
   var pins=ball.path;int n=pins==null?-1:pins.Count-1;
   var pos=local+feet;
   float then=now;Vector2 last=pos;
   while(n>=0&&pins[n].time>=now)n--;
   for(int j=0;j<25;j++){
     float at=now-j/75f;
     while(n>=0&&pins[n].time>at){then=pins[n].time;last=pins[n--].p;}
     var sample=n>=0?Vector2.Lerp(pins[n].p,last,Mathf.InverseLerp(pins[n].time,then,at)):last;
     data[off++]=sample.x-pos.x;data[off++]=sample.y-pos.y;
   }
 }
 static float LoopTail(float t,float start,float length){
    return t<start?t:start+Mathf.Repeat(t-start,length);
 }
 // Only emitter centers come from the host. Textures, meshes, UV animations
 // and vertex/pixel programs are read from the local Moon pack.
 void DrawSpells(float[] data,ref int index,Vector2 feet,float time,float blend){
    Vector2 center=DrawCenter125-feet;
    if(flash||time-flashOff<1.5f){
      float life=time-flashOn;
      float radius=GlowRadiusAt(time);
      float light=flash?Mathf.Lerp(.55f,1,SourceCurves.At(glowIn,life)):initialGlow*Mathf.SmoothStep(0,1,radius*3.6f);
      // The first 16 cached mesh frames already contain the opening keys.
      // Hold them at the full-radius key while applying the source curves to
      // every layer together. This includes the outer particle shell.
      if(radius>.008f)RangedDraw(data,ref index,4489,center,LoopTail(life,.52f,1.04f),1.16f*radius,0,.66f*light);
    }
    int ballIndex=0,trailIndex=Wisp.MaxBombs;
    for(int j=0;j<shots.Count;j++){
      Shot a=shots[j];if(!a.alive)continue;
      float t=Mathf.Max(.008f,a.age);Vector2 local=Vector2.Lerp(a.prev,a.p,blend)-feet;
      float direction=Angle44(a.v);
      if(a.kind==Skill.Edge){
        DrawElegy83(a,local,data,ref index);
      }else if(a.kind==Skill.Sentry){
        if(a.bolt){
          DrawFlightTrail(a,local,feet,blend,data,ref index,ref trailIndex);
        }else{
          float fading=a.life-t;
          float pulse=SourceCurves.At(FeedbackCurves.Twinkle,Mathf.Repeat(t,1));
          float open=Mathf.SmoothStep(.14f,1,Mathf.Min(1,t*9));
          float present=Mathf.SmoothStep(0,1,Mathf.Clamp01(fading/.17f));
          // Keep the steady glow when the particle cache wraps. Only the
          // butterfly material reads the absolute 40Hz sprite-sheet clock.
          int before=index;
          RangedDraw(data,ref index,6950,local,LoopTail(t,.9f,.9f),1.39f*open,Mathf.Sin(t*5)*.075f,.67f*present);
          if(index!=before){data[index-2]=t;data[index-1]=pulse;}
        }
      }else if(a.kind==Skill.Arc){
        DrawFlightTrail(a,local,feet,blend,data,ref index,ref trailIndex);
      }else if(a.kind==Skill.Star||a.kind==Skill.Burst){
        DrawProjectile134(a,local,feet,blend,data,ref index,ref ballIndex);
      }
    }
    for(int j=0;j<fadingTrails.Count;j++){
      Shot a=fadingTrails[j];
      DrawFlightTrail(a,a.p-feet,feet,1,data,ref index,ref trailIndex);
    }
    if(skill==Skill.Heal){
      RangedDraw(data,ref index,5418,center+Vector2.up*.16f,LoopTail(castTime,.20f,1),.79f,0,.84f);
    }else if(spell133!=null&&spell133.kind==Skill.Blaze){
      if(spell133.charging){
        float q=Mathf.Clamp01(spell133.held/FullBlaze);
        RangedDraw(data,ref index,4598,center,spell133.held,.47f+.33f*q,0,.50f*Mathf.Min(1,q*5));
      }else if(spell133.full&&!spell133.fired){
        RangedDraw(data,ref index,6238,center,spell133.time,.46f,0,.50f);
      }
    }else if(skill==Skill.Burst&&!skillFired){
      float q=Mathf.Clamp01(hold/Wisp.BombCharge);
      Vector2 hand=DrawGrip125-feet;
      if((hand-center).sqrMagnitude>5)hand=center+aim*.54f;
      RangedDraw(data,ref index,2660,hand,hold,2f+q,0,.93f);
      float fireAge=hold+(castReleased?castTime:0)+blend*Time.fixedDeltaTime;
      DrawHeldFlame82(data,ref index,hand,fireAge,1.12f+q*.82f,q*.78f);
      if(!castReleased&&hold>Wisp.QuickThrow){
        Vector2 from=Center,velocity=BombVelocity();
        for(int n=1;n<=16;n++){
          float dt=.073f*n;
          Vector2 pos=Center+velocity*dt-Vector2.up*(Wisp.BombGravity*Unit*dt*dt*.5f);
          if(!ClearLine(from,pos))break;
          RangedDraw(data,ref index,2660,pos-feet,.16f,.74f,0,.81f-.036f*n);from=pos;
        }
      }
    }
 }
 static void DrawProjectile134(Shot a,Vector2 local,Vector2 feet,float blend,float[] data,ref int index,ref int ballIndex){
      float cursor=Mathf.Max(0,a.age-Time.fixedDeltaTime*(1-blend));
      float t=Mathf.Max(.008f,cursor),direction=Angle44(a.v);
      if(a.kind==Skill.Star){
        bool hold=a.spin>0&&!a.returning;
        float spin=hold?Wisp.HeldSpin:Wisp.Spin;
        float angle=a.turn-(a.age-cursor)*Mathf.Deg2Rad*spin;
        // Always reserve the disc, even if the shared particle queue is full.
        RangedDraw(data,ref index,4579,local,t,a.starScale,angle);
        if(hold)RangedDraw(data,ref index,7465,local,Mathf.Max(.008f,a.spin-a.age+cursor),.76f,0,.94f);
        // MeshTrail 20742 consumes chronological, world-space points. Resample
        // the 360 ms strip at the material's 60 Hz rate, including the head.
        int room=(SpiritLight.HitEnd-index)/SpiritLight.HitFloats-8;
        if(a.path==null||a.path.Count==0||room<2)return;
        int n=0;
        float span=Mathf.Min(.36f,cursor-a.path[0].time);
        if(span<=.00001f)return;
        int segments=Mathf.Min(room-1,Mathf.CeilToInt(span*60));
        Vector2 last=Vector2.zero;bool first=true;
        for(int j=segments;j>=0;j--){
          float age=span*j/segments,at=cursor-age;
          while(n+1<a.path.Count&&a.path[n+1].time<=at)n++;
          Pin from=a.path[n];bool more=n+1<a.path.Count&&a.path[n+1].time<=cursor;
          Vector2 end=more?a.path[n+1].p:local+feet;
          float next=more?a.path[n+1].time:cursor;
          var point=j==0?local:Vector2.Lerp(from.p,end,Mathf.InverseLerp(from.time,next,at))-feet;
          if(!first&&(point-last).sqrMagnitude<.000144f)continue;
          RangedDraw(data,ref index,5308,point,age,1,0,1,1,a);
          last=point;first=false;
        }
      }else if(a.kind==Skill.Burst){
        float scale=a.fragment?.50f:a.charged||a.redirected?.83f:.91f;
        int before=index;
        RangedDraw(data,ref index,a.fragment?2345:a.charged||a.redirected?2413:6231,local,LoopTail(t,.25f,.59f),scale,direction,1);
        if(index!=before&&ballIndex<Wisp.MaxBombs){
          SampleHistory(a,local,feet,blend,data,ballIndex);
          data[index-7]=++ballIndex;
          data[index-2]=a.path!=null&&a.path.Count>0?Mathf.Max(0,cursor-a.path[0].time):0;
        }
      }
 }
 const float ImpactTime134=.73f;
 static float ImpactSize134(bool full){return full?.75f:.94f;}
 static float ImpactFlash134(bool full){return full?4.7f:3.55f;}
 void HitSpell(Shot a){
   switch(a.kind){
     case Skill.Sentry:
       if(a.bolt)RangeBurst(2596,a.p,1.38f,.28f);
       else RangeBurst(3025,a.p,.59f,.43f);
       break;
     case Skill.Burst:
       bool full=a.charged||a.redirected;
       if(a.fractures)RangeBurst(5762,a.p,.80f,.64f,1,Angle44(a.v));
       else if(a.fragment)RangeBurst(3028,a.p,.50f,.41f,.44f);
       else {
         RangeBurst(full?3023:7074,a.p,ImpactSize134(full),ImpactTime134,1);
         RangeBurst(2660,a.p,ImpactFlash134(full),.112f,1);
       }
       break;
     case Skill.Star:RangeBurst(7226,a.p,1,.31f);break;
     default:ShotHit44(a);break;
   }
 }
}
}
