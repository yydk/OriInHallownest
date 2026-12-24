using System;
using System.IO;
using GlobalEnums;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 bool palace84;
 string JourneyKind84{get{return palace84?"OriPalace1":route84?"OriRoute1":"OriFull1";}}
 bool PalaceEntrance84(PlayerData p){
   return palace84&&p.respawnScene=="Abyss_05"&&p.respawnMarkerName=="Death Respawn Marker";
 }
 // Start in the waking world. The dream nail and the Kingsmould's original
 // FSM handle entry, return and the first visit exactly as in a normal file.
 void PreparePalace84(GameManager g){
   var p=g.playerData;
   p.version=Constants.GAME_VERSION;p.profileID=0;p.atBench=false;
   p.openingCreditsPlayed=p.visitedDirtmouth=p.visitedAbyss=p.openedPalaceGrounds=p.openedHiddenStation=true;
   p.hasKingsBrand=p.abyssGateOpened=p.abyssLighthouse=p.hasAcidArmour=p.hasLantern=true;
   p.hasDash=p.canDash=p.hasShadowDash=p.canShadowDash=p.hasDoubleJump=p.hasWalljump=p.canWallJump=p.hasSuperDash=p.canSuperDash=true;
   p.hasDreamGate=p.hasDreamNail=p.dreamNailUpgraded=true;p.dreamOrbs=1800;
   p.hasCyclone=p.hasDashSlash=p.hasUpwardSlash=p.hasAllNailArts=true;
   p.nailSmithUpgrades=4;p.nailDamage=21;p.quakeLevel=p.screamLevel=p.fireballLevel=2;
   p.health=p.maxHealthBase=p.maxHealth=9;p.MPReserveMax=99;
   p.hornet1Defeated=p.hornetOutskirtsDefeated=p.mageLordDefeated=p.killedInfectedKnight=true;
   p.falseKnightDefeated=p.defeatedMantisLords=p.defeatedDungDefender=p.mawlekDefeated=p.killedTraitorLord=p.defeatedMegaJelly=true;
   p.lurienDefeated=p.hegemolDefeated=p.monomonDefeated=p.defeatedMegaBeamMiner=p.collectorDefeated=true;
   p.hasCharm=true;p.charmSlots=11;p.charmsOwned=39;p.canOvercharm=true;
   for(int i=1;i<=40;i++)p.SetBool("gotCharm_"+i,i!=36);
   p.grimmChildLevel=4;p.fragileHealth_unbreakable=p.fragileGreed_unbreakable=p.fragileStrength_unbreakable=true;
   p.gotQueenFragment=true;p.gotKingFragment=false;p.royalCharmState=1;
   p.respawnScene="Abyss_05";p.respawnMarkerName="Death Respawn Marker";p.respawnType=2;
   p.mapZone=MapZone.PALACE_GROUNDS;p.respawnFacingRight=true;
   var d=new GrowthSave81{version=4,mask=31,gear=new int[24],bindings=new[]{0,9,11},levels=new int[48],slots=8};
   d.gear[0]=2;
   var j=new Journey70{kind=JourneyKind84,world=new SaveGameData(p,g.sceneData),seat=p.respawnScene+"/"+p.respawnMarkerName,
     equipment=Newtonsoft.Json.JsonConvert.SerializeObject(d)};
   Directory.CreateDirectory(home70);
   string tmp=File70+".new";File.WriteAllText(tmp,JsonUtility.ToJson(j),new System.Text.UTF8Encoding(false));
   var check=Read70(tmp);
   if(check.world.playerData.visitedWhitePalace||check.world.playerData.killedBindingSeal||check.world.playerData.gotKingFragment)
     throw new InvalidDataException("White Palace already visited");
   File.Move(tmp,File70);
 }
}
}
