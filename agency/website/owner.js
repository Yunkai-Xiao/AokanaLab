(() => {
  const root = document.getElementById('owner');
  const params = new URLSearchParams(location.search);
  const fromDesk = params.get('source') === 'callback';
  const scopes = ['Living room', 'Living room & hallway', 'Two bedrooms'];
  const areas = ['Mount Pleasant', 'Kitsilano', 'Riley Park'];
  const scope = scopes.find((_,i)=>String(i)===params.get('work')) || scopes[1];
  const area = areas.find((_,i)=>String(i)===params.get('area')) || areas[0];
  const cash = n => '$' + n.toLocaleString('en-CA', {maximumFractionDigits:2});
  const dates = ['Mon 18', 'Tue 19', 'Wed 20', 'Thu 21', 'Fri 22'];
  const steps = ['Enquiry','Estimate','Approval','Deposit','Crew','Invoice','Paid'];
  const states = {
    lead:[0,'Callback pending'], reached:[0,'Called'], retry:[0,'Callback due'], visit:[1,'Visit booked'], price:[1,'Draft estimate'],
    waiting:[2,'Estimate sent'], stale:[2,'Follow-up due'], question:[2,'Reply needed'], revised:[2,'Estimate revised'],
    declined:[2,'Declined'], stopped:[0,'Do not contact'], deposit:[3,'Deposit due'], failed:[3,'Payment failed'],
    slot:[4,'Ready to book'], booked:[4,'Scheduled'], moving:[4,'Rescheduling'], fix:[4,'Touch-up'],
    invoice:[5,'Invoice due'], overdue:[5,'Overdue · 7d'], partial:[5,'Part paid'], paid:[6,'Paid'], closed:[6,'Closed']
  };
  const queue = [
    ['Sam Park',scope,area,fromDesk ? 'reached':'lead',0,0,null,fromDesk ? 'Callback completed by Maya. Reminder cleared.' : 'Enquiry acknowledged. Callback assigned to Maya.'],
    ['Jo Lee','Kitchen cabinets','Fairview','stale',3200,0,null,'No response after 3 days. Follow-up assigned to Maya.'],
    ['Kai Bell','Exterior trim','Marpole','booked',2400,480,0,'Deposit received. Crew A booked for Mon 18.'],
    ['Nora Chen','Two bedrooms','Kitsilano','overdue',1600,320,null,'Work signed off. Deposit credited. The final invoice is seven days late.']
  ];
  function initial() {
    return queue.map(([name,work,place,state,total,paid,date,event],i) => ({
      name,work,place,state,total,paid,date,history:[event],id:1048-i,rate:20,days:3,deposit:Math.round(total/5)
    }));
  }
  let jobs;
  let selected = 0;
  const past = [];
  const phase = j => states[j.state][0];
  const label = j => states[j.state][1];
  const sum = fn => jobs.reduce((total,j) => total + fn(j),0);
  const invoice = j => phase(j) === 5 ? Math.round((j.total-j.paid)*100)/100 : 0;
  const amount = j => {
    if (phase(j) === 5) return cash(invoice(j)) + ' due';
    if (phase(j) === 3) return cash(j.deposit) + ' due';
    if (phase(j) === 4) return dates[j.date] || 'Unscheduled';
    if (j.state === 'declined' || j.state === 'stopped') return 'Closed';
    if (phase(j) === 6) return cash(j.paid);
    return j.total ? cash(j.total) : 'Maya';
  };
  function record(j,state,event) {
    j.state=state;
    j.history.push(event);
  }
  function snapshot() {
    past.push(JSON.stringify({jobs,selected}));
    if (past.length>60) past.shift();
  }
  const play=document.getElementById('tour');
  const guide=document.getElementById('guide');
  const idleGuide=guide.textContent;
  const tourSteps=[
    ['visit','A web enquiry becomes a callback with a named owner and deadline.'],
    ['measure','Maya reaches Sam and confirms a time to measure the rooms.'],
    ['submit','Maya approves labour and materials. No payment has come in.'],
    ['wait','The estimate goes out. The financial summary includes the open quote.'],
    ['ask','Three days go by. A reminder prompts Maya to follow up.'],
    ['expand','Sam asks for trim. The automated follow-up pauses for Maya.'],
    ['accept','Maya sends the revised price. Only the new quote counts.'],
    ['collect','Sam accepts. The signed total goes up. Cash has not moved yet.'],
    ['day','The deposit clears. Monday is already taken by Kai.'],
    ['finish','Sam gets Tuesday. The crew receives the revised scope.'],
    ['late','Work is signed off. The invoice credits the deposit.'],
    ['pay','Seven days late. The balance shows up on the owner’s collection list.'],
    ['review','Payment clears. The receipt goes out and reminders stop.']
  ];
  let timer=null;
  function stopTour(note=idleGuide) {
    clearTimeout(timer);
    timer=null;
    play.textContent='Guided tour';
    guide.textContent=note;
    root.classList.remove('watching');
    root.querySelector('.up-next')?.classList.remove('up-next');
  }
  document.getElementById('play')?.addEventListener('click',()=>stopTour());
  function tourStep(i) {
    if(i===tourSteps.length) {
      stopTour('Job #1048 paid in full · '+cash(jobs[0].paid)+' received.');
      return;
    }
    const [action,caption]=tourSteps[i];
    const selector=action==='day'?'[data-day="1"]':action==='submit'?'[type="submit"]':'[data-act="'+action+'"]';
    const target=root.querySelector(selector);
    if(!target || target.disabled) return stopTour();
    target.classList.add('up-next');
    guide.textContent=(i+1)+' / '+tourSteps.length+' · '+caption;
    timer=setTimeout(()=>{
      target.click();
      tourStep(i+1);
    },3500);
  }
  play.addEventListener('click',()=>{
    if(timer!==null) return stopTour();
    snapshot();
    jobs=initial();
    selected=0;
    draw();
    play.textContent='Stop tour';
    root.classList.add('watching');
    play.closest(".work-title").scrollIntoView({block:'start'});
    tourStep(0);
  });
  const showChange = params.get('case')==='painting' ||
    (!params.has('case') && !params.has('demo') && !fromDesk && !['#demo','#compare'].includes(location.hash));
  function initScenario(){
    jobs=initial();
    selected=params.get('case')==='invoice'?3:0;
    if(showChange) {
      const sample=jobs[0];
      sample.work=scopes[1];
      sample.place=areas[0];
      sample.total=2500;
      sample.draft=['2000','500'];
      sample.history=['Site visit completed. Walls only · two coats.','Estimate sent for $2,500.','Trim requested. Follow-up paused pending review.'];
      sample.state='question';
    }
  }
  root.addEventListener('keydown',()=>stopTour());
  root.addEventListener('focusin',e=>{
    if(e.target.matches('input,:focus-visible')) stopTour();
  });
  document.addEventListener('visibilitychange',()=>{
    if(document.hidden && timer!==null) stopTour();
  });
  function draw(moveFocus=false) {
    const j=jobs[selected];
    const first=j.name.split(' ')[0];
    const choice=(id,text,secondary=false) => '<button type="button" data-act="'+id+'" class="'+(secondary?'light':'main-act')+'">'+text+'</button>';
    const primary=(id,text)=>choice(id,text);
    const alt=(id,text)=>choice(id,text,true);
    const line=(a,b)=>'<div class="item"><span>'+a+'</span><b>'+b+'</b></div>';
    const msg=(who,text)=>'<div class="message"><strong>'+who+'</strong><p>“'+text+'”</p></div>';
    const stage=phase(j);
    const due=j.total-j.paid;
    const room=j.work.toLowerCase();
    let title,info,actions,detail='';
    function panel(heading,description,buttons,body='') {
      title=heading;info=description;actions=buttons;detail=body;
    }
    const accept=primary('accept','Review acceptance');
    const decline=alt('decline','Mark declined');
    const paid=primary('pay','Record payment · '+cash(due));
    const confirmJob=primary('finish','Review sign-off');
    const waitLabel='Log no response · '+j.days+' days';
    switch(j.state) {
      case 'lead':
        panel('Callback pending', 'Website enquiry · Received today at 1:30 PM',
          primary('visit','Log call & schedule visit')+alt('miss','Log unanswered call'),
          msg('Sam Park · Enquiry','Could you quote my '+room+' in '+j.place+'? I’m free tomorrow morning.')+
          line('Assigned to','Maya')+line('Callback due','Today · 2:00 PM')+line('Available visit','Tomorrow · 10:00 AM'));
        break;
      case 'reached':
        panel('Site visit pending', 'Callback completed · Appointment not yet confirmed',
          primary('visit','Schedule site visit')+alt('stop','Mark do not contact'),
          line('Scope',j.work)+line('Neighbourhood',j.place)+line('Maya · Available','Tomorrow · 10:00 AM'));
        break;
      case 'retry':
        panel('Callback rescheduled', 'No answer at 2:00 PM · One attempt remaining',
          primary('visit','Log call & schedule visit')+alt('stop','Mark do not contact'),
          line('Assigned to','Maya')+line('Next attempt','Today · 4:00 PM')+line('Available visit','Tomorrow · 10:00 AM'));
        break;
      case 'visit':
        panel('Site visit confirmed', 'On-site estimate · Measurements and finish pending',
          primary('measure','Complete visit & draft estimate')+alt('resite','Reschedule visit'),
          line('Appointment',j.movedVisit?'Thursday · 3:00 PM':'Tomorrow · 10:00 AM')+line('Scope',j.work)+line('Estimator','Maya'));
        break;
      case 'price': {
        const amounts=j.work===scopes[0]?[1200,300]:j.work===scopes[2]?[1800,450]:[2000,500];
        const input=(name,value)=>'<input type="number" min="0" max="50000" step="1" required id="'+name+'" value="'+value+'">';
        const terms=(name,options,unit)=>'<select id="'+name+'">'+options.map(v=>'<option value="'+v+'">'+(v?v+unit:'No deposit')+'</option>').join('')+'</select>';
        panel('Draft estimate', j.work+' · Walls only · Two coats · CAD before tax',
          '<button class="main-act" type="submit">Approve & send estimate</button>',
          '<label>Labour '+input('labour',amounts[0])+'</label><label>Paint & supplies '+input('paint',amounts[1])+'</label>'+
          '<label>Deposit policy '+terms('rate',[0,10,20,30,50],'%')+'</label><label>Follow-up after '+terms('days',[2,3,5,7],' days')+'</label>'+
          '<div id="draft"></div>');
        break;
      }
      case 'waiting':
      case 'revised':
        panel(j.state==='waiting'?'Estimate sent':'Revised estimate sent','Awaiting customer approval · Follow-up scheduled',
          (j.state==='revised'?accept+alt('wait',waitLabel):primary('wait',waitLabel)+alt('accept','Review acceptance'))+decline,
          line('Estimate #'+j.id+(j.expanded?' · v2':''),cash(j.total))+line('Deposit on approval',j.rate?j.rate+'%':'Not required')+line('Follow-up','Maya · in '+j.days+' days'));
        break;
      case 'stale':
        panel('Estimate follow-up due', 'No response for '+j.days+' days · Assigned to Maya',
          (j.expanded?accept:primary('ask','Log change request')+alt('accept','Review acceptance'))+decline,
          line('Estimate #'+j.id,cash(j.total))+msg('Follow-up draft · Maya','Hi '+first+', any questions about the '+room+' estimate before you decide?'));
        break;
      case 'question':
        panel('Scope change requested', 'Follow-up paused pending estimate review',
          primary('expand','Review revised estimate')+alt('keep','Retain original scope')+decline,
          msg(j.name+' · Reply',j.id===1047?'Can you include new pulls for the cabinets?':'Can you paint the trim as well?')+
          line('Current estimate',cash(j.total))+line('Proposed addition','+ $300')+line('Revised total',cash(j.total+300)));
        break;
      case 'declined':
      case 'stopped':
        panel(j.state==='declined'?'Estimate declined':'Do not contact', 'Follow-up cancelled · No crew reservation',
          primary('next','Next job'),line('Outcome',label(j))+line('Payments received','$0'));
        break;
      case 'deposit':
      case 'failed':
        panel(j.state==='failed'?'Deposit payment failed':'Deposit pending',
          j.state==='failed'?'Payment review assigned to Maya · Scheduling on hold':'Estimate accepted · Scheduling requires a cleared deposit',
          primary('collect','Record deposit · '+cash(j.deposit))+(j.state==='deposit'?alt('fail','Log failed payment'):''),
          line('Contract value',cash(j.total))+line('Deposit · '+j.rate+'%',cash(j.deposit))+line('Balance on completion',cash(j.total-j.deposit)));
        break;
      case 'slot':
      case 'moving': {
        const calendar=dates.map((day,index)=>{
          const booked=jobs.find(other=>other.date===index);
          return '<button type="button" class="day" data-day="'+index+'" '+(booked?'disabled':'')+'>'+day+'<b>'+(booked?booked.name.split(' ')[0]:'Book')+'</b></button>';
        }).join('');
        panel(j.state==='moving'?'Reschedule work order':'Crew availability',
          j.state==='moving'?'Current booking held for '+dates[j.date]+' · Reminder paused':j.rate?'Deposit received · One crew day required':'Estimate accepted · No deposit required',
          j.state==='moving'?alt('keepdate','Keep current date'):'',line('Crew A · January','8:00 AM – 4:00 PM')+'<div class="calendar">'+calendar+'</div>');
        break;
      }
      case 'booked':
      case 'fix':
        panel(j.state==='fix'?'Touch-up required':'Work order scheduled',
          j.state==='fix'?'Unfinished edge reported · Billing on hold pending sign-off':'Crew A · Customer sign-off required before billing',
          confirmJob+(j.state==='booked'?alt('move','Reschedule')+alt('issue','Log touch-up'):''),
          line('Crew A · '+dates[j.date],j.place)+line('Scope',j.work)+line('Balance on completion',cash(due)));
        break;
      case 'invoice':
      case 'overdue':
      case 'partial':
        panel(j.state==='overdue'?'Invoice overdue':j.state==='partial'?'Partial payment received':'Invoice issued',
          j.state==='overdue'?'7 days past due · Assigned to owner for review':'Payment outstanding · Reminders active',
          paid+(j.state==='invoice'?alt('late','Flag overdue · 7 days'):'')+(j.state!=='partial'?alt('part','Record 50% payment'):''),
          line('Invoice #'+j.id,cash(j.total))+line('Payments received','− '+cash(j.paid))+line('Balance due',cash(due))+
          (j.state==='overdue'?msg('Payment reminder · Draft','Hi '+first+', our records show '+cash(due)+' outstanding on invoice #'+j.id+'. Could you check on your end?'):''));
        break;
      case 'paid':
      case 'closed':
        panel(j.state==='paid'?'Invoice paid':'Job closed', 'Receipt issued · Payment reminders cancelled',
          j.state==='paid'?primary('review','Request feedback & close')+alt('close','Close without contact'):primary('next','Next job'),
          line('Deposit',cash(j.deposit))+line('Final payments',cash(j.paid-j.deposit))+line('Total received',cash(j.paid))+line('Balance due','$0'));
        break;
    }
    const pending=sum(job=>phase(job)===2&&job.state!=='declined'?job.total:0);
    const contracts=sum(job=>phase(job)>=3?job.total:0);
    const metric=(name,value,tip)=>'<div><small>'+name+'</small><strong>'+cash(value)+'</strong><small>'+tip+'</small></div>';
    const rows=jobs.map((job,i)=>'<button type="button" data-job="'+i+'" aria-pressed="'+(i===selected)+'"><b>'+job.name+'</b><span>'+amount(job)+'</span><small>'+job.work+'</small><small class="'+(['stale','overdue','failed','fix','retry'].includes(job.state)?'alert':'')+'">'+label(job)+'</small></button>').join('');
    const progress=steps.map((step,i)=>i===3&&!j.rate?'':'<span class="'+(i===stage?'here':i<stage?'past':'')+'">'+step+'</span>').join('');
    const notes=j.history.map(event=>'<p>'+event+'</p>').join('');
    const docName=stage===6?'Receipt':stage===5?'Invoice':stage===4?'Work order':'Estimate';
    const preview=j.total && j.state!=='declined'?'<button type="button" data-act="document">View '+docName.toLowerCase()+' ↗</button>':'';
    root.dataset.stage=j.state;
    const ledgerOpen = root.querySelector('.ledger')?.open;
    root.innerHTML=
      '<div class="owner-bar"><b>All jobs <span>4</span></b><button type="button" data-act="undo" '+(past.length?'':'disabled')+'>Undo</button><button type="button" data-act="reset">Reset</button><button type="button" data-act="export">Export CSV ↓</button></div>'+
      '<div class="owner-grid"><div class="owner-queue">'+rows+'</div>'+
      '<div class="owner-body"><div class="job-heading"><div><b>'+j.name+'</b><span>#'+j.id+' · '+j.place+'</span></div>'+preview+'</div>'+
      '<div class="job-path" aria-label="Job progress">'+progress+'</div>'+
      '<h3 tabindex="-1">'+title+'</h3><p class="info">'+info+'</p>'+
      '<form class="decision"><div class="document">'+detail+'</div><div class="operations">'+actions+'</div></form>'+
      '<div class="history" aria-live="polite"><p><b>Activity</b> '+j.history.at(-1)+'</p>'+(j.history.length>1?'<details><summary>Job history ('+j.history.length+')</summary>'+notes+'</details>':'')+'</div></div></div>'+
      '<details class="ledger" '+(ledgerOpen?'open':'')+'><summary>Financial summary · CAD</summary><div class="figures" aria-live="polite">'+metric('Open estimates',pending,'Awaiting a decision')+metric('Contract value',contracts,'All accepted estimates')+metric('Cash received',sum(job=>job.paid),'Including deposits')+metric('Unpaid invoices',sum(invoice),'Outstanding balance')+'</div></details>';
    const draft=root.querySelector('#draft');
    if (draft) {
      const rate=root.querySelector('#rate');
      const days=root.querySelector('#days');
      rate.value=j.rate;
      days.value=j.days;
      if(j.draft) {
        root.querySelector('#labour').value=j.draft[0];
        root.querySelector('#paint').value=j.draft[1];
      }
      const update=()=>{
        const labour=root.querySelector('#labour'),paint=root.querySelector('#paint');
        j.draft=[labour.value,paint.value];
        j.rate=Number(rate.value);
        j.days=Number(days.value);
        const total=labour.valueAsNumber+paint.valueAsNumber;
        labour.setCustomValidity(total<100?'Enter an estimate of at least $100.':'');
        draft.innerHTML=line('Estimate total',Number.isFinite(total)?cash(total):'—')+
          line('Deposit on approval',Number.isFinite(total)?cash(total*j.rate/100):'—');
      };
      root.querySelector('form').addEventListener('input',update);
      update();
    }
    if(preview) root.querySelector('[data-act="document"]').addEventListener('click',()=>{
      const doc=document.createElement('dialog');
      doc.id='job-paper';
      doc.setAttribute('aria-label',docName+' for '+j.name);
      const items=j.draft?line('Labour',cash(+j.draft[0]))+line('Paint & supplies',cash(+j.draft[1])):line('Original scope',cash(j.total-(j.addition||0)));
      doc.innerHTML='<div class="paper-top"><strong>West Pine Painting</strong><button aria-label="Close document">×</button></div>'+
        '<small>Sample only · CAD · No tax calculation</small><h2>'+docName+' #'+j.id+'</h2>'+
        '<b>'+j.name+' · '+j.place+'</b><p>'+j.work+(j.expanded?' · Estimate v2':'')+'</p>'+
        '<div class="document">'+items+(j.expanded?line('Scope change',cash(j.addition)):'')+line('Total',cash(j.total))+
        (stage===2?line('Deposit on approval · '+j.rate+'%',cash(j.total*j.rate/100)):line('Paid to date',cash(j.paid)))+
        (stage===3?line('Deposit due',cash(j.deposit)):'')+
        (stage===4?line('Crew A',dates[j.date]||'Not scheduled'):'')+
        (stage>=5?line('Balance due',cash(invoice(j))):'')+'</div>'+
        (j.approval?'<p><b>Approval · Sample email</b><br>'+j.approval+'</p>':'')+
        (j.signoff?'<p><b>Sign-off · Sample email</b><br>'+j.signoff+'</p>':'')+
        '<small>'+label(j)+' · Fictional job, no payment requested.</small><button class="main-act">Print / Save PDF</button>';
      document.body.append(doc);
      doc.querySelector('button').onclick=()=>doc.close();
      doc.querySelector('.main-act').onclick=()=>window.print();
      doc.addEventListener('close',()=>doc.remove(),{once:true});
      doc.showModal();
    });
    if(moveFocus && timer===null) {
      root.querySelector('h3').focus({preventScroll:true});
      const top=root.getBoundingClientRect().top;
      if(top<0 || top>innerHeight*0.45) root.scrollIntoView({block:'start'});
    }
  }
  function download() {
    const lines=[['Job','Customer','Neighbourhood','Work','Stage','Quote CAD','Accepted CAD','Collected CAD','Invoice due CAD','Crew day','Deposit %','Follow-up days','History'],
      ...jobs.map(j=>[j.id,j.name,j.place,j.work,label(j),j.total,phase(j)>=3?j.total:0,j.paid,invoice(j),dates[j.date]||'',j.rate,j.days,j.history.join(' | ')])];
    const csv=lines.map(row=>row.map(v=>'"'+String(v).replaceAll('"','""')+'"').join(',')).join('\r\n');
    const link=document.createElement('a');
    link.href=URL.createObjectURL(new Blob(['\uFEFF',csv],{type:'text/csv;charset=utf-8'}));
    link.download='West-Pine-sample-jobs.csv';
    link.click();
    setTimeout(()=>URL.revokeObjectURL(link.href),1000);
  }
  root.addEventListener('submit',e=>{
    e.preventDefault();
    const j=jobs[selected];
    if(j.state!=='price')return;
    const labour=root.querySelector('#labour').valueAsNumber;
    const paint=root.querySelector('#paint').valueAsNumber;
    snapshot();
    j.total=labour+paint;
    record(j,'waiting','Sent '+cash(j.total)+' estimate. Labour '+cash(labour)+', supplies '+cash(paint)+'. Follow-up in '+j.days+' days.');
    draw(true);
  });
  function reply(j,act){
    return act==='accept' ?
      'I approve estimate #'+j.id+' (v'+(j.expanded?2:1)+') for '+j.work+' at '+cash(j.total)+'.' :
      (j.state==='fix'?'The touch-up is complete. ':'')+'I have inspected the work at '+j.place+' and approve the completed job.';
  }
  function reviewEstimate(j,confirm){
    const box=document.createElement('dialog');
    box.id='job-paper';
    box.setAttribute('aria-labelledby','revision-title');
    box.innerHTML='<div class="paper-top"><strong>West Pine Painting</strong><button aria-label="Cancel">×</button></div>'+
      '<h2 id="revision-title">Estimate #'+j.id+' · v2</h2><p>'+j.name+' · '+j.place+'</p>'+
      '<form><div class="document"><div class="item"><span>'+j.work+'</span><b>'+cash(j.total)+'</b></div>'+
      '<label>'+(j.id===1047?'Cabinet pulls':'Trim')+' · CAD<input id="addition" type="number" min="0.01" max="99999" step="0.01" value="300" required></label>'+
      '<div class="item"><span>Revised total</span><b id="revised"></b></div></div>'+
      '<small>Replaces v1 · Sample only, no email sent</small><button id="resend" class="main-act">Send revised estimate</button></form>';
    document.body.append(box);
    const input=box.querySelector('input');
    input.oninput=()=>{box.querySelector('#revised').textContent=input.validity.valid?cash(j.total+input.valueAsNumber):'—'};
    input.oninput();
    box.querySelector('button').onclick=()=>box.close();
    box.querySelector('form').onsubmit=e=>{
      e.preventDefault();
      const addition=input.valueAsNumber;
      box.close();
      box.remove();
      confirm(addition);
    };
    box.addEventListener('close',()=>box.remove(),{once:true});
    box.showModal();
  }
  function reviewReply(j,act,confirm){
    const accepting=act==='accept';
    const box=document.createElement('dialog');
    box.id='job-paper';
    box.setAttribute('aria-labelledby','reply-title');
    box.innerHTML='<div class="paper-top"><strong>West Pine Painting</strong><button aria-label="Cancel">×</button></div>'+
      '<h2 id="reply-title">'+(accepting?'Estimate approval':'Completion sign-off')+'</h2>'+
      '<small>'+j.name+' · Sample email reply</small><blockquote>“'+reply(j,act)+'”</blockquote>'+
      '<p>'+(accepting?'Deposit on approval · '+cash(Math.round(j.total*j.rate)/100):'Invoice balance · '+cash(j.total-j.paid))+'</p>'+
      '<button id="confirm-reply" class="main-act">'+(accepting?'Save approval':'Save sign-off & issue invoice')+'</button>';
    document.body.append(box);
    box.querySelector('button').onclick=()=>box.close();
    box.querySelector('#confirm-reply').onclick=()=>{box.close();box.remove();confirm()};
    box.addEventListener('close',()=>box.remove(),{once:true});
    box.showModal();
  }
  root.addEventListener('click',e=>{
    if(e.isTrusted) stopTour();
    const button=e.target.closest('button');
    if(!button||button.disabled||button.type==='submit')return;
    const {job,act,day}=button.dataset;
    const j=jobs[selected];
    if(job!==undefined) {selected=Number(job);draw(true);return}
    if(act==='document')return;
    if(act==='expand' && timer===null && !button.dataset.addition){
      reviewEstimate(j,addition=>{button.dataset.addition=String(addition);button.click()});
      return;
    }
    if((act==='accept'||act==='finish') && timer===null && !button.hasAttribute('data-reviewed')){
      reviewReply(j,act,()=>{button.dataset.reviewed='true';button.click()});
      return;
    }
    if(act==='export') {download();return}
    if(act==='undo') {
      if (past.length) ({jobs,selected}=JSON.parse(past.pop()));
      draw(true);return;
    }
    if(act==='next') {
      const other=jobs.findIndex((item,i)=>i!==selected&&!['closed','stopped','declined'].includes(item.state));
      selected=other===-1?(selected+1)%jobs.length:other;
      draw(true);return;
    }
    snapshot();
    if(day!==undefined) {
      const index=Number(day);
      if(jobs.some(other=>other.date===index))return;
      const old=dates[j.date];
      j.date=index;
      record(j,'booked',(old?old+' released. Old reminder cancelled. ':'')+'Crew A booked for '+dates[index]+'. Work order created and visit reminder set.');
    } else switch(act) {
      case 'reset':initScenario();break;
      case 'miss':record(j,'retry','Call unanswered at 2:00 PM. Retry assigned to Maya.');break;
      case 'stop':record(j,'stopped','Contact blocked. Pending callbacks cancelled.');break;
      case 'visit':record(j,'visit','Site visit confirmed for tomorrow at 10:00 AM. Callback completed.');break;
      case 'resite':
        j.movedVisit=!j.movedVisit;
        record(j,'visit','Old reminder cancelled. Visit moved to '+(j.movedVisit?'Thursday at 3:00 PM.':'tomorrow at 10:00 AM.'));break;
      case 'measure':record(j,'price','Visit complete. Maya confirmed wall measurements and two coats.');break;
      case 'wait':record(j,'stale','No response after '+j.days+' days. Follow-up assigned to Maya.');break;
      case 'ask':record(j,'question','Change request received. Estimate follow-up paused.');break;
      case 'expand':
        j.expanded=true;
        j.addition=Number(button.dataset.addition||300);
        j.total=Math.round((j.total+j.addition)*100)/100;
        j.work+=j.id===1047?' + pulls':' + trim';
        record(j,'revised','Revised quote sent for '+cash(j.total)+'. Prior quote replaced.');break;
      case 'keep':record(j,'revised','Maya explained the original scope. Price unchanged.');break;
      case 'decline':record(j,'declined','Customer declined. Quote removed from pipeline. Follow-ups stopped.');break;
      case 'accept':
        j.approval=reply(j,act);
        j.history.push(j.name+' · Email approval · '+j.approval);
        j.deposit=Math.round(j.total*j.rate)/100;
        record(j,j.rate?'deposit':'slot','Accepted at '+cash(j.total)+'. Quote reminders cancelled. '+(j.rate?'Deposit requested.':'No deposit required.'));break;
      case 'fail':record(j,'failed','Payment failed. No cash posted or crew day held.');break;
      case 'collect':
        j.paid=j.deposit;
        record(j,'slot',cash(j.paid)+' deposit cleared. Ready for scheduling.');break;
      case 'move':record(j,'moving','Reschedule requested. Current day held until the replacement is confirmed.');break;
      case 'keepdate':record(j,'booked','Original day reconfirmed. Reminder restored.');break;
      case 'issue':record(j,'fix','Touch-up assigned to Crew A. Billing on hold.');break;
      case 'finish':
        j.signoff=reply(j,act);
        j.history.push(j.name+' · Email sign-off · '+j.signoff);
        record(j,'invoice','Signed off on '+dates[j.date]+'. Invoice issued for '+cash(j.total-j.paid)+'.');break;
      case 'late':record(j,'overdue','Invoice overdue by 7 days. Payment review assigned to owner.');break;
      case 'part':{
        const amount=Math.round((j.total-j.paid)*50)/100;
        j.paid=Math.round((j.paid+amount)*100)/100;
        record(j,'partial',cash(amount)+' received. Collection task stays open.');break;
      }
      case 'pay':
        j.paid=j.total;
        record(j,'paid','Balance cleared. Receipt issued and payment reminders cancelled.');break;
      case 'review':record(j,'closed','Feedback invitation sent with permission. No further reminders.');break;
      case 'close':record(j,'closed','Closed without requesting feedback.');break;
    }
    draw(true);
  });
  initScenario();
  draw();
})();
