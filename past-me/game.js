// The simulation runs at a fixed 40 Hz. Replays store poses and successful actions,
// not inputs: collisions in a new timeline must never alter an old one.
export const HZ=40, ROUND=20*HZ, ROUNDS=5, EDGE=11.25, HOME=9.65
const PULSE=3.15, LOCK=1.95, BOOST=2.45
const distance=(a,b)=>Math.hypot(a.x-b.x,a.z-b.z)
const unit=(x,z)=>{
  const d=Math.hypot(x,z)||1
  return [x/d,z/d]
}
const q=x=>Math.round(x*100)/100
const pos=a=>({x:q(a.x),z:q(a.z)})
const pose=p=>({...pos(p),id:p.id,a:q(p.a),v:q(p.speed),d:p.dash>0?1:0,h:p.stun>0?1:0,
  fire:p.fire,guard:p.guard>0?1:0})
const dir=a=>({x:Math.sin(a),z:Math.cos(a)})
function limit(p,r){
  const d=Math.hypot(p.x,p.z)
  if(d<=r)return
  p.x*=r/d;p.z*=r/d
  const speed=(p.x*p.vx+p.z*p.vz)/(r*r)
  if(speed>0){p.vx-=speed*p.x*1.65;p.vz-=speed*p.z*1.65}
}
export class Game{
  constructor(){
    this.players=[];this.phase='lobby';this.round=0;this.events=[];this.serial=0
    this.tracks=[];this.remaining=0;this.recap=[];this.t=0
  }
  add(name,bot=false){
    const id=this.players.length
    this.players.push({id,name,bot,score:0,banks:0,hits:0,own:0})
    return id
  }
  phaseFor(phase,frames){this.phase=phase;this.remaining=frames}
  start(){
    if(this.phase!=='lobby')return
    this.next()
  }
  next(){
    this.round++;this.t=0;this.record=[];this.coreTrack=[];this.events=[];this.echoes=[];this.hazards=[]
    this.core={x:0,z:0,owner:-1,vx:0,vz:0,cool:0}
    for(const p of this.players){
      const theta=Math.PI+p.id*Math.PI*2/this.players.length
      const {x,z}=dir(theta)
      Object.assign(p,{base:{x:x*HOME,z:z*HOME},x:x*HOME,z:z*HOME,vx:0,vz:0,a:theta-Math.PI,
        keys:{},timeout:0,fire:false,press:false,burst:false,cd:0,boost:0,dash:0,
        stun:0,guard:0,grab:0,speed:0,before:p.score,carry:0,
        bias:(Math.random()-.5)*1.5,think:0})
    }
    this.phaseFor('count',this.round===1?4*HZ:3*HZ)
  }
  control(p,m){
    if(this.phase!=='run'&&this.phase!=='count')return
    if(m.op==='keys'){
      const cap=n=>Math.max(-1,Math.min(1,Number(n)||0))
      p.keys={x:cap(m.x),z:cap(m.z)};p.timeout=20
    }
    if(this.phase!=='run')return
    if(m.op==='pulse')p.press=true
    if(m.op==='dash')p.burst=true
  }
  event(kind,at,id,extra={}){
    this.events.push({n:++this.serial,t:this.t,kind,...pos(at),id,...extra})
    if(this.events.length>28)this.events.shift()
  }
  bot(p){
    if(--p.think>0)return
    p.think=4+Math.floor(Math.random()*5);p.timeout=14
    const c=this.core,has=c.owner===p.id,owner=this.players[c.owner]
    const target=has?p.base:(owner||c)
    const d=distance(p,target)
    const lead=owner&&!has?Math.min(.36,d*.035):0
    let x=target.x-p.x+(target.vx||0)*lead,z=target.z-p.z+(target.vz||0)*lead
    const drift=p.bias*Math.min(1,d*.18)
    x+=drift*z*.31;z-=drift*x*.31
    const near=this.players.filter(o=>o!==p&&distance(o,p)<2.86)
    const danger=this.hazards.some(h=>h.in<.29&&distance(h,p)<2.9)
    if(near.length&&(has||near.includes(owner)||(!owner&&d<3.6))&&Math.random()<.6)p.press=true
    if((danger&&Math.random()<.48)||(d>4.2&&Math.random()<(has?.5:.105)))p.burst=true
    p.keys={x,z}
  }
  walk(p){
    p.fire=false
    for(const k of ['stun','guard','cd','boost','dash','grab'])if(p[k]>0)p[k]--
    if(--p.timeout<=0)p.keys={}
    if(p.bot)this.bot(p)
    const [dx,dz]=unit(p.keys.x||0,p.keys.z||0)
    if(!p.stun&&!p.dash){
      if(dx||dz)p.a=Math.atan2(dx,dz)
      if(p.burst&&!p.boost){
        p.dash=8;p.boost=BOOST*HZ;p.guard=Math.max(11,p.guard)
        this.event('dash',p,p.id)
      }else if(p.press&&!p.cd){
        p.fire=true;p.cd=LOCK*HZ
      }
      const speed=(p.bot?5.42:6.32)*(this.core.owner===p.id?.83:1)
      p.vx+=(dx*speed-p.vx)*.37;p.vz+=(dz*speed-p.vz)*.37
    }
    p.press=p.burst=false
    if(p.dash){p.vx=Math.sin(p.a)*17;p.vz=Math.cos(p.a)*17}
    if(p.stun){p.vx*=.91;p.vz*=.91}
    p.x+=p.vx/HZ;p.z+=p.vz/HZ;limit(p,EDGE)
    p.speed=Math.hypot(p.vx,p.vz)
  }
  waves(){
    const sources=[...this.players.filter(p=>p.fire),...this.echoes.filter(p=>p.fire)]
    // Simultaneous pulses can trade. Each victim is launched by the closest attack.
    for(const s of sources)this.event('pulse',s,s.id,{past:s.past||0})
    for(const p of this.players){
      if(p.guard)continue
      let source=null,best=PULSE
      for(const s of sources){
        const d=distance(s,p)
        if(s!==p&&d<best){source=s;best=d}
      }
      if(!source)continue
      const s=source
      const [dx,dz]=best>.01?unit(p.x-s.x,p.z-s.z):[Math.sin(s.a),Math.cos(s.a)]
      p.vx=dx*19;p.vz=dz*19;p.stun=12;p.guard=34
      const drop=this.core.owner===p.id
      if(drop){
        Object.assign(this.core,{owner:-1,x:p.x,z:p.z,vx:-dx*5,vz:-dz*5,cool:5})
        p.grab=26
      }
      const self=p.id===s.id
      if(self)p.own++
      else this.players[s.id].hits++
      this.event('hit',p,s.id,{past:s.past||0,victim:p.id,drop})
    }
  }
  pickup(){
    const c=this.core
    if(c.cool>0){c.cool--;return}
    if(c.owner<0){
      c.x+=c.vx/HZ;c.z+=c.vz/HZ;c.vx*=.95;c.vz*=.95;limit(c,EDGE-.5)
      const pick=this.players.filter(p=>!p.stun&&!p.grab&&distance(p,c)<1.12)
        .sort((a,b)=>distance(a,c)-distance(b,c))[0]
      if(!pick)return
      c.owner=pick.id;this.event('take',pick,pick.id)
    }
    const p=this.players[c.owner]
    c.x=p.x;c.z=p.z
    if(++p.carry===HZ){p.score++;p.carry=0}
    if(distance(p,p.base)<1.72){
      p.score+=10;p.banks++
      this.event('bank',p,p.id)
      Object.assign(c,{owner:-1,x:0,z:0,vx:0,vz:0,cool:32})
    }
  }
  ghosts(){
    this.echoes=[];this.hazards=[]
    for(const [i,track] of this.tracks.entries()){
      for(const pose of track[this.t])this.echoes.push({...pose,past:i+1})
      for(let j=this.t+1;j<=this.t+24&&j<ROUND;j++){
        for(const g of track[j])if(g.fire)this.hazards.push({x:g.x,z:g.z,id:g.id,in:(j-this.t)/HZ})
      }
    }
  }
  step(){
    this.ghosts()
    for(const p of this.players)this.walk(p)
    this.waves()
    this.pickup()
    this.record.push(this.players.map(pose))
    this.coreTrack.push({...pos(this.core),owner:this.core.owner,cool:this.core.cool})
    this.t++
  }
  tick(){
    if(this.phase==='lobby'||this.phase==='final')return
    if(this.phase==='run')this.step()
    if(--this.remaining>0)return
    if(this.phase==='count'){this.phaseFor('run',ROUND);return}
    if(this.phase==='break'){this.next();return}
    this.tracks.push(this.record)
    this.recap.push(this.players.map(p=>p.score-p.before))
    if(this.round===ROUNDS)this.phaseFor('final',0)
    else this.phaseFor('break',3*HZ)
  }
  view(){
    const lobby=this.phase==='lobby'
    const rewind=this.phase==='break'
    const frame=Math.floor((ROUND-1)*this.remaining/(3*HZ))
    const players=this.players.map(p=>({id:p.id,name:p.name,bot:p.bot,score:p.score,banks:p.banks,hits:p.hits,own:p.own,
      ...(!lobby?{...(rewind?this.record[frame][p.id]:pose(p)),base:pos(p.base),cd:q(p.cd/HZ),boost:q(p.boost/HZ)}:{})}))
    return {phase:this.phase,round:this.round,t:this.t,left:this.remaining/HZ,players,
      core:lobby?null:rewind?this.coreTrack[frame]:{...pos(this.core),owner:this.core.owner,cool:this.core.cool},
      echoes:this.phase==='run'?this.echoes:[],hazards:this.phase==='run'?this.hazards:[],events:this.phase!=='run'?[]:this.events.filter(e=>this.t-e.t<44),recap:this.recap}
  }
}
