using UnityEngine;
namespace OriHall {
public partial class Bridge {
 internal bool LiveAim{get{return Aiming;}}
 bool OriginalLight(Skill kind){
   return lumina.MoonOn&&(kind==Skill.Arc||kind==Skill.Spike||kind==Skill.Bash||kind==Skill.Launch||(int)kind>=(int)Skill.Star&&(int)kind<=(int)Skill.Flap);
 }
 static float ArrowSize44(Skill which,float t){
   return which==Skill.Bash?SourceCurves.At(SourceCurves.BashEnter,t)*1.066f:SourceCurves.At(SourceCurves.LaunchEnter,t);
 }
 // The jet belongs to the initial propulsion, even when the combo move
 // remains active afterward. Neither renderer owns or modifies flight time.
 const float LaunchTrailMax136=7.2f;
 internal static float LaunchTrail136(float age,float left){
   if(age<0||left<=0||age>=.30f)return 0;
   float t=Mathf.Clamp01((age-.12f)/.18f);
   return (1-t*t*(3-2*t))*Mathf.Clamp01(left*16f);
 }
 internal static float LaunchLength136(float distance,float fade){
   return Mathf.Min(LaunchTrailMax136,Mathf.Max(4.8f,distance))*(.4f+.6f*fade);
 }
 const float Turn90=1.570796327f;
 static float Angle44(Vector2 n){return Mathf.Atan2(n.y,n.x);}
 // One frame of a moving effect. Stretch is local X and rotation is in radians.
 static void RangedDraw(float[] data,ref int i,int root,Vector2 local,float age,float size,float angle,float opacity=1f,float stretch=1f,Shot arrow=null){
   if(i+SpiritLight.HitFloats>SpiritLight.HitEnd||opacity<=.001f||age<0||Mathf.Abs(local.x)>32||Mathf.Abs(local.y)>22)return;
   data[i++]=root;data[i++]=age;data[i++]=local.x;data[i++]=local.y;
   // Elegy takes the actual collision radius. All other calls provide source sizes.
   data[i++]=root==5006?size:size*Size85;data[i++]=stretch;data[i++]=0;data[i++]=-1000;data[i++]=1000;
   data[i++]=Mathf.Clamp01(opacity);data[i++]=angle;data[i++]=arrow==null?0:arrow.v.magnitude;data[i++]=arrow==null?0:arrow.gravity;
 }
 void RangeBurst(int root,Vector2 point,float size,float life,float alpha=1,float angle=0,float stretch=1){
   if(lumina.MoonOn)lumina.Burst44(root,point,size*Size85,life,alpha,angle,stretch);
 }
 // Interpolate the moving emitter, not the physics body. Contacts still use swept casts.
 internal int AppendRanged(float[] data,int i,Vector2 feet,float time){
   if(!kitReady||hero==null||hull==null)return i;
   if(hero.cState.dead){
     float age=time-deathAt70;
     if(age>=0&&age<1.25f)RangedDraw(data,ref i,2652,deathPivot103-feet,age,1.24f,0);
     return i;
   }
   Vector2 p=DrawCenter125-feet;float a=Angle44(aim);
   if(Aiming){
     float t=Time.unscaledTime-uiSince;
     // Retain the original aim arrow and local light. Omit the stretched pull strip.
     Vector2 pivot=p+Vector2.up*.12f*Size85;
     RangedDraw(data,ref i,2765,pivot,t,.29f,0,.33f+.18f*Mathf.Clamp01(t*3f));
     RangedDraw(data,ref i,aimMode==Skill.Bash?2477:7136,pivot,t,ArrowSize44(aimMode,t),a-Turn90);
   }else if(flight>0){
     float dist=(Center-jetStart).magnitude;
     float age=flightTotal-flight,alpha=Mathf.Clamp01(flight*16f);
     float theta=Angle44(flightDir);
     if(flightType==Skill.Launch){
       float fade=LaunchTrail136(age,flight);
       if(fade>.001f){
         float start=Mathf.Clamp01(1-age/.125f),size=.71f+.23f*start;
         float length=LaunchLength136(dist/Size85,fade);
         RangedDraw(data,ref i,4991,p-flightDir*(.56f*Size85),age+.042f,size,theta,fade,length/size);
       }
     }else{
       RangedDraw(data,ref i,2765,p,age,.36f,theta,.65f*alpha);
     }
   }else if(!skillFired){
     if(skill==Skill.Arc){
       float charge=SourceCurves.At(castAir?SourceCurves.BowAir:SourceCurves.BowGround,BowChargeTime(hold,castAir));
       float pull=Mathf.SmoothStep(0,1,Mathf.Clamp01(hold/.20203f));
       float width=rapidBow?Source62.RapidX:Mathf.Lerp(Source62.ArrowX,Source62.ChargedX,charge);
       float height=rapidBow?Source62.RapidY:Mathf.Lerp(Source62.ArrowY,Source62.ChargedY,charge);
       Vector2 notch=p-aim*(.12f+.29f*pull+.28f*charge)*Size85+Vector2.up*(.14f*Size85);
       if(gearVisible&&(head-Center).sqrMagnitude<6.25f)
         notch=Vector2.Lerp(notch,DrawHead125-feet,.40f);
       RangedDraw(data,ref i,6344,notch,.08f+Mathf.Repeat(hold,.39f),height*pull,a,.78f+.22f*pull,width/height);
     }else if(skill==Skill.Spike){
       float k=SpikePhase133;
       Vector2 mid=p+Vector2.up*(.17f*Size85)+aim*(1.06f-.7f*k)*Size85;
       RangedDraw(data,ref i,3550,mid,castTime,.51f+.54f*k,a-Turn90,Mathf.Clamp01(3*k));
     }
   }
   float blend=Mathf.Clamp01((time-Time.fixedTime)/Time.fixedDeltaTime);
   for(int j=0;j<shots.Count;j++){
     var shot=shots[j];if(!shot.alive||shot.kind!=Skill.Arc&&shot.kind!=Skill.Spike&&shot.kind!=Skill.Bash)continue;
     Vector2 tip=Vector2.Lerp(shot.prev,shot.p,blend)-feet;
     Vector2 n=shot.v.normalized;float theta=Angle44(n);
     float age=Mathf.Max(.008f,shot.age);
     if(shot.kind==Skill.Arc){
       float scale=shot.rapid?Source62.RapidX:shot.charged?Source62.ChargedX:Source62.ArrowX;
       Vector2 at=tip-n*(4.24f*scale*Size85);
       float h=shot.rapid?Source62.RapidY:shot.charged?Source62.ChargedY:Source62.ArrowY;
       RangedDraw(data,ref i,3475,at,Mathf.Min(age,.42f),h,theta,1,scale/h,shot);
     }else if(shot.kind==Skill.Spike){
       RangedDraw(data,ref i,4107,tip,.70f,1,theta,1,Mathf.Min(12,shot.travel/Size85));
       RangedDraw(data,ref i,3450,tip-n*Mathf.Min(2.05f*Size85,shot.travel*.43f),age,1.10f,theta-Turn90);
     }else if(!shot.mirror&&shot.original==null){
       RangedDraw(data,ref i,2171,tip-n*2.8f*Size85,.07f,1.35f,theta,.82f,2.08f);
     }
   }
   DrawSpells(data,ref i,feet,time,blend);
   return i;
 }
 void ShotHit44(Shot shot){
   float theta=Angle44(shot.v);
   switch(shot.kind){
    case Skill.Arc:
      RangeBurst(shot.charged?6028:6031,shot.p,shot.charged?1.05f:.86f,.40f,1,theta);
      if(shot.charged)RangeBurst(3490,shot.p,.51f,.32f,.70f,theta);
      break;
    case Skill.Spike:
      RangeBurst(shot.explosive?3489:3491,shot.p,shot.explosive?.46f*SpearExpansion:1.2f,shot.explosive?.21f:.145f,1,theta);
      break;
    case Skill.Bash:RangeBurst(2765,shot.p,.58f,.25f);break;
   }
 }
}
}
