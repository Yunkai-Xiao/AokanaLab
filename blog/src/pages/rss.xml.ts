import rss from '@astrojs/rss';
import type { APIContext } from 'astro';
import { getLab, getPosts } from '@/lib/content';
import { SITE } from '@/site.config';

export async function GET(context: APIContext) {
  const posts = await getPosts();
  const lab = await getLab();
  const items = [
    ...posts.map((p) => ({
      title: p.data.type === 'note' ? `Note: ${p.data.title}` : p.data.title,
      description: p.data.description,
      pubDate: p.data.date,
      link: `/posts/${p.id}/`,
      categories: p.data.tags,
    })),
    ...lab.map((l) => ({
      title: `Lab: ${l.data.title}`,
      description: l.data.description,
      pubDate: l.data.date,
      link: `/lab/${l.id}/`,
      categories: l.data.tags,
    })),
  ].sort((a, b) => b.pubDate.valueOf() - a.pubDate.valueOf());

  return rss({
    title: SITE.name,
    description: SITE.description,
    site: context.site!,
    items,
    customData: `<language>en</language>`,
  });
}
