import { getCollection, type CollectionEntry } from 'astro:content';

export type Post = CollectionEntry<'posts'>;
export type LabItem = CollectionEntry<'lab'>;

const visible = (e: { data: { draft: boolean } }) => import.meta.env.DEV || !e.data.draft;
type Dated = { id: string; data: { date: Date } };
// Same-timestamp entries fall back to the slug so the order never depends on file-system order.
const newestFirst = (a: Dated, b: Dated) =>
  b.data.date.valueOf() - a.data.date.valueOf() || a.id.localeCompare(b.id);

export async function getPosts(type?: 'post' | 'note') {
  const all = await getCollection('posts', visible);
  return all.filter((p) => !type || p.data.type === type).sort(newestFirst);
}

export async function getLab() {
  return (await getCollection('lab', visible)).sort(newestFirst);
}

export async function getTranslations() {
  const zh = await getCollection('postsZh');
  return new Map(zh.map((e) => [e.id, e]));
}

export async function getAllTags() {
  const counts = new Map<string, number>();
  for (const e of [...(await getPosts()), ...(await getLab())]) {
    for (const t of e.data.tags) counts.set(t, (counts.get(t) ?? 0) + 1);
  }
  return [...counts.entries()].sort((a, b) => b[1] - a[1] || a[0].localeCompare(b[0]));
}

/**
 * A tag page that lists only one or two entries adds nothing a search engine can't get from the
 * entries themselves. Below this count the page stays up but carries noindex and is left out of
 * the sitemap; it becomes indexable on its own once the tag fills in.
 */
export const MIN_INDEXED_TAG = 3;

export const tagSlug = (tag: string) => tag.toLowerCase().trim().replace(/\s+/g, '-');

export function readingMinutes(body = '') {
  const text = body.replace(/```[\s\S]*?```/g, ' ').replace(/<[^>]+>/g, ' ');
  const cjk = (text.match(/[㐀-鿿]/g) ?? []).length;
  const words = text.replace(/[㐀-鿿]/g, ' ').split(/\s+/).filter(Boolean).length;
  return Math.max(1, Math.round(words / 230 + cjk / 400));
}

export function formatDate(date: Date, lang: 'en' | 'zh' = 'en') {
  return date.toLocaleDateString(lang === 'zh' ? 'zh-CN' : 'en-US', {
    year: 'numeric',
    month: lang === 'zh' ? 'long' : 'short',
    day: 'numeric',
    timeZone: 'UTC',
  });
}

export const isoDate = (d: Date) => d.toISOString().slice(0, 10);
