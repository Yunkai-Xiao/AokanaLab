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
  { name: 'Sora', data: font('sora/files/sora-latin-700-normal.woff'), weight: 700 as const },
  { name: 'Sora', data: font('sora/files/sora-latin-300-normal.woff'), weight: 300 as const },
  { name: 'Mono', data: font('geist-mono/files/geist-mono-latin-400-normal.woff'), weight: 400 as const },
];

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
        background: i === 3 ? SIGNAL : '#fff',
      }),
    ),
  );

// A flat cloud bank along the bottom edge: [centre x, centre y, radius].
const CLOUDS = [
  [40, 640, 110], [190, 660, 120], [360, 650, 105], [520, 675, 125], [690, 655, 110],
  [850, 670, 120], [1010, 640, 130], [1150, 600, 120], [1090, 560, 80], [1215, 540, 70],
];
const cloud = ([x, y, r]: number[], color: string, dx = 0, dy = 0, k = 1) =>
  h('div', {
    position: 'absolute',
    left: x - r * k + dx,
    top: y - r * k + dy,
    width: 2 * r * k,
    height: 2 * r * k,
    borderRadius: 999,
    background: color,
  });

export const GET: APIRoute = async ({ props }) => {
  const { title, kicker, date } = props as Card;
  const size = title.length > 60 ? 60 : title.length > 36 ? 72 : 88;

  const tree = h(
    'div',
    {
      position: 'relative',
      width: 1200,
      height: 630,
      display: 'flex',
      background: 'linear-gradient(180deg, #0b5bd3 0%, #1c7dec 40%, #55aeff 78%, #b9dfff 100%)',
      color: '#fff',
      fontFamily: 'Sora',
    },
    [
      ...CLOUDS.map((c) => cloud(c, '#cfe5fb')),
      ...CLOUDS.map((c) => cloud(c, '#ffffff', -c[2] * 0.08, -c[2] * 0.1, 0.92)),
      h(
        'div',
        {
          position: 'absolute',
          left: 0,
          top: 0,
          // Satori sizes this box without its padding: 1040 + 2×80 = 1200, 520 + 60 + 50 = 630.
          width: 1040,
          height: 520,
          display: 'flex',
          flexDirection: 'column',
          justifyContent: 'space-between',
          padding: '60px 80px 50px',
        },
        [
          h('div', { display: 'flex', alignItems: 'center', justifyContent: 'space-between' }, [
            h('div', { display: 'flex', alignItems: 'center', gap: 18 }, [
              buoys(2.4),
              h('div', { display: 'flex', fontSize: 36, letterSpacing: -1.5 }, [
                h('span', { fontWeight: 700 }, 'Aokana'),
                h('span', { fontWeight: 300 }, 'Lab'),
              ]),
            ]),
            h('div', { display: 'flex', fontFamily: 'Mono', fontSize: 22, color: 'rgba(255,255,255,0.85)', letterSpacing: 3, textTransform: 'uppercase' }, kicker),
          ]),
          h('div', { display: 'flex', flexDirection: 'column', marginBottom: 150 }, [
            h('div', { fontSize: size, fontWeight: 700, lineHeight: 1.08, letterSpacing: -size * 0.045, maxWidth: 1000 }, title),
            h('div', { display: 'flex', gap: 18, marginTop: 26, fontFamily: 'Mono', fontSize: 22, color: 'rgba(255,255,255,0.9)' }, [
              h('span', {}, new URL(import.meta.env.SITE).host),
              ...(date ? [h('span', {}, '·'), h('span', {}, date.toISOString().slice(0, 10).replaceAll('-', '.'))] : []),
            ]),
          ]),
        ],
      ),
    ],
  );

  const svg = await satori(tree as never, { width: 1200, height: 630, fonts });
  const png = await sharp(Buffer.from(svg)).png({ compressionLevel: 9 }).toBuffer();
  return new Response(new Uint8Array(png), { headers: { 'Content-Type': 'image/png' } });
};
