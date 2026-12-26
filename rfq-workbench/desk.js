import {seed,unpack64,ingest,mappedRows,assignHeaders,suggest,bindMeasurements,freshLine,labels,issues,stateOf,comparisons,mm,buyerDraft,dimLabels} from './intake.js';
import {exportBook} from './export.js';
const $=s=>document.querySelector(s),esc=x=>String(x??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'})[c]);
let s=null,index=0,view='lines',message=0,incoming=null,draft=null,busy=false,filter='All lines';
const r=()=>s?.rows[index];
const btn=(act,text,primary=false,disabled=false)=>'<button data-act="'+act+'" '+(primary?'class="primary" ':'')+(disabled?'disabled':'')+'>'+esc(text)+'</button>';
const opt=(val,text,selected)=>'<option value="'+esc(val)+'" '+(selected?'selected':'')+'>'+esc(text)+'</option>';
function notify(msg='',error=false){$('#notice').textContent=msg;$('#notice').className='notice'+(error?' error':'')}
function dialog(title,html){$('#dt').textContent=title;$('#modal').innerHTML=html+'<p class="formmsg" role="status" id="formmsg"></p>';if(!$('#dialog').open)$('#dialog').showModal()}
function close(){$('#dialog').close()}
function log(t){s.activity.push(t);draft=null}
function save(name,b){const url=URL.createObjectURL(b),a=document.createElement('a');a.href=url;a.download=name;a.click();setTimeout(()=>URL.revokeObjectURL(url),3000)}
function tag(x){const st=stateOf(x);return '<span class="pill '+(st==='Dimension conflict'?'bad':st==='On hold'?'warn':st==='Needs review'?'done':'ok')+'">'+st+'</span>'}
function loadCase(pool){s=pool;index=0;view='lines';filter='All lines';message=0;incoming=null;draft=null;render();notify(pool.rows.length+' quote lines read. Review the source evidence before release.')}
async function receive(bytes){
 if(busy)return;busy=true;notify('Reading email and attachments…');
 try{const pack=await ingest(bytes),m=pack.mail[0];if(!s){loadCase(pack);return}
 if(s.mail.some(x=>x.id===m.id)){notify('This message is already recorded.');return}
 incoming=pack;const matches=s.mail.some(x=>m.reply===x.id||m.refs.includes(x.id));
 dialog(matches?'Review incoming reply':'Choose how to file this email','<p><b>'+esc(m.subject)+'</b><br>'+esc(m.from)+'</p><p class="bodycopy">'+esc(m.body)+'</p><p>'+pack.files.length+' files read. '+(matches?'The message references this case.':'Thread references do not establish a match.')+'</p><div class="btns">'+btn('new','Open as new case')+btn('append','Attach to this case',matches)+btn('close','Cancel')+'</div><small>Opening a new case replaces the current session. Attaching a reply retains prior sources and returns lines to review.</small>');notify('Choose how to file the incoming email.');
 }catch(e){notify(e.message,true)}finally{busy=false}
}
function append(){
 const n=incoming,m=n.mail[0],seq=s.mail.length+1;for(const f of n.files)f.path='Message '+seq+' / '+f.path;
 s.mail.push(m);for(const k of ['files','pdfs','cads','sheets','errors'])s[k].push(...n[k]);
 const affected=s.rows.filter(x=>x.part&&m.body.toLowerCase().includes(x.part.toLowerCase()));
 for(const x of (affected.length&&!n.sheets.length?affected:s.rows)){x.reviewed=false;x.released=false;
 const replacement=suggest(x,{pdfs:n.pdfs,cads:n.cads,rows:[]});
 if(replacement.cad){log(x.part+' · replacement profile '+(x.cad?.file.path||'unassigned')+' → '+replacement.cad.file.path);x.cad=replacement.cad;}
 if(replacement.pdf){log(x.part+' · replacement drawing '+replacement.pdf.file.path);x.pdf=replacement.pdf;}
 bindMeasurements(s,x);
 }
 log('Attached message '+seq+': '+m.subject+'. Affected line decisions returned to review.');incoming=null;close();message=seq-1;view='mail';render();notify('Reply retained. Update affected fields and select any superseding drawings in line review.');
}
function render(){
 const m=s?.mail[0];$('#who').textContent=m?(m.sender||m.from)+' · '+(s.ref||'Reference unconfirmed'):'Local estimating';
 $('#title').textContent=m?.subject||'Incoming quotations';$('#meta').innerHTML=m?'<span>Quote due <b>'+esc(s.due||'Unconfirmed')+'</b></span><span>Pickup / delivery <b>'+esc(s.pickup||'Unconfirmed')+'</b></span>'+btn('case','Edit case fields'):'';
 $('#thread').innerHTML=s?s.mail.map((m,i)=>'<button class="mail-card" data-msg="'+i+'"><strong>'+esc(m.sender||m.from)+'</strong><span>'+esc(m.subject)+'</span></button>').join(''):'<p class="muted">No inquiry loaded.</p>';
 $('#tools').innerHTML=s?btn('export','Export Excel',false,!s.rows.length)+btn('draft','Draft buyer email',true):'';
 $('#tabs').innerHTML=s?['lines','mail','history'].map((v,i)=>'<button data-view="'+v+'" class="tab" aria-current="'+(view===v)+'">'+['Quote lines','Source mail & files','Activity'][i]+'</button>').join(''):'';
 if(!s){$('#work').innerHTML='<section class="panel empty"><div class="cap">Shared inbox</div><h2>Open an inquiry</h2><p>Import a buyer email with its workbook and drawings. Review uncertain fields and compare the PDF with the cutting profile before releasing a line to costing.</p><div class="btns">'+btn('import','Choose .eml file',true)+btn('sample','Try a sample')+'</div></section>';return}
 if(view==='mail'){
 const m=s.mail[message];$('#work').innerHTML='<section class="panel mail-body"><div class="rline"><h2>'+esc(m.subject)+'</h2>'+btn('raw','Download email')+'</div><p class="subline">'+esc(m.from)+' · '+esc(m.date)+'</p><div class="filters">'+s.mail.map((v,i)=>'<button data-msg="'+i+'">Message '+(i+1)+'</button>').join('')+'</div><p class="bodycopy">'+esc(m.body||'(No readable body)')+'</p><h3>Case attachments</h3><div class="filelist">'+s.files.map((f,i)=>'<button data-file="'+i+'">'+esc(f.path)+' ↓</button>').join('')+'</div>'+s.errors.map(t=>'<p class="alertline">'+esc(t)+'</p>').join('')+'</section>';return;}
 if(view==='history'){$('#work').innerHTML='<section class="panel mail-body"><h2>Processing history</h2>'+s.activity.map((t,i)=>'<div class="event"><span>'+String(i+1).padStart(2,'0')+'</span><span style="grid-column:span 2">'+esc(t)+'</span></div>').join('')+'</section>';return;}
 const visible=s.rows.map((x,i)=>({x,i})).filter(({x})=>filter==='All lines'||issues(x).length);
 if(visible.length&&!visible.some(v=>v.i===index))index=visible[0].i;
 const tr=visible.map(({x,i})=>'<tr class="'+(index===i?'selected':'')+'"><td><button class="part-btn" data-row="'+i+'">'+esc(x.part||'Unidentified line '+(i+1))+'<span>'+esc(x.name)+'</span></button></td><td>'+esc(x.qty||'—')+'</td><td>'+esc(x.material||'—')+'</td><td>'+tag(x)+'</td></tr>').join('');
 $('#work').innerHTML='<section class="panel"><div class="phead"><h2>Estimate intake</h2><div class="counts">'+s.rows.length+' lines · '+s.rows.filter(x=>x.released&&!issues(x).length).length+' queued</div></div><div class="filters">'+['All lines','Needs attention'].map(f=>'<button data-filter="'+f+'" class="'+(f===filter?'on':'')+'">'+f+'</button>').join('')+btn('map','Map columns')+btn('add','Add line')+'</div><div class="tablebox"><table><thead><tr><th>Part / description</th><th>Quantities (ea)</th><th>Material</th><th>Decision</th></tr></thead><tbody>'+tr+'</tbody></table></div>'+(!visible.length?'<p class="mail-body">'+(s.rows.length?'No open lines in this view.':'Select a worksheet and map its columns, or enter a line from the email.')+'</p>':'')+'</section>';
 if(!visible.length)return;
 const x=r(),probs=issues(x),checks=comparisons(x);
 $('#work').insertAdjacentHTML('beforeend','<section class="panel"><div class="phead"><div><div class="cap">Source & decision</div><h2>'+esc(x.part||'Unidentified line')+' · '+esc(x.name||'Description unconfirmed')+'</h2></div>'+tag(x)+'</div><div class="review-body stack"><p class="subline">'+esc(x.source)+'</p><p>'+esc(x.raw||'Manually entered line')+'</p><div class="evid">'+['pdf','cad'].map((k,i)=>{const d=x[k];return '<div><button data-proof="'+k+'" '+(!d?'disabled':'')+'>'+esc(d?(i?d.file.name:d.file.name+' · p.'+d.page):'Unassigned '+k.toUpperCase())+'</button>'+(d?'<canvas id="c-'+k+'" aria-label="'+k.toUpperCase()+' preview"></canvas>':'')+'</div>'}).join('')+'</div><div class="dims">'+checks.map(c=>'<div class="check '+(c.result==='Conflict'?'conflict':'')+'"><b>'+esc(c.label)+'</b> · PDF '+(c.a!=null?mm(c.a):'unknown')+' / DXF '+(c.b!=null?mm(c.b):'unknown')+' mm · <strong>'+c.result+'</strong><div class="subline">'+esc(c.source)+'</div></div>').join('')+'</div><p class="subline">Revision evidence · Order '+esc(x.orderRev||'unmarked')+' · PDF '+esc(x.pdf?.rev||'unmarked')+' · DXF text '+esc(x.cad?.tag||'unmarked')+' · DXF filename '+esc(x.cad?.filenameRev||'unmarked')+'</p>'+(probs.length?'<ul class="issue-list">'+probs.map(p=>'<li>'+esc(p.msg)+'</li>').join('')+'</ul>':'')+'<div class="btns">'+btn('edit','Review fields & files',true)+btn('measure','Record measurement')+btn('release',x.released?'Queued for costing':'Release to costing',false,!!probs.length||x.released)+'</div></div></section>');
 if(x.pdf)paintPDF($('#c-pdf'),x.pdf);if(x.cad)paintCAD($('#c-cad'),x.cad);
}
async function paintPDF(canvas,d){try{const p=await d.doc.getPage(d.page),vp=p.getViewport({scale:Math.min(1.4,800/p.getViewport({scale:1}).width)});canvas.width=vp.width;canvas.height=vp.height;await p.render({canvasContext:canvas.getContext('2d'),viewport:vp}).promise}catch(e){notify('Preview unavailable. Download the original: '+e.message,true)}}
function paintCAD(canvas,d){const W=800,H=470;canvas.width=W;canvas.height=H;const ctx=canvas.getContext('2d');ctx.fillStyle='#193544';ctx.fillRect(0,0,W,H);if(!d.bounds)return;const [a,b,c,e]=d.bounds,k=Math.min(705/(c-a||1),380/(e-b||1));ctx.strokeStyle='#a6e7d6';ctx.lineWidth=1.7;
 for(const path of d.paths){ctx.beginPath();path.forEach(([x,y],i)=>{const X=400+(x-(a+c)/2)*k,Y=225-(y-(b+e)/2)*k;if(i)ctx.lineTo(X,Y);else ctx.moveTo(X,Y)});ctx.stroke()}
 ctx.fillStyle='#dfebf1';ctx.font='16px monospace';ctx.fillText(d.unknown.length?'Partial preview · inspect source in CAD':d.scale?'Model space · '+d.paths.length+' paths':'Drawing units unconfirmed',20,449);}
const inp=(id,title,value,extra='')=>'<label class="field">'+esc(title)+'<input id="'+id+'" value="'+esc(value)+'" '+extra+'></label>';
function edit(){
 const x=r();const picker=(k,items,title)=>'<label class="field">'+title+'<select id="pick-'+k+'">'+opt('','Choose source',!x[k])+items.map((v,i)=>opt(i,v.file.path+(v.page?' · page '+v.page:''),x[k]===v)).join('')+'</select></label>';
 dialog('Review line fields & files','<p class="subline">'+esc(x.source)+'</p><p>'+esc(x.raw)+'</p><div class="fields">'+Object.entries(labels).map(([k,t])=>inp('f-'+k,t,x[k])).join('')+inp('f-qty','Quantity breaks (ea, separated by /)',x.qty)+picker('pdf',s.pdfs,'PDF page')+picker('cad',s.cads,'DXF profile')+'</div><label class="field">Evidence / estimator note<textarea id="note">'+esc(x.note)+'</textarea></label><label class="checked"><input id="checked" type="checkbox" '+(x.reviewed?'checked':'')+'>I checked the selected files, units, revisions, remaining dimensions and order fields against the sources. Any unresolved difference is recorded below or in the dimension checks.</label><small>A recorded size conflict blocks release even after review. Use “Record measurement” for a dimension the reader could not compare.</small><div class="btns">'+btn('saveEdit','Save line review',true)+'</div>');
}
function saveEdit(){
 const x=r(),vals=Object.fromEntries([...Object.keys(labels),'qty'].map(k=>[k,$('#f-'+k).value.trim()]));
 const pdf=$('#pick-pdf').value===''?null:s.pdfs[+$('#pick-pdf').value],cad=$('#pick-cad').value===''?null:s.cads[+$('#pick-cad').value],note=$('#note').value.trim(),reviewed=$('#checked').checked;
 const changed=Object.keys(vals).filter(k=>x[k]!==vals[k]),newFiles=x.pdf!==pdf||x.cad!==cad;
 if((reviewed||newFiles||changed.length)&&!note)throw Error('Add the source or reason for your decision in the estimator note.');
 if(newFiles){log((x.part||'Line')+' · source change: '+[x.pdf?.file.path,x.pdf?.page,x.cad?.file.path].filter(Boolean).join(' / ')+' → '+[pdf?.file.path,pdf?.page,cad?.file.path].filter(Boolean).join(' / ')+' · '+note);}
 if(changed.length)log((x.part||'Line')+' · '+changed.map(k=>k+': '+x[k]+' → '+vals[k]).join('; '));
 Object.assign(x,vals,{pdf,cad,note,reviewed,released:false});bindMeasurements(s,x);log((x.part||'Line')+' · '+(reviewed?'Estimator checked sources':'Review updated')+' · '+note);close();render();}
function measure(){
 const x=r(),options=Object.entries(dimLabels).map(([k,v])=>opt(k,v,false)).join('');
 dialog('Compare a drawing dimension','<p>Record the same feature in both files, in millimetres. Include the view, location and units you used. A mismatch stays attached to this file pair.</p><div class="fields"><label class="field">Feature<select id="metric">'+options+opt('other','Other feature',true)+'</select></label>'+inp('feature','Feature name (other)','')+inp('paper','Drawing value (mm)','','type="number" step="any"')+inp('cut','Profile value (mm)','','type="number" step="any"')+'</div>'+inp('why','Measurement source / location','')+'<div class="btns">'+btn('saveMeasure','Record comparison',true)+'</div>');
}
function saveMeasure(){
 const x=r(),key=$('#metric').value,label=key==='other'?$('#feature').value.trim():dimLabels[key],a=$('#paper').value,b=$('#cut').value,why=$('#why').value.trim();
 if(!x.pdf||!x.cad||!label||!(+a>0)||!(+b>0)||!why)throw Error('Assign both files and enter two positive measurements, a feature and source.');
 const known=x.cad.metrics[key];if(known!=null&&Math.abs(+b-known)>.000501)throw Error('The recorded value disagrees with the measured DXF '+dimLabels[key]+': '+mm(known)+' mm. Resolve the source files.');
 x.checks.push({key,label,a:+a,b:known??+b,source:'Estimator · '+why});for(const line of s.rows.filter(line=>line.checks===x.checks)){line.reviewed=false;line.released=false}log(x.part+' · measured '+label+' '+a+' / '+b+' mm · '+why);close();render();}
let mapSheet=0,mapHeader=0;
function mapping(reset=true){
 if(!s.sheets.length){notify('No readable workbook. Add a line from the email and link the available drawings.');return}
 if(reset){mapSheet=Math.max(0,s.sheets.indexOf([...s.sheets].sort((a,b)=>b.score-a.score)[0]));mapHeader=s.sheets[mapSheet].index}
 const sh=s.sheets[mapSheet],hdr=sh.rows[mapHeader].cells,auto=assignHeaders(hdr),options=(selected)=>opt('','Unmapped',selected==null)+hdr.map((v,i)=>opt(i,(i+1)+' · '+(v||'(blank)'),selected===i)).join('');
 dialog('Map buyer worksheet','<div class="fields"><label class="field">Sheet<select id="sheet">'+s.sheets.map((v,i)=>opt(i,v.file.path+' · '+v.sheet,mapSheet===i)).join('')+'</select></label><label class="field">Header row<select id="header">'+sh.rows.map((rr,i)=>opt(i,'Row '+rr.n+' · '+rr.cells.slice(0,3).join(' / '),mapHeader===i)).join('')+'</select></label></div><div class="mapping-table"><table><thead><tr>'+hdr.map(v=>'<th>'+esc(v)+'</th>').join('')+'</tr></thead><tbody>'+sh.rows.slice(mapHeader+1,mapHeader+5).map(rr=>'<tr>'+rr.cells.map(v=>'<td>'+esc(v)+'</td>').join('')+'</tr>').join('')+'</tbody></table></div><div class="fields">'+Object.entries(labels).map(([k,title])=>'<label class="field">'+esc(title)+'<select id="m-'+k+'">'+options(auto[k])+'</select></label>').join('')+'<div class="fieldwide"><b>Quantity columns</b><div class="btns">'+hdr.map((v,i)=>'<label><input type="checkbox" class="qmap" value="'+i+'" '+(auto.qty.includes(i)?'checked':'')+'> '+esc(v||'Column '+(i+1))+'</label>').join('')+'</div></div></div>'+(s.mapped.has(sh)?'<p class="alertline">Remapping replaces this sheet’s current lines and their review decisions. Export first to retain a snapshot.</p>':'')+btn('applyMap','Apply column mapping',true));}
function applyMap(){const sh=s.sheets[mapSheet],map={qty:[...document.querySelectorAll('.qmap:checked')].map(e=>+e.value)};for(const k of Object.keys(labels)){const v=$('#m-'+k).value;if(v!=='')map[k]=+v}
 if(map.part==null&&map.name==null)throw Error('Choose a part identifier or description column.');
 const slots=[...Object.entries(map).filter(([k])=>k!=='qty').map(([,v])=>v),...map.qty];if(new Set(slots).size!==slots.length)throw Error('A column can only supply one field.');
 const prefix=sh.file.path+' · '+sh.sheet+' · row ',rows=mappedRows(sh,mapHeader,map);if(!rows.length)throw Error('No lines below this header.');
 const others=s.rows.filter(x=>!x.source.startsWith(prefix));index=others.length;s.rows=[...others,...rows];for(const x of rows){Object.assign(x,suggest(x,s));bindMeasurements(s,x);}s.mapped.add(sh);log('Mapped '+sh.file.path+' / '+sh.sheet+' header row '+sh.rows[mapHeader].n+' · '+rows.length+' lines.');view='lines';filter='All lines';close();render();}
async function action(a){
 if(a==='close'){incoming=null;close();return}if(a==='import'){$('#upload').click();return}if(a==='sample'){await receive(unpack64(seed.sample));return}if(!s)return;
 if(a==='new'){const n=incoming;close();loadCase(n);return}if(a==='append'){append();return}
 if(a==='map'){mapping();return}if(a==='applyMap'){applyMap();return}
 if(a==='add'){s.rows.push(freshLine());index=s.rows.length-1;view='lines';filter='All lines';log('Added manual intake line.');render();edit();return}
 if(a==='case'){dialog('Case fields','<div class="fields">'+inp('ref','RFQ reference',s.ref)+inp('due','Quotation deadline',s.due)+inp('pickup','Pickup / delivery',s.pickup)+'</div>'+btn('saveCase','Save case fields',true));return}
 if(a==='saveCase'){for(const k of ['ref','due','pickup'])s[k]=$('#'+k).value.trim();log('Estimator confirmed case metadata · '+[s.ref,s.due,s.pickup].join(' / '));close();render();return}
 if(a==='edit'){edit();return}if(a==='saveEdit'){saveEdit();return}if(a==='measure'){measure();return}if(a==='saveMeasure'){saveMeasure();return}
 if(a==='release'){const x=r();if(issues(x).length||x.released)throw Error('Resolve all holds before releasing this line.');x.released=true;log(x.part+' · released to costing');render();return}
 const filename=(s.ref||s.mail[0].subject||'Inquiry').replace(/[^\w.-]+/g,'-').slice(0,65);
 if(a==='export'){save(filename+'-intake.xlsx',await exportBook(s));notify('Exported the current worklist, dimensional checks, sources and activity.');return}
 if(a==='draft'){draft??=buyerDraft(s);dialog('Clarification email','<p>To: '+esc(s.mail[0].replyTo)+'<br>Subject: Re: '+esc(s.mail[0].subject)+'</p><label class="field">Editable message<textarea id="bodytext">'+esc(draft)+'</textarea></label>'+btn('saveDraft','Save unsent .eml',true));return}
 if(a==='saveDraft'){const m=s.mail[0],hdr=v=>String(v||'').replace(/[\r\n]/g,' '),sub='Re: '+m.subject;
 const word='=?UTF-8?B?'+btoa(Array.from(new TextEncoder().encode(sub),x=>String.fromCharCode(x)).join(''))+'?=';
 const fields=['X-Unsent: 1','To: '+hdr(m.replyTo),'Subject: '+word,...(m.id.startsWith('<')?['In-Reply-To: '+hdr(m.id)]:[]),'MIME-Version: 1','Content-Type: text/plain; charset=UTF-8','Content-Transfer-Encoding: 8bit','',draft.replace(/\r?\n/g,'\r\n')];save(filename+'-questions.eml',new Blob([fields.join('\r\n')],{type:'message/rfc822'}));return}
 if(a==='raw'){save('Source-message.eml',new Blob([s.mail[message].bytes],{type:'message/rfc822'}));return}
}
document.addEventListener('click',async e=>{const el=e.target.closest('button');if(!el||el.disabled)return;
 try{const d=el.dataset;if(d.act){await action(d.act);return}if(d.view){view=d.view;render()}if(d.row!==undefined){index=+d.row;render()}if(d.msg!==undefined){message=+d.msg;view='mail';render()}if(d.filter){filter=d.filter;render()}
 if(d.file!==undefined){const f=s.files[+d.file];save(f.name,new Blob([f.bytes]))}
 if(d.proof){const k=d.proof,v=r()[k];dialog(v.file.name,'<canvas id="large"></canvas><p class="src-text">'+esc(k==='pdf'?v.text:v.notes||v.unknown.join(', ')||'No revision text in model space.')+'</p><button data-file="'+s.files.indexOf(v.file)+'">Download original</button>');if(k==='pdf')paintPDF($('#large'),v);else paintCAD($('#large'),v);}
 }catch(err){if($('#dialog').open)$('#formmsg').textContent=err.message;else notify(err.message,true)}});
document.addEventListener('change',e=>{if(e.target.id==='sheet'){mapSheet=+e.target.value;mapHeader=s.sheets[mapSheet].index;mapping(false)}if(e.target.id==='header'){mapHeader=+e.target.value;mapping(false)}});
document.addEventListener('input',e=>{if(e.target.id==='bodytext')draft=e.target.value});
$('#upload').onchange=async e=>{const f=e.target.files[0];if(f)await receive(new Uint8Array(await f.arrayBuffer()));e.target.value=''};
render();

