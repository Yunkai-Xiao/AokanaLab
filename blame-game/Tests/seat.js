// A playtest seat uses only ordinary player packets. No access to the simulation.
import {existsSync,readFileSync,writeFileSync} from 'node:fs'
import WebSocket from 'ws'
const [code,name,style]=process.argv.slice(2)
const base='Logs/'+name
const ws=new WebSocket('ws://127.0.0.1:4179')
const send=(op,data={})=>ws.send(JSON.stringify({op,...data}))
ws.on('open',()=>send('join',{code,name}))
let target,was,phase,last='',accident=false,command='',lastDump=0
function move(p,x,z){
 const dx=x-p.x,dz=z-p.z
 send('keys',{x:Math.abs(dx)<.26?0:dx,z:Math.abs(dz)<.26?0:dz})
}
ws.on('message',raw=>{
 const s=JSON.parse(raw)
 if(s.error)throw Error(s.error)
 if(!s.phase)return
 const p=s.players[s.mine.id]
 if(s.phase!==phase){phase=s.phase;console.log(phase,p.role,p.job,s.mine.secret,s.mine.spy,s.case,s.mine.clues)}
 const summary={phase,remaining:s.left,me:p.id,role:p.role,job:p.job,mine:s.mine,people:s.players.map(p=>[p.id,p.name,p.role,p.job]),sent:s.sent,target:s.target,loss:s.loss,news:s.news,case:s.case,board:s.board,chats:s.chats,summary:s.summary,spy:s.spy}
 if(Date.now()-lastDump>400||phase==='final'){writeFileSync(base+'.json',JSON.stringify(summary,null,1));lastDump=Date.now()}
 if(existsSync(base+'.cmds')){
  const lines=readFileSync(base+'.cmds','utf8').trim()
  if(lines&&command!==lines){
   command=lines
   for(const act of JSON.parse(lines))send(act.op,act)
  }
 }
 if(phase==='final'){console.log(JSON.stringify(summary));ws.close();return}
 if(phase!=='work')return
 const b=s.boxes.find(b=>b.owner===p.id)
 if(!b){
  if(was){target=null;was=false}
  let box=s.boxes.find(b=>b.id===target&&b.owner<0)
  if(!box){
   const options=s.boxes.filter(b=>b.owner<0&&b.air<=0&&b.x<-7)
   box=options.find(b=>style==='throw'&&!accident?[1,2,3].includes(b.type):b.dock===(p.id%2?'A':'B'))||options[0]
   if(!box){move(p,-9.5,p.id%2?1.9:-1.9);return}
   target=box.id
  }
  if(Math.hypot(box.x-p.x,box.z-p.z)<1.25){send('grab');return}
  move(p,box.x,p.x>-6.5?p.id%2?1.9:-1.9:box.z)
 }else{
  was=true
  if(!accident&&style==='throw'&&p.x>-5&&p.x<-.5){send('toss');accident=true;return}
  const wrong=!s.mine.wrong&&!accident&&(style==='swap'||s.mine.spy)
  const north=(b.dock==='A')!==wrong
  if(s.mine.wrong)accident=true
  move(p,10.5,(north?1:-1)*(p.x<-6.4||p.x>6.4?3.1:2.1))
 }
})


