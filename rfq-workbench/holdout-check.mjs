import {chromium} from 'playwright';import fs from 'node:fs/promises';import path from 'node:path';import assert from 'node:assert/strict';import {createHash} from 'node:crypto';import {pathToFileURL,fileURLToPath} from 'node:url';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../reports/RFQ-Intake'),val=root+'/Validation',buyer=val+'/Buyer package',app=root+'/Start-Demo.html';
const digest=async f=>createHash('sha256').update(await fs.readFile(f)).digest('hex');
const truth=JSON.parse((await fs.readFile(val+'/Expected.json','utf8')).replace(/^\uFEFF/,''));
assert.equal(await digest(app),truth.frozen_demo);
for(const [f,h] of Object.entries(truth.hashes))assert.equal(await digest(buyer+'/'+f),h);
const records={build:truth.frozen_demo,actions:[],ui:{},errors:[],network:[]};
const browser=await chromium.launch({channel:'msedge'});records.browser=browser.version();
try{const ctx=await browser.newContext({offline:true,viewport:{width:1360,height:930},acceptDownloads:true});const p=await ctx.newPage();p.setDefaultTimeout(7500);p.on('pageerror',e=>records.errors.push(e.message));p.on('request',r=>{if(/^https?:/.test(r.url()))records.network.push(r.url())});
const btn=name=>p.getByRole('button',{name,exact:true}).filter({visible:true}).first(),click=async n=>btn(n).click();
const up=async file=>p.locator('#upload').setInputFiles(buyer+'/'+file);
const waitText=async (s,t)=>p.waitForFunction(([s,t])=>document.querySelector(s)?.textContent.includes(t),[s,t]);
const dl=async(a,f)=>{const [d]=await Promise.all([p.waitForEvent('download'),click(a)]);await d.saveAs(val+'/'+f);};
await p.goto(pathToFileURL(app).href);await up('01 - Frame blank inquiry.eml');await waitText('#notice','quote lines read');
records.ui.initial={notice:await p.locator('#notice').innerText(),metadata:await p.locator('#meta').innerText(),rows:await p.locator('#work tbody tr').allInnerTexts()};
await click('Source mail & files');records.ui.email=await p.locator('#work').innerText();await click('Quote lines');
await click('Map columns');await p.locator('#sheet').selectOption({label:'Blank cost schedule.xlsx · Call-off schedule'});
const header=await p.locator('#header option').evaluateAll(es=>es.find(e=>e.textContent.startsWith('Row 11 ')).value);await p.locator('#header').selectOption(header);
records.ui.suggestedMappings={};for(const k of ['part','name','material','thickness','finish','orderRev'])records.ui.suggestedMappings[k]=await p.locator('#m-'+k).inputValue();
records.ui.suggestedQty=await p.locator('.qmap:checked').evaluateAll(es=>es.map(e=>e.value));
for(const [k,v] of Object.entries({part:'0',name:'1',material:'2',thickness:'3',finish:'4'}))await p.locator('#m-'+k).selectOption(v);
for(const i of [5,6,7])await p.locator('.qmap[value="'+i+'"]').check();
await click('Apply column mapping');await waitText('#work','FX01/FR');records.actions.push('Estimator mapped the purchasing worksheet, row 11, five item fields and all three quantity breaks once.');
records.ui.mapped=await p.locator('#work tbody tr').allInnerTexts();assert.equal(records.ui.mapped.length,2);assert.match(records.ui.mapped[0],/3 \/ 18 \/ 60/);
await click('Edit case fields');await p.locator('#due').fill('22 December 2026, 14:00 Pacific');await p.locator('#pickup').fill('14 January 2027');await click('Save case fields');records.actions.push('Estimator transcribed offer deadline and collection from the original HTML email.');
for(const i of [0,1]){await p.locator('[data-row="'+i+'"]').click();assert.ok(await btn('Release to costing').isDisabled());}
await dl('Export Excel','01 - Before unit confirmation.xlsx');
await click('Draft buyer email');
records.ui.initialDraft=await p.locator('#bodytext').inputValue();
const singleMailDraft=records.ui.initialDraft.replace('We have received the package and are reviewing it for costing.','The two cutting profiles do not declare the model units. Could you confirm the intended units for both files, or send copies with the units specified, so we can compare them with your receiving dimensions?');
assert.notEqual(singleMailDraft,records.ui.initialDraft);
await p.locator('#bodytext').fill(singleMailDraft);
await dl('Save unsent .eml','01b - Estimator unit question.eml');
records.actions.push('First email alone: estimator added a model-unit question to the editable English draft and saved it. The default draft did not ask this question.');
await click('Close');
records.ui.beforeReply=await p.locator('#work').innerText();await up('02 - Confirmed model units.eml');await click('Attach to this case');await click('Quote lines');records.actions.push('Estimator filed the threaded buyer clarification and selected the corresponding unit-declared replacement for each line.');
for(const [i,part,filename] of [[0,'FX01/FR','MK3-front-plate.dxf'],[1,'FX02/RR','MK3-rear-plate.dxf']]){
 await p.locator('[data-row="'+i+'"]').click();await click('Review fields & files');const pp=await p.locator('#pick-pdf option:checked').textContent();assert.match(pp,/Shop envelope check/);const cad=await p.locator('#pick-cad option').evaluateAll((es,n)=>es.find(e=>e.textContent.includes('Message 2')&&e.textContent.endsWith(n))?.value,filename);assert.notEqual(cad,undefined);
 await p.locator('#pick-cad').selectOption(cad);await p.locator('#note').fill(i?'Checked the incoming inspection sheet against the replacement rear profile. Width remains unresolved; ask purchasing.':'Buyer confirmed mm in message 2. Compared envelope, outline, units and BOM for the front blank.');await p.locator('#checked').check();await click('Save line review');
 records.ui[part]=await p.locator('#work').innerText();records.actions.push('Reviewed source identities and buyer fields for '+part+'.');
 if(!i){assert.ok(await btn('Release to costing').isEnabled());await click('Release to costing');records.actions.push('Released the front plate to costing.');}else{assert.match(records.ui[part],/PDF 280 \/ DXF 278/);assert.ok(await btn('Release to costing').isDisabled());records.ui.holdButtonDisabled=true;}
}
await p.screenshot({path:val+'/Dimension hold.png',fullPage:true});await dl('Export Excel','02 - Reviewed intake.xlsx');await click('Draft buyer email');records.ui.draft=await p.locator('#bodytext').inputValue();assert.match(records.ui.draft,/Hi Elisa/);assert.match(records.ui.draft,/FX02\/RR/);assert.match(records.ui.draft,/280 mm, profile 278 mm/);assert.match(records.ui.draft,/proceed separately with FX01\/FR/);await dl('Save unsent .eml','03 - Buyer clarification draft.eml');await click('Close');
await p.setViewportSize({width:390,height:844});assert.ok(await p.evaluate(()=>document.documentElement.scrollWidth<=innerWidth));
assert.deepEqual(records.network,[]);assert.deepEqual(records.errors,[]);assert.equal(await digest(app),truth.frozen_demo);records.outcome='passed with estimator intervention';console.log(JSON.stringify({initial:records.ui.initial,mapping:records.ui.suggestedMappings,qty:records.ui.suggestedQty,held:records.ui.holdButtonDisabled,draft:records.ui.draft},null,2));
}finally{await fs.writeFile(val+'/Observed.json',JSON.stringify(records,null,2));await browser.close();}

