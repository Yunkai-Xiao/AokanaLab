export function metrics(pairs) {
  const n = pairs.length;
  const arms = [0,1].map(a => {
    const rows = pairs.map(p => p[a]);
    const sum = f => rows.reduce((s,r) => s + f(r), 0);
    const passed = sum(r => Number(r.ok));
    return {passed, rate:100 * passed / n, tokens:sum(r => r.tokens)/n,
      ms:sum(r => r.ms)/n, calls:sum(r => r.trace.length)/n};
  });
  const wins = pairs.filter(([a,b]) => !a.ok && b.ok).length;
  const losses = pairs.filter(([a,b]) => a.ok && !b.ok).length;
  return {arms, wins, losses, n, delta:100*(wins-losses)/n};
}

export function swapAudit(parent, run) {
  if (!parent || run.status !== 'done' || parent.status !== 'done' ||
      run.config.parent !== parent.id || run.config.kind !== 'agent' ||
      run.pairs.length !== parent.pairs.length ||
      ['engine','digest','version'].some(k => parent[k] !== run[k])) return null;
  const a = parent.config, b = run.config;
  const same = (x,y) => JSON.stringify(x) === JSON.stringify(y);
  if (['kind','model','prompts','rule','guide','repeats','options','turns'].some(k=>!same(a[k],b[k])) ||
      a.rows.length !== b.rows.length || a.rows.some(([q,x,y,key],i)=>
        x === y || !same([q,y,x,key==='A'?'B':'A'],b.rows[i]))) return null;
  const eligible = r => ['通过','选错模型'].includes(r.reason);
  return [0,1].map(arm => {
    let matched=0, changed=0;
    run.pairs.forEach((pair,i)=>{
      const p=parent.pairs[i][arm], r=pair[arm];
      if (p.seed !== r.seed || p.index !== r.index || !eligible(p) || !eligible(r)) return;
      matched++;
      if (p.answer !== r.answer) changed++;
    });
    return {matched,changed};
  });
}
