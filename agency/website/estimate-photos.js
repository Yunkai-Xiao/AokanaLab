(() => {
  const $ = id => document.getElementById(id);
  const threads = [{complex:false}, {complex:true}];
  let state = threads[0];
  let request;
  const importHint = $('import-note').textContent;
  function cancelImport() {
    request?.abort();
    $('import').disabled = false;
    $('import-note').textContent = importHint;
  }
  const initial = {};
  for(const id of ['subject','size','stamp','first','second','pending','message','filename','warning']) initial[id] = $(id).textContent;
  const twoExteriors = {
    subject:'Exterior estimates',size:'1.6 MB',stamp:'Mon · 8:40 AM',
    first:'P-021 · Maple St', second:'P-022 · Birch St',
    pending:'Exterior · Wed reminder active',
    message:'Here’s the photo you asked for. Thanks, Sam',
    filename:'IMG_4821.jpg',
    warning:'Sam confirmed Birch St. Maple St still has its own Wednesday reminder. Neither job has changed.'
  };
  function choose(complex) {
    if(state.complex === complex) return;
    const saved = threads[Number(complex)];
    if (!$('estimate').hidden) {
      state.draft = { owner:$('owner').value, price:$('price').value };
    }
    state = saved;
    $('simple').setAttribute('aria-pressed',String(!complex));
    $('complex').setAttribute('aria-pressed',String(complex));
    for(const [id,text] of Object.entries(complex ? twoExteriors : initial)) $(id).textContent = text;
    const {held,confirmed,attached,draft,quote,replied} = saved;
    reset(confirmed);
    if (held && !confirmed) $('hold').click();
    if (attached) $('match').click();
    if (draft) {
      $('owner').value = draft.owner;
      $('price').value = draft.price;
    }
    if (quote) sent(quote.owner,quote.amount,quote.date,quote.source);
    if (replied) $('receive').click();
  }
  function status(label) {
    $(state.complex ? 'complex' : 'simple').querySelector('.state').textContent = label;
  }
  $('simple').onclick = () => choose(false);
  $('complex').onclick = () => choose(true);
  function heading(text) {
    $('title').textContent = text;
    $('title').focus({preventScroll:true});
    const target = $('desk').offsetHeight > innerHeight ? $('title').parentNode : $('desk');
    target.scrollIntoView({block: 'nearest'});
  }

  $('wrong').onclick = () => {
    $('warning').hidden = false;
    $('warning').scrollIntoView({block:'nearest'});
  };

  $('hold').onclick = () => {
    state.held = true;
    status('Awaiting address');
    $('hold').hidden = true;
    $('held').hidden = false;
    $('file-status').textContent = 'On hold · No address';
    heading('Waiting for the address');
  };

  $('confirm').onclick = () => {
    state.confirmed = true;
    status('Address confirmed');
    $('held').hidden = true;
    $('answer').hidden = $('wrong').hidden = $('match').hidden = false;
    $('file-status').textContent = 'Address confirmed';
    heading('Match the confirmed address');
  };

  $('match').onclick = () => {
    if (!$('estimate').hidden) return reset(state.confirmed);
    state.attached = true;
    status('Ready to quote');
    $('warning').hidden = $('wrong').hidden = true;
    $('match').textContent = 'Undo match';
    $('file-status').textContent = state.complex ? 'Attached to P-022' : 'Attached to P-015';
    $('outside').classList.add('attached');
    $('status').textContent = 'Photo attached · Ready to quote';
    $('estimate').hidden = false;
    heading('Prepare the exterior quote');
  };

  function reset(confirmed = false) {
    cancelImport();
    Object.assign(state,{confirmed:!!confirmed,held:false,attached:false,draft:null,quote:null,replied:false});
    status(confirmed ? 'Address confirmed' : state.complex ? 'Missing address' : 'No project ID');
    const blocked = state.complex && !confirmed;
    $('estimate').reset();
    $('wrong').textContent = state.complex ? 'Attach to P-021' : 'Attach to P-014';
    $('match').textContent = state.complex ? 'Attach to P-022' : 'Attach to P-015';
    $('file-status').textContent = confirmed ? 'Address confirmed' : blocked ? 'No address or ID' : 'No project ID';
    $('outside').classList.remove('attached');
    $('status').textContent = state.complex ? 'Exterior · Needs photo' : 'Needs photo';
    for (const id of ['warning','estimate','follow','reply','held','source','condition']) $(id).hidden = true;
    $('receive').hidden = false;
    $('match').hidden = $('wrong').hidden = blocked;
    $('answer').hidden = !confirmed;
    $('hold').hidden = !blocked;
    heading(confirmed ? 'Match the confirmed address' : blocked ? 'Address required' : 'Match attachment');
  }
  $('reset').onclick = () => reset();

  function sent(owner, amount, date, source = '') {
    state.quote = {owner, amount, date, source};
    status('Follow-up scheduled');
    $('source').hidden = !source;
    $('source').textContent = source;
    cancelImport();
    state.price = amount.toLocaleString('en-CA',{style:'currency',currency:'CAD'});
    state.owner = owner;
    const weekday = d => d.toLocaleDateString('en-CA',{weekday:'long',timeZone:'UTC'});
    const day = new Date(date);
    $('status').textContent = state.price + ' sent ' + weekday(day) + ' · ' + owner;
    day.setUTCDate(day.getUTCDate()+3);
    $('estimate').hidden = $('match').hidden = true;
    $('follow').hidden = false;
    $('next').textContent = owner + ' will get a reminder on ' + weekday(day) + ' if Sam hasn’t replied.';
    heading('Exterior follow-up scheduled');
  }
  $('estimate').onsubmit = e => {
    e.preventDefault();
    sent($('owner').value,$('price').valueAsNumber,'2026-12-14');
  };
  $('import').onclick = async () => {
    request = new AbortController();
    const {signal} = request;
    $('import').disabled = true;
    const id = state.complex ? 'P-022' : 'P-015';
    try {
      const response = await fetch('sample-estimates.json',{signal});
      if (!response.ok) throw Error('Sample unavailable');
      const rows = (await response.json()).filter(row => row.project === id);
      if (signal.aborted) return;
      if (rows.length !== 1) throw Error('No unique match');
      const row = rows[0];
      sent(row.owner,row.amountCAD,row.sent,'Sample export · ' + id + ' · Sent ' + row.sent);
    } catch {
      if (signal.aborted) return;
      $('import').disabled = false;
      $('import-note').textContent = 'Couldn’t load a unique sample record. Enter the quote below.';
    }
  };

  $('receive').onclick = () => {
    state.replied = true;
    status('Reply needed');
    $('condition').hidden = false;
    $('reply').hidden = false;
    $('receive').hidden = true;
    $('status').textContent = state.price + ' · ' + state.owner + ' to reply';
    $('next').textContent = 'Thursday reminder cancelled. ' + state.owner + ' needs to answer Sam’s stain question. ' +
      (state.complex ? 'The Wednesday reminder for Maple St remains active.' : 'The hallway quote is still waiting.');
    heading(state.complex ? 'Sam replied to P-022' : 'Sam replied to P-015');
  };
})();
