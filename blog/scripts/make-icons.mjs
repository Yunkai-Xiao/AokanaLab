#!/usr/bin/env node
// Render the raster icons from public/favicon.svg. Run `npm run icons` after changing the mark;
// the results are committed, so a normal build does not need this.
import fs from 'node:fs';
import path from 'node:path';
import sharp from 'sharp';

const pub = path.resolve(import.meta.dirname, '../public');
const svg = fs.readFileSync(path.join(pub, 'favicon.svg'), 'utf8');
// Phones round the corners themselves, so home-screen icons fill the whole square.
const square = svg.replace(/(<rect[^>]*?)\s+rx="[^"]*"/, '$1');

// The SVG is 32 units wide; raising the density draws it at the target size instead of scaling up.
const png = (source, size) =>
  sharp(Buffer.from(source), { density: (72 * size) / 32 })
    .resize(size, size)
    .png({ compressionLevel: 9 })
    .toBuffer();

// An .ico file is a small directory followed by one PNG per size.
function ico(images) {
  const header = Buffer.alloc(6);
  header.writeUInt16LE(1, 2); // type: icon
  header.writeUInt16LE(images.length, 4);
  let offset = 6 + 16 * images.length;
  const directory = images.map(({ size, data }) => {
    const entry = Buffer.alloc(16);
    entry.writeUInt8(size, 0); // width
    entry.writeUInt8(size, 1); // height
    entry.writeUInt16LE(1, 4); // colour planes
    entry.writeUInt16LE(32, 6); // bits per pixel
    entry.writeUInt32LE(data.length, 8);
    entry.writeUInt32LE(offset, 12);
    offset += data.length;
    return entry;
  });
  return Buffer.concat([header, ...directory, ...images.map((i) => i.data)]);
}

const write = (name, data) => {
  fs.writeFileSync(path.join(pub, name), data);
  console.log(`${name}  ${data.length} bytes`);
};

write('favicon.ico', ico(await Promise.all([32, 48].map(async (size) => ({ size, data: await png(svg, size) })))));
write('apple-touch-icon.png', await png(square, 180));
write('icon-192.png', await png(square, 192));
write('icon-512.png', await png(square, 512));
