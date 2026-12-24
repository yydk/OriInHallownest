"""Bake the local WotW effect prefabs. Texture planes are read from the referenced original texture and atlas rectangles."""
from pathlib import Path
import sys,os,math,struct,hashlib,json
base=Path(__file__).resolve().parent
from reader import *
import texture2ddecoder as tc, numpy as np
import numpy as np,texture2ddecoder as tc
def pixel(k,f=S1):
 d=readunity(k,f);w=d['m_Width'];h=d['m_Height'];m=d['m_StreamData']
 if m['size']:
  with (data/m['path']).open('rb') as fp:
   fp.seek(m['offset']);rawpix=fp.read(m['size'])
 else:rawpix=bytes(d['image data'])
 fmt=d['m_TextureFormat']
 if fmt==4:return np.frombuffer(rawpix,'u1',w*h*4).reshape(h,w,4).copy()
 p={10:tc.decode_bc1,12:tc.decode_bc3,25:tc.decode_bc7}[fmt](rawpix,w,h)
 return np.frombuffer(p,'u1').reshape(h,w,4)[:,:,[2,1,0,3]]
f3="sharedassets3.assets";res="resources.assets";ex3=archive(f3)[2]
def co(i):
 a=obj(i,f3)
 return [u(a,8+k*12)for k in range(u(a))]
def walk(i,d=0):
 t=co(i)[0];a=obj(t,f3);yield d,i
 for j in range(u(a,52)):
  yield from walk(u(obj(u(a,60+j*12),f3),4),d+1)
def mat(i):
 a=obj(i,f3)
 if spec(f3,i)[2]!=23:return 0
 if u(a,72)<1:return 0
 return u(a,80)
def elems(j):
 a=obj(j,f3);s=44;out=[]
 for q_ in range(5):
  n=u(a,s);s+=4;out.append([u(a,s+4+12*r) for r in range(n)]);s+=12*n
 return out
def matID(z):return next((mat(x) for x in co(z) if mat(x)),0)
def orbtex(j):
 k=matID(j)
 m=readunity(k,f3)['m_SavedProperties'];cc=dict(m['m_Colors'])
 n=dict(m['m_TexEnvs'])['_MainTex']['m_Texture']['m_PathID']
 d=readunity(n,res);w,h=d['m_Width'],d['m_Height'];xy=np.rint(np.array(list(cc['_MainTex_US_ATLAS'].values()))*[w,h,w,h]).astype(int)
 return k,n,xy
def srcTexture(f,k):
 r=readunity(k,f);m=r['m_StreamData'];w,h=r['m_Width'],r['m_Height']
 with open(data/m['path'],'rb') as fp:
  fp.seek(m['offset']);rawtex=fp.read(m['size'])
 fmt=r['m_TextureFormat']
 decoded={10:tc.decode_bc1,12:tc.decode_bc3,25:tc.decode_bc7}[fmt](rawtex,w,h)
 return np.frombuffer(decoded,'u1').reshape(h,w,4)[:,:,[2,1,0,3]]
def matTexture(j):
 p=readunity(j)['m_SavedProperties'];main=dict(p['m_TexEnvs'])['_MainTex']; r=main['m_Texture'];col=dict(p['m_Colors'])
 tex=srcTexture(ex[r['m_FileID']],r['m_PathID']);h,w=tex.shape[:2]
 x,y,tw,th=np.rint(np.array(list(col['_MainTex_US_ATLAS'].values()))*[w,h,w,h]).astype('i')
 return tex[y:y+th,x:x+tw],main,col
def modules(i):
 a=obj(i);rd=EndianBinaryReader(a,endian='<');rd.Position=116
 out={}
 for nd in Tpk.get_typetree_node(198,ver).m_Children[18:]:
  try:out[nd.m_Name]=TypeTreeHelper.read_typetree(nd,rd,True,None,False)
  except:break
 return out

# IDs in sharedassets2 of the supplied release, verified by names and references.
def f(a,i): return uf('<f',a,i)[0]
def pointset(sid,n=48):
 a=obj(sid);count=u(a,48);assert 2<=count<=20
 knots=np.array([uf('<9f',a,52+i*80)for i in range(count)]).reshape(count,3,3)
 grid=np.linspace(0,1,201).reshape(201,1)
 curve=[]
 for left,right in zip(knots[:-1],knots[1:]):
  v=1-grid
  q=v**3*left[0]+3*v*v*grid*(left[0]+left[2])+3*v*grid**2*(right[0]+right[1])+grid**3*right[0]
  curve.extend(q[:-1])
 curve=np.array(curve+[knots[-1,0]])
 # Tween speed is defined in world units per second.
 distance=np.r_[0,np.linalg.norm(np.diff(curve,axis=0),axis=1).cumsum()]
 ts=np.linspace(0,distance[-1],n+1)
 xy=np.array([np.interp(ts,distance,curve[:,k]) for k in (0,1)]).T
 t=transform(sid)
 while parent(t):
  x,y,z,w,px,py,pz,sx,sy,sz=uf('<10f',obj(t),12)
  assert abs(x)+abs(y)<1e-4
  xy=(xy*[sx,sy])@np.array([[1-2*z*z,2*w*z],[-2*w*z,1-2*z*z]])+[px,py]
  t=parent(t)
 return xy
def times(timeline,component):
 a=obj(timeline);j=a.index(struct.pack('<iq',0,component),70)
 return uf('<2f',a,j-20)
def alpha(tid):
 a=obj(tid);o=140+28*u(a,124);assert u(a,o)==1
 n=a[o+169];assert n in (3,4,5)
 times=[uf('<H',a,o+148+2*k)[0]/65535 for k in range(n)]
 values=[f(a,o+16+16*k)for k in range(n)]
 return np.interp(np.linspace(0,1,65),times,values)/max(values)
def pathinfo(tween,tl):
 sid=u(obj(tween),144); assert 'VelocityBezierSplineComponent' in ident(sid)
 a,b=times(tl,tween)
 assert b>a
 return sid,b-a,pointset(sid)

buf=bytearray(b'WispV41')
def put(fmt,*a):buf.extend(struct.pack('<'+fmt,*a))
info=dict(bars=[],sprites=[],trails=[],parameters={})
# Read the actual 25-entry cell arrays (base and optional shield/bonus capacity).
cells=[]
for ui in [8014,8672]:
 assert ident(ui,f3).startswith("OriCellBar:")
 orbs=elems(ui)[2]
 assert len(orbs)==25
 cells.extend(orbs)
atlases=set(orbtex(i)[1]for i in cells);packed={}
for src in sorted(atlases):
 atlas=pixel(src,res)
 for j in cells:
  m,n,(x,y,w,h)=orbtex(j)
  if n!=src:continue
  t=atlas[y:y+h,x:x+w].copy()
  if n!=2512:
   # Screen atlas reserves a key channel for transparent texels.
   if j in cells[:25]:
    t[:,:,3]=np.clip(t[:,:,2].astype(float)*1.52,0,255)
    t[:,:,1]=np.minimum(t[:,:,1],t[:,:,2])
   else:
    t[:,:,3]=np.clip(t[:,:,1].astype(float)*1.55,0,255)
    t[:,:,0]=np.minimum(t[:,:,0],t[:,:,1])
  packed[j]=struct.pack("<ii",w,h)+t.tobytes()
 del atlas
for j in cells:
 m,n,rect=orbtex(j);info['bars'].append(dict(go=j,object=ident(j,f3),material=m,atlas=n,rect=rect.tolist()))
 buf.extend(packed[j])
# Clip-bound masks, particle sheets, screen displacement maps.
for j,t in [[2605,1],[1334,0],[12,0],[2876,1],[323,0],[2570,1],[2977,1],[2335,1],[395,0],[151,0],[3056,1]]:
 fil=res if t else S1
 a=pixel(j,fil)
 if j in [151,3056]:
  p=a[::2,::2,1:3]
 else:
  p=a[:,:,3]
  if j in (2605,1334):p=(p*(.45+.55*a[:,:,1].astype(float)/255)).astype('u1')
  p=p[::max(1,len(a)//(512 if j in (2605,1334,323)else 256)),::max(1,len(a)//(512 if j in (2605,1334,323)else 256))]
 put('ii',p.shape[1],p.shape[0]);buf.extend(p.tobytes())
 info['sprites'].append(dict(id=j,name=ident(j,fil),file=fil))
for tid,tl,material in [[19862,20317,1196],[20340,20072,487],[19965,20164,348],[20263,19632,1114],[20264,19633,1184],[19858,19732,123],[20119,20369,911],[20165,20039,54],[19964,20163,1134]]:
 a=obj(tid);tween=u(a,len(a)-48)
 sid,dur,pts=pathinfo(tween,tl)
 assert any(ids[x][2]==23 and u(obj(x),80)==material for x in components(tid))
 put('fff',dur,f(a,84),f(a,112))
 buf.extend(np.array(pts,dtype='<f4').tobytes())
 info['trails'].append(dict(effect=path(tid),timeline=tl,trail=tid,spline=sid,material=material,duration=dur))
params={'FloorGap':(20158,84),'HammerGap':(19344,64),'HammerUpWait':(19478,124),'WaveSpacing':(21664,48),'WaveRate':(21664,52),'WaveCount':(21664,60),'WaveRise':(21664,236),'WaveDrop':(21664,240),'SpearJump':(19253,188),'SpearAngle':(19253,196),'SpearLength':(19253,200),'SpearHold':(19253,208),'BounceX':(22151,360),'BounceY':(22151,364),'FlightCurve':(22151,200),'BashFall':(18266,152)}
values=['namespace OriHall { internal static class Tuning {']
for k,(i,off) in params.items():
 v=u(obj(i),off) if k=='WaveCount' else round(f(obj(i),off),6)
 info['parameters'][k]=dict(source=ident(i),id=i,offset=off,value=v)
 values.append(' public const '+('int' if k=='WaveCount' else 'float')+' '+k+'='+str(v)+(';' if k=='WaveCount' else 'f;'))
values.append('} }')
assert len(cells)==50 and u(obj(21664),60)==20
(base/'Tuning.cs').write_text('\n'.join(values)+'\n',encoding='utf8')
(base/'wisp.bin').write_bytes(buf)
info['sha256']=hashlib.sha256(buf).hexdigest()
(base/'wisp-sources.json').write_text(json.dumps(info,ensure_ascii=False,indent=2),encoding='utf8')
print(len(buf),len(cells),len(info['trails']))

