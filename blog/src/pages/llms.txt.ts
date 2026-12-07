// /llms.txt: a plain-text map of the site for AI assistants and answer engines (https://llmstxt.org).
// It is built from the same content helpers as the pages, so a new post appears here on its own.
import type { APIRoute } from 'astro';
import { getLab, getPosts, getTranslations, isoDate } from '@/lib/content';
import { AUTHOR, SITE } from '@/site.config';

export const GET: APIRoute = async ({ site }) => {
  const url = (path: string) => new URL(path, site).href;
  const all = await getPosts();
  const lab = await getLab();
  const zh = await getTranslations();

  const dates = (e: { data: { date: Date; updated?: Date } }) =>
    e.data.updated
      ? `published ${isoDate(e.data.date)}, updated ${isoDate(e.data.updated)}`
      : `published ${isoDate(e.data.date)}`;
  const line = (path: string, title: string, description: string, note?: string) =>
    `- [${title}](${url(path)}): ${description}${note ? ` (${note})` : ''}`;
  const section = (heading: string, lines: string[]) => (lines.length > 0 ? [`## ${heading}`, '', ...lines, ''] : []);

  const posts = all.filter((p) => p.data.type === 'post');
  const notes = all.filter((p) => p.data.type === 'note');
  const translated = all.filter((p) => zh.has(p.id));

  const body = [
    `# ${SITE.name}`,
    '',
    `> ${SITE.description} Written by ${AUTHOR.name}.`,
    '',
    `${AUTHOR.bio} Posts check claims against their sources, show the arithmetic, and end with a list of what was not checked. Prices and figures carry the date they were read. Some posts also have a Chinese version.`,
    '',
    ...section('Posts', posts.map((p) => line(`/posts/${p.id}/`, p.data.title, p.data.description, dates(p)))),
    ...section('Notes', notes.map((p) => line(`/posts/${p.id}/`, p.data.title, p.data.description, dates(p)))),
    ...section('Lab', lab.map((l) => line(`/lab/${l.id}/`, l.data.title, l.data.description, `in-browser demo, ${dates(l)}`))),
    ...section(
      'Chinese versions',
      translated.map((p) => {
        const t = zh.get(p.id)!;
        return line(`/zh/posts/${p.id}/`, t.data.title, t.data.description, `Chinese version of "${p.data.title}"`);
      }),
    ),
    ...section('About', [
      line('/about/', `About ${AUTHOR.name}`, 'Who writes the site and what he works on.'),
      line('/rss.xml', 'RSS feed', 'Every post, note and lab entry, newest first.'),
      line('/sitemap.xml', 'Sitemap', 'Every page with its last-modified date and language versions.'),
    ]),
  ].join('\n');

  return new Response(body, { headers: { 'Content-Type': 'text/plain; charset=utf-8' } });
};
