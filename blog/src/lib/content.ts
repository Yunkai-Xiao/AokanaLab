import { getCollection, type CollectionEntry } from 'astro:content';

export type Post = CollectionEntry<'posts'>;
export type LabItem = CollectionEntry<'lab'>;

const visible = (e: { data: { draft: boolean } }) => import.meta.env.DEV || !e.data.draft;
const newestFirst = (a: { data: { date: Date } }, b: { data: { date: Date } }) =>
  b.data.date.valueOf() - a.data.date.valueOf();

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

/** Compact logbook date: 2026.12.06 */
export const logDate = (d: Date) => isoDate(d).replaceAll('-', '.');

/** Logbook number for every post and note, counting up from the oldest (001, 002, …). */
export async function getLogNumbers() {
  const all = (await getPosts()).slice().reverse();
  return new Map(all.map((p, i) => [p.id, String(i + 1).padStart(3, '0')]));
}
