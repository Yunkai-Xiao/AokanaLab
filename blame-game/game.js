import {racks,sees} from './public/vision.js'
const goods=['普货','玻璃','油桶','精密','重货']
const policies=[
 ['开仓大吉','达标额外奖励全员 250'],['安全生产月','事故赔偿翻倍'],['闪电发货','前半场运费翻倍'],
 ['逆向检修','履带反向运行'],['重工订单','重货增多，重货运费翻倍'],['贵宾专线','A 口运费翻倍'],
 ['南线加急','B 口运费翻倍'],['车队集训','叉车提速，驾车运费翻倍'],['精密专场','玻璃、精密件增多且运费翻倍'],['节约标兵','无事故达标再奖全员 300']
]
const roles=[
 ['装卸员','发货','sent',3],['北线专员','发往 A 口','A',2],['南线专员','发往 B 口','B',2],
 ['接货员','从进货区取货','fetch',3],['快递员','前半场交货','early',2],['理货员','拾取不同箱件','take',4],
 ['转运员','向右投不同箱件','throw',2],['搬运员','步行交货','foot',2]
]
const secrets=[
 ...goods.map((g,i)=>['发运'+g,'g'+i,i?1:2]),
 ['驾驶叉车交货','drive',1],['从履带接不同件','belt',2],['接力交付他人搬过的货','relay',1],
 ['后半场交货','late',2],['两条线各交一单','both',1],['发货且个人无事故','clean',3],
 ['直接投进正确货口','lob',1],['叉车取不同箱件','lift',2],['个人贡献运费','fare',450],
 ['不碰叉车交货','walker',3],['半场前取不同件','rush',3],['发运不同货种','types',3],
 ['向右投普货或重货','tough',1],['取不同玻璃或精密件','delicate',2],
 ['完成 A 口发货','A',3],['完成 B 口发货','B',3],['把不同货物放上左段履带','feed',2]
]
const dist=(a,b)=>Math.hypot(a.x-b.x,a.z-b.z)
const clamp=(v,a,b)=>Math.max(a,Math.min(v,b))
const pick=a=>a[Math.floor(Math.random()*a.length)]
function shuffle(list){
 const a=list.slice()
 for(let i=a.length-1;i>0;i--){const j=Math.floor(Math.random()*(i+1));[a[i],a[j]]=[a[j],a[i]]}
 return a
}
export const settings={quick:[1,100,50],standard:[5,155,75],test:[1,35,22]}
export class Game{
 constructor(mode='quick',spy=true){
  this.mode=mode;this.allowSpy=spy;this.phase='lobby';this.players=[];this.day=0
  this.days=settings[mode][0];this.left=0;this.seq=0;this.history=[];this.chats=[];this.boxes=[]
 }
 add(name,bot=false){const id=this.players.length;this.players.push({name,id,bot,money:0,vp:0,ready:false});return id}
 phaseFor(phase,time){
  this.phase=phase;this.left=this.duration=time
  for(const p of this.players){p.ready=false;p.keys={}}
 }
 start(){
  this.spy=this.allowSpy&&Math.random()<.65?pick(this.players).id:-1
  this.plan=shuffle(policies.slice(1));this.nextDay()
 }
 nextDay(){
  this.day++;this.policy=this.day===1?policies[0]:this.plan.pop();this.rule=policies.indexOf(this.policy)
  this.workTime=settings[this.mode][1];this.target=Math.ceil(this.players.length*this.workTime/19)
  this.tally=0;this.reportAt=12
  this.sent=this.loss=this.revenue=this.elapsed=this.refill=this.recordIn=this.spawnN=0
  this.cars=[{x:-5.6,z:2.7,user:-1},{x:5.5,z:-2.6,user:-1}]
  for(const k of ['spills','boxes','chats','accidents','board','tape'])this[k]=[]
  this.extend=false;this.summary=null
  const jobs=shuffle(roles),hidden=shuffle(secrets)
  for(const p of this.players){
   const [role,label,key,goal]=jobs.pop()
   let secret=hidden.pop();if(secret[1]===key)secret=hidden.pop()
   Object.assign(p,{role,job:[label,key,goal],secret,x:-1.9+(p.id%4)*1.48,z:p.id<4?1.8:-1.8,express:null,
    dx:-1,dz:0,car:-1,hold:null,h:0,jump:0,stun:0,slide:0,timeout:0,stats:{},seen:new Set(),
    check:0,news:[],vote:null,extended:false,shared:false,spoken:false,tip:'',tipTime:0,clues:[],botTask:null,wait:0})
  }
  for(let i=0;i<10;i++)this.spawn()
  this.phaseFor('brief',this.mode==='test'?5:16)
 }
 spawn(){
  const spots=[-10.6,-8.6].flatMap(x=>[5,2.5,0,-2.5,-5].map(z=>({x,z})))
  const free=spots.filter(s=>!this.boxes.some(b=>b.owner<0&&dist(b,s)<1.45))
  if(!free.length)return
  const n=this.spawnN++
  const type=n<10?n%5:pick(this.rule===4?[0,1,2,3,4,4,4]:this.rule===8?[0,1,1,2,3,3,4]:[0,0,1,2,3,4])
  this.boxes.push({...pick(free),id:++this.seq,type,dock:n<10?(n<5?'A':'B'):pick(['A','B']),
   owner:-1,last:-1,first:-1,h:0,vx:0,vz:0,air:0})
 }
 chat(p,text){this.chats.push([p.id,text.slice(0,100)]);if(this.chats.length>36)this.chats.shift()}
 say(p,text){p.tip=text;p.tipTime=1.8}
 notice(p,text){
  p.news.unshift([this.elapsed,text]);p.news.length=Math.min(3,p.news.length)
 }
 noise(pos,text){
  for(const q of this.players){
   if(dist(q,pos)>7.8)continue
   const side=Math.abs(pos.x-q.x)>Math.abs(pos.z-q.z)?(q.x<pos.x?'右':'左'):(q.z<pos.z?'上':'下')
   this.notice(q,dist(q,pos)<1.7?'身边 · '+text:side+'方 · '+text)
  }
 }
 count(p,key,b){
  if(b){const tag=key+':'+b.id;if(p.seen.has(tag))return;p.seen.add(tag)}
  p.stats[key]=(p.stats[key]||0)+1
 }
 incident(p,reason,cost,pos,detail,trace=null){
  const amount=cost*(this.rule===1?2:1)
  this.loss+=amount;this.count(p,'fault')
  this.accidents.push({time:Math.floor(this.elapsed),x:pos.x,z:pos.z,reason,amount,who:p.id,detail,
   trace})
  if(!trace){
   if(!reason.startsWith('错发'))this.noise(pos,'听见碰撞声')
   this.say(p,'事故！'+reason+' −'+amount)
  }
 }
 remove(b){this.boxes.splice(this.boxes.indexOf(b),1)}
 damage(p,b,detail){
  this.incident(p,goods[b.type]+'损毁',[120,260,320,420,200][b.type],b,detail)
  if(b.type===2){
   this.spills.push({x:b.x,z:b.z,life:14})
   for(const q of this.players)if(dist(q,b)<2.5)q.stun=.8
  }
  this.remove(b)
 }
 rejection(b,carrier){
  const crack=b.crack,who=this.players[crack.id]
  const hand=carrier?carrier.name+' 送达开箱':'下班盘点'
  this.incident(who,goods[b.type]+'暗损',b.type===1?260:420,b,
    '第 '+crack.time+' 秒摔伤'+goods[b.type]+'，'+hand+'发现',crack)
  if(carrier){
    this.say(carrier,'开箱发现暗损，货物拒收')
    this.notice(carrier,'拒收 · '+goods[b.type]+'有暗损')
  }
 }
 deliver(b,dock,lob=false){
  const p=this.players[b.last];if(!p)return
  this.noise(b,'货口响了一声')
  if(b.crack)this.rejection(b,p)
  if(b.dock!==dock){
   this.incident(p,'错发至 '+dock+' 口',240,b,'把 '+b.dock+' 线'+goods[b.type]+'送到了 '+dock+' 口')
   this.count(p,'wrong');this.remove(b);return
  }
  if(b.crack){this.remove(b);return}
  let price=[110,180,160,240,200][b.type]
  const early=this.elapsed<this.workTime/2
  if((this.rule===2&&early)||(this.rule===4&&b.type===4)||(this.rule===5&&dock==='A')||
    (this.rule===6&&dock==='B')||(this.rule===7&&p.car>=0)||(this.rule===8&&[1,3].includes(b.type)))price*=2
  this.sent++;this.revenue+=price;p.stats.fare=(p.stats.fare||0)+price
  for(const k of ['sent',dock,'g'+b.type,early?'early':'late',p.car>=0?'drive':'foot'])this.count(p,k)
  if(p.express&&!p.express.done&&p.express.until>=this.elapsed){
    p.express[dock]=true
    if(p.express.A&&p.express.B)p.express.done=true
  }
  if(lob)this.count(p,'lob')
  if(b.first!==p.id)this.count(p,'relay')
  this.notice(p,dock+' 口签收  +'+price);this.say(p,'签收成功  +'+price);this.remove(b)
 }
 grab(p,b){
  if(b.first<0)b.first=p.id
  b.owner=b.last=p.id;p.hold=b;b.air=b.h=b.vx=b.vz=0
  this.count(p,'take',b)
  if(b.x<-7){this.count(p,'fetch',b);if(this.elapsed<this.workTime/2)this.count(p,'rush',b)}
  if(Math.abs(b.x)<7.5&&Math.abs(b.z)<.95)this.count(p,'belt',b)
  if([1,3].includes(b.type))this.count(p,'delicate',b)
  if(p.car>=0)this.count(p,'lift',b)
 }
 drop(p,toss=false){
  const b=p.hold;if(!b)return
  b.owner=-1;p.hold=null;p.check=0
  b.x=clamp(p.x+p.dx*.85,-11.6,11.6);b.z=clamp(p.z+p.dz*.85,-6.55,6.55)
  if(toss){
   b.air=b.flight=b.type===4?.36:.56;b.vx=p.dx*9;b.vz=p.dz*9
   if(p.dx>.45){this.count(p,'throw',b);if([0,4].includes(b.type))this.count(p,'tough',b)}
  }
  if(b.x<0&&Math.abs(b.z)<.95&&b.x>-7.5)this.count(p,'feed',b)
 }
 control(p,m){
  if(m.op==='chat'&&typeof m.text==='string'&&m.text.trim())this.chat(p,m.text.trim())
  if(m.op==='ready'&&['brief','meeting','pay'].includes(this.phase))p.ready=!p.ready
  if(this.phase==='meeting'){
   if(m.op==='share'&&!p.shared&&Number.isInteger(m.i)&&(p.clues[m.i]||m.i===3)){
    this.board.push([p.id,m.i===3?'监控片段':p.clues[m.i],m.i===3]);p.shared=true
   }
   if(m.op==='extend'&&!p.extended&&!this.extend){
    p.extended=true
    if(this.players.filter(q=>q.extended).length>=Math.ceil(this.players.filter(q=>!q.bot).length/2)){this.extend=true;this.left+=30}
   }
  }
  if(this.phase==='vote'&&p.vote===null&&Number.isInteger(m.i)&&m.i!==p.id&&m.i>=-1&&m.i<this.players.length)p.vote=m.i
  if(this.phase!=='work')return
  if(m.op==='express'&&this.canRush(p)){
   p.express={until:this.elapsed+30,A:false,B:false,done:false}
   this.say(p,'急单已签！30 秒内各送 A、B 一件')
  }
  if(m.op==='keys'){p.keys={x:clamp(+m.x||0,-1,1),z:clamp(+m.z||0,-1,1)};p.timeout=.5}
  if(p.stun>0||p.check>0)return
  if(m.op==='check'){
   if(!p.hold||![1,3].includes(p.hold.type))this.say(p,'仅玻璃和精密件可以验货')
   else p.check=1.6
  }
  if(m.op==='jump'&&p.car<0&&p.h===0)p.jump=6.6
  if(m.op==='car'){
   if(p.car>=0){this.cars[p.car].user=-1;p.car=-1}
   else{
    const n=this.cars.findIndex(c=>c.user<0&&sees(p,c)&&dist(c,p)<2)
    if(n>=0){p.car=n;this.cars[n].user=p.id;this.count(p,'drove');this.say(p,'已上车 · 小心撞人')}
    else this.say(p,'靠近空叉车再按 F')
   }
  }
  if(m.op==='toss'&&p.hold)this.drop(p,true)
  if(m.op==='grab'){
   if(p.hold)this.drop(p)
   else{
    const b=this.boxes.filter(b=>b.owner<0&&sees(p,b)&&dist(b,p)<(p.car<0?1.65:2.15)).sort((a,b)=>dist(a,p)-dist(b,p))[0]
    if(b)this.grab(p,b);else this.say(p,'再靠近一点')
   }
  }
 }
  bot(p,dt){
    if(p.stun>0)return
    p.wait-=dt
    if(p.wait>0){p.keys={};return}
    let goal
    if(!p.hold){
      let b=this.boxes.find(b=>b.id===p.botTask&&b.owner<0&&sees(p,b))
      if(!b){
        const candidates=this.boxes.filter(b=>b.owner<0&&sees(p,b)&&!this.players.some(q=>q!==p&&q.botTask===b.id))
        const score=b=>dist(b,p)-(dist(b,p)<=3.5&&p.job[1]===b.dock?4:0)-(p.secret[1]==='g'+b.type?6:0)+Math.max(0,b.x-6)*.3
        b=candidates.sort((a,b)=>score(a)-score(b))[0]
        p.botTask=b?.id
      }
      if(b&&dist(p,b)<1.25){
        this.grab(p,b);p.botTask=null;p.wait=.55;p.keys={}
        p.bad=(this.spy===p.id&&!p.stats.wrong)||Math.random()<.055
        p.fling=Math.random()<.18;return
      }
      goal=b||{x:-9.6,z:p.id%2?1.9:-1.9}
    }else{
      const north=(p.hold.dock==='A')!==p.bad
      goal={x:10.8,z:north?3.1:-3.1}
      if(p.fling&&p.x>5.8&&p.x<7&&Math.abs(p.z)>1.2){
        p.dx=1;p.dz=0;p.fling=false;this.drop(p,true);p.wait=.9;return
      }
    }
    let x=goal.x,z=goal.z
    if((p.x<-5.4&&x>-5.4||p.x>6.4&&x<6.4||Math.abs(p.x)<6.4&&Math.abs(x-p.x)>2)&&
      Math.abs(p.z)>2.6){x=p.x;z=Math.sign(p.z)*2}
    else if(Math.abs(x-p.x)>2&&Math.abs(p.x)<7)z=clamp(z,-2.55,2.55)
    p.keys={x:x-p.x,z:z-p.z};p.timeout=.4
  }
  walk(p,dt){
    p.stun=Math.max(0,p.stun-dt);p.slide-=dt;p.tipTime-=dt;p.timeout-=dt
    if(p.timeout<0)p.keys={}
    if(p.check>0&&p.hold){
      p.check=Math.max(0,p.check-dt)
      if(!p.check){
        const bad=!!p.hold.crack
        this.say(p,bad?'发现暗损，已重新包装':'验货通过')
        if(bad)this.notice(p,'已修复 · '+goods[p.hold.type])
        delete p.hold.crack
      }
      return
    }
    if(p.bot)this.bot(p,dt)
    if(p.h>0||p.jump>0){p.jump-=16*dt;p.h=Math.max(0,p.h+p.jump*dt)}
    if(p.stun>0)return
    let {x=0,z=0}=p.keys
    const d=Math.hypot(x,z)
    if(d&&p.slide<=0){p.dx=x/d;p.dz=z/d}
    const driving=p.car>=0
    const speed=driving?(this.rule===7?10:8):p.bot?3.05:5.35
    const rate=speed*(driving||!p.hold?1:p.hold.type===4?.53:.81)
    if(d||p.slide>0){
      const oldX=p.x,oldZ=p.z
      p.x=clamp(p.x+p.dx*rate*dt,-11.55,11.55)
      p.z=clamp(p.z+p.dz*rate*dt,-6.55,6.55)
      for(const r of racks)if(Math.abs(p.x-r.x)<1.91&&Math.abs(p.z-r.z)<1.03){
        if(Math.abs(oldX-r.x)>=1.91)p.x=oldX;else p.z=oldZ
        if(driving){
          this.incident(p,'货架撞击',160,p,'驾驶叉车撞上货架')
          p.stun=.85;this.drop(p);p.x=oldX-p.dx*.5;p.z=oldZ-p.dz*.5
        }
      }
      if(driving){
        for(const q of this.players)if(q!==p&&q.stun<=0&&q.h<.55&&dist(p,q)<1.12){
          q.stun=1.15;p.stun=.48;this.drop(q)
          this.incident(p,'叉车碰撞',130,p,'驾车撞到 '+q.name);break
        }
      }
      if(p.h===0&&p.slide<=0&&this.spills.some(s=>dist(p,s)<1.35)){p.slide=.65;this.say(p,'打滑！')}
    }
    if(driving)Object.assign(this.cars[p.car],{x:p.x,z:p.z})
    if(p.hold){
      const b=p.hold;b.x=p.x;b.z=p.z
      if(p.x>=9.15&&Math.abs(Math.abs(p.z)-3.1)<1.72){
        this.deliver(b,p.z>0?'A':'B');p.hold=null
        if(p.bot)p.wait=2+Math.random()*2
      }
    }
  }
  cargo(b,dt){
    if(b.owner>=0)return
    const flying=b.air>0
    if(flying){
      b.air=Math.max(0,b.air-dt)
      b.h=2.25*Math.sin(Math.PI*b.air/b.flight)
      b.x=clamp(b.x+dt*b.vx,-11.5,11.5);b.z=clamp(b.z+dt*b.vz,-6.5,6.5)
    }else if(Math.abs(b.z)<.95&&Math.abs(b.x)<7.5)b.x+=dt*(this.rule===3?-2.4:2.4)
    if(b.x>=9.15&&Math.abs(Math.abs(b.z)-3.1)<1.72){
      this.deliver(b,b.z>0?'A':'B',flying);return
    }
    if(flying&&b.air<=0){
      const p=this.players[b.last]
      const victim=this.players.find(q=>q!==p&&dist(b,q)<1.2&&q.h<.6)
      if(victim){
        this.incident(p,'飞货伤人',100,b,'投出'+goods[b.type]+'砸中 '+victim.name)
        victim.stun=1.3;this.drop(victim)
      }
      if(b.type===2){this.damage(p,b,'抛掷油桶未入装卸口');return}
      if(b.type===1||b.type===3){
        b.crack??={id:p.id,time:Math.floor(this.elapsed),x:b.x,z:b.z}
        this.noise(b,'箱里传出碎裂声')
        this.say(p,'落地有异响！可捡起按 C 检修')
      }
    }
    if(!b.air)for(const r of racks)if(Math.abs(b.x-r.x)<1.85&&Math.abs(b.z-r.z)<1.02)b.z=r.z-Math.sign(r.z)*1.16
  }
  record(){
    const pos=o=>[Math.round(o.x*10),Math.round(o.z*10)]
    this.tape.push({t:+this.elapsed.toFixed(1),dir:this.players.map(p=>[p.dx,p.dz]),p:this.players.map(p=>[...pos(p),p.car,p.hold?.type??-1]),
      b:this.boxes.filter(b=>b.owner<0).map(b=>[...pos(b),b.type,Math.round(b.h)])})
  }
  investigate(){
    for(const b of this.boxes)if(b.crack)this.rejection(b,null)
    const incident=this.accidents.slice().sort((a,b)=>b.amount-a.amount)[0]
    const e=incident||{time:Math.floor(this.elapsed*.6),x:0,z:0,reason:this.sent>=this.target?'例行复盘':'发货未达标',amount:0}
    this.case={count:this.accidents.length,time:e.time,reason:e.reason,amount:e.amount,zone:(e.x<-6?'进货区':e.x>7?'装卸区':'中转区')+(e.z>0?'北侧':'南侧')}
    // The recording follows discovery, which may be much later than the bad throw.
    const end=Math.min(this.elapsed,Math.max(5,e.time+1))
    this.film=this.tape.filter(f=>f.t>end-5&&f.t<=end)
    const before=this.film.find(f=>f.t>=e.time-2.6&&f.t<=e.time-1)
    for(const p of this.players){
      let witness=-1,obs='事前画面未拍到其他同事'
      if(before){
        const [x,z]=before.p[p.id]
        const at={x:x/10,z:z/10,dx:before.dir[p.id][0],dz:before.dir[p.id][1]}
        const i=before.p.findIndex(([a,b],j)=>j!==p.id&&sees(at,{x:a/10,z:b/10}))
        if(i>=0){
          obs='第 '+Math.floor(before.t)+' 秒 · 我身边出现过 '+this.players[i].name
          if(dist(at,e)<5.25)witness=i
        }
      }
      if(e.trace&&p.id%2===1){
        obs='包装震动记录 · '+(e.trace.x<-6?'进货区':e.trace.x>7?'装卸区':'中转区')+'，早于盘点或开箱'
      }
      const other=this.players[(p.id+1)%this.players.length]
      p.clues=[incident?obs:'今日无登记事故',other.name+' 的工单显示，签收 '+(other.stats.sent||0)+' 件，驾车 '+(other.stats.drove||0)+' 次',
        '本人运费贡献 '+(p.stats.fare||0)+'，投掷向右的货物 '+(p.stats.throw||0)+' 件']
      p.suspect=incident?witness:-1
    }
    this.chats=[];this.phaseFor('meeting',settings[this.mode][2])
  }
  canRush(p){
    return !p.express&&this.left>=30&&[p.job,p.secret].every(([,k,n])=>this.progress(p,k)>=n)
  }
  progress(p,k){
    const s=p.stats
    switch(k){
      case 'clean':return s.fault?0:s.sent||0
      case 'both':return s.A&&s.B?1:0
      case 'types':return goods.filter((_,i)=>s['g'+i]).length
      case 'walker':return s.drove?0:s.sent||0
      default:return s[k]||0
    }
  }
  pay(){
    const votes=this.players.map(q=>this.players.filter(p=>p.vote===q.id).length)
    const top=Math.max(...votes)
    const exempt=this.players.filter(p=>p.vote===-1||p.vote===null).length
    const guilty=top>exempt&&votes.filter(v=>v===top).length===1?votes.indexOf(top):-1
    const pass=this.sent>=this.target
    const team=Math.round((this.revenue-this.loss)/this.players.length)+(pass?350:0)+(pass&&this.rule===0?250:0)+(pass&&!this.loss&&this.rule===9?300:0)
    const rows=this.players.map(p=>{
      const achieved=task=>this.progress(p,task[1])>=task[2]
      const job=achieved(p.job)?300:0,secret=achieved(p.secret)?400:0
      const fine=guilty===p.id?Math.min(650,150+Math.round(this.loss*.3)):0
      const extra=p.express?(p.express.done?360:-150):0
      const delta=team+job+secret-fine+extra
      p.money+=delta
      if(p.id===this.spy&&p.stats.wrong&&!fine)p.vp+=750
      return {job,secret,extra,fine,delta,votes:votes[p.id],task:p.secret[0],made:p.stats.sent||0}
    })
    this.summary={day:this.day,team,pass,guilty,exempt,rows,truth:this.accidents.map(e=>[e.time,e.who,e.detail,e.amount]),case:this.case}
    this.history.push(this.summary)
    this.phaseFor('pay',this.mode==='test'?6:24)
  }
  tick(dt){
    if(['lobby','final'].includes(this.phase))return
    this.left=Math.max(0,this.left-dt)
    const unanimous=this.players.every(p=>p.bot||p.ready)
    if(this.phase==='brief'&&(!this.left||unanimous)){this.phaseFor('work',this.workTime);return}
    if(this.phase==='work'){
      this.elapsed+=dt
      for(const p of this.players)this.walk(p,dt)
      for(const b of [...this.boxes])this.cargo(b,dt)
      this.spills=this.spills.filter(s=>(s.life-=dt)>0)
      this.refill-=dt
      if(this.refill<=0&&this.boxes.length<10+this.players.length){this.spawn();this.refill=.75}
      if((this.recordIn-=dt)<=0){this.record();this.recordIn=.2}
      if(this.elapsed>=this.reportAt){this.tally=this.sent;this.reportAt+=12}
      if(!this.left)this.investigate()
    }else if(this.phase==='meeting'){
      for(const p of this.players)if(p.bot&&!p.spoken&&this.duration-this.left>2+p.id*1.75){
        p.spoken=true;this.control(p,{op:'share',i:p.id%2})
        this.chat(p,p.suspect<0?'我没看到谁动手，建议免罚。':this.players[p.suspect].name+' 当时在附近，能解释一下吗？')
      }
      if(!this.left||unanimous)this.phaseFor('vote',this.mode==='test'?10:25)
    }else if(this.phase==='vote'){
      for(const p of this.players)if(p.bot&&p.vote===null)p.vote=Math.random()<.3?-1:p.suspect
      if(!this.left||this.players.every(p=>p.vote!==null))this.pay()
    }else if(this.phase==='pay'&&(!this.left||unanimous)){
      if(this.day<this.days)this.nextDay()
      else{
        for(const p of this.players)p.money+=p.vp
        this.phaseFor('final',0)
      }
    }
  }
  view(id){
    const me=this.players[id], final=this.phase==='final', review=['meeting','vote','pay','final'].includes(this.phase)
    const task=(p,[name,key,n])=>[name,this.progress(p,key),n]
    const live=this.phase==='work',settled=this.phase==='pay'||final
    const visible=o=>live&&sees(me,o)
    let bulletin=null
    if(review){
      const {time,...incident}=this.case
      const from=Math.floor(time/15)*15
      bulletin=settled?this.case:{...incident,from,to:Math.min(this.workTime,from+15)}
    }
    // Construct a per-seat payload. Never send hidden cargo history, damage flags or unseen transforms.
    const players=this.players.map(p=>{
      const entry={id:p.id,name:p.name,bot:p.bot,money:p.money,ready:p.ready,role:p.role,
        job:p.job&&(p===me||settled?task(p,p.job):[p.job[0],null,p.job[2]]),voted:p.vote!=null,vp:final?p.vp:undefined}
      if(visible(p))Object.assign(entry,{x:p.x,z:p.z,h:p.h,dx:p.dx,dz:p.dz,stun:p.stun,car:p.car,hold:p.hold?.id})
      return entry
    })
    const boxes=this.boxes.filter(b=>visible(b.owner<0?b:this.players[b.owner])).map(b=>({
      id:b.id,type:b.type,x:b.x,z:b.z,h:b.h,air:b.air,owner:b.owner,
      dock:b.owner===id||(b.owner<0&&dist(me,b)<=3.5)?b.dock:'?'
    }))
    const cars=(this.cars||[]).map(c=>visible(c)?c:null)
    return {phase:this.phase,left:Math.ceil(this.left),mode:this.mode,allowSpy:this.allowSpy,day:this.day,days:this.days,policy:this.policy,
      players,boxes,cars,spills:(this.spills||[]).filter(visible),
      sent:review?this.sent:this.tally,target:this.target,revenue:review?this.revenue:undefined,loss:review?this.loss:undefined,
      news:live?me.news.filter(([t])=>this.elapsed-t<4):[],
      mine:{id,check:me.check,canRush:this.phase==='work'&&this.canRush(me),express:me.express?{...me.express,left:Math.max(0,Math.ceil(me.express.until-this.elapsed))}:null,spy:id===this.spy,secret:me.secret&&task(me,me.secret),tip:me.tipTime>0?me.tip:'',wrong:me.stats?.wrong||0,
        vote:me.vote,clues:me.clues,shared:me.shared,extended:me.extended},
      chats:this.chats,board:this.board,extend:this.extend,case:bulletin,
      summary:this.summary,spy:final?this.spy:undefined,history:final?this.history:undefined}
  }
  footage(id){
    if(this.phase==='pay'||this.phase==='final')return this.film
    // All cuts omit the critical instant, even if the entire table shares clips.
    const f=this.film.filter(f=>Math.abs(f.t-this.case.time)>1.05)
    const n=Math.min(12,Math.ceil(f.length*.55))
    const offset=Math.floor((f.length-n)*(id%3)/2)
    return f.slice(offset,offset+n).map(({t,p,b,dir})=>{
      const [x,z]=p[id]
      const viewer={x:x/10,z:z/10,dx:dir[id][0],dz:dir[id][1]}
      const local=([a,c])=>sees(viewer,{x:a/10,z:c/10})
      return {t:+(t-f[offset].t).toFixed(1),p:p.map((v,i)=>i===id||local(v)?v:null),b:b.filter(local)}
    })
  }
}

