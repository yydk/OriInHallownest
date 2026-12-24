import struct, os, re, sys, time, pathlib, collections, json
from pathlib import Path
from struct import unpack_from as uf
data=Path(os.environ["DATA"])
work=Path(os.environ["WORK"])
ori=Path(os.environ["ORI"])
import mmap,functools
def u(b,i=0): return uf('<I',b,i)[0]
def bufstr(b,i):
 n=u(b,i)
 if n>131072: raise ValueError(n)
 return b[i+4:i+4+n].decode('utf-8','replace'), (i+n+7)&~3
def header(b):
 ml,sz,ver,st=uf('>IIII',b)
 assert ver==17 and b[16]==0
 cur=b.find(b'\0',20)+1
 platform,tt,c=uf('<i?i',b,cur); cur+=9
 assert not tt
 types=[]
 for i in range(c):
  k,strip,si=uf('<i?h',b,cur)
  types.append(k);cur+=23+16*(k==114)
 no=u(b,cur);cur=(cur+7)&~3
 obj=[(pid,st+sm,l,types[ti]) for pid,sm,l,ti in struct.iter_unpack('<qIIi',b[cur:cur+no*20])]
 cur+=no*20
 ns=u(b,cur);cur=(cur+7&~3)+ns*12
 ne=u(b,cur);cur+=4
 external=[]
 for _ in range(ne):
  cur=b.find(b'\0',cur)+21
  end=b.find(b'\0',cur)
  external.append(b[cur:end].decode('utf-8','replace'));cur=end+1
 return obj,external
@functools.lru_cache(maxsize=12)
def archive(name):
 with open(data/name,'rb') as f:b=mmap.mmap(f.fileno(),0,access=mmap.ACCESS_READ)
 ob,ex=header(b)
 return b,{i:(s,l,k) for i,s,l,k in ob},[name]+ex
def raw(name,i):
 b,ids,ex=archive(name)
 s,l,k=ids[i];return b[s:s+l]
def spec(name,i):
 b,ids,ex=archive(name)
 return ids[i]
def ref(name,b,o):
 a,i=uf('<iq',b,o)
 return archive(name)[2][a],i
def ms(b,i):
 n,i=bufstr(b,i)
 cls,i=bufstr(b,i+20)
 ns,i=bufstr(b,i);assembly,i=bufstr(b,i)
 return ns,cls,assembly
F='sharedassets2.assets'
b,ids,ex=archive(F)
def obj(i,f=F):return raw(f,i)
@functools.lru_cache(None)
def ident(i,f=F):
 if i==0:return 'ø'
 if f.startswith(('library/','resources/')):return '#'+str(i)
 try:k=spec(f,i)[2]
 except Exception:return '???'+f+'_'+str(i)
 a=obj(i,f)
 if k==114:
  ff,j=ref(f,a,16)
  cl=ms(raw(ff,j),0)[1] if j and ff.endswith('assets') else ''
  owner=ref(f,a,0)
  n=ident(owner[1],owner[0]) if owner[1] else bufstr(a,28)[0]
  return cl+':'+n
 if k==1:return bufstr(a,12+12*u(a))[0]
 if k==4:return ident(uf('<q',a,4)[0],f)
 if k in [21,28,43,49,74,83,90,91,213,221,328,115,142,156]:return bufstr(a,0)[0]
 return 'k'+str(k)+':'+str(i)
def go(i):return i if ids[i][2]==1 else u(obj(i),4)
def components(g):
 a=obj(go(g));return [u(a,8+12*j) for j in range(u(a))]
def transform(i):return components(i)[0]
def parent(i):
 a=obj(transform(i));return u(a,len(a)-8)
def path(i):
 p=transform(i);names=[]
 while p and len(names)<24:
  names.append(ident(p));p=parent(p)
 return '/'.join(reversed(names))
def findref(*what):
 targets={z:struct.pack('<iq',0,z) for z in what}
 for i,(s,l,k) in ids.items():
  if k!=114:continue
  a=obj(i)
  js=[(z,a.find(p,28)) for z,p in targets.items() if p in a[28:]]
  if js:print(i,ident(i),l,js)

def children(i):
 a=obj(transform(i))
 assert len(a)==68+12*u(a,52),i
 return [u(a,60+12*z) for z in range(u(a,52))]
def below(i,level=0):
 yield level,go(i)
 for k in children(i):yield from below(k,level+1)
def tree(i,limit=3):
 for lev,g in below(i):
  if lev>limit:continue
  j=components(g)
  print((' '*lev)+ident(g),' '.join('%d:%s[%d]'%(x,ident(x).split(':')[0],len(obj(x))) for x in j[1:] if ids[x][2]==114))

rates=[struct.pack('<f',h) for h in (60,30,24,25,50,15,12,20,10,1)]
def low(a):
 nam,p=bufstr(a,0)
 hz=uf('<f',a,p+32)[0]
 if not (hz>0 and hz<300 and not any(a[p+4:p+32])):return None
 for target in [a[p+32:p+36]]+rates:
  pos=p+64
  while True:
   pos=a.find(target,pos)
   if pos==-1:break
   at=pos;pos+=4
   if at%4 or at+12>len(a):continue
   sn,n,d,h,m=uf('<5I',a,at-20)
   if n>60000 or d>5000 or sn>5000 or h+m!=d or u(a,at+8)!=h*n:continue
   fp=(at+12+2*h*n+3)&~3
   if fp+4>len(a) or u(a,fp)!=m*n:continue
   cp=fp+4+4*m*n
   if cp+4>len(a):continue
   at2=cp+4+u(a,cp)*4
   if at2+28>len(a):continue
   start,stop=uf('<ff',a,at2)
   if not (0<=start<=stop<=3000):continue
   end=at2+24
   ar=[]
   for sz in [4,8,4]:
    if end+4>len(a):break
    ar.append(u(a,end))
    end+=4+u(a,end)*sz
   end+=12
   if end+4>len(a):continue
   l=u(a,end)
   if end+4+28*l+8>len(a):continue
   binds=[uf('<II12xI',a,end+4+j*28) for j in range(l)]
   sizes=[4 if t==4 and f==2 else 3 if t==4 and f in (1,3,4) else 1 for _,f,t in binds]
   if sum(sizes)!=sn+d+u(a,cp):continue
   return dict(hz=hz,rate=uf('<f',a,at)[0],start=start,stop=stop,frames=n,sn=sn,d=d,h=h,m=m,cn=u(a,cp),samples=at+12,full=fp+4,binds=binds,sizes=sizes,loop=a[end-11],bc=l,ar=ar)

from UnityPy.helpers import Tpk, TypeTreeHelper
from UnityPy.helpers.UnityVersion import UnityVersion
from UnityPy.streams import EndianBinaryReader
ver=UnityVersion.from_str('2018.4.24f1')
S1='sharedassets1.assets'
def readunity(i,f=F):
 k=spec(f,i)[2];a=obj(i,f)
 node=Tpk.get_typetree_node(k,ver)
 return TypeTreeHelper.read_typetree(node,EndianBinaryReader(a,endian='<'),True,len(a),True)

