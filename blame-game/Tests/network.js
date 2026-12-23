// Run against a separate local server. Uses real WebSocket messages and room clocks.
import WebSocket from 'ws'
import assert from 'node:assert/strict'
const url='ws://127.0.0.1:'+(process.env.PORT||4179)
const delay=ms=>new Promise(r=>setTimeout(r,ms))
async function waitFor(f,timeout=6000){
 const start=Date.now()
 while(!f()){
  if(Date.now()-start>timeout)throw Error('Timed out: '+f.toString())
  await delay(60)
 }
}
async function seat(op,data){
 const w=new WebSocket(url)
 w.act=(op,p={})=>w.send(JSON.stringify({op,...p}))
 w.on('open',()=>w.act(op,data))
 w.on('message',raw=>{
  const m=JSON.parse(raw)
  if(m.error)throw Error(m.error)
  if(m.session)w.token=m.session[1]
  if(m.phase)w.s=m
  if(m.film)w.film=m.film
  if(m.watch!==undefined)w.watch=m.watch
 })
 await waitFor(()=>w.s)
 return w
}
const host=await seat('create',{mode:'test',name:'测试房主',spy:false})
const code=host.s.code,seats=[host]
for(let i=1;i<8;i++)seats.push(await seat('join',{code,name:'工位'+i}))
const all=phase=>seats.every(w=>w.s.phase===phase)
await waitFor(()=>host.s.players.length===8)
seats[2].act('start')
await delay(400)
assert.ok(all('lobby'))
host.act('start')
await waitFor(()=>all('brief'))
for(const w of seats)w.act('ready')
await waitFor(()=>all('work'))
console.log('8/8 joined, host-only start verified')
const token=seats[3].token
seats[3].close()
await waitFor(()=>host.s.players[3].bot)
seats[3]=await seat('resume',{code,token})
await waitFor(()=>!host.s.players[3].bot)
assert.equal(seats[3].s.mine.id,3)
console.log('Reconnected to seat 3')
// Issue ordinary movement packets. The wrong route depends on the local parcel label.
async function walk(w,axis,target){
 const pos=()=>w.s.players[w.s.mine.id][axis]
 const dir=Math.sign(target-pos())
 const start=Date.now()
 while((target-pos())*dir>0){
  assert.ok(Date.now()-start<6000,'failed to reach '+axis+target)
  w.act('keys',{[axis]:dir});await delay(40)
 }
 w.act('keys',{x:0,z:0})
 await delay(135)
}
await walk(host,'x',-8.45)
host.act('grab')
await waitFor(()=>host.s.players[0].hold)
const north=host.s.boxes.find(b=>b.owner===0).dock==='B'
const observer=seats[north?1:5],listener=seats[3],far=seats[4]
await Promise.all([walk(host,'x',0),walk(observer,'x',8),walk(listener,'x',4.6)])
await walk(listener,'x',3.8)
if(!north)await walk(host,'z',-1.85)
await walk(host,'x',7.6)
assert.equal(observer.s.boxes.find(b=>b.owner===0)?.dock,'?')
assert.equal(listener.s.players[0].x,undefined)
await walk(host,'x',9.3)
await waitFor(()=>host.s.mine.wrong===1)
assert.ok(observer.s.players[0].x>=9.15)
assert.equal(listener.s.players[0].x,undefined)
assert.match(listener.s.news[0][1],/货口响了一声/)
assert.equal(far.s.players[0].x,undefined)
assert.deepEqual(far.s.news,[])
for(const w of seats){
 assert.equal(w.s.loss,undefined)
 assert.equal(w.s.revenue,undefined)
 assert.equal(w.s.players[w===host?1:0].job[1],null)
}
console.log('Misdelivery: carrier knows result, witness sees carrier but label hidden, listener hears direction only, distant seat receives nothing')
await waitFor(()=>all('meeting'),40000)
assert.equal(host.s.loss,240)
assert.equal(host.s.players[0].x,undefined)
for(const w of seats){
 assert.equal(w.s.case.time,undefined)
 assert.equal(w.film[0].t,0)
 assert.ok(w.film.every(f=>f.p[w.s.mine.id]!==null))
}
assert.equal(host.s.spy,undefined)
assert.ok(host.film[0].p.includes(null))
seats[3].act('share',{i:3})
await waitFor(()=>host.s.board.length===1)
host.act('watch',{i:3})
await waitFor(()=>host.watch===3)
assert.deepEqual(host.film,seats[3].film)
for(const w of seats)w.act('ready')
await waitFor(()=>all('vote'))
for(const [i,w] of seats.entries())w.act('vote',{i:i===2?0:2})
await waitFor(()=>all('pay'))
assert.equal(host.s.summary.truth[0][1],0)
assert.equal(host.s.summary.guilty,2)
assert.equal(host.s.summary.rows[2].votes,7)
for(const w of seats)w.act('ready')
await waitFor(()=>all('final'))
assert.equal(host.s.spy,-1)
assert.ok(seats.every(w=>w.s.history.length===1))
host.act('again')
await waitFor(()=>all('lobby'))
assert.equal(host.s.players.length,8)
assert.ok(host.s.players.every(p=>p.money===0))
console.log('Clips, vote, payroll, final, restart OK')
for(const w of seats)w.close()


