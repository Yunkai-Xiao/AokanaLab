import JSZip from 'jszip';
const all=(e,tag)=>Array.from(e.getElementsByTagNameNS('*',tag));
const xml=s=>{const d=new DOMParser().parseFromString(s,'application/xml');if(all(d,'parsererror').length)throw Error('Malformed workbook XML');return d;};
function resolvePart(parent,target){const path=target.startsWith('/')?target:parent.slice(0,parent.lastIndexOf('/')+1)+target;
 const parts=[];for(const s of path.split('/')){if(s==='..')parts.pop();else if(s&&s!=='.')parts.push(s)}return parts.join('/');}
function column(ref){let n=0;for(const c of (ref.match(/^[a-z]+/i)?.[0]||'').toUpperCase())n=n*26+c.charCodeAt(0)-64;return n-1;}
export async function worksheets(bytes){
 const zip=await JSZip.loadAsync(bytes),doc=async p=>{const f=zip.file(p);if(!f)throw Error('Missing workbook part '+p);return xml(await f.async('string'))};
 const root=all(await doc('_rels/.rels'),'Relationship').find(r=>r.getAttribute('Type')?.endsWith('/officeDocument'));
 const origin=resolvePart('',root?.getAttribute('Target')||'xl/workbook.xml'),workbook=await doc(origin);
 const rels=all(await doc(origin.replace(/([^/]+)$/,'_rels/$1.rels')),'Relationship');
 const stringsRel=rels.find(r=>r.getAttribute('Type')?.endsWith('/sharedStrings'));
 const strings=stringsRel?all(await doc(resolvePart(origin,stringsRel.getAttribute('Target'))),'si').map(e=>all(e,'t').map(x=>x.textContent).join('')):[];
 const output=[];
 for(const sh of all(workbook,'sheet')){
 const id=Array.from(sh.attributes).find(a=>a.localName==='id')?.value,rel=rels.find(r=>r.getAttribute('Id')===id&&r.getAttribute('Type')?.endsWith('/worksheet'));
 if(!rel)continue;const body=await doc(resolvePart(origin,rel.getAttribute('Target'))),rows=[];
 for(const row of all(body,'row')){const cells=[];for(const c of all(row,'c')){const k=column(c.getAttribute('r')||''),t=c.getAttribute('t'),v=all(c,'v')[0]?.textContent??'';
 if(k>=0)cells[k]=(t==='s'?strings[+v]:t==='inlineStr'?all(c,'t').map(n=>n.textContent).join(''):t==='e'?'':v)??'';}
 if(cells.some(v=>String(v).trim()))rows.push({n:Number(row.getAttribute('r'))||rows.length+1,cells:Array.from(cells,x=>String(x??'').trim())});}
 if(rows.length)output.push({sheet:sh.getAttribute('name'),rows});}
 return output;
}
