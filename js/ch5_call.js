// 5. The call home. Whatever you say, the letters fall off until only "I'm fine" is left. The same thing happens to her.
import { V, Geo, at, mat, mesh, node, rad, ss, lerp, clamp, Rng } from './engine.js';
import { Chapter } from './chapter.js';
import { Canary, NOTE, PERCH, MINT } from './actors.js';
import * as P from './props.js';
export function glasses(b) {
  const gl = new Geo();
  for (const s of [1, -1]) gl.ring(0.092, 0.01, 24, 5, '#5a2c18', at(0.262, 0.2, 0.168 * s, 0, -s * 0.72, -Math.PI / 2));
  gl.tube(
    [
      [0.328, 0.205, 0.1],
      [0.35, 0.222, 0],
      [0.328, 0.205, -0.1],
    ],
    0.01,
    5,
    '#5a2c18',
  );
  mesh(b.head, gl, mat({}));
}
// the phone is a small lit room with mum in it
export function makePhone(ch, parent, x, y, z) {
  const r = new Rng(3),
    p = node(parent, x, y, z);
  const f = new Geo(),
    W = 2.15,
    H = 4.0,
    B = '#0d1014';
  f.box(W + 0.16, 0.12, 0.24, B, at(0, 0.06, 0), 0.05)
    .box(W + 0.16, 0.12, 0.24, B, at(0, H + 0.06, 0), 0.05)
    .box(0.12, H, 0.24, B, at(-W / 2 - 0.02, H / 2 + 0.06, 0), 0.05)
    .box(0.12, H, 0.24, B, at(W / 2 + 0.02, H / 2 + 0.06, 0), 0.05)
    .box(1.3, 0.12, 1.1, '#39424e', at(0, -0.03, -0.2), 0.04);
  mesh(p, f, mat({ spec: 1.2, gloss: 60 }));
  const q = node(p),
    w = new Geo(),
    c1 = '#f0cfa0';
  w.plane(W, H, c1, at(0, H / 2 + 0.06, -1.5))
    .plane(1.6, H, c1, at(-W / 2, H / 2 + 0.06, -0.75, 0, Math.PI / 2, 0))
    .plane(1.6, H, c1, at(W / 2, H / 2 + 0.06, -0.75, 0, -Math.PI / 2, 0))
    .plane(W, 1.6, '#a8703f', at(0, 0.1, -0.75, -Math.PI / 2))
    .plane(W, 1.6, '#fbe9c8', at(0, H + 0.02, -0.75, Math.PI / 2));
  w.plane(1.25, 1.35, '#fffbe6', at(0.18, 2.75, -1.48), 1);
  w.box(1.4, 0.07, 0.06, '#c98f55', at(0.18, 2.04, -1.45), 0.01)
    .box(1.4, 0.07, 0.06, '#c98f55', at(0.18, 3.46, -1.45), 0.01)
    .box(0.07, 1.45, 0.06, '#c98f55', at(0.18, 2.75, -1.45), 0.01)
    .box(0.07, 1.45, 0.06, '#c98f55', at(-0.5, 2.75, -1.45), 0.01)
    .box(0.07, 1.45, 0.06, '#c98f55', at(0.86, 2.75, -1.45), 0.01);
  P.pot(w, at(0.62, 0.12, -1.15, 0, 0, 0, 0.8), '#b5593a', 0.3, 0.42);
  for (let i = 0; i < 6; i++) P.blade(w, at(0.62, 0.45, -1.15, 0, i, r.r(-0.25, 0.25)), 0.7 + r.r(0, 0.4), 0.05, '#6f9a4a', 0.1);
  w.box(1.9, 0.1, 0.5, '#8a5a34', at(0, 0.72, -0.7), 0.03);
  const wm = mat({ glow: 0 });
  mesh(q, w, wm, { shadow: false });
  const mum = ch.obj(new Canary(q, { s: 0.98, yaw: -1.75, tint: '#fff0dc' }));
  mum.root.position.set(-0.05, 1.28, -0.72);
  mum.fade = mum.fadeT = 0.2;
  glasses(mum);
  const scr = mesh(p, new Geo().plane(W, H, '#05070b', at(0, H / 2 + 0.06, 0.02)), mat({ spec: 2, gloss: 90 }));
  return { p, room: q, wm, mum, scr };
}
export class Call extends Chapter {
  build() {
    const { S, R } = this;
    S.skyc('#0a1326', '#172440', '#0a0f1c');
    S.amb('#3a5078', '#22243a', 0.95);
    S.sun([-0.55, 0.55, -0.55], '#8fb0ee', 1.05, 0.9);
    S.fog('#111b30', 14, 50, 0.9);
    S.bloom = 0.9;
    S.vig = 0.62;
    S.shSize = 7;
    S.drift = 0.08;
    S.light(0, 1.0, 4.2, 6.5, 12, '#c9d8ff', 0.62);
    P.city(R, { body: ['#2a3a5e', '#324672', '#26345a'], win: '#ffd28a', glow: 1.9, lit: 0.34, seed: 11, y: -10, h: 1.25 });
    const g = new Geo();
    for (let k = -4; k <= 4; k++) {
      g.box(0.16, 9, 0.2, '#28324a', at(k * 3.3 - 0.5, 3, -3.6), 0.03);
    }
    g.box(30, 0.2, 0.2, '#28324a', at(-0.5, 5.3, -3.6), 0.03);
    g.box(30, 0.4, 1.0, '#33405c', at(-0.5, -0.1, -3.5), 0.06);
    g.box(30, 5, 0.2, '#222c42', at(-0.5, -2.8, -3.2), 0.02);
    g.box(13.5, 0.22, 4.6, '#4a3a38', at(0.8, -0.22, 0.1), 0.06);
    const r = new Rng(3);
    for (let i = 0; i < 6; i++)
      g.box(
        1.7 - r.r(0, 0.2),
        0.17,
        1.25,
        ['#7a4a4a', '#4a627a', '#7a6c4a', '#5b4a7a'][i % 4],
        at(-4.4 + r.r(-0.05, 0.05), -0.02 + i * 0.175, -0.5, 0, r.r(-0.12, 0.12), 0),
        0.03,
      );
    P.mug(g, at(-4.35, 1.03, -0.45, 0, 0.7, 0), '#e8e4da', '#5a78a0');
    g.lathe(
      [
        [0.01, 0],
        [0.34, 0],
        [0.42, 0.3],
        [0.44, 0.42],
        [0.4, 0.42],
        [0.37, 0.3],
        [0.01, 0.28],
      ],
      26,
      '#d9593c',
      at(-2.7, -0.11, 1.35),
    );
    g.box(0.52, 0.02, 0.03, '#cfa26a', at(-2.7, 0.34, 1.35, 0, 0.5, 0.12), 0.005);
    g.box(0.52, 0.02, 0.03, '#cfa26a', at(-2.68, 0.36, 1.42, 0, 0.3, 0.1), 0.005);
    mesh(R, g, mat({ spec: 0.3, gloss: 24 }));
    this.cageAndBird({ yaw: -0.5 });
    this.bird.fade = this.bird.fadeT = 0.62;
    this.cage.root.position.x = 0;
    const ph = makePhone(this, R, 4.35, -0.08, 0.55);
    this.ph = ph.p;
    this.ph.rotation.y = -0.38;
    this.room = ph.room;
    this.wm = ph.wm;
    this.mum = ph.mum;
    this.scr = ph.scr;
    this.lit = 0;
    this.litT = 0;
    S.cut(1.7, 2.35, 13.2, 1.75, 1.72, 0, 31);
    for (let i = 0; i < 24; i++)
      this.fx.halo(r.r(-14, 14), r.r(-2, 7), -r.r(16, 30), r.r(0.25, 0.7), ['#ffcf8a', '#ff9f6a', '#8ac6ff'][i % 3], 0.22, 1);
    this.buzz = 0;
    this.soft = true;
    this.talkT = 0;
  }
  // over the phone she hears it a second later, and only the end of it. When the screen is dark something else is listening
  noticed() {
    if (this.litT || this.waiting) return;
    this.fx.pulse(this.ph.localToWorld(V(0, 2.4, 0.2)), MINT, 0.5, 2.6, 5, 0.3);
    this.ear = 0.5;
  }
  get reply() {
    return 1.05;
  }
  *answer(a) {
    if (!this.litT || this.falling) return;
    this.mum.nod = 0.6;
    if (this.talkT > 0) return;
    const i = a[a.length - 1];
    this.mum.sing(i, 0.3);
    this.au.note('mum', i, { v: 0.5, pan: 0.4 });
    this.fx.pulse(this.mum.mouth(), '#ffb27a', 0.5, 5, 6, 0.35);
  }
  tick(dt, t) {
    const S = this.S;
    this.talkT -= dt;
    this.ear = Math.max(0, (this.ear ?? 0) - dt * 0.8);
    this.lit = lerp(this.lit, this.litT, Math.min(1, dt * 4));
    const l = this.lit;
    this.scr.visible = l < 0.5;
    this.room.visible = l >= 0.5;
    this.dim = lerp(this.dim ?? 0, this.dimT ?? 0, Math.min(1, dt * 3));
    const d = 1 - 0.72 * this.dim;
    this.wm.uniforms.uGlow.value = l * 1.6 * d;
    const w = this.ph.localToWorld(V(0, 2.6, 0.2));
    S.light(1, w.x, w.y, w.z, 9, '#ffbf70', l * 1.7 * d);
    const i = this.ph.localToWorld(V(0.1, 3.0, -0.7));
    S.light(2, i.x, i.y, i.z, 3.4, '#ffe2b0', l * 1.5 * (0.45 + 0.55 * d));
    const m = Math.max(this.mint ?? 0, this.ear);
    S.light(3, w.x, w.y - 0.4, w.z + 0.2, 9, MINT, m * 1.6);
    if (this.buzz > 0) {
      this.buzz -= dt;
      this.ph.rotation.z = Math.sin(t * 90) * 0.012;
      this.ph.position.x = 4.35 + Math.sin(t * 77) * 0.012;
    } else this.ph.rotation.z = 0;
  }
  mp() {
    return this.mum.root.localToWorld(V(0, 0.88, 0));
  }
  bp() {
    return this.bird.root.localToWorld(V(0.1, 1.0, 0));
  }
  says(k, o) {
    const on = () => {
      this.mum.sing(2, 0.12);
      this.talkT = 0.5;
    };
    return this.ui.talk(() => this.mp(), k, 'mum', { on, ...o });
  }
  // letters let go one after the other; the ones in [ ] stay and move together. The sentence stands on a dark cloud, so that it can be read in front of anything, and long enough to be read.
  // o.head: whose thought it is (then the cloud hangs over that head), o.read: seconds for a letter
  *crumble(src, x0, y0, W, color, o = {}) {
    const { ui, G } = this,
      u = ui.u,
      zh = G.lang === 0,
      { L, cloud, plain, fs, put } = ui.letters(src, x0, y0, W, color, o);
    this.falling = true;
    G.heard('t', src.replace(/[\[\]]/g, ''));
    {
      const hold = ui.stay(0.9 + plain.length * (o.read ?? (zh ? 0.055 : 0.024)), true);
      let w = 0;
      while (w < hold) {
        w += G.dt;
        if (w > 0.5 && ui.skip()) break;
        yield null;
      }
    }
    const go = L.filter(q => !q.keep && q.c !== ' '),
      ord = go.map((_, i) => i).sort((a, b) => ((a * 37) % 101) - ((b * 37) % 101));
    let n = 0,
      t = 0,
      live = true;
    const H = this.S.h;
    this.go(
      (function* () {
        while (live) {
          for (const q of go)
            if (q.on) {
              q.vy += 1500 * u * G.dt;
              q.x += q.vx * G.dt;
              q.y += q.vy * G.dt;
              q.a += q.va * G.dt;
              if (q.y > H - fs * 1.1 && q.vy > 0) {
                q.y = H - fs * 1.1;
                q.vy *= -0.28;
                q.vx *= 0.5;
                q.va *= 0.3;
              }
              put(q);
            }
          yield null;
        }
      })(),
    );
    while (n < ord.length || t < 2) {
      t += G.dt;
      while (n < ord.length && t > n * (1.5 / ord.length)) {
        const q = go[ord[n++]];
        q.on = true;
        q.vx = (Math.random() - 0.5) * 60 * u;
        q.vy = -60 * u * Math.random();
        q.va = (Math.random() - 0.5) * 7;
        if (n % 2) this.au.play('tick', { v: 0.5, rate: 0.7 + Math.random() * 0.5 });
      }
      yield null;
    }
    // what is left moves together
    const K = L.filter(q => q.keep),
      gap = zh ? 0 : 0.5 * u;
    let w = K.reduce((s, q) => s + q.w + gap, 0) + (zh ? 0 : fs * 0.22),
      x = x0 + W / 2 - w / 2;
    const y = K.reduce((s, q) => s + q.y, 0) / K.length;
    K.forEach((q, i) => {
      q.x1 = x;
      x += q.w + gap;
      if (!zh && i === 2) x += fs * 0.22;
      q.x0 = q.x;
      q.y0 = q.y;
      q.y1 = y;
      if (q.c === 'N') q.e.textContent = 'n';
    });
    let k = 0;
    while (k < 1) {
      k = Math.min(1, k + G.dt / 0.55);
      const e = k * k * (3 - 2 * k);
      for (const q of K) {
        q.x = lerp(q.x0, q.x1, e);
        q.y = lerp(q.y0, q.y1, e);
        put(q);
      }
      yield null;
    }
    yield 0.25;
    this.falling = false;
    const s = this;
    this.go(
      (function* () {
        let a = 1;
        cloud.classList.remove('on');
        while (a > 0) {
          a -= s.G.dt / 1.4;
          L.forEach(q => (q.e.style.opacity = Math.max(0, q.keep ? 1 - (1 - a) * 4 : a)));
          yield null;
        }
        live = false;
        L.forEach(q => q.e.remove());
        cloud.remove();
      })(),
    );
  }
  *tell(i) {
    const { ui, G, bird } = this,
      T = G.content.truths[i];
    ui.hint('m17');
    const n = yield* ui.choose(
      T.map(t => t[G.lang].replace(/[\[\]]/g, '')),
      (k, m) => [34, 64 + k * 12.5],
    );
    ui.hint(null);
    const q = ui.last;
    bird.shy = 0.5;
    bird.sing(1, 0.25);
    yield* this.crumble(T[n][G.lang], q.x - 60, q.y + 4, q.w + 120);
    bird.sing(2, 0.3);
    bird.shy = 0;
    yield* ui.talk(() => this.bp(), G.content.fine[G.lang], 'b', { raw: true, hold: 0.7 });
  }
  *run() {
    const { ui, G, bird, au } = this;
    yield 0.9;
    bird.sleep = 0.0;
    const tag = ui.tag('', () => this.ph.localToWorld(V(0, 2.4, 0.1)), 'sign');
    tag.el.style.color = '#ffe0b0';
    let t = 9,
      a = false;
    this.fx.halo(0, 0, 0, 0, '#000', 0);
    ui.hint('m_ans', { beat: 1 });
    this.waiting = true;
    while (!a) {
      t += G.dt;
      if (t > 1.7) {
        t = 0;
        this.buzz = 0.55;
        au.play('buzz', { v: 1, pan: 0.4 });
        this.lit = 0.4;
        tag.el.textContent = ui.T('m_ring');
        bird.yawT = -0.15;
        bird.lookAt(-0.3, 0.1);
      }
      a = this.inp.acted() || this.inp.took('enter');
      yield null;
    }
    this.waiting = false;
    ui.hint(null);
    tag.off();
    this.litT = 1;
    au.play('ding', { v: 0.5 });
    au.start(G.content.music.call);
    yield 0.8;
    yield* ui.say('m1');
    yield* this.says('m2');
    yield* ui.choose([ui.T('m2a')], () => [34, 68]);
    bird.sing(2, 0.25);
    yield* ui.talk(() => this.bp(), 'm2a', 'b', { hold: 0.5 });
    yield* this.says('m3');
    yield* this.tell(0);
    yield* this.says('m6');
    yield* this.says('m4');
    yield* this.tell(1);
    yield* this.says('m6');
    yield* this.says('m5');
    yield* this.tell(2);
    this.mum.lookAt(0, -0.4);
    yield 0.7;
    yield* this.says('m7');
    this.mum.lookAt(0, 0);
    yield* ui.choose([ui.T('m8')], () => [34, 68]);
    bird.sing(3, 0.25);
    yield* ui.talk(() => this.bp(), 'm8', 'b', { hold: 0.5 });
    this.mum.shy = 0.6;
    this.dimT = 1;
    const z = this.S.project(this.mp()),
      w = Math.min(560 * ui.u * (1 + (ui.cap - 1) * 0.6), this.S.w * 0.86),
      x = clamp(z.x - w / 2, 34 * ui.u, this.S.w - w - 34 * ui.u);
    yield 0.45;
    yield* this.crumble(G.content.momTruth[G.lang], x, 0, w, '#ffe6bd', { head: z, read: G.lang === 0 ? 0.115 : 0.046 });
    this.mum.shy = 0;
    this.dimT = 0;
    this.mum.sing(2, 0.3);
    yield* this.says(G.content.fine[G.lang], { raw: true, hold: 1.0 });
    yield 0.3;
    yield* ui.say('m9');
    this.recent = [];
    yield* this.says('m10');
    au.all(0.2);
    this.numbers(true);
    ui.hint('m11');
    this.canSing = true;
    this.notes.length = 0;
    // what was hummed while she was still asking counts as well
    const song = this.recent.slice(-5);
    let q = 0;
    this.recording = true;
    while (song.length < 8) {
      q += G.dt;
      if (this.notes.length) {
        song.push(this.notes.shift() + 1);
        q = 0;
        ui.hint(null);
        this.mum.nod = 0.6;
      }
      this.waited = song.length >= 3 ? clamp(q / 2.1) : 0;
      if (song.length >= 3 && q > 2.1) break;
      if (q > 16) break;
      yield null;
    }
    this.recording = false;
    this.waited = 0;
    yield 0.5;
    this.canSing = false;
    ui.hint(null);
    this.numbers(false);
    G.save.song = song.length >= 3 ? song : G.content.songs.default.slice();
    G.store();
    yield 0.5;
    for (const n of G.save.song.slice(-3)) {
      this.mum.sing(n - 1);
      au.note('mum', n - 1, { v: 0.8, pan: 0.4 });
      this.fx.pulse(this.mum.mouth(), '#ffb27a', 0.8, 7, 6, 0.35);
      yield 0.5;
    }
    yield 0.6;
    yield* this.says('m12');
    yield* ui.choose([ui.T('m13')], () => [34, 68]);
    yield* ui.talk(() => this.bp(), 'm13', 'b', { hold: 0.5 });
    yield* this.says('m14');
    yield 0.3;
    yield* this.says('m15');
    yield 0.3;
    this.litT = 0;
    au.play('tick', { v: 0.8 });
    au.start(null);
    bird.lookAt(0, -0.4);
    yield 2.4;
    // and then
    this.ease(0.3, k => (this.mint = k));
    au.play('ding', { v: 0.8, rate: 1.2 });
    bird.lookAt(-0.3, 0.2);
    bird.hop(0.05);
    const pp = () => this.ph.localToWorld(V(0, 3.3, 0.1));
    // now the machine has it. From here to the bottom of the mine nothing comes out of the beak
    this.soft = false;
    yield* ui.talk(pp, 'm16', 'm');
    for (const n of G.save.song) {
      au.note('perfect', n - 1, { v: 0.8, pan: 0.4 });
      au.note('perfect', (n + 1) % 5, { v: 0.35, pan: 0.4, o: n > 3 ? 1 : 0 });
      this.fx.pulse(pp(), MINT, 0.9, 9, 10, 0.3);
      this.mint = 1.6;
      yield 0.15;
    }
    this.ease(1.2, k => (this.mint = 1 - k));
    bird.shy = 1;
    bird.fadeT = 0.85;
    yield 1.8;
  }
}
