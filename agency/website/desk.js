const el = id => document.getElementById(id);
const examples = {
  quote: {
    company: 'West Pine Painting', title: 'Request a painting quote',
    help: 'Sam is planning a repaint. Choose the rooms and neighbourhood for the estimate.',
    work: ['What needs painting?', 'Living room', 'Living room & hallway', 'Two bedrooms'],
    area: ['Neighbourhood', 'Mount Pleasant', 'Kitsilano', 'Riley Park'],
    send: 'Request quote', source: 'Website', queue: 'Quote callbacks', action: 'Mark called',
    assigned: 'New quote request from Sam. Maya has until 2 pm to call back.',
    done: 'Maya called Sam. The callback reminder is off. The estimate is still open.',
    status: 'Called', others: ['Kitchen cabinets', 'Exterior trim']
  },
  call: {
    company: 'West Pine Plumbing', title: 'A missed call from Sam',
    help: 'The crew is on site. Log the details Sam left in a voicemail to see who calls back.',
    work: ['Voicemail topic', 'Leaking tap', 'Slow drain', 'Fixture replacement'],
    area: ['Neighbourhood', 'Kitsilano', 'Mount Pleasant', 'Riley Park'],
    send: 'Log missed call', source: 'Phone', queue: 'Call log', action: 'Mark called',
    assigned: 'Missed call logged. Maya has until 2 pm to call Sam back.',
    done: 'Maya called Sam. The callback reminder is off. No service visit has been booked.',
    status: 'Called', others: ['Shower repair', 'Faucet installation']
  },
  booking: {
    company: 'West Pine Grooming', title: 'Change a grooming visit',
    help: 'Sam needs to move a Tuesday visit. Choose a preferred time for the salon to check.',
    work: ['Service', 'Bath & brush', 'Full groom', 'Nail trim'],
    area: ['Preferred time', 'Wed · 10 am', 'Thu · 1 pm', 'Fri · 9 am'],
    send: 'Request a new time', source: 'Booking form', queue: 'Schedule changes', action: 'Mark checked',
    assigned: 'Tuesday’s reminder is paused. Maya needs to check the requested time by 2 pm.',
    done: 'Maya checked the calendar. The slot still needs Sam’s confirmation. Reminders remain paused.',
    status: 'Checked', others: ['Nail trim', 'Full groom']
  }
};
const requested = new URLSearchParams(location.search).get('demo');
const key = Object.hasOwn(examples, requested) ? requested : 'quote';
const data = examples[key];
document.querySelector('nav a[href="?demo=' + key + '"]').setAttribute('aria-current','page');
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
