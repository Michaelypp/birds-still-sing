// Two players who aren't there. The first sings whatever it is asked for and goes from the title to the end, the second presses anything at all.
//   npm i puppeteer-core            (needs Chrome)
//   node tools/play.mjs             the whole game, in Chinese and in English
//   node tools/play.mjs --touch     the same on a phone, lying and upright, with nothing but a finger
//   node tools/play.mjs --random 6  six careless players, three minutes each, every one in another chapter
import http from 'http';
import fs from 'fs';
import path from 'path';
import puppeteer from 'puppeteer-core';
const root = path.resolve(new URL('..', import.meta.url).pathname),
  finger = process.argv.includes('--touch'),
  at = process.argv.indexOf('--random'),
  careless = at < 0 ? 0 : +(process.argv[at + 1] ?? 6),
  TYPE = {
    '.html': 'text/html',
    '.js': 'text/javascript',
    '.css': 'text/css',
    '.json': 'application/json',
    '.svg': 'image/svg+xml',
    '.woff2': 'font/woff2',
  },
  server = http.createServer((q, r) => {
    const f = path.join(root, decodeURIComponent(q.url.split('?')[0]).replace(/\/$/, '/index.html'));
    if (!f.startsWith(root) || !fs.existsSync(f)) return r.writeHead(404).end();
    r.writeHead(200, { 'content-type': TYPE[path.extname(f)] || 'application/octet-stream' });
    fs.createReadStream(f).pipe(r);
  });
await new Promise(d => server.listen(0, '127.0.0.1', d));
const browser = await puppeteer.launch({
  executablePath: process.env.CHROME || '/usr/bin/google-chrome',
  headless: 'new',
  args: [
    '--no-sandbox',
    '--use-gl=angle',
    '--use-angle=swiftshader',
    '--enable-unsafe-swiftshader',
    '--ignore-gpu-blocklist',
    '--mute-audio',
  ],
});
let bad = 0;
async function open(lang) {
  const p = await browser.newPage(),
    trouble = [];
  await p.setViewport(
    finger ? { width: lang ? 390 : 844, height: lang ? 780 : 390, isMobile: true, hasTouch: true } : { width: 480, height: 270 },
  );
  p.on('pageerror', e => trouble.push(e.message));
  p.on('console', m => m.type() === 'error' && trouble.push(m.text()));
  await p.goto(`http://127.0.0.1:${server.address().port}/index.html?step`); // ?step: the game waits to be told when the next moment comes
  await p.waitForFunction('window.G && G.ready', { timeout: 120000 });
  await p.evaluate(l => {
    localStorage.clear();
    G.lang = l;
    G.top();
  }, lang);
  return { p, trouble };
}
// what the careful player does, thirty times a second. Its hands are not faster than ours: there is always a pause before the next key.
// With a finger it can only touch what is on the screen
function careful(finger) {
  const I = G.input,
    touch = (x, y, id = 1, event = 'pointerdown') => {
      const e = document.elementFromPoint(x, y) ?? document.body,
        o = { clientX: x, clientY: y, pointerId: id, pointerType: 'touch', bubbles: true };
      e.dispatchEvent(new PointerEvent(event, o));
      if (id > 1) return;
      e.dispatchEvent(new PointerEvent('pointerup', o));
      e.dispatchEvent(new MouseEvent('click', o));
    },
    on = s => {
      const r = (s.nodeType ? s : document.querySelector(s)).getBoundingClientRect();
      touch(r.x + r.width / 2, r.y + r.height / 2);
    },
    note = i => {
      if (!finger) return I.note(i);
      const c = G.chapter;
      if (G.ui.choosing) on(document.querySelectorAll('.choice, .opt')[i]);
      else if (document.querySelector('#lyre.on')) on(`#lyre [data-n="${i + 1}"]`);
      else if (c.nums[i]) on(c.nums[i].el);
      else {
        const q = G.stage.project(c.cage.at(i, 1.3));
        touch(q.x, q.y);
      }
    },
    space = () =>
      finger ? touch((0.2 + Math.random() * 0.6) * innerWidth, (0.25 + Math.random() * 0.6) * innerHeight) : I.press('act'),
    tab = () => (finger ? on('#hint span') : I.press('tab')),
    way = [
      [11, 0],
      [23, -1],
      [25.5, -9],
      [28, -14.5],
      [36, -19.5],
      [43.5, -18.6],
      'first',
      [53, -22],
      [62, -28],
      [67.8, -29],
      'parrot',
      [78, -28],
      [87, -35.5],
      [97, -39.5],
      [108, -37],
      [116, -33],
      [122, -34],
      'three',
      [130, -34],
      'five',
      [138, -33],
      [149, -31],
      [157, -31],
      [164, -31],
    ];
  let rest = 0,
    sing = 0,
    place = 0,
    joke = null,
    heard = 0,
    k = 0;
  const wait = (sec, f) => {
      if (rest > sec) {
        rest = 0;
        f();
      }
    },
    hint = () => document.querySelector('#hint.on');
  return dt => {
    const c = G.chapter,
      ui = G.ui,
      what = c.constructor.name;
    rest += dt;
    sing += dt;
    if (sing > 0.42 && c.canSing && c.want >= 0 && !c.title) {
      sing = 0;
      note(c.want); // the note that is wanted
    }
    if (ui.choosing) return wait(1.1, () => note(Math.floor(Math.random() * ui.choosing)));
    if (what === 'Flight' && c.canFlap) wait(0.8, space);
    if (what === 'Classroom') {
      if (c.wantsTab) wait(0.7, tab);
      if (c.recalling && c.canSing) wait(0.5, () => note(c.recalling[k++ % 3] - 1));
    }
    if (what === 'Party') {
      if (c.waiting) return wait(0.9, space);
      const b = ui.talks.find(t => t.el.classList.contains('mask') && !t.dead);
      if (b && b !== joke && G.content.jokes.some(j => j[0] === b.el.textContent)) {
        joke = b;
        if (++heard > 1) space(); // the first one it doesn't get
      }
      if (c.quiet && !c.friend && c.qn.position.x > -4.5) wait(0.5, () => note([4, 2][k++ % 2]));
    }
    if (what === 'Call') {
      if (c.recording) wait(0.5, () => k++ < 6 && note([2, 3, 4, 3, 2, 0][k % 6]));
      else if (hint() && !c.canSing) wait(1.5, space);
    }
    if (what === 'Sea' && G.free) wait(c.flood ? 0.28 : 0.6, space);
    if (what === 'Shaft' && c.canSing) wait(0.7, space);
    if (what === 'Mine') {
      for (const q of ['KeyA', 'KeyD', 'KeyW', 'KeyS']) I.down.delete(q);
      const g = way[place],
        q = finger && G.stage.project(c.p);
      let steer = false;
      if (c.on && g) {
        if (g === 'first') place += c.first.on ? 1 : 0;
        else if (g === 'parrot') place += c.p1 >= 2 ? 1 : 0;
        else if (g === 'three') place += c.woke >= 3 ? 1 : 0;
        else if (g === 'five') place += c.woke >= 5 ? 1 : 0;
        else {
          const x = g[0] - c.p.x,
            y = g[1] - c.p.y;
          if (Math.hypot(x, y) < 1.2) place++;
          if (finger) {
            // the second finger rests on the picture, ahead of the bird
            const l = Math.hypot(x, y) || 1;
            touch(q.x + (x / l) * 140, q.y - (y / l) * 140, 2, I.hold ? 'pointermove' : 'pointerdown');
            steer = true;
          } else {
            if (Math.abs(x) > 0.4) I.down.add(x > 0 ? 'KeyD' : 'KeyA');
            if (Math.abs(y) > 0.4) I.down.add(y > 0 ? 'KeyW' : 'KeyS');
          }
        }
      }
      if (finger && !steer && I.hold) touch(q.x, q.y, 2, 'pointerup');
      if (c.canSing) wait(0.45, () => (c.want >= 0 ? note(c.want) : finger ? on('#lyre .own') : space()));
    }
    if (what === 'Dawn' || what === 'Back') {
      if (c.canSing) wait(0.55, space);
      else if (c.waiting || (!G.free && hint())) wait(1.5, space);
    }
  };
}
if (!careless)
  for (const lang of [0, 1]) {
    const { p, trouble } = await open(lang),
      steps = [];
    await p.evaluate(
      (f, finger) => {
        window.player = eval('(' + f + ')')(finger);
        G.save.friend = false;
        G.goto(1);
      },
      careful.toString(),
      finger,
    );
    let s;
    for (let i = 0; i < 260; i++) {
      s = await p.evaluate(() => {
        for (let k = 0; k < 150; k++) {
          player(1 / 30);
          G.frame(1 / 30, false);
        }
        return { t: Math.round(G.time), n: G.chapter.n, end: !!document.querySelector('.mel') };
      });
      if (steps.at(-1)?.[0] !== s.n) steps.push([s.n, s.t]);
      if (s.end) break;
    }
    if (!s.end) trouble.push(`stuck in chapter ${s.n}`);
    console.log(
      lang ? 'English' : 'Chinese',
      s.end ? `finished after ${s.t} s` : 'NOT FINISHED',
      '· chapters begin at',
      steps.map(q => q[1]).join(' '),
      trouble.length ? trouble.slice(0, 5) : '· no errors',
    );
    bad += trouble.length;
    await p.close();
  }
for (let i = 0; i < careless; i++) {
  const n = (i % 10) + 1,
    { p, trouble } = await open(i % 2);
  await p.evaluate(n => {
    G.save.ch = 10;
    G.goto(n, true);
    const I = G.input,
      any = a => a[Math.floor(Math.random() * a.length)],
      keys = ['KeyW', 'KeyA', 'KeyS', 'KeyD'];
    for (let k = 0; k < 5400; k++) {
      const r = Math.random();
      if (r < 0.1) I.note(Math.floor(Math.random() * 5));
      else if (r < 0.17) I.press(any(['act', 'tab', 'hear', 'enter', 'click', 'shut']));
      else if (r < 0.19) I.down.has(keys[0]) ? I.down.clear() : I.down.add(any(keys));
      else if (r < 0.191) G.paused ? G.resume() : G.pause();
      G.frame(1 / 30, false);
    }
  }, n);
  console.log(
    `careless player ${i + 1}, from chapter ${n} to ${await p.evaluate(() => G.chapter.n)}`,
    trouble.length ? trouble.slice(0, 5) : '· no errors',
  );
  bad += trouble.length;
  await p.close();
}
await browser.close();
server.close();
process.exit(bad ? 1 : 0);
