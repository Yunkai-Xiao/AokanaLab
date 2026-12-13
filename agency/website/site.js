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

document.querySelectorAll('[data-topic]').forEach(link=>link.addEventListener('click',()=>{
  byId('topic').value=link.dataset.topic;
}));

const address = document.querySelector('.address a').textContent;
function callRequestUrl(topic, time) {
  const subject = '15-minute call about ' + topic.toLowerCase();
  const message = [
    'Hi Yunkai,', '',
    'I’d like to discuss ' + (topic === 'Something else' ? 'a software project' : topic.toLowerCase()) + '.',
    time ? 'My preferred time is ' + time + '.' : 'Could you suggest a few times for a call?',
    '', 'Thanks!'
  ].join('\r\n');
  return 'mailto:' + address + '?subject=' + encodeURIComponent(subject) + '&body=' + encodeURIComponent(message);
}
byId('request').addEventListener('submit', e => {
  e.preventDefault();
  byId('feedback').textContent = 'If your mail app didn’t open, copy the address above and email us directly.';
  window.location.href = callRequestUrl(byId('topic').selectedOptions[0].text, byId('time').value.trim());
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
