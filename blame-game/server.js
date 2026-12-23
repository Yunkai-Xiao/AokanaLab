import {createServer} from 'node:http'
import {readFileSync} from 'node:fs'
import {randomBytes,randomInt} from 'node:crypto'
import {networkInterfaces} from 'node:os'
import {WebSocketServer} from 'ws'
import {Game,settings} from './game.js'

const port=Number(process.env.PORT||4179)
const local=process.argv.includes('--local')
const addr=Object.values(networkInterfaces()).flat().filter(n=>!n.internal&&n.family==='IPv4').map(n=>n.address)
const files=new Map()
for(const f of ['index.html','game.css','client.js','world.js','vision.js','babylon.js']){
 const path=f==='babylon.js'?'node_modules/babylonjs/babylon.js':'public/'+f
 files.set('/'+f,[readFileSync(new URL(path,import.meta.url)),f.endsWith('html')?'text/html':f.endsWith('css')?'text/css':'text/javascript'])
}
const server=createServer((req,res)=>{
 const key=req.url.split('?')[0]
 if(key==='/favicon.ico'){res.writeHead(204);res.end();return}
 const f=files.get(key==='/'?'/index.html':key)
 if(!f){res.writeHead(404);res.end();return}
 res.writeHead(200,{'Content-Type':f[1]+'; charset=utf-8','Cache-Control':key==='/babylon.js'?'max-age=86400':'no-store',
 'Content-Security-Policy':"default-src 'self'; script-src 'self' 'unsafe-eval'; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:; worker-src blob:; connect-src 'self' ws: wss:; frame-ancestors 'none'"})
 res.end(f[0])
})
const wss=new WebSocketServer({server,maxPayload:2048})
const rooms=new Map()
const send=(s,data)=>{if(s.readyState===1&&s.bufferedAmount<90000)s.send(JSON.stringify(data))}
function release(s){
 const r=s.room;if(!r)return
 s.room=null;s.last=null
 const i=r.seats.indexOf(s)
 if(i<0)return
 if(r.g.phase==='lobby'){
  r.g.chats=r.g.chats.filter(([id])=>id!==i).map(([id,msg])=>[id>i?id-1:id,msg]);r.seats.splice(i,1);r.g.players.splice(i,1);r.tokens.splice(i,1)
  r.g.players.forEach((p,i)=>p.id=i)
 }else{r.seats[i]=null;r.g.players[i].bot=true}
 if(!r.seats.some(Boolean))r.empty=Date.now()
}
function enter(s,m){
 let r=rooms.get(String(m.code))
 if(m.op==='resume'){
  const i=r?.tokens.indexOf(m.token)
  if(!r||!m.token||i<0||r.seats[i])return send(s,{error:'工位已失效，请重新加入。'})
  s.room=r;r.seats[i]=s;r.g.players[i].bot=false;r.empty=0;return
 }
 if(m.op==='create'){
  if(rooms.size>=64)return send(s,{error:'房间已满'})
  let code
  do{code=String(randomInt(100000,1000000))}while(rooms.has(code))
  r={code,g:new Game(Object.hasOwn(settings,m.mode)?m.mode:'quick',!!m.spy),seats:[],tokens:[],min:Math.min(8,Math.max(4,Number(m.min)|0))}
  rooms.set(code,r)
 }
 if(!r||r.g.phase!=='lobby'||r.seats.length>=8)return send(s,{error:'无此房间、已开局或工位已满'})
 let name=String(m.name||'打工人').trim().replace(/[^\p{L}\p{N}_-]/gu,'').slice(0,9)||'打工人'
 while(r.g.players.some(p=>p.name===name))name+='·'
 s.room=r;r.empty=0;r.g.add(name);r.seats.push(s);r.tokens.push(randomBytes(16).toString('hex'))
 send(s,{session:[r.code,r.tokens.at(-1)]})
}
function receive(s,m){
 if(!m||typeof m.op!=='string'||Object.values(m).some(v=>typeof v==='object'))return
 const r=s.room
 if(!r){if(['resume','create','join'].includes(m.op))enter(s,m);return}
 if(m.op==='leave'){release(s);return}
 const i=r.seats.indexOf(s),g=r.g
 if(i===r.seats.findIndex(Boolean)){
  if(m.op==='start'&&g.phase==='lobby'){
   while(g.players.length<r.min)g.add(['钟师傅','阿亮','包姐','小胡','王工','老钱','柚子','汤圆'][g.players.length],true)
   g.start();return
  }
  if(m.op==='again'&&g.phase==='final'){
   r.g=new Game(g.mode,g.allowSpy)
   r.seats.forEach((seat,k)=>{if(seat)r.g.add(g.players[k].name)})
   r.tokens=r.tokens.filter((_,k)=>r.seats[k]);r.seats=r.seats.filter(Boolean);return
  }
 }
 if(m.op==='watch'&&g.phase==='meeting'&&g.board.some(([id,,clip])=>clip&&id===m.i)){
  if(Date.now()-s.lastWatch<400)return
  s.lastWatch=Date.now();send(s,{watch:m.i,film:g.footage(m.i)});return
 }
 if(m.op==='chat'){if(Date.now()-s.lastChat<450)return;s.lastChat=Date.now()}
 g.control(g.players[i],m)
}
wss.on('connection',(s,req)=>{
 if(req.headers.origin&&req.headers.origin!=='http://'+req.headers.host&&req.headers.origin!=='https://'+req.headers.host)return s.close()
 s.local=['127.0.0.1','::1','::ffff:127.0.0.1'].includes(req.socket.remoteAddress)
 s.lastWatch=0;s.lastChat=0;s.budget=80;s.alive=true
 s.on('message',data=>{
  if(--s.budget<0)return
  let m;try{m=JSON.parse(data)}catch{return}
  receive(s,m)
 })
 s.on('pong',()=>s.alive=true);s.on('close',()=>release(s));s.on('error',()=>s.terminate())
})
setInterval(()=>{for(const s of wss.clients){if(!s.alive)s.terminate();else{s.alive=false;s.ping()}}},5000)
let frame=0,previous=performance.now(),debt=0
setInterval(()=>{
 const now=performance.now()
 debt=Math.min(240,debt+now-previous)
 previous=now
 const steps=Math.floor(debt/40)
 if(!steps)return
 debt-=steps*40
 frame++
 for(const s of wss.clients)s.budget=Math.min(80,s.budget+2)
 for(const r of rooms.values()){
  if(r.empty){if(Date.now()-r.empty>90000)rooms.delete(r.code);continue}
  const g=r.g
  for(let i=0;i<steps;i++)g.tick(.04)
  r.seats.forEach((s,i)=>{
   if(!s)return
   const changed=s.last!==g.phase
   if(!changed&&frame%(g.phase==='work'?2:5))return
   const v=g.view(i)
   if(changed&&['meeting','pay','final'].includes(g.phase))v.film=g.footage(i)
   if(changed&&g.phase==='lobby'&&s.local)v.address=local?[]:addr
   s.last=g.phase
   send(s,{...v,code:r.code,host:i===r.seats.findIndex(Boolean),min:r.min})
  })
 }
},16)
server.listen(port,local?'127.0.0.1':'0.0.0.0',()=>console.log('Blame Game   http://localhost:'+port,local?'':addr.map(a=>'http://'+a+':'+port)))



