import {warehouse,colors} from './world.js'
const $=id=>document.getElementById(id),main=$('screen')
const query=new URLSearchParams(location.search)
const esc=v=>String(v).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;')
const time=t=>Math.floor(t/60)+':'+String(t%60).padStart(2,'0')
const cash=n=>(n>0?'+':'')+n
const name=p=>`<i class="dot" style="--c:${colors[p.id]}"></i>${esc(p.name)}${p.bot?' · 机':''}`
const code=()=>query.get('room')?.replace(/[^0-9]/g,'').slice(0,6)||''
const btn=(op,text,cls='',i='')=>`<button class="${cls}" data-op="${op}" data-i="${i}">${text}</button>`
let link,game,me,phase='',film=[],personal=[],noticeTimer,addresses=[],labels=[],audio,muted=false
const keys=new Set()
function toast(text){
 $('notice').textContent=text;clearTimeout(noticeTimer);noticeTimer=setTimeout(()=>$('notice').textContent='',3400)
}
function tone(f=440,ms=.1){
 if(!audio||muted)return
 const o=audio.createOscillator(),g=audio.createGain()
 o.type='triangle';o.frequency.value=f;g.gain.setValueAtTime(.135,audio.currentTime)
 g.gain.exponentialRampToValueAtTime(.001,audio.currentTime+ms);o.connect(g);g.connect(audio.destination);o.start();o.stop(audio.currentTime+ms)
}
document.addEventListener('click',()=>{audio??=new AudioContext();audio.resume();tone(370,.065)},true)
$('sound').onclick=()=>{muted=!muted;$('sound').textContent='音效 '+(muted?'关':'开')}
function manual(){keys.clear();if($('manual').open)$('manual').close();else $('manual').showModal()}
$('help').onclick=$('close').onclick=manual
$('quit').onclick=()=>{
 if(!confirm('离开房间？开工后你的工位将由机器人接管。'))return
 send('leave');sessionStorage.removeItem('shift');location.href=location.pathname
}
function send(op,extra={}){
 if(link?.readyState!==1)return toast('正在连接仓库…')
 link.send(JSON.stringify({op,...extra}))
}
function connect(){
 link=new WebSocket((location.protocol==='https:'?'wss://':'ws://')+location.host)
 link.onopen=()=>{
  const saved=JSON.parse(sessionStorage.getItem('shift')||'null')
  if(saved)send('resume',{code:saved[0],token:saved[1]})
  $('notice').textContent=''
 }
 link.onmessage=e=>{
  const v=JSON.parse(e.data)
  if(v.session){sessionStorage.setItem('shift',JSON.stringify(v.session));return}
  if(v.error){sessionStorage.removeItem('shift');if(game)home();toast(v.error);return}
  if(v.address)addresses=v.address
  if(v.watch!==undefined){
   if(phase==='meeting'){film=v.film;$('which').textContent=game.players[v.watch].name+' 公开的片段'}
   return
  }
  if(v.film)personal=film=v.film
  if(game?.phase==='work'){
   if(v.phase==='work'&&v.news[0]&&v.news[0][0]!==game.news[0]?.[0])
    tone(v.news[0][1].includes('签收')?865:148,.18)
   if(v.left<=5&&v.left!==game.left)tone(510)
  }
  game=v;me=v.players[v.mine.id];update()
 }
 link.onclose=()=>{keys.clear();$('notice').textContent='连接中断，正在重连…';setTimeout(connect,1500)}
}
let world
try{world=warehouse($('game'))}catch(e){console.error(e);toast('3D 引擎启动失败，请打开浏览器硬件加速后刷新。')}
function home(){
 phase='home';game=null;document.body.className=phase;$('quit').hidden=true
 world?.(null,[])
 main.innerHTML=`<div class="start">
 <div class="eyebrow">BLAME GAME &nbsp; / &nbsp; DEPOT 07</div>
 <h1 class="brand">甩锅<span>大会</span></h1>
 <p class="slogan">货要准时到，锅不能我背。</p>
 <div class="stack">
 <input id="nick" maxlength="9" placeholder="你的工牌昵称" value="${esc(localStorage.getItem('nick')||'')}">
 <div class="row"><select id="mode" class="fill"><option value="quick">单日快班 · 3 分钟</option><option value="standard">五日连班 · 约 22 分钟</option><option value="test">新人试岗 · 1 分钟</option></select>
 <select id="min">${[4,5,6,7,8].map(n=>`<option value="${n}">补足 ${n} 人</option>`).join('')}</select></div>
 <label><input id="spy" type="checkbox" checked> 可能混入商业间谍 <small>也可能全员清白</small></label>
 ${btn('create','创建房间 &nbsp; →','primary wide')}
 <div class="row"><input class="fill" id="room" placeholder="朋友的 6 位房号" maxlength="6" value="${code()}">${btn('join','加入房间','pale')}</div>
 <small>4–8 人 · 空位由机器人补齐 · 键鼠操作</small>
 </div></div><span class="foot mono">Nº 07 &nbsp; / &nbsp; 夜班物流</span>`
}
function movement(){
 const has=(...k)=>Number(k.some(v=>keys.has(v)))
 send('keys',{x:has('KeyD','ArrowRight')-has('KeyA','ArrowLeft'),z:has('KeyW','ArrowUp')-has('KeyS','ArrowDown')})
}
window.onkeydown=e=>{
 if(e.target.matches('input,select')||e.isComposing)return
 if(e.code==='KeyH'&&!e.repeat)return manual()
 if(phase!=='work'||$('manual').open||e.repeat)return
 if(['KeyW','KeyA','KeyS','KeyD','ArrowUp','ArrowDown','ArrowLeft','ArrowRight'].includes(e.code)){keys.add(e.code);movement();e.preventDefault()}
 const op={KeyE:'grab',KeyF:'car',Space:'jump',KeyQ:'toss',KeyR:'express',KeyC:'check'}[e.code]
 if(op){send(op);e.preventDefault()}
}
window.onkeyup=e=>{if(keys.delete(e.code)&&phase==='work')movement()}
window.onblur=()=>{keys.clear();if(phase==='work')movement()}
setInterval(()=>{if(keys.size&&phase==='work')movement()},160)
main.onclick=async e=>{
 const b=e.target.closest('[data-op]');if(!b)return
 const {op,i}=b.dataset
 if(op==='create'||op==='join'){
  const nick=$('nick').value.trim();localStorage.setItem('nick',nick)
  send(op,{name:nick,mode:$('mode').value,spy:$('spy').checked,code:$('room').value,min:+$('min').value})
  }else if(op==='own'){
  film=personal;$('which').textContent='我的视角 · 缺帧'
 }else if(op==='copy'){
  try{await navigator.clipboard.writeText($('url').value);toast('邀请已复制')}catch{$('url').select();toast('按 Ctrl+C 复制邀请链接')}
 }else send(op,{i:Number(i)})
}
function header(title,desc){
 return `<header><div><div class="eyebrow">DEPOT 07 &nbsp; / &nbsp; DAY ${game.day} OF ${game.days}</div><h2>${title}</h2><small>${desc}</small></div><time id="clock"></time></header>`
}
function chat(){
 return `<div id="messages" class="scroller"></div><form id="chat"><input id="text" placeholder="说点什么… 回车发送" maxlength="100" autocomplete="off"><button>发送</button></form>`
}
function panel(html,cls=''){
 main.innerHTML=`<article class="sheet ${cls}">${html}</article>`
 if($('chat'))$('chat').onsubmit=e=>{e.preventDefault();if($('text').value.trim())send('chat',{text:$('text').value});$('text').value=''}
}
const task=t=>`${t[0]} <b class="${t[1]>=t[2]?'mint':''}">${t[1]}/${t[2]}${t[1]>=t[2]?' ✓':''}</b>`
const secretLine=()=>game.mine.spy?`<div class="redtext">间谍委托 · 错发 1 件并逃过追责 +750 ${game.mine.wrong?'✓':''}</div>`:''
function build(){
 const g=game
 keys.clear();labels=[];document.body.className=phase;$('quit').hidden=false
 tone(620,.23)
 if(phase==='lobby'){
  const here=['localhost','127.0.0.1'].includes(location.hostname)
  const host=here&&addresses.length?'http://'+addresses[0]+':'+location.port:location.origin
  panel(`<header><div><div class="eyebrow">DEPOT 07 / STAFF ONLY</div><h2>夜班集合</h2></div><div>房间号 <b class="slot">${g.code}</b></div></header>
  <div class="row">${addresses.length>1?`<select id="lan">${addresses.map(a=>`<option>${esc(a)}</option>`).join('')}</select>`:''}<input class="fill" readonly id="url" value="${esc(host)}/?room=${g.code}">${btn('copy','复制邀请')}</div>
  <p class="sub">${here&&!addresses.length?'当前为本机试玩。跨电脑请用联机启动器。':'同一局域网打开邀请链接，填写昵称后加入。建议开语音。'}${addresses.length>1?' 多网卡可切换地址。':''}</p>
  <div class="columns"><section class="tile"><h3 id="staff"></h3><div id="lineup"></div></section>
  <section class="tile"><h3>班前闲聊</h3>${chat()}</section></div>
  <div class="end"><span class="fill">${{quick:'单日快班',test:'新人试岗',standard:'五日连班'}[g.mode]} · ${g.allowSpy?'可能有间谍':'无间谍'} · 补足 ${g.min} 人</span><span id="start"></span></div>`)
 }
 if(phase==='lobby'&&$('lan'))$('lan').onchange=()=>$('url').value='http://'+$('lan').value+':'+location.port+'/?room='+g.code
 if(phase==='brief'){
  panel(header('今日工单 · '+g.policy[0],g.policy[1])+`<div class="columns"><div class="paper"><h3>${name(me)} / ${me.role}</h3><p>公开 +300<br>${task(me.job)}</p>私密 +400<br>${task(g.mine.secret)}${secretLine()}</div>
  <div class="tile"><h3>公司目标 <b>${g.target} 件</b></h3><p>往左拿货，带进右侧对应货口。<br><span class="mint">A 口在上</span> · <span style="color:#c7adff">B 口在下</span></p>
  <p>WASD 移动　E 拿放　Q 扔<br>F 上下叉车　空格跳跃</p><small>转身看清同事，货架挡视线。玻璃和精密件摔后有暗损，按 C 检修。</small></div></div><div class="end" id="ready"></div>`,'narrow')
 }
 if(phase==='work'){
  main.innerHTML=`<div id="tags">${g.players.map(p=>`<div class="tagname ${p.id===me.id?'self':''}" style="--c:${colors[p.id]}">${p.id===me.id?'▼ 你 · ':''}${esc(p.name)}</div>`).join('')}</div>
  <div class="hud"><section id="goal"></section><section><time id="clock"></time><small>第 ${g.day} 天 · ${g.policy[0]}</small></section><section id="tasks"></section></div>
  <div class="hint" id="hint"></div><div class="log" id="log"></div><div class="keys"><kbd>WASD</kbd>移动 <kbd>E</kbd>拿放 <kbd>Q</kbd>投掷 <kbd>C</kbd>检修 <kbd>F</kbd>上下车 <kbd>空格</kbd>跳跃</div>`
  labels=[...$('tags').children]
 }
 if(phase==='meeting'){
  panel(header('甩锅大会',`全天 ${g.case.count} 起事故 · 总损失 ${g.loss}　|　${g.case.count?'最大单笔':'复盘'} ${time(g.case.from)}–${time(g.case.to)} ${g.case.zone} ${g.case.reason} −${g.case.amount}　|　投票追究全天责任`)+`<div class="columns">
  <section><div class="row"><h3 class="fill">监控 <small id="which">我的视角 · 缺帧</small></h3>${btn('own','看我的','mini')}</div><canvas id="tape" width="600" height="290"></canvas>
  <p class="sub">工牌号对应圆点。只录到本人视野，时间从片头算起。</p>
  <h3>你的线索 <small>任选一条公开</small></h3><div id="clues" class="stack">${g.mine.clues.map((c,i)=>btn('share',esc(c),'',i)).join('')}${btn('share','公开我的监控片段','',3)}</div></section>
  <div class="tile"><div class="line">${g.players.map(p=>`<span title="${p.role}">${p.id+1}.${name(p)}</span>`).join('　')}</div>
  <h3>公开证据</h3><div id="board" class="board"></div><hr><h3>自由发言 <small>可以隐瞒、辩解或拉票</small></h3>${chat()}</div></div>
  <div class="end"><span id="extend" class="fill"></span><span id="ready"></span></div>`)
 }
 if(phase==='vote'){
  panel(header('谁该为今天的损失背锅？','追究全天责任。匿名单选，不能投自己。最高票并列或未超过免罚票，全员免罚。')+`<div class="columns">${g.players.filter(p=>p.id!==me.id).map(p=>btn('vote',name(p)+'　'+p.role,'',p.id)).join('')}${btn('vote','证据不足 · 免罚','pale',-1)}</div><p class="end" id="vote"></p>`,'narrow')
 }
 if(phase==='pay'){
  const r=g.summary
  panel(header(r.guilty<0?'全员免罚':esc(g.players[r.guilty].name)+' 背锅！',`免罚 ${r.exempt} 票　·　发货 ${g.sent}/${g.target}　·　运费 ${g.revenue}　·　损失 ${g.loss}　·　每人分成含达标奖 ${cash(r.team)}`)+`<div class="tablebox"><table><tr><th>员工</th><th>签收</th><th>得票</th><th>岗位奖</th><th>私人目标</th><th>私奖</th><th>急单</th><th>罚款</th><th>今日</th><th>累计</th></tr>
  ${g.players.map(p=>{const a=r.rows[p.id];return `<tr class="${p.id===me.id?'self':''}"><td>${name(p)}</td><td>${a.made}</td><td>${a.votes}</td><td>${a.job}</td><td>${a.task}</td><td>${a.secret}</td><td>${cash(a.extra)}</td><td class="redtext">${a.fine}</td><td class="mint">${cash(a.delta)}</td><td>${p.money}</td></tr>`}).join('')}</table></div>
  <div class="columns end"><canvas id="tape" width="600" height="290"></canvas><div><h3>事后复盘 · 当日事故</h3><div class="scroller">${truth(r)}</div></div></div>
  <div class="end" id="ready"></div>`)
 }
 if(phase==='final'){
  const rank=[...g.players].sort((a,b)=>b.money-a.money)
  panel(`<header><div><div class="eyebrow">PAYDAY / DEPOT 07</div><h2>优秀员工 · ${rank.filter(p=>p.money===rank[0].money).map(p=>esc(p.name)).join('、')}</h2></div><div class="stamp">已发薪</div></header>
  <p class="gold">${g.spy<0?'本次查出 0 名商业间谍。全员清白！':'商业间谍是 '+esc(g.players[g.spy].name)+'，秘密佣金 +'+g.players[g.spy].vp+' 已入账。'}</p>
  <table><tr><th>最终排名</th><th>总签收</th><th>背锅天数</th><th>总收入</th></tr>${rank.map((p,i)=>`<tr class="${p.id===me.id?'self':''}"><td>${i+1}　${name(p)}</td><td>${g.history.reduce((n,d)=>n+d.rows[p.id].made,0)}</td><td>${g.history.filter(d=>d.guilty===p.id).length}</td><td class="gold">${p.money}</td></tr>`).join('')}</table>
  <div class="scroller">${g.history.map(r=>`<details><summary>第 ${r.day} 天 · ${r.pass?'达标':'未达标'} · ${r.truth.length} 起事故</summary>${truth(r)}</details>`).join('')}</div>
  <div class="end" id="again"></div>`,'narrow')
 }
}
function truth(r){return r.truth.map(([t,i,d,a])=>`<div class="line">${time(t)}　${name(game.players[i])} ${esc(d)} <span class="redtext">−${a}</span></div>`).join('')||'无事故，今天平安下班。'}
function put(id,html){
 const a=$(id);if(a&&a.innerHTML!==html)a.innerHTML=html
}
function update(){
 const g=game,m=g.mine
 if(phase!==g.phase){phase=g.phase;build()}
 world?.(g,labels)
 put('clock',time(g.left))
 if($('messages')){
  const msg=g.chats.map(([id,text])=>`<div class="line"><strong>${name(g.players[id]||{id,name:'离职员工'})}</strong>　${esc(text)}</div>`).join('')
  if($('messages').dataset.prev!==msg){$('messages').dataset.prev=msg;put('messages',msg);$('messages').scrollTop=99999}
 }
 if($('ready')){
  const humans=g.players.filter(p=>!p.bot)
  const next=phase==='brief'?'开工':phase==='meeting'?'开始投票':g.day===g.days?'最终排名':'下一天'
  put('ready',`<small>全员同意可提前继续　${humans.filter(p=>p.ready).length}/${humans.length}　</small>`+btn('ready',me.ready?'已同意 · 撤回':next,'primary'))
 }
 if(phase==='lobby'){
  put('staff','在岗员工　'+g.players.length+' / 8')
  put('lineup',g.players.map(p=>`<div class="seat">${name(p)}<small>${p.id===0?'房主 ':''}${p.id===me.id?'你':''}</small></div>`).join(''))
  put('start',g.host?btn('start','全员上岗 →','primary'):'等待房主开工')
 }
 if(phase==='work'){
  put('goal',`上次盘点 <b>${g.sent} / ${g.target}</b>　${g.sent>=g.target?'已达标':'达标奖 350'}<div class="meter"><div style="width:${Math.min(100,g.sent/g.target*100)}%"></div></div><small>每 12 秒汇总 · 下班核损</small>`)
  const sprint=m.express
  const rush=m.canRush?'<br><b>R 接急单 · 30 秒各送 A/B +360，失败 −150</b>':sprint?'<br><b>急单 '+(sprint.done?'已完成 +360':sprint.left>0?sprint.left+' 秒 · A '+(sprint.A?'✓':'○')+'　B '+(sprint.B?'✓':'○'):'超时 −150')+'</b>':''
  put('tasks',`${me.role} · ${task(me.job)}<br>私密 · ${task(m.secret)}${secretLine()}${rush}`)
  const b=g.boxes.find(b=>b.id===me.hold)
  const near=g.boxes.filter(b=>b.owner<0).map(b=>[Math.hypot(me.x-b.x,me.z-b.z),b]).sort((a,b)=>a[0]-b[0])[0]
  const desc=b=>['普货','玻璃 · 易碎','油桶 · 易漏','精密 · 易碎','重货'][b.type]+' → '+(b.dock==='A'?'右上 A 口':'右下 B 口')
  put('hint',m.check>0?'原地检修中 · '+m.check.toFixed(1)+' 秒':m.tip?esc(m.tip):b?desc(b)+([1,3].includes(b.type)?'　C 检修 1.6 秒':''):near&&near[0]<(me.car<0?1.65:2.15)?'E 拿起 '+desc(near[1]):me.car>=0?'叉车驾驶中，小心撞人':'← 进货区　·　靠近看面单　·　右上 A / 右下 B')
  put('log',g.news.slice(0,2).map(e=>time(Math.floor(e[0]))+'　'+esc(e[1])).join('<br>'))
 }
 if(phase==='meeting'){
  for(const b of $('clues').children)b.disabled=m.shared
  put('board',g.board.map(([id,t,clip])=>`<div class="line">${name(g.players[id])}　${clip?btn('watch','播放监控','mini',id):esc(t)}</div>`).join('')||'暂无公开证据')
  put('extend',g.extend?'已延长 30 秒':m.extended?'已申请，半数同意即可加时':btn('extend','申请加时 +30s'))
 }
 if(phase==='vote'){
  for(const b of main.querySelectorAll('button'))b.disabled=m.vote!==null
  put('vote',(m.vote===null?'请投票':'已投 '+(m.vote===-1?'免罚':esc(g.players[m.vote].name)))+'　'+g.players.filter(p=>p.voted).length+'/'+g.players.length+' 已提交')
 }
 if(phase==='final')put('again',g.host?btn('again','再来一局 →','primary'):'等待房主再来一局')
}
setInterval(()=>{
 const a=$('tape');if(!a||!film.length)return
 const f=film[Math.floor(performance.now()/200)%film.length],c=a.getContext('2d')
 c.fillStyle='#0b1c2a';c.fillRect(0,0,600,290);c.fillStyle='#2b4760';c.fillRect(114,128,370,35)
 for(const x of [225,400])for(const y of [55,235])c.fillRect(x-38,y-12,76,24)
 c.fillStyle='#158f87';c.fillRect(525,47,70,70);c.fillStyle='#7552a7';c.fillRect(525,173,70,70)
 for(const [x,z] of f.b){c.fillStyle='#dfa16d';c.fillRect(293+x*2.48,138-z*2,14,14)}
 f.p.forEach((v,i)=>{
  if(!v)return
  const [x,z,car,held]=v,X=300+x*2.48,Y=145-z*2
  if(car>=0){c.fillStyle='#ffbe3b';c.fillRect(X-20,Y-18,40,36)}
  c.fillStyle=colors[i];c.beginPath();c.arc(X,Y,14,0,Math.PI*2);c.fill()
  c.fillStyle='#101827';c.font='bold 20px monospace';c.fillText(i+1,X-6,Y+7)
  if(held>=0){c.fillStyle='#ffd490';c.fillRect(X+12,Y-12,12,12)}
 })
 c.font='bold 17px monospace';c.fillStyle='#fff';c.fillText((phase==='meeting'?'● CLIP  +':'● REC   ')+time(Math.floor(f.t)),10,21)
},100)
home();connect()

