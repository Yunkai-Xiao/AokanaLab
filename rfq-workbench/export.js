import {ExcelJS,issues,stateOf,comparisons,mm} from './intake.js';
export async function exportBook(s){
 const book=new ExcelJS.Workbook();
 book.creator='Estimating workbench';
 function table(name,headers,widths,data){const sh=book.addWorksheet(name,{views:[{state:'frozen',ySplit:1}]});sh.columns=headers.map((h,i)=>({header:h,width:widths[i]}));
 for(const values of data)sh.addRow(values);
 sh.autoFilter={from:{row:1,column:1},to:{row:sh.rowCount,column:headers.length}};
 sh.eachRow((row,i)=>{row.eachCell({includeEmpty:true},cell=>{
 cell.font={name:'Calibri',size:11,color:{argb:i===1?'FFFFFFFF':'FF143548'},bold:i===1};
 cell.fill={type:'pattern',pattern:'solid',fgColor:{argb:i===1?'FF203F51':i%2?'FFFFFFFF':'FFF1F6F6'}};
 cell.alignment={vertical:'middle',wrapText:true};});
 row.height=i===1?28:Math.max(32,Math.min(220,16*Math.max(...row.values.slice(1).map((v,j)=>Math.ceil(String(v??'').length/(widths[j]||32))))));});return sh;}
 const tiers=Math.max(1,...s.rows.map(r=>r.qty.split('/').length));
 const tierCols=Array.from({length:tiers},(_,i)=>'Quantity '+(i+1)+' (ea)');
 table('Intake',['Part','Description',...tierCols,'Break labels','Material','Thickness mm','Finish','Requested rev','Status','Review / holds','Estimator note','BOM source'],
 [18,27,...tierCols.map(()=>16),23,26,15,30,15,23,64,42,50],
 s.rows.map(r=>[r.part,r.name,...tierCols.map((_,i)=>{const v=r.qty.split('/')[i]?.trim();return v&&/^\d+$/.test(v)?Number(v):v||''}),r.qtyLabels||'',r.material,Number(r.thickness)||r.thickness,r.finish,r.orderRev,stateOf(r),issues(r).map(x=>x.msg).join('\n'),r.note,r.source]));
 table('Dimensional checks',['Part','Feature','Drawing mm','CAD mm','Result','Source / measurement note'],[20,25,17,17,18,85],s.rows.flatMap(r=>comparisons(r).map(c=>[r.part,c.label,c.a!=null?mm(c.a):'',c.b!=null?mm(c.b):'',c.result,c.source])));
 table('Source register',['Part','Input','Location / origin','Evidence'],[20,28,58,98],s.rows.flatMap(r=>[[r.part,'Bill of materials',r.source,r.raw],[r.part,'Reference drawing',r.pdf?.file.path||'',r.pdf?'Sheet '+r.pdf.page+' · '+r.pdf.text:'Unassigned'],[r.part,'Cutting profile',r.cad?.file.path||'',r.cad?'DXF revision '+(r.cad.tag||'unmarked')+' · filename revision '+(r.cad.filenameRev||'unmarked')+' · '+(r.cad.unknown.join(', ')||'supported entities'):'Unassigned']]));
 table('Case',['Field','Value'],[23,100],[['Reference',s.ref],['Subject',s.mail[0].subject],['Buyer',s.mail[0].sender],['Reply to',s.mail[0].replyTo],['Quotation deadline',s.due||'Unconfirmed'],['Collection / delivery',s.pickup||'Unconfirmed'],...s.mail.map((m,i)=>['Message '+(i+1),m.subject+' · '+m.from+' · '+m.date]),...s.errors.map(x=>['File review',x])]);
 table('Activity',['Event','Action'],[12,115],s.activity.map((e,i)=>[i+1,e]));
 return new Blob([await book.xlsx.writeBuffer()],{type:'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'});
}

