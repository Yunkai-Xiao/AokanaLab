const { test } = require("node:test");
const assert = require("node:assert/strict");
const Fund = require("./fund.js");

function sign(s, overrides = {}) {
  const c = Fund.current(s);
  return Fund.offer(s, { ...c.ask, commitment: c.commitments[0].id, ...overrides });
}

test("founder fit changes the decision on the same terms", () => {
  const good = Fund.create(), poor = Fund.create();
  assert.equal(sign(good).accepted, true);
  assert.equal(sign(poor, { commitment: "autonomy" }).accepted, false);
  assert.equal(good.cash, 108);
  assert.equal(poor.cash, 160);
  assert.match(poor.deals.night.news, /夜航/);
  assert.equal(Fund.current(poor).id, "clear");
});

test("terms preview, bad offers, duplicate evidence and expense errors never mutate state", () => {
  const s = Fund.create();
  for (const invalid of [{ amount: 0 }, { amount: Infinity }, { equity: 70 }, { equity: 0 }, { amount: 180 }, { commitment: "unknown" }]) {
    const initial = JSON.stringify(s);
    assert.equal(sign(s, invalid).ok, false);
    assert.equal(JSON.stringify(s), initial);
  }
  assert.deepEqual(Fund.terms(s, { amount: 50, equity: 10, commitment: "channel" }), {
    valuation: 500, remainingCash: 110, founderHint: Fund.current(s).voice, commitmentLabel: "引荐连锁采购"
  });
  assert.equal(Fund.investigate(s, "customers").ok, true);
  assert.equal(s.time, 9);
  assert.equal(Fund.investigate(s, "customers").ok, false);
  assert.equal(s.time, 9);
  sign(s);
  const before = JSON.stringify(s);
  assert.equal(Fund.operate(s, "clear", "supplier").ok, false);
  assert.equal(Fund.workshop(s, "night", { score: NaN, summary: "test" }).ok, false);
  assert.equal(JSON.stringify(s), before);
});

test("a signed firm can receive hands-on or delegated help between deals; progress survives a save", () => {
  let s = Fund.create();
  Fund.investigate(s, "customers");
  assert.ok(sign(s).accepted);
  assert.ok(Fund.workshop(s, "night", { score: 84, release: "pilot", summary: "晚班店长试用了新盘点单。" }).ok);
  assert.ok(s.deals.night.fulfilled);
  assert.equal(s.deals.night.actions[0].release, "pilot");
  const afterTest = JSON.stringify(s);
  assert.equal(Fund.workshop(s, "night", { score: 90, summary: "test" }).ok, false);
  assert.equal(JSON.stringify(s), afterTest);
  assert.ok(Fund.operate(s, "night", "intro").ok);
  assert.match(s.deals.night.actions[1].summary, /客户名单/);
  assert.ok(Fund.operate(s, "night", "delegate").ok);
  assert.equal(Fund.operate(s, "night", "delegate").ok, false);
  assert.equal(Fund.current(s).id, "clear");
  s = JSON.parse(JSON.stringify(s));
  assert.equal(s.time, 4);
  assert.equal(s.cash, 95);
  assert.ok(sign(s).accepted);
  Fund.pass(s);
  assert.equal(s.phase, "operations");
  Fund.closeOperations(s);
  const sell = Fund.exitOptions(s, "clear")[0];
  assert.ok(sell.value > 0);
  assert.ok(Fund.exit(s, "clear", "sell").ok);
  const afterSale = s.cash;
  assert.equal(Fund.exit(s, "clear", "sell").ok, false);
  assert.equal(s.cash, afterSale);
  assert.ok(Fund.exit(s, "night", "hold").ok);
  const r = Fund.report(s);
  assert.equal(s.phase, "complete");
  assert.equal(r.nav, Number((r.cash + s.deals.night.exit.value).toFixed(1)));
  assert.equal(Number(r.companies.reduce((n, row) => n + row.profit, 0).toFixed(1)), r.profit);
  assert.ok(r.companies[2].news);
});

test("all founders sign at their ask with their preferred partner, all passes leave the fund whole", () => {
  const owned = Fund.create(), passed = Fund.create();
  for (const c of Fund.companies) {
    assert.equal(Fund.current(owned).id, c.id);
    assert.ok(sign(owned).accepted);
    assert.ok(Fund.pass(passed).ok);
  }
  assert.equal(owned.cash, 8);
  assert.equal(owned.phase, "operations");
  assert.equal(passed.phase, "complete");
  assert.ok(Fund.report(passed).companies.every(r => r.news.length));
  assert.equal(Fund.report(passed).nav, 160);
  assert.equal(Fund.pass(passed).ok, false);
});

test("shared workdays force a tradeoff between operations and later evidence", () => {
  const s = Fund.create();
  Fund.investigate(s, "customers");
  Fund.investigate(s, "shadow");
  sign(s);
  Fund.operate(s, "night", "intro");
  Fund.workshop(s, "night", { score: 75, summary: "试点完成。" });
  Fund.investigate(s, "supplier");
  assert.ok(sign(s).accepted);
  assert.equal(s.time, 1);
  assert.equal(Fund.investigate(s, "employers").ok, false);
  assert.ok(Fund.investigate(s, "roster").ok);
  Fund.pass(s);
  assert.equal(Fund.operate(s, "clear", "delegate").ok, false);
  assert.equal(s.time, 0);
  assert.ok(Fund.closeOperations(s).ok);
  assert.ok(Fund.exit(s, "clear", "sell").ok);
  assert.ok(Fund.exit(s, "night", "sell").ok);
});

test("all three industries accept a release and tie financial outcomes to its performance", () => {
  for (const c of Fund.companies) {
    const outcomes = [15, 95].map(score => {
      const s = Fund.create();
      for (const opportunity of Fund.companies) {
        if (opportunity.id === c.id) {
          sign(s);
          Fund.workshop(s, c.id, { score, release: "pilot", summary: "试点测量结果。" });
        } else Fund.pass(s);
      }
      Fund.closeOperations(s);
      Fund.exit(s, c.id, "hold");
      return Fund.report(s).nav;
    });
    assert.ok(outcomes[1] > outcomes[0], c.name);
  }
});

test("the same near-threshold deal is decided by how the promise fits the actual conversation", () => {
  const matching = Fund.create();
  const conflicting = Fund.create();
  const bad = JSON.stringify(matching);
  assert.equal(Fund.talk(matching, "later").ok, false);
  assert.equal(JSON.stringify(matching), bad);
  for (const [s, id] of [[matching, "lateShift"], [conflicting, "buyer"]]) {
    assert.ok(Fund.talk(s, id).ok);
    assert.equal(s.cash, 160);
    assert.equal(s.time, 10);
    assert.equal(s.deals.night.conversation.id, id);
    assert.equal(Fund.talk(s, "lateShift").ok, false);
  }
  assert.equal(sign(matching).accepted, true);
  assert.equal(sign(conflicting).accepted, false);
  assert.match(conflicting.deals.night.reason, /出入/);
  for (const c of Fund.companies) {
    const scores = c.conversation.options.map(option => {
      const s = Fund.create();
      while (Fund.current(s).id !== c.id) Fund.pass(s);
      Fund.talk(s, option.id);
      assert.equal(sign(s, { amount: 80 }).accepted, true);
      return s.deals[c.id].trust;
    });
    assert.notEqual(scores[0], scores[1]);
  }
});

test("product-only outcomes report the actual change and the concrete pilot rather than another channel deal", () => {
  for (const c of Fund.companies) {
    const s = Fund.create();
    for (const x of Fund.companies) x === c ? sign(s) : Fund.pass(s);
    const summary = c.product + "的两位试用者顺利完成。";
    Fund.workshop(s, c.id, { score: 94, summary, changes: ["调整确认顺序"] });
    Fund.closeOperations(s);
    const d = s.deals[c.id];
    assert.match(d.news, /调整确认顺序/);
    assert.ok(d.news.includes(summary));
    assert.ok(!d.news.includes(c.market.strong));
    Fund.exit(s, c.id, "hold");
    assert.ok(!d.exit.reason.includes(d.news));
    assert.ok(!d.exit.reason.includes(c.market.strong));
  }
});
