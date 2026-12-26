using UnityEngine;
namespace OriHall {
public partial class Bridge {
 int edge99;
 bool confirm99,neutral99;
 Vector2 Swatch99(int id){return At(-.586f+.129f*(id%6),.312f+.129f*(id/6));}
 Vector2 Arrow99(int dir){return At(dir*.798f,.48f);}
 bool ColorSeat99{get{return enabledOri&&hero&&!hero.cState.dead&&!hero.cState.transitioning&&
    !waking96&&benchPose70&&PlayerData.instance!=null&&PlayerData.instance.atBench;}}
 void OpenColors99(){
   if(skill!=Skill.None&&!castReleased)StopSkill();
   selected96=Mathf.Clamp(progress81.color,0,hues84.Length-1);
   edge99=step93=0;selectPulse=Time.unscaledTime;oldMouse87=Pointer;
   confirm99=Action87;neutral99=true;prevLeft=Input.GetMouseButton(0);
   PositionColor99();
 }
 void PositionColor99(){
   if(!colorCursor99||!colorFade99)return;
   colorFade99.forceRenderingOff=true;
   MoveCursor99(colorCursor99,edge99==0?Swatch99(selected96):Arrow99(edge99),edge99==0?1.14f:.94f);
 }
 void TurnColor99(PlayMakerFSM f,int dir){
   f.SendEvent(dir<0?"MOVE PANE L":"MOVE PANE R");
 }
 void ColorKeys99(PlayMakerFSM f){
   int raw=PanelPad130(Panel130.Book);
   if(raw!=0)oldMouse87=Pointer;
   if(!PadMode93&&raw==0)raw=Horizontal!=0?Horizontal:-Vertical*2;
   bool action=Action87,press=action&&!confirm99;confirm99=action;
   bool mouse=Input.GetMouseButton(0),click=mouse&&!prevLeft;prevLeft=mouse;
   if(neutral99&&raw==0)neutral99=false;
   int d=PrevDir93(neutral99?0:raw);
   int prior=selected96,edge=edge99;
   if(d!=0){
     if(Mathf.Abs(d)==1){
       if(edge99!=0){
         if(edge99==d){TurnColor99(f,d);return;}
         edge99=0;
       }else if(selected96%6==(d<0?0:5)){
         edge99=d;neutral99=true;
       }else selected96+=d;
     }else if(edge99==0)selected96=(selected96+d*3+hues84.Length)%hues84.Length;
   }
   if(click||(Pointer-oldMouse87).sqrMagnitude>1){
     oldMouse87=Pointer;
     for(int side=-1;side<=1;side+=2){
       if(!Near(Arrow99(side),.071f)&&!Near(At(side*.797f,.094f),.056f))continue;
       edge99=side;
       if(click){TurnColor99(f,side);return;}
     }
     for(int id=0;id<hues84.Length;id++)if(Near(Swatch99(id),.058f)){
       selected96=id;edge99=0;press|=click;break;
     }
   }
   if(prior!=selected96||edge!=edge99)selectPulse=Time.unscaledTime;
   if(press){
     if(edge99!=0){TurnColor99(f,edge99);return;}
     if(ColorSeat99&&progress81.color!=selected96){
       progress81.color=selected96;gearDirty84=true;selectPulse=Time.unscaledTime;
       // Update70 commits at this same bench once Inventory Control closes.
     }
   }
   PositionColor99();
 }
 void ColorHUD99(){
   float s=PageSize,t=Time.unscaledTime;
   int id=selected96,applied=Mathf.Clamp(progress81.color,0,hues84.Length-1);
   var tint=hues84[id];var center=At(.438f,.402f);
   Mark(icons[17],center,s*.73f,Alpha(tint,.22f));
   SpinGlow(4,center,s*.32f,t*.13f,Alpha(tint,.55f));
   SpinGlow(2,center,s*.36f,-t*.09f,Alpha(tint,.45f));
   Mark(icons[17],center,s*.41f,Alpha(tint,.51f));
   if(mapFace83)Mark(mapFace83,center,s*.32f,tint);
   PageWords(.438f,.627f,palettes84[id],.038f,Color.white);
   PageWords(.438f,.699f,applied==id?"正在使用":"当前  ·  "+palettes84[applied],.024f,pearl);
   for(int j=0;j<hues84.Length;j++){
     Vector2 pos=Swatch99(j);Color c=hues84[j];bool focus=edge99==0&&j==id;
     float r=s*(focus?.105f:.087f);
     Mark(icons[17],pos,r*1.83f,Alpha(c,focus?.78f:.34f));
     Mark(disk,pos,r*.96f,navy);
     Mark(gemTex[156],pos,r*1.03f,Alpha(pearl,focus?1f:.7f));
     Mark(disk,pos,r*.716f,c);
     Mark(icons[17],pos+new Vector2(-.12f,-.13f)*r,r*.54f,Alpha(Color.white,.75f));
     if(j==applied){
       Mark(disk,pos,r*.34f,Alpha(navy,.78f));
       Mark(icons[16],pos,r*.27f,Color.white);
     }
   }
   string hint=ColorSeat99?AcceptLabel131+"  选用颜色": "坐在长椅上才能更换颜色";
   if(edge99!=0)hint=AcceptLabel131+"  翻页";
   if(PadMode93)hint+="      B  关闭";
   PageWords(0,.94f,hint,.022f,pearl);
 }
}
}
