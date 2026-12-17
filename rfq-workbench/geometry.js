// DXF coordinates stay in drawing units until a documented INSUNITS scale is known.
const tau = Math.PI * 2;
const norm = a => (a % tau + tau) % tau;
function arcPoints(cx, cy, radius, start, sweep) {
  if (!(radius > 0)) return [];
  const steps = Math.max(3, Math.ceil(Math.abs(sweep) / .09));
  const angles = Array.from({length: steps + 1}, (_, i) => start + sweep * i / steps);
  for (const angle of [0, Math.PI/2, Math.PI, 3*Math.PI/2]) {
    const delta = sweep >= 0 ? norm(angle-start) : norm(start-angle);
    if (delta < Math.abs(sweep)) angles.push(start + Math.sign(sweep)*delta);
  }
  angles.sort((a,b) => (a-b)*Math.sign(sweep));
  return angles.map(a => [cx+radius*Math.cos(a), cy+radius*Math.sin(a)]);
}
function segment(a,b) {
  const [x,y,bulge]=a, dx=b[0]-x,dy=b[1]-y;
  if (!bulge || !Math.hypot(dx,dy)) return [a.slice(0,2),b.slice(0,2)];
  const factor=(1-bulge*bulge)/(4*bulge),cx=x+dx/2-dy*factor,cy=y+dy/2+dx*factor;
  return arcPoints(cx,cy,Math.hypot(x-cx,y-cy),Math.atan2(y-cy,x-cx),4*Math.atan(bulge));
}
export function readCAD(file) {
  const raw=new TextDecoder().decode(file.bytes).trimEnd().split(/\r?\n/);
  if(raw.length%2) throw Error('Unsupported binary or malformed DXF');
  let section='',entity=null,scale=null,unitPending=false,inSection=false;
  const entities=[];
  for(let i=0;i<raw.length;i+=2){
    const code=Number(raw[i].trim()),v=raw[i+1].trim();
    if(code===0&&v==='SECTION'){inSection=true;entity=null;continue}
    if(inSection&&code===2){section=v;inSection=false;continue}
    if(code===0&&v==='ENDSEC'){section='';entity=null;continue}
    if(section==='HEADER'){if(code===9)unitPending=v==='$INSUNITS';else if(unitPending&&code===70){scale=({1:25.4,2:304.8,4:1,5:10,6:1000})[v]??null;unitPending=false}continue}
    if(section!=='ENTITIES')continue;
    if(code===0){entity={type:v,attrs:[]};entities.push(entity)}else if(entity)entity.attrs.push([code,v]);
  }
  // Normalize classic 2D POLYLINE/VERTEX sequences into the same planar path representation.
  const geometry=[];
  for(let i=0;i<entities.length;i++){
    const e=entities[i];if(e.type!=='POLYLINE'){geometry.push(e);continue}
    const flags=Number(e.attrs.find(([k])=>k===70)?.[1]||0);
    if(flags&~(1|128)){geometry.push(e);continue}
    const attrs=e.attrs.filter(([k])=>![10,20,30].includes(k));
    while(entities[i+1]?.type==='VERTEX'){i++;attrs.push(...entities[i].attrs.filter(([k])=>[10,20,42].includes(k)))}
    geometry.push({type:'LWPOLYLINE',attrs});
  }
  const paths=[],circles=[],notes=[],unknown=new Set();
  for(const {type,attrs} of geometry){
    const get=(k,d='')=>attrs.find(([c])=>c===k)?.[1]??d,num=(k,d=NaN)=>Number(get(k,d));
    if(['TEXT','MTEXT','ATTRIB'].includes(type)){notes.push(attrs.filter(([k])=>k===1||k===3).map(x=>x[1]).join(''));continue}
    if(['DIMENSION','POINT','LEADER','ENDSEQ','VIEWPORT'].includes(type))continue;
    if(/^(dim(ension)?s?|notes?|annotation|construction|centerlines?|centreline)$/i.test(get(8)))continue;
    if(num(210,0)!==0||num(220,0)!==0||num(230,1)!==1){unknown.add('non-planar coordinate system');continue}
    let pts=[];
    if(type==='CIRCLE'||type==='ARC'){
      const x=num(10),y=num(20),r=num(40),start=num(50,0)*Math.PI/180;
      const sweep=type==='CIRCLE'?tau:norm(num(51)*Math.PI/180-start);
      pts=arcPoints(x,y,r,start,sweep);if(type==='CIRCLE')circles.push([x,y,r]);
    }else if(type==='LINE')pts=[[num(10),num(20)],[num(11),num(21)]];
    else if(type==='LWPOLYLINE'){
      const vs=[];for(const [k,v] of attrs){if(k===10)vs.push([+v,NaN,0]);else if(vs.length&&k===20)vs.at(-1)[1]=+v;else if(vs.length&&k===42)vs.at(-1)[2]=+v}
      const closed=Number(get(70,0))&1;
      for(let i=0;i<vs.length-(closed?0:1);i++)pts.push(...segment(vs[i],vs[(i+1)%vs.length]));
    }else {unknown.add(type);continue}
    if(pts.length&&pts.every(q=>q.every(Number.isFinite)))paths.push(pts);else unknown.add('invalid geometry');
  }
  let xmin=Infinity,ymin=Infinity,xmax=-Infinity,ymax=-Infinity;
  for(const path of paths)for(const [x,y] of path){xmin=Math.min(xmin,x);xmax=Math.max(xmax,x);ymin=Math.min(ymin,y);ymax=Math.max(ymax,y)}
  const bounds=paths.length?[xmin,ymin,xmax,ymax]:null,metrics={};
  if(scale&&bounds&&!unknown.size){
    metrics.width=(xmax-xmin)*scale;metrics.height=(ymax-ymin)*scale;
    if(circles.length===2)metrics.pitch=Math.hypot(circles[0][0]-circles[1][0],circles[0][1]-circles[1][1])*scale;
    if(circles.length&&circles.every(c=>Math.abs(c[2]-circles[0][2])<1e-7))metrics.diameter=2*circles[0][2]*scale;
  }
  const tag=notes.join('\n').match(/(?:^|\n)\s*(?:REV(?:ISION)?|ISSUE)\s*[:# -]?\s*([A-Z0-9.]+)\s*(?:$|\n)/i)?.[1];
  const fname=file.name.match(/(?:^|[._ -])(?:rev(?:ision)?[._ -]*|v)([a-z]|\d+(?:\.\d+)*)(?=[._ -]|$)/i)?.[1];
  return {file,notes:notes.join('\n'),tag,filenameRev:fname,metrics,paths,bounds,unknown:[...unknown],scale};
}
const val='(\\d+(?:\\.\\d+)?)',un='(mm|millimet(?:res?|ers?)|inches|inch|in\\b|")?';
export function pdfDims(text){
  const output=[];
  function add(key,n,unit,match){let u=unit||(/(?:units?|dimensions?)\s*[:=]?\s*(?:in\s+)?(mm|inches|inch|in\b)/i.exec(text)?.[1]);if(!u)return;
    const measurement=+n*(/^(in|")/i.test(u)?25.4:1);
    if(!output.some(x=>x.key===key&&x.value===measurement))output.push({key,value:measurement,source:match.trim(),rounding:/reference/i.test(match)?Math.min(.005,0.5*10**-(n.split('.')[1]?.length||0)):0});}
  const re=(s)=>new RegExp(s,'gi');
  for(const m of text.matchAll(re('(?:envelope|overall(?:\\s+size)?|bounding\\s+box|blank\\s+size)[^\\d]{0,38}'+val+'\\s*[x×]\\s*'+val+'\\s*'+un))){add('width',m[1],m[3],m[0]);add('height',m[2],m[3],m[0])}
  for(const [key,word] of [['width','(?:overall\\s+)?width'],['height','(?:overall\\s+)?height'],['pitch','(?:hole\\s+(?:spacing|pitch)|centre.to.centre|center.to.center)'],['diameter','hole\\s+diameter']]){
    for(const m of text.matchAll(re('\\b'+word+'\\s*[:=]\\s*'+val+'\\s*'+un)))add(key,m[1],m[2],m[0]);
  }
  for(const m of text.matchAll(re(val+'\\s*'+un+'\\s*(?:CTRS|C-C)\\b')))add('pitch',m[1],m[2],m[0]);
  for(const m of text.matchAll(re('(?:Ø|⌀)\\s*'+val+'\\s*'+un)))add('diameter',m[1],m[2],m[0]);
  return output;
}
export const mm=v=>Number(v.toFixed(3));
export const differs=(a,b,rounding=0)=>Math.abs(a-b)>rounding+1e-7;

