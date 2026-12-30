// The loop, the keys, the memory and the way from chapter to chapter.
import { Stage, Fx, Co, clamp } from './engine.js';
import { readShapes } from './unpack.js';
import { Sound } from './audio.js';
import { Hud, $ } from './ui.js';
import { CHAPTERS, Title } from './chapters.js';
import { Menus } from './menu.js';
// what the keys do. They can be changed in the settings
const KEYS = {
    n1: 'Digit1',
    n2: 'Digit2',
    n3: 'Digit3',
    n4: 'Digit4',
    n5: 'Digit5',
    act: 'Space',
    tab: 'Tab',
    hear: 'KeyR',
    fast: 'KeyF',
    shut: 'KeyX',
    up: 'KeyW',
    down: 'KeyS',
    left: 'KeyA',
    right: 'KeyD',
  },
  ALSO = {
    Numpad1: 'n1',
    Numpad2: 'n2',
    Numpad3: 'n3',
    Numpad4: 'n4',
    Numpad5: 'n5',
    ArrowUp: 'up',
    ArrowDown: 'down',
    ArrowLeft: 'left',
    ArrowRight: 'right',
  };
class Input {
  constructor(G) {
    this.G = G;
    this.pn = [];
    this.ph = [];
    this.notes = [];
    this.hits = new Set();
    this.down = new Set();
    this.x = 640;
    this.y = 360;
    this.hold = false;
    this.last = -1;
    this.at = {};
    this.play = {};
    const c = G.canvas;
    addEventListener('keydown', e => {
      const k = e.code;
      if (G.rebind) {
        e.preventDefault();
        if (e.repeat) return;
        if (k === 'Escape') G.menus.esc();
        else G.rebind(k, e.key);
        return;
      }
      const a = this.what(k);
      if (e.repeat || e.ctrlKey || e.metaKey || e.altKey) {
        if (k === 'Tab' || k === 'Space') e.preventDefault();
        return;
      }
      G.audio.unlock();
      G.ui.touch = false;
      this.down.add(k);
      const page = document.activeElement,
        typing = page && page !== document.body && page !== c;
      if (/^n[1-5]$/.test(a)) this.note(+a[1] - 1);
      else if (a === 'act') {
        this.press('act');
        if (!typing) e.preventDefault();
      } else if (a === 'tab') {
        if (G.chapter?.wantsTab) {
          this.press('tab');
          e.preventDefault();
        }
      } else if (a) this.press(a);
      if (k === 'Enter' || k === 'NumpadEnter') this.press('enter');
      if (k === 'Escape') G.pause();
      if (/^Arrow/.test(k) && !typing) e.preventDefault();
    });
    addEventListener('keyup', e => this.down.delete(e.code));
    // a phone lets the sound begin when the finger is lifted, not when it comes down
    const wake = () => G.paused || G.audio.unlock();
    addEventListener('click', e => {
      wake();
      if (e.detail > 0) document.activeElement?.blur?.();
    }); // a button that was clicked must not get the next Space
    addEventListener('blur', () => {
      this.down.clear();
      this.hold = false;
    });
    // one finger steers, another one may sing meanwhile
    const other = e => this.hold && e.pointerId !== this.finger;
    addEventListener('pointermove', e => {
      if (other(e)) return;
      this.x = e.clientX;
      this.y = e.clientY;
      if (this.hold) this.strum(true);
    });
    // fingers get other words than keys do
    addEventListener('pointerdown', e => (G.ui.touch = e.pointerType === 'touch'), true);
    c.addEventListener('pointerdown', e => {
      G.audio.unlock();
      this.x = e.clientX;
      this.y = e.clientY;
      this.hold = true;
      this.finger = e.pointerId;
      this.last = -1;
      if (!this.strum(false)) this.press('click');
    });
    const up = e => {
      this.fastHeld = false;
      if (!other(e)) this.hold = false;
      wake();
    };
    addEventListener('pointerup', up);
    addEventListener('pointercancel', up);
    c.addEventListener('contextmenu', e => e.preventDefault());
  }
  // the five front bars can be plucked with the pointer, and so can the numbers under them while the bars are still missing.
  // soft: the story goes on and a finger makes the bird hum. A mouse hurries the words then, whoever has one has the keys as well
  strum(drag) {
    const ch = this.G.chapter,
      c = ch?.cage,
      soft = !(ch?.plucks || ch?.title);
    if (!c || (soft && !(this.G.ui.touch && ch.murmurs && ch.state() === 's_play'))) return false;
    let b = -1,
      bd = 1e9;
    const S = this.G.stage;
    for (let i = 0; i < 5; i++) {
      const s = c.strings[i];
      if (!s.n.visible && !ch.nums[i]) continue;
      const lo = S.project(c.at(i, 0.0)),
        hi = S.project(c.at(i, 2.35));
      if (this.y < hi.y - 40 || this.y > lo.y + 60) continue;
      const k = clamp((this.y - hi.y) / (lo.y - hi.y || 1)),
        d = Math.abs(this.x - (hi.x + (lo.x - hi.x) * k));
      if (d < bd) {
        bd = d;
        b = i;
      }
    }
    if (b < 0 || bd > (drag ? 13 : 40) * this.G.ui.u) return false;
    if (drag && b === this.last) return true;
    this.last = b;
    this.note(b);
    // a pluck is for the bird and not for the words. A hum only keeps going what has begun
    if (!drag && (!soft || this.G.time - this.at.click < 1)) {
      this.at.click = this.G.time;
      this.play.click ||= !soft;
    }
    return true;
  }
  // which action a key belongs to, and what the key of an action is called
  code(a) {
    return this.G.save.keys?.[a]?.[0] ?? KEYS[a];
  }
  what(k) {
    for (const a in KEYS) if (this.code(a) === k) return a;
    return ALSO[k];
  }
  name(a) {
    const q = this.G.save.keys?.[a];
    if (q) return q[0] === 'Space' ? this.G.ui.T('space') : q[1];
    const k = KEYS[a];
    return k === 'Space' ? this.G.ui.T('space') : k.replace(/Digit|Key/, '');
  }
  range(a, b) {
    const L = a === 'n1' ? ['n1', 'n2', 'n3', 'n4', 'n5'] : ['up', 'left', 'down', 'right'];
    return L.some(x => this.G.save.keys?.[x]) ? L.map(x => this.name(x)).join(' ') : a === 'n1' ? '1–5' : 'WASD';
  }
  set(a, code, key) {
    const K = (this.G.save.keys ??= {}),
      b = this.what(code),
      was = [this.code(a), this.name(a)];
    if (b && b !== a && this.code(b) === code) K[b] = was;
    const N = { ' ': 'Space', ArrowUp: '↑', ArrowDown: '↓', ArrowLeft: '←', ArrowRight: '→' };
    K[a] = [
      code,
      N[key] ??
        (key.length === 1
          ? key.toUpperCase()
          : /^(Shift|Control|Alt)/.test(code)
            ? code
                .replace('Control', 'Ctrl ')
                .replace('Shift', 'Shift ')
                .replace('Alt', 'Alt ')
                .replace('Left', '←')
                .replace('Right', '→')
            : key),
    ];
    for (const x in K) if (K[x][0] === KEYS[x]) delete K[x];
    this.G.store();
  }
  isDown(a) {
    if (this.down.has(this.code(a))) return true;
    for (const k in ALSO) if (ALSO[k] === a && this.down.has(k)) return true;
    return false;
  }
  note(i) {
    this.pn.push(i);
  }
  press(k) {
    this.ph.push(k);
  }
  begin() {
    this.notes = this.pn;
    this.pn = [];
    this.hits = new Set(this.ph);
    this.ph = [];
    // presses that follow one another quickly belong together. play: they are meant for the bird and not for the words (skip in ui.js)
    for (const k of this.hits) {
      if (!(this.G.time - this.at[k] < 1)) this.play[k] = false;
      this.at[k] = this.G.time;
    }
  }
  took(k) {
    return this.hits.delete(k);
  }
  has(k) {
    return this.hits.has(k);
  }
  // the same, for something that the bird does
  used(k) {
    return this.took(k) && (this.play[k] = true);
  }
  // the space bar, or a tap on the picture
  acted() {
    return this.used('act') || this.used('click');
  }
  axis() {
    return { x: this.isDown('right') - this.isDown('left'), y: this.isDown('up') - this.isDown('down') };
  }
}
// a file kept as base64 text, with progress
async function bytes(url, prog) {
  const r = await fetch(url),
    n = +r.headers.get('content-length') || 1.6e6,
    d = r.body.getReader(),
    c = [];
  let k = 0;
  for (;;) {
    const { done, value } = await d.read();
    if (done) break;
    c.push(value);
    k += value.length;
    prog(Math.min(0.98, k / n));
  }
  const t = JSON.parse(await new Blob(c).text()).base64,
    s = atob(t),
    b = new Uint8Array(s.length);
  for (let i = 0; i < s.length; i++) b[i] = s.charCodeAt(i);
  prog(1);
  return b.buffer;
}
export class Game {
  constructor() {
    this.canvas = $('#gl');
    this.dt = 0;
    this.time = 0;
    this.free = false;
    this.paused = false;
    this.lang = 0;
    this.save = {
      ch: 1,
      song: null,
      friend: false,
      recall: null,
      left: null,
      runs: 0,
      vol: 0.9,
      cap: 0,
      stay: 0,
      tips: 1,
      marks: 0,
      keys: {},
      said: {},
    };
    try {
      Object.assign(this.save, JSON.parse(localStorage.getItem('still-singing') || '{}'));
    } catch (e) {}
    const l = this.save.lang ?? (/^zh/i.test(navigator.language || 'zh') ? 0 : 1);
    this.lang = l;
    const s = this.save;
    s.done ??= Array.from({ length: s.runs > 0 ? 9 : (s.ch || 1) - 1 }, (_, i) => i + 1);
    if (s.runs > 0 && s.ch === 9) s.ch = 10;
  }
  store() {
    try {
      localStorage.setItem('still-singing', JSON.stringify(this.save));
    } catch (e) {}
  }
  co(it) {
    return new Co(it);
  }
  async boot() {
    const bar = $('#load i'),
      pr = [0, 0, 0, 0],
      up = () => (bar.style.width = pr[0] * 15 + pr[3] * 15 + pr[1] * 20 + pr[2] * 50 + '%');
    const [content, meshes, sets, sounds] = await Promise.all([
      fetch('assets/content.json').then(r => r.json()),
      bytes('assets/meshes.json', p => {
        pr[0] = p;
        up();
      }),
      bytes('assets/sets.json', p => {
        pr[3] = p;
        up();
      }),
      bytes('assets/sounds.json', p => {
        pr[1] = p;
        up();
      }),
    ]);
    this.content = content;
    this.text = content.text;
    this.num = content.num;
    $('#load span').textContent = this.text.loading[this.lang];
    readShapes(meshes);
    readShapes(sets);
    try {
      this.stage = new Stage(this.canvas);
    } catch (e) {
      $('#load span').textContent = this.text.nogl[this.lang];
      return;
    }
    this.fx = new Fx(this.stage);
    this.audio = new Sound();
    this.audio.setVol(this.save.vol);
    await this.audio.load(sounds, p => {
      pr[2] = p;
      up();
    });
    await Promise.all(['Kai', 'Song', 'Hei'].map(f => document.fonts.load('20px ' + f, '唱').catch(() => 0)));
    this.input = new Input(this);
    this.ui = new Hud(this);
    this.ui.touch = matchMedia('(pointer:coarse)').matches;
    this.menus = new Menus(this);
    this.audio.seen = (v, i, pan) => this.ui.mark(v, i, pan);
    this.fit();
    addEventListener('resize', () => this.fit());
    this.top();
    document.addEventListener('visibilitychange', () => {
      if (this.audio.ctx) document.hidden || this.paused ? this.audio.ctx.suspend() : this.audio.ctx.resume();
    });
    const h = parseInt(location.hash.slice(1));
    if (h >= 1 && h <= CHAPTERS.length) this.goto(h, true);
    else this.home();
    $('#load').style.opacity = 0;
    setTimeout(() => $('#load').remove(), 600);
    this.ready = true;
    if (!location.search.includes('step')) {
      let last = performance.now();
      const loop = n => {
        requestAnimationFrame(loop);
        const d = Math.min(0.05, (n - last) / 1000);
        last = n;
        this.pace(d);
        this.frame(d);
      };
      requestAnimationFrame(loop);
    }
  }
  fit() {
    const w = innerWidth,
      h = innerHeight;
    this.stage.resize(w, h, Math.min(window.devicePixelRatio || 1, 2) * (w * h > 2.4e6 ? 0.8 : 1));
    this.ui.scale(w, h);
  }
  // when frames get slow the picture is drawn with fewer points
  pace(d) {
    this.slow = (this.slow ?? 0) * 0.97 + (d > 0.03 ? 0.03 : 0);
    if (this.slow > 0.75 && this.stage.quality > 0.5) {
      this.stage.quality -= 0.2;
      this.slow = 0;
      this.fit();
    }
  }
  top() {
    const t = $('#top');
    t.innerHTML = `<button id="bl">${this.text.lang[this.lang]}</button><button id="bp" aria-label="menu">☰</button>`;
    $('#bl').onclick = () => {
      this.lang = this.save.lang = 1 - this.lang;
      this.store();
      this.top();
      if (this.chapter?.title) this.home();
      else if (this.paused) this.menus.pause();
    };
    $('#bp').onclick = () => this.pause();
  }
  scene(Cls, n) {
    this.chapter?.end();
    this.fx.clear();
    this.ui.clear();
    this.stage.reset();
    this.audio.muffle(0);
    this.free = false;
    const c = new Cls(this);
    c.n = n;
    if (n) this.save.said[n] = [];
    c.build();
    this.chapter = c;
    this.stage._p = null;
    return c;
  }
  home() {
    this.story = null;
    this.ui.carding = false;
    this.menus.close();
    const c = this.scene(Title, 0);
    this.ui.wipe(false);
    this.story = new Co(c.run());
  }
  // a line that was said, for "lines so far": n narrator, b bird, m machine, mum, t only thought
  heard(who, s) {
    const L = this.save.said[this.chapter?.n];
    if (L && s && L.length < 160) L.push([who, s]);
  }
  // the line for the next bird: one of the list, or what the player wrote
  left() {
    const l = this.save.left;
    return typeof l === 'string' ? l : (this.content.leave[l] ?? this.content.leave[0])[this.lang];
  }
  finish(n) {
    if (!this.save.done.includes(n)) this.save.done.push(n);
    this.store();
  }
  goto(n, quick) {
    this.audio.unlock();
    this.ui.carding = !quick;
    this.menus.close();
    if (n > (this.save.ch || 1)) {
      this.save.ch = n;
    }
    this.store();
    const G = this;
    this.story = new Co(
      (function* () {
        if (quick) {
          G.ui.wipe(false);
          G.scene(CHAPTERS[n - 1], n);
        } else
          yield* G.ui.card(n, () => {
            G.scene(CHAPTERS[n - 1], n);
          });
        yield 0.3;
        yield* G.chapter.run();
        G.finish(n);
        if (n < CHAPTERS.length) G.goto(n + 1);
      })(),
    );
  }
  pause() {
    if (this.ui.menuE.querySelector('.pause')) {
      this.menus.esc();
      return;
    }
    if (!this.chapter) return;
    if (this.chapter.title) {
      if (!this.ui.carding) this.chapter.settings();
      return;
    }
    this.paused = true;
    this.audio.ctx?.suspend();
    this.store();
    this.menus.pause();
  }
  resume() {
    this.paused = false;
    this.menus.close();
    this.input.down.clear();
    this.input.pn = [];
    this.input.ph = [];
    this.audio.ctx?.resume();
  }
  // a chapter that was finished once can be hurried where there is nothing to do
  get fast() {
    const I = this.input;
    return this.canFast && (I.isDown('fast') || I.fastHeld);
  }
  // the small sign in the corner: whose turn is it?
  sign() {
    const c = this.chapter,
      k = !c || c.title || this.ui.carding ? '' : c.state();
    this.canFast = (k === 's_play' || k === 's_hear') && this.save.done.includes(c.n);
    this.ui.state(this.save.tips && !c?.over ? (k === 's_play' && c.humT > 0 ? 's_hum' : k) : '', {
      fast: this.canFast,
      q: c?.waited,
    });
  }
  frame(dt, draw = true) {
    if (this.paused) return;
    const I = this.input,
      S = this.stage;
    this.dt = dt;
    I.begin();
    const c = this.chapter;
    if (c && !this.ui.choosing) for (const n of I.notes) c.canSing || c.title ? c.onNote(n) : c.mute(n);
    for (let k = this.fast ? 4 : 1; k > 0; k--) {
      this.time += dt;
      const t = this.time;
      this.story?.step(dt);
      const q = this.chapter;
      if (q) q.update(dt, t);
      this.audio.update(dt);
      this.fx.update(dt, t);
      S.update(dt, t, (I.x / S.w - 0.5) * 2, (I.y / S.h - 0.5) * 2);
      this.ui.update(dt);
    }
    this.sign();
    if (I.has('act') && c && !c.title && c === this.chapter) this.ui.nudge();
    if (draw) S.draw(this.time);
  }
}
