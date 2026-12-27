// The game films itself: every scene of scenes.js is played one picture at a time and written into a file of its own, then the sound is put together (score.mjs).
//   npm i puppeteer-core          (needs Chrome and ffmpeg)
//   node tools/film/film.mjs --out trailer.mp4
//   --scenes cage,call            only these          --stills 1.2,3.4   only these moments, as pictures
//   --sheet 0.5                   one small picture every half second, side by side
//   --film upright --size 1080x1920 --lang zh         the upright one
//   --sound                       only the sound, as a .wav
//   --part 1/2                    every second scene: two of these side by side are nearly twice as fast    --join   only put the finished scenes together
import http from 'http';
import fs from 'fs';
import path from 'path';
import { spawn, execFileSync } from 'child_process';
import puppeteer from 'puppeteer-core';
const arg = (k, d) => {
    const i = process.argv.indexOf('--' + k);
    return i < 0 ? d : process.argv[i + 1] === undefined || process.argv[i + 1].startsWith('--') ? true : process.argv[i + 1];
  },
  root = path.resolve(new URL('../..', import.meta.url).pathname),
  which = arg('film', 'trailer'),
  tall = which === 'upright',
  lang = arg('lang', tall ? 'zh' : 'en') === 'zh' ? 0 : 1,
  [w, h] = String(arg('size', tall ? '1080x1920' : '1920x1080'))
    .split('x')
    .map(Number),
  fps = 30,
  out = arg('out', which + '.mp4'),
  tmp = arg('tmp', path.join(process.env.TMPDIR || '/tmp', `birds-${which}-${w}x${h}`));
fs.mkdirSync(tmp, { recursive: true });
const TYPE = {
    '.html': 'text/html',
    '.js': 'text/javascript',
    '.css': 'text/css',
    '.json': 'application/json',
    '.svg': 'image/svg+xml',
    '.woff2': 'font/woff2',
    '.wav': 'audio/wav',
    '.ttf': 'font/ttf',
  },
  server = http.createServer((q, r) => {
    const f = path.join(root, decodeURIComponent(q.url.split('?')[0]).replace(/\/$/, '/index.html'));
    if (!f.startsWith(root) || !fs.existsSync(f)) {
      r.writeHead(404);
      r.end();
      return;
    }
    r.writeHead(200, { 'content-type': TYPE[path.extname(f)] || 'application/octet-stream' });
    fs.createReadStream(f).pipe(r);
  });
await new Promise(d => server.listen(0, '127.0.0.1', d));
async function open() {
  const b = await puppeteer.launch({
      executablePath: process.env.CHROME || '/usr/bin/google-chrome',
      headless: 'new',
      protocolTimeout: 900000,
      args: [
        '--no-sandbox',
        '--use-gl=angle',
        '--use-angle=swiftshader',
        '--enable-unsafe-swiftshader',
        '--ignore-gpu-blocklist',
        '--mute-audio',
        '--hide-scrollbars',
        '--autoplay-policy=no-user-gesture-required',
      ],
    }),
    p = await b.newPage();
  await p.setViewport({ width: w, height: h, deviceScaleFactor: 1 });
  await p.evaluateOnNewDocument(fs.readFileSync(new URL('./clock.js', import.meta.url), 'utf8'));
  p.on('pageerror', e => console.error('page error:', e.message));
  p.on('console', m => m.type() === 'error' && !/ReadPixels/.test(m.text()) && console.error('console:', m.text()));
  await p.goto(`http://127.0.0.1:${server.address().port}/index.html?step`, { waitUntil: 'load' });
  await p.waitForFunction('window.G && G.ready', { timeout: 180000 });
  await p.evaluate(
    async (lang, tall, which) => {
      const m = await import('/tools/film/scenes.js');
      window.film = m;
      window.D = new m.Director(G, { lang, tall });
      D.tall = tall;
      window.LIST = which === 'upright' ? m.UPRIGHT : m.TRAILER;
      if (m.fonts) await m.fonts(which);
      await document.fonts.ready;
      __clock.start();
      const loop = () => {
        requestAnimationFrame(loop);
        if (window.rolling) D.frame(window.drawing !== false);
      };
      requestAnimationFrame(loop);
    },
    lang,
    tall,
    which,
  );
  return { b, p };
}
const start = (p, name) =>
    p.evaluate(async n => {
      window.rolling = false;
      __clock.seed(100 + ([...n].reduce((a, c) => a * 31 + c.charCodeAt(0), 7) % 9973));
      const f = D.begin(n);
      for (let i = 0; i < 40; i++) await __clock.step(33); // whatever was still fading is gone
      window.rolling = true;
      return f;
    }, name),
  step = (p, draw = true) =>
    p.evaluate(
      (d, ms) => {
        window.drawing = d;
        return __clock.step(ms);
      },
      draw,
      1000 / fps,
    ),
  shot = (p, o = {}) => p.screenshot({ type: 'jpeg', quality: 92, optimizeForSpeed: true, ...o });
async function scene(p, name, i) {
  const file = path.join(tmp, `${String(i).padStart(2, '0')}-${name}.mp4`),
    part = file.replace('.mp4', '.part.mp4'),
    n = await start(p, name),
    ff = spawn(
      'ffmpeg',
      [
        '-v',
        'error',
        '-y',
        '-f',
        'image2pipe',
        '-framerate',
        String(fps),
        '-c:v',
        'mjpeg',
        '-i',
        '-',
        '-c:v',
        'libx264',
        '-preset',
        'medium',
        '-crf',
        String(arg('crf', '15')),
        '-pix_fmt',
        'yuv420p',
        '-color_range',
        'tv',
        '-colorspace',
        'bt709',
        '-color_primaries',
        'bt709',
        '-color_trc',
        'bt709',
        '-vf',
        'scale=in_range=full:out_range=tv:in_color_matrix=bt601:out_color_matrix=bt709',
        '-g',
        '60',
        part,
      ],
      { stdio: ['pipe', 'inherit', 'inherit'] },
    ),
    t0 = Date.now();
  for (let k = 0; k < n; k++) {
    await step(p);
    if (!ff.stdin.write(await shot(p))) await new Promise(d => ff.stdin.once('drain', d));
  }
  ff.stdin.end();
  const code = await new Promise(d => ff.on('close', d));
  if (code) throw new Error('ffmpeg ' + code);
  fs.writeFileSync(file.replace('.mp4', '.json'), JSON.stringify({ n, log: await p.evaluate(() => D.log) }));
  fs.renameSync(part, file);
  console.log(`${name}: ${n} pictures, ${((Date.now() - t0) / n).toFixed(0)} ms each`);
}
const { b, p } = await open(),
  list = await p.evaluate(() => LIST),
  only = arg('scenes', '') ? String(arg('scenes')).split(',') : list;
if (arg('stills', '') || arg('sheet', '')) {
  for (const name of only) {
    const n = await start(p, name),
      every = arg('sheet', '') ? Math.round(+arg('sheet') * fps) : 0,
      at = every
        ? Array.from({ length: Math.ceil(n / every) }, (_, k) => k * every)
        : String(arg('stills'))
            .split(',')
            .map(s => Math.round(+s * fps)),
      files = [];
    for (let k = 0; k <= Math.min(n - 1, Math.max(...at)); k++) {
      await step(p, at.includes(k));
      if (at.includes(k)) {
        const f = path.join(tmp, `${name}-${(k / fps).toFixed(2)}.jpg`);
        await shot(p, { path: f });
        files.push(f);
      }
    }
    if (every) {
      const cols = +arg('cols', tall ? 8 : 4),
        s = path.join(tmp, `sheet-${name}.jpg`),
        args = files.flatMap(f => ['-i', f]),
        rows = Math.ceil(files.length / cols),
        lay = files.map((_, i) => `${(i % cols) * w}_${Math.floor(i / cols) * h}`).join('|');
      execFileSync('ffmpeg', [
        '-v',
        'error',
        '-y',
        ...args,
        '-filter_complex',
        files.length > 1 ? `xstack=inputs=${files.length}:layout=${lay}:fill=black` : 'null',
        '-frames:v',
        '1',
        '-q:v',
        '4',
        s,
      ]);
      files.forEach(f => fs.unlinkSync(f));
      console.log(s, `${files.length} pictures, ${rows} rows`);
    } else console.log(files.join('\n'));
  }
} else if (arg('sound', false)) {
  const { soundtrack } = await import('./score.mjs');
  for (const [i, name] of list.entries()) {
    const n = await start(p, name);
    for (let k = 0; k < n; k++) await step(p, false);
    fs.writeFileSync(
      path.join(tmp, `${String(i).padStart(2, '0')}-${name}.json`),
      JSON.stringify({ n, log: await p.evaluate(() => D.log) }),
    );
  }
  await soundtrack({ p, list, tmp, out: null, which, fps });
} else {
  const [a, m] = String(arg('part', '1/1')).split('/').map(Number);
  if (!arg('join', false))
    for (const [i, name] of list.entries()) if (only.includes(name) && i % m === a - 1) await scene(p, name, i);
  if (m === 1 || arg('join', false)) {
    const { soundtrack } = await import('./score.mjs');
    await soundtrack({ p, list, tmp, out, which, fps });
  }
}
await b.close();
server.close();
