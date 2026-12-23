const B=window.BABYLON,V=B.Vector3,TAU=Math.PI*2
let seed=184173
const rnd=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296)
export function mapped(scene,name,w,h,draw){
 const tex=new B.DynamicTexture(name,{width:w,height:h},scene,true)
 const g=tex.getContext();draw(g,w,h);tex.update()
 const m=new B.StandardMaterial(name,scene)
 m.emissiveTexture=tex;m.disableLighting=true;m.backFaceCulling=false
 return m
}
function halo(g,x,y,r,color){
 const a=g.createRadialGradient(x,y,0,x,y,r)
 a.addColorStop(0,color);a.addColorStop(1,'transparent')
 g.fillStyle=a;g.fillRect(x-r,y-r,2*r,2*r)
}
function skyline(g,w,h){
 const grad=g.createLinearGradient(0,0,0,h)
 for(const [off,c] of [[0,'#040b19'],[.28,'#163056'],[.49,'#54648a'],[.61,'#ba6e6a'],[.74,'#263956'],[1,'#070d19']])grad.addColorStop(off,c)
 g.fillStyle=grad;g.fillRect(0,0,w,h)
 for(let i=0;i<1100;i++){
  g.fillStyle='rgba(180,215,255,'+rnd()*.66+')'
  g.fillRect(rnd()*w,rnd()*h*.62,rnd()*2,1)
 }
 const x=w*.624,y=h*.34,r=h*.265
 g.globalCompositeOperation='screen'
 halo(g,x,y,r*2,'#ff7e39');halo(g,x,y,r*1.3,'#ff6c18')
 g.globalCompositeOperation='source-over'
 const disk=g.createLinearGradient(0,y-r,0,y+r)
 disk.addColorStop(0,'#fff7c1');disk.addColorStop(.48,'#ffb84d');disk.addColorStop(1,'#fc3d24')
 g.fillStyle=disk;g.beginPath();g.arc(x,y,r,0,TAU);g.fill()
 for(let i=0;i<500;i++){
  g.fillStyle=rnd()<.5?'#1320380c':'#ffcaae0c'
  g.fillRect(rnd()*w,h*(.2+rnd()*.57),5+rnd()*w*.21,.2+rnd()*6)
 }
 for(let k=0;k<4;k++){
  let u=-5
  while(u<w){
   const a=(18+rnd()*63)*(k*.53+.63),v=h*(.42+k*.086-rnd()*.32)+Math.cos(u*.01)*53
   const tone=['#57627e','#34496b','#1b3050','#0a162b'][k]
   g.fillStyle=tone;g.fillRect(u,v,a,h-v);g.fillRect(u+a*.15,v-15,a*.66,15)
   g.fillStyle='#020b1e63';g.fillRect(u,v,a*.34,h-v)
   g.fillStyle='#ffc68d7a';g.fillRect(u+a-2,v,2,h-v)
   for(let j=0;j<5;j++){
    const px=u+rnd()*a,ph=rnd()*a
    g.fillStyle=tone;g.fillRect(px,v-ph,2,ph)
    if(j===1){g.fillStyle='#ff9955';g.fillRect(px,v-ph,3,3);halo(g,px,v-ph,14,'#ff5617')}
   }
   for(let j=v+13;j<h;j+=5+k*2)for(let m=u+4;m<u+a-5;m+=6+k){
    if(rnd()>.36)continue
    g.fillStyle=rnd()>.16?'#94dcff74':'#ffb861b8';g.fillRect(m,j,3+k,1+rnd()*2)
   }
   if(k>0&&rnd()<.56){
    g.fillStyle=rnd()>.42?'#ff6637':'#47caff'
    g.fillRect(u+a*.42,v+5,2,a*1.17)
   }
   u+=a+5+rnd()*33
  }
  halo(g,x,y+r,r*1.5,'rgba(255,123,65,.23)')
 }
}
function surface(g,n){
 const s=n/2
 g.translate(s,s)
 g.fillStyle='#0c1723';g.fillRect(-s,-s,n,n)
 const arc=(r,color,w,start=0,end=TAU)=>{
  g.strokeStyle=color;g.lineWidth=w;g.beginPath();g.arc(0,0,r,start,end);g.stroke()
 }
 for(const [lo,hi,num] of [[0,198,8],[199,460,16],[461,726,24],[727,883,48],[884,1018,96]]){
  for(let i=0;i<num;i++){
   const a=i*TAU/num,b=(i+1)*TAU/num-.002
   const v=28+Math.floor(rnd()*12)
   arc((hi+lo)*.5,'rgb('+v+','+(v+14)+','+(v+31)+')',hi-lo-3,a,b)
   arc(lo+3,'#6685a390',1.8,a,b)
   arc(hi-4,'#070f1b',2,a,b)
   for(let j=0;j<3;j++){
    const start=a+.003+rnd()*.012
    arc(lo+18+j*6,'#132132',3,start,Math.min(start+.055,b))
   }
   for(let j=0;j<6;j++){
    const t=a+.014+(b-a-.028)*rnd(),rr=lo+12+rnd()*(hi-lo-24)
    g.fillStyle='#0a1727';g.beginPath();g.arc(rr*Math.sin(t),rr*Math.cos(t),2.8,0,TAU);g.fill()
   }
  }
 }
 for(let i=0;i<96;i++){
  g.save();g.rotate(i*TAU/96)
  if(i%12===0){
   g.fillStyle='#a7c4d2b5';g.fillRect(-7,220,14,100)
   g.fillRect(-3,330,6,336)
   g.fillStyle='#060f1e';g.fillRect(-52,490,104,150)
   for(let j=0;j<17;j++){g.fillStyle='#32455c';g.fillRect(-50,494+j*8.3,100,4.6)}
   g.fillStyle='#9bb0c3';g.textAlign='center';g.font='bold 30px monospace'
   g.fillText('0'+(i/12+1),0,693)
  }else{
   g.fillStyle='#91abc3aa';g.fillRect(-2,748,4,i%3?14:34)
  }
  g.fillStyle='#0a1320';g.fillRect(-24,907,48,67)
  g.fillStyle='#3c526b';g.fillRect(-21,911,42,34)
  g.fillStyle=i%4?'#ffc487':'#536580';g.fillRect(-20,942,40,5)
  g.restore()
 }
 for(const r of [202,213,436,743,879,890,993])arc(r,'#849fb878',2)
 for(let i=0;i<24;i++)arc(875,'#c1ddeb',3,i*TAU/24+.012,(i+1)*TAU/24-.006)
 for(let i=0;i<48000;i++){
  g.fillStyle=rnd()<.5?'#0409123d':'#deeaff25'
  g.fillRect(rnd()*n-s,rnd()*n-s,.5+rnd()*2,rnd()*5)
 }
 for(let i=0;i<700;i++){
  g.strokeStyle='#9bc1dd15';g.beginPath()
  const x=rnd()*n-s,y=rnd()*n-s
  g.moveTo(x,y);g.lineTo(x+rnd()*34-17,y+rnd()*74-37);g.stroke()
 }
 for(let j=0;j<12;j++){
  const a=j*TAU/12,x=Math.cos(a)*s*.87,y=Math.sin(a)*s*.87
  halo(g,x,y,320,j%3?'#18aaf02c':'#f87d223d')
 }
 const pixels=g.getImageData(0,0,n,n),data=pixels.data
 for(let i=0;i<data.length;i+=4){const v=(rnd()-.5)*13;data[i]+=v;data[i+1]+=v;data[i+2]+=v}
 g.putImageData(pixels,0,0)
}
export function makeStage(scene){
 const staticRoot=new B.TransformNode('deck',scene)
 const backdrop=B.MeshBuilder.CreatePlane('twilight',{width:31,height:10.33},scene)
 backdrop.material=mapped(scene,'sky',3072,1024,skyline)
 backdrop.position.set(0,1.42,10)
 const made=new Map()
 function solid(col){
  if(made.has(col))return made.get(col)
  const m=new B.StandardMaterial(col,scene)
  m.disableLighting=true;m.emissiveColor=B.Color3.FromHexString(col)
  made.set(col,m);return m
 }
 const batches=new Map()
 function block(m,x,y,z,w,h,d,angle=0){
  if(typeof m==='string')m=solid(m)
  const o=B.MeshBuilder.CreateBox('deck',{width:w,height:h,depth:d},scene)
  o.position.set(x,y,z);o.rotation.y=angle;o.material=m
  if(!batches.has(m))batches.set(m,[])
  batches.get(m).push(o)
  return o
 }
 const windows=Array.from({length:5},(_,k)=>mapped(scene,'tower'+k,256,1024,(g,w,h)=>{
   g.fillStyle=['#0b1423','#0c1931','#122238','#071120','#0b1828'][k];g.fillRect(0,0,w,h)
   for(let i=0;i<w;i+=15){
    g.fillStyle='#39638a54';g.fillRect(i,0,1,h)
    for(let j=0;j<h;j+=14){
     if(rnd()>.46)continue
     g.fillStyle=rnd()<.13?'#e49654':'#4d91b5'
     g.globalAlpha=.11+rnd()*.62;g.fillRect(i+2,j,10,5)
    }
   }
   g.globalAlpha=1
   for(let j=0;j<h;j+=109){g.fillStyle='#040d1b';g.fillRect(0,j,w,17)}
   g.fillStyle='#0c1620';g.fillRect(0,0,w,25)
   g.fillStyle=k%2?'#4aabdd':'#f46630';g.fillRect(5,0,3,h)
 }))
 for(let i=0;i<110;i++){
  const t=rnd()*TAU,r=18+rnd()*35,w=1.9+rnd()*4,h=r<25?-6-rnd()*10:rnd()*13-9
  const x=Math.sin(t)*r,z=Math.cos(t)*r
  if(z<0&&h>0)continue
  block(windows[i%5],x,h-14,z,w,28,w*.9)
  block('#162a42',x,h,z,w+.06,.14,w*.9+.06)
  block('#091323',x,h+.4,z,w*.66,.79,w*.67)
  block('#31465e',x,h+1.3,z,.085,2,.085)
  block('#ff683f',x,h+2.35,z,.115,.15,.115)
 }
 const ground=B.MeshBuilder.CreateGround('titanium',{width:26.6,height:26.6},scene)
 const floor=mapped(scene,'plate',2048,2048,surface)
 floor.disableLighting=false;floor.diffuseTexture=floor.emissiveTexture;floor.emissiveTexture=null
 floor.specularColor=new B.Color3(.38,.56,.72);floor.specularPower=64
 ground.material=floor;ground.parent=staticRoot
 // Round aperture outside the machined plate.
 const tex=floor.diffuseTexture,g=tex.getContext()
 g.setTransform(1,0,0,1,0,0);g.globalCompositeOperation='destination-in'
 g.beginPath();g.arc(1024,1024,1023,0,TAU);g.fillStyle='white';g.fill()
 tex.hasAlpha=true;tex.update();floor.useAlphaFromDiffuseTexture=true
 floor.transparencyMode=B.Material.MATERIAL_ALPHATEST
 const abyss=B.MeshBuilder.CreateGround('below',{width:180,height:180},scene)
 abyss.position.y=-32;abyss.parent=staticRoot;abyss.material=solid('#091425')
 const drum=B.MeshBuilder.CreateCylinder('lift',{diameter:26.4,height:8,tessellation:96},scene)
 drum.position.y=-4.03;drum.material=solid('#0d1a2a');drum.parent=staticRoot
 for(let i=0;i<80;i++){
  const t=i*TAU/80
  const rail=(r,y,w,h,d,c)=>block(c,Math.sin(t)*r,y,Math.cos(t)*r,w,h,d,t)
  rail(12.94,.07,.96,.18,.6,'#253852')
  rail(12.94,.18,.82,.06,.48,'#111e2c')
  rail(12.94,.215,.78,.02,.092,i%5?'#5bb6e6':'#ff7932')
  rail(11.57,.017,.78,.021,.044,'#4b92b1')
  if(i%5===0){
   rail(13.58,-1.25,1.17,3.4,1.48,'#162336')
   rail(13.55,.48,.97,.12,1.33,'#344b61')
   rail(13.56,.6,.72,.16,.81,'#0c1522')
   rail(13.56,.72,.55,.085,.22,'#ff7232')
   rail(14.45,-1,.13,2.76,.17,'#ff561e')
  }
  if(i%10===0){
   rail(14.6,-1.5,1.39,1.18,4,'#22384f')
   rail(15.4,-.85,.45,.25,3.2,'#101923')
  }
 }
 for(const a of batches.values()){
  const merged=B.Mesh.MergeMeshes(a,true,true)
  merged.parent=staticRoot;merged.isPickable=false
 }
 const hemi=new B.HemisphericLight('dawn',new V(0,1,0),scene)
 hemi.intensity=.91
 const sun=new B.DirectionalLight('glare',new V(.36,-.84,-.7),scene)
 sun.intensity=.32;sun.diffuse=new B.Color3(.56,.68,.97)
 const warm=new B.PointLight('core',new V(0,2,0),scene)
 warm.diffuse=new B.Color3(1,.42,.08);warm.specular=warm.diffuse;warm.range=7;warm.intensity=1.72
 return {solid,show(live){staticRoot.setEnabled(live);backdrop.setEnabled(!live)},warm}
}
