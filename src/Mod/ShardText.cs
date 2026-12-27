namespace OriHall {
public partial class Bridge {
 string DisplayValue84(Hit81 id){
   if(Knight105){
     if(id==Hit81.Bash1||id==Hit81.Bash2)return id==Hit81.Bash1?"200":"500";
     if(id==Hit81.Catcher||id==Hit81.Eater||id==Hit81.Catalyst1||id==Hit81.Catalyst2)
       return (Value84(id)*.5f).ToString("0.######",System.Globalization.CultureInfo.InvariantCulture);
   }
   int index=(int)id;
   return DamageOptions81.rows[index].Input(damage81.percent[index]);
 }
 string GemText(int id){
   int n=rank[id]+1;
   switch(id){
    case 9:return "一箭分成 "+(2+n)+" 支短程箭\n每支造成 "+DisplayValue84(Hit81.Scatter)+"% 伤害\n一轮只耗一次能量";
    case 14:return Charm83(26)?"荣耀加持，每轮均为满蓄箭\n按住连续射击，能量不足时停射":"按住弓箭键连续射击\n与骨钉大师的荣耀搭配\n每轮射出满蓄箭";
    case 47:return "箭命中后跳向附近敌人\n第二击造成 "+DisplayValue84(Hit81.ArcNext)+"% 伤害\n后续每击造成 "+DisplayValue84(Hit81.ArcRest)+"%";
    case 22:return "增加 "+n+" 格生命上限\n切回小骑士时收起";
    case 26:return "增加 "+n+" 格能量上限";
    case 23:return "此位置为生命收割预留\n暂不可装备";
    case 25:return "每击败一只普通敌人\n回复 "+DisplayValue84(Hit81.KillGain)+" 格能量";
    case 19:return "普通敌人额外掉落\n"+(1+n)+" 枚吉欧";
    case 43:return "生命至少一半时\n伤害增加 "+DisplayValue84(Hit81.Vital1+rank[id])+"%";
    case 28:return "生命不超过 "+DisplayValue84(Hit81.Threshold)+"% 或只剩\n一格时，伤害增加 "+DisplayValue84(Hit81.LastStand)+"%";
    case 13:return "造成伤害增加 "+DisplayValue84(Hit81.Reckless1+rank[id])+"%\n承受伤害增加 "+(5+10*n)+"%";
    case 27:return "能量不足时以生命补足\n每少一格消耗一格生命\n保留最后一格";
    case 1:return "能量消耗降低 "+DisplayValue84(Hit81.Overload)+"%\n承受双倍伤害";
    case 5:return "交换生命与能量上限\n仅作用于奥日";
    case 8:return n==1?"蜂群集结替你收集吉欧":"吉欧掉落后\n蜂群立即出发";
    case 34:return "溢出的能量转为生命\n溢出的回复转为能量";
    case 40:return "攻击有 "+DisplayValue84(Hit81.Crit1+rank[id])+"% 的概率\n额外造成 "+DisplayValue84(Hit81.CritAmp)+"% 伤害";
    case 41:return "吉欧越多，伤害越高\n"+(3000*n)+" 枚时达到上限\n最高增加 "+DisplayValue84(Hit81.Surge1+rank[id])+"%";
    case 35:return "受近身攻击后反击\n反弹 "+DisplayValue84(Hit81.Briar1+rank[id])+"% 的伤害";
    case 18:return "承受的伤害降低 "+UnityEngine.Mathf.RoundToInt((1-Val(id))*100)+"%\n每次受击直接扣除相应生命";
    case 39:return "贴墙时自动吸附，可松开方向键\n推向反方向即可离墙";
    case 44:return "光剑或猛锤可反弹敌弹与火球\n击中火球或回旋镖可恢复空中行动";
    case 38:return "离开房间后再回来\n原本坐椅子才刷新的\n普通敌人会重新出现";
    case 4:return "普通敌人变强\n生命和伤害增加 70%\n掉落双倍吉欧";
    case 36:return "近战命中额外回复\n"+DisplayValue84(Hit81.Catalyst1+rank[id])+" 格能量";
    case 46:return "飞行中再按一次或命中\n引爆并分出三枚小火球\n每枚造成点投 "+DisplayValue84(Hit81.ShardBomb)+"% 伤害";
    case 32:return "猛击造成 "+DisplayValue84(Hit81.Bash1+rank[id])+"% 伤害"+(n==1?"":"\n推行距离进一步增加");
    case 3:return "对飞行类敌人\n额外造成 "+DisplayValue84(Hit81.Wing)+"% 伤害";
    case 33:return "此位置为抓钩预留\n暂不可装备";
    case 2:return "离地后还能再跳两次";


    default:return "";
   }
 }
 static readonly string[] plusInfo={
   "空中下砸落地后，向两侧推出冲击波。砸中敌人时只在接触点爆破。",
   "光矛击中敌人或地形后爆炸，波及附近的其他敌人。",
   "飞行中再按一次可让精灵之星停下旋转。按住投掷键也可在远端驻留。",
   "按住蓄力，引燃更大范围内的敌人。",
   "哨兵能更快地向敌人射出飞弹。"};
 static readonly string[] normalInfo={
   "下砸时在落点爆破，不产生地面冲击波。",
   "光矛刺入第一个目标，造成单体伤害。",
   "投出后自动返回，击中敌人时会短暂旋转。",
   "迅速点燃附近的敌人。",
   "召唤哨兵，让飞弹沿弧线追击敌人。"};
}
}
