"""Read player-supplied WotW shards, UI and upgrades against pinned public field declarations."""
from pathlib import Path
import os,sys,zipfile,hashlib,json,struct,re
root=Path(__file__).resolve().parent
from reader import *
f='sharedassets3.assets'
# Field positions checked against wotw-rando-client. Only the numeric slot order is needed here.
types={i:("Deprecated" if i in [6, 10, 11, 12, 15, 17, 20, 21, 24, 29, 31, 42] else str(i))for i in range(48)}
order=[9,14,47,22,26,23,19,25,43,28,13,27,1,5,8,34,40,41,35,18,44,38,4,36,46,32,3,33,2,39,30]
names='散射 高速射击 电弧 活力 能量 生命收割 灵光收割 能量收割 生命之力 背水一战 鲁莽 生命契约 超载 交换 磁力 充盈 巧劲 精灵澎湃 肉中刺 韧性 偏转器 混乱 恩赐 催化 分裂 超级猛击 剪羽 超级抓钩 三段跳 吸力 奥秘'.split()
assert len(order)==len(names)==31
a=obj(7915,f);b=obj(7841,f)
assert u(obj(7916,f),36)==7841 and u(obj(7916,f),48)==7915 and u(obj(15601,'level303'),56)==8
assert a[180:228]==b[88:136]==bytes(range(48)) and u(a,228)==48 and u(b,136)==48
slots={};p=232
for i in range(48):
 name=u(a,p+4);pickup=u(a,p+16);tex=u(b,144+i*48)
 levels=[];pos=p+60
 for j in range(u(a,p+56)):
  n=u(a,pos+16)
  levels.append(dict(message=u(a,pos+4),price=u(a,pos+12),values=[dict(type=u(a,pos+20+8*k),value=round(uf('<f',a,pos+24+8*k)[0],6))for k in range(n)]))
  pos+=20+8*n
 if i in order:
  label=names[order.index(i)]
  assert label.encode() in obj(name,f),(label,name)
  assert u(b,140+i*48)==5 and 'Deprecated'not in types[i]
  slots[i]=dict(name=label,key=types[i],nameID=name,pickupID=pickup,icon=tex,offset=p,levels=levels,initial=u(a,p+52))
 p=pos+80
assert p==len(a)
assert [u(obj(i),o)for i,o in [(17787,64),(17789,68),(17825,68)]]==[25883,25888,25899]
def number(i,k):return round(uf('<f',obj(i),k)[0],6)
# Validate active refs (IDs), not names of dormant prototypes. Struct field
# order is useful, managed offsets are not serialized file offsets.
assert u(obj(7916,f),60)==7930
prefabs={str(u(obj(7930,f),off)):ident(u(obj(7930,f),off),f)for off in [36,72,84,108,144,156,168,180]}
assert prefabs['2492']=='chainLightningShard' and prefabs['1797']=='chainLightningController'
assert u(obj(19347),228)==17796 and u(obj(19347),264)==19812 and u(obj(19812),132)==20292 and u(obj(20292),80)==17731
assert ident(17731).endswith('oriHammerAirSlamLandBounce') and abs(number(19812,112)-35/60)<1e-5
assert [number(19347,k)for k in [296,300]]==[60,5] and [number(17796,k)for k in [60,64]]==[12,6]
assert [u(obj(17789),k)for k in [76,120]]==[0,1]
for base in [76,120]:
 assert number(17789,base+4)==.5 and u(obj(17789),base+8)==4
 assert [number(17789,base+12+8*j) for j in range(4)]==[4,3,2,1]
assert [number(21980,k)for k in [292,308,312,568,604,608]]==[2700,10,3,.8,70,60]
assert [v['type']for v in slots[9]['levels'][0]['values']]==[7,6,4,2,8]
assert [round(2*l['values'][0]['value']+1-l['values'][-1]['value'])for l in slots[9]['levels']]==[3,4,5]
assert all(l['values'][2]['value']==.5 for l in slots[9]['levels'])
assert [v['value']for v in slots[47]['levels'][0]['values']]==[8,.75,.5,.1]
speed=uf('<f',obj(17825),112)[0];assert speed==1.5
upgrades=[7696,7697,7698,7699,7700,7701,7702,7705,7706]
upgradefile='sharedassets303.assets'
frames=[[156,1425],[1329,50,1227],[999,1515,502,1390],[1077,256,1321,184,1412]]
textureIDs=[slots[i]['icon']for i in order]+sum(frames,[])+[1116,251,686,1360,379,1441,939,786]
pack=bytearray(b'OriGem60')
def add(fmt,*v):pack.extend(struct.pack('<'+fmt,*v))
add('i',len(textureIDs))
textureList=[]
for tid in textureIDs:
 d=readunity(tid,S1);w=d['m_Width'];h=d['m_Height'];m=d['m_StreamData'];fmt=d['m_TextureFormat']
 assert fmt in (4,10,12),(tid,fmt)
 size=w*h*4 if fmt==4 else w*h//2 if fmt==10 else w*h
 if m['size']:
  with (data/m['path']).open('rb')as r:r.seek(m['offset']);pixels=r.read(size)
 else:pixels=bytes(d['image data'])[:size]
 assert len(pixels)==size
 add('5i',tid,w,h,fmt,size);pack.extend(pixels)
 textureList.append(dict(id=tid,name=ident(tid,S1),sha256=hashlib.sha256(pixels).hexdigest()))

(root/'ori-shards.bin').write_bytes(pack)
