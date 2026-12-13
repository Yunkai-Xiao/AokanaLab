(() => {
  const byId = id => document.getElementById(id);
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
  async function playFilm() {
    byId('play').setAttribute('aria-busy','true');
    await prepareFilm();
    byId('play').removeAttribute('aria-busy');
    film.controls = true;
    byId('play').hidden = true;
    film.focus({preventScroll:true});
    film.play().catch(() => { if(film.paused)byId('play').hidden = false; });
  }
  byId('play').addEventListener('click', playFilm);
  document.querySelectorAll('[href="#desk"],[href$="#owner"],[href="#demo"],#tour').forEach(link=>{
    link.addEventListener('click',()=>film.pause());
  });
  film.addEventListener('play', () => { byId('play').hidden = true; });
  film.addEventListener('ended', () => {
    film.controls = false;
    byId('play').hidden = false;
  });
})();
