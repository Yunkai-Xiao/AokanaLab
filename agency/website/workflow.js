(() => {
  const $ = id => document.getElementById(id);
  const salon = new URLSearchParams(location.search).get('case') === 'salon';
  const business = salon ? 'Cove Grooming' : 'Alder Bread Co.';
  document.title = business + ' · Interactive portfolio | AokanaLab';
  document.body.classList.toggle('salon', salon);
  const clip = salon ? 'salon' : 'bakery';
  $('topic').textContent = salon ? 'One tub, two groomers' : 'Fitting in a late order';
  $('duration').textContent = salon ? 'Watch the schedule · 0:15' : 'Watch the bake plan · 0:19';
  $('film').poster = 'videos/'+clip+'.webp';
  $('film').innerHTML =
    '<source src="videos/'+clip+'-mobile.mp4" type="video/mp4" media="(max-width: 600px)">'+
    '<source src="videos/'+clip+'.mp4" type="video/mp4">'+
    '<track kind="captions" srclang="en" label="English" src="videos/'+clip+'.vtt" default>';
  $('discuss').href = $('question').href = 'index.html?topic='+clip+'#contact';
  $('sector').textContent = salon ? 'Pet grooming · Prototype' : 'Wholesale bakery · Prototype';
  $('headline').textContent = salon ? 'Two dogs. One pickup.' : 'The 8 AM bread run.';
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
  const logo = salon ? '<path d="M6 21Q16 5 26 21C31 32 20 27 16 27S1 32 6 21Z"/><ellipse cx="4" cy="12" rx="2.5" ry="4"/><ellipse cx="11" cy="6" rx="2.5" ry="4"/><ellipse cx="21" cy="6" rx="2.5" ry="4"/><ellipse cx="28" cy="12" rx="2.5" ry="4"/>'
    : '<path d="M3 23C-2 11 8 6 16 6S34 11 29 23Q16 28 3 23ZM10 8L7 15M18 7L15 14M25 9L22 16"/>';
  const brand = '<div class="brand"><strong><svg aria-hidden="true" viewBox="0 0 32 32">'+logo+'</svg>'+business+'</strong><span>Friday · '+(salon?'Kitsilano':'Mount Pleasant')+'</span></div>';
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
    const {selected,start,released,packed} = state;
    const total = counts.reduce((n,v,i)=>n+(selected[i]?v:0),0);
    const loads = Math.ceil(total/18);
    const ready = start+(loads+1)*30;
    const latest = 480-(loads+1)*30;
    const late = ready>480;
    const status = !total?'No orders':packed?'Dispatched':released?'Released':late?'Pickup at risk':'On schedule';
    const tickets = shops.map((shop,i)=>'<label class="ticket"><input type="checkbox" data-order="'+i+'" '+(selected[i]?'checked':'')+' '+(released?'disabled':'')+'><span><b>'+shop+'</b><em>'+(i===2?'Late request · #426':'Confirmed · #'+(424+i))+'</em></span><strong>'+counts[i]+'</strong></label>').join('');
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
      runs+='<div class="run"><div><b>Load 0'+(n+1)+'</b><span>'+clock(at)+' – '+clock(at+30)+'</span></div><div class="trays" aria-hidden="true">'+Array.from({length:18},(_,i)=>'<i class="'+(i<amount?'filled':'')+'"></i>').join('')+'</div><strong>'+amount+' / 18</strong></div>';
      bakeList+=line(clock(at)+' – '+clock(at+30),amount+' loaves · Pack at '+clock(at+60))+'<p>'+split+'</p>';
    }
    shops.forEach((name,i)=>{if(selected[i])packList+=line(name,counts[i]+' loaves')});
    sheet='<h2 id="sheet-title">Production sheet</h2><p>Friday · Sourdough · '+total+' loaves · '+loads+' loads</p>'+bakeList+'<h3>Van manifest · 8:00 AM</h3>'+packList;
    const info=!total?'Select an order for this run.':packed?'Van manifest closed · '+total+' loaves dispatched':late?'Ready at '+time(ready)+' · '+(ready-480)+' min late':'Ready at '+time(ready)+' · '+(ready===480?'Pickup at 8:00 AM':(480-ready)+' min before pickup');
    const detail=packed?'All selected orders packed.':late?'The final load needs 30 minutes to cool. Start by '+time(latest)+' or move an order to another run.':released?'Production sheet released. Check each café’s allocation before dispatch.':'30 min per load plus 30 min cooling. The next load can bake while the previous one cools.';
    const actions=!total?'':packed?btn('sheet','View production sheet'):released?btn('sheet','View production sheet')+btn('dispatch','Confirm packing & dispatch',true)+btn('unlock','Revise plan',true):late?btn('earlier','Start at '+time(latest)):btn('release','Release production sheet');
    desk.innerHTML=brand+'<div class="layout"><aside><small>Wholesale · Route 01</small><h2>Morning orders</h2><p class="sub">Country sourdough · 750 g</p>'+tickets+line('Selected for delivery',total+' loaves')+
      '</aside><section class="board"><div class="split"><h2>Oven schedule</h2>'+tag(total&&!late,status)+'</div>'+line('First load · Oven A',picker('start','First load',[330,360,390,420,450],start,time,released))+runs+
      '<div class="summary '+(total&&!late?'good':'')+'" role="status"><b>'+info+'</b><p>'+(total?detail:'No production sheet available.')+'</p></div><div class="action">'+actions+'</div></section></div>';
  }
  function pet(name,index,service){
    const color=index?'#f2c280':'#76482f';
    const svg='<svg viewBox="0 0 54 54" aria-hidden="true"><circle cx="27" cy="27" r="27" fill="#e6eafa"/><path d="M11 27Q8 5 27 9Q46 5 43 27V35Q27 52 11 35Z" fill="'+color+'"/><path d="M17 10Q2 10 4 31Q13 39 17 10M37 10Q52 10 50 31Q41 39 37 10" fill="#49301f"/><ellipse cx="27" cy="34" rx="12" ry="9" fill="#ffefd6"/><path d="M22 30Q27 27 32 30Q27 39 22 30" fill="#231e25"/><circle cx="20" cy="24" r="2"/><circle cx="34" cy="24" r="2"/></svg>';
    return '<div class="pet">'+svg+'<div><b>'+name+'</b><p class="sub">'+service+'</p><label>Bath start'+picker('bath'+index,name+' bath start',[540,570],state.baths[index],time,state.booked)+'</label></div></div>';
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
    const slot=(start,units,label,css='')=>'<div class="slot '+css+'" style="grid-column:'+((start-540)/30+1)+' / span '+units+'">'+label+'</div>';
    const track=(name,content)=>'<div class="track"><b>'+name+'</b><div>'+content+'</div></div>';
    const timeline=track('Tub 1',clash?slot(baths[0],1,'Clash','conflict'):slot(baths[0],1,'Milo')+slot(baths[1],1,'Pip'))+
      ['Ana','Jules'].map((name,i)=>track(name,slot(baths[i],1,'Bath')+slot(baths[i]+30,(finish[i]-baths[i])/30-1,i?'Pip':'Milo','cut'))).join('');
    const info=packed?'Checked out together · $'+(extended?180:155):both?'Pickup notice ready':booked?done.filter(Boolean).length+' of 2 pets ready · Pickup notice on hold':clash?'Double booking · '+time(baths[0]):late?'Earliest pickup · '+time(pickup):'Shared pickup · '+pickupTime;
    let detail;
    if(packed) detail='Household receipt issued.';
    else if(both) detail='“Milo and Pip are both ready. We’ll see you at '+pickupTime+'.”';
    else if(proposal) detail='Pip needs extra time for matting. Ask the family to approve 30 more minutes, $25 extra ($180 total) and an 11:00 AM pickup.';
    else if(booked) detail=(extended?'Full groom approved · $180 total. ':'')+'One family notice at '+pickupTime+' once both groomers mark their dog ready.';
    else if(clash) detail='Both appointments need the only tub for the first 30 minutes.';
    else if(late) detail='Confirm a later pickup with the family or adjust the services.';
    else if(agreed>630) detail='Family approved the new pickup. The 10:30 notice is cancelled.';
    else detail='Milo finishes at '+clock(finish[0])+', Pip at '+clock(finish[1])+'. One tub reservation per dog.';
    let actions;
    if(packed) actions=btn('sheet','View receipt');
    else if(both) actions=btn('checkout','Check out both · $'+(extended?180:155));
    else if(proposal) actions=btn('accept-extra','Record approval · 11:00 AM · $180')+btn('decline-extra','Declined · Keep '+pickupTime+' · $155',true)+(done[0]?'':btn('done0','Mark Milo ready',true));
    else if(booked){
      actions=done.map((d,i)=>d?'':btn('done'+i,'Mark '+(i?'Pip':'Milo')+' ready')).join('');
      if(!done[1]&&!extended)actions+=btn('extra','Pip · Propose 30 more min (+$25)',true);
      actions+=btn('sheet','Visit sheet',true);
    }
    else if(available) actions=btn('book','Confirm both appointments')+(agreed>630&&pickup<=630?btn('original','Family agreed to restore 10:30 AM',true):'');
    else if(clash||!extended) actions=btn('solve',baths[0]===540?'Move Pip to 9:30 AM':'Use 9:00 & 9:30 AM');
    else actions=btn('approve','Record family approval for 11:00 AM')+btn('short','Restore Pip’s 60 min service',true);
    sheet='<h2 id="sheet-title">'+(packed?'Household receipt':'Visit sheet')+'</h2><p>Chen family · Friday · '+pickupTime+' pickup</p>'+['Milo','Pip'].map((n,i)=>line(n+' · '+(i?'Jules':'Ana'),clock(baths[i])+' – '+time(finish[i]))+line('Tub 1 · '+clock(baths[i])+' – '+clock(baths[i]+30),i?extended?'$90':'$65':'$90')).join('')+line(packed?'Paid · CAD':'Total · CAD','$'+(extended?180:155));
    desk.innerHTML=brand+'<div class="layout"><aside><small>Household booking · #208</small><h2>Chen family</h2><p class="sub">One pickup · Friday at '+pickupTime+'</p><div class="pets">'+pet('Milo',0,'Ana · Full groom · 90 min')+pet('Pip',1,extended?'Jules · Full groom · 90 min':'Jules · Bath & trim · 60 min')+'</div>'+
      (booked?'':'<label class="ticket"><input type="checkbox" id="extended" '+(extended?'checked':'')+'>Pip · Full groom (+30 min)</label>')+'</aside><section class="board"><div class="split"><h2>Station schedule</h2>'+tag(available,status)+'</div>'+
      '<div class="time"><span>9:00</span><span>9:30</span><span>10:00</span><span>10:30</span><span>11:00</span></div>'+timeline+
      '<div class="summary '+(available?'good':'')+'" role="status"><b>'+info+'</b><p>'+detail+'</p></div><div class="action">'+actions+'</div></section></div>';
  }
  function render(focus){
    if(salon) grooming(); else bakery();
    if(focus) desk.querySelector(focus)?.focus({preventScroll:true});
  }
  function reset(){
    state=salon?{baths:[540,540],booked:false,done:[false,false],extended:false,agreed:630,proposal:false}:{selected:[true,true,false],start:390,released:false};
    render();
  }
  function preview(){
    $('paper').querySelector('article').innerHTML='<small>'+business+' · Sample only</small>'+sheet;
    $('paper').showModal();
  }
  desk.addEventListener('change',({target:t})=>{
    const i=t.dataset.order;
    if(i!==undefined)state.selected[i]=t.checked;
    if(t.id==='start')state.start=Number(t.value);
    if(t.id.startsWith('bath'))state.baths[Number(t.id.slice(-1))]=Number(t.value);
    if(t.id==='extended')state.extended=t.checked;
    render(i!==undefined?'[data-order="'+i+'"]':'#'+t.id);
  });
  desk.addEventListener('click',e=>{
    const button=e.target.closest('button');
    if(!button)return;
    switch(button.id){
      case 'earlier':state.start=480-30*(1+Math.ceil(counts.reduce((a,v,i)=>a+(state.selected[i]?v:0),0)/18));break;
      case 'release':state.released=true;break;
      case 'unlock':state.released=false;break;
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
