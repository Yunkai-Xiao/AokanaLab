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

const legacyDemo = new URLSearchParams(location.search).get('demo');
if (['call', 'booking'].includes(legacyDemo)) location.replace('desk.html?demo=' + legacyDemo);

const film = byId('film');
film.controls = false;
let videoReady;
function prepareFilm() {
  if(videoReady) return videoReady;
  if(location.protocol==='file:')return Promise.resolve();
  const src = [...film.querySelectorAll('source')].find(s=>!s.media || matchMedia(s.media).matches).src;
  // The static host can return the whole file for range requests. A local media URL keeps chapters seekable.
  videoReady = fetch(src).then(async response=>{
    if(!response.ok)throw Error('Video unavailable');
    const file = await response.blob();
    film.dataset.video = src;
    film.src = URL.createObjectURL(file);
    film.preload = 'metadata';
  }).catch(()=>{videoReady=null;});
  return videoReady;
}
if('IntersectionObserver' in window){
  const nearby = new IntersectionObserver(entries=>{
    if(entries.some(entry=>entry.isIntersecting)){
      nearby.disconnect();
      prepareFilm();
    }
  },{rootMargin:'220px'});
  nearby.observe(film);
}
async function playFilm(at) {
  byId('play').setAttribute('aria-busy','true');
  await prepareFilm();
  byId('play').removeAttribute('aria-busy');
  film.controls = true;
  if (at !== undefined) film.currentTime = at;
  byId('play').hidden = true;
  film.focus({preventScroll:true});
  film.play().catch(() => { if(film.paused)byId('play').hidden = false; });
}
byId('play').addEventListener('click', () => playFilm());
document.querySelectorAll('[data-at]').forEach(button => button.addEventListener('click', () => {
  playFilm(Number(button.dataset.at));
  film.scrollIntoView({block:'center'});
}));
film.addEventListener('play', () => { byId('play').hidden = true; });
film.addEventListener('ended', () => {
  film.controls = false;
  byId('play').hidden = false;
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
