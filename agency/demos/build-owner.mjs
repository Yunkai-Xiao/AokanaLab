import { readFileSync, writeFileSync } from 'node:fs';

const read = file => readFileSync(new URL('../website/' + file, import.meta.url), 'utf8');
const home = read('painting.html');
const start = home.indexOf('<section id="demo"');
const end = home.indexOf('<section id="contact"');
if (start < 0 || end <= start) throw Error('Owner demo sections missing');
const demo = home.slice(start, end)
  .replace('Owner demo ·', 'AokanaLab ·')
  .replace(/<a href="#contact".*?<\/a>/, '<a href="#compare" class="textlink">Compare services ↓</a>')
  .replace('<svg><use href="#arrow"/></svg>', '→');
if (!demo.includes('id="compare"') || demo.includes('href="#contact"')) throw Error('Check offline navigation');

writeFileSync(new URL('Owner-Desk.html', import.meta.url), `<!doctype html>
<html lang="en-CA">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>West Pine Painting · Job management | AokanaLab</title>
  <style>
${read('site.css')}
${read('owner.css')}
#demo {padding:28px 0}
#demo h2 {font-size:clamp(29px,4vw,40px)}
.owner-intro {font-size:16px}
  </style>
  <style media="print">${read('print.css')}</style>
</head>
<body>
  <main>${demo}</main>
  <script>${read('owner.js')}</script>
</body>
</html>
`);
