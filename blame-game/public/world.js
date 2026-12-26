import {reach} from './vision.js'
const B=window.BABYLON,V=B.Vector3
export const colors=['#ff733d','#12c8b1','#9674ff','#ffbf29','#fa598c','#479fff','#a3cf47','#d07849']
const navy='#233348',iron='#486482',white='#fff4d9',gold='#ffb32b',orange='#f46630',aqua='#12bba7',purple='#8764eb'
const rubber='#152339'
export function warehouse(canvas){
 const engine=new B.Engine(canvas,true,{preserveDrawingBuffer:true,stencil:true},true)
 const scene=new B.Scene(engine)
 scene.clearColor=new B.Color4(.13,.21,.31,1)
 const camera=new B.FreeCamera('shift',new V(0,20,-22),scene)
 camera.mode=B.Camera.ORTHOGRAPHIC_CAMERA
 const sky=new B.HemisphericLight('sky',new V(0,1,0),scene)
 sky.intensity=.74;sky.groundColor=new B.Color3(.59,.6,.75)
 const light=new B.DirectionalLight('sun',new V(-.4,-1,.55),scene)
 light.intensity=.46;light.position=new V(10,25,-12)
 const mats=new Map()
 function paint(c){
  if(mats.has(c))return mats.get(c)
  const m=new B.StandardMaterial(c,scene);m.diffuseColor=B.Color3.FromHexString(c);m.specularColor=new B.Color3(.06,.06,.06)
  mats.set(c,m);return m
 }
 function root(x=0,y=0,z=0,parent=null){
  const a=new B.TransformNode('group',scene);a.position.set(x,y,z);a.parent=parent;return a
 }
 const stage=root(),decor=[]
 function part(p,c,x,y,z,w,h,d,round=false){
  const a=round?B.MeshBuilder.CreateCylinder('roll',{diameter:w,height:h,tessellation:16},scene):
   B.MeshBuilder.CreateBox('panel',{width:w,height:h,depth:d},scene)
  a.parent=p;a.position.set(x,y,z);a.material=paint(c);a.isPickable=false
  if(p===stage)decor.push(a)
  return a
 }
 function sign(p,text,c,bg,x,y,z,w,h,flat=false){
  const mesh=B.MeshBuilder.CreatePlane('sign',{width:w,height:h},scene)
  mesh.position.set(x,y,z);mesh.parent=p;if(flat)mesh.rotation.x=Math.PI/2
  const k=text+c+bg
  if(!mats.has(k)){
   const tex=new B.DynamicTexture(k,{width:512,height:Math.round(512*h/w)},scene,true)
   const ctx=tex.getContext();ctx.fillStyle=bg;ctx.fillRect(0,0,512,tex.getSize().height)
   ctx.fillStyle=c;ctx.textAlign='center';ctx.textBaseline='middle'
   ctx.font='1000 '+Math.floor(tex.getSize().height*.77)+'px Arial, Microsoft YaHei'
   ctx.fillText(text,256,tex.getSize().height*.54,490);tex.update()
   const m=new B.StandardMaterial(k,scene);m.emissiveTexture=tex;m.disableLighting=true;mats.set(k,m)
  }
  mesh.material=mats.get(k)
 }
 function shade(p,x,z,w,d){
  const a=part(p,'#182842',x,.033,z,w,.012,d,true);a.scaling.z=d/w;a.material.alpha=.29
 }
 const block=(...args)=>part(stage,...args)
 block('#263950',0,-.95,0,90,.25,80)
 block(navy,0,-.44,0,25,.85,15)
 block('#879aae',0,-.1,0,24,.2,14)
 for(let i=-11;i<=11;i+=2)for(let j=-6;j<=6;j+=2)
  block((i+j)%4===1?'#a5b6c2':'#9daeba',i,.003,j,1.98,.01,1.98)
 for(const z of [-6.65,6.65])for(let i=-11;i<12;i++)block(white,i,.019,z,.68,.02,.09)
 for(const x of [-7.45,8.6])for(const dx of [0,.17])block(gold,x+dx,.022,0,.09,.02,13.25)
 block('#425874',0,1.43,7.35,24.6,3,.62)
 for(let i=-11;i<=11;i++){
  block('#71899c',i,1.61,7,.94,2.55,.1)
  block('#accfdb',i,2.22,6.91,.87,.79,.12)
  block(navy,i,1.77,6.87,1,.09,.09)
 }
 for(let i=-12;i<=12;i+=4){
  block(navy,i,1.64,6.9,.22,3.45,.45)
  block(gold,i,.5,6.78,.25,1,.42)
  block(white,i,3.1,6.8,1.5,.1,.4)
 }
 block(navy,0,3,7.1,24.8,.21,.83)
 sign(stage,'07   /   DISPATCH',navy,gold,0,2.02,6.69,5.4,1.09)
 for(const x of [-12.2,12.2]){
  block(navy,x,.26,0,.4,.68,14.7)
  for(let z=-6;z<7;z+=2)block(gold,x,.61,z,.41,.08,.85)
 }
 for(let i=0;i<44;i++)block(i%2?gold:navy,i*.55-11.85,-.29,-7.5,.56,.34,.045)
 block(iron,-9.72,.016,0,4.15,.015,12.7)
 for(let i=-6;i<=6;i+=2)block('#8398ac',-9.72,.026,i,3.9,.012,.05)
 sign(stage,'INBOUND',white,navy,-9.7,1.2,6.65,3.6,.78)
 for(const side of [1,-1]){
  const z=3.1*side,c=side>0?aqua:purple,letter=side>0?'A':'B'
  block(c,10.5,.033,z,3,.04,3.55)
  for(const d of [-1,1]){
   block(white,10.5,.071,z+d*1.69,2.9,.02,.075)
   block(navy,11.86,.66,z+d*1.8,.38,1.35,.39)
   block(c,11.86,1.38,z+d*1.8,.41,.15,.4)
  }
  sign(stage,letter,'#ffffff',c,10.43,.08,z,2.32,2.58,true)
  block(navy,13.8,.31,z,3.2,.8,3.6)
  block(c,14.1,1,z,2.6,1,3.43)
  block('#d5e2e4',14.1,1.53,z,2.65,.1,3.48)
  for(let j=0;j<3;j++)for(const dir of [-1,1])
   block(white,8.4+j*.37,.05,z+dir*.22,.12,.035,.58).rotation.y=-dir*.62
 }
 for(const x of [-3,4])for(const z of [4.4,-4.4]){
  shade(stage,x,z,4,1.85)
  for(const dx of [-1.48,1.48])for(const dz of [-.52,.52]){
   block('#2a465d',x+dx,1.07,z+dz,.13,2.14,.13)
   block(gold,x+dx,.24,z+dz,.2,.46,.2)
  }
  for(const y of [.22,1.15]){
   block(orange,x,y,z,3.2,.18,1.2)
   for(let i=-1;i<=1;i++){
    const h=i===1?.56:.74
    block(i?'#d18d52':'#e5b675',x+i*.89,y+h/2+.09,z,.79,h,.88)
    block('#f6d59a',x+i*.89,y+h+.1,z,.15,.03,.9)
    block(white,x+i*.89+.15,y+.4,z-.451,.3,.21,.03)
   }
  }
 }
 block(iron,0,.1,0,15,.2,1.72)
 for(let i=-18;i<=18;i++){
  const a=block(i%2?'#778b99':'#95a8b6',i*.4,.21,0,.31,1.57,.31,true);a.rotation.x=1.571
 }
 for(const z of [-.91,.91])block(gold,0,.22,z,15,.36,.14)
 const arrows=[]
 for(let i=-2;i<=2;i++){
  const a=root(i*3,.4,0)
  for(const s of [-1,1])part(a,white,0,0,s*.23,.17,.06,.62).rotation.y=-s*.65
  arrows.push(a)
 }
 // Batch stationary warehouse geometry by paint to keep the scene cheap on integrated GPUs.
 for(const m of mats.values()){
  const group=decor.filter(a=>a.material===m)
  if(group.length>1)B.Mesh.MergeMeshes(group,true,true)
 }
 function worker(c){
  const a=root(),body=root(0,0,0,a),legs=[]
  shade(a,0,0,1.1,.85)
  const add=(...v)=>part(body,...v)
  for(const s of [-1,1]){
   const leg=root(s*.17,.35,0,body);legs.push(leg)
   part(leg,navy,0,-.12,0,.24,.33,.29);part(leg,rubber,0,-.27,.055,.28,.15,.38)
   add(c,s*.38,.65,0,.19,.36,.28);add(white,s*.38,.49,.04,.2,.2,.25)
  }
  add(c,0,.62,0,.62,.57,.45);add(white,0,.56,0,.635,.083,.47)
  for(const s of [-1,1])add(white,s*.19,.747,.23,.067,.3,.03)
  add('#ffcc99',0,1.09,0,.69,.54,.59)
  add(navy,0,1.1,-.25,.72,.47,.19)
  for(const s of [-1,1])add(rubber,s*.145,1.1,.302,.069,.114,.036)
  add(c,0,1.43,0,.88,.32,.9,true);add(c,0,1.32,.09,1,.08,1,true)
  add(c,0,1.58,0,.16,.12,.74);add(white,0,1.47,.44,.27,.14,.04)
  return {a,body,legs}
 }
 function forklift(){
  const a=root();shade(a,0,0,2.3,2)
  const add=(...v)=>part(a,...v)
  add(gold,0,.46,-.12,1.4,.62,1.75);add(navy,0,.69,-.17,1.32,.15,1.5)
  add(gold,0,1,-.82,1.37,.54,.4)
  for(const s of [-1,1]){
   for(const z of [-.63,.54]){
    add(rubber,s*.69,.31,z,.62,.25,.62,true).rotation.z=1.57
    add(iron,s*.82,.31,z,.31,.04,.31,true).rotation.z=1.57
   }
   add(navy,s*.53,1,.79,.12,1.9,.15)
   add(iron,s*.47,.18,1.25,.16,.12,1.16)
   add(navy,s*.57,1.27,-.63,.09,1.42,.09)
   add(white,s*.48,.52,.79,.21,.19,.05)
  }
  add(navy,0,1.81,.79,1.12,.12,.14)
  add(gold,0,1.95,-.55,1.43,.14,.49);add(orange,.45,2.14,-.55,.22,.27,.22,true)
  return a
 }
 function parcel(type,dock){
  const a=root(),c=['#d69353','#91c7dc','#db5526','#ecdbbe','#58647e'][type],col=dock==='A'?aqua:dock==='B'?purple:iron
  const round=type===2
  a.route=dock
  shade(a,0,0,1.28,1.18);part(a,c,0,.44,0,.91,.85,.91,round)
  for(const y of [.16,.74])part(a,round?navy:col,0,y,0,.94,.093,.94,round)
  if(!round)part(a,'#ffe1aa',0,.867,0,.17,.018,.92)
  sign(a,dock,'#ffffff',col,0,.89,0,.69,.69,true)
  sign(a,['BOX','!!','OIL','VIP','KG'][type],navy,white,0,.46,-.465,.57,.26)
  return a
 }
 const people=[],cars=[forklift(),forklift()],boxes=new Map(),slick=[]
 const you=B.MeshBuilder.CreateTorus('you',{diameter:1.46,thickness:.085,tessellation:40},scene)
 you.material=paint('#ffef55');you.material.emissiveColor=new B.Color3(.65,.5,.03)
 const demo={players:[{x:-.2,z:-2.36,dx:-.6,dz:-1},{x:2.1,z:-1.45,dx:-.7,dz:-1},{x:4,z:1.6,dx:-1,dz:-1}],
 cars:[{x:-3.1,z:-1.55,user:-1},{x:5.7,z:2,user:-1}],boxes:[[-1.97,-3.4],[.78,-2.8],[1.55,-3.14],[2.5,0],[3.6,0],[-.3,0],[-4.8,1.8],[-5.7,1.7]].map(([x,z],i)=>({id:-i-1,x,z,owner:-1,type:i%5,dock:i%2?'A':'B'}))}
 let state=null,labels
 const smooth=(node,x,y,z,fast=false)=>{
  const v=node.position,rate=fast||Math.abs(x-v.x)+Math.abs(z-v.z)>3?1:Math.min(1,engine.getDeltaTime()*.021)
  v.set(v.x+(x-v.x)*rate,y,v.z+(z-v.z)*rate)
 }
 const beam=document.getElementById('beam'),ctx=beam.getContext('2d')
 const eye=root()
 function drawLight(p,pt,unit){
  if(beam.width!==canvas.clientWidth||beam.height!==canvas.clientHeight){
   beam.width=canvas.clientWidth;beam.height=canvas.clientHeight
  }
  ctx.clearRect(0,0,beam.width,beam.height)
  ctx.fillStyle='rgba(10,23,47,.64)';ctx.fillRect(0,0,beam.width,beam.height)
  ctx.save();ctx.globalCompositeOperation='destination-out'
  ctx.fillStyle='#000';ctx.shadowColor='#000';ctx.shadowBlur=unit*.24
  ctx.beginPath()
  for(let i=0;i<=160;i++){
   const angle=i*Math.PI/80,x=Math.cos(angle),z=Math.sin(angle)
   const r=reach(p,x,z)*unit
   ctx.lineTo(pt.x+x*r,pt.y-z*r*.842)
  }
  ctx.closePath();ctx.fill();ctx.restore()
 }
 function render(){
  const live=state?.phase==='work',s=live?state:demo
  const t=performance.now()/1000,aspect=canvas.clientWidth/canvas.clientHeight
  const w=live?Math.max(8.65,5.55*aspect):Math.max(6,4.1*aspect)
  camera.orthoLeft=-w;camera.orthoRight=w;camera.orthoTop=w/aspect;camera.orthoBottom=-w/aspect
  const me=live?s.players[s.mine.id]:null
  if(live)smooth(eye,Math.min(6.3,Math.max(-6.3,me.x)),.65,Math.min(3.55,Math.max(-3.55,me.z)))
  const aim=live?eye.position:new V(-3.15,.93,-1.23)
  camera.position=aim.add(live?new V(0,25,-16):new V(-9+Math.sin(t*.24),9.5,-17))
  camera.setTarget(aim)
  you.setEnabled(live)
  while(people.length<s.players.length)people.push(worker(colors[people.length]))
  people.forEach(({a,body,legs},i)=>{
   const p=s.players[i],seen=p?.x!==undefined
   const justAppeared=!a.isEnabled()
   a.setEnabled(seen)
   if(labels?.[i])labels[i].hidden=!seen
   if(!seen)return
   const walking=Math.abs(a.position.x-p.x)+Math.abs(a.position.z-p.z)>.05
   smooth(a,p.x,0,p.z,!live||justAppeared)
   body.rotation.y=Math.atan2(p.dx,p.dz);body.rotation.z=p.stun>0?1.22:0
   body.position.y=(p.car>=0?.69:0)+(p.h||0)+.026*Math.sin(5*t+i)
   legs.forEach((l,k)=>l.rotation.x=walking&&p.car<0?Math.sin(t*14+k*Math.PI)*.62:0)
   if(live&&i===s.mine.id)you.position.set(a.position.x,.43,a.position.z)
  })
  cars.forEach((a,i)=>{
   const c=s.cars[i];a.setEnabled(!!c);if(!c)return
   const p=s.players[c.user]
   smooth(a,c.x,0,c.z,!live)
   a.rotation.y=p?Math.atan2(p.dx,p.dz):i?-.86:2.38
  })
  while(slick.length<(s.spills||[]).length)slick.push(part(null,'#35304a',0,0,0,2.7,.06,2.7,true))
  slick.forEach((a,i)=>{const o=s.spills?.[i];a.setEnabled(!!o);if(o)a.position.set(o.x,.07,o.z)})
  for(const [id,a] of boxes)if(!s.boxes.some(b=>b.id===id)){a.dispose();boxes.delete(id)}
  for(const b of s.boxes){
   if(boxes.get(b.id)?.route!==b.dock){
    boxes.get(b.id)?.dispose()
    boxes.set(b.id,parcel(b.type,b.dock))
    boxes.get(b.id).position.set(b.x,0,b.z)
   }
   const a=boxes.get(b.id),p=s.players[b.owner],belt=Math.abs(b.z)<.98&&Math.abs(b.x)<7.55
   if(p){
    const v=people[b.owner].a.position
    a.position.set(v.x+p.dx*.77,.84+p.h+(p.car>=0?.6:0),v.z+p.dz*.77)
   }else smooth(a,b.x,(b.h||0)+(belt?.41:.05),b.z,!live)
  }
  const dir=live&&state.policy[0]==='逆向检修'?-1:1
  arrows.forEach((a,i)=>{a.position.x=((i*3+t*2.4)%15-7.5)*dir;a.rotation.y=dir<0?Math.PI:0})
  scene.render()
  if(live&&labels){
   const vp=new B.Viewport(0,0,canvas.clientWidth,canvas.clientHeight)
   const center=V.Project(people[me.id].a.position,B.Matrix.Identity(),scene.getTransformMatrix(),vp)
   drawLight(me,center,canvas.clientWidth/(2*w))
   const placed=[]
   const tags=people.slice(0,s.players.length).map(({a,body},i)=>{
    const pt=V.Project(a.position.add(new V(0,body.position.y+1.83,0)),B.Matrix.Identity(),scene.getTransformMatrix(),vp)
    return {i,x:pt.x,y:pt.y}
   }).filter(({i})=>s.players[i].x!==undefined).sort((a,b)=>b.y-a.y)
   tags.forEach(({i,x,y})=>{
    const label=labels[i];if(!label)return
    const w=label.offsetWidth,h=label.offsetHeight
    x=Math.max(w/2+1,Math.min(canvas.clientWidth-w/2-1,x))
    for(const q of placed)if(Math.abs(q.x-x)<(q.w+w)/2+2&&Math.abs(q.y-y)<h+1)y=q.y-h-2
    placed.push({x,y,w})
    label.style.transform='translate('+x+'px,'+y+'px) translate(-50%,-100%)'
   })
  }
 }
 engine.runRenderLoop(render)
 window.addEventListener('resize',()=>engine.resize())
 return (next,tags)=>{state=next;labels=tags}
}
