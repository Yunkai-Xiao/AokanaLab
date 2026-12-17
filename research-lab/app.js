import {metrics,swapAudit} from './metrics.mjs';

const $ = id => document.getElementById(id);
const esc = x => String(x).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;');
const titles = ['对照组','实验组'];
const states = {running:'运行中',done:'已完成',error:'出错',stopped:'已停止',interrupted:'已中断'};
const type = k => k === 'agent' ? 'Agent' : 'LLM';
const date = iso => new Date(iso).toLocaleString('zh-CN',{month:'2-digit',day:'2-digit',hour:'2-digit',minute:'2-digit',hour12:false});
const badge = r => '<span class="'+(r.ok?'ok':'fail')+'">'+esc(r.reason)+'</span>';
const short = id => id.slice(0,6);
let data, current, parent, split, filter = 0, selected, timer;
async function api(path, body) {
  const res = await fetch('/api/'+path,body ? {method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(body)} : {});
  const value = await res.json();
  if (!res.ok) throw Error(value.error);
  return value;
}
function failure(e) { $('content').textContent = e.message + ' · 请刷新页面重试'; }
function historyList() {
  $('count').textContent = data.runs.length;
  $('history').innerHTML = data.runs.map(r => '<button data-id="'+r.id+'" class="'+(selected===r.id?'active':'')+'"><small>'+
    type(r.kind)+' / '+date(r.started)+' · '+(r.status==='running'?'运行中':r.split==='test'?'验证':'探索')+'</small><span>'+esc(r.question)+'</span></button>').join('');
}
async function init(id) {
  data = await api('init');
  $('device').innerHTML = data.models.length ? '<strong>●　本地推理</strong><br>'+esc(data.models.map(m=>m.name).join(', ')) : '模型离线 · 请启动 Ollama 后刷新';
  $('model').innerHTML = data.models.map(m=>'<option>'+esc(m.name)+'</option>').join('');
  if (data.runs.length) return show(id || data.runs.find(r=>r.id===location.hash.slice(1))?.id || data.runs[0].id);
  $('content').innerHTML = '<h1>开始第一个对照实验</h1><p>从工具调用或标签预测开始。编辑两套提示词，在同一组样本上比较结果。</p><button class="primary" id="first">新建实验</button>';
  $('first').onclick = () => edit();
}
async function show(id, poll=false) {
  clearTimeout(timer);
  selected=id;
  if (!poll) filter=0;
  const run=await api('run/'+id);
  const prior=run.config.parent && run.status==='done' ? await api('run/'+run.config.parent) : null;
  if (id!==selected) return;
  current=run;
  if (!poll) history.replaceState(null,'','#'+id);
  data.runs.find(r=>r.id===id).status=run.status;
  historyList();
  render(run,swapAudit(prior,run));
  if (run.status==='running') timer=setTimeout(()=>show(id,true).catch(failure),850);
}
$('history').onclick = e => {
  const id=e.target.closest('button')?.dataset.id;
  if (id) show(id).catch(failure);
};

function results(pairs,c) {
  const {arms,wins,losses,n,delta}=metrics(pairs);
  const alerts=[];
  for (const a of [0,1]) {
    const choices=pairs.map(p=>p[a].answer).filter(Boolean);
    if (choices.length>=3 && new Set(choices).size===1 && new Set(c.rows.map(r=>r.at(-1))).size>1)
      alerts.push(titles[a]+'的 '+choices.length+' 次非空回答全部为 '+esc(choices[0].slice(0,45))+'，需检查固定回答偏差。');
    if (!choices.length) alerts.push(titles[a]+'未给出有效答案。');
  }
  return '<section class="panel"><div class="row"><h2>配对结果</h2><span class="meta">'+wins+' 改善　'+losses+' 退步　'+(n-wins-losses)+' 持平</span></div>'+
    '<div class="stats"><div class="delta"><span>通过率差值</span><strong>'+(delta>0?'+':'')+delta.toFixed(1)+'</strong><small>百分点 · 实验 − 对照</small></div>'+
    '<div><div class="metric"><span>组别</span><span>通过率</span><b>通过 / 总数</b><span>Token / 题</span><span>秒 / 题</span></div>'+
    arms.map((arm,i)=>'<div class="metric"><span>'+titles[i]+'</span><span class="bar"><span class="track"><i style="width:'+arm.rate+'%"></i></span>'+Number(arm.rate.toFixed(1))+'%</span><b>'+arm.passed+' / '+n+'</b><span>'+arm.tokens.toFixed(0)+'</span><span>'+(arm.ms/1000).toFixed(2)+'</span></div>').join('')+
    '</div></div>'+(alerts.length?'<div class="notice"><b>结果提醒　</b>'+alerts.join(' ')+'</div>':'')+'</section>';
}
function render(r,audit) {
  const c=r.config, n=r.pairs.length, total=c.rows.length*c.repeats, busy=r.status==='running';
  const canTest=r.status==='done' && c.split==='dev' && c.guide;
  $('crumb').textContent=type(c.kind)+'　/　'+short(r.id);
  $('actions').innerHTML='<button id="export">导出 JSON</button>'+(busy?'<button id="stop">停止实验</button>':
    (canTest?'<button id="test">换新样本验证</button>':'')+'<button id="fork" class="primary">派生实验 ↗</button>');
  $('export').onclick=()=>{
    const url=URL.createObjectURL(new Blob([JSON.stringify(r,null,2)],{type:'application/json'}));
    const a=document.createElement('a'); a.href=url; a.download='experiment-'+r.id+'.json'; a.click();
    setTimeout(()=>URL.revokeObjectURL(url),1000);
  };
  if (busy) $('stop').onclick=()=>api('stop',{id:r.id}).catch(failure);
  else {
    $('fork').onclick=()=>edit(c);
    if (canTest) $('test').onclick=()=>edit(c,true);
  }
  const expanded=$('protocol')?.open && $('protocol').dataset.id===r.id;
  $('content').innerHTML='<div class="eyebrow"><span class="tag">'+states[r.status]+'</span>'+
    (c.split==='dev'?'探索集':'验证集')+'　/　'+date(r.started)+(c.parent?'<button class="link" id="parent">↖ 来源 '+short(c.parent)+'</button>':'')+'</div>'+
    '<h1>'+esc(c.question)+'</h1><div class="meta">'+esc(c.model)+'　·　'+c.rows.length+' 道题 × '+c.repeats+' 轮　·　每组最多 '+c.turns+' 步 / 题　·　'+n+' / '+total+' 对</div>'+
    (busy?'<progress value="'+n+'" max="'+total+'"></progress>':'')+
    (r.error?'<p>'+esc(r.error)+'</p>':'')+
    (n?results(r.pairs,c):'<p>尚无完整配对。</p>')+
    (audit?'<section class="panel pad"><h2>位置互换检查</h2><p>与来源实验按题目、种子配对。交换记录后，若仍选中同一份记录，选项字母应随之改变。</p>'+
      audit.map(({matched,changed},i)=>'<b>'+titles[i]+'</b>　'+(matched?changed+' / '+matched+' 次改选':'没有两轮都完成选择的样本')).join('　·　')+'</section>':'')+
    '<details id="protocol" data-id="'+r.id+'" '+(expanded?'open':'')+'><summary>实验设置与评分规则</summary><div class="cols">'+
    c.prompts.map((p,i)=>'<div><b>'+titles[i]+'</b><pre>'+esc(p)+'</pre>'+(c.guide?.[i]?'每轮附加动作提示':'无动作提示')+'</div>').join('')+
    '</div><p>共同指令　'+esc(c.rule)+'</p><p>'+(c.kind==='agent'?'需分别读取两份模拟记录并选中正确答案。每轮只允许一条命令。动作提示依次建议读取 A、B，再重述任务要求选择。':'去除首尾空白后，需与标准答案完全一致。')+
    ' 按种子配对，交替先后顺序。Token 含输入和输出，耗时含本地加载。重复轮次不增加独立题数。</p>'+
    '<p>温度 '+c.options.temperature+'　种子 42–'+(41+c.repeats)+'　Ollama '+esc(r.version)+'　模型 '+short(r.digest)+'　数据 '+short(c.hash)+'　引擎 '+short(r.engine)+'</p></details>'+
    (n?'<section class="panel"><div class="row"><h2>逐题对照</h2><div class="tabs" id="filters"></div></div><table><thead><tr><th>题 / 轮</th><th>任务</th><th>对照组</th><th>实验组</th><th>轨迹</th></tr></thead><tbody id="pairs"></tbody></table></section>':'');
  if (c.parent) $('parent').onclick=()=>show(c.parent).catch(failure);
  if (n) table();
}
function table(){
  $('filters').innerHTML=['全部','改善','退步','实验组失败'].map((x,i)=>'<button class="'+(filter===i?'active':'')+'" data-filter="'+i+'">'+x+'</button>').join('');
  $('filters').onclick=e=>{if(e.target.dataset.filter){filter=+e.target.dataset.filter;table();}};
  $('pairs').innerHTML=current.pairs.map(([a,b],i)=>{
    if (![true,!a.ok&&b.ok,a.ok&&!b.ok,!b.ok][filter]) return '';
    return '<tr><td>'+(a.index+1)+' / '+(a.seed-41)+'</td><td>'+esc(current.config.rows[a.index][0])+'</td><td>'+badge(a)+'</td><td>'+badge(b)+'</td><td><button class="link" data-i="'+i+'">查看</button></td></tr>';
  }).join('') || '<tr><td colspan="5">没有匹配的样本</td></tr>';
  $('pairs').onclick=e=>{
    if (e.target.dataset.i===undefined) return;
    const pair=current.pairs[e.target.dataset.i], row=current.config.rows[pair[0].index];
    $('detail').innerHTML='<h3>'+esc(row[0])+'</h3><p>种子 '+pair[0].seed+'　·　答案 '+esc(row.at(-1))+'</p>'+
      (row.length===4?'<pre>A　'+esc(row[1])+'\nB　'+esc(row[2])+'</pre>':'')+
      '<div class="cols">'+pair.map(r=>'<div><b>'+titles[r.arm]+'　</b>'+badge(r)+'<p>'+r.tokens+' tokens · '+r.ms+' ms</p>'+
      r.trace.map((t,i)=>'<small>STEP 0'+(i+1)+' / '+t.ms+' ms</small>'+(t.hint?'<p>提示　'+esc(t.hint)+'</p>':'')+
      '<pre>'+esc(t.text || '（空输出）')+'</pre>'+(t.observation?'<p>工具返回　'+esc(t.observation)+'</p>':'')).join('')+'</div>').join('')+'</div>';
    $('trace').showModal();
  };
}
const stringify=rows=>'[\n'+rows.map(r=>'  '+JSON.stringify(r)).join(',\n')+'\n]';
function fill(c) {
  const agent=$('kind').value==='agent';
  $('question').value=c.question;
  $('a').value=c.prompts[0]; $('b').value=c.prompts[1];
  $('ga').checked=!!c.guide?.[0]; $('gb').checked=!!c.guide?.[1];
  for(const el of document.querySelectorAll('.guide')) el.hidden=!agent;
  $('swap').hidden=!agent || split==='test';
  $('rows').value=split==='test'?'[]':stringify(c.rows);
  $('rule').textContent='共同指令　'+data.templates[$('kind').value].rule;
  $('help').textContent=(agent?'每行填入问题、记录 A、记录 B、正确选项 A 或 B。先读两条记录再选择才得分。':'每行填入问题和标准答案，按原文精确匹配。')+
    (split==='test'?' 请提供与来源实验不同的新问题。':' 最多 40 行。');
  budget();
}
function edit(c,validate=false) {
  parent=c?current.id:null;
  split=validate?'test':'dev';
  $('kind').value=c?.kind || 'agent';
  $('kind').disabled=!!c;
  $('model').value=c?.model || data.models[0]?.name || '';
  $('repeats').value=c?.repeats || 1;
  for (const id of ['question','model','repeats','a','b','ga','gb']) $(id).disabled=validate;
  $('formTitle').textContent=validate?'验证 · 固定参数':c?'派生实验':'新建实验';
  $('warning').textContent=$('model').value?'':'本地模型不可用。请启动 Ollama 并刷新。';
  fill(c || data.templates.agent);
  $('editor').showModal();
}
function budget() {
  try {
    const n=JSON.parse($('rows').value).length*Number($('repeats').value)*2*($('kind').value==='agent'?3:1);
    $('budget').textContent='最多 '+n+' 次本地推理，单次输出上限 48 tokens。';
  } catch { $('budget').textContent='请检查 JSON 格式'; }
}
$('new').onclick=()=>edit();
$('kind').onchange=()=>fill(data.templates[$('kind').value]);
$('rows').oninput=budget; $('repeats').onchange=budget;
$('swap').onclick=()=>{
  try {
    const rows=JSON.parse($('rows').value);
    if (!rows.every(r=>r.length===4 && ['A','B'].includes(r[3]))) throw Error();
    $('rows').value=stringify(rows.map(([q,a,b,key])=>[q,b,a,key==='A'?'B':'A']));
    $('warning').textContent='记录顺序和答案已交换。';
  } catch { $('warning').textContent='检查样本格式后再互换。'; }
};
for(const el of document.querySelectorAll('.close')) el.onclick=()=>el.closest('dialog').close();
$('form').onsubmit=async e=>{
  e.preventDefault();
  $('run').disabled=true;
  try {
    const {id}=await api('start',{parent,split,kind:$('kind').value,question:$('question').value,
      prompts:[$('a').value,$('b').value],guide:[$('ga').checked,$('gb').checked],
      model:$('model').value,repeats:Number($('repeats').value),rows:JSON.parse($('rows').value)});
    $('editor').close();
    await init(id);
  } catch(e){$('warning').textContent=e instanceof SyntaxError?'样本格式错误，请用双引号包住每段文字。':e.message;}
  finally{$('run').disabled=false;}
};
window.onhashchange=()=>{
  const id=location.hash.slice(1);
  if(data?.runs.some(r=>r.id===id)) show(id).catch(failure);
};
init().catch(failure);
