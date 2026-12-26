using System;
using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Purchases are kept on the same bench transaction as geo and rank.
 static readonly int[] buys84={9,47,26,19,25,13,27,5,40,41,38,4,3};
 static readonly int[] coins84={120,120,90,80,80,100,60,60,80,100,40,40,60};
 static readonly int[] ups84={60,90,120};
 static readonly Dictionary<string,int> prices84=new Dictionary<string,int>{
   {"NOTCH_SALUBRA_1",90},{"NOTCH_SALUBRA_2",380},{"NOTCH_SALUBRA_3",680},{"NOTCH_SALUBRA_4",1050},
   {"HEARTPIECE_SLY_1",120},{"HEARTPIECE_SLY_2",400},{"HEARTPIECE_SLY_3",640},{"HEARTPIECE_SLY_4",1200},
   {"SOULPIECE_SLY_1",440},{"SOULPIECE_SLY_2",720},{"ITEM_LANTERN",1510}
 };
 static readonly string[] palettes84={"月白","浅海","薄荷","初樱","琥珀","暮紫","萤绿","雾灰","靛蓝","桑葚","暮红","松石","冰蓝","海棠","金橘","柠黄","竹青","蔚蓝","深海","紫藤","玫红","朱砂","赤金","夜灰"};
 static readonly Color[] hues84={Color.white,new Color(.47f,.84f,1.04f),new Color(.48f,1,.78f),new Color(1,.61f,.79f),new Color(1,.79f,.36f),new Color(.76f,.59f,1),new Color(.75f,1,.45f),new Color(.69f,.71f,.75f),new Color(.23f,.37f,.86f),new Color(.56f,.22f,.76f),new Color(.89f,.26f,.31f),new Color(.13f,.61f,.61f),
    new Color(.72f,.97f,1f),new Color(1f,.45f,.52f),new Color(1f,.51f,.16f),new Color(1f,.97f,.39f),new Color(.17f,.83f,.37f),new Color(.12f,.62f,1f),
    new Color(.12f,.23f,.59f),new Color(.56f,.41f,.99f),new Color(1f,.21f,.65f),new Color(.86f,.16f,.08f),new Color(.77f,.41f,.14f),new Color(.39f,.44f,.54f)};
 internal Color Palette84{get{
   var p=PlayerData.instance;
   var c=hues84[Mathf.Clamp(progress81.color,0,hues84.Length-1)];
   if(WearsVoid87(p))c=Color.Lerp(c,new Color(.57f,.57f,.59f),.31f);
   return c;
 }}
 string MarketText84(string key,string sheet,string original){
   var core=CoreText95(key);if(core!=null)return core;
   if(sheet=="Prices"){
     int value;
     if(Growth81&&prices84.TryGetValue(key,out value))return value.ToString();
   }
   if(journey70&&!palace84&&key.StartsWith("CHARM_NAME_",StringComparison.Ordinal)){
     string scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
     if(scene!="Room_Charm_Shop"&&scene!="Room_shop")return original;
     int c;if(int.TryParse(key.Substring(11),out c)&&(c==1||c==4||c==8||c==15)){
       foreach(var link in pairs84)if(link.charm==c&&!Found81(link.gem)&&gems[link.gem]!=null)
         return original+" + ？";
     }
   }
   return original;
 }
 readonly Dictionary<SpriteRenderer,int> itemLinks84=new Dictionary<SpriteRenderer,int>();
 void Bundle84(On.ShopItemStats.orig_OnEnable orig,ShopItemStats item){
   orig(item);
   if(!journey70||palace84)return;
   if(item.specialType==1||item.specialType==3){
     var icon=item.transform.Find("Item Sprite");
     if(icon)AddView95(icon.GetComponent<SpriteRenderer>(),item.specialType==3,true);
     return;
   }
   if(item.specialType!=2)return;
   foreach(var link in pairs84){
     if(item.playerDataBoolName!=link.flag||Found81(link.gem))continue;
     var child=item.transform.Find("Item Sprite");
     if(!child)return;
     var sprite=child.GetComponent<SpriteRenderer>();
     if(!sprite||itemLinks84.ContainsKey(sprite))return;
     itemLinks84[sprite]=link.gem;
     var pos=child.localPosition;
     pos.x-=.34f;child.localPosition=pos;child.localScale*=.63f;
     return;
   }
 }
 void ShowBundle84(Camera cam){
   if(!journey70||palace84||!kitReady||cam==null||cam!=hudCamera||itemLinks84.Count==0||GameCameras.instance==null)return;
   var hud=GameCameras.instance.hudCamera;if(hud==null)return;
   GL.PushMatrix();
   try{
     UIReady();GL.LoadPixelMatrix(0,DisplayWidth,Screen.height,0);
     bool stale=false;
     foreach(var pair in itemLinks84){
       var sprite=pair.Key;
       if(!sprite){stale=true;continue;}
       if(!sprite.enabled||!sprite.gameObject.activeInHierarchy||sprite.color.a<=.01f)continue;
       Vector3 v=hud.WorldToScreenPoint(sprite.bounds.center);
       var pos=new Vector2(v.x+(DisplayWidth-Screen.width)*.5f,Screen.height-v.y);
       float size=Dim*.045f;
       Word(pos+Vector2.right*size*.73f,"+",Dim*.022f,sprite.color);
       Mark(gemTex[772],pos+Vector2.right*size*1.45f,size,sprite.color);
     }
     if(stale)foreach(var key in new List<SpriteRenderer>(itemLinks84.Keys))if(!key)itemLinks84.Remove(key);
   }finally{EndPaint();GL.PopMatrix();}
 }
 bool ShopOpen84,shopB84,shopClick84;
 int shopSel84=-1;
 float shopDelay84;
 bool InStore84{get{return Practice&&hero!=null&&hero.gameObject.scene.IsValid()&&
    (journey70&&!palace84&&UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="Room_Charm_Shop"&&hero.transform.position.x>13);}}
 bool AtStore84{get{return InStore84&&hero.cState.onGround&&Usable(hero)&&!PlayerData.instance.atBench;}}
 void ShopPrompt84(){
   if(!AtStore84)return;
   PageWords(0,.19f,Label93(13)+"   精灵碎片",.028f,pearl);
 }
 int Price84(int g){
   if(Found81(g))return rank[g]<gems[g].values.Length-1?ups84[rank[g]]:0;
   int i=Array.IndexOf(buys84,g);return i<0?-1:coins84[i];
 }
 string Verb84(int g){
   int cost=Price84(g);
   if(cost<0)return "未获得";
   if(cost==0)return "已拥有";
   return (Found81(g)?"升级至 "+(rank[g]+2)+" 级":"购买")+"    "+cost+" 吉欧";
 }
 void Buy84(){
   if(!ShopOpen84||!AtStore84||shopSel84<0||Time.unscaledTime<shopDelay84)return;
   var p=PlayerData.instance;
   int g=shopSel84;
   if(!journey70||palace84||g>=48||gems[g]==null||Reserved(g))return;
   int cost=Price84(g);
   if(cost<=0){PanelTip(Verb84(g));return;}
   if(p.geo<cost){PanelTip("还差 "+(cost-p.geo)+" 吉欧");return;}
   shopDelay84=Time.unscaledTime+.32f;
   if(cost>0)hero.TakeGeo(cost);
   if(Found81(g)){rank[g]++;ActivateSet();PanelTip(gems[g].name+"  已升到 "+(rank[g]+1)+" 级");}
   else {progress81.shards|=1L<<g;ShardPickup88(g);}
   selectPulse=Time.unscaledTime;
   Note("market84 id="+shopSel84+" paid="+cost+" balance="+p.geo+" rank="+rank[g]);
 }
 Vector2 StoreAt84(int i){return At(-.69f+i%6*.145f,.274f+i/6*.127f);}
 bool ShopInput84(){
   bool b=Key(KeyCode.B),start=b&&!shopB84;shopB84=b;
   if(!ShopOpen84){
     if(!start||wheel||Aiming||!AtStore84)return false;
     shopSel84=9;
     step93=0;StopSkill();FreezeClock();wheel=ShopOpen84=true;shopClick84=Key(KeyCode.Mouse0);panelUntil=0;
     return true;
   }
   bool again=PadMode93&&Active93[13]==(int)InControl.InputControlType.LeftStickButton&&
              PadMenu131(InControl.InputControlType.LeftStickButton,true);
   if(start||Back131||again||!AtStore84){CloseAim();return true;}
   NavigateStore93();
   bool click=Input.GetMouseButtonDown(0);shopClick84=Key(KeyCode.Mouse0);
   if(click&&Near(At(.692f,.916f),.08f)){CloseAim();return true;}
   if(click){
     {int i=0;foreach(var g in catalog)if(!Reserved(g.id)&&Near(StoreAt84(i++),.055f))shopSel84=g.id;}
     if(Near(At(.41f,.785f),.104f))Buy84();
   }
   if(Down93(KeyCode.Return)||(PadMode93?PadMenu131(InControl.InputControlType.Action1,true):Down93(KeyCode.Space)))Buy84();
   return true;
 }
 void ShopHUD84(){
   float s=PageSize;
   Box(0,0,DisplayWidth,Screen.height,new Color(.003f,.009f,.034f,.963f));
   Mark(icons[17],At(-.39f,.54f),s*1.43f,new Color(.045f,.26f,.5f,.35f));
   RectMark(gemTex[686],DisplayWidth-s*.54f,Screen.height-s*.48f,s*.62f,s*.62f,Alpha(Color.white,.64f));
   PageWords(-.64f,.105f,PlayerData.instance.geo+"  吉欧",.027f,new Color(1,.86f,.59f));
   PageWords(0,.104f,"萨鲁巴的碎片商店",.047f,Color.white);
   LightLine(0,.18f,1.3f);
   string label;
   {
     int n=0;
     foreach(var g in catalog){
       if(Reserved(g.id))continue;
       var pt=StoreAt84(n++);int price=Price84(g.id);
       if(shopSel84==g.id)IconGlow(pt,s*.098f);
       Mark(disk,pt,s*.097f,navy);
       Mark(gemTex[Found81(g.id)?g.tex:772],pt,s*.085f,price<0?Alpha(dimText,.4f):Color.white);
       Word(pt+Vector2.up*s*.047f,price<=0?price==0?"已满":"探索":(Found81(g.id)?"↑ ":"")+price,s*.018f,price<0?dimText:pearl);
     }
     int id=shopSel84;
     if(!Found81(id)){
       Mark(gemTex[772],At(.41f,.332f),s*.19f,pearl);
       PageWords(.41f,.48f,"未获得",.034f,pearl);
     }else{
     Mark(gemTex[gems[id].tex],At(.41f,.332f),s*.19f,Color.white);
     PageWords(.41f,.48f,gems[id].name+(Found81(id)?"  "+(rank[id]+1)+" 级":""),.034f,pearl);
     int old=rank[id];string[] lines;
     try{if(Found81(id)&&Price84(id)>0)rank[id]++;lines=GemText(id).Split('\n');}finally{rank[id]=old;}
     for(int j=0;j<lines.Length;j++)PageWords(.41f,.56f+j*.045f,lines[j],.022f,ice);
     }
     label=Verb84(id);
   }
   var atBuy=At(.41f,.785f);
   RectMark(icons[17],atBuy.x-s*.274f,atBuy.y-s*.081f,s*.548f,s*.162f,Alpha(sky,.7f));
   Word(atBuy,label,s*.028f,Color.white);
   PageWords(0,.916f,Time.unscaledTime<panelUntil?panelMessage:"方向选择　 "+AcceptLabel131+" 确认　 ·　 下次坐长椅时保存",.023f,pearl);
   PageWords(.692f,.916f,(PadMode93?"B":Label93(13))+"   返回",.024f,sky);
 }
}
}
