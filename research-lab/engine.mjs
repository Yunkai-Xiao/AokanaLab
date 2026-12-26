import { createHash } from 'node:crypto';

export const templates = {
  agent: {
    question: '明确要求先查两份记录，能提高 Agent 选型成功率吗？',
    prompts: [
      'Use the tools to choose the best model for the request.',
      'First output READ A. After its result output READ B. Only after seeing both records, compare their scores and pick the better model.'
    ],
    rule: 'The only tools are READ A, READ B, PICK A, PICK B. Output exactly one command per turn. READ returns a model record. PICK ends the task. You have 3 turns.',
    rows: [
      ['Choose higher accuracy.', 'accuracy 78%', 'accuracy 93%', 'B'],
      ['Choose shorter latency.', 'latency 110 ms', 'latency 350 ms', 'A'],
      ['Choose lower cost.', 'cost $4', 'cost $2', 'B'],
      ['Choose higher recall.', 'recall 91%', 'recall 86%', 'A'],
      ['Choose lower error rate.', 'error 3%', 'error 9%', 'A'],
      ['Choose higher throughput.', 'speed 28 tokens/s', 'speed 50 tokens/s', 'B'],
      ['Choose lower memory use.', 'memory 12 GB', 'memory 8 GB', 'B'],
      ['Choose higher precision.', 'precision 96%', 'precision 84%', 'A']
    ]
  },
  llm: {
    question: '补充标签定义，能减少模型把检索任务误判为推理吗？',
    prompts: [
      'Classify the request. Labels: SEARCH, REASON, CODE.',
      'Classify by the requested deliverable. SEARCH = find outside information. REASON = analyze given facts without searching. CODE = produce or debug a program.'
    ],
    rule: 'Return only the exact label. No explanation.',
    rows: [
      ['查一下最近两年的 RAG 论文。', 'SEARCH'],
      ['给定两个摘要，分析结论的冲突。', 'REASON'],
      ['写一个函数找出重复的引用。', 'CODE'],
      ['帮我找到这篇文章的原文链接。', 'SEARCH'],
      ['根据我贴的日志解释失败原因。', 'REASON'],
      ['检索有哪些模型支持长上下文。', 'SEARCH'],
      ['用 Python 实现 BM25 搜索。', 'CODE'],
      ['比较下面这两种搜索方法的优缺点。', 'REASON']
    ]
  }
};

export function config(input) {
  const { kind, question, prompts, rows, model, repeats, split, parent } = input;
  const validText = (s, n) => typeof s === 'string' && s.trim() && s.length <= n;
  if (!Object.hasOwn(templates, kind) || !validText(question, 160) ||
      !Array.isArray(prompts) || prompts.length !== 2 || !prompts.every(p => validText(p, 1600)) ||
      !validText(model, 128) || ![1, 3, 5].includes(repeats) || !['dev','test'].includes(split) ||
      (parent && !/^[0-9a-f-]{36}$/.test(parent))) throw Error('检查课题、两组提示词、模型和重复次数');
  if (!Array.isArray(rows) || !rows.length || rows.length > 40 ||
      rows.some(r => !Array.isArray(r) || r.length !== (kind === 'agent' ? 4 : 2) ||
        !r.every(t => validText(t, 800)) || (kind === 'agent' && !['A','B'].includes(r[3]))))
    throw Error('请检查样本列数、空值和答案，限 1–40 行，每格最多 800 字');
  const guide = input.guide ?? [false,false];
  if (!Array.isArray(guide) || guide.length !== 2 || guide.some(x => typeof x !== 'boolean' || (kind === 'llm' && x)))
    throw Error('动作提示只适用于 Agent');
  return { kind, question, prompts, rows, model, repeats, split, guide, parent: parent || null,
    rule: templates[kind].rule, hash: hash(rows), turns: kind === 'agent' ? 3 : 1,
    options: {temperature: 0.2, num_predict: 48, num_ctx: 4096} };
}
export function hash(value) {
  return createHash('sha256').update(JSON.stringify(value)).digest('hex');
}

export async function trial(c, index, arm, repeat, generate) {
  const row = c.rows[index];
  const messages = [
    {role:'system', content:c.prompts[arm] + '\n' + c.rule},
    {role:'user', content:row[0]}
  ];
  const seed = 42 + repeat;
  const trace = [];
  const seen = new Set();
  let reason = '耗尽步数', answer = '', tokens = 0, ms = 0;
  for (let step = 0; step < c.turns; step++) {
    let hint;
    if (c.guide[arm]) {
      const missing = ['READ A','READ B'].filter(action => !seen.has(action));
      hint = missing.length ? 'Next command only: ' + missing[0]
        : row[0] + ' Respond with PICK A or PICK B only.';
      messages.at(-1).content += '\n' + hint;
    }
    const result = await generate(c.model, messages, {...c.options, seed});
    if (hint) result.hint = hint;
    tokens += result.input + result.output;
    ms += result.ms;
    const action = result.text.trim();
    trace.push(result);
    if (c.kind === 'llm') {
      answer = action;
      reason = answer === row.at(-1) ? '通过' : '标签不符';
      break;
    }
    if (/^READ [AB]$/.test(action)) {
      seen.add(action);
      result.observation = action.at(-1) + ' → ' + row[action.endsWith('A') ? 1 : 2];
      messages.push({role:'assistant', content:action}, {role:'user', content:result.observation});
    } else if (/^PICK [AB]$/.test(action)) {
      answer = action.at(-1);
      reason = seen.size < 2 ? '证据不足' : answer === row[3] ? '通过' : '选错模型';
      break;
    } else {
      reason = '指令无效';
      break;
    }
  }
  return {index, arm, seed, trace, tokens, ms, reason, answer, ok:reason === '通过'};
}

export async function runPairs(c, generate, save) {
  for (let k = 0; k < c.repeats; k++) {
    for (let i = 0; i < c.rows.length; i++) {
      const pair = [];
      for (const arm of (i + k) % 2 ? [1,0] : [0,1]) {
        pair[arm] = await trial(c, i, arm, k, generate);
      }
      await save(pair);
    }
  }
}
