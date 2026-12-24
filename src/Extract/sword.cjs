const path=require('path'),fs=require('fs'),a=path.join(process.env.ORI,'assets');
global.window={};const {T,Motion,Puppet}=require(path.join(process.env.Q,'pack-util.cjs'));
require(path.join(a,'catalog.js')); require(path.join(a,'rigs.js'));
const all=window.ORI_CLIPS,ori=new Puppet('ori',null),sword=new Puppet('sword',null);
function move(n){let c=all.find(x=>x.name===n),m;window.putClip=(_,x)=>m=new Motion(x);require(path.join(a,"clips",c.id+'.js'));return [c,m]}
const pt=new T.Vector3(),min=new T.Vector3(),max=new T.Vector3(),mid=new T.Vector3(),qu=new T.Quaternion();
const p=v=>[v.z,v.y,v.x].map(x=>x.toFixed(2)).join(',');

const db=window.ORI_RIGS,blade=new Puppet('blade',null);
const remap=db.blade.nodes.map(n=>db.sword.nodes.findIndex(a=>a[3]===n[3]));
if(remap.some(i=>i<0)||new Set(remap).size!==remap.length)throw Error("rig mapping");
const d=db.blade.meshes[0],mesh=blade.meshes[0],parts=[];
if(d.id!==1732||d.renderer!==15238||d.count!==290)throw Error("wrong rig");
console.log('swordRigNew',remap);
function i(n){let b=Buffer.alloc(4);b.writeInt32LE(n);parts.push(b)}
function str(s){let b=Buffer.from(s);i(b.length);parts.push(b)}
function floats(numbers){if(!numbers.every(Number.isFinite))throw Error("invalid curve");parts.push(Buffer.from(new Float32Array(numbers).buffer))}
str("Sword1");i(d.count);
const tris=Buffer.from(d.index,'base64');i(tris.length/2);parts.push(tris);
const cc=all.filter(c=>c.kind==='sword');i(cc.length);
for(let c of cc){
 const key=c.name.slice(5),[w,mb]=move(c.name),[o,ma]=move('ori'+key);
 let lookup={};if(key==="SwordAttackDownAirTest"){
   for(let j of ["Loop","AirTestResolve"])lookup[j]=move("oriSwordAttackDown"+j);
 }
 const length=key==="SwordAttackDownAirTest"?22:Math.max(o.steps,w.steps);
 str(key);i(length+1);floats([w.rate]);
 sword.reset();ori.reset();let maxLen=0;
 for(let t=0;t<=length;t++){
   const [g,mo]=key!=="SwordAttackDownAirTest"||t<9?[o,ma]:t<15?lookup.Loop:lookup.AirTestResolve;
   const sec=g===o?t/60:g===lookup.Loop?.[0]?(t-9)%4/60:(t-15)/60;
   mo.apply(ori,Math.min(sec,g.seconds),g);ori.group.updateMatrixWorld(true);
   mb.apply(sword,Math.min(t/w.rate,w.seconds),w);sword.group.updateMatrixWorld(true);
   // Clip paths have identical hashes on both skeletons, despite ordering.
   blade.reset();
   for(let k=0;k<remap.length;k++){
    const b=blade.bones[k],from=sword.bones[remap[k]];
    b.position.copy(from.position);b.quaternion.copy(from.quaternion);b.scale.copy(from.scale);
   }
   blade.group.updateMatrixWorld(true);
   const root=ori.root.getWorldPosition(new T.Vector3()),hip=ori.byName.pelvis_JNT.getWorldPosition(new T.Vector3()).sub(root);
   root.z+=hip.z-T.MathUtils.clamp(hip.z,-.18,.18);
   root.y+=hip.y-T.MathUtils.clamp(hip.y,-.42,.22);
   const handBone=ori.byName.weapon1_JNT,hand=handBone.getWorldPosition(new T.Vector3()).sub(root);
   handBone.getWorldQuaternion(qu);
   const tip=sword.byName.top_JNT.getWorldPosition(new T.Vector3());
   let point=tip.clone().applyQuaternion(qu).add(hand);
   const verts=[],values=[hand.z,hand.y,point.z,point.y,tip.x,tip.y,tip.z];
   for(let k=0;k<d.count;k++){mesh.getVertexPosition(k,pt);pt.applyMatrix4(mesh.matrixWorld);verts.push(pt.x,pt.y,pt.z);}
   floats(values.concat(verts));maxLen=Math.max(maxLen,tip.length());
 }
 console.log(key,w.steps,w.rate,maxLen.toFixed(2))
}
fs.writeFileSync(path.join(__dirname,"sword.bin"),Buffer.concat(parts))
