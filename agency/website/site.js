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

function routeLegacyDemo() {
  const params = new URLSearchParams(location.search);
  const demo = params.get('demo');
  if (['call','booking'].includes(demo)) return location.replace('desk.html?demo=' + demo);
  if (location.hash === '#portfolio') return location.replace('portfolio.html');
  if (['painting','invoice'].includes(params.get('case')) || params.get('source')==='callback' ||
      demo==='quote' || ['#walkthrough','#owner','#demo','#callback-film'].includes(location.hash)) {
    const target = new URL('painting.html', location.href);
    target.search = location.search;
    target.hash = location.hash==='#callback-film' ? '#walkthrough' : location.hash;
    location.replace(target.href);
  }
}
routeLegacyDemo();
window.addEventListener('hashchange',routeLegacyDemo);

const examples = {
  apps: ['Who owns the next step?', 'Instead of searching an inbox for the latest request, staff can see the job, the missing details and the person responsible in one place.', 'In this sample, an estimator checks which job a set of photos belongs to.', 'estimate-photos.html', 'Match sample photos'],
  automation: ['Who calls back tomorrow?', 'Give each new enquiry an owner and a deadline. If nobody answers, keep the next call on the list until someone reaches the customer.', 'Try a missed callback. Automatic routing depends on your tools and is quoted separately.', 'desk.html?demo=quote&view=office', 'Try the callback list'],
  integration: ['Enter the details once.', 'An online request can fill a task for your team with the right contact, job details and deadline. Try the form and see what reaches the desk.', 'This example runs in your browser. We check what your software can share before quoting a connection.', 'desk.html?demo=quote', 'Try the handoff']
};
const topic = byId('topic');
const service = byId('service-info');
function openTracker() {
  if (location.hash === '#tracker') byId('sample').open = true;
}
openTracker();
window.addEventListener('hashchange', openTracker);
const initialTopic = new URLSearchParams(location.search).get('topic');
if ([...topic.options].some(option => option.value === initialTopic)) topic.value = initialTopic;

document.querySelectorAll('[data-topic]').forEach(link => link.addEventListener('click', e => {
  if (e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;
  e.preventDefault();
  const key = link.dataset.topic;
  const [title, example, limit, url, label] = examples[key];
  byId('service-kind').textContent = link.querySelector('h2').textContent;
  byId('service-title').textContent = title;
  byId('service-example').textContent = example;
  byId('service-limit').textContent = limit;
  byId('service-try').href = url;
  byId('service-try').textContent = label;
  byId('service-ask').dataset.enquiry = key;
  service.showModal();
}));

function setPrompt() {
  const prompts = {
    callback:'Could you assign callbacks by shift and flag overdue calls?',
    custom:'We enter orders in two systems. What would it cost to connect them?',
    pilot:'Can we use our existing quote sheet for the 30-day pilot?',
    photos:'Can you help us match emailed photos to the right estimate?',
    painting:'Can we update a work order when a customer approves an extra?',
    salon:'Could our booking system check shared equipment availability?',
    bakery:'Can our order list flag deliveries at risk of being late?',
    apps:'Could our team see every open job in one place?',
    automation:'Can reminders stop when a customer replies?'
  };
  byId('question').placeholder = prompts[topic.value] || 'Can we keep QuickBooks and stop entering each order twice?';
  const guidance = {
    general:'Tell me where work gets stuck. I’ll reply by email. No meeting required.',
    pilot:'C$99 once, plus applicable taxes. One manual tracker, training and a 30-day review. No subscription or automatic messages.',
    salon:'Name your booking software and what changes when a pickup moves. I’ll check sync options and how to avoid duplicate notices.',
    bakery:'Which system takes your orders? Tell me what changes after cutoff so I can check what the kitchen could reuse.',
    photos:'Which email and estimating tools do you use? I’ll check whether your team can avoid entering the amount or send date twice.',
    callback:'How do enquiries arrive and who calls back? I’ll check what could be assigned automatically.',
    painting:'Which tools hold your estimates and work orders? I’ll check how an approved change could reach your crew.'
  };
  byId('contact-guide').textContent = guidance[topic.value] || 'Name your software and one step you’d like to simplify. I’ll check what can connect and outline the costs.';
  byId('feedback').textContent = '';
}
setPrompt();
topic.addEventListener('change', setPrompt);
document.querySelectorAll('[data-enquiry],#service-ask').forEach(link => link.addEventListener('click', () => {
  if (service.open) service.close();
  topic.value = link.dataset.enquiry;
  setPrompt();
}));

const address = document.querySelector('.address a').textContent;
byId('call').addEventListener('change', () => { byId('when').hidden = !byId('call').checked; });
function draft() {
  const call = byId('call').checked;
  const time = byId('time').value.trim();
  const subject = (call ? '15-minute call about ' : 'Question about ') + (topic.value === 'pilot' ? 'the C$99 quote follow-up pilot' : topic.selectedOptions[0].text.toLowerCase());
  const lines = ['Hi Yunkai,', ''];
  const question = byId('question').value.trim();
  const estimateQuestions = {
    photos:'Can our email and estimating tools match replies to each project without retyping quote totals?',
    painting:'Can an approved change update our crew’s work order and invoice?',
    callback:'Can our team assign new enquiries and keep unanswered calls on a retry list?',
    salon:'Can we keep our booking system, check shared equipment and send just one pickup notice after a change?',
    bakery:'Can our existing orders feed a production plan that includes cooling and delivery times?'
  };
  if (question) lines.push(question);
  else if (estimateQuestions[topic.value]) lines.push(estimateQuestions[topic.value], 'What would you need to estimate the timeline, setup cost and any recurring fees?');
  else if (topic.value === 'pilot') lines.push('Can we use our existing quote sheet for the 30-day pilot? Could you send the next steps for the C$99 pilot?');
  else if (topic.value === 'custom') lines.push('What do you need to estimate the timeline, setup cost and recurring fees?');
  else lines.push('Could you explain how this would work with our current tools and what it might cost?');
  if (call) lines.push('', 'I’d like to arrange a free 15-minute call.', time ? 'My preferred time is ' + time + '.' : 'Could you suggest a few times?');
  lines.push('', 'Thanks!');
  const body = lines.join('\r\n');
  return {body, subject, url:'mailto:' + address + '?subject=' + encodeURIComponent(subject) + '&body=' + encodeURIComponent(body)};
}
byId('request').addEventListener('submit', e => {
  e.preventDefault();
  byId('feedback').textContent = 'If your mail app didn’t open, copy the message and email it to ' + address + '.';
  window.location.href = draft().url;
});
async function copyText(text, output, success) {
  try {
    await navigator.clipboard.writeText(text);
    output.textContent = success;
  } catch {
    output.textContent = 'Select and copy manually: ' + text;
  }
  output.scrollIntoView({block:'nearest'});
}
byId('copy').addEventListener('click', () => copyText(address, byId('copy-status'), 'Address copied.'));
byId('copy-message').addEventListener('click', () => {
  const {subject,body} = draft();
  copyText(subject + '\n\n' + body, byId('feedback'), 'Message copied. Email it to ' + address + '.');
});
byId('privacy').addEventListener('click', () => byId('privacy-info').showModal());
