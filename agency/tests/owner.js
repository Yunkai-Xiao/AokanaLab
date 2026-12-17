async page => {
  const home = new URL('/', page.url()).href;
  if (!['localhost','127.0.0.1'].includes(new URL(home).hostname)) throw Error('Use local preview');
  const owner=page.locator('#owner');
  const click=async action=>{
    await page.locator('[data-act="'+action+'"]').click();
    if(action==='expand')await page.click('#resend');
    if(action==='accept'||action==='finish')await page.click('#confirm-reply');
  };
  const select=async index=>page.locator('[data-job="'+index+'"]').click();
  const expect=async (stage,amounts)=>{
    const report=await owner.evaluate(el=>({
      state:el.dataset.stage,
      totals:[...el.querySelectorAll('.figures strong')].map(v=>Number(v.textContent.replace(/[$,]/g,''))),
      overflow:el.scrollWidth>el.clientWidth||document.documentElement.scrollWidth>innerWidth
    }));
    if(report.state!==stage||report.overflow||amounts&&String(amounts)!==String(report.totals))throw Error(stage+' '+JSON.stringify(report));
  };
  const start=[3200,4000,800,1280];
  for (const width of [320,390,768,1366]) {
    await page.setViewportSize({width,height:840});
    await page.goto(home+'painting.html?width='+width+'#demo');
    await expect('lead',start);
    if(await owner.locator('h3').innerText()!=='Callback pending')throw Error('Callback status');
    await click('miss');await click('stop');await expect('stopped',start);
    await click('reset');
    await click('visit');await click('resite');await click('measure');
    await expect('price',start);
    await page.fill('#labour','2100');await page.fill('#paint','400');
    await owner.locator('button[type="submit"]').click();
    await expect('waiting',[5700,4000,800,1280]);
    await click('wait');await click('ask');await expect('question');
    await click('expand');await expect('revised',[6000,4000,800,1280]);
    await click('document');
    if (!(await page.innerText('#job-paper')).includes('$2,800'))throw Error('Revised estimate');
    await page.keyboard.press('Escape');
    await click('accept');await click('fail');await expect('failed',[3200,6800,800,1280]);
    await click('collect');await expect('slot',[3200,6800,1360,1280]);
    const day=i=>page.locator('[data-day="'+i+'"]');
    if(!await day(0).isDisabled())throw Error('Collision');
    await day(1).click();await click('move');await day(2).click();
    await select(2);await click('move');
    if(await day(1).isDisabled()||!await day(2).isDisabled())throw Error('Reschedule');
    await click('keepdate');await select(0);
    await click('issue');await expect('fix',[3200,6800,1360,1280]);
    await click('finish');await expect('invoice',[3200,6800,1360,3520]);
    await click('late');await click('part');await expect('partial',[3200,6800,2480,2400]);
    await click('pay');await expect('paid',[3200,6800,3600,1280]);
    await click('review');await expect('closed');
    await select(1);await click('decline');await expect('declined',[0,6800,3600,1280]);
    await select(3);await click('pay');await click('close');await expect('closed',[0,6800,4880,0]);
    await click('undo');await expect('paid');
    if(width===390){
      const file=page.waitForEvent('download');
      await click('export');
      const stream=await (await file).createReadStream();
      let csv='';
      for await(const part of stream)csv+=part.toString();
      if(!csv.includes('Sam Park')||!csv.includes('Wed 20')||!csv.includes('2800')||csv.split('\r\n').length!==5)throw Error('Export');
    }
    await page.click('#tour');
    if(width<=600)await page.click('#tour');
    await select(1);
    if(await owner.evaluate(el=>el.classList.contains('watching'))) throw Error('Did not take over');
    await expect('stale',start);
  }
  for(const rate of [0,30]){
    await page.goto(home+'painting.html?case=painting');
    await expect('question',[5700,4000,800,1280]);
    await page.goto(home+'painting.html?demo=quote#demo');
    await click('visit');await click('measure');
    await expect('price',start);
    await page.selectOption('#rate',String(rate));
    await page.selectOption('#days','5');
    const deposit=rate*25;
    if(!(await page.innerText('#draft')).includes('$'+deposit))throw Error('Deposit preview');
    await owner.locator('button[type="submit"]').click();
    await click('document');
    if(!(await page.innerText('#job-paper')).includes('$'+deposit))throw Error('Deposit terms');
    await page.keyboard.press('Escape');
    await click('wait');
    if(!(await owner.innerText()).includes('5 days'))throw Error('Follow-up interval');
    await click('accept');
    if(rate){
      await expect('deposit',[3200,6500,800,1280]);
      if(await owner.locator('[data-day]').count())throw Error('Premature booking');
      await click('collect');
    }
    await expect('slot',[3200,6500,800+deposit,1280]);
    if(!rate && (await owner.innerText()).includes('Deposit received'))throw Error('False payment');
    await page.click('[data-day="1"]');
    await click('finish');
    await expect('invoice',[3200,6500,800+deposit,3780-deposit]);
    await click('pay');
    await expect('paid',[3200,6500,3300,1280]);
  }
  await page.goto(home+'desk.html?demo=quote');
  await page.locator('#work').selectOption({index:2});
  await page.locator('#area').selectOption({index:2});
  await page.click('#send');
  await page.locator('#jobs button').first().click();
  await page.click('#handoff');
  await expect('reached',start);
  const text=await owner.locator('.owner-body').innerText();
  if(!text.includes('Two bedrooms')||!text.includes('Riley Park')) throw Error('Scope lost');
  return '4 sizes, custom deposit and follow-up policies, cash and invoice reconciliation, exceptions, shared dates, takeover, export, form handoff passed';
}
