// The sitemap is written here rather than by @astrojs/sitemap so it can use the same content
// helpers as the pages: real last-modified dates, English/Chinese pairs, and no thin tag pages.
import type { APIRoute } from 'astro';
import { getAllTags, getLab, getPosts, getTranslations, isoDate, MIN_INDEXED_TAG, tagSlug } from '@/lib/content';

type Entry = { path: string; lastmod?: Date; alternates?: { lang: string; path: string }[] };

// Every page file without a route parameter, so a new static page is listed without touching this file.
const staticPaths = Object.keys(import.meta.glob('./**/*.astro'))
  .filter((file) => !file.includes('[') && !file.endsWith('/404.astro'))
  .map((file) => `${file.slice(1).replace(/\.astro$/, '').replace(/\/index$/, '')}/`);

const latest = (dates: Date[]) => (dates.length > 0 ? new Date(Math.max(...dates.map(Number))) : undefined);
const xml = (s: string) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');

export const GET: APIRoute = async ({ site }) => {
  const posts = await getPosts();
  const lab = await getLab();
  const zh = await getTranslations();
  const changed = (e: { data: { date: Date; updated?: Date } }) => e.data.updated ?? e.data.date;

  // A listing changes whenever something it lists does.
  const listingDates: Record<string, Date[]> = {
    '/': [...posts, ...lab].map(changed),
    '/posts/': posts.filter((p) => p.data.type === 'post').map(changed),
    '/notes/': posts.filter((p) => p.data.type === 'note').map(changed),
    '/lab/': lab.map(changed),
    '/tags/': [...posts, ...lab].map(changed),
    '/zh/posts/': posts.filter((p) => zh.has(p.id)).map((p) => zh.get(p.id)!.data.updated ?? changed(p)),
  };

  // The two post listings are each other's language versions.
  const listingAlternates = [
    { lang: 'en', path: '/posts/' },
    { lang: 'zh-CN', path: '/zh/posts/' },
    { lang: 'x-default', path: '/posts/' },
  ];
  const entries: Entry[] = staticPaths.map((path) => ({
    path,
    lastmod: latest(listingDates[path] ?? []),
    ...((path === '/posts/' || path === '/zh/posts/') && { alternates: listingAlternates }),
  }));

  for (const post of posts) {
    const en = `/posts/${post.id}/`;
    const translation = zh.get(post.id);
    if (!translation) {
      entries.push({ path: en, lastmod: changed(post) });
      continue;
    }
    const zhPath = `/zh/posts/${post.id}/`;
    const alternates = [
      { lang: 'en', path: en },
      { lang: 'zh-CN', path: zhPath },
      { lang: 'x-default', path: en },
    ];
    entries.push({ path: en, lastmod: changed(post), alternates });
    entries.push({ path: zhPath, lastmod: translation.data.updated ?? changed(post), alternates });
  }

  for (const item of lab) entries.push({ path: `/lab/${item.id}/`, lastmod: changed(item) });

  for (const [tag, count] of await getAllTags()) {
    if (count < MIN_INDEXED_TAG) continue;
    const tagged = [...posts, ...lab].filter((e) => e.data.tags.includes(tag));
    entries.push({ path: `/tags/${tagSlug(tag)}/`, lastmod: latest(tagged.map(changed)) });
  }

  const loc = (path: string) => xml(new URL(path, site).href);
  const urls = entries
    .sort((a, b) => a.path.localeCompare(b.path))
    .map((e) =>
      [
        '<url>',
        `<loc>${loc(e.path)}</loc>`,
        e.lastmod && `<lastmod>${isoDate(e.lastmod)}</lastmod>`,
        ...(e.alternates ?? []).map(
          (a) => `<xhtml:link rel="alternate" hreflang="${a.lang}" href="${loc(a.path)}"/>`,
        ),
        '</url>',
      ]
        .filter(Boolean)
        .join(''),
    );

  const body = [
    '<?xml version="1.0" encoding="UTF-8"?>',
    '<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" xmlns:xhtml="http://www.w3.org/1999/xhtml">',
    ...urls,
    '</urlset>',
    '',
  ].join('\n');

  return new Response(body, { headers: { 'Content-Type': 'application/xml; charset=utf-8' } });
};
