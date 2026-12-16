async page=>{
  const home=new URL('/',page.url()).href;
  if(!['localhost','127.0.0.1','aokanalab.com'].includes(new URL(home).hostname))throw Error('Unexpected preview');
  const check=async(selector,...strings)=>{
    const text=await page.innerText(selector);
    if(!strings.every(item=>text.includes(item)))throw Error('Expected '+strings+' in '+text);
    if(await page.evaluate(()=>document.documentElement.scrollWidth>innerWidth||[...document.querySelectorAll('#desk,.board,.layout,dialog[open],#owner')].some(el=>el.clientWidth<el.scrollWidth-1)))throw Error('Overflow '+page.url());
  };
  const absent=async selector=>{if(await page.locator(selector).count())throw Error('Unexpected '+selector)};
  const click=selector=>page.click(selector);
  const open=async index=>{
    await page.goto(home+'portfolio.html');
    await check('.projects','Painting contractor','Wholesale bakery','Pet grooming salon');
    await page.locator('.projects a').nth(index).click();
    await page.waitForSelector(index===0?'#owner[data-stage="question"]':'#desk .board');
  };
  for(const width of [320,390,768,1024,1440]){
    await page.setViewportSize({width,height:900});
    await open(1);
    await check('#desk','36 loaves','On schedule');
    await click('[data-order="2"]');
    await check('#desk','48 loaves','30 min late','12 / 18');
    await absent('#release');
    await click('#earlier');
    await check('#desk','Ready at 8:00 AM');
    await click('#release');
    await check('#paper','3 loads','2 × Alder Café','16 × Main Street Coffee','12 × Harbour Café');
    await page.keyboard.press('Escape');
    await click('#dispatch');
    await check('#desk','48 loaves dispatched');
    await click('#close');
    await click('#reset');
    await click('[data-order="0"]');await click('[data-order="1"]');
    await check('#desk','No orders');
    await absent('#release');
    await open(2);
    await check('#desk','Tub conflict');
    await absent('#book');
    await click('#solve');await click('#extended');
    await check('#desk','Late pickup','11:00 AM');
    await absent('#book');
    await click('#short');await click('#book');await click('#done1');
    await check('#desk','1 of 2 pets ready','on hold');
    await absent('#checkout');
    await click('#done0');await click('#checkout');
    await check('#paper','Household receipt','$155','Milo','Pip');
    await click('#close');
    await open(0);
    await check('#owner','Scope change requested','$2,800');
    for(let a of ['expand','accept','collect'])await click('[data-act="'+a+'"]');
    await click('[data-day="1"]');await click('[data-act="issue"]');
    await check('#owner','Billing on hold','+ trim');
    await click('[data-act="finish"]');
    await check('#owner','Invoice issued','$2,240');
  }
  const stats=[];
  for (const width of [390,1280]) {
    await page.setViewportSize({width,height:900});
    for (const [index,industry,seconds,cues] of [[0,'painting',15,6],[1,'bakery',19,6],[2,'salon',15,4]]) {
      await open(index);
      await click('#play');
      await page.waitForFunction(()=>{const v=document.querySelector('#film');return v.currentTime>.25&&!v.paused&&v.textTracks[0].cues?.length});
      const m=await page.evaluate(()=>{
        const v=document.querySelector('#film'), captions=v.textTracks[0].cues;
        return [v.dataset.video||v.currentSrc,v.duration,v.webkitAudioDecodedByteCount,!v.muted,captions.length,captions[captions.length-1].endTime];
      });
      if(!m[0].endsWith('/'+industry+(width===390?'-mobile':'')+'.mp4')||Math.abs(m[1]-seconds)>.1||!m[2]||!m[3]||m[4]!==cues||m[5]>m[1])throw Error(JSON.stringify(m));
      const other=[/bakery|grooming|oven loads/i,/grooming|painting|work order/i,/bakery|painting|oven loads/i][index];
      if(other.test(await page.innerText('body')))throw Error('Mixed industries on '+page.url());
      stats.push(m);
      await page.evaluate(()=>{const v=document.querySelector('#film');v.currentTime=v.duration-.25});
      await page.waitForSelector('#play:visible');
      await click('#play');
      await page.waitForFunction(()=>{const v=document.querySelector('#film');return !v.paused&&v.currentTime>0&&v.currentTime<2});
    }
  }
  return stats;
}
