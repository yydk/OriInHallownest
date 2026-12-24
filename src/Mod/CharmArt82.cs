using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Render HK's packed sprite in its original UVs, including tight/rotated atlas entries.
 sealed class CharmMesh82 {
   public Sprite sprite;
   public Vector2[] uv,positions;
   public ushort[] index;
   public void Load(Sprite art){
     sprite=art;positions=art.vertices;uv=art.uv;index=art.triangles;
     Vector2 origin=art.bounds.center;
     float scale=1/Mathf.Max(.001f,Mathf.Max(art.bounds.size.x,art.bounds.size.y));
     for(int i=0;i<positions.Length;i++){
       Vector2 q=(positions[i]-origin)*scale;
       positions[i]=new Vector2(q.x,-q.y);
     }
   }
 }
 readonly CharmMesh82[] charms82={new CharmMesh82(),new CharmMesh82()};
 bool CharmArt82(int id,Vector2 at,float size,Color color){
   if(id!=5&&id!=23)return false;
   var m=charms82[id==5?0:1];
   if(m.sprite==null||m.sprite.texture==null){
     var icons=CharmIconList.Instance;
     var n=id==5?16:30;
     if(icons==null||icons.spriteList==null||icons.spriteList.Length<=n||icons.spriteList[n]==null)return false;
     m.Load(icons.spriteList[n]);
   }
   EndPaint();uiMat.mainTexture=m.sprite.texture;uiMat.SetPass(0);
   GL.Begin(GL.TRIANGLES);GL.Color(color);
   foreach(ushort i in m.index){
     var p=at+m.positions[i]*(size*.75f);UV(p.x,p.y,m.uv[i]);
   }
   GL.End();return true;
 }
}
}
