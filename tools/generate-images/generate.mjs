// Draws the PNG images that browsers, search engines and social networks need and cannot take as SVG:
//   wwwroot/images/share.png                  1200 x 630, the picture in link previews (Open Graph, X/Twitter)
//   wwwroot/images/icons/icon-48.png          favicon, 48 px (Google asks for a multiple of 48)
//   wwwroot/images/icons/icon-192.png         favicon for Android and Google search results
//   wwwroot/images/icons/apple-touch-icon.png 180 px, for the iOS home screen (square: iOS rounds it)
//   wwwroot/favicon.ico                       16, 32 and 48 px, for browsers that ask for /favicon.ico
// The sources are the logos in logos/ and the favicon of the design system. Run it again after they change:
//   npm install playwright   (once, anywhere), then   node tools/generate-images/generate.mjs
// Needs Python with Pillow for the .ico (pip install pillow).
import { chromium } from 'playwright';
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..', '..');
const wwwroot = join(root, 'src', 'Website', 'wwwroot');
mkdirSync(join(wwwroot, 'images', 'icons'), { recursive: true });

const night = '#0e0e0f'; // --nacht in docs/design-system/tokens/tokens.css
// The favicon is a rounded square; the iOS icon must be a full square.
const favicon = readFileSync(join(root, 'docs', 'design-system', 'assets', 'favicon.svg'), 'utf8');
const squareFavicon = favicon.replace(/ rx='\d+'/, '');
const dataUrl = svg => 'data:image/svg+xml;base64,' + Buffer.from(svg).toString('base64');
const logo = dataUrl(readFileSync(join(root, 'logos', 'gs-logo-vertical-white.svg'), 'utf8'));

const browser = await chromium.launch();

async function draw(file, width, height, html) {
  const page = await browser.newPage({ viewport: { width, height }, deviceScaleFactor: 1 });
  await page.setContent(`<style>html,body{margin:0;width:${width}px;height:${height}px;overflow:hidden}</style>${html}`);
  await page.evaluate(() => Promise.all([...document.images].map(image => image.decode())));
  await page.screenshot({ path: file, omitBackground: true });
  await page.close();
  console.log('wrote', file);
}

await draw(join(wwwroot, 'images', 'share.png'), 1200, 630,
  `<div style="width:100%;height:100%;background:radial-gradient(70% 90% at 50% 40%,#29292c 0%,transparent 70%),${night};display:grid;place-items:center">
     <img src="${logo}" style="width:760px">
   </div>`);

const icon = (file, size, svg) => draw(file, size, size, `<img src="${dataUrl(svg)}" style="width:${size}px;height:${size}px;display:block">`);
await icon(join(wwwroot, 'images', 'icons', 'icon-48.png'), 48, favicon);
await icon(join(wwwroot, 'images', 'icons', 'icon-192.png'), 192, favicon);
await icon(join(wwwroot, 'images', 'icons', 'apple-touch-icon.png'), 180, squareFavicon);

// Sharper small sizes for the .ico come from the big picture, not from the 48 px one.
const big = join(wwwroot, 'images', 'icons', 'icon-192.png');
execFileSync('python3', ['-c', `
from PIL import Image
Image.open(${JSON.stringify(big)}).convert('RGBA').save(${JSON.stringify(join(wwwroot, 'favicon.ico'))}, sizes=[(16, 16), (32, 32), (48, 48)])
`]);
console.log('wrote', join(wwwroot, 'favicon.ico'));

await browser.close();
