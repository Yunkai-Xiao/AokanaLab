// Run against the double-click entry point, in a fresh browser profile.
const assert = require('node:assert/strict');
const path = require('node:path');
const { pathToFileURL } = require('node:url');
const { chromium } = require(process.env.PLAYWRIGHT_MODULE || 'playwright');

async function main() {
  const browser = await chromium.launch({
    channel: process.env.BROWSER_CHANNEL || 'chrome',
    headless: true,
  });
  const entry = pathToFileURL(path.join(__dirname, 'index.html')).href;
  const errors = [];
  async function open(width) {
    const ctx = await browser.newContext({ viewport: { width, height: 900 }, offline: true });
    const page = await ctx.newPage();
    page.setDefaultTimeout(4000);
    page.on('pageerror', (error) => errors.push(error.message));
    await page.goto(entry);
    assert.equal(await page.locator('h1').innerText(), '投资案头');
    assert.ok(
      await page
        .locator('img')
        .evaluateAll((images) => images.every((i) => i.complete && i.naturalWidth)),
    );
    return page;
  }
  const click = (p, action, id) =>
    p
      .locator('[data-action="' + action + '"]' + (id ? '[data-id="' + id + '"]' : ''))
      .first()
      .click();
  const close = (p) => p.locator('#closeDialog').click();
  const widthFits = async (p) =>
    assert.ok(
      await p.evaluate(() => document.documentElement.scrollWidth <= innerWidth),
      await p.locator('h1').innerText(),
    );
  async function sign(p, commitment) {
    await click(p, 'offerPage');
    assert.ok(await p.locator('[data-action="sendOffer"]').isDisabled());
    await click(p, 'commit', commitment);
    await click(p, 'sendOffer');
    assert.equal(await p.locator('h1').innerText(), '支票已签');
  }
  async function edit(p, id, guard, first) {
    await click(p, 'manage', id);
    await click(p, 'editProduct');
    await widthFits(p);
    await p.locator('[data-field="mode"][data-value="1"]').click();
    await p.locator('[data-field="guard"][data-value="' + guard + '"]').click();
    if (id === 'night') {
      await p.locator('[data-component-picker] > summary').click();
      await p.locator('[data-field="component"][data-value="1"]').click();
    }
    if (id !== 'class') await p.locator('[data-move="inspect"][data-offset="-1"]').click();
    else {
      await p.locator('[data-move="commit"][data-offset="1"]').click();
      await p.locator('[data-move="commit"][data-offset="1"]').click();
    }
    if (first) {
      await p.reload();
      assert.equal(
        await p.locator('[data-field="mode"][data-value="1"]').getAttribute('aria-pressed'),
        'true',
      );
    }
    await p.locator('[data-test]').click();
    assert.equal(await p.locator('.ws-trial').count(), 2);
    if (id === 'night') {
      await p.locator('.ws-replay > summary').last().click();
      assert.match(await p.locator('.ws-trial').last().innerText(), /旧收银机/);
    }
    await widthFits(p);
    if (!first) await p.locator('[data-release="rollout"]').click();
    await p.locator('[data-finish]').click();
    assert.ok(
      await p
        .locator('#dialogContent')
        .innerText()
        .then((t) => t.includes('试用')),
    );
    await close(p);
    assert.ok(await p.locator('[data-action="editProduct"]').isDisabled());
  }
  try {
    const game = await open(1344);
    await click(game, 'meet');
    await click(game, 'investigate', 'customers');
    assert.match(await game.locator('.evidence-entry').innerText(), /24 家/);
    await click(game, 'talk', await game.locator('[data-action="talk"]').first().getAttribute('data-id'));
    await sign(game, 'pilot');
    await edit(game, 'night', 1, true);
    await click(game, 'desk');
    await sign(game, 'autonomy');
    await edit(game, 'clear', 1, false);
    await click(game, 'desk');
    await sign(game, 'channel');
    await edit(game, 'class', 1, false);
    assert.equal(await game.locator('#timeLabel').innerText(), '3 天');
    await click(game, 'endOpsPrompt');
    await click(game, 'endOps');
    for (const choice of ['hold', 'sell', 'hold']) {
      await click(game, 'exit', choice);
      await close(game);
    }
    assert.equal(await game.locator('h1').innerText(), '合伙人季报');
    assert.equal(await game.locator('.end-card').count(), 3);
    const metrics = await game.locator('.result .metric-grid').innerText();
    await game.reload();
    assert.equal(await game.locator('.result .metric-grid').innerText(), metrics);
    await game.locator('#journalBtn').click();
    assert.ok((await game.locator('.journal-entry').count()) >= 10);
    await close(game);
    console.log(
      'Offline desktop, evidence, founder conversation, three signatures, three product releases, saved draft, mixed exits and restored annual report:',
      metrics.replace(/\n/g, ' '),
    );

    const mobile = await open(375);
    await widthFits(mobile);
    await click(mobile, 'offerPage');
    await click(mobile, 'commit', 'pilot');
    await mobile.locator('#offerAmount').fill('180');
    await click(mobile, 'sendOffer');
    assert.match(await mobile.locator('#dialogContent').innerText(), /现金不足/);
    await close(mobile);
    await mobile.locator('#offerAmount').fill('5');
    await click(mobile, 'sendOffer');
    assert.match(await mobile.locator('#app').innerText(), /选择了迅流资本/);
    await click(mobile, 'desk');
    await sign(mobile, 'autonomy');
    await edit(mobile, 'clear', 1, true);
    await click(mobile, 'growth', 'supplier');
    await close(mobile);
    await click(mobile, 'desk');
    await click(mobile, 'passPrompt');
    await click(mobile, 'pass');
    await click(mobile, 'desk');
    await click(mobile, 'endOpsPrompt');
    await click(mobile, 'endOps');
    await click(mobile, 'exit', 'sell');
    await close(mobile);
    await widthFits(mobile);
    assert.equal(await mobile.locator('.end-card').count(), 3);
    await click(mobile, 'restartPrompt');
    await click(mobile, 'restart');
    for (let i = 0; i < 3; i++) {
      await click(mobile, 'passPrompt');
      await click(mobile, 'pass');
      await click(mobile, 'desk');
    }
    assert.match(await mobile.locator('.result').innerText(), /留着第一张支票/);
    assert.deepEqual(errors, []);
    console.log(
      'Offline 375px mobile, unaffordable offer, lost bid, hands-on edit, supplier operation, passed deal, all-pass replay, layout and browser errors: OK',
    );
  } finally {
    await browser.close();
  }
}
main().catch((err) => {
  console.error(err);
  process.exitCode = 1;
});
