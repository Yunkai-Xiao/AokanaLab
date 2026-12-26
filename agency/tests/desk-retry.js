async page => {
  const url = new URL('/desk.html?demo=quote&view=office', page.url());
  if (!['localhost','127.0.0.1','aokanalab.com'].includes(url.hostname)) throw Error('Unknown site');
  const click = selector => page.click(selector);
  const check = async (selector, ...phrases) => {
    const content = await page.innerText(selector);
    if (phrases.some(word => !content.includes(word))) throw Error(content);
    if (await page.evaluate(() => document.documentElement.scrollWidth > innerWidth || document.querySelector('#office').scrollWidth > document.querySelector('#office').clientWidth)) throw Error('Overflow ' + page.viewportSize().width);
  };
  const sam = '#jobs tr:first-child';
  for (const width of [320,390,768,1440]) {
    await page.setViewportSize({width,height:850});
    await page.goto(url.href);
    await check('#queue','2 open');
    await click('#again');
    await click('#jobs button');
    if (await page.isVisible('#handoff')) throw Error('Wrong customer handoff');
    await click('#again');
    await click('#incoming');
    await check(sam,'Sam Park','Maya','2:00 pm');
    await click('#miss');
    await check(sam,'Tue','9:00 am','Retry');
    await check('#queue','3 open');
    await click('#advance');
    await check('#receipt','Overdue','Maya');
    await check(sam,'Overdue');
    if (width===390) {
      const download = page.waitForEvent('download');
      await click('#export');
      const stream = await (await download).createReadStream();
      let text = '';
      for await (const chunk of stream) text += chunk.toString();
      if (!text.includes('"Maya","Tuesday 9:00 am","Retry · Overdue"')) throw Error('Retry export');
    }
    await click(sam+' button');
    await check(sam,'Called');
    await check('#queue','2 open');
    if (!await page.isVisible('#handoff')) throw Error('Handoff missing');
    await click(sam+' button');
    await check(sam,'Overdue');
    await click('#undo-miss');
    await check(sam,'Mon','2:00 pm');
    await click('#again');
    await check('#queue','2 open');
    if (!await page.isVisible('#incoming')) throw Error('Reset failed');
  }
  for (const demo of ['quote','call','booking']) {
    await page.goto(url.origin+'/desk.html?demo='+demo);
    await click('#send');
    await check(sam,'Sam Park','Maya','2:00 pm');
    await click(sam+' button');
    await check(sam,demo==='booking' ? 'Checked' : 'Called');
    await click('#again');
    await page.waitForSelector('#send');
  }
  return 'Office view, retry, overdue, undo, export, reset and all three legacy paths passed';
}
