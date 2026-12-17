const el = id => document.getElementById(id);
const examples = {
  quote: {
    company: 'West Pine Painting', title: 'From request to callback',
    help: 'Choose a sample request. See who gets the callback and when it’s due. No message will be sent.',
    work: ['What needs painting?', 'Living room', 'Living room & hallway', 'Two bedrooms'],
    area: ['Neighbourhood', 'Mount Pleasant', 'Kitsilano', 'Riley Park'],
    send: 'Show the office queue', source: 'Website', queue: 'Quote callbacks', action: 'Log call',
    assigned: 'Sam Park · Quote requested · Assigned to Maya · Callback due at 2:00 PM',
    done: 'Sam Park · Callback completed by Maya · Site visit pending',
    status: 'Called', others: ['Kitchen cabinets', 'Exterior trim']
  },
  call: {
    company: 'West Pine Plumbing', title: 'Missed call',
    help: 'Sam Park · Voicemail received at 1:30 PM',
    work: ['Voicemail topic', 'Leaking tap', 'Slow drain', 'Fixture replacement'],
    area: ['Neighbourhood', 'Kitsilano', 'Mount Pleasant', 'Riley Park'],
    send: 'Log missed call', source: 'Phone', queue: 'Call log', action: 'Log call',
    assigned: 'Sam Park · Missed call · Assigned to Maya · Callback due at 2:00 PM',
    done: 'Sam Park · Callback completed by Maya · No service visit scheduled',
    status: 'Called', others: ['Shower repair', 'Faucet installation']
  },
  booking: {
    company: 'West Pine Grooming', title: 'Reschedule appointment',
    help: 'Current appointment · Tuesday. Requested times are subject to confirmation.',
    work: ['Service', 'Bath & brush', 'Full groom', 'Nail trim'],
    area: ['Preferred time', 'Wed · 10 am', 'Thu · 1 pm', 'Fri · 9 am'],
    send: 'Request a new time', source: 'Booking form', queue: 'Schedule changes', action: 'Confirm availability',
    assigned: 'Sam Park · Reminders paused · Availability check assigned to Maya · Due at 2:00 PM',
    done: 'Sam Park · Availability checked by Maya · Customer confirmation pending · Reminders paused',
    status: 'Checked', others: ['Nail trim', 'Full groom']
  }
};
const params = new URLSearchParams(location.search);
const requested = params.get('demo');
const key = Object.hasOwn(examples, requested) ? requested : 'quote';
const data = examples[key];
const booking = key === 'booking';
const officeFirst = key === 'quote' && params.get('view') === 'office';
document.querySelector('nav a[href="?demo=' + key + '"]').setAttribute('aria-current','page');
document.querySelectorAll('nav a:not([aria-current])').forEach(link=>link.remove());
for (const id of ['company','title','help','send','queue']) el(id).textContent = data[id];
el('company').textContent = data.company + ' · Sample';
el('enquire').href = 'index.html?topic=' + (booking ? 'salon' : 'callback') + '#contact';
el('business').textContent = data.company + '  /  Sample office';
el('scope').hidden = booking;
for (const id of ['work','area']) {
  const [label, ...options] = data[id];
  el(id + 'Label').textContent = label;
  options.forEach(option => el(id).add(new Option(option)));
}
const jobs = [
  ['Jo Lee', data.others[0], booking ? 'Wed · 3 pm' : 'Fairview', 'Lee', '3:00 pm', ''],
  ['Kai Bell', data.others[1], booking ? 'Thu · 10 am' : 'Marpole', 'Maya', '4:30 pm', '']
];
let sam;
let retry = false;
let tuesday = false;

function showScenario() {
  const called = sam && sam[5];
  el('clock').textContent = tuesday ? 'Tuesday · 9:15 am' : 'Monday · 1:30 pm';
  el('incoming').hidden = !!sam;
  el('miss').hidden = !sam || retry || !!called;
  el('advance').hidden = !retry || tuesday || !!called;
  el('undo-miss').hidden = !retry || !!called;
  el('receipt').parentElement.classList.toggle('late', tuesday && !called);
  el('receipt').textContent = !sam ? 'Two callbacks are open. Add a sample website request to see who takes it.' :
    called ? data.done : !retry ? data.assigned :
    tuesday ? 'Overdue by 15 minutes · Maya still owns Sam’s callback. Log the call once they’ve spoken.' :
    'No answer · Maya will retry Sam tomorrow, Tuesday at 9:00 am. The task stays open.';
}

function render() {
  if (officeFirst) showScenario();
  const handoff = el('handoff');
  handoff.hidden = key !== 'quote' || !sam || !sam[5];
  if (!handoff.hidden) {
    handoff.href = 'painting.html?source=callback&work=' + el('work').selectedIndex + '&area=' + el('area').selectedIndex + '#demo';
  }
  el('queue').textContent = data.queue + ' · ' + jobs.filter(job => !job[5]).length + ' open';
  el('jobs').replaceChildren();
  jobs.forEach(job => {
    const [name, work, area, owner, due, outcome] = job;
    const row = el('jobs').insertRow();
    if (outcome) row.className = 'complete';
    else if (tuesday) row.className = 'late';
    const retrying = job === sam && retry;
    const day = retrying ? 'Tue' : 'Mon';
    const dueLabel = officeFirst ? day + ' · ' + due : due;
    const note = outcome ? '' : tuesday ? 'Overdue' : retrying ? 'Retry' : '';
    for (const [value, subtitle] of [[name, data.source], [work, area], [owner], [dueLabel, note]]) {
      const cell = row.insertCell();
      cell.textContent = value;
      if (subtitle) {
        const detail = document.createElement('small');
        detail.textContent = subtitle;
        cell.append(detail);
      }
    }
    const cell = row.insertCell();
    const action = document.createElement('button');
    const label = officeFirst ? 'Reached' : data.action;
    action.textContent = outcome ? (officeFirst ? 'Undo · ' : '✓ ') + outcome : label;
    action.setAttribute('aria-label', (outcome ? 'Undo ' + outcome : label) + ' · ' + name);
    action.addEventListener('click', () => {
      job[5] = outcome ? '' : data.status;
      if (!officeFirst) el('receipt').textContent = job === sam ? (outcome ? data.assigned : data.done) :
        name + (outcome ? ' · Task reopened.' : ' · ' + data.status + '. Reminder cleared for this task.');
      render();
      el('jobs').rows[jobs.indexOf(job)].querySelector('button').focus({preventScroll:true});
    });
    cell.append(action);
  });
}
function office(show) {
  el('office').hidden = !show;
  el('intake').hidden = show;
  window.scrollTo(0,0);
  if (!officeFirst) (show ? el('jobs').querySelector('button') : el('work')).focus({preventScroll:true});
}
el('entry').addEventListener('submit', event => {
  event.preventDefault();
  addRequest();
});
function addRequest() {
  if (sam) return;
  sam = ['Sam Park', el('work').value, el('area').value, 'Maya', '2:00 pm', ''];
  jobs.unshift(sam);
  el('receipt').textContent = data.assigned;
  render();
  office(true);
}
if (officeFirst) {
  el('office').classList.add('office-first');
  el('scenario').hidden = false;
  el('incoming').addEventListener('click', () => {
    addRequest();
    el('miss').focus({preventScroll:true});
  });
  el('miss').addEventListener('click', () => {
    retry = true;
    sam[4] = '9:00 am';
    render();
    el('advance').focus({preventScroll:true});
  });
  el('advance').addEventListener('click', () => {
    tuesday = true;
    render();
    el('jobs').querySelector('button').focus({preventScroll:true});
  });
  el('undo-miss').addEventListener('click', () => {
    retry = tuesday = false;
    sam[4] = '2:00 pm';
    render();
    el('miss').focus({preventScroll:true});
  });
  render();
  office(true);
}
el('again').addEventListener('click', () => {
  if (sam) jobs.shift();
  sam = null;
  retry = tuesday = false;
  jobs.forEach(job => job[5] = '');
  render();
  office(officeFirst);
  if (officeFirst) el('incoming').focus({preventScroll:true});
});
el('export').addEventListener('click', () => {
  const lines = [['Customer','Request',booking ? 'Requested time' : 'Neighbourhood','Owner',officeFirst ? 'Due' : 'Due Monday','Task status'],
    ...jobs.map(job => {
      const retrying = retry && job === sam;
      const due = officeFirst ? (retrying ? 'Tuesday ' : 'Monday ') + job[4] : job[4];
      const pending = retrying ? 'Retry' : 'Open';
      return [...job.slice(0,4), due, job[5] || (tuesday ? pending + ' · Overdue' : pending)];
    })];
  const csv = lines.map(row => row.map(value => '"' + value.replaceAll('"','""') + '"').join(',')).join('\r\n');
  const link = document.createElement('a');
  link.href = URL.createObjectURL(new Blob(['\uFEFF',csv], {type:'text/csv;charset=utf-8'}));
  link.download = 'AokanaLab-' + key + '-sample.csv';
  link.click();
  setTimeout(() => URL.revokeObjectURL(link.href), 1000);
});
