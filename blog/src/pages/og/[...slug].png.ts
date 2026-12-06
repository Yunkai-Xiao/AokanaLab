// Generates a 1200×630 share card for every post and lab page at build time,
// so links pasted into X / LinkedIn / Slack / WeChat show a proper preview.
import fs from 'node:fs';
import path from 'node:path';
import satori from 'satori';
import sharp from 'sharp';
import type { APIRoute } from 'astro';
import { getLab, getPosts } from '@/lib/content';
import { SITE } from '@/site.config';

type Card = { title: string; kicker: string; date?: Date };

export async function getStaticPaths() {
  const posts = (await getPosts()).map((p) => ({
    params: { slug: `posts/${p.id}` },
    props: { title: p.data.title, kicker: p.data.type === 'note' ? 'Note' : 'Post', date: p.data.date },
  }));
  const lab = (await getLab()).map((l) => ({
    params: { slug: `lab/${l.id}` },
    props: { title: l.data.title, kicker: 'Lab · try it', date: l.data.date },
  }));
  return [...posts, ...lab, { params: { slug: 'site' }, props: { title: SITE.tagline, kicker: 'Lab notebook' } }];
}

const font = (file: string) =>
  fs.readFileSync(path.resolve(process.cwd(), 'node_modules/@fontsource', file));
const fonts = [
  { name: 'Serif', data: font('instrument-serif/files/instrument-serif-latin-400-normal.woff'), weight: 400 as const, style: 'normal' as const },
  { name: 'Serif', data: font('instrument-serif/files/instrument-serif-latin-400-italic.woff'), weight: 400 as const, style: 'italic' as const },
  { name: 'Mono', data: font('geist-mono/files/geist-mono-latin-400-normal.woff'), weight: 400 as const },
];

const INK = '#0d1b2e';
const CERULEAN = '#1566ad';
const SIGNAL = '#ff6a3d';

const h = (type: string, style: Record<string, unknown>, children?: unknown) => ({
  type,
  props: { style, children },
});

// Four buoys on a rising course, the last one lit (same as the site mark).
const buoys = (scale: number) =>
  h(
    'div',
    { display: 'flex', position: 'relative', width: 24 * scale, height: 16 * scale },
    [
      [3, 12.5],
      [9, 9],
      [15, 6.5],
      [21, 3.5],
    ].map(([x, y], i) =>
      h('div', {
        position: 'absolute',
        left: (x - 2.4) * scale,
        top: (y - 2.4) * scale,
        width: 4.8 * scale,
        height: 4.8 * scale,
        borderRadius: 999,
        background: i === 3 ? SIGNAL : CERULEAN,
      }),
    ),
  );

export const GET: APIRoute = async ({ props }) => {
  const { title, kicker, date } = props as Card;
  const size = title.length > 60 ? 72 : title.length > 36 ? 88 : 108;

  const tree = h(
    'div',
    {
      // Satori sizes this box without its padding: 1040 + 2×80 = 1200, 510 + 64 + 56 = 630.
      width: 1040,
      height: 510,
      display: 'flex',
      flexDirection: 'column',
      justifyContent: 'space-between',
      padding: '64px 80px 56px',
      background: 'linear-gradient(180deg, #6fb8f2 0%, #a9d6f8 42%, #dceffd 74%, #f6f9fc 100%)',
      color: INK,
      fontFamily: 'Serif',
    },
    [
      h('div', { display: 'flex', alignItems: 'center', justifyContent: 'space-between' }, [
        h('div', { display: 'flex', alignItems: 'center', gap: 18 }, [
          buoys(2.4),
          h('div', { display: 'flex', fontSize: 44, letterSpacing: -0.5 }, [
            h('span', {}, 'Aokana'),
            h('span', { fontStyle: 'italic', color: '#1566ad' }, 'Lab'),
          ]),
        ]),
        h('div', { display: 'flex', fontFamily: 'Mono', fontSize: 22, color: 'rgba(13,27,46,0.6)', letterSpacing: 2, textTransform: 'uppercase' }, kicker),
      ]),
      h('div', { display: 'flex', flexDirection: 'column' }, [
        h('div', { fontSize: size, lineHeight: 1.06, maxWidth: 1040 }, title),
        h('div', { display: 'flex', marginTop: 40, height: 1, background: INK }),
        h('div', { display: 'flex', justifyContent: 'space-between', marginTop: 18, fontFamily: 'Mono', fontSize: 22, color: '#475870' }, [
          h('span', {}, new URL(import.meta.env.SITE).host),
          h('span', {}, date ? date.toISOString().slice(0, 10).replaceAll('-', '.') : 'A lab notebook kept in public'),
        ]),
      ]),
    ],
  );

  const svg = await satori(tree as never, { width: 1200, height: 630, fonts });
  const png = await sharp(Buffer.from(svg)).png({ compressionLevel: 9 }).toBuffer();
  return new Response(new Uint8Array(png), { headers: { 'Content-Type': 'image/png' } });
};
