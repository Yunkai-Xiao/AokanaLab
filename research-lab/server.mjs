import { createServer } from 'node:http';
import { readFile, readdir, mkdir, writeFile, rename } from 'node:fs/promises';
import { randomUUID } from 'node:crypto';
import { config, hash, runPairs, templates } from './engine.mjs';

const host = '127.0.0.1:4827';
const root = new URL('./', import.meta.url);
const at = name => new URL(name, root);
await mkdir(at('runs/'), {recursive:true});
const engine = hash(await readFile(at('engine.mjs'),'utf8'));
const validId = /^[a-f0-9-]{36}$/;
let active = null;

async function persist(run) {
  const file = 'runs/' + run.id;
  await writeFile(at(file + '.tmp'), JSON.stringify(run));
  await rename(at(file + '.tmp'), at(file + '.json'));
}

async function load(id) {
  if (!validId.test(id)) throw Error('无效记录');
  const run = JSON.parse(await readFile(at('runs/' + id + '.json'), 'utf8'));
  if (run.status === 'running' && run.id !== active?.id) run.status = 'interrupted';
  return run;
}

async function ollama(path, data, signal) {
  const response = await fetch('http://127.0.0.1:11434/api/' + path, {
    method:data ? 'POST' : 'GET', body:JSON.stringify(data), redirect:'error',
    headers:{'Content-Type':'application/json'},
    signal:AbortSignal.any([AbortSignal.timeout(data ? 60000 : 3000), ...(signal ? [signal] : [])])
  });
  if (!response.ok) throw Error('本地模型请求失败 · HTTP ' + response.status);
  return response.json();
}
async function models() {
  const {models} = await ollama('tags');
  return models.filter(m => !m.remote_model && !m.remote_host && !/cloud/i.test(m.name))
    .map(({name,digest}) => ({name,digest}));
}
async function generate(model, messages, options, signal) {
  const start = performance.now();
  const r = await ollama('chat', {model, messages, options, stream:false, think:false}, signal);
  if (typeof r.message?.content !== 'string' || !Number.isFinite(r.eval_count)) throw Error('模型未返回完整结果');
  return {text:r.message.content, input:r.prompt_eval_count || 0, output:r.eval_count, ms:Math.round(performance.now()-start)};
}

async function execute(run, controller) {
  try {
    await runPairs(run.config, (...args) => generate(...args, controller.signal), async pair => {
      run.pairs.push(pair);
      await persist(run);
    });
    run.status = 'done';
  } catch (e) {
    run.status = controller.signal.aborted ? 'stopped' : 'error';
    if (run.status === 'error') run.error = e.message;
  } finally {
    run.finished = new Date().toISOString();
    try { await persist(run); } finally { active = null; }
  }
}

async function api(path, input) {
  if (path === '/api/init') {
    const runs = [];
    for (const file of await readdir(at('runs/'))) {
      if (!file.endsWith('.json') || !validId.test(file.slice(0,-5))) continue;
      const {id, started, status, config:c} = await load(file.slice(0,-5));
      runs.push({id, started, status, question:c.question, kind:c.kind, split:c.split});
    }
    return {templates, runs:runs.sort((a,b) => b.started.localeCompare(a.started)), models:await models().catch(()=>[])};
  }
  if (path.startsWith('/api/run/')) return load(path.slice(9));
  if (path === '/api/stop' && input?.id && input.id === active?.id) {
    active.controller.abort();
    return {ok:true};
  }
  if (path === '/api/start' && input) {
    const c = config(input);
    const model = (await models()).find(m => m.name === c.model);
    if (!model) throw Error('请选择已安装的本地模型');
    if (c.parent) {
      const prior = await load(c.parent);
      if (c.split === 'test') {
        if (prior.status !== 'done' || prior.config.split !== 'dev' ||
            prior.digest !== model.digest || prior.engine !== engine ||
            ['prompts','model','kind','question','repeats','guide'].some(k => hash(c[k]) !== hash(prior.config[k])))
          throw Error('验证必须沿用已完成探索的模型、提示词及参数');
        const seen = new Set(prior.config.rows.map(r=>r[0].trim()));
        if (c.rows.some(r => seen.has(r[0].trim()))) throw Error('验证集含探索集中的相同问题，请换用新问题');
      }
    } else if (c.split === 'test') throw Error('先完成一次探索');
    const version = (await ollama('version')).version;
    if (active) throw Error('已有实验正在运行');
    const run = {id:randomUUID(), started:new Date().toISOString(), config:c,
      digest:model.digest, engine, version, status:'running', pairs:[]};
    active = {id:run.id, controller:new AbortController()};
    try { await persist(run); } catch (e) { active = null; throw e; }
    execute(run, active.controller).catch(console.error);
    return {id:run.id};
  }
  throw Error('请求无效或任务已结束');
}

const assets = new Map([['/', 'index.html'],['/app.js','app.js'],['/style.css','style.css'],['/metrics.mjs','metrics.mjs']]);
createServer(async (req,res) => {
  res.setHeader('Cache-Control','no-store');
  res.setHeader('Content-Security-Policy', "default-src 'self'; style-src 'self' 'unsafe-inline'; frame-ancestors 'none'; base-uri 'none'");
  try {
    if (req.headers.host !== host || (req.headers.origin && req.headers.origin !== 'http://' + host)) throw Error('仅限本机');
    const path = req.url;
    if (assets.has(path) && req.method === 'GET') {
      const file = assets.get(path);
      const type = file.endsWith('html') ? 'text/html' : file.endsWith('css') ? 'text/css' : 'text/javascript';
      const body = await readFile(at(file));
      res.writeHead(200, {'Content-Type':type+'; charset=utf-8'});
      return res.end(body);
    }
    if (path === '/favicon.ico') { res.writeHead(204); return res.end(); }
    let input;
    if (req.method === 'POST' && req.headers['content-type'] === 'application/json') {
      const chunks = [];
      let size = 0;
      for await (const chunk of req) {
        if ((size += chunk.length) > 512000) throw Error('数据过大');
        chunks.push(chunk);
      }
      input = JSON.parse(Buffer.concat(chunks).toString());
    } else if (req.method !== 'GET') throw Error('请求格式错误');
    const value = await api(path, input);
    res.writeHead(200, {'Content-Type':'application/json; charset=utf-8'});
    res.end(JSON.stringify(value));
  } catch (e) {
    res.writeHead(400, {'Content-Type':'application/json; charset=utf-8'});
    res.end(JSON.stringify({error:e.message === 'fetch failed' ? '请先启动本地 Ollama' : e.message}));
  }
}).listen(4827,'127.0.0.1',()=> console.log('http://'+host));
