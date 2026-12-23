import {colors,factory} from './armor.js'
import {makeStage,mapped} from './stage.js'
const B=window.BABYLON,V=B.Vector3,TAU=Math.PI*2
export function createWorld(canvas,fx){
 const engine=new B.Engine(canvas,true,{stencil:true,preserveDrawingBuffer:true})
 const scene=new B.Scene(engine)
 scene.clearColor=new B.Color4(.025,.046,.096,1)
 scene.skipPointerMovePicking=true
 const camera=new B.FreeCamera('observer',new V(0,1.42,-2),scene)
 camera.minZ=.08;camera.maxZ=165;camera.fov=.73
 const stage=makeStage(scene),armor=factory(scene)
 const hero=armor.make(0,0,true)
 const refrain=[armor.make(1,2,true),armor.make(1,1,true)]
 const c=fx.getContext('2d')
 let w,h,view
 function resize(){
  w=fx.width=innerWidth;h=fx.height=innerHeight
  engine.setHardwareScalingLevel(Math.max(1,w/2000));engine.resize()
  view=new B.Viewport(0,0,w,h)
 }
 addEventListener('resize',resize);resize()
 const I=B.Matrix.Identity()
 const project=(x,y,z)=>V.Project(new V(x,y,z),I,scene.getTransformMatrix(),view)
 const shadow=mapped(scene,'occlusion',128,128,g=>{
   const grad=g.createRadialGradient(64,64,0,64,64,64)
   grad.addColorStop(0,'rgba(0,0,0,.92)');grad.addColorStop(.54,'rgba(1,5,12,.58)');grad.addColorStop(1,'rgba(0,0,0,0)')
   g.fillStyle=grad;g.fillRect(0,0,128,128)
 })
 shadow.opacityTexture=shadow.emissiveTexture;shadow.opacityTexture.hasAlpha=true
 const light='#ffbc42'
 function ring(d,th,color){
  const o=B.MeshBuilder.CreateTorus('boundary',{diameter:d,thickness:th,tessellation:64},scene)
  o.material=stage.solid(color);return o
 }
 const circle=ring(3.48,.038,'#f3b977')
 circle.position.y=.047
 const prism=B.MeshBuilder.CreatePolyhedron('chronon',{type:1,size:.43},scene)
 prism.material=stage.solid('#fff1a4');prism.scaling.y=1.42
 const orbit=ring(1.23,.043,'#ff8d17')
 const orbit2=ring(1.48,.025,'#fffdd8')
 const people=[],traces=[],minePast=[],seen=new Set()
 const events=[],sparks=[]
 let state,live=false,oldPhase='',now=0,shake=0,focus=0
 function mode(play){
  live=play;stage.show(play);hero.root.setEnabled(!play)
  for(const o of refrain)o.root.setEnabled(!play)
  for(const o of [prism,circle,orbit,orbit2])o.setEnabled(play)
  if(!play){
   for(const o of people){o.root.setEnabled(false);o.shade.setEnabled(false);o.base.setEnabled(false);o.mark.setEnabled(false)}
   for(const o of [...traces,...minePast])o.root.setEnabled(false)
  }
 }
 mode(false)
 function pool(s){
  while(people.length<s.players.length){
   const id=people.length,a=armor.make(id)
   a.shade=B.MeshBuilder.CreateGround('footprint',{width:2.42,height:1.78},scene);a.shade.material=shadow
   a.base=ring(3.22,.068,colors[id]);a.mark=ring(1.23,.066,colors[id])
   people.push(a)
  }
  const own=s.echoes.filter(p=>p.id===s.me).length
  while(traces.length<s.echoes.length-own)traces.push(armor.make(0,1))
  while(minePast.length<own)minePast.push(armor.make(0,3))
 }
 function particles(x,y,z,col,n,force=1){
  for(let i=0;i<n;i++){
   if(sparks.length>360)return
   const a=Math.random()*TAU,r=(.4+Math.random()*3.2)*force
   sparks.push({x,y,z,dx:Math.sin(a)*r,dz:Math.cos(a)*r,dy:r*.8+.8,col,start:now,life:.22+Math.random()*.27})
  }
 }
 function load(s){
  state=s
  const play=['count','run','break'].includes(s?.phase)
  if(play!==live)mode(play)
  if(play){
   pool(s)
   if(s.phase!==oldPhase&&s.phase!=='run'){
    events.length=sparks.length=0;seen.clear()
   }
   for(const e of s.events){
    if(seen.has(e.n))continue
    seen.add(e.n);events.push({...e,start:now})
    const col=e.past&&e.id===s.me?'#ff8333':e.past?'#66dafa':colors[e.id]
    if(e.kind==='hit'){
     particles(e.x,.78,e.z,col,17,1.74)
     if(e.victim===s.me)shake=.22
    }
    if(e.kind==='bank'){particles(e.x,.33,e.z,light,58,2.7);shake=.15}
    if(e.kind==='take')particles(e.x,.5,e.z,light,14)
    if(e.kind==='dash')particles(e.x,.14,e.z,col,13)
   }
  }
  oldPhase=s?.phase
 }
 function glow(x,y,r,col,alpha=1){
  if(r<1)return
  const a=c.createRadialGradient(x,y,0,x,y,r)
  a.addColorStop(0,col);a.addColorStop(.3,col+'70');a.addColorStop(1,col+'00')
  c.globalAlpha=alpha;c.fillStyle=a;c.fillRect(x-r,y-r,r*2,r*2);c.globalAlpha=1
 }
 function ellipse(p,r,ratio,col,width=1,alpha=1,from=0,to=TAU){
  c.globalAlpha=alpha;c.strokeStyle=col;c.lineWidth=width;c.beginPath()
  c.ellipse(p.x,p.y,Math.max(0,r),Math.max(0,r*ratio),0,from,to);c.stroke();c.globalAlpha=1
 }
 function line(x,y,X,Y,col,width=1){
  c.beginPath();c.moveTo(x,y);c.lineTo(X,Y);c.strokeStyle=col;c.lineWidth=width;c.stroke()
 }
 function drawPerson(a,p,dt,past){
  const r=a.root
  const active=r.isEnabled();r.setEnabled(true)
  const v=r.position
  const diff=Math.hypot(p.x-v.x,p.z-v.z)
  const fade=diff>2.4||!active||state.phase==='count'?1:Math.min(1,dt*23)
  v.x+=(p.x-v.x)*fade;v.z+=(p.z-v.z)*fade
  const angle=p.a-r.rotation.y
  r.rotation.y+=Math.atan2(Math.sin(angle),Math.cos(angle))*Math.min(1,dt*18)
  a.animate(dt,now,p.v,p.d,p.h,p.fire||events.some(e=>e.kind==='pulse'&&e.id===p.id&&e.past===(p.past||0)&&now-e.start<.075))
  if(!past){
   a.mark.setEnabled(true);a.shade.setEnabled(true);a.base.setEnabled(true)
   a.base.position.set(p.base.x,.066,p.base.z)
   a.mark.position.set(v.x,.069,v.z);a.shade.position.set(v.x+.03,.034,v.z-.075)
  }
 }
 function arena(s,dt){
  shake*=Math.exp(-11*dt)
  const j=()=>shake*(Math.random()*2-1)
  const zoom=Math.max(1,1.52*w**-1*h)
  const near=s.phase==='count'?Math.min(1,s.left/3):0
  focus+=(near-focus)*Math.min(1,dt*4)
  camera.position.set(j(),25.1-2*focus+j(),-23.3-1.7*focus+j());camera.fov=Math.min(1.52,.606*zoom)
  camera.setTarget(new V(0,.46,-2.12))
  people.forEach((a,i)=>{
   const p=s.players[i]
   if(p)drawPerson(a,p,dt,false)
   else for(const obj of [a.root,a.shade,a.mark,a.base])obj.setEnabled(false)
  })
  let other=0,own=0
  for(const p of s.echoes)drawPerson(p.id===s.me?minePast[own++]:traces[other++],p,dt,true)
  for(;own<minePast.length;own++)minePast[own].root.setEnabled(false)
  for(;other<traces.length;other++)traces[other].root.setEnabled(false)
  const owner=people[s.core.owner]?.root.position
  const x=owner?owner.x:s.core.x,z=owner?owner.z:s.core.z
  const y=(owner?2.42:1.02)+Math.sin(now*4)*.086
  for(const a of [prism,orbit,orbit2]){
   a.setEnabled(s.core.cool<=0);a.position.set(x,y,z)
  }
  prism.rotation.set(.12,now*2.1,.18)
  orbit.rotation.set(1.1,now*2.6,.32);orbit2.rotation.set(.85,-now*1.8,.96)
  stage.warm.position.set(x,1.54,z);stage.warm.intensity=s.core.cool?0:2.15
 }
 function arenaFx(s,dt){
  const center=project(0,0,0),unit=project(1,0,0).x-center.x
  c.globalCompositeOperation='lighter'
  for(let i=0;i<16;i++){
   const a=i*TAU/16,pt=project(Math.sin(a)*12.93,.2,Math.cos(a)*12.93)
   glow(pt.x,pt.y,unit*.89,i%2?'#ff5f17':'#008cf7',.52)
  }
  const mine=s.players[s.me],holding=s.core.owner===s.me
  for(const p of s.players){
   const base=project(p.base.x,.06,p.base.z),col=colors[p.id],r=project(p.base.x+1.6,.06,p.base.z).x-base.x
   const self=p.id===s.me
   glow(base.x,base.y,r*1.4,col,self?.51:.21)
   if(self){
    ellipse(base,r+5,.74,col,2,.82,now,now+4.73)
    c.textAlign='center';c.fillStyle='#ffe5c9';c.font='bold '+Math.max(11,unit*.35)+'px monospace'
    if(Math.hypot(mine.x-mine.base.x,mine.z-mine.base.z)>1.3)c.fillText('HOME',base.x,base.y+4)
   }
  }
  if(holding){
   const from=project(mine.x,0,mine.z),to=project(mine.base.x,0,mine.base.z)
   c.setLineDash([6,10]);c.lineDashOffset=-now*49;line(from.x,from.y,to.x,to.y,'#ffbb41',2);c.setLineDash([])
  }
  for(const a of s.hazards){
   const pt=project(a.x,.04,a.z)
   const r=project(a.x+3.15,0,a.z).x-pt.x
   const col=a.id===s.me?'#ff742b':'#8e84ff'
   c.setLineDash([5,6]);ellipse(pt,r,.74,col,1.3,.52);c.setLineDash([])
   ellipse(pt,r*a.in/.6,.74,col,1.3,.85)
   glow(pt.x,pt.y,unit*.81,col,.82)
  }
  if(!s.core.cool){
   const p=project(prism.position.x,prism.position.y,prism.position.z)
   glow(p.x,p.y,unit*1.8,'#ff8518',.92)
   glow(p.x,p.y,unit*.72,'#ffe18a')
   line(p.x-unit*1.6,p.y,p.x+unit*1.6,p.y,'#ffd88485',1)
   if(s.core.owner<0)ellipse(p,unit*(.95+.1*Math.sin(now*6)),1,'#ffe194',1.2,.65)
  }
  for(let i=events.length-1;i>=0;i--){
   const e=events[i],age=now-e.start
   if(age>1.25){events.splice(i,1);continue}
   const pt=project(e.x,.3,e.z),col=e.past&&e.id===s.me?'#ff8333':e.past?'#7594ff':colors[e.id]
   const dt=age/.41
   if(dt<1&&e.kind==='pulse'){
    const r=(1-(1-dt)**3)*3.15*(project(e.x+1,.3,e.z).x-pt.x)
    ellipse(pt,r,.74,col,4,1-dt);ellipse(pt,r*.91,.74,'#a7deff',1.35,.8-dt*.8)
    ellipse(pt,r*.92,.74,col,unit*.51,(1-dt)*.18)
   }
   if(e.kind==='hit'&&dt<.77)glow(pt.x,pt.y,unit*1.25,col,1-dt)
  }
  for(let i=sparks.length-1;i>=0;i--){
   const p=sparks[i],t=now-p.start
   if(t>p.life){sparks.splice(i,1);continue}
   const x=p.x+t*p.dx,z=p.z+t*p.dz,y=p.y+t*p.dy-6*t*t
   const a=project(x,y,z),b=project(x+.03*p.dx,y+.03*p.dy,z+.03*p.dz)
   line(a.x,a.y,b.x,b.y,p.col,1.35)
  }
  c.globalCompositeOperation='source-over'
  if(s.phase==='break'){
   c.fillStyle='#379eff1a';c.fillRect(0,0,w,h)
   c.fillStyle='#8bfaff21'
   for(let i=(now*130)%6;i<h;i+=6)c.fillRect(0,i,w,1)
   return
  }
  const tags=s.players.map(p=>{
   const a=people[p.id].root.position
   const point=project(a.x,s.core.owner===p.id?3.07:2.09,a.z)
   return {p,x:point.x,y:point.y}
  }).sort((a,b)=>b.y-a.y)
  const textSize=Math.round(Math.max(11,Math.min(17,h*.016)))
  c.font='bold '+textSize+'px "Microsoft YaHei", sans-serif';c.textAlign='center'
  tags.sort((a,b)=>Number(b.p.id===s.me)-Number(a.p.id===s.me))
  const drawn=[]
  for(let {p,x,y} of tags){
   const me=p.id===s.me,col=colors[p.id],txt=me?'▼ 你':p.name
   const len=c.measureText(txt).width+14
   const above=y
   while(drawn.some(o=>Math.abs(x-o.x)<(len+o.len)/2&&Math.abs(y-o.y)<textSize+6))y-=textSize+7
   if(above-y>textSize+7)line(x,y+5,x,above,col+'85')
   drawn.push({x,y,len})
   c.fillStyle=me?'#fff4cc':'#050d1dda';c.fillRect(x-len/2,y-textSize-4,len,textSize+7)
   c.fillStyle=col;c.fillRect(x-len/2,y+3,len,2)
   c.fillStyle=me?'#111c31':'#f4faff';c.fillText(txt,x,y-2)
   const a=people[p.id].root.position,pt=project(a.x,.56,a.z)
   if(p.guard||p.d)ellipse(pt,unit*.82,.82,p.d?'#f8ffff':col,1.5,.6)
   if(me&&p.cd===0)ellipse(project(a.x,.06,a.z),unit*3.15,.74,'#e2fcff',1,.24)
  }
  for(const e of events)if(e.kind==='bank'||e.kind==='hit'&&e.victim===s.me&&e.id===s.me){
   const pt=project(e.x,1.5,e.z)
   c.fillStyle=e.kind==='bank'?'#ffdc77':'#ff9871';c.shadowBlur=7;c.shadowColor='#03101f'
   c.font='900 22px sans-serif';c.fillText(e.kind==='bank'?'+10':'被自己击中',pt.x,pt.y-(now-e.start)*52);c.shadowBlur=0
  }
 }
 function lobby(dt){
  const ratio=w/h
  camera.fov=ratio<1.28?.94:.73
  camera.position.set(.026*Math.sin(now*.31),1.425,-1.96);camera.setTarget(new V(0,1.425,0))
  const x=Math.min(.61,.327*ratio)
  hero.root.position.set(x,0,0);hero.root.rotation.y=-2.62+.066*Math.sin(now*.45)
  hero.animate(dt,now,0,false,false,false)
  refrain.forEach((o,i)=>{
   o.root.position.set(x-.41-i*.34,0,.24+i*.13);o.root.rotation.y=-2.74-i*.17
   o.animate(dt,now+i,0,false,false,false)
  })
 }
 const rain=Array.from({length:245},()=>[Math.random(),Math.random(),Math.random()])
 engine.runRenderLoop(()=>{
  const dt=Math.min(.066,engine.getDeltaTime()/1000)
  now+=dt
  if(live)arena(state,dt);else lobby(dt)
  armor.update(now,camera)
  scene.render();c.clearRect(0,0,w,h)
  if(live)arenaFx(state,dt)
  else{
   c.globalCompositeOperation='lighter'
   const p=project(hero.root.position.x-.12,1.775,-.15)
   glow(p.x,p.y,w*.054,'#ff5c18',.57)
   line(p.x-w*.16,p.y,p.x+w*.115,p.y,'#ff77285a',1.2)
   c.globalCompositeOperation='source-over'
  }
  for(const [a,b,k] of rain){
   const x=((a+now*.054*(k+.34))%1)*w,y=((b+now*.42*(k+.34))%1)*h
   line(x,y,x+k*3,y+k*15,live?'#a5e7ff1a':'#dbedff33',k*.9+.18)
  }
 })
 return load
}
