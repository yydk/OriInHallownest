using UnityEngine;
using Scene140=UnityEngine.SceneManagement.SceneManager;

namespace OriHall {
public partial class Bridge {
 // Both defenders use an FSM named "Dung Defender". Only the normal boss has
 // the native underground transitions. Keep the event local to its controller.
 static bool AcceptQuake140(string boss,string state){
   return boss=="Dung Defender"&&(state=="Tunneling L"||state=="Tunneling R");
 }
 bool HammerQuake140(bool enemy,bool stomp,bool surface){
   return !enemy&&(stomp||surface&&(hammer==lowHammer||hammer==groundSmash[2]));
 }
 void DefenderImpact140(){
   var scene=Scene140.GetActiveScene();
   foreach(var body in FindObjectsOfType<HealthManager>()){
     if(!body||body.gameObject.scene!=scene||body.isDead||body.hp<=0)continue;
     string name=Object70(body.name);
     if(name!="Dung Defender")continue;
     var control=FSMUtility.LocateFSM(body.gameObject,"Dung Defender");
     if(!control||!control.isActiveAndEnabled||!AcceptQuake140(name,control.ActiveStateName))continue;
     var state=control.Fsm.ActiveState;
     if(state==null||state.Transitions==null)continue;
     foreach(var edge in state.Transitions){
       if(edge.EventName!="QUAKE FALL END"||edge.ToState!="Quaked Out")continue;
       control.SendEvent(edge.EventName);
       Note("Hammer quake -> "+control.ActiveStateName);
       break;
     }
   }
 }
}
}