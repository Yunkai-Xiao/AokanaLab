// The blog's Worker. Static pages are served straight from ./dist by the assets layer; only /api/*
// reaches this code (see `run_worker_first` in wrangler.jsonc).
//
//   GET  /api/comments?term=posts/<slug>   published comments for one thread, oldest first
//   POST /api/comments                     { term, name, body, lang, token, website }
//
// Readers comment without an account. Spam is held back by Cloudflare Turnstile, a per-IP rate
// limit, a honeypot field, and by holding comments with several links for review.

interface D1Result<T> {
  results: T[];
}
interface D1PreparedStatement {
  bind(...values: unknown[]): D1PreparedStatement;
  all<T = Record<string, unknown>>(): Promise<D1Result<T>>;
  first<T = Record<string, unknown>>(): Promise<T | null>;
  run(): Promise<unknown>;
}
interface D1Database {
  prepare(sql: string): D1PreparedStatement;
}
interface Fetcher {
  fetch(request: Request): Promise<Response>;
}

export interface Env {
  DB: D1Database;
  ASSETS: Fetcher;
  /** Turnstile secret key, set with `wrangler secret put TURNSTILE_SECRET`. */
  TURNSTILE_SECRET: string;
}

const NAME_MAX = 40;
const BODY_MAX = 2000;
const RATE_WINDOW_MS = 10 * 60 * 1000;
const RATE_MAX = 5;
/** Comments with this many links or more wait for review instead of showing at once. */
const LINKS_FOR_REVIEW = 2;
const TERM_RE = /^(posts|notes|lab)\/[a-z0-9][a-z0-9-]{0,120}$/;

type ErrorCode =
  | 'bad_request'
  | 'bad_term'
  | 'name_length'
  | 'body_length'
  | 'captcha'
  | 'rate_limited'
  | 'forbidden'
  | 'server';

function json(data: unknown, status = 200): Response {
  return new Response(JSON.stringify(data), {
    status,
    headers: {
      'content-type': 'application/json; charset=utf-8',
      'cache-control': 'no-store',
      'x-content-type-options': 'nosniff',
    },
  });
}

const fail = (error: ErrorCode, status: number) => json({ error }, status);

/** Drop control characters (keeping newlines), normalise line endings and squeeze blank runs. */
function clean(text: string, multiline: boolean): string {
  let t = text.normalize('NFC').replace(/\r\n?/g, '\n').replace(/\t/g, ' ');
  if (!multiline) t = t.replace(/\s+/g, ' ');
  // Other control characters, zero-width and bidi-override characters.
  t = t.replace(/[\u0000-\u0009\u000B-\u001F\u007F​-‏‪-‮⁦-⁩]/g, '');
  if (multiline) t = t.replace(/[  ]+\n/g, '\n').replace(/\n{3,}/g, '\n\n');
  return t.trim();
}

const length = (s: string) => [...s].length;

async function hmac(key: string, data: string): Promise<string> {
  const k = await crypto.subtle.importKey('raw', new TextEncoder().encode(key), { name: 'HMAC', hash: 'SHA-256' }, false, [
    'sign',
  ]);
  const sig = await crypto.subtle.sign('HMAC', k, new TextEncoder().encode(data));
  return [...new Uint8Array(sig)].map((b) => b.toString(16).padStart(2, '0')).join('');
}

async function verifyTurnstile(secret: string, token: string, ip: string | null): Promise<boolean> {
  const form = new FormData();
  form.append('secret', secret);
  form.append('response', token);
  if (ip) form.append('remoteip', ip);
  const res = await fetch('https://challenges.cloudflare.com/turnstile/v0/siteverify', { method: 'POST', body: form });
  if (!res.ok) return false;
  const out = (await res.json()) as { success?: boolean };
  return out.success === true;
}

/** A thread may only be opened for a page that exists on the site. */
async function pageExists(env: Env, origin: string, term: string): Promise<boolean> {
  const res = await env.ASSETS.fetch(new Request(`${origin}/${term}/`, { method: 'HEAD' }));
  return res.status === 200;
}

async function list(env: Env, url: URL): Promise<Response> {
  const term = url.searchParams.get('term') ?? '';
  if (!TERM_RE.test(term)) return fail('bad_term', 400);
  const { results } = await env.DB.prepare(
    `SELECT id, name, body, created_at FROM comments
     WHERE term = ? AND status = 'published'
     ORDER BY created_at ASC LIMIT 500`,
  )
    .bind(term)
    .all<{ id: number; name: string; body: string; created_at: number }>();
  return json({ comments: results });
}

async function create(env: Env, request: Request, url: URL): Promise<Response> {
  // Only the site's own pages may post.
  if (request.headers.get('origin') !== url.origin) return fail('forbidden', 403);
  if (!(request.headers.get('content-type') ?? '').includes('application/json')) return fail('bad_request', 400);

  let input: Record<string, unknown>;
  try {
    input = (await request.json()) as Record<string, unknown>;
  } catch {
    return fail('bad_request', 400);
  }
  const str = (v: unknown) => (typeof v === 'string' ? v : '');

  const term = str(input.term);
  const name = clean(str(input.name), false);
  const body = clean(str(input.body), true);
  const lang = input.lang === 'zh' ? 'zh' : 'en';
  const token = str(input.token);

  if (!TERM_RE.test(term)) return fail('bad_term', 400);
  if (length(name) < 1 || length(name) > NAME_MAX) return fail('name_length', 400);
  if (length(body) < 1 || length(body) > BODY_MAX) return fail('body_length', 400);

  // Honeypot: a field hidden from people. Pretend it worked so bots don't learn anything.
  if (str(input.website)) return json({ status: 'pending' }, 201);

  const ip = request.headers.get('cf-connecting-ip');
  if (!token || !env.TURNSTILE_SECRET || !(await verifyTurnstile(env.TURNSTILE_SECRET, token, ip))) {
    return fail('captcha', 400);
  }
  if (!(await pageExists(env, url.origin, term))) return fail('bad_term', 400);

  const now = Date.now();
  const ipHash = await hmac(env.TURNSTILE_SECRET, ip ?? 'unknown');
  const recent = await env.DB.prepare('SELECT COUNT(*) AS n FROM comments WHERE ip_hash = ? AND created_at > ?')
    .bind(ipHash, now - RATE_WINDOW_MS)
    .first<{ n: number }>();
  if ((recent?.n ?? 0) >= RATE_MAX) return fail('rate_limited', 429);

  const links = (body.match(/https?:\/\/|www\./gi) ?? []).length;
  const status = links >= LINKS_FOR_REVIEW ? 'pending' : 'published';

  const row = await env.DB.prepare(
    `INSERT INTO comments (term, name, body, lang, status, ip_hash, created_at)
     VALUES (?, ?, ?, ?, ?, ?, ?) RETURNING id`,
  )
    .bind(term, name, body, lang, status, ipHash, now)
    .first<{ id: number }>();

  if (status === 'pending') return json({ status }, 201);
  return json({ status, comment: { id: row?.id, name, body, created_at: now } }, 201);
}

export default {
  async fetch(request: Request, env: Env): Promise<Response> {
    const url = new URL(request.url);
    try {
      if (url.pathname === '/api/comments') {
        if (request.method === 'GET') return await list(env, url);
        if (request.method === 'POST') return await create(env, request, url);
        return new Response(null, { status: 405, headers: { allow: 'GET, POST' } });
      }
      return json({ error: 'not_found' }, 404);
    } catch (err) {
      console.error(err);
      return fail('server', 500);
    }
  },
};
