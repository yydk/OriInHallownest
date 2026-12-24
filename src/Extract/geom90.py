from native90 import *
import math,numpy as np
from functools import lru_cache
qa=Path(os.environ['QA'])
def timeline(tid):
 a=obj(tid)
 for j in range(u(a,68)):
  s=72+52*j
  yield u(a,s+36),tuple(round(uf('<f',a,s+k)[0],5) for k in (0,16)),tuple(u(a,s+k)for k in [4,8,20,24])
def mat(g):
 r=next(i for i in components(g)if ids[i][2]in(23,199))
 f,k=ref(ff,obj(r),76)
 return f,k,unity(f,k)["m_SavedProperties"]
def mesh(g):
 r=next(i for i in components(g)if ids[i][2]==33)
 return ref(ff,obj(r),12)
@lru_cache(None)
def unity(f,i):return readunity(i,f)
def prop(d,key):return dict(d[key])
def pptr(f,d):return archive(f)[2][d["m_FileID"]],d["m_PathID"]
def mref(g):
 f,k,d=mat(g);return pptr(f,prop(d,'m_TexEnvs')['_MainTex']['m_Texture'])
def mxy(tr):
 x,y,z,w,a,b,c,sx,sy,sz=uf('<10f',obj(tr),12)
 return np.array([[(1-2*(y*y+z*z))*sx,2*(x*y-w*z)*sy,2*(x*z+w*y)*sz,a],[2*(x*y+w*z)*sx,(1-2*(x*x+z*z))*sy,2*(y*z-w*x)*sz,b],[2*(x*z-w*y)*sx,2*(y*z+w*x)*sy,(1-2*(x*x+y*y))*sz,c],[0,0,0,1]])
def world(g,until=0):
 t=transform(g);m=np.eye(4)
 while t and t!=until:m=mxy(t)@m;t=parent(t)
 return m
def keys(a,o):
 n=u(a,o);assert 0<=n<150,n
 return [uf('<4f',a,o+4+i*28)for i in range(n)],o+16+28*n
def value(seq,t):
 if not seq:return 0
 for l,h in zip(seq,seq[1:]):
  if t<=h[0]:
   span=h[0]-l[0];s=max(0,(t-l[0])/span)
   return l[1]+(h[1]-l[1])*s*s*(3-2*s)+span*s*(1-s)*((1-s)*l[3]-s*h[2])
 return seq[-1][1]
def describe(g):
 print('G',g,ident(g),np.round(world(g)[:3,3],2))
 try:
  m=mesh(g);d=unity(*m);n=d['m_VertexData']['m_VertexCount'];print('Mesh',m,n,(len(d['m_VertexData']['m_DataSize']) or d['m_StreamData']['size'])/n,[(i,c['stream'],c['offset'],c['format'],c['dimension']) for i,c in enumerate(d['m_VertexData']['m_Channels']) if c['dimension']])
 except Exception as e: print('m',str(e))
 f,k,d=mat(g)
 print('Mat',f,k,ident(k,f),'texture',[(n,ident(p['m_Texture']['m_PathID'],archive(f)[2][p['m_Texture']['m_FileID']]))for n,p in d["m_TexEnvs"]if p['m_Texture']['m_PathID']][:12])
 print('color',[(n,np.round(list(c.values()),3).tolist()) for n,c in d['m_Colors'] if ('_MainTex' in n or n in ('_Color','_TintColor','_GlowColor'))])
if __name__=='__main__':
 for g in [5574,6043,6154,8272,8619,8482,8244,4200,6400,8239,8409,8725,8243,8397]:print(g,ident(g),np.round(world(g)[:3,3],2))
 for i in [24755,24763,24601,24701]:
  print(i,' '.join(f'{k}:{ident(go(k))} {x[0]}-{x[1]}'for k,x,b in timeline(i) if k))
 for g in [4200,6400,8239,4254,8735,8685,8667,8587,8691,8668,8712]:
  try:describe(g)
  except Exception as err: print(type(err),err)
 print(path(6154));ls(6154,1)

