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
      await page.locator('nav a[href="#demo"]').click();
      if (await page.locator('#nav').isVisible()) throw Error('Menu did not close');
    }
    const url = new URL('/',page.url()).href;
    await page.evaluate(() => {
      if (document.documentElement.scrollWidth > innerWidth) throw Error('Home overflow');
      if (document.querySelectorAll('.projects a').length !== 3) throw Error('Portfolio missing');
      for (const el of document.querySelectorAll('details')) {
        el.open = true;
        if (document.documentElement.scrollWidth > innerWidth) throw Error('Details overflow');
        el.open = false;
      }
      document.querySelector('#privacy').click();
      if (!document.querySelector('dialog').open) throw Error('Privacy dialog did not open');
      document.querySelector('dialog').close();
      const time = 'Tuesday 2pm & Wednesday 3pm #1';
      const draft = new URL(callRequestUrl('Missed calls', time));
      if (draft.protocol !== 'mailto:' || draft.pathname !== 'hello@aokanalab.com' ||
          !draft.searchParams.get('body').includes(time) || !draft.searchParams.get('subject').includes('missed calls')) {
        throw Error('Incorrect email draft');
      }
    });
    for (const key of ['quote','call','booking']) {
      await page.locator('[data-service="'+key+'"]').click();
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
  await page.locator('#play').waitFor({state:'visible'});
  results.push(media);
  return results;
}
