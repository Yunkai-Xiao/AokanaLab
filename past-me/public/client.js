import {createWorld} from './world.js'
import {colors} from './armor.js'
const $=id=>document.getElementById(id),screen=$('screen')
const esc=v=>String(v).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;')
const pad=n=>String(n).padStart(2,'0')
const roomCode=new URLSearchParams(location.search).get('room')?.replace(/[^0-9]/g,'').slice(0,6)
const put=(id,text)=>{const el=$(id);if(el&&el.innerHTML!==text)el.innerHTML=text}
let ws,scene,s,mode,quick=false,notice,addresses=[],waiting=false
let sound=true,audio,feed=[],heard=0,lastSec,previous=''
const keys=new Set()
function tone(start,end,duration=.18,volume=.1,type='sine'){
 if(!sound||!audio)return
 const osc=audio.createOscillator(),amp=audio.createGain(),at=audio.currentTime
 osc.type=type;osc.frequency.setValueAtTime(start,at);osc.frequency.exponentialRampToValueAtTime(end,at+duration)
 amp.gain.setValueAtTime(.0001,at);amp.gain.linearRampToValueAtTime(volume,at+.008);amp.gain.exponentialRampToValueAtTime(.0001,at+duration)
 osc.connect(amp);amp.connect(audio.destination);osc.start();osc.stop(at+duration)
}
function chime(n){
 for(let k=0;k<3;k++)setTimeout(()=>tone(n*[1,1.25,1.5][k],n*[1,1.25,1.5][k],.48,.075),k*88)
}
function show(text){
 $('notice').textContent=text;clearTimeout(notice)
 notice=setTimeout(()=>$('notice').textContent='',3800)
}
function phase(m){mode=m;document.body.className=m;$('exit').hidden=!s}
function home(join=false){
 s=null;quick=false;waiting=false;keys.clear();heard=0;feed=[];previous=''
 phase('home');scene?.(null)
 screen.innerHTML=`<section class="launch"><div class="eyebrow">TEMPORAL ARENA　 /　 01</div>
 <h1 aria-label="上一局的我" data-title="上一局的我">上一局的我</h1>
 <p>抢走核心，带回你的光圈。<br><strong>20 秒后，过去的你也会加入战斗。</strong></p>
 <div class="controls">
 <div class="row"><input class="fill" id="nick" maxlength="9" aria-label="代号" placeholder="你的代号" value="${esc(localStorage.getItem('pilot')||'')}"><select class="fit" id="size" aria-label="参赛人数">${[4,5,6,7,8].map(n=>`<option value="${n}">${n} 人场</option>`).join('')}</select></div>
 ${join?`<div class="row"><input id="code" placeholder="六位房号" inputmode="numeric" maxlength="6" value="${roomCode||''}"><button data-do="enter" class="hot">加入 <span>→</span></button></div><button data-do="home">返回</button>`:`<button class="hot" data-do="quick">立即开战 <span>↗</span></button>
 <div class="row"><button data-do="host">创建房间</button><button data-do="join">加入房间</button></div>`}
 <small class="note">4–8 人　 /　 空位自动补齐　 /　 键盘操作</small>
 </div></section><div class="location"><i></i>上层环港　·　暮色<br><span class="tiny">HALO STATION　//　19:42</span></div>`
}
function send(op,extra={}){
 if(ws?.readyState!==1){show('正在连接竞技场…');return false}
 ws.send(JSON.stringify({op,...extra}));return true
}
function connect(){
 ws=new WebSocket((location.protocol==='https:'?'wss://':'ws://')+location.host)
 ws.onopen=()=>{
  const save=JSON.parse(sessionStorage.getItem('trace')||'null')
  $('notice').textContent=''
  if(save)send('resume',{code:save[0],token:save[1]})
 }
 ws.onclose=()=>{keys.clear();waiting=false;$('notice').textContent='连接中断 · 正在重连';setTimeout(connect,1400)}
 ws.onmessage=event=>{
  const v=JSON.parse(event.data)
  if(v.error){
   sessionStorage.removeItem('trace');waiting=false;quick=false
   if(s)home();show(v.error);return
  }
  if(v.session){sessionStorage.setItem('trace',JSON.stringify(v.session));return}
  if(v.address)addresses=v.address
  if(quick&&v.phase==='lobby'&&v.host){quick=false;send('start');return}
  if(!s&&!waiting&&!sessionStorage.getItem('trace'))return
  s=v;waiting=false
  scene?.(s);update()
 }
}
function lobby(){
 const here=['127.0.0.1','localhost'].includes(location.hostname)
 const url=(here&&addresses.length?'http://'+addresses[0]+':'+location.port:location.origin)+'/?room='+s.code
 screen.innerHTML=`<section class="panel"><div class="eyebrow">AFTERIMAGE　 /　 SESSION</div>
 <div class="row"><h2 class="fill">集结区</h2><span class="code fit">${s.code}</span></div>
 <div class="row">${addresses.length>1?`<select class="fit" id="ip">${addresses.map(ip=>`<option>${esc(ip)}</option>`).join('')}</select>`:''}<input id="url" class="fill" readonly value="${esc(url)}"><button class="fit" data-do="copy">复制邀请</button></div>
 <small>${here&&!addresses.length?'当前是本机试玩。用 Start-LAN.cmd 邀请局域网朋友。':'把链接发给同一局域网的朋友。多网卡时可选择对方能访问的地址。'}</small>
 <div id="roster" class="roster"></div>
 <p>5 轮 × 20 秒　·　空格震开　·　Shift 冲刺</p>
 <div id="start"></div></section>`
 if($('ip'))$('ip').onchange=()=>$('url').value='http://'+$('ip').value+':'+location.port+'/?room='+s.code
}
function play(){
 screen.innerHTML='<div id="top"></div><div id="rank"></div><div id="skills"></div><div id="objective"></div><div id="overlay"></div><div id="feed"></div>'
}
function results(rank){
 const champ=rank.filter(p=>p.score===rank[0].score).map(p=>esc(p.name)).join('、')
 screen.innerHTML=`<section class="panel"><div class="eyebrow">END OF LOOP　 /　 05</div><h2>${rank[0].score?champ+' 赢得了时间线':'无人得分 · 平局'}</h2>
 <p>五轮结束。过去的你击中了现在的你 <b>${s.players[s.me].own}</b> 次。</p>
 <div style="overflow:auto"><table style="width:100%"><thead><tr><th>选手</th>${[1,2,3,4,5].map(n=>`<th>R${n}</th>`).join('')}<th>送回</th><th>击中自己</th><th>总分</th></tr></thead>
 <tbody>${rank.map(p=>`<tr class="${p.id===s.me?'self':''}"><td><span style="color:${colors[p.id]}">◆</span>　${esc(p.name)}</td>${s.recap.map(a=>`<td>${a[p.id]}</td>`).join('')}<td>${p.banks}</td><td>${p.own}</td><td><b>${p.score}</b></td></tr>`).join('')}</tbody></table></div>
 <div id="again"></div><button data-do="leave">回到主界面</button></section>`
}
function skill(k,title,time,max){
 return `<div class="skill"><kbd>${k}</kbd>${title}<em>${time>0?time.toFixed(1):'就绪'}</em><i style="width:${Math.max(0,1-time/max)*100}%"></i></div>`
}
function update(){
 const rank=[...s.players].sort((a,b)=>b.score-a.score)
 const phaseName=['lobby','final'].includes(s.phase)?s.phase:'play'
 if(phaseName!==mode){
  phase(phaseName);keys.clear()
  if(mode==='lobby')lobby()
  if(mode==='play')play()
  if(mode==='final'){results(rank);chime(392)}
 }
 if(s.phase==='lobby'){
  heard=0
  put('roster',Array.from({length:Math.max(s.players.length,s.min)},(_,i)=>{
   const p=s.players[i]
   return `<div class="pilot" style="--c:${colors[i]}">${pad(i+1)}　${p?esc(p.name):'待加入'}<small>${p?i===0?'房主':i===s.me?'你':'已连接':'自动补位'}</small></div>`
  }).join(''))
  put('start',s.host?'<button class="hot" data-do="start">开始比赛 <span>→</span></button>':'等待房主开始')
  return
 }
 if(s.phase==='final'){
  put('again',s.host?'<button class="hot" data-do="again">再来一局 <span>→</span></button>':'等待房主重开')
  return
 }
 if(previous!==s.phase){feed=[];lastSec=0;if(s.phase==='run')chime(261.63)}
 previous=s.phase
 document.body.classList.toggle('rewind',s.phase==='break')
 const me=s.players[s.me],sec=Math.ceil(s.left),running=s.phase==='run'
 if(lastSec!==sec&&(s.phase==='count'||running&&sec<=3))tone(820,440,.14)
 lastSec=sec
 for(const e of s.events){
  if(e.n<=heard)continue
  heard=e.n
  const own=e.id===s.me,who=own?'你':esc(s.players[e.id].name)
  let text=''
  if(e.kind==='pulse')tone(e.past?165:220,40,.28,own?.19:.046,'triangle')
  if(e.kind==='dash'&&own)tone(86,640,.16,.09)
  if(e.kind==='hit'&&e.victim===s.me){
   tone(108,26,.32,.26,'triangle')
   text=e.id===s.me?`第 ${e.past} 轮的你　击中了你`:`${who}${e.past?' 的残影':''}　击中你`
  }
  if(e.kind==='take'&&own)tone(392,880,.2)
  if(e.kind==='bank'){text=who+'　送回核心　+10';chime(own?523:294)}
  if(text)feed.unshift([s.t,text])
 }
 put('feed',feed.filter(([t])=>s.t-t<108).slice(0,3).map(([,t])=>`<div>${t}</div>`).join(''))
 put('rank','<div class="tiny">SCORE　/　总分</div>'+rank.map(p=>`<div class="pilot ${p.id===s.me?'self':''}" style="--c:${colors[p.id]}"><span>${esc(p.name)}${p.id===s.me?' · 你':''}</span><strong>${p.score}</strong></div>`).join(''))
 put('top',`<div><small>轮次</small><span class="num">${pad(s.round)}/05</span></div><div class="time" style="color:${sec<5&&running?'#ff7844':'white'}">00:${pad(running?sec:s.phase==='break'?Math.floor(20*(1-s.left/3)):20)}</div><div><small>残影</small><span class="num">${pad((s.round-1)*s.players.length)}</span></div>`)
 put('skills',skill('空格','震开',me.cd,1.95)+skill('Shift','冲刺',me.boost,2.45))
 const owner=s.players[s.core.owner]
 put('objective',`<strong>${owner?owner===me?'沿虚线带回 HOME':esc(owner.name)+' 持有核心':s.core.cool?'核心重置中':'抢夺金色核心'}</strong><small>${owner&&owner!==me?'靠近后按空格抢夺':'持有 +1 / 秒　送回 +10'}</small>`)
 const tip=s.round===1?'WASD 移动　·　碰到金色核心，带回你的光圈':'虚线圈即将爆发　·　橙色是过去的你'
 put('overlay',running?'':s.phase==='count'?`<h2>${s.round===1&&sec===4?'抢到核心，带回家':pad(sec)}</h2><p>${tip}</p>`:`<h2>◀◀　时间回卷　+${s.recap.at(-1)[s.me]}</h2><p>下一轮，${s.round*s.players.length} 道残影将重演过去的攻击。</p>`)
}
function audioOn(){audio??=new AudioContext();audio.resume()}
function manual(){keys.clear();if($('help').open)$('help').close();else $('help').showModal()}
$('how').onclick=$('ok').onclick=manual
$('audio').onclick=()=>{audioOn();sound=!sound;$('audio').textContent='音效　'+(sound?'开':'关');tone(440,770)}
function leave(){
 if(mode==='play'&&!confirm('离开比赛？机器人会接手你的角色。'))return
 send('leave');sessionStorage.removeItem('trace');home()
}
$('exit').onclick=leave
screen.onclick=async e=>{
 const b=e.target.closest('button');if(!b)return
 audioOn();tone(400,680,.11)
 const op=b.dataset.do
 if($('nick'))localStorage.setItem('pilot',$('nick').value.trim())
 if(op==='join'||op==='home')return home(op==='join')
 if(op==='leave')return leave()
 if(op==='copy'){
  try{await navigator.clipboard.writeText($('url').value);show('邀请已复制')}catch{$('url').select();show('按 Ctrl+C 复制链接')}
  return
 }
 if(['quick','host','enter'].includes(op)){
  if(waiting)return
  quick=op==='quick'
  waiting=send(op==='enter'?'join':'create',{name:$('nick').value.trim(),code:$('code')?.value,min:+$('size').value})
 }else send(op)
}
function move(){
 const down=(a,b)=>Number(keys.has(a)||keys.has(b))
 send('keys',{x:down('KeyD','ArrowRight')-down('KeyA','ArrowLeft'),z:down('KeyW','ArrowUp')-down('KeyS','ArrowDown')})
}
window.onkeydown=e=>{
 if(e.isComposing||e.target.matches('input,select')||e.repeat)return
 if(e.code==='KeyH')return manual()
 if(mode!=='play'||$('help').open)return
 if(e.code==='Space'){e.preventDefault();send('pulse')}
 else if(e.code.startsWith('Shift'))send('dash')
 else if(['KeyW','KeyA','KeyS','KeyD','ArrowLeft','ArrowRight','ArrowDown','ArrowUp'].includes(e.code)){
  keys.add(e.code);move();e.preventDefault()
 }
}
window.onkeyup=e=>{if(keys.delete(e.code)&&mode==='play')move()}
window.onblur=()=>{keys.clear();if(mode==='play')move()}
setInterval(()=>{if(keys.size&&mode==='play')move()},120)
try{scene=createWorld($('stage'),$('fx'));home(!!roomCode);connect();$('loading').remove()}
catch(error){console.error(error);$('loading').textContent='启动失败 · 请用启用了硬件加速的 Chrome 或 Edge 打开'}
