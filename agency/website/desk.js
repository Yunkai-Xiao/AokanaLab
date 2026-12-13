const el = id => document.getElementById(id);
const examples = {
  quote: {
    company: 'West Pine Painting', title: 'Request a painting quote',
    help: 'Interior painting · Vancouver, BC',
    work: ['What needs painting?', 'Living room', 'Living room & hallway', 'Two bedrooms'],
    area: ['Neighbourhood', 'Mount Pleasant', 'Kitsilano', 'Riley Park'],
    send: 'Request quote', source: 'Website', queue: 'Quote callbacks', action: 'Log call',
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
const requested = new URLSearchParams(location.search).get('demo');
const key = Object.hasOwn(examples, requested) ? requested : 'quote';
const data = examples[key];
document.querySelector('nav a[href="?demo=' + key + '"]').setAttribute('aria-current','page');
document.querySelectorAll('nav a:not([aria-current])').forEach(link=>link.remove());
for (const id of ['company','title','help','send','queue']) el(id).textContent = data[id];
el('business').textContent = data.company + '  /  Office';
for (const id of ['work','area']) {
  const [label, ...options] = data[id];
  el(id + 'Label').textContent = label;
  options.forEach(option => el(id).add(new Option(option)));
}
const booking = key === 'booking';
const jobs = [
  ['Jo Lee', data.others[0], booking ? 'Wed · 3 pm' : 'Fairview', 'Lee', '3:00 pm', ''],
  ['Kai Bell', data.others[1], booking ? 'Thu · 10 am' : 'Marpole', 'Maya', '4:30 pm', '']
];

function render() {
  const handoff = el('handoff');
  handoff.hidden = key !== 'quote' || !jobs[0][5];
  if (!handoff.hidden) {
    handoff.href = 'painting.html?source=callback&work=' + el('work').selectedIndex + '&area=' + el('area').selectedIndex + '#demo';
  }
  el('queue').textContent = data.queue + ' · ' + jobs.filter(job => !job[5]).length + ' open';
  el('jobs').replaceChildren();
  jobs.forEach(job => {
    const [name, work, area, owner, due, outcome] = job;
    const row = el('jobs').insertRow();
    if (outcome) row.className = 'complete';
    for (const [value, subtitle] of [[name, data.source], [work, area], [owner], [due]]) {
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
    action.textContent = outcome ? '✓ ' + outcome : data.action;
    action.setAttribute('aria-label', (outcome ? 'Undo ' + outcome : data.action) + ' · ' + name);
    action.addEventListener('click', () => {
      job[5] = outcome ? '' : data.status;
      el('receipt').textContent = job === jobs[0] ? (outcome ? data.assigned : data.done) :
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
  (show ? el('jobs').querySelector('button') : el('work')).focus({preventScroll:true});
}
el('entry').addEventListener('submit', event => {
  event.preventDefault();
  jobs.unshift(['Sam Park', el('work').value, el('area').value, 'Maya', '2:00 pm', '']);
  el('receipt').textContent = data.assigned;
  render();
  office(true);
});
el('again').addEventListener('click', () => {
  jobs.shift();
  jobs.forEach(job => job[5] = '');
  office(false);
});
el('export').addEventListener('click', () => {
  const lines = [['Customer','Request',booking ? 'Requested time' : 'Neighbourhood','Owner','Due Monday','Task status'],
    ...jobs.map(job => [...job.slice(0,5), job[5] || 'Open'])];
  const csv = lines.map(row => row.map(value => '"' + value.replaceAll('"','""') + '"').join(',')).join('\r\n');
  const link = document.createElement('a');
  link.href = URL.createObjectURL(new Blob(['\uFEFF',csv], {type:'text/csv;charset=utf-8'}));
  link.download = 'AokanaLab-' + key + '-sample.csv';
  link.click();
  setTimeout(() => URL.revokeObjectURL(link.href), 1000);
});
