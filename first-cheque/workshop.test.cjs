const assert = require('node:assert/strict');
const test = require('node:test');
const { designFor, trial, evaluate } = require('./workshop.js');

for (const id of ['night', 'clear', 'class']) {
  test(id + ' supports a safe, faster revision with distinct field observations', () => {
    const original = evaluate(id);
    assert.equal(original.changed, false);
    assert.equal(original.rolloutAllowed, false);
    assert.ok(original.errors > 0);
    const revision = evaluate(id, { order: ['inspect', 'apply', 'commit'], mode: 1, guard: 1 });
    assert.equal(revision.changed, true);
    assert.equal(revision.errors, 0);
    assert.ok(revision.saved > 0);
    assert.ok(revision.score > original.score);
    assert.equal(revision.rolloutAllowed, true);
    assert.equal(new Set(revision.runs.map((run) => run.detail)).size, 2);
    const careful = evaluate(id, { ...revision.design, guard: 2 });
    assert.equal(careful.errors, revision.errors);
    assert.ok(careful.saved < revision.saved);
  });
}
test('reordering alone affects a physical installation before the valve opens', () => {
  const baseline = trial('clear');
  const safe = trial('clear', { order: ['inspect', 'apply', 'commit'] });
  assert.equal(baseline[0].incident, true);
  assert.equal(safe[0].incident, false);
});
test('recovery targets the user who needs it and consumes a real step', () => {
  const draft = { order: ['inspect', 'apply', 'commit'], mode: 1, guard: 0 };
  const unprotected = trial('night', draft);
  const protectedRuns = trial('night', { ...draft, guard: 1 });
  assert.equal(unprotected[1].incident, true);
  assert.equal(protectedRuns[1].recovered, true);
  assert.equal(protectedRuns[0].time, unprotected[0].time);
  assert.ok(protectedRuns[1].time > unprotected[1].time);
});
test('validation handles old or corrupted drafts and does not mutate stored order', () => {
  const d = designFor('class', { order: ['apply', 'apply', 'commit'], mode: 8, guard: 5 });
  assert.deepEqual(d, designFor('class'));
  d.order.reverse();
  assert.notDeepEqual(d, designFor('class'));
});

for (const company of ['night', 'clear', 'class']) {
  test(company + ' component swap changes per-user behavior, preview state and release consent', () => {
    const baseline = designFor(company);
    const swapped = evaluate(company, { ...baseline, component: 1 });
    assert.equal(swapped.changed, true);
    assert.equal(swapped.changes.length, 1);
    assert.equal(swapped.design.component, 1);
    assert.ok(swapped.runs[0].time < swapped.baseline[0].time);
    assert.ok(swapped.runs[1].time > swapped.baseline[1].time);
    assert.ok(swapped.runs.every((run) => run.componentNote && run.events.length === 4));
    assert.equal(swapped.runs[1].incident, true);
    assert.equal(swapped.rolloutAllowed, false);
    const shipped = evaluate(company, {
      order: ['inspect', 'apply', 'commit'],
      mode: 1,
      guard: 2,
      component: 1,
    });
    assert.equal(shipped.runs[1].incident, false);
    assert.equal(shipped.rolloutAllowed, true);
    assert.ok(shipped.score > swapped.score);
    assert.match(shipped.runs[1].detail, /复点|转接环|递补/);
    assert.deepEqual(designFor(company, JSON.parse(JSON.stringify(shipped.design))), shipped.design);
  });
}
test('physical interlock prevents a novice from opening a partly seated unit and old bases need the adapter', () => {
  const regular = evaluate('clear');
  const retrofit = evaluate('clear', { component: 1 });
  assert.equal(regular.runs[0].incident, true);
  assert.equal(retrofit.runs[0].incident, false);
  assert.equal(regular.runs[1].incident, false);
  assert.equal(retrofit.runs[1].incident, true);
  assert.match(retrofit.runs[1].detail, /转接环/);
});
