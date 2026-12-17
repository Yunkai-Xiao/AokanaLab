async page => {
  if (!['localhost', '127.0.0.1'].includes(new URL(page.url()).hostname)) {
    throw Error('Open the local AokanaLab preview first.');
  }
  await page.emulateMedia({ reducedMotion: 'reduce' });
  const results = [];
  for (const width of [320, 390, 768, 1024, 1440]) {
    await page.setViewportSize({ width, height: 900 });
    if (await page.locator('#menu').isVisible()) {
      await page.locator('#menu').click();
      await page.locator('nav a[href="#services"]').click();
      if (await page.locator('#nav').isVisible()) throw Error('Menu did not close');
    }
    const url = new URL('/',page.url()).href;
    if (await page.locator('.intro .print-only:visible, .services p:visible, #compare table:visible').count()) throw Error('Expanded copy on initial load');
    await page.locator('#compare summary').click();
    if (!await page.locator('#compare table').isVisible()) throw Error('Comparison did not open');
    await page.locator('#compare summary').click();
    if (await page.locator('#compare table').isVisible()) throw Error('Comparison did not close');
    await page.evaluate(() => {
      if (document.documentElement.scrollWidth > innerWidth) throw Error('Home overflow');
      if (document.querySelector('video,#owner,#demo,.projects') || /painting|grooming|bakery/i.test([...document.querySelectorAll("main > section:not(#contact)")].map(section=>section.innerText).join(" "))) throw Error('Industry content on agency homepage');
      const rows = document.querySelectorAll('#compare tbody tr');
      if (rows.length !== 5 || [...rows].some(row => row.cells.length !== 4)) throw Error('Service comparison missing');
      if (!document.querySelector('nav a[href="portfolio.html"]')) throw Error('Portfolio missing');
      for (const el of document.querySelectorAll('details')) {
        el.open = true;
        if (document.documentElement.scrollWidth > innerWidth) throw Error('Details overflow');
        el.open = false;
      }
      document.querySelector('#privacy').click();
      if (!document.querySelector('#privacy-info').open) throw Error('Privacy dialog did not open');
      document.querySelector('#privacy-info').close();
      const time = 'Tuesday 2pm & Wednesday 3pm #1';
      document.querySelector('#topic').value = 'integration';
      document.querySelector('#time').value = time;
      document.querySelector('#call').click();
      const email = new URL(draft().url);
      document.querySelector('#call').click();
      if (draft().body.includes(time)) throw Error('Call time leaked into question');
      if (email.protocol !== 'mailto:' || email.pathname !== 'hello@aokanalab.com' ||
          !email.searchParams.get('body').includes(time) || !email.searchParams.get('subject').includes('system integrations')) {
        throw Error('Incorrect email draft');
      }
    });
    for (const value of ['apps','automation','integration']) {
      await page.locator('[data-topic="'+value+'"]').click();
      if (!await page.isVisible('#service-info') || !await page.isVisible('#service-try')) throw Error('Service details missing');
      await page.click('#service-ask');
      if(await page.inputValue('#topic')!==value)throw Error('Wrong topic');
    }
    await page.click('[data-enquiry="pilot"]');
    if(!await page.evaluate(()=>draft().body.includes('C$99')))throw Error('Pilot missing');
    await page.click('.actions a[href="portfolio.html"]');
    if(await page.locator('.projects a').count()!==3) throw Error('Portfolio links missing');
    await page.click('a[href*="#tracker"]');
    await page.waitForSelector('#sample[open] tbody');
    if (await page.locator('#sample tbody tr').count() !== 3 ||
        await page.evaluate(()=>document.documentElement.scrollWidth>innerWidth)) throw Error('Invalid tracker preview');
    await page.click('.actions a[href="portfolio.html"]');
    await page.locator('.projects a').first().click();
    for (const key of ['quote','call','booking']) {
      if (key === 'quote') {
        await page.locator('[data-service="quote"]').click();
        await page.waitForSelector('#incoming');
      }
      await page.goto(url+'desk.html?demo='+key);
      await page.locator('#work').selectOption({index:1});
      await page.locator('#area').selectOption({index:2});
      const work = await page.inputValue('#work');
      const area = await page.inputValue('#area');
      if (await page.evaluate(() => document.documentElement.scrollWidth > innerWidth)) throw Error('Form overflow');
      await page.locator('#send').click();
      const row = page.locator('#jobs tr').first();
      const text = await row.innerText();
      if (![work, area, 'Sam Park', 'Maya', '2:00 pm'].every(value => text.includes(value))) throw Error('Wrong job');
      if (await page.evaluate(() => document.documentElement.scrollWidth > innerWidth)) throw Error('Desk overflow');
      await row.locator('button').click();
      const state = key === 'booking' ? 'Checked' : 'Called';
      if (!(await row.innerText()).includes(state) || !(await page.innerText('#queue')).includes('2 open')) throw Error('Task');
      if (width === 390) {
        const download = page.waitForEvent('download');
        await page.locator('#export').click();
        const file = await download;
        const stream = await file.createReadStream();
        let csv = '';
        for await (const chunk of stream) csv += chunk.toString();
        if (![work,area,state].every(value => csv.split('\r\n')[1].includes(value))) throw Error('CSV');
      }
      await row.locator('button').click();
      if (!(await page.innerText('#queue')).includes('3 open')) throw Error('Undo');
      await page.locator('#again').click();
      await page.locator('#send').click();
      if (await page.locator('#jobs tr').count() !== 3) throw Error('Reset');
      await page.goto(url);
    }
    results.push({width, desks:3});
  }
  for (const key of ['call','booking']) {
    await page.goto(new URL('/?demo=' + key + '#demo',page.url()).href);
    await page.locator('nav a[aria-current][href="?demo='+key+'"]').waitFor();
  }
  for(const [path,selector] of [['/?case=painting#owner','#owner[data-stage="question"]'],['/?case=invoice#owner','#owner[data-stage="overdue"]'],['/#portfolio','.projects'],['/#walkthrough','#film']]){
    await page.goto(new URL(path,page.url()).href);
    await page.waitForSelector(selector);
  }
  await page.goto(new URL('/?demo=quote#demo',page.url()).href);
  await page.locator('#play').click();
  await page.waitForFunction(() => document.querySelector('video').currentTime > .2);
  const media = await page.evaluate(() => {
    const v = document.querySelector('video');
    const result = {seconds:v.duration, captions:v.textTracks[0].cues.length};
    if (v.muted || v.webkitAudioDecodedByteCount === 0) throw Error('No narration decoded');
    if (v.textTracks[0].cues[result.captions - 1]?.endTime > v.duration) throw Error('Captions exceed video');
    v.currentTime = v.duration - .15;
    return result;
  });
  if (media.captions < 3) throw Error('Captions');
  await page.locator('#replay').waitFor({state:'visible'});
  await page.keyboard.press('Escape');
  await page.locator('#play').waitFor({state:'visible'});
  results.push(media);
  return results;
}
