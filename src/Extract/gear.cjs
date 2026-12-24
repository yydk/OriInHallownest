const path=require('path'),fs=require('fs'),a=path.join(process.env.ORI,'assets');
global.window={};const {T,Motion,Puppet}=require(path.join(process.env.Q,'pack-util.cjs'));
require(path.join(a,'catalog.js')); require(path.join(a,'rigs.js'));
const all=window.ORI_CLIPS,ori=new Puppet('ori',null),sword=new Puppet('sword',null);
function move(n){let c=all.find(x=>x.name===n),m;window.putClip=(_,x)=>m=new Motion(x);require(path.join(a,"clips",c.id+'.js'));return [c,m]}
const pt=new T.Vector3(),min=new T.Vector3(),max=new T.Vector3(),mid=new T.Vector3(),qu=new T.Quaternion();
const p=v=>[v.z,v.y,v.x].map(x=>x.toFixed(2)).join(',');


const parts=[];
function i(n){let b=Buffer.alloc(4);b.writeInt32LE(n);parts.push(b)}
function str(s){let b=Buffer.from(s);i(b.length);parts.push(b)}
function floats(a){if(!a.every(Number.isFinite))throw Error('invalid');parts.push(Buffer.from(new Float32Array(a).buffer))}
str('Gear2');
for(const kind of ['hammer','bow']){
 const puppet=new Puppet(kind,null),db=window.ORI_RIGS[kind],idx=[];
 let count=0;
 for(const m of db.meshes){
   const src=Buffer.from(m.index,'base64');
   for(let k=0;k<src.length;k+=2)idx.push(src.readUInt16LE(k)+count);
   count+=m.count;
 }
 i(count);i(idx.length);parts.push(Buffer.from(new Uint16Array(idx).buffer));
 for(const m of db.meshes){
   const uv=Buffer.from(m.uv,'base64');if(uv.length!==m.count*8)throw Error('uv');parts.push(uv);
 }
 const tracks=all.filter(c=>c.kind===kind);i(tracks.length);
 for(const w of tracks){
   const [,mb]=move(w.name),key=w.name.slice(kind.length);str(key);i(w.steps+1);floats([w.rate]);puppet.reset();
   for(let f=0;f<=w.steps;f++){
    mb.apply(puppet,Math.min(f/w.rate,w.seconds),w);puppet.group.updateMatrixWorld(true);
    const tip=puppet.byName[kind==='hammer'?'top_SKN':'arrow_SKN'].getWorldPosition(new T.Vector3());
    const origin=puppet.root.getWorldPosition(new T.Vector3()),inv=puppet.root.getWorldQuaternion(new T.Quaternion()).invert();
    tip.sub(origin).applyQuaternion(inv);
    const v=[tip.x,tip.y,tip.z];
    for(let j=0;j<db.meshes.length;j++){
     const m=puppet.meshes[j];
     for(let k=0;k<db.meshes[j].count;k++){
      m.getVertexPosition(k,pt);pt.applyMatrix4(m.matrixWorld).sub(origin).applyQuaternion(inv);
      v.push(pt.x,pt.y,pt.z);
     }
    }
    floats(v);
    if(f===Math.floor(w.steps/2))console.log(key,w.steps,tip.toArray().map(q=>q.toFixed(2)).join(','));
   }
 }
}
fs.writeFileSync(path.join(__dirname,'gear.bin'),Buffer.concat(parts));
