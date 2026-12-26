import {chromium} from 'playwright';
import assert from 'node:assert/strict';
import path from 'node:path';
import {fileURLToPath,pathToFileURL} from 'node:url';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'..'),out=path.join(root,'reports/RFQ-Intake');
const app=pathToFileURL(path.join(out,'Start-Demo.html')).href,old=path.join(root,'reports/Flexyshop-Estimator-Workbench/Sample mail'),controls=path.join(root,'reports/RFQ-Blind-Test/Control mail'),case2=path.join(root,'reports/RFQ-Blind-Test/Buyer package');
const browser=await chromium.launch({channel:'msedge',headless:true});
try{
 const ctx=await browser.newContext({offline:true,acceptDownloads:true,viewport:{width:1380,height:940}});
 const page=await ctx.newPage(),errors=[];page.on('pageerror',x=>errors.push(x.message));page.setDefaultTimeout(6500);
 const button=name=>page.getByRole('button',{name,exact:true}).filter({visible:true}).first();
 const click=name=>button(name).click();
 async function importMail(f){await page.locator('#upload').setInputFiles(f)}
 async function review(note){await click('Review fields & files');await page.locator('#note').fill(note);await page.locator('#checked').check();await click('Save line review')}
 const inWork=t=>page.waitForFunction(v=>document.querySelector('#work')?.innerText.includes(v),t);
 async function open(f){await page.goto(app);await importMail(f);await inWork('Estimate intake')}
 await open(path.join(old,'01 - Original RFQ.eml'));assert.equal(await page.locator('tbody tr').count(),3);
 assert.match(await page.locator('#work').innerText(),/PDF 90 \/ DXF 80 mm/);
 await review('Verified source blocks and measured centres.');assert(await button('Release to costing').isDisabled());
 await importMail(path.join(controls,'same_tag_wrong_geometry.eml'));await click('Attach to this case');await click('Quote lines');await review('Both revision tags say B, sources still measure 90 and 80.');
 assert.match(await page.locator('#work').innerText(),/PDF 90 \/ DXF 80 mm/);assert(await button('Release to costing').isDisabled());
 console.log('PASS original case: actual geometry locks before and after same-tag incorrect replacement and human review.');
 await open(path.join(old,'01 - Original RFQ.eml'));await importMail(path.join(old,'02 - Buyer clarification.eml'));await click('Attach to this case');await click('Quote lines');await review('Buyer confirms Rev B; replacement and drawing agree.');
 assert(await button('Release to costing').isEnabled());await click('Release to costing');await inWork('Queued for costing');
 console.log('PASS corrected drawing can be queued.');
 await open(path.join(controls,'finish.eml'));await page.locator('[data-row="2"]').click();await review('Buyer finish note explicitly asks for confirmation.');assert(await button('Release to costing').isDisabled());
 console.log('PASS unresolved purchasing instruction blocks.');
 await open(path.join(case2,'CB-771 supplier inquiry.eml'));assert.equal(await page.locator('tbody tr').count(),2);
 const first=await page.locator('#work').innerText();assert.match(first,/8 \/ 32/);assert.match(first,/3\.5\.4/);assert.match(first,/3\.5\.5/);assert.match(first,/145\.42/);
 await click('Draft buyer email');assert.match(await page.locator('#bodytext').inputValue(),/Hi Jordan/);await click('Close');
 await click('Source mail & files');assert.match(await page.locator('#work').innerText(),/18 Dec 2026/);await click('Quote lines');await page.locator('[data-row="1"]').click();await review('Compared source DXF against page 2 and verified filename version and units.');assert(await button('Release to costing').isEnabled());await click('Release to costing');
 console.log('PASS second case: HTML body, second worksheet, native DXFs, revision conflict, separate clear line and correct addressee.');
 await click('Record measurement');await page.locator('#feature').fill('Spot measurement');await page.locator('#paper').fill('48');await page.locator('#cut').fill('47');await page.locator('#why').fill('Regression check: two corresponding source distances.');await click('Record comparison');await review('Checked recorded discrepancy.');assert(await button('Release to costing').isDisabled());assert.match(await page.locator('#work').innerText(),/Dimension conflict/);
 await click('Map columns');await click('Apply column mapping');await page.locator('[data-row="1"]').click();assert.match(await page.locator('#work').innerText(),/PDF 48 \/ DXF 47/);assert(await button('Release to costing').isDisabled());
 console.log('PASS manual disagreement survives remapping and remains a hard hold.');
 assert.deepEqual(errors,[]);await ctx.close();
}finally{await browser.close()}
