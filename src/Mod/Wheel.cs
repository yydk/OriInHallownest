using UnityEngine;
namespace OriHall {
public partial class Bridge {
 Camera hudCamera;
 Font language;
 Texture2D disk;
 static readonly Color sky=new Color(.52f,.91f,1),navy=new Color(.02f,.047f,.124f,.94f);
 float DisplayWidth{get{return hudCamera==null?Screen.width:hudCamera.pixelWidth;}}
 float Dim{get{return Mathf.Min(Screen.height,DisplayWidth* .8f);}}
 // Match the WotW radial order without changing any persisted spell IDs.
 static readonly int[] wheelOrder={0,2,3,1,4,5,9,10,6,7,8,11};
 Vector2 Middle{get{return new Vector2(DisplayWidth*.5f,Screen.height*.416f);}}
 static int SectorAt(Vector2 pt){
   int index=(Mathf.RoundToInt(Mathf.Atan2(pt.x,-pt.y)*Mathf.Rad2Deg/30f)+12)%12;
   return wheelOrder[index];
 }
 int SelectSector(){
  if(!PointerMode93)return Radial93();
  guide91=GuideIndex91(Pointer);if(guide91>=0)return -1;
  Vector2 pt=Pointer-Middle;
  if(pt.sqrMagnitude<.008f*Dim*Dim){
    pt=new Vector2(Horizontal,-Vertical);if(pt.sqrMagnitude==0)return -1;
  }
  return SectorAt(pt);
 }
 Material uiMat;
 Texture activeTex;
 bool painting;
 void UIReady(){
   if(uiMat!=null)return;
   var hkFont=Modding.Menu.MenuResources.NotoSerifCJKSCRegular;
   language=hkFont&&hkFont.dynamic?hkFont:Font.CreateDynamicFontFromOSFont(new string[]{"SimSun","Microsoft YaHei UI","Microsoft YaHei","SimHei","Arial"},22);
   var shader=Shader.Find("UI/Default");if(shader==null)shader=Shader.Find("Sprites/Default");
   uiMat=new Material(shader);
   disk=new Texture2D(128,128,TextureFormat.RGBA32,true);
   for(int j=0;j<128;j++)for(int i=0;i<128;i++)disk.SetPixel(i,j,new Color(1,1,1,Mathf.Clamp01(63.5f-Vector2.Distance(new Vector2(i,j),new Vector2(63.5f,63.5f)))));
   disk.Apply(true,true);disk.filterMode=FilterMode.Trilinear;
   Note("HUD "+shader.name+" "+language.name);
 }
 void EndPaint(){if(painting){GL.End();painting=false;}activeTex=null;}
 void Paint(Texture texture,Color c){
   if(texture!=activeTex){
     EndPaint();uiMat.mainTexture=texture;uiMat.SetPass(0);GL.Begin(GL.QUADS);painting=true;activeTex=texture;
   }
   c.a*=bookAlpha87;GL.Color(c);
 }
 static void Vtx(float x,float y,float u,float v){GL.TexCoord2(u,v);GL.Vertex3(x,y,0);}
 static void UV(float x,float y,Vector2 uv){Vtx(x,y,uv.x,uv.y);}
 void RectMark(Texture img,float x,float y,float w,float h,Color c){
   Paint(img,c);Vtx(x,y,0,1);Vtx(x+w,y,1,1);Vtx(x+w,y+h,1,0);Vtx(x,y+h,0,0);
 }
 void Mark(Texture img,Vector2 p,float d,Color c){RectMark(img,p.x-d*.5f,p.y-d*.5f,d,d,c);}
 void Box(float x,float y,float w,float h,Color c){RectMark(Texture2D.whiteTexture,x,y,w,h,c);}
 void Word(Vector2 p,string text,float size,Color c){
  EndPaint();
  int px=Mathf.Max(11,Mathf.RoundToInt(size));
  language.RequestCharactersInTexture(text,px,FontStyle.Normal);
  int width=0;CharacterInfo info;
  foreach(char ch in text)if(language.GetCharacterInfo(ch,out info,px))width+=info.advance;
  float x=Mathf.Round(p.x-width*.5f),y=Mathf.Round(p.y+px*.37f);
  language.material.SetPass(0);GL.Begin(GL.QUADS);painting=true;c.a*=bookAlpha87;GL.Color(c);
  foreach(char ch in text){
   if(!language.GetCharacterInfo(ch,out info,px))continue;
   UV(x+info.minX,y-info.maxY,info.uvTopLeft);UV(x+info.maxX,y-info.maxY,info.uvTopRight);
   UV(x+info.maxX,y-info.minY,info.uvBottomRight);UV(x+info.minX,y-info.minY,info.uvBottomLeft);
   x+=info.advance;
  }
  EndPaint();
 }
 static Vector2 Polar(float rad,float size){return new Vector2(Mathf.Sin(rad),-Mathf.Cos(rad))*size;}
 static Color Alpha(Color c,float a){c.a=a;return c;}
 void Orb(Vector2 p,float d,int n,bool selected){
   Color tint=Tint((Skill)n);
   Mark(icons[17],p,d*2.1f,Alpha(tint,selected?.92f:.33f));
   Mark(disk,p,d,selected?Color.white:Alpha(sky,.7f));Mark(disk,p,d*.945f,navy);
   Mark(icons[17],p,d*1.09f,Alpha(tint,selected?.76f:.24f));
   Mark(icons[n],p,d*.79f,Color.white);
 }
 void WheelHUD(){
   float s=Dim;Vector2 center=Middle;
   Box(0,0,DisplayWidth,Screen.height,new Color(.003f,.009f,.034f,.80f));
   Mark(icons[17],center,s*1.24f,new Color(.15f,.32f,.68f,.62f));
   Mark(disk,center,s*.634f,new Color(.015f,.031f,.09f,.85f));
   Mark(icons[18],center,s*.596f,new Color(.35f,.86f,1,.22f));
   for(int j=0;j<120;j++)if(j%10!=0)Mark(disk,center+Polar(j*Mathf.PI/60,s*.319f),s*(j%5==0?.0042f:.002f),Alpha(sky,.65f));
   for(int j=0;j<wheelOrder.Length;j++){
     int n=wheelOrder[j];bool sel=hover==n;
     Vector2 p=center+Polar(j*Mathf.PI/6,s*.319f);
     float d=s*(sel?.118f:.096f);
     if(!CanUse81(n)){
       if(sel)Mark(icons[17],p,d*1.9f,Alpha(sky,.59f));
       Mark(disk,p,d*.87f,sel?sky:Alpha(dimText,.65f));Mark(disk,p,d*.83f,navy);
       Mark(gemTex[772],p,d*.59f,sel?Color.white:Alpha(pearl,.73f));
       continue;
     }
     Orb(p,d,n,sel);
     int index=System.Array.IndexOf(slots,(Skill)n);
     if(index>=0){
       Vector2 tag=p+new Vector2(0,d*.59f);
       Mark(disk,tag,s*.044f,sky);Mark(disk,tag,s*.04f,navy);Word(tag,slotNames[index],s*Mathf.Min(.021f,.035f/slotNames[index].Length),Color.white);
     }
   }
   Mark(disk,center,s*.463f,new Color(.014f,.030f,.080f,.92f));
   if(guide91>=0)Clue91(center,guide91,true);
   else if(hover>=0&&!CanUse81(hover))Clue91(center,hover,false);
   else if(hover<0){
     Word(center-Vector2.up*s*.044f,"精 灵 能 力",s*.042f,Color.white);
     Word(center+Vector2.up*s*.026f,Growth81?"指向问号查看线索":PointerMode93?"移动鼠标选择能力":"用方向选择能力",s*.023f,sky);
     Word(center+Vector2.up*s*.083f,"能量    "+energy.ToString("0.##")+" / "+pool,s*.021f,Color.white);
   }else{
     Mark(icons[17],center-Vector2.up*s*.102f,s*.237f,Alpha(Tint((Skill)hover),.56f));
     Mark(icons[hover],center-Vector2.up*s*.102f,s*.095f,Color.white);
     Word(center-Vector2.up*s*.018f,skillNames[hover]+(System.Array.IndexOf(upgradeSkills,hover)<0?"":Upgraded(hover)?" Ⅱ":" Ⅰ"),s*.034f,Color.white);
     bool volley=hover==2&&Charm83(26)&&Has(14);
     float price=SkillCost83((Skill)hover)*CostFactor;
     string cost=price<=0?"无需能量":hover==7?"持续消耗能量":
       volley?"满蓄连射":(hover==2||hover==6&&blazePlus)&&!Charm83(26)?"蓄力消耗更多能量":"消耗能量";
     Word(center+Vector2.up*s*.038f,cost,s*.021f,energy<price?new Color(1,.56f,.4f):sky);
     Word(center+Vector2.up*s*.095f,volley?"按住连续射出满蓄箭，能量不足时停止":hover==9&&Joni83?"乔尼的祝福已禁用再生":hover==9&&Charm83(34)?"按住再生，恢复更多生命":hover==2&&Piercing83?"贯穿敌人，碰到地形停止":hover==4&&!starPlus?"投出回旋星，飞至极限或撞墙后返回":hover==6&&!blazePlus?"点按引燃周围敌人":Template93(help[hover]),s*.0175f,Color.white);
     int slot=System.Array.IndexOf(slots,(Skill)hover);
     string trail=ExtraHint91(hover);
     if(slot>=0)Word(center+Vector2.up*s*.134f,"已装备    "+slotNames[slot],s*.0185f,Tint((Skill)hover));
     if(trail!=null)Word(center+Vector2.up*s*(slot>=0?.172f:.146f),trail,Mathf.Min(.0168f,.27f/trail.Length)*s,sky);
   }
   DrawTravel91();
   Word(new Vector2(center.x,Screen.height*.929f),"按 "+string.Join(" / ",slotNames)+" 装备      松开 "+Label93(11)+" 返回      "+(PadMode93?(Growth81?"十字键 ↓ 线索 / ↑ 技能":"十字键左右逐项选择"):Growth81&&!PointerMode93?"上下切换线索":journey70?Label93(17)+" 背包":"P 精灵碎片"),s*.021f,Color.white);
 }
 Vector2 ScreenPoint(Vector2 world){
   Vector3 v=Camera.main.WorldToScreenPoint(new Vector3(world.x,world.y,hero.transform.position.z));
   return new Vector2(v.x+(DisplayWidth-Screen.width)*.5f,Screen.height-v.y);
 }
 void AimHUD(){
   float s=Dim;
   if(Aiming){
     if(lumina.MoonOn)return;
     Vector2 p=ScreenPoint(Center);
     var v=new Vector2(aim.x,-aim.y);float w=s*.176f;
     var normal=new Vector2(-v.y,v.x);
     Vector2 start=p+v*s*.042f,end=start+v*w;
     // Stagger the soft core along the direction of the original bash arrow.
     for(int j=0;j<10;j++){
       float u=.08f+j*.074f;
       Vector2 spot=start+v*w*u;
       Mark(icons[17],spot,w*(.18f+.205f*u),Alpha(new Color(.23f,.76f,1),u*.40f));
       Mark(icons[17],spot,w*.115f,Alpha(sky,u*.76f));
     }
     for(int i=0;i<3;i++){
       float mul=i==0?1.82f:i==1?1.26f:1f;
       var n=normal*w*.146f*mul;
       var bias=v*(i==0?-.010f:0)*s;
       Mark(icons[17],end-v*w*.20f,w*(i==0?.65f:.39f),Alpha(sky,i==0?.32f:.2f));
       Paint(icons[13],i==2?Color.white:Alpha(sky,i==0?.17f:.50f));
       Vtx(start.x-n.x+bias.x,start.y-n.y+bias.y,0,1);Vtx(end.x-n.x+bias.x,end.y-n.y+bias.y,1,1);
       Vtx(end.x+n.x+bias.x,end.y+n.y+bias.y,1,0);Vtx(start.x+n.x+bias.x,start.y+n.y+bias.y,0,0);
     }
   }else if(bashHint!=null&&bashHint.Valid&&Time.time>=bashNext&&Camera.main!=null){
     var p=ScreenPoint(bashHint.At);float r=s*.053f;
     Mark(icons[15],p,r*2,Alpha(sky,.45f+.2f*Mathf.Sin(Time.time*7)));
     Mark(icons[12],p-Vector2.up*r,r*.56f,Color.white);
   }
 }
 void AbilityGUI(Camera cam){
   if(cam==null||cam!=hudCamera||!kitReady||!ready||(!enabledOri&&!return95)||hero==null||hero.cState==null||hero.cState.dead||hero.cState.transitioning||GameManager.instance==null||GameManager.instance.isPaused&&!return95||!hero.gameObject.activeInHierarchy||!return95&&!benchPose70&&!hero.acceptingInput&&!ownsClock&&!hero.cState.recoiling&&hero.controlReqlinquished)return;
   GL.PushMatrix();
   try{
    UIReady();GL.LoadPixelMatrix(0,DisplayWidth,Screen.height,0);
    if(setup93){DrawSettings93();PointerHUD();return;}
    if(benchPose70){BenchHUD96();return;}
    if(wheel){if(ShopOpen84)ShopHUD84();else WheelHUD();PointerHUD();return;}
    ShopPrompt84();Prompt90();EnemyHUD80();VitalHUD();CompatCell93();DrawNotices88();
    if(Camera.main!=null){AimHUD();LightLabels84();}PointerHUD();
   }catch(System.Exception e){if(kitWarn++<4)Note("isolated HUD "+e);}finally{EndPaint();GL.PopMatrix();}
 }
}
}
