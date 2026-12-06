// Generates a 1200×630 share card for every post and lab page at build time,
// so links pasted into X / LinkedIn / Slack / WeChat show a proper preview.
import fs from 'node:fs';
import path from 'node:path';
import satori from 'satori';
import sharp from 'sharp';
import type { APIRoute } from 'astro';
import { getLab, getPosts, formatDate } from '@/lib/content';
import { SITE } from '@/site.config';

type Card = { title: string; kicker: string; date?: Date };

export async function getStaticPaths() {
  const posts = (await getPosts()).map((p) => ({
    params: { slug: `posts/${p.id}` },
    props: { title: p.data.title, kicker: p.data.type === 'note' ? 'Note' : 'Post', date: p.data.date },
  }));
  const lab = (await getLab()).map((l) => ({
    params: { slug: `lab/${l.id}` },
    props: { title: l.data.title, kicker: 'Lab · try it in your browser', date: l.data.date },
  }));
  return [...posts, ...lab, { params: { slug: 'site' }, props: { title: SITE.tagline, kicker: 'Lab notebook' } }];
}

const font = (file: string) =>
  fs.readFileSync(path.resolve(process.cwd(), 'node_modules/@fontsource', file));
const fonts = [
  { name: 'Inter', data: font('inter/files/inter-latin-500-normal.woff'), weight: 500 as const },
  { name: 'Inter', data: font('inter/files/inter-latin-700-normal.woff'), weight: 700 as const },
  { name: 'Mono', data: font('jetbrains-mono/files/jetbrains-mono-latin-400-normal.woff'), weight: 400 as const },
];

const h = (type: string, style: Record<string, unknown>, children?: unknown) => ({
  type,
  props: { style, children },
});

export const GET: APIRoute = async ({ props }) => {
  const { title, kicker, date } = props as Card;
  const size = title.length > 60 ? 58 : title.length > 36 ? 68 : 80;

  const tree = h(
    'div',
    {
      width: 1200,
      height: 630,
      display: 'flex',
      flexDirection: 'column',
      justifyContent: 'space-between',
      padding: '72px 80px',
      background: '#f7f6f2',
      fontFamily: 'Inter',
      color: '#1b1c20',
      borderBottom: '14px solid #1f5fbf',
    },
    [
      h('div', { display: 'flex', alignItems: 'center', gap: 18 }, [
        h('div', {
          width: 40,
          height: 40,
          borderRadius: 9,
          background: 'linear-gradient(160deg, #8cc4ff 0%, #1f5fbf 55%, #123a7a 100%)',
        }),
        h('div', { display: 'flex', fontSize: 34, fontWeight: 700, letterSpacing: -1 }, [
          h('span', {}, 'Aokana'),
          h('span', { color: '#1f5fbf' }, 'Lab'),
        ]),
      ]),
      h('div', { display: 'flex', flexDirection: 'column', gap: 26 }, [
        h('div', { fontFamily: 'Mono', fontSize: 24, color: '#8a8d98', textTransform: 'uppercase', letterSpacing: 2 }, kicker),
        h('div', { fontSize: size, fontWeight: 700, lineHeight: 1.08, letterSpacing: -2.5, maxWidth: 1040 }, title),
      ]),
      h('div', { display: 'flex', justifyContent: 'space-between', fontFamily: 'Mono', fontSize: 24, color: '#5c5f6b' }, [
        h('span', {}, new URL(import.meta.env.SITE).host),
        h('span', {}, date ? formatDate(date) : ''),
      ]),
    ],
  );

  const svg = await satori(tree as never, { width: 1200, height: 630, fonts });
  const png = await sharp(Buffer.from(svg)).png({ compressionLevel: 9 }).toBuffer();
  return new Response(new Uint8Array(png), { headers: { 'Content-Type': 'image/png' } });
};
