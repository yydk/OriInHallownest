import * as T from './three.module.js';
const arr=(s,ctor=Float32Array)=>{
 const b=atob(s),u=new Uint8Array(b.length);
 for(let j=0;j<b.length;j++)u[j]=b.charCodeAt(j);
 return new ctor(u.buffer);
};
const registry=new Map(),cache=new Map();
window.putClip=(id,data)=>registry.get(id)?.(data);
export function fetchClip(id){
 if(cache.has(id))return cache.get(id);
 const wait=new Promise((resolve,reject)=>{
  const s=document.createElement('script');
  s.src='../assets/clips/'+id+'.js';
  const close=()=>{registry.delete(id);s.remove()};
  registry.set(id,d=>{try{resolve(new Motion(d))}catch(e){reject(e)}});
  s.onload=()=>{close();reject(Error('片段文件无效 '+id))};
  s.onerror=()=>{close();reject(Error('片段文件缺失 '+id))};document.head.append(s)
 });
 cache.set(id,wait);
 wait.catch(()=>cache.delete(id));
 if(cache.size>12)for(const [k,v]of cache)if(!registry.has(k)&&k!==id){cache.delete(k);break}
 return wait;
}
const clamp=(x,lo,hi)=>Math.max(lo,Math.min(hi,x));
const q1=new T.Quaternion(),q2=new T.Quaternion(),euler=new T.Euler(),deg=Math.PI/180;
class Motion{
 constructor(d){
  const bytes=arr(d.keys,Uint8Array),view=new DataView(bytes.buffer);
  this.keys=Array.from({length:d.sn},()=>[]);
  const F=i=>view.getFloat32(i,true),I=i=>view.getUint32(i,true);
  for(let p=0;p<bytes.length;){
   const time=F(p),count=I(p+4);p+=8;
   for(let j=0;j<count;j++,p+=20){
    if(time>=-1e-5&&Number.isFinite(time))this.keys[I(p)].push([time,F(p+4),F(p+8),F(p+12),F(p+16)]);
   }
  }
  this.dense=arr(d.dense,Uint16Array);this.full=arr(d.full);
  this.h=d.h;this.m=d.m;this.n=d.n;this.rate=d.rate;this.start=d.start;this.begin=d.begin;
  this.offset=d.sn;this.tracks=d.tracks;
  const constants=arr(d.constant);
  this.v=new Float64Array(d.sn+d.h+d.m+constants.length);
  this.v.set(constants,d.sn+d.h+d.m);
  if(this.keys.some(x=>!x.length))throw Error('键轨没有有效采样');
 }
 values(time){
  const t=this.start+time,v=this.v;
  for(let i=0;i<this.offset;i++){
   const a=this.keys[i];let lo=0,hi=a.length;
   while(lo+1<hi){const m=(lo+hi)>>1;if(a[m][0]<=t+1e-6)lo=m;else hi=m}
   const k=a[lo],dt=lo===a.length-1?0:Math.max(0,t-k[0]);
   v[i]=dt>0?((k[1]*dt+k[2])*dt+k[3])*dt+k[4]:k[4];
  }
  const pos=clamp((t-this.begin)*this.rate,0,this.n-1);
  const p=Math.floor(pos),q=Math.min(p+1,this.n-1),b=pos-p;
  const {dense,full,offset,h,m}=this;
  for(let j=0;j<h;j++)v[offset+j]=((1-b)*dense[p*h+j]+b*dense[q*h+j])/32767.5-1;
  for(let j=0;j<m;j++)v[offset+h+j]=(1-b)*full[p*m+j]+b*full[q*m+j];
  // Dense rotations can flip between equivalent antipodal quaternions.
  if(b>0&&this.h)for(const [,attr,i]of this.tracks){
   if(attr!==2||i<offset||i+4>offset+h)continue;
   const l=p*h+i-offset,r=q*h+i-offset;
   let dot=0;
   for(let j=0;j<4;j++)dot+=(dense[l+j]-32767.5)*(dense[r+j]-32767.5);
   if(dot<0)for(let j=0;j<4;j++)v[i+j]=(1-b)*(dense[l+j]/32767.5-1)-b*(dense[r+j]/32767.5-1);
  }
  return v;
 }
 apply(rig,time,clip){
  const v=this.values(time);
  for(const [k,attr,i] of this.tracks){
   const bone=rig.bones[k];
   if(attr===1)bone.position.fromArray(v,i);
   else if(attr===3)bone.scale.fromArray(v,i);
   else if(attr===2){
    const q=bone.quaternion.fromArray(v,i);
    if(q.lengthSq()>1e-12&&Number.isFinite(q.lengthSq()))q.normalize();else q.fromArray(rig.nodes[k][2],0).normalize();
   }else if(attr===4)bone.quaternion.setFromEuler(euler.set(v[i]*deg,v[i+1]*deg,v[i+2]*deg,'ZYX'));
  }
  if(clip.pivot){
   const a=clip.pivot;rig.root.position.set(v[a[0]],v[a[1]],v[a[2]]);
   rig.root.quaternion.set(v[a[3]],v[a[4]],v[a[5]],v[a[6]]).normalize();
  }
 }
}
const vec=new T.Vector3();
class Puppet{
 constructor(kind,tex){
  const def=window.ORI_RIGS[kind];this.kind=kind;this.nodes=def.nodes;
  this.group=new T.Group();this.meshes=[];this.bones=[];
  this.byName={};this.links=[];
  for(const [name,p,raw] of def.nodes){
   const bone=new T.Bone();bone.name=name;
   (p<0?this.group:this.bones[p]).add(bone);
   this.bones.push(bone);this.byName[name]=bone;
   if(p>=0&&name.endsWith('_JNT')&&this.bones[p].name.endsWith('_JNT'))this.links.push([bone,this.bones[p]]);
  }
  this.reset();
  this.group.updateMatrixWorld(true);
  for(const d of def.meshes){
   const geo=new T.BufferGeometry();
   geo.setAttribute('position',new T.BufferAttribute(arr(d.verts),3));
   geo.setAttribute('skinIndex',new T.BufferAttribute(arr(d.skin,Uint8Array),4));
   geo.setAttribute('skinWeight',new T.BufferAttribute(arr(d.weight),4));
   if(d.uv)geo.setAttribute('uv',new T.BufferAttribute(arr(d.uv),2));
   geo.setIndex(new T.BufferAttribute(arr(d.index,Uint16Array),1));geo.computeVertexNormals();
   const inv=arr(d.bind),bs=d.bones.map(i=>this.bones[i]);
   const skeleton=new T.Skeleton(bs,bs.map((_,i)=>new T.Matrix4().fromArray(inv,i*16).transpose()));
   const mat=kind==='ori'?new T.MeshStandardMaterial({map:tex,side:T.DoubleSide,roughness:.92,metalness:0,emissiveMap:tex,emissive:0xffffff,emissiveIntensity:.43}):
    new T.MeshStandardMaterial({color:0x4be5fc,emissive:0x1182b6,emissiveIntensity:.92,side:T.DoubleSide,roughness:.52,metalness:.16});
   const mesh=new T.SkinnedMesh(geo,mat);
   mesh.frustumCulled=false;mesh.name=d.name;
   mesh.bind(skeleton,new T.Matrix4());this.group.add(mesh);this.meshes.push(mesh);
  }
  this.root=this.byName.root_JNT;
 }
 reset(){
  for(let i=0;i<this.bones.length;i++){
   const b=this.bones[i],v=this.nodes[i][2];
   if(i===0){b.position.set(0,0,0);b.quaternion.identity();b.scale.fromArray(v,7);continue}
   b.position.fromArray(v,4);b.quaternion.fromArray(v).normalize();b.scale.fromArray(v,7);
  }
 }
 addBounds(box,step){
  for(const m of this.meshes){
   for(let i=0;i<m.geometry.attributes.position.count;i+=step){
    m.getVertexPosition(i,vec);vec.applyMatrix4(m.matrixWorld);
    if(Number.isFinite(vec.x+vec.y+vec.z))box.expandByPoint(vec);
   }
  }
 }
}

export { Motion,Puppet,T };
