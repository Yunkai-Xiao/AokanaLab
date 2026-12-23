// Run against a separate local server. Uses real WebSocket messages and room clocks.
import WebSocket from 'ws'
import assert from 'node:assert/strict'
const url='ws://127.0.0.1:'+(process.env.PORT||4262)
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
 })
 await waitFor(()=>w.s)
 return w
}
const host=await seat('create',{name:'主机',min:4})
const code=host.s.code,seats=[host]
for(let i=1;i<8;i++)seats.push(await seat('join',{code,name:'玩家'+i}))
const all=phase=>seats.every(w=>w.s.phase===phase)
await waitFor(()=>seats.every(w=>w.s.players.length===8))
seats[2].act('start')
await delay(380)
assert.ok(all('lobby'))
host.act('start')
await waitFor(()=>all('run'))
seats.forEach((w,i)=>{assert.equal(w.s.me,i);w.act('keys',{x:1,z:0});w.act('pulse')})
await waitFor(()=>seats.every(w=>w.s.events.filter(e=>e.kind==='pulse').length===8))
await waitFor(()=>host.s.players[0].x>1)
const token=seats[3].token
seats[3].close()
await waitFor(()=>host.s.players[3].bot)
seats[3]=await seat('resume',{token,code})
assert.equal(seats[3].s.me,3)
await waitFor(()=>!host.s.players[3].bot)
console.log('8 clients, start permission, movement, pulses, reconnect passed')
if(process.argv.includes('--full')){
 for(let round=2;round<=5;round++){
  await waitFor(()=>all('run')&&seats.every(w=>w.s.round===round&&w.s.echoes.length===(round-1)*8),31000)
  console.log('round',round,'echoes',host.s.echoes.length)
 }
 await waitFor(()=>all('final'),24000)
 assert.ok(host.s.players[0].own>0)
 assert.equal(host.s.recap.length,5)
 host.act('again')
 await waitFor(()=>all('lobby'))
 assert.ok(host.s.players.every(p=>!p.score))
 console.log('5 rounds and rematch passed')
}
seats.forEach(w=>w.close())

