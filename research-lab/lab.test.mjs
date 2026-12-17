import test from 'node:test';
import assert from 'node:assert/strict';
import {config, templates, trial, runPairs} from './engine.mjs';
import {metrics, swapAudit} from './metrics.mjs';

const setup = (kind='agent',extra={}) => config({...templates[kind],kind,model:'local',split:'dev',repeats:1,...extra});
const reply = (...actions) => async () => ({text:actions.shift(),input:10,output:3,ms:6});

test('reject malformed data and unsupported budgets',()=>{
  for (const extra of [{rows:[]},{rows:[['a','b','c','C']]},{repeats:2},{guide:[false,1]}])
    assert.throws(()=>setup('agent',extra));
  assert.throws(()=>setup('llm',{guide:[true,false]}));
});
test('a correct guess before reading both records fails, repeated reads hit budget',async()=>{
  const run=(...actions)=>trial(setup(),0,0,0,reply(...actions));
  assert.equal((await run('READ A','PICK B')).reason,'证据不足');
  assert.equal((await run('READ A','READ A','READ A','PICK B')).reason,'耗尽步数');
  assert.equal((await run('READ A\nREAD B')).reason,'指令无效');
  assert.equal((await run('READ B','READ A','PICK A')).reason,'选错模型');
});
test('observations are delivered one by one, without the answer key',async()=>{
  const c=setup('agent',{guide:[true,false]});
  const inputs=[];
  const tool=reply('READ A','READ B','PICK B');
  const r=await trial(c,0,0,0,async(_,messages)=>{inputs.push(messages.at(-1).content);return tool();});
  assert.deepEqual(inputs,['Choose higher accuracy.\nNext command only: READ A','A → accuracy 78%\nNext command only: READ B',
    'B → accuracy 93%\nChoose higher accuracy. Respond with PICK A or PICK B only.']);
  assert.equal(r.tokens,39);
  assert.equal(r.ok,true);
});
test('paired scoring uses exact labels and alternates order with matched seeds',async()=>{
  const c=setup('llm',{rows:[['task','Y']],repeats:3});
  const pairs=[], order=[];
  await runPairs(c,async(_,m,o)=>{
    const arm=m[0].content.startsWith(c.prompts[0])?0:1;
    order.push([arm,o.seed]);
    return reply(arm?' Y ':'label: Y')();
  },p=>pairs.push(p));
  assert.deepEqual(order,[[0,42],[1,42],[1,43],[0,43],[0,44],[1,44]]);
  assert.equal(metrics(pairs).wins,3);
  assert.equal(metrics(pairs).delta,100);
  assert.equal(metrics(pairs.map(p=>[p[1],p[0]])).losses,3);
});
test('a failed pair does not enter the scoring denominator',async()=>{
  let saved=0;
  await assert.rejects(runPairs(setup('llm'),reply('SEARCH'),()=>saved++));
  assert.equal(saved,0);
});
test('swap audit checks all labels, config and comparable traces',()=>{
  const chosen=answer=>({answer,reason:'通过',seed:42,index:0});
  const p={status:'done',id:'parent',config:setup('agent',{rows:[['q','x','y','A']]}),pairs:[[chosen('A'),chosen('B')]]};
  const r=structuredClone(p);
  r.config.parent=p.id;
  r.config.rows=[['q','y','x','B']];
  r.pairs[0][0]=chosen('B');
  assert.deepEqual(swapAudit(p,r),[{matched:1,changed:1},{matched:1,changed:0}]);
  r.pairs[0][1].reason='证据不足';
  assert.equal(swapAudit(p,r)[1].matched,0);
  r.config.rows[0][3]='A';
  assert.equal(swapAudit(p,r),null);
  r.config.rows[0][3]='B';
  r.config.guide[1]=true;
  assert.equal(swapAudit(p,r),null);
});
