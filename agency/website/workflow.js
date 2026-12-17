(() => {
  const $ = id => document.getElementById(id);
  const salon = new URLSearchParams(location.search).get('case') === 'salon';
  const business = salon ? 'Cove Grooming' : 'Alder Bread Co.';
  document.title = business + ' · Interactive portfolio | AokanaLab';
  document.body.classList.toggle('salon', salon);
  const clip = salon ? 'salon' : 'bakery';
  document.querySelector('.app-brand span').textContent = business;
  document.querySelector('.app-brand i').innerHTML = salon ? '<svg viewBox="0 0 24 24" aria-hidden="true" fill="none" stroke="currentColor" stroke-linejoin="round" stroke-linecap="round" stroke-width="1.8"><ellipse cx="5" cy="10" rx="2" ry="2.5"/><ellipse cx="10" cy="6" rx="2" ry="2.7"/><ellipse cx="16" cy="6" rx="2" ry="2.7"/><ellipse cx="20" cy="11" rx="2" ry="2.5"/><path d="M7 16q5-10 11 0Q21 22 13 20Q3 22 7 16Z"/></svg>' : '<svg viewBox="0 0 24 24" aria-hidden="true" fill="none" stroke="currentColor" stroke-linejoin="round" stroke-linecap="round" stroke-width="1.8"><path d="M5 19v-8C1 10 2 5 6 5c2-3 10-3 12 0 5 0 5 6 1 6v8zM9 7l1 3m4-3 1 3"/></svg>';
  $('topic').textContent = salon ? 'One tub, two groomers' : 'Fitting in a late order';
  $('duration').textContent = salon ? 'Video · 0:15' : 'Video · 0:19';
  $('film').poster = 'videos/'+clip+'.webp';
  $('film').innerHTML =
    '<source src="videos/'+clip+'-mobile.mp4" type="video/mp4" media="(max-width: 600px)">'+
    '<source src="videos/'+clip+'.mp4" type="video/mp4">'+
    '<track kind="captions" srclang="en" label="English" src="videos/'+clip+'.vtt" default>';
  $('discuss').href = $('question').href = 'index.html?topic='+clip+'#contact';
  $('sector').textContent = salon ? 'Friday · Kitsilano' : 'Friday · Mount Pleasant';
  $('headline').textContent = salon ? 'Appointments' : 'Production plan';
  $('brief').textContent = salon
    ? 'Both dogs need the only tub at 9 AM. Can you move one bath and keep the family’s 10:30 pickup?'
    : 'Select the late order from Harbour Café. Can you fit 12 more loaves into the run before the van leaves?';
  $('reason').textContent = salon ? 'One notice when both dogs are ready.' : 'One bake plan, with quantities by café.';
  $('connection').textContent = salon
    ? 'The schedule checks the tub for the first 30 minutes and each groomer for the full visit. Both groomers mark their dog ready before the desk can confirm pickup.'
    : 'The baker chooses the orders and start time. The plan includes cooling time and shows staff how many loaves to pack for each café.';
  $('fit').textContent = salon
    ? 'Share your booking software and one step you’d like to improve, such as rescheduling a family pickup.'
    : 'Share your order software and one step you’d like to improve, such as adjusting a bake plan for late orders.';
  const desk = $('desk');
  function bakeChart(start,ready,runs){
    const count=Math.max(4,(Math.max(ready,480)-start)/30);
    const cutoff=(480-start)/30;
    const ticks=Array.from({length:count+1},(_,i)=>
      '<span class="'+(i===cutoff?'departure':'')+'" style="left:'+100*i/count+'%">'+clock(start+30*i)+'</span>').join('');
    return '<div class="bake-chart" style="--slots:'+count+';--cutoff:'+100*cutoff/count+'%">'+
      '<div class="scale"><b>Load · Qty</b><div>'+ticks+'</div></div>'+
      '<div class="loads">'+runs+'</div></div>';
  }
  const line = (k,v) => '<div class="line"><span>'+k+'</span><b>'+v+'</b></div>';
  const btn = (id,label,alt=false) => '<button id="'+id+'" class="'+(alt?'link':'primary')+'">'+label+'</button>';
  const tag = (ok,label) => '<span class="tag '+(ok?'ok':'')+'">'+label+'</span>';
  const clock = minutes => Math.floor(minutes/60)+':'+String(minutes%60).padStart(2,'0');
  const picker = (id,title,values,value,format,disabled) => '<select id="'+id+'" aria-label="'+title+'" '+(disabled?'disabled':'')+'>'+
    values.map(v=>'<option value="'+v+'" '+(v===value?'selected':'')+'>'+format(v)+'</option>').join('')+'</select>';
  const time = v=>clock(v)+' AM';
  const shops = ['Alder Café','Main Street Coffee','Harbour Café'];
  const counts = [20,16,12];
  let state, sheet;
  function bakery(){
    const {selected,start,released,packed,verified} = state;
    const missing=shops.filter((_,i)=>i<2&&!selected[i]);
    const checked=selected.every((included,i)=>!included||verified[i]);
    const total = counts.reduce((n,v,i)=>n+(selected[i]?v:0),0);
    const loads = Math.ceil(total/18);
    const ready = start+(loads+2)*30;
    const latest = 480-(loads+2)*30;
    const late = ready>480;
    const status = !total?'No orders':packed?'Dispatched':released?'Released':missing.length?'Unassigned orders':late?'Pickup at risk':'On schedule';
    const tickets = shops.map((shop,i)=>{
      const hint=i!==2?(selected[i]?'Confirmed':'Not scheduled'):selected[i]?'Late order':released?'Excluded':'Add late order';
      if(released && selected[i])return '<label class="ticket"><input type="checkbox" data-pack="'+i+'" '+(verified[i]?'checked':'')+' '+(packed?'disabled':'')+'><span><b>'+shop+'</b><em>#'+(424+i)+' · '+(verified[i]?'Packed':'Verify quantity')+'</em></span><strong>'+counts[i]+'</strong></label>';
      return '<label class="ticket"><input type="checkbox" data-order="'+i+'" '+(selected[i]?'checked':'')+' '+(released?'disabled':'')+'><span><b>'+shop+'</b><em>#'+(424+i)+' · '+hint+'</em></span><strong>'+counts[i]+'</strong></label>';
    }).join('');
    let runs='', bakeList='', packList='';
    const remaining = counts.map((v,i)=>selected[i]?v:0);
    for(let n=0;n<loads;n++){
      const at=start+n*30;
      const amount=Math.min(18,total-n*18);
      let free=amount;
      const split=remaining.map((qty,i)=>{
        const used=Math.min(free,qty);
        remaining[i]-=used;
        free-=used;
        return used?used+' × '+shops[i]:'';
      }).filter(Boolean).join(' · ');
      const stage=(name,label,t)=>'<span class="'+name+(t>=480?' delayed':'')+'" style="grid-column:'+((t-start)/30+1)+'" title="'+label+' '+clock(t)+'–'+clock(t+30)+'">'+label+'</span>';
      runs+='<div class="batch"><div><b>0'+(n+1)+'</b> '+amount+' / 18</div><div class="stages">'+stage('bake','Bake',at)+stage('cool','Cool',at+30)+stage('pack','Pack',at+60)+'</div></div>';
      bakeList+=line(clock(at)+' – '+clock(at+30),amount+' loaves · Pack '+clock(at+60)+' – '+clock(at+90))+'<p>'+split+'</p>';
    }
    shops.forEach((name,i)=>{if(selected[i])packList+=line(name,counts[i]+' loaves')});
    sheet='<h2 id="sheet-title">Production sheet</h2><p>Friday · Sourdough · '+total+' loaves · '+loads+' loads</p>'+bakeList+'<h3>Van manifest · 8:00 AM</h3>'+packList;
    const info=total&&missing.length?'Not scheduled · '+missing.join(', '):!total?'Select an order for this run.':packed?'Van manifest closed · '+total+' loaves dispatched':late?'Ready at '+time(ready)+' · '+(ready-480)+' min late':'Ready at '+time(ready)+' · '+(ready===480?'Pickup at 8:00 AM':(480-ready)+' min before pickup');
    const detail=missing.length?'Include every confirmed order before releasing the sheet.':packed?'All selected orders packed.':late?'Start by '+time(latest)+' to allow 30 min each for cooling and packing.':released?(checked?'All café quantities verified.':'Check off each café after counting its loaves.'):!selected[2]?'Harbour Café requested 12 more loaves. Select the order to check capacity.':'Each load takes 30 min to bake, 30 to cool and 30 to pack.';
    const actions=!total||missing.length?'':packed?btn('sheet','View production sheet'):released?btn('sheet','Production sheet',true)+(checked?btn('dispatch','Confirm dispatch'):'')+btn('unlock','Revise plan',true):late?btn('earlier','Start at '+time(latest)):btn('release','Release production sheet');
    desk.innerHTML='<div class="layout"><aside><div class="split"><h2>'+(released?'Packing list':'Morning orders')+'</h2><span class="sub">Route 01</span></div><p class="sub">Country sourdough · 750 g</p>'+tickets+line('For delivery',total+' loaves')+
      '</aside><section class="board"><div class="split"><h2>Oven schedule</h2>'+tag(total&&!late&&!missing.length,status)+'</div>'+
      '<div class="bake-tools"><label>First load '+picker('start','First load',[330,360,390,420,450],start,time,released)+'</label><b>Van · 8:00 AM</b></div>'+
      (total?bakeChart(start,ready,runs):'')+
      '<div class="summary '+(total&&!late&&!missing.length?'good':'')+'" role="status"><b>'+info+'</b><p>'+(total?detail:'No production sheet available.')+'</p></div><div class="action">'+actions+'</div></section></div>';
  }
  function pet(name,index,service){
    return '<div class="booking"><div><b>'+name+'</b><span>'+(index?'Jules':'Ana')+(state.done[index]?' · Ready':'')+'</span><p class="sub">'+service+'</p></div>'+
      picker('bath'+index,name+' bath start',[540,570],state.baths[index],time,state.booked)+'</div>';
  }
  function grooming(){
    const {baths,booked,done,packed,extended,agreed,proposal}=state;
    const clash=baths[0]===baths[1];
    const finish=[baths[0]+90,baths[1]+(extended?90:60)];
    const pickup=Math.max(...finish);
    const late=pickup>agreed;
    const pickupTime=time(agreed);
    const available=!clash&&!late&&!proposal;
    const both=done.every(Boolean);
    const status=packed?'Checked out':both?'Ready for pickup':proposal?'Awaiting approval':booked?'Confirmed':clash?'Tub conflict':late?'Late pickup':'Available';
    const appointments=['Milo','Pip'];
    const slots=[540,570,600,630,660];
    const row=(name,cell)=>'<tr><th scope="row">'+name+'</th>'+slots.map(cell).join('')+'</tr>';
    const timeline='<table class="station"><thead><tr><th scope="col">AM</th>'+slots.map(t=>'<th scope="col">'+clock(t)+'</th>').join('')+'</tr></thead><tbody>'+
      row('Tub 1',t=>{
        if(t===660)return '<td class="next-booking">Scout</td>';
        const i=baths.indexOf(t);
        if(i<0)return '<td></td>';
        return clash?'<td class="overlap">Clash</td>':'<td class="in-use">'+appointments[i]+'</td>';
      })+
      ['Ana','Jules'].map((name,i)=>row(name,t=>{
        if(i===1 && t===660)return '<td class="next-booking">Bath</td>';
        if(t===baths[i])return '<td class="washing">Bath</td>';
        if(t!==baths[i]+30)return t>baths[i]&&t<finish[i]?'':'<td></td>';
        return '<td class="grooming" colspan="'+((finish[i]-t)/30)+'">'+appointments[i]+'</td>';
      })).join('')+'</tbody></table>';
    const info=packed?'Checked out together · $'+(extended?180:155):both?'Pickup notice ready':booked?done.filter(Boolean).length+' of 2 pets ready · Pickup notice on hold':clash?'Double booking · '+time(baths[0]):late?'Earliest pickup · '+time(pickup):'Shared pickup · '+pickupTime;
    let detail;
    if(packed) detail='Household receipt issued.';
    else if(both) detail='“Milo and Pip are both ready. We’ll see you at '+pickupTime+'.”';
    else if(proposal) detail='Pip needs extra time for matting. Ask the family to approve 30 more minutes, $25 extra ($180 total) and an 11:00 AM pickup.';
    else if(booked) detail=(extended?'Full groom approved · $180 total. ':'')+'One family notice at '+pickupTime+' once both groomers mark their dog ready.';
    else if(clash) detail='Both appointments need the only tub for the first 30 minutes.';
    else if(late && extended) detail='Pip · Full groom (+$25). Confirm $180 and an 11:00 AM pickup. Jules starts Scout’s bath at 11:00.';
    else if(late) detail='Move the longer appointment to 9:00 AM to keep the original pickup.';
    else if(agreed>630) detail='Family approved the new pickup. The 10:30 notice is cancelled.';
    else if(extended) detail='Pip · Full groom (+$25). Confirm both services and the $180 total with the family.';
    else detail='Milo finishes at '+clock(finish[0])+', Pip at '+clock(finish[1])+'. One tub reservation per dog.';
    let actions;
    if(packed) actions=btn('sheet','View receipt');
    else if(both) actions=btn('checkout','Record payment · $'+(extended?180:155));
    else if(proposal) actions=btn('accept-extra','Record approval · 11:00 AM · $180')+btn('decline-extra','Declined · Keep '+pickupTime+' · $155',true)+(done[0]?'':btn('done0','Mark Milo ready',true));
    else if(booked){
      actions=done.map((d,i)=>d?'':btn('done'+i,'Mark '+(i?'Pip':'Milo')+' ready')).join('');
      if(!done[1]&&!extended)actions+=btn('extra','Pip · Propose 30 more min (+$25)',true);
      actions+=btn('sheet','Visit sheet',true);
    }
    else if(available) actions=btn('book',extended?'Confirm both · $180 · '+pickupTime:'Confirm both appointments')+(agreed>630&&pickup<=630?btn('original','Family agreed to restore 10:30 AM',true):'');
    else if(clash||!extended) actions=btn('solve',baths[0]===540?'Move Pip to 9:30 AM':'Use 9:00 & 9:30 AM');
    else actions=btn('approve','Record approval · $180 · 11:00 AM')+btn('short','Restore Pip’s 60 min service',true);
    sheet='<h2 id="sheet-title">'+(packed?'Household receipt':'Visit sheet')+'</h2><p>Chen family · Friday · '+pickupTime+' pickup</p>'+['Milo','Pip'].map((n,i)=>line(n+' · '+(i&&!extended?'Bath & trim':'Full groom'),i&&!extended?'$65':'$90')+'<p>'+(i?'Jules':'Ana')+' · '+clock(baths[i])+' – '+time(finish[i])+' · Tub 1 from '+clock(baths[i])+' to '+clock(baths[i]+30)+'</p>').join('')+line(packed?'Paid · CAD':'Total · CAD','$'+(extended?180:155));
    desk.innerHTML='<div class="layout"><aside><div class="split"><h2>Chen family</h2><span class="sub">Booking #208</span></div><p class="sub">Pickup · Friday at '+pickupTime+'</p>'+
      '<div class="booking-head"><span>Pet / Groomer</span><span>Bath start</span></div>'+pet('Milo',0,'Full groom · 90 min')+pet('Pip',1,extended?'Full groom · 90 min':'Bath & trim · 60 min')+
      (booked?line('Total · CAD',extended?'$180':'$155'):'<label class="ticket"><input type="checkbox" id="extended" '+(extended?'checked':'')+'>Pip · Full groom (+30 min, +$25)</label>')+'</aside><section class="board"><div class="split"><h2>Station schedule</h2>'+tag(available,status)+'</div>'+
      timeline+
      '<div class="summary '+(available?'good':'')+'" role="status"><b>'+info+'</b><p>'+detail+'</p></div><div class="action">'+actions+'</div></section></div>';
  }
  function render(focus){
    if(salon) grooming(); else bakery();
    if(focus) desk.querySelector(focus)?.focus({preventScroll:true});
  }
  function reset(){
    state=salon?{baths:[540,540],booked:false,done:[false,false],extended:false,agreed:630,proposal:false}:{selected:[true,true,false],start:360,released:false,verified:[false,false,false]};
    render();
  }
  function preview(){
    $('paper').querySelector('article').innerHTML='<small>'+business+' · Sample only</small>'+sheet;
    $('paper').showModal();
  }
  desk.addEventListener('change',({target:t})=>{
    const i=t.dataset.order;
    if(i!==undefined)state.selected[i]=t.checked;
    if(t.dataset.pack!==undefined){
      state.verified[t.dataset.pack]=t.checked;
      return render('[data-pack="'+t.dataset.pack+'"]');
    }
    if(t.id==='start')state.start=Number(t.value);
    if(t.id.startsWith('bath'))state.baths[Number(t.id.slice(-1))]=Number(t.value);
    if(t.id==='extended')state.extended=t.checked;
    render(i!==undefined?'[data-order="'+i+'"]':'#'+t.id);
  });
  desk.addEventListener('click',e=>{
    const button=e.target.closest('button');
    if(!button)return;
    switch(button.id){
      case 'earlier':state.start=480-30*(2+Math.ceil(counts.reduce((a,v,i)=>a+(state.selected[i]?v:0),0)/18));break;
      case 'release':state.released=true;break;
      case 'unlock':state.released=false;state.verified.fill(false);break;
      case 'dispatch':case 'checkout':state.packed=true;break;
      case 'solve':state.baths=[540,570];break;
      case 'short':state.extended=false;break;
      case 'approve':state.agreed=660;break;
      case 'original':state.agreed=630;break;
      case 'book':state.booked=true;break;
      case 'extra':state.proposal=true;break;
      case 'decline-extra':state.proposal=false;break;
      case 'accept-extra':state.proposal=false;state.extended=true;state.agreed=660;break;
      case 'done0':case 'done1':state.done[Number(button.id.slice(-1))]=true;break;
      case 'sheet':return preview();
    }
    render('.action button');
    if(['release','checkout','dispatch'].includes(button.id))preview();
  });
  $('close').onclick=()=>$('paper').close();
  $('print').onclick=()=>window.print();
  $('reset').onclick=reset;
  reset();
})();
