from reader import *
import base64,csv,hashlib,io,math,os,zlib,sys,collections
import numpy as np
import UnityPy
from UnityPy.helpers.MeshHelper import MeshHandler
P=ori/'player';A=ori/'assets';I=ori/'索引'
for d in [P,A,I,A/'clips']:d.mkdir(exist_ok=True,parents=True)
def dumps(ob):return json.dumps(ob,allow_nan=False,separators=(',',':'),ensure_ascii=False)
def write(p,s):p.write_text(s,encoding='utf8')
def b64(b):return base64.b64encode(b).decode('ascii')
def hashof(b):return hashlib.sha256(b).hexdigest()
F0='sharedassets0.assets';R='resources.assets'
groups={'ori':(9919,31,F0,[15235]),'hammer':(10363,2043,F,[15236]),'sword':(9040,2038,F,[15233]),'blade':(9662,2039,F,[15238]),'bow':(11441,2041,F,[15239,15241])}
avatars={};rigs={}
def mesh(scene,si,lookup):
 a=obj(si);mf,mi=ref(F,a,144);n=u(a,156)
 bones=[u(a,164+12*j) for j in range(n)]
 m=scene[mf].objects[mi].read();mh=MeshHandler(m);mh.process()
 assert len(m.m_BindPose)==n
 bp=np.array([[getattr(mm,'e%d%d'%(i,j)) for i in range(4) for j in range(4)]for mm in m.m_BindPose],'<f4')
 indices=np.array(mh.m_BoneIndices,dtype='uint8')
 weights=np.array(mh.m_BoneWeights,dtype='float32')
 weights/=np.maximum(1e-9,weights.sum(axis=1,keepdims=True))
 assert indices.max()<n and np.min(weights.sum(axis=1))>.99
 tris=np.array([t for s in mh.get_triangles() for t in s],'<u2').reshape(-1)
 assert tris.max()<mh.m_VertexCount
 return dict(name=m.m_Name,source=mf,renderer=si,id=mi,bones=[lookup[t] for t in bones],bind=b64(bp),verts=b64(np.array(mh.m_Vertices,'<f4')),uv=b64(np.array(mh.m_UV0,'<f4')[:,:2]) if mh.m_UV0 else '',index=b64(tris),skin=b64(indices),weight=b64(weights),count=mh.m_VertexCount,triangles=len(tris)//3)
def make_rigs():
 scene={f:UnityPy.load(str(data/f)).assets[0] for f in [F,F0]}
 for kind,(root,aid,af,skins) in groups.items():
  name=path(root);av=dict(readunity(aid,af)['m_TOS'])
  lookup={};nodes=[];byhash={}
  for depth,oid in below(root):
   tid=transform(oid);s=path(oid)[len(name):].lstrip('/')
   if s not in av.values():continue
   h=zlib.crc32(s.encode())
   assert av.get(h)==s
   tf=obj(tid);pq=uf('<10f',tf,12)
   idx=len(nodes);lookup[tid]=idx;byhash[h]=idx
   nodes.append([ident(oid),lookup.get(parent(oid),-1),list(pq),str(h),tid])
  print(kind,len(av),len(nodes),'unlinked',[(h,v[:60])for h,v in av.items()if h not in byhash][:6],flush=True)
  if kind=='ori':assert all(h in byhash for h,v in av.items() if v.endswith(('_JNT','_SKN')))
  avatars[kind]=byhash
  rigs[kind]=dict(nodes=nodes,meshes=[mesh(scene,si,lookup)for si in skins])
 im=scene[F0].objects[2].read().image
 buf=io.BytesIO();im.save(buf,format='PNG',compress_level=4)
 rigs['ori']['albedo']=b64(buf.getvalue())
 write(A/'rigs.js','window.ORI_RIGS='+dumps(rigs)+';')
make_rigs()
def ensure(cond,msg):
 if not cond:raise ValueError(msg)
clips=[]
for row in json.loads(Path('tracks.json').read_text('utf8')):
  f,i,kind,clipid,label,asset=row
  a=obj(i,f);nam,start=bufstr(a,0);r=low(a)
  assert r and nam==asset,(nam,label,asset)
  unusual=collections.Counter()
  sn,n,h,m,cn=[r[k]for k in ('sn','frames','h','m','cn')]
  k=start+1328;end=r['samples']-32
  ensure(k+4+u(a,k)*4==end,'键轨长度异常')
  st=a[k+4:end];p=0;keys=0
  while p<len(st):
   sec,c=uf('<fI',st,p);p+=8
   ensure(p+20*c<=len(st),'不完整的键记录')
   for v in range(c):ensure(u(st,p+v*20)<sn,'键轨索引越界')
   p+=20*c;keys+=c
  assert p==len(st)
  dense=a[r['samples']:r['samples']+2*h*n]
  rawf=a[r['full']:r['full']+4*m*n];constant=a[r['full']+4*m*n+4:r['full']+4*m*n+4+4*cn]
  bind=[];off=0;unknown=[]
  for (hashid,attr,tp),cnt in zip(r['binds'],r['sizes']):
   j=avatars[kind].get(hashid)
   if tp==4 and j is not None:bind.append([j,attr,off])
   elif tp==4:unknown.append([hashid,attr])
   else:unusual[tp]+=1
   off+=cnt
  ensure(len(bind)>0,'无匹配的骨骼')
  duration=r['stop']-r['start'];steps=math.ceil(round(duration*r['hz'],3))
  c=dict(id=clipid,name=label,kind=kind,source=f,pid=i,rate=r['hz'],seconds=duration,steps=steps,loop=bool(r['loop']))
  if kind!='ori':
   pivot=[];idx=0
   for (hh,attr,typ),count in zip(r['binds'],r['sizes']):
    if typ==95:pivot.append([attr,idx])
    idx+=count
   if len(pivot)==7:c['pivot']=[p[1] for p in sorted(pivot)]
  clips.append(c)
  js=dict(tracks=bind,sn=sn,n=n,h=h,m=m,keys=b64(st),dense=b64(dense),full=b64(rawf),constant=b64(constant),rate=r['rate'],start=r['start'],begin=uf('<f',a,r['samples']-8)[0])
  write(A/'clips'/(clipid+'.js'),'window.putClip('+dumps(clipid)+','+dumps(js)+');')
write(A/'catalog.js','window.ORI_CLIPS='+dumps(clips)+';')
print('tracks',len(clips))
