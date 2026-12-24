const fs=require('fs'),path=require('path'),out=__dirname,a=path.join(out,'assets');
global.window={};const {T,Motion,Puppet}=require(path.join(out,'pack-util.cjs'));
require(path.join(a,'catalog.js')); require(path.join(a,'rigs.js'));
const [leaf,leafClips]=JSON.parse(fs.readFileSync(path.join(out,'leaf.json'),'utf8'));window.ORI_RIGS.leaf=leaf;
for(const kind of ['ori','leaf']){
const rig=window.ORI_RIGS[kind],mesh=rig.meshes[0],chunks=[];
function i(x){let b=Buffer.alloc(4);b.writeInt32LE(x);chunks.push(b)}
function f(x){chunks.push(Buffer.from(new Float32Array(x).buffer))}
function raw(b){i(b.length);chunks.push(b)}
const str=s=>raw(Buffer.from(s)),dat=s=>raw(Buffer.from(s,'base64'));
str('OriMotion1');i(rig.nodes.length);
for(const [name,p] of rig.nodes){str(name);i(p)}
for(const key of ['verts','uv','index','skin','weight','bind'])dat(mesh[key]);
raw(Buffer.from(mesh.bones));dat(rig.albedo);
const clips=kind==='ori'?window.ORI_CLIPS.slice(0,328).map(x=>x.name.startsWith('grenadeThrow')?{...x,name:'ori'+x.name}:x):Object.entries(leafClips).map(([n,d])=>({name:'ori'+n,seconds:d.seconds,steps:Math.round(d.hz*d.seconds),rate:d.hz,source:d}));
i(clips.length);
for(const c of clips){
 let motion;window.putClip=(id,x)=>motion=new Motion(x);if(c.source&&kind==='leaf')motion=new Motion(c.source);else require(path.join(a,'clips',c.id+'.js'));
 const obj=new Puppet(kind,null);str(c.name.slice(3));i(c.steps+1);f([c.seconds,c.rate]);let range=[];
 for(let k=0;k<=c.steps;k++){
  motion.apply(obj,Math.min(k/c.rate,c.seconds),c);obj.group.updateMatrixWorld(true);
  const shift=obj.root.getWorldPosition(new T.Vector3());const buf=new Float32Array(10*obj.bones.length);let j=0;
  for(const bone of obj.bones){
   const p=bone.position,q=bone.quaternion,s=bone.scale;
   buf.set([p.x,p.y,p.z,q.x,q.y,q.z,q.w,s.x,s.y,s.z],j);j+=10
  }
  if(!buf.every(Number.isFinite))throw Error(c.name);
  chunks.push(Buffer.from(buf.buffer));
 }
}
fs.writeFileSync(path.join(__dirname,kind+'.bin'),Buffer.concat(chunks));console.log(clips.length,rig.nodes.length,mesh.count)
}
