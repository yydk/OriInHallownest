"""Bake the local WotW effect prefabs. Texture planes are read from the referenced original texture and atlas rectangles."""
from pathlib import Path
import sys,os,math,struct,hashlib,json
base=Path(__file__).resolve().parent
from reader import *
import texture2ddecoder as tc, numpy as np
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
out=bytearray(b'OriLight3')
def pack(fmt,*args):out.extend(struct.pack('<'+fmt,*args))
def floats(v):out.extend(np.array(v,'<f4').tobytes())
mappings=[(5006,20591,21901,161),(5006,20591,21263,636),(6972,21953,22264,702),(6972,21953,21958,251),(3585,19978,19813,1103),(3519,19713,19653,1282),(3518,19712,19652,713)]
manifest={'file':F,'trails':[],'textures':[]}
pack("i",len(mappings))
for fx,tl,trail,mat in mappings:
 a=obj(trail)
 assert ident(trail).startswith('MoonTrail:') and any(x==go(trail) for _,x in below(fx))
 assert any(ids[i][2]==23 and u(obj(i),80)==mat for i in components(trail))
 pa,pb=u(a,len(a)-48),u(a,len(a)-36)
 ia,da,A=pathinfo(pa,tl)
 if pb:ib,db,B=pathinfo(pb,tl)
 else: ib,db,B=0,da,A.copy()
 life=f(a,112);thick=f(a,84)
 mt=readunity(mat)['m_SavedProperties'];z=dict(mt['m_TexEnvs'])['_MainTex'];color=dict(mt['m_Colors'])
 uv=[*z['m_Scale'].values(),*z['m_Offset'].values()]
 pack('iiii',fx,trail,ia,ib)
 floats([da,db,life,thick,*uv,*color['_Color'].values(),*color['_EmissivityColor'].values()])
 floats(alpha(trail));floats(A);floats(B)
 manifest['trails'].append(dict(effect=ident(fx),prefab=fx,timeline=tl,moonTrail=trail,material=mat,outer=ia,inner=ib or None,seconds=[da,db],lifetime=life))
 print(ident(fx),ia,ib,round(da,4),round(db,4),'min/max',A.min(axis=0).round(2),A.max(axis=0).round(2))
# The UBER screen atlas stores opacity in G. The standalone sprites carry alpha.
for j,channel in [(1084,3),(161,1),(371,3),(1282,1)]:
 t,tex,c=matTexture(j);h,w=t.shape[:2];pack("ii",w,h);out.extend(t[:,:,channel].tobytes())
 manifest['textures'].append(dict(material=j,texture=tex['m_Texture'],size=[w,h],rect=list(c['_MainTex_US_ATLAS'].values()),plane=channel))
texenv=dict(readunity(161)['m_SavedProperties']['m_TexEnvs'])
for key in ('_MaskTextureExtra','_DistortionTex','_MaskTexture','_MultiplyLayerTexture'):
 z=texenv[key]['m_Texture'];tex=srcTexture(ex[z['m_FileID']],z['m_PathID'])
 ch=3 if np.ptp(tex[:,:,3])>10 else 0
 h,w=tex.shape[:2];pack("ii",w,h);out.extend(tex[:,:,ch].tobytes())
 manifest['textures'].append(dict(slot=key,texture=z,size=[w,h],plane=ch))
# Numeric parameters on the original sword and its combo moves.
assert ident(19430)=='MeleeWeaponSword:meleeWeaponSword'
reach=f(obj(19430),820)
fifth=obj(19280);assert u(fifth,76)==19187 and u(fifth,88)
floats([reach, f(fifth,84)])
manifest['sword']={'id':19430,'radius':reach,'cooldownRule':{'from':19280,'target':19187,'seconds':f(fifth,84),'resetOnLanding':True}}
manifest['moves']=[]
for j in [19187,19409,19431,19186,19280,19435,19297]:
 a=obj(j);p=a.index(struct.pack('<iq',0,3692))
 assert ident(j).startswith('MeleeComboMoveSword:') and p>124
 root=uf('<ff',a,40+20*u(a,36));gravity=f(a,p-124);enter=uf('<4f',a,p-116)
 manifest['moves'].append(dict(id=j,name=ident(j),rootMultiplier=root,gravity=gravity,verticalEntry=enter))
 floats([*root,gravity,*enter])
for j in [15484,15544]:
 d=modules(j);m=d['InitialModule'];rate=d['EmissionModule']['rateOverDistance']['scalar']
 uv=d['UVModule'];assert uv['tilesX']==uv['tilesY']==2
 values=[rate,m['startLifetime']['scalar'],m['startSpeed']['scalar'],m['startSize']['minScalar'],m['startSize']['scalar']]
 floats(values);manifest[ident(go(j))+'_'+str(j)]=dict(parent=path(j),particleSystem=j,rateDistanceLifeSpeedMinMax=values)
manifest["sha256"]=hashlib.sha256(out).hexdigest()
(base/'light.bin').write_bytes(out)
(base/'light-sources.json').write_text(json.dumps(manifest,indent=2,ensure_ascii=False),encoding='utf8')

