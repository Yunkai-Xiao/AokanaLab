#!/usr/bin/env node
// Create a new post or note folder with front matter filled in.
//
//   npm run new -- "My post title"            → long post
//   npm run new -- "Something I learned" note  → short note
//   npm run new -- "Demo name" lab             → lab entry
import fs from 'node:fs';
import path from 'node:path';

const [title, kind = 'post'] = process.argv.slice(2);
if (!title) {
  console.error('Usage: npm run new -- "Title" [post|note|lab]');
  process.exit(1);
}
if (!['post', 'note', 'lab'].includes(kind)) {
  console.error(`Unknown kind "${kind}". Use post, note or lab.`);
  process.exit(1);
}

const slug = title
  .toLowerCase()
  .normalize('NFKD')
  .replace(/[^\w\s-]/g, '')
  .trim()
  .replace(/[\s_]+/g, '-')
  .replace(/-+/g, '-');
if (!slug) {
  console.error('Could not make a URL slug from that title; use some ASCII letters.');
  process.exit(1);
}

// Full UTC timestamp, so entries published on the same day still list newest first.
const date = new Date().toISOString().slice(0, 19) + 'Z';
const base = kind === 'lab' ? 'src/content/lab' : 'src/content/posts';
const dir = path.join(base, slug);
if (fs.existsSync(dir)) {
  console.error(`${dir} already exists.`);
  process.exit(1);
}
fs.mkdirSync(dir, { recursive: true });

const fm =
  kind === 'lab'
    ? `title: ${JSON.stringify(title)}\ndescription: ""\ndate: ${date}\nstatus: wip\ntags: []\ndraft: true`
    : `title: ${JSON.stringify(title)}\ndescription: ""\ndate: ${date}\ntype: ${kind}\ntags: []\ndraft: true`;

fs.writeFileSync(path.join(dir, 'index.mdx'), `---\n${fm}\n---\n\nStart writing here.\n`);
console.log(`Created ${path.join(dir, 'index.mdx')} (draft: true — flip it to false to publish).`);
