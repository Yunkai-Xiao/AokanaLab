// Node 24. Run with the subdomain build directory and local agency preview running.
import assert from 'node:assert/strict';
import { readFileSync, readdirSync, existsSync } from 'node:fs';
import { join, relative, sep } from 'node:path';
import { DatabaseSync } from 'node:sqlite';
import { randomUUID } from 'node:crypto';
import worker from '../../blog/worker/index.ts';

const dir = process.argv[2];
assert(dir && existsSync(join(dir, 'index.html')), 'Supply the blog build directory');
const read = file => readFileSync(join(dir, file), 'utf8');
const site = 'https://blog.aokanalab.com';
const preview = 'http://127.0.0.1:18635';
const query = '?source=archive&x=a%20b';
const local = path => fetch(preview + path, {redirect:'manual', method:'HEAD'});
const files = readdirSync(dir, {recursive:true, withFileTypes:true});
let redirected = 0, pages = 0;
for (const entry of files) {
  if (!entry.isFile()) continue;
  const file = relative(dir, join(entry.parentPath, entry.name)).split(sep).join('/');
  const path = '/' + file.replace(/index\.html$/, '');
  if (file.endsWith('.html') && !file.startsWith('rfq/')) {
    const html = read(file);
    for (const tag of html.match(/<(?:link|meta) [^>]*(?:canonical|hreflang|og:url"|og:image")[^>]*>/g) ?? []) {
      assert(tag.includes(site + '/'), tag);
    }
    const canonical = {'/zh/':'/zh/posts/', '/404.html':'/404/'}[path] || path;
    assert(html.includes('rel="canonical" href="' + site + canonical + '"'), file);
    pages++;
  }
  if (['index.html','404.html','_headers','llms.txt','robots.txt','sitemap.xml','favicon.svg'].includes(file)) continue;
  const target = path.startsWith('/rfq/') ? 'https://rfq.aokanalab.com' + path.slice(4) : site + path;
  for (const old of path.endsWith('/') ? [path,path.slice(0,-1)] : [path]) {
    const res = await local(old + query);
    assert.equal(res.status,301,old);
    const dest = res.headers.get('location');
    // The blog's force-trailing-slash setting also accepts extensionless paths.
    assert([target + query, target.replace(/\/$/,'') + query].includes(dest),old+' -> '+dest);
    redirected++;
  }
}
for (const file of ['rss.xml','sitemap.xml','robots.txt','llms.txt']) {
  assert(read(file).includes(site+'/') && !read(file).includes('https://aokanalab.com/'),file);
}
for (const path of ['/','/sitemap.xml','/robots.txt','/llms.txt','/mark.svg','/AokanaLab-services.pdf','/AokanaLab-Quote-Log.xlsx']) {
  assert.equal((await local(path)).status,200,path);
}
for (const path of ['/sales/','/sales/Vancouver-GHL-Prospects.xlsx','/wrangler.jsonc','/not-found','/api/comments']) {
  assert.equal((await local(path)).status,404,path);
}
console.log({pages, redirected});

// Exercise the existing Worker locally. Only the storage adapter and Turnstile response are simulated.
const term = 'posts/hello-aokanalab';
for (const prefix of ['', 'zh/']) assert(read(prefix + term + '/index.html').includes('data-term="'+term+'"'));
const db = new DatabaseSync(':memory:');
db.exec(readFileSync(new URL('../../blog/migrations/0001_comments.sql',import.meta.url),'utf8'));
const env = {
  DB: {prepare(sql) {
    const statement = db.prepare(sql);
    return {bind(...args) {
      return {first: () => statement.get(...args), all: () => ({results:statement.all(...args)})};
    }};
  }},
  ASSETS:{fetch(req) {
    const url = new URL(req.url);
    assert.equal(url.origin, site);
    return new Response(null,{status:existsSync(join(dir,url.pathname,'index.html')) ? 200 : 404});
  }},
  TURNSTILE_SECRET: randomUUID()
};
const api = site + '/api/comments';
const post = (lang, body, origin=site) => worker.fetch(new Request(api,{
  method:'POST', headers:{origin,'Content-Type':'application/json'},
  body:JSON.stringify({name:'Example',term,lang,body,token:randomUUID()})
}),env);
const original = globalThis.fetch;
try {
  globalThis.fetch = async url => {
    assert.equal(url,'https://challenges.cloudflare.com/turnstile/v0/siteverify');
    return Response.json({success:true});
  };
  assert.equal((await post('en','old domain','https://aokanalab.com')).status,403);
  for (const [lang,body] of [['en','Hello'],['zh','你好']]) {
    assert.equal((await (await post(lang,body)).json()).status,'published');
  }
  assert.equal((await (await post('en','https://example.com https://example.org')).json()).status,'pending');
  const list = await worker.fetch(new Request(api+'?term='+term),env);
  assert.deepEqual((await list.json()).comments.map(c=>c.body).sort(),['Hello','你好']);
  console.log('Local bilingual thread and moderation passed');
} finally {
  globalThis.fetch = original;
  db.close();
}
