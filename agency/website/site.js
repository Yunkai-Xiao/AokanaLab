const byId = id => document.getElementById(id);
const menu = byId('menu');
function showMenu(open) {
  menu.setAttribute('aria-expanded', String(open));
  byId('nav').classList.toggle('open', open);
}
menu.addEventListener('click', () => showMenu(menu.getAttribute('aria-expanded') !== 'true'));
document.querySelector('header').addEventListener('click', e => {
  if (e.target.closest('a')) showMenu(false);
});
document.addEventListener('keydown', e => {
  if (e.key === 'Escape' && menu.getAttribute('aria-expanded') === 'true') {
    showMenu(false);
    menu.focus();
  }
});

const examples = {
  quote: {
    customer: 'Sam · Painting estimate',
    message: '“We’d like the living room and hallway painted before we move in. Can we get a quote?”',
    location: 'Mount Pleasant, Vancouver',
    stages: {
      start: ['The photos are missing', 'Sam filled in the form but left out the room photos. The estimator gets a task to request them, linked to the original enquiry.', {'Photos arrive': 'photos'}],
      photos: ['Ready for an estimate', 'Both photos are attached to Sam’s request. Your estimator checks the scope and decides on the price.', {'Send sample quote': 'sent'}],
      sent: ['Waiting for Sam', 'The team will get a task in three days if Sam hasn’t replied. What happens first?', {'Skip ahead 3 days': 'due', 'Sam replies': 'reply'}],
      reply: ['The reminder pauses', 'Sam has a question about the paint finish. The estimator takes over the conversation and the follow-up task is cancelled.'],
      due: ['Time to check in', 'Sam hasn’t replied. The estimator gets a reminder to check for questions before following up personally.', {'Sam accepts': 'won', 'Sam declines': 'lost'}],
      won: ['Ready for scheduling', 'Follow-ups stop. The crew gets the job details and confirms a start date with Sam.'],
      lost: ['The quote is closed', 'No more reminders. Your estimator can record why Sam declined.']
    }
  },
  call: {
    customer: 'Alex · Plumbing call',
    message: '“Could someone call me back about getting a kitchen tap installed next week?”',
    location: 'Kitsilano, Vancouver',
    stages: {
      start: ['9:00 am · Missed call', 'Alex left a voicemail. The coordinator gets one callback task with a ten-minute target.', {'Skip ahead 8 minutes': 'pending', 'Return call': 'done'}],
      pending: ['9:08 am · Two minutes left', 'The shift lead sees the same open task. A text acknowledgement wouldn’t count as a callback.', {'Return call': 'done', 'Miss deadline': 'late'}],
      late: ['9:11 am · Callback overdue', 'The backup coordinator takes over. The missed deadline stays on the record even after the call is returned.', {'Backup calls Alex': 'recovered'}],
      done: ['Called back on time', 'The coordinator has spoken with Alex. Alerts stop and a technician checks availability for next week.'],
      recovered: ['Reached after the deadline', 'The task is now closed. The team can review why the handoff ran late.']
    }
  },
  booking: {
    customer: 'Jo · Grooming request',
    message: '“Can I bring Milo in for a full groom this Friday afternoon? He’s a large golden retriever.”',
    location: 'Riley Park, Vancouver',
    stages: {
      start: ['A request, pending review', 'The groomer checks Milo’s coat and appointment history before deciding how much time to reserve. Jo receives an acknowledgement only.', {'Approve Friday at 2 pm': 'approved'}],
      approved: ['Friday at 2 pm is confirmed', 'Jo receives a confirmation. A reminder arrives three days before the visit, ahead of the salon’s 48-hour cancellation deadline.', {'Jo needs a new time': 'change', 'Jo confirms': 'visit'}],
      change: ['Reschedule requested', 'The receptionist checks the calendar before releasing Friday’s slot. Jo agrees to a new time on Tuesday.', {'Move visit to Tuesday': 'moved'}],
      moved: ['Friday is available again', 'The old reminders stop. Jo gets the Tuesday confirmation and the receptionist can offer Friday to someone on the waitlist.', {'Complete Tuesday visit': 'complete'}],
      visit: ['Milo is expected on Friday', 'The groomer sees the confirmed visit and time reserved for Milo.', {'Complete Friday visit': 'complete'}],
      complete: ['Visit completed', 'The salon can invite honest feedback. A future rebooking reminder is only scheduled if Jo has opted in.']
    }
  }
};

const watch = byId('watch');
const film = byId('film');
let example;
function render(stage, moveFocus = false) {
  const [title, detail, actions = {'Try again': 'start'}] = example.stages[stage];
  byId('state').textContent = title;
  byId('detail').textContent = detail;
  const buttons = Object.entries(actions).map(([label, next]) => {
    const button = document.createElement('button');
    button.textContent = label;
    button.addEventListener('click', () => render(next, true));
    return button;
  });
  byId('options').replaceChildren(...buttons);
  if (moveFocus) buttons[0].focus({preventScroll: true});
}

function selectExample(key) {
  example = examples[key];
  byId('worksheet').hidden = key !== 'quote';
  byId('transcript').open = false;
  document.querySelectorAll('[data-transcript]').forEach(el => {
    el.hidden = el.dataset.transcript !== key;
  });
  if (location.protocol.startsWith('http')) {
    const url = new URL(location.href);
    if (url.searchParams.has('demo') || key !== 'quote') {
      url.searchParams.set('demo', key);
      history.replaceState(null, '', url);
    }
  }
  film.hidden = true;
  if (film.hasAttribute('src')) {
    film.removeAttribute('src');
    film.load();
  }
  const title = document.querySelector('[data-case="' + key + '"]').textContent;
  film.setAttribute('aria-label', title + ' walkthrough with English captions');
  watch.dataset.clip = key;
  watch.dataset.label = '▶ Watch the walkthrough · ' + {quote:'1:18', call:'1:19', booking:'1:22'}[key];
  watch.textContent = watch.dataset.label;
  watch.setAttribute('aria-expanded', 'false');
  watch.hidden = false;
  for (const field of ['customer', 'message', 'location']) byId(field).textContent = example[field];
  document.querySelectorAll('[data-case]').forEach(button => {
    button.setAttribute('aria-pressed', String(button.dataset.case === key));
  });
  render('start');
}

document.querySelectorAll('[data-case], [data-service]').forEach(el => {
  el.addEventListener('click', () => selectExample(el.dataset.case || el.dataset.service));
});
byId('reset').addEventListener('click', () => render('start'));
const requested = new URLSearchParams(location.search).get('demo');
selectExample(Object.hasOwn(examples, requested) ? requested : 'quote');
watch.addEventListener('click', () => {
  film.hidden = !film.hidden;
  watch.setAttribute('aria-expanded', String(!film.hidden));
  watch.textContent = film.hidden ? watch.dataset.label : 'Hide video';
  if (film.hidden) {
    film.pause();
    return;
  }
  if (!film.hasAttribute('src')) film.src = 'videos/' + watch.dataset.clip + '.mp4';
  film.scrollIntoView({block: 'nearest'});
  film.play().catch(() => film.focus());
});

const address = document.querySelector('.address a').textContent;
function callRequestUrl(topic, time) {
  const subject = '15-minute call about ' + topic.toLowerCase();
  const message = [
    'Hi Yunkai,', '',
    'I’d like to discuss ' + (topic === 'Something else' ? 'a customer follow-up task' : topic.toLowerCase()) + '.',
    time ? 'My preferred time is ' + time + '.' : 'Could you suggest a few times for a call?',
    '', 'Thanks!'
  ].join('\r\n');
  return 'mailto:' + address + '?subject=' + encodeURIComponent(subject) + '&body=' + encodeURIComponent(message);
}
byId('request').addEventListener('submit', e => {
  e.preventDefault();
  byId('feedback').textContent = 'If your mail app didn’t open, copy the address above and email us directly.';
  window.location.href = callRequestUrl(byId('topic').value, byId('time').value.trim());
});
byId('copy').addEventListener('click', async () => {
  try {
    await navigator.clipboard.writeText(address);
    byId('feedback').textContent = 'Address copied.';
  } catch {
    byId('feedback').textContent = 'Please select and copy ' + address;
  }
});
byId('privacy').addEventListener('click', () => document.querySelector('dialog').showModal());
