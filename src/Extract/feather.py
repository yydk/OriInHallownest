import csv,math,base64,zlib,io
from reader import *
import UnityPy
import numpy as np
from UnityPy.helpers.MeshHelper import MeshHandler
def b64(b):return base64.b64encode(b).decode('ascii')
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

root=7336;av=dict(readunity(2040,F)['m_TOS'])
lookup={};nodes=[];byhash={}
name=path(root)
for depth,oid in below(root):
 tid=transform(oid);s=path(oid)[len(name):].lstrip('/')
 if s not in av.values():continue
 h=zlib.crc32(s.encode())
 assert av.get(h)==s
 i=len(nodes);lookup[tid]=i;byhash[h]=i
 nodes.append([ident(oid),lookup.get(parent(oid),-1),list(uf('<10f',obj(tid),12)),str(h),tid])
f1='sharedassets1.assets'
scene={f:UnityPy.load(str(data/f)).assets[0] for f in (F,f1)}
tex=scene[f1].objects[1718].read().image;buf=io.BytesIO();tex.save(buf,format='PNG')
rig=dict(nodes=nodes,meshes=[mesh(scene,15245,lookup)],albedo=b64(buf.getvalue()))
print('Feather',tex.size,rig['meshes'][0]['count'])
res={}
for key,pid in [('Glide',3067),('GlideMove',3674),('Leaf',4542),('LeafAir',2125)]:
 a=obj(pid,f1);r=low(a);_,start=bufstr(a,0)
 sn,n,h,m,cn=[r[k] for k in ('sn','frames','h','m','cn')]
 k=start+1328;end=r['samples']-32
 assert k+4+u(a,k)*4==end
 st=a[k+4:end]
 dense=a[r['samples']:r['samples']+2*h*n]
 rawf=a[r['full']:r['full']+4*m*n];constant=a[r['full']+4*m*n+4:r['full']+4*m*n+4+4*cn]
 bind=[];off=0;pivot={}
 for (hashid,attr,tp),cnt in zip(r['binds'],r['sizes']):
  if tp==4:bind.append([byhash[hashid],attr,off])
  if tp==95:pivot[attr]=off
  off+=cnt
 print(key,bind,pivot)
 res[key]=dict(pivot=[pivot[i]for i in range(7)],tracks=bind,sn=sn,n=n,h=h,m=m,keys=b64(st),dense=b64(dense),full=b64(rawf),constant=b64(constant),rate=r['rate'],start=r['start'],begin=uf('<f',a,r['samples']-8)[0],seconds=r['stop']-r['start'],hz=r['hz'])
Path(os.environ['Q'],'leaf.json').write_text(json.dumps([rig,res]),encoding='utf8')
