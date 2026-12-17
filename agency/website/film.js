(() => {
  const byId = id => document.getElementById(id);
  const film = byId('film');
  const player = byId('walkthrough');
  const replay = byId('replay');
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
  function openPlayer() {
    if (!player.open) player.showModal();
    prepareFilm();
  }
  async function playFilm() {
    openPlayer();
    replay.setAttribute('aria-busy','true');
    await prepareFilm();
    replay.removeAttribute('aria-busy');
    if (!player.open) return;
    film.controls = true;
    replay.hidden = true;
    film.focus({preventScroll:true});
    film.play().catch(() => { if(film.paused) replay.hidden = false; });
  }
  byId('play').addEventListener('click', playFilm);
  replay.addEventListener('click', playFilm);
  byId('dismiss').onclick = byId('return-work').onclick = () => player.close();
  player.addEventListener('click', e => {
    if (e.target === player) player.close();
  });
  player.addEventListener('close', () => {
    film.pause();
    if (location.hash === '#walkthrough') history.replaceState(null,'',location.pathname + location.search);
    byId('play').focus({preventScroll:true});
  });
  film.addEventListener('play', () => { replay.hidden = true; });
  film.addEventListener('ended', () => {
    film.controls = false;
    replay.hidden = false;
  });
  if (location.hash === '#walkthrough') openPlayer();
  window.addEventListener('hashchange', () => {
    if (location.hash === '#walkthrough') openPlayer();
    else if (player.open) player.close();
  });
})();
