using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // The WotW ComboHandler subscribes OnLand to ground, left and right wall.
 // "Can climb" rays reach beyond physical contact and also handle ceilings.
 // Use actual terrain contacts even before Claw and during a swing.
 readonly ContactPoint2D[] contacts155=new ContactPoint2D[16];
 int terrainSides155;
 int WallContacts155(){
   if(!hull.enabled)return 0;
   int n=hull.GetContacts(contacts155),sides=0;
   for(int i=0;i<n;i++){
     var hit=contacts155[i];
     var c=hit.collider;
     if(c==hull)c=hit.otherCollider;
     if(c==null||c.isTrigger||c.gameObject.layer!=8)continue;
     float nx=hit.normal.x;
     if(nx>.85f)sides|=1;
     if(nx<-.85f)sides|=2;
   }
   return sides;
 }
 void LandPoke155(int sides){
   int arrived=sides&~terrainSides155;
   terrainSides155=sides;
   if(arrived==0)return;
   history133.LandOnWall155();
   // A running down strike reads the contact flag at impact. Consume the
   // restored opportunity for this move, not also the following one.
   if(swing==poke){pokeFirst133=history133.Poke();}
 }
}
}
