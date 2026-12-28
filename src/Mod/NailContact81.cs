using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

namespace OriHall {
// A single physics step, even when the move ends in a bounce or is cancelled.
// The rigidbody is essential for static terrain / chest / cocoon colliders.
sealed class NailPulse81:MonoBehaviour {
 public CircleCollider2D shape;
 Rigidbody2D body;
 PlayMakerFSM attack;
 FsmFloat direction;
 FsmInt damage;
 float tick;
 public void Setup(){
   body=gameObject.AddComponent<Rigidbody2D>();
   body.bodyType=RigidbodyType2D.Kinematic;body.useFullKinematicContacts=true;
   shape=gameObject.AddComponent<CircleCollider2D>();
   shape.isTrigger=true;shape.radius=.055f;shape.enabled=false;
   // ReceivedDamage looks up the FSM by name. HealthCocoon, VinePlatformCut
   // and BreakableObject use the global list of enabled FSMs as well.
   attack=gameObject.AddComponent<PlayMakerFSM>();
   attack.Reset();attack.FsmName="damages_enemy";
   var vars=attack.FsmVariables;
   damage=new FsmInt("damageDealt");
   direction=new FsmFloat("direction");
   vars.IntVariables=new[]{damage,new FsmInt("attackType"){Value=(int)AttackTypes.Nail},new FsmInt("Special Type")};
   vars.FloatVariables=new[]{direction,new FsmFloat("magnitudeMult"){Value=1},new FsmFloat("Multiplier"){Value=1},new FsmFloat("Move Angle")};
   vars.BoolVariables=new[]{new FsmBool("circleDirection"),new FsmBool("Ignore Invuln"),new FsmBool("moveDirection")};
   gameObject.SetActive(true);
 }
 public void Aim146(float angle){direction.Value=angle;damage.Value=0;shape.enabled=false;}
 public void Touch(GameObject target,Vector2 point,float angle,int amount){
   tick=Time.fixedTime;body.position=point;direction.Value=angle;damage.Value=Mathf.Max(1,amount);
   shape.enabled=true;
   // Geo Rock's "Check If Nail" reads GetEventSender, unlike Great Door
   // which reads the collision itself. Preserve the sender for either route.
   // Never broadcast this event to living enemies or manipulate payout data.
   if(target.GetComponent<PlayMakerFSM>()==null)return;
   foreach(var receiver in target.GetComponents<PlayMakerFSM>()){
     if(receiver==null||!receiver.isActiveAndEnabled||!NeedsSender(receiver.Fsm))continue;
     FsmExecutionStack.PushFsm(attack.Fsm);
     try{receiver.SendEvent("TAKE DAMAGE");}
     finally{FsmExecutionStack.PopFsm();}
   }
 }
 static bool NeedsSender(Fsm f){
   var state=f.ActiveState;
   if(state==null||state.Transitions==null)return false;
   foreach(var edge in state.Transitions){
     if(edge.EventName!="TAKE DAMAGE")continue;
     var next=f.GetState(edge.ToState);
     if(next==null||next.Actions==null)continue;
     foreach(var a in next.Actions)
       if(a is HutongGames.PlayMaker.Actions.GetEventSender&&a.Enabled)return true;
   }
   return false;
 }
 void FixedUpdate(){if(shape.enabled&&tick!=Time.fixedTime)shape.enabled=false;}
}

public partial class Bridge {
 readonly List<NailPulse81> contacts81=new List<NailPulse81>();
 static bool HardSurface81(Collider2D c){
   var tink=c.GetComponentInParent<TinkEffect>();
   return tink!=null&&tink.isActiveAndEnabled;
 }
 static bool NailListener81(Collider2D c){
   if(Detector80(c))return false;
   int layer=c.gameObject.layer;
   if(layer==17)return c.GetComponent<StalactiteControl>()!=null||
     c.GetComponent<TriggerEnterEvent>()!=null&&c.GetComponentInParent<FlipPlatform>()!=null||
     FSMUtility.ContainsFSM(c.gameObject,"Slash Reaction");
   if(layer!=8&&layer!=11&&layer!=19&&layer!=21&&layer!=25)return false;
   if(c.GetComponent<PlayMakerFSM>()!=null||c.GetComponent<TinkEffect>()!=null)return true;
   if(c.gameObject.layer==19||c.gameObject.layer==21)return c.GetComponent<Breakable>()==null;
   return c.GetComponent<HealthCocoon>()!=null||c.GetComponent<BreakableObject>()!=null||
     c.GetComponent<VinePlatformCut>()!=null||c.GetComponent<BridgeLever>()!=null;
 }
 NailPulse81 FreeNail146(){
   NailPulse81 source=null;
   for(int i=0;i<contacts81.Count;i++){
     var a=contacts81[i];if(a!=null&&!a.shape.enabled){source=a;break;}
   }
   if(source==null){
     var obj=new GameObject("Ori | Nail Contact");
     obj.SetActive(false);obj.transform.SetParent(transform,false);
     obj.layer=bladeSource.layer;obj.tag="Nail Attack";
     source=obj.AddComponent<NailPulse81>();source.Setup();contacts81.Add(source);
   }
   return source;
 }
 GameObject NailContact81(Collider2D c,Vector2 pt,float angle,int damage){
   var source=FreeNail146();
   source.Touch(c.gameObject,pt,angle,damage);
   StrikeLift99(c,source.gameObject);
   return source.gameObject;
 }
 bool HammerScenery81(Collider2D c,float damage){
   if(c.transform.IsChildOf(hero.transform)||Detector80(c))return true;
   if(c.GetComponentInParent<HealthManager>()!=null)return false;
   Vector2 d=hammerUp?Vector2.up:hammerDown&&castAir?Vector2.down:Forward;
   Vector2 pt=c.ClosestPoint(Center),delta=pt-Center;
   if(delta.sqrMagnitude>22||Vector2.Dot(delta,d)<-.54f)return true;
   bool spike=Spike71(c)||c.gameObject.layer==17&&HardSurface81(c);
   if(!spike&&Physics2D.GetIgnoreLayerCollision(bladeSource.layer,c.gameObject.layer))return true;
   var receiver=c.GetComponentInParent<IHitResponder>() as Component;
   bool listener=NailListener81(c);
   if(!spike&&receiver==null&&!listener)return true;
   int id=receiver!=null?receiver.GetInstanceID():c.gameObject.GetInstanceID();
   if(smashed.Contains(id)||!ClearLine(Center,pt,c))return true;
   smashed.Add(id);
   if(spike||HardSurface81(c))SpikeSound80(c,pt);
   float angle=hammerDown?270f:hammerUp?90f:sign>0?0:180;
   int amount=SkillDamage81(Skill.Smash,damage,false,damage);
   var source=listener?NailContact81(c,pt,angle,amount):bladeSource;
   if(receiver!=null){
     if(!listener)source.transform.position=pt;
     Deliver(c.gameObject,new HitInstance{Source=source,AttackType=AttackTypes.Nail,
       DamageDealt=amount,Direction=angle,Multiplier=1f,MagnitudeMultiplier=1.25f},receiver as Breakable);
   }
   return true;
 }
}
}
