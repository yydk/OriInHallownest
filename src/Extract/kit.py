"""Export original assets and ability data from the local WotW build. Offsets are version-specific."""
import os,sys,json,struct,hashlib
import numpy as np,texture2ddecoder as tc
from pathlib import Path
base=Path(__file__).resolve().parent
from reader import *
icons=[78,451,604,1026,1032,204,1050,1573,1757,486,1527,106,1064,491,1513,164,738,208,176,1238,773]
meta={'textures':[],'abilities':[],'parameters':{},'wheel':{'file':'sharedassets3.assets','id':7931,'data':uf('<ifii',obj(7931,'sharedassets3.assets'),32)}}
assert meta['wheel']['data'][0]==12
out=bytearray(b'OriKit2')
glyph=bytearray()
for j in icons:
 d=readunity(j,S1);m=d['m_StreamData'];w,h=d['m_Width'],d['m_Height']
 assert d['m_TextureFormat']==12
 with open(data/m['path'],'rb')as f:
  f.seek(m['offset']);rawtex=f.read(w*h)
 assert len(rawtex)==w*h
 meta['textures'].append(dict(file=S1,id=j,name=ident(j,S1),width=w,height=h))
 out+=struct.pack('<ii',w,h)+rawtex
 if j in (164,738,176,1238,773,1032,1757,1513):
  p=np.frombuffer(tc.decode_bc3(rawtex,w,h),np.uint8).reshape(h,w,4)[:,:,3]
  step=max(1,max(w,h)//256);p=p[::step,::step]
  if j==1238:p=255-p
  glyph+=struct.pack('<ii',p.shape[1],p.shape[0])+p.tobytes()
meta['glyphs']=[j for j in icons if j in (164,738,176,1238,773,1032,1757,1513)]
for j in (94,79,1549,769):
 d=readunity(j,S1);m=d['m_StreamData'];w,h=d['m_Width'],d['m_Height']
 assert d['m_TextureFormat']==12
 with open(data/m['path'],'rb')as f:
  f.seek(m['offset']);rawtex=f.read(w*h)
 p=np.frombuffer(tc.decode_bc3(rawtex,w,h),np.uint8).reshape(h,w,4)[:,:,1 if j in (1549,769) else 3]
 step=max(1,max(w,h)//256);p=p[::step,::step]
 glyph+=struct.pack('<ii',p.shape[1],p.shape[0])+p.tobytes()
 meta['glyphs'].append(j)
(base/'glyph.bin').write_bytes(glyph)
meta['glyphSha256']=hashlib.sha256(glyph).hexdigest()
# Verify the actual UBER material main texture references on the two weapon rigs.
for file,j,mats in [('resources.assets',2377,[1582]),(S1,394,[677,117])]:
 for mat in mats:
  a=obj(mat);k=a.index(b'_MainTex')+8
  assert ref(F,a,k)==(file,j)
 d=readunity(j,file);m=d['m_StreamData'];w,h=d['m_Width'],d['m_Height']
 assert d['m_TextureFormat']==12
 with open(data/m['path'],'rb')as f:
  f.seek(m['offset']);rawtex=f.read(w*h)
 assert len(rawtex)==w*h
 out+=struct.pack('<ii',w,h)+rawtex
 meta['textures'].append(dict(file=file,id=j,name=ident(j,file),width=w,height=h,materials=mats))
for i in [19340,19254,19531,19344,19223,19478,19548,19285,19319,19347,19606,19428,19253,19852,21980,18146,21053,19374,20985,21976,19364,19302,22045,22151,18266,18399,18432,20082,19430]:
 a=obj(i);t=[]
 for k in range(36,len(a)-7,4):
  if u(a,k-4)==0 and u(a,k+4)==0 and u(a,k) in ids:
   z=u(a,k)
   if z>17000 and (ident(z).startswith('MoonTimeline:') or 'BalancingData:' in ident(z)):t.append([z,ident(z)])
 meta['abilities'].append(dict(file=F,id=i,name=ident(i),path=path(i),references=t,sha256=hashlib.sha256(a).hexdigest()))
defs=['// Generated from the supplied Unity data by kit.py.','namespace OriHall { internal static class Wisp {']
def add(j,off,names):
 for k,n in enumerate(names.split()):
  if n=='_':continue
  o=off+4*k
  i=n.startswith('#');n=n.lstrip('#')
  v=u(obj(j),o) if i else round(uf('<f',obj(j),o)[0],6)
  meta['parameters'][n]=dict(source=ident(j),id=j,offset=o,value=v)
  defs.append(' public const '+('int' if i else 'float')+' '+n+'='+str(v)+(';' if i else 'f;'))
add(17818,64,'BaseDamage')
for j,name in enumerate(['HammerAirA','HammerAirB','HammerAirC','StompWave','HammerAirUp','HammerA','HammerB','HammerC','HammerSlam','HammerUp'],17793):
 add(j,bufstr(obj(j),28)[1]+4,name)
add(17798,80,'HammerCharged')
add(19254,264,'Prepare')
add(19347,296,'StompSpeed ShortSlam')
add(17788,60,'Rapid Arrow ArrowCost ChargedArrow ChargedCost')
add(19428,172,'AimChange Trajectory')
add(19428,212,'BowAir BowCooldown')
add(19428,804,'ArrowGravity')
add(19428,836,'ArrowMin ArrowMax')
add(19428,856,'ChargedSpeed _ _ _ _ SteadyDelay')
add(17806,68,'Spike SpikeCost')
add(19253,140,'SpikeArea SpikePush SpikeRange _ SpikeBack SpikeCharge _ SpikeImpact SpikeEnd SpikeSettle _ SpikeFlight')
add(17789,80,'StarCost _ Star1 _ Star2 _ Star3 _ Star4')
add(19852,296,'StarDelay StarAirDelay StarGroundEnd StarAirEnd StarCooldown #MaxStars')
add(21980,268,'StarSpeed _ _ StarCone StarTurn Spin HeldSpin')
add(21980,304,'StarHold FollowSpeed StarNear StarDistance')
add(21980,568,'SpinTime')
add(21980,604,'ReturnAccel ReturnTop')
add(17792,64,'Burst ChargedBurst BurstCost Fire FireInterval FireDuration')
add(18146,300,'#MaxBombs BombCooldown ThrowDelay SafeThrow AimLow AimHigh BombCharge BombGravity QuickThrow')
add(18146,440,'RemoteDelay')
add(17787,72,'BlazeCost FullBlazeCost Blaze FullBlaze Burn BurnStep BurnLength')
add(21053,204,'BlazeRange')
add(17791,60,'Glow GlowCost GlowDrain FullGlow FullGlowCost GlowTick GlowRate')
add(19374,312,'GlowHold GlowLock')
add(19374,368,'GlowRadius')
add(17825,76,'SentryCost SentryLife Warning #SentryLimit #Shots ShotDelay BurstDelay ShotDamage')
add(21976,208,'SentryRange')
add(20985,156,'MultiDelay')
add(17804,80,'HealthPerHeal HealCost')
add(19302,84,'HealRepeat')
add(19302,104,'HealStart HealTime')
add(22045,372,'FlapGround FlapAir FlapRise FlapGlide FlapFall FlapSpeed FlapAccel FlapDecel FlapExit')
add(17790,60,'LaunchDamage LaunchRadius')
add(22151,148,'Slow AimTime Boost LaunchSpeed')
add(22151,308,'LaunchDown SurfTime PortalSpeed LaunchEnd LaunchRecovery MinGroundUp')
add(22151,348,'ThroughTime')
add(18266,96,'BashSpeed ThrowForce EnemyThrow BashWait GlideWait LeashWait')
add(18266,192,'Friction Decel Range Reflect')
add(18399,32,'BashCharge BashCritical BashFail')
add(20082,60,'Cap')
assert meta['parameters']['Cap']['value']==20 and meta['parameters']['ArrowCost']['value']==.25
defs.append('} }')
(base/'KitValues.cs').write_text('\n'.join(defs)+'\n',encoding='utf8')
(base/'kit.bin').write_bytes(out)
meta['sha256']=hashlib.sha256(out).hexdigest()
(base/'kit-sources.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False),encoding='utf8')
print(len(out),len(meta['parameters']),len(meta['abilities']))
