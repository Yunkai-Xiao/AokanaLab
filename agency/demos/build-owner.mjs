import { readFileSync, writeFileSync } from 'node:fs';

const read = file => readFileSync(new URL('../website/' + file, import.meta.url), 'utf8');
const home = read('painting.html');
const start = home.indexOf('<header class="app-head">');
const end = home.indexOf('<section id="compare"');
if (start < 0 || end <= start) throw Error('Owner demo sections missing');
const demo = home.slice(start, end)
  .replace(/<button [^>]*id="play".*?<\/button>/, '')
  .replace(/href="([\w-]+\.html)/g, 'href="https://aokanalab.com/$1');
if (!demo.includes('id="owner"') || demo.includes('id="play"')) throw Error('Check offline navigation');

writeFileSync(new URL('Owner-Desk.html', import.meta.url), `<!doctype html>
<html lang="en-CA">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>West Pine Painting · Job management | AokanaLab</title>
  <style>
${read('site.css')}
${read('owner.css')}
${read('workspace.css')}
  </style>
  <style media="print">${read('print.css')}</style>
</head>
<body class="work-app paint">
  ${demo}</main>
  <script>${read('owner.js')}</script>
</body>
</html>
`);
