import {test} from 'node:test'
import assert from 'node:assert/strict'
import {Game} from '../game.js'

function shift(n=4,mode='quick'){
 const g=new Game(mode,false)
 for(let i=0;i<n;i++)g.add('员工'+i)
 g.start()
 for(const p of g.players)g.control(p,{op:'ready'})
 g.tick(.04)
 assert.equal(g.phase,'work')
 return g
}
test('both docks, hidden tasks and vote privacy',()=>{
 const g=shift(),p=g.players[0]
 for(const dock of ['A','B']){
  g.grab(p,g.boxes.find(b=>b.dock===dock))
  p.x=10;p.z=dock==='A'?3:-3;g.tick(.04)
 }
 assert.equal(g.sent,2)
 assert.equal(g.progress(p,'both'),1)
 g.investigate()
 const v=g.view(1)
 assert.equal(v.players[0].secret,undefined)
 assert.equal(v.spy,undefined)
 assert.equal(v.summary,null)
 g.phaseFor('vote',20)
 g.control(p,{op:'vote',i:0})
 assert.equal(p.vote,null)
 g.control(p,{op:'vote',i:2})
 g.control(p,{op:'vote',i:1})
 assert.equal(p.vote,2)
 assert.equal(g.view(1).players[0].vote,undefined)
})
test('no penalty on a tie and wrong shipments never count as delivery',()=>{
 const g=shift(),p=g.players[1]
 g.grab(p,g.boxes.find(b=>b.dock==='A'))
 p.x=10;p.z=-3;g.tick(.04)
 assert.equal(g.sent,0);assert.equal(g.loss,240)
 g.investigate();g.phaseFor('vote',10)
 g.players.forEach((p,i)=>g.control(p,{op:'vote',i:[1,0,0,1][i]}))
 g.tick(.04)
 assert.equal(g.summary.guilty,-1)
 assert.equal(g.summary.truth[0][1],1)
 assert.equal(g.phase,'pay')
})
test('one clue, limited cameras, spy payout only after final',()=>{
 const g=shift();g.spy=2;g.players[3].x=10
 for(let i=0;i<200;i++)g.tick(.04)
 g.players[2].stats.wrong=1
 g.investigate()
 const p=g.players[2]
 g.control(p,{op:'share',i:0});g.control(p,{op:'share',i:1})
 assert.equal(g.board.length,1)
 assert.ok(g.footage(0)[0].p.includes(null))
 assert.ok(g.footage(0).length<g.film.length)
 g.phaseFor('vote',10);g.pay()
 const before=p.money
 assert.equal(g.view(0).players[2].vp,undefined)
 g.left=0;g.tick(.04)
 assert.equal(p.money,before+750);assert.equal(g.view(0).spy,2)
})
test('rush order requires both KPIs and two new deliveries, never counts old work',()=>{
 const g=shift(),p=g.players[0]
 p.job=['取货','fetch',1];p.secret=['北线','A',1]
 g.control(p,{op:'express'});assert.equal(p.express,null)
 function ship(dock){
  g.grab(p,g.boxes.find(b=>b.dock===dock))
  p.x=10;p.z=dock==='A'?3:-3;g.tick(.04)
 }
 ship('A');g.control(p,{op:'express'})
 assert.equal(p.express.A,false)
 ship('B');assert.equal(p.express.done,false)
 ship('A');assert.equal(p.express.done,true)
 g.investigate();g.pay();assert.equal(g.summary.rows[0].extra,360)
})
test('fragile throws, slippery oil, forklift crash and expiry of the rush order',()=>{
 const g=shift(),p=g.players[0]
 p.x=-5;p.z=1.8;p.dx=1
 g.grab(p,g.boxes.find(b=>b.type===2))
 g.control(p,{op:'toss'})
 for(let i=0;i<16;i++)g.tick(.04)
 assert.equal(g.spills.length,1);assert.equal(g.loss,420) // the landing also hits a bystander for 100
 const q=g.players[1];q.stun=0
 p.x=-5.6;p.z=2.7;q.x=-4.8;q.z=2.7
 g.control(p,{op:'car'});assert.equal(p.car,0)
 g.control(p,{op:'keys',x:1});g.tick(.04)
 assert.ok(q.stun>0);assert.equal(g.loss,550)
 p.express={until:g.elapsed+30,done:false}
 for(let i=0;i<760;i++)g.tick(.04)
 assert.equal(g.spills.length,0)
 g.investigate();g.pay()
 assert.equal(g.summary.rows[0].extra,-150)
})
test('five workdays for every supported player count with individual payroll reconciliation',()=>{
 for(let n=4;n<=8;n++){
  const g=shift(n,'standard')
  for(const p of g.players)p.bot=true
  const plan=new Set()
  for(let i=0;i<25000&&g.phase!=='final';i++){
   plan.add(g.rule);g.tick(.04)
  }
  assert.equal(g.phase,'final');assert.equal(g.history.length,5);assert.equal(plan.size,5)
  for(const p of g.players)assert.equal(p.money,g.history.reduce((m,h)=>m+h.rows[p.id].delta,0))
  assert.ok(g.history.every(d=>d.rows.some(r=>r.made>0)))
 }
})


test('same scene, different sightlines; no last handler or machine telemetry leaks',()=>{
 const g=shift()
 const [me,front,behind,blocked]=g.players
 Object.assign(me,{x:-3,z:2.6,dx:0,dz:1})
 Object.assign(front,{x:-1,z:3})
 Object.assign(behind,{x:-3,z:-1})
 Object.assign(blocked,{x:-3,z:6})
 const b=g.boxes[0];g.grab(front,b)
 g.cars[0]={x:-3,z:6,user:blocked.id}
 g.spills.push({x:9,z:-1,life:10})
 g.tick(.04)
 const v=g.view(me.id)
 assert.equal(v.players[1].x,-1)
 for(const i of [2,3])assert.equal(v.players[i].x,undefined)
 assert.equal(v.cars[0],null);assert.deepEqual(v.spills,[])
 const label=v.boxes.find(o=>o.id===b.id)
 assert.equal(label.dock,'?')
 assert.equal(label.last,undefined);assert.equal(label.first,undefined)
 assert.equal(g.view(1).boxes.find(o=>o.id===b.id).dock,b.dock)
 me.dz=-1;assert.equal(g.view(0).players[2].x,-3)
})
test('a clean delivery and a misdelivery sound identical to a witness; accounts are batched',()=>{
 function delivery(actual){
  const g=shift(),[p,w]=g.players
  Object.assign(w,{x:8,z:3,dx:1,dz:0})
  const b=g.boxes.find(b=>b.dock===actual)
  g.grab(p,b);p.x=10;p.z=3;g.tick(.04)
  const v=g.view(1)
  assert.equal(v.loss,undefined);assert.equal(v.revenue,undefined);assert.equal(v.sent,0)
  assert.equal(v.players[0].job[1],null)
  for(let i=0;i<301;i++)g.tick(.04)
  assert.equal(g.view(1).sent,actual==='A'?1:0)
  return v.news
 }
 const ok=delivery('A'),bad=delivery('B')
 assert.deepEqual(ok,bad);assert.match(ok[0][1],/货口/)
})
function handoff(){
 const g=shift(),[a,b]=g.players
 for(const p of g.players)Object.assign(p,{x:10,z:-6})
 Object.assign(a,{x:-7,z:2,dx:1,dz:0})
 const box=g.boxes.find(k=>k.type===1&&k.dock==='A')
 g.grab(a,box);g.control(a,{op:'toss'})
 for(let i=0;i<23;i++)g.tick(.04)
 assert.ok(box.crack);assert.equal(g.loss,0)
 b.x=box.x;b.z=box.z;g.control(b,{op:'grab'})
 assert.equal(b.hold,box);assert.equal(g.view(1).boxes.find(k=>k.id===box.id).crack,undefined)
 return g
}
test('hidden damage survives handoff, only voting unlocks the names, closeout catches abandoned goods',()=>{
 const g=handoff(),p=g.players[1]
 p.x=10;p.z=3;g.tick(.04)
 assert.equal(g.loss,260);assert.equal(g.sent,0)
 assert.equal(p.stats.fault,undefined);assert.match(g.view(1).mine.tip,/暗损/)
 g.investigate()
 assert.equal(g.view(1).case.trace,undefined)
 assert.equal(g.view(1).case.time,undefined)
 assert.equal(g.view(1).summary,null)
 g.pay()
 assert.equal(g.summary.truth[0][1],0)
 assert.match(g.summary.truth[0][2],/员工1 送达/)
 const h=handoff();h.investigate()
 assert.equal(h.loss,260);assert.equal(h.accidents.length,1)
})
test('an inspection stops work for 1.6 seconds and lets a teammate save the shipment',()=>{
 const g=handoff(),p=g.players[1],x=p.x
 g.control(p,{op:'check'});g.control(p,{op:'keys',x:1})
 g.control(p,{op:'toss'})
 for(let i=0;i<39;i++)g.tick(.04)
 assert.equal(p.x,x);assert.ok(p.hold.crack)
 g.tick(.04);assert.equal(p.hold.crack,undefined)
 p.x=10;p.z=3;g.tick(.04)
 assert.equal(g.sent,1);assert.equal(g.loss,0)
})
test('sharing every clip cannot show the impact frames or out-of-view workers',()=>{
 const g=shift()
 g.players[3].x=10
 for(let i=0;i<190;i++)g.tick(.04)
 g.incident(g.players[0],'测试',100,g.players[0],'测试')
 for(let i=0;i<35;i++)g.tick(.04)
 g.investigate()
 for(const p of g.players){
  const clip=g.footage(p.id)
  assert.ok(clip.length>0)
  for(const f of clip){
   assert.equal(f.p[p.id===3?0:3],null)
   assert.equal(f.dir,undefined)
   const original=g.film.find(frame=>frame.p[p.id]===f.p[p.id])
   assert.ok(Math.abs(original.t-g.case.time)>1)
  }
 }
 g.pay()
 assert.ok(g.footage(0).every(f=>f.p.every(Boolean)))
})
