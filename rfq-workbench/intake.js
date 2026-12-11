import {worksheets} from './sheets.js';
import PostalMime from 'postal-mime';
import JSZip from 'jszip';
import ExcelJS from 'exceljs/dist/exceljs.min.js';
import {readCAD,pdfDims,mm,differs} from './geometry.js';
export {ExcelJS,mm};
export const seed=JSON.parse(document.querySelector('#resources').textContent);
export const unpack64=s=>Uint8Array.from(atob(s),x=>x.charCodeAt(0));
const url=b=>URL.createObjectURL(new Blob([unpack64(b)],{type:'text/javascript'}));
const pdfjs=await import(url(seed.pdf));pdfjs.GlobalWorkerOptions.workerSrc=url(seed.worker);
export const clean=s=>String(s??'').trim();
const norm=s=>clean(s).toLowerCase().replace(/[^a-z0-9]+/g,' ').trim();
export const labels={part:'Part / SKU',name:'Description',material:'Material',thickness:'Thickness (mm)',finish:'Finish',orderRev:'Requested revision'};
export const dimLabels={width:'Overall width',height:'Overall height',pitch:'Hole spacing',diameter:'Hole diameter'};
export const uncertain=s=>!clean(s)||/\b(?:tbc|tbd|tba|unknown|pending|unconfirmed|undecided|confirm|clarify|unspecified|to be advised|see note|refer to|by others)\b/i.test(s);
const patterns={part:/^(?:(?:buyer|customer|vendor|internal|mfr) )?(?:sku|part(?: no| number| id| code)?|item (?:no|number|id|code)|drawing (?:no|number|id)|p n|pn)$/,name:/^(?:description|component|item description|part name|designation|item name)$/,material:/^(?:(?:requested|sheet|raw) )?(?:stock|material|alloy|grade)(?: specification| grade)?$/,thickness:/^(?:sheet|sheet thickness|thickness|thk|gauge)(?: mm| in| inch)?$/,finish:/^(?:finish|surface|coating|treatment|surface finish|surface edges|finishing)(?: requirements)?$/,orderRev:/^(?:requested |order |drawing |part |design )?(?:rev|revision|issue|version)$/};
const quantity=/^(?:(?:quote |order |required )?(?:qty|quantity|quantities|pieces|pcs|units)(?: |$)|(?:first|repeat|pilot|production|initial|rollout|annual|prototype|batch|volume|trial|lot|break|tier)(?: |$))/;
export function assignHeaders(cells){
 const m={qty:[]};for(const [idx,value] of cells.entries()){const h=norm(value);if(quantity.test(h))m.qty.push(idx);else for(const [key,p] of Object.entries(patterns)){if(p.test(h)&&m[key]===undefined)m[key]=idx;}}
 return m;
}
export function bestHeader(rows){
 let best={index:0,score:-1};for(const [index,row] of rows.slice(0,100).entries()){const m=assignHeaders(row.cells);const score=(m.part!==undefined?4:0)+(m.name!==undefined?2:0)+(m.qty.length?4:0)+Object.keys(m).length-1;
 if(score>best.score)best={index,score}}return best;
}
async function addFile(pool,file,level=0){
 file.hash=await sha(file.bytes);pool.files.push(file);const ext=file.name.split('.').at(-1).toLowerCase();
 try{if(ext==='zip'&&level<2){const zip=await JSZip.loadAsync(file.bytes);
 for(const f of Object.values(zip.files)){if(!f.dir&&!f.name.startsWith('__MACOSX/'))await addFile(pool,{name:f.name.split('/').pop(),path:file.path+' / '+f.name,bytes:await f.async('uint8array')},level+1);}}
 else if(ext==='xlsx'){for(const sh of await worksheets(file.bytes))pool.sheets.push({file,...sh,...bestHeader(sh.rows)});}
else if(ext==='pdf'){const doc=await pdfjs.getDocument({data:file.bytes.slice(),isEvalSupported:false,useSystemFonts:true}).promise;
 for(let i=1;i<=doc.numPages;i++){const pg=await doc.getPage(i);const text=(await pg.getTextContent()).items.map(x=>x.str).join(' ');const rev=text.match(/\b(?:rev(?:ision)?|issue)\s*[:#]\s*([A-Z0-9.]+)\b/i)?.[1];
 const stock=text.match(/\bmaterial\s*:\s*(.{1,80}?)\s+(?:thk|thickness)\s*:/i)?.[1];
 const thk=text.match(/\b(?:thk|thickness)\s*:\s*(\d+(?:\.\d+)?)\s*mm\b/i)?.[1];
 pool.pdfs.push({doc,page:i,file,text,rev,stock,thk,dims:pdfDims(text)});}}
 else if(ext==='dxf'){pool.cads.push(readCAD(file));}}
 catch(e){pool.errors.push(file.name+' · '+e.message);}
}
const reEscape=s=>s.replace(/[.*+?^$\x7b\x7d()|[\]\\]/g,'\\$&');
const mentions=(s,id)=>!!id&&new RegExp('(?:^|[^A-Za-z0-9])'+reEscape(id)+'(?=$|[^A-Za-z0-9])','i').test(s);
export function suggest(row,s){
 const pdfs=s.pdfs.filter(x=>mentions(x.text+' '+x.file.name,row.part));
 const pdf=pdfs.length===1?pdfs[0]:s.pdfs.length===1&&s.rows.length===1?s.pdfs[0]:null;
 const cads=s.cads.filter(c=>mentions(c.notes+' '+c.file.name,row.part)||pdf?.text.toLowerCase().includes(c.file.name.toLowerCase()));
 return {pdf,cad:cads.length===1?cads[0]:s.cads.length===1&&s.rows.length===1?s.cads[0]:null};
}
export function bindMeasurements(s,r){
 const key=(r.pdf?.file.hash||'')+'#'+(r.pdf?.page||'')+'/'+(r.cad?.file.hash||'');
 if(!s.measurements.has(key))s.measurements.set(key,[]);
 r.checks=s.measurements.get(key);
}
export function freshLine(fields={},source='Estimator entry'){
 return {part:'',name:'',material:'',thickness:'',finish:'',orderRev:'',qty:'',source,raw:'',pdf:null,cad:null,reviewed:false,released:false,note:'',checks:[],...fields};
}
export function mappedRows(sheet,index,map){
 const hdr=sheet.rows[index].cells;
 return sheet.rows.slice(index+1).map(({n,cells})=>{const get=k=>clean(cells[map[k]]);const fields=Object.fromEntries(Object.keys(labels).map(k=>[k,get(k)]));
 const thicknessHeader=norm(hdr[map.thickness]);
 if(/\b(in|inch)$/.test(thicknessHeader)&&Number(fields.thickness)>0)fields.thickness=String(mm(Number(fields.thickness)*25.4));
 if(/^[-+]?\d+(?:\.\d+)?\s*mm$/i.test(fields.thickness))fields.thickness=String(parseFloat(fields.thickness));
 fields.qty=map.qty.map(i=>clean(cells[i])).filter(Boolean).join(' / ');
 const source=sheet.file.path+' · '+sheet.sheet+' · row '+n;
 return freshLine({...fields,raw:cells.map((v,i)=>v?(hdr[i]||'Column '+(i+1))+': '+v:'').filter(Boolean).join(' | '),qtyLabels:map.qty.map(i=>hdr[i]).join(' / ')},source);
 });
}
function htmlText(str){
 const t=document.createElement('template');t.innerHTML=str??'';t.content.querySelectorAll('script,style,head').forEach(e=>e.remove());
 t.content.querySelectorAll('br,p,div,tr,li,h1,h2,h3,td,th').forEach(el=>el.append(document.createTextNode(/^(td|th)$/i.test(el.localName)?'  ':'\n')));
 return (t.content.textContent??'').replace(/[ \t]+\n/g,'\n').replace(/\n{3,}/g,'\n\n').trim();
}
const sha=async bytes=>Array.from(new Uint8Array(await crypto.subtle.digest('SHA-256',bytes)),x=>x.toString(16).padStart(2,'0')).join('');
export async function ingest(bytes){
 const m=await PostalMime.parse(bytes);if(!m.from?.address&&!m.subject&&!m.attachments.length)throw Error('No recognizable email headers or attachments.');
 const subject=clean(m.subject)||'Untitled inquiry',body=clean(m.text)||htmlText(m.html);
 const msg={id:m.messageId||await sha(bytes),reply:m.inReplyTo,refs:clean(m.references),from:m.from?.address||'',replyTo:m.replyTo?.[0]?.address||m.from?.address||'',sender:m.from?.name||'',subject,body,bytes,date:m.date};
 const pool={mail:[msg],files:[],pdfs:[],cads:[],sheets:[],errors:[],rows:[],activity:[],due:'',pickup:'',ref:'',mapped:new Set(),measurements:new Map()};
 for(const [idx,a] of m.attachments.entries()){const name=a.filename||'Attachment '+(idx+1);await addFile(pool,{name,path:name,bytes:new Uint8Array(a.content)});}
 const dateLine=(reg)=>clean(body.match(reg)?.[1]).replace(/[?.;]+$/,'');
 pool.due=dateLine(/(?:quote due|pricing deadline|quotation deadline|respond by|quote by|pricing back by|bid due)\s*[:–-]?\s*([^\n?;]{3,85})/i);
 pool.pickup=dateLine(/(?:requested (?:pickup|collection)(?: is)?|collection requested|pickup date|delivery requested|deliver by)\s*[:–-]?\s*([^\n.;]{3,75})/i);
 pool.ref=subject.match(/\b[A-Z]{1,8}[-/]\d[\w/-]*\b/i)?.[0]||'';
 const best=[...pool.sheets].sort((a,b)=>b.score-a.score)[0];
 if(best&&best.score>=8){const index=best.index,map=assignHeaders(best.rows[index].cells);pool.rows=mappedRows(best,index,map);pool.mapped.add(best);}
 for(const r of pool.rows){Object.assign(r,suggest(r,pool));bindMeasurements(pool,r);}
 pool.activity.push('Received '+subject+' from '+msg.from);return pool;
}
export function comparisons(r){
 const rows=(r.pdf?.dims??[]).map(d=>({key:d.key,label:dimLabels[d.key],source:d.source,rounding:d.rounding,a:d.value,b:r.cad?.metrics[d.key]}));
 return [...rows,...r.checks].map(x=>({...x,result:x.a==null||x.b==null?'Unverified':differs(x.a,x.b,x.rounding)?'Conflict':'Match'}));
}
export function issues(r){
 const res=[];const put=(key,msg,ask=true)=>res.push({key,msg,ask});
 for(const [k,label] of Object.entries(labels)){if(k!=='orderRev'&&uncertain(r[k]))put(k,'Please confirm the '+label.toLowerCase()+'.');}
 if(!(Number(r.thickness)>0)&&!res.some(x=>x.key==='thickness'))put('thickness','Please confirm the sheet thickness in mm.');
 if(!/^[1-9]\d*(?:\s*\/\s*[1-9]\d*)*$/.test(r.qty))put('qty','Please confirm each required quantity break in pieces.');
 if(!r.pdf||!r.cad)put('drawing','Please identify the reference drawing and its matching cutting profile.');
 const versions=[['order',r.orderRev],['PDF',r.pdf?.rev],['DXF text',r.cad?.tag],['DXF filename',r.cad?.filenameRev]].filter(a=>a[1]);
 if(new Set(versions.map(a=>a[1].toUpperCase())).size>1)put('revision','The revisions differ ('+versions.map(x=>x.join(' ')).join(', ')+'). Which issue governs? Please supply a matching set.');
 if(r.pdf?.stock&&norm(r.material)!==norm(r.pdf.stock))put('stock','The order and PDF specify different materials. Please confirm the stock.');
 if(r.pdf?.thk&&Number(r.thickness)>0&&differs(+r.thickness,+r.pdf.thk))put('gauge','Sheet thickness differs: order '+r.thickness+' mm, drawing '+r.pdf.thk+' mm. Please confirm the governing thickness.');
 const checks=comparisons(r);
 for(const c of checks.filter(c=>c.result==='Conflict'))put('dimension',c.label+' differs: drawing '+mm(c.a)+' mm, profile '+mm(c.b)+' mm. Please provide a corrected drawing set.');
 // A manual measurement can complete an unreadable automatic dimension, never replace a known conflicting value.
 for(const c of checks.filter(c=>c.result==='Unverified')){
   if(!checks.some(x=>x!==c&&x.key===c.key&&x.result==='Match'&&!differs(x.a,c.a)))put('unverified','Manually compare '+c.label.toLowerCase()+' against the profile.',false);
 }
 if(!checks.some(c=>c.result==='Match')&&!checks.some(c=>c.result==='Conflict'))put('manual','Record corresponding drawing and profile measurements.',false);
 if(!r.reviewed)put('review','Estimator must verify the order fields, remaining drawing dimensions, units, revisions and file selection.',false);
 return res;
}
export function stateOf(r){const a=issues(r);return a.some(x=>x.key==='dimension'||x.key==='gauge')?'Dimension conflict':a.some(x=>x.ask)?'On hold':a.length?'Needs review':r.released?'Queued for costing':'Ready for costing';}
export function buyerDraft(s){
 const m=s.mail[0];const name=m.sender.split(/\s+/)[0]||'';
 const questions=s.rows.map((r,i)=>{const ask=issues(r).filter(x=>x.ask);return ask.length?(r.part||'Line '+(i+1))+' — '+ask.map(x=>x.msg).join(' '):''}).filter(Boolean);
 const lines=['Hi'+(name?' '+name:'')+',','','Thank you for your inquiry about '+m.subject+'.'];
 if(questions.length)lines.push('','Could you clarify the following before we finish costing?', '',questions.join('\n\n'));
 else lines.push('','We have received the package and are reviewing it for costing.');
 const ready=s.rows.filter(r=>issues(r).length===0);if(ready.length)lines.push('','We can proceed separately with '+ready.map(r=>r.part).join(', ')+'.');
 lines.push('','Thanks,','Estimating');return lines.join('\n');
}

