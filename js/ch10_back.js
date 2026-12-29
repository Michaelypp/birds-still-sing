// 10. Home. Three birds on the window ledge, and a place between them.
import { V, Geo, at, mat, mesh, node, ss, lerp, clamp, damp, col3 } from './engine.js';
import { Chapter } from './chapter.js';
import { Canary, soft } from './actors.js';
import { balcony } from './ch1_home.js';
import { glasses } from './ch5_call.js';
const LEDGE = -0.05,
  LZ = -3.42,
  OUT = Math.PI / 2,
  HERE = 0.52,
  PX = 1.36,
  PZ = -1.18; // the pot
// from far away over the roofs to the place on the ledge
const WAY = [
  [-12, 7.4, -40],
  [-7, 6.0, -30],
  [2.6, 5.0, -19],
  [2.4, 3.1, -11],
  [0.7, 1.7, -6.2],
  [HERE, 0.48, LZ],
].map(p => V(...p));
const way = u => {
  const n = WAY.length - 1,
    q = clamp(u) * n,
    i = Math.min(n - 1, Math.floor(q)),
    t = q - i,
    P = k => WAY[clamp(k, 0, n)],
    a = P(i - 1),
    b = P(i),
    c = P(i + 1),
    d = P(i + 2),
    f = k =>
      0.5 *
      (2 * b[k] +
        (c[k] - a[k]) * t +
        (2 * a[k] - 5 * b[k] + 4 * c[k] - d[k]) * t * t +
        (3 * b[k] - a[k] - 3 * c[k] + d[k]) * t * t * t);
  return V(f('x'), f('y'), f('z'));
};
export class Back extends Chapter {
  build() {
    const { S, R } = this;
    balcony(this, { open: 0, plain: true });
    S.shAt.set(0, 0.5, -2);
    S.shSize = 6.5;
    S.drift = 0.08;
    S.bloom = 0.85;
    const sit = (x, s, tint, fade) => {
      const b = this.obj(new Canary(R, { s, tint, yaw: OUT }));
      b.fade = b.fadeT = fade;
      b.root.position.set(x, LEDGE + 0.53 * s, LZ);
      return b;
    };
    this.gran = sit(-1.66, 0.92, '#f4ece4', 0.62);
    this.mum = sit(-0.56, 1.0, '#fff0dc', 0.2);
    this.dad = sit(1.66, 1.12, '#dcb486', 0.22);
    glasses(this.mum);
    const w = mat({ rim: '#ffe7c0', rimK: 0.25 });
    mesh(
      this.dad.head,
      new Geo()
        .ball(0.272, 0.168, 0.252, '#46586e', at(-0.045, 0.362, 0, 0, 0, 0.06), 0, 24, 14)
        .ball(0.175, 0.028, 0.185, '#3a4a5e', at(0.215, 0.3, 0, 0, 0, -0.16), 0, 18, 8)
        .ball(0.03, 0.02, 0.03, '#3a4a5e', at(-0.055, 0.532, 0)),
      w,
    );
    mesh(
      this.gran.head,
      new Geo()
        .ball(0.115, 0.105, 0.115, '#cfc8bf', at(-0.135, 0.385, 0))
        .ring(0.085, 0.018, 18, 6, '#b5483e', at(-0.105, 0.335, 0, 0, 0, 0.55)),
      w,
    );
    mesh(
      this.gran.tilt,
      new Geo()
        .ring(0.318, 0.074, 36, 10, '#b8493f', at(0.085, 0.125, 0, 0, 0, -0.36, 1.27, 1, 0.92))
        .ring(0.345, 0.017, 36, 6, '#f0cfa4', at(0.095, 0.165, 0, 0, 0, -0.36, 1.27, 1, 0.92)),
      w,
    );
    // dinner for four
    const g = new Geo(),
      bowl = (x, z, k = 1) => {
        g.lathe(
          soft(
            [
              [0.01, 0],
              [0.12, 0],
              [0.13, 0.03],
              [0.24, 0.15],
              [0.275, 0.25],
              [0.265, 0.262],
              [0.235, 0.2],
              [0.01, 0.16],
            ],
            3,
          ),
          30,
          '#f4f1e8',
          at(x, -0.1, z, 0, 0, 0, k),
        );
        g.ring(0.262, 0.01, 30, 5, '#3f74ad', at(x, -0.1 + 0.222 * k, z, 0, 0, 0, k));
        g.ball(0.225, 0.105, 0.225, '#fffaf0', at(x, -0.1 + 0.205 * k, z, 0, 0, 0, k), 0, 20, 8);
      };
    bowl(-1.38, -1.0);
    bowl(-0.72, -0.58);
    bowl(0.02, -0.44);
    bowl(0.62, -0.86);
    g.lathe(
      soft(
        [
          [0.01, 0],
          [0.36, 0],
          [0.43, 0.05],
          [0.45, 0.3],
          [0.44, 0.36],
        ],
        3,
      ),
      34,
      '#5d6d7c',
      at(PX, -0.1, PZ),
    ).ring(0.445, 0.022, 34, 6, '#7f909f', at(PX, 0.26, PZ));
    for (const k of [-1, 1])
      g.tube(
        [
          [PX + k * 0.44, 0.2, PZ],
          [PX + k * 0.58, 0.22, PZ],
          [PX + k * 0.58, 0.12, PZ],
          [PX + k * 0.45, 0.1, PZ],
        ],
        0.024,
        6,
        '#39434d',
      );
    mesh(R, g, mat({ spec: 0.6, gloss: 40 }));
    this.lid = node(R, PX, 0.27, PZ);
    mesh(
      this.lid,
      new Geo().lathe(
        soft(
          [
            [0.44, 0],
            [0.43, 0.035],
            [0.26, 0.095],
            [0.06, 0.12],
            [0.05, 0.17],
            [0.085, 0.2],
            [0.01, 0.215],
          ],
          3,
        ),
        34,
        '#74879a',
      ),
      mat({ spec: 0.8, gloss: 50 }),
    );
    // in my place there is a phone
    this.ph = node(R, HERE, LEDGE, -3.18);
    mesh(this.ph, new Geo().box(0.46, 0.84, 0.055, '#15191f', at(0, 0.42, 0), 0.02), mat({ spec: 1.2, gloss: 60 }));
    this.scr = mat({ glow: 1 });
    mesh(this.ph, new Geo().plane(0.4, 0.76, '#ffdfa6', at(0, 0.42, 0.031), 1), this.scr, { shadow: false });
    mesh(
      this.ph,
      new Geo()
        .ball(0.075, 0.075, 0.02, '#ff9f33', at(0, 0.47, 0.034), 1)
        .ball(0.05, 0.05, 0.02, '#ff9f33', at(0.055, 0.545, 0.034), 1),
      this.scr,
      { shadow: false },
    );
    this.ph.rotation.x = -0.16;
    this.pk = 0.55;
    this.bird = this.obj(new Canary(R, { yaw: -OUT }));
    this.bird.fade = this.bird.fadeT = 0.12;
    this.bird.fly = 1;
    this.halo = this.fx.halo(0, 0, 0, 1.3, '#ffc65a', 0.7);
    this.u = 0;
    this.vu = 0;
    this.up = true;
    this.si = 0;
    this.idle = 0;
    this.steam = 0;
    this.ring = 16;
    this.day = 0;
    this.puffs = 0.5;
    S.cut(0.2, 1.75, 5.7, 0.05, 1.42, LZ, 33);
    this.au.start(null);
  }
  // 0 just before the sun, 1 full morning
  dawn(k) {
    const { S } = this,
      m = (a, b) => col3(a).lerp(col3(b), k),
      u = S.sky.material.uniforms;
    u.top.value.copy(m('#33476f', '#f7b877'));
    u.mid.value.copy(m('#eca27a', '#ffd79c'));
    u.bot.value.copy(m('#8f6058', '#f0b07c'));
    u.glowD.value.set(0.05, lerp(-0.035, 0.115, k), -1).normalize();
    u.glowC.value.copy(col3('#ffb465', 0.25 + 1.35 * k));
    u.sharp.value = 1.3;
    const c = m('#ff8a4e', '#ffd090'),
      a = m('#6d7396', '#c9ad99'),
      g = m('#4d4040', '#9a6a48'),
      f = m('#b98078', '#ffd4a0');
    S.sun([0.1, lerp(0.2, 0.42, k), -0.8], [c.x, c.y, c.z], lerp(0.55, 2.7, k), 0.9);
    S.amb([a.x, a.y, a.z], [g.x, g.y, g.z], lerp(0.8, 1.0, k));
    S.fog([f.x, f.y, f.z], 12, lerp(52, 62, k), 0.92);
    S.light(0, 1.2, 3.4, 4.6, 15, '#ffdcb0', lerp(0.85, 0.95, k));
    S.light(3, 0, 0.9, -0.6, 3.6, '#ffb878', 0.42);
  }
  onNote(i) {
    if (!this.canSing) return;
    this.idle = 0;
    this.count = (this.count ?? 0) + 1;
    const b = this.bird,
      p = b.root.position,
      k = ss(-40, -5, p.z);
    b.sing(i);
    b.flap(1.1);
    this.au.note('bird', i, { v: lerp(0.42, 0.85, k), pan: clamp(p.x / 14, -1, 1) });
    this.au.play('flap', { v: 0.25 + 0.4 * k });
    this.fx.pulse(p.clone(), ['#ff842a', '#ff982c', '#ffac38', '#ffbe58', '#ffd084'][i], 1.5, 15, 13, 0.6);
    this.puff(p, i, 6);
    this.vu = Math.min(0.17, this.vu + 0.11);
    if (this.count === 1)
      this.go(
        this.ui.talk(() => this.mum.root.localToWorld(V(0, 1.0, 0)), 'y4', 'mum', {
          on: () => this.mum.sing(1, 0.12),
          noskip: true,
        }),
      );
    for (const q of [this.mum, this.dad, this.gran]) if (Math.random() < 0.3 + 0.7 * this.u) q.hop(0.03 + 0.09 * this.u);
  }
  tick(dt, t) {
    const { S, bird: b, inp: I } = this;
    this.cloth.forEach((n, i) => {
      n.rotation.z = Math.sin(t * 0.9 + i * 1.7) * 0.035;
      n.rotation.x = Math.sin(t * 0.7 + i) * 0.05;
    });
    this.dawn(this.day);
    if (this.canSing && I.acted()) {
      const s = this.G.save.song || this.G.content.songs.default;
      this.onNote(s[this.si++ % s.length] - 1);
    }
    if (this.up) {
      this.vu *= Math.exp(-1.35 * dt);
      this.u = Math.min(1, this.u + (this.vu + (this.canSing ? 0.006 : 0)) * dt);
      const p = way(this.u),
        d = way(this.u + 0.01).sub(p);
      p.y += Math.sin(t * 2.1) * 0.12 * (1 - this.u);
      b.root.position.copy(p);
      if (d.lengthSq() > 1e-7) b.yawT = Math.atan2(-d.z, d.x);
      b.flapA = Math.max(b.flapA, 0.45);
      b.pitch = clamp(d.y / Math.max(0.001, d.length()), -0.5, 0.5) * 0.5;
    }
    const p = b.root.position,
      far = ss(-6, -30, p.z);
    this.halo.p.set(p.x, p.y + 0.1, p.z + 0.2);
    this.halo.s = lerp(0.95, 2.0, far);
    this.halo.k = lerp(0.07, 0.9, far);
    S.light(2, p.x, p.y + 0.4, p.z + 0.9, 5, '#ffb95a', 0.5 + 0.12 * (this.warm ?? 0));
    this.scr.uniforms.uTint.value.setScalar(this.pk);
    S.light(1, HERE, 0.55, -2.5, 3.2, '#ffd08a', this.pk * 0.55);
    this.pk = Math.max(this.dark ? 0 : 0.55, this.pk - dt * 1.6);
    this.steam -= dt;
    if (this.steam < 0) {
      this.steam = 0.16;
      const q = [
        [PX, 0.42, PZ],
        [-1.38, 0.16, -1.0],
        [-0.72, 0.16, -0.58],
        [0.02, 0.16, -0.44],
        [0.62, 0.16, -0.86],
      ][Math.floor(Math.random() * 5)];
      this.fx.spark(
        q[0] + (Math.random() - 0.5) * 0.2,
        q[1],
        q[2],
        (Math.random() - 0.5) * 0.06,
        0.3 + Math.random() * 0.16,
        0,
        0.2,
        '#ffeeda',
        0.11 * (0.6 + this.puffs),
        2.6,
        { sway: 0.1, drag: 0.25, grow: 1.7, shape: 3 + Math.random() * 0.98 },
      );
    }
  }
  // a sentence stands there; it comes from off below. The letters shake, as if they wanted to fall. They stay
  *stand(s, x, y, w, off) {
    const { ui, G } = this,
      q = ui.letters(s, x, y, w),
      top = parseFloat(q.cloud.style.top);
    let t = 0;
    G.heard('b', s);
    while (t < 0.5) {
      t += G.dt;
      const d = off * (1 - ss(0, 0.45, t));
      q.cloud.style.top = `${top + d}px`;
      q.L.forEach(l => (l.e.style.transform = `translate(${l.x}px,${l.y + d}px)`));
      yield null;
    }
    t = 0;
    while (t < 1.25) {
      t += G.dt;
      const k = Math.sin(Math.min(1, t / 1.25) * Math.PI) * 1.9 * ui.u;
      q.L.forEach((l, i) => {
        l.e.style.transform = `translate(${l.x + (Math.random() - 0.5) * k}px,${l.y + Math.max(0, Math.sin(t * 9 + i * 1.9)) * k * 1.6}px) rotate(${(Math.random() - 0.5) * 0.05 * k}rad)`;
      });
      if (Math.random() < G.dt * 9) this.au.play('tick', { v: 0.22, rate: 0.7 + Math.random() * 0.5 });
      yield null;
    }
    q.L.forEach(l => {
      l.e.style.transform = `translate(${l.x}px,${l.y}px)`;
      l.e.classList.add('lit');
    });
    this.au.play('yes', { v: 0.55 });
    const me = this;
    return function* () {
      let a = 1;
      q.cloud.classList.remove('on');
      while (a > 0) {
        a -= G.dt / 1.1;
        q.L.forEach(l => {
          l.e.style.opacity = Math.max(0, a);
          l.e.style.transform = `translate(${l.x}px,${l.y - (1 - a) * 26 * ui.u}px)`;
        });
        yield null;
      }
      q.L.forEach(l => l.e.remove());
      q.cloud.remove();
    };
  }
  *run() {
    const { ui, G, S, au, bird, mum, dad, gran } = this,
      T = k => ui.T(k),
      song = G.save.song || G.content.songs.default,
      head =
        (b, y = 0.98) =>
        () =>
          b.root.localToWorld(V(0, y, 0)),
      who = { mum: [mum, 1], dad: [dad, 0.82], gran: [gran, 1.2] },
      says = (w, k, o) => ui.talk(head(who[w][0]), k, 'mum', { rate: who[w][1], on: () => who[w][0].sing(2, 0.12), ...o });
    // what I sang is still in the phone
    yield 0.8;
    for (const n of song.slice(0, 5)) {
      au.note('bird', n - 1, { v: 0.26, pan: 0.1 });
      this.pk = 1.25;
      this.fx.pulse(this.ph.localToWorld(V(0, 0.5, 0.1)), '#ffd08a', 0.5, 4, 5, 0.3);
      mum.nod = 0.12;
      yield 0.44;
    }
    au.note('mum', song[Math.min(4, song.length - 1)] - 1, { v: 0.55, pan: -0.15 });
    mum.sing(2, 0.4);
    yield 0.9;
    yield* ui.say('y1');
    yield* ui.say('y2');
    au.start(G.content.music.back);
    au.all(0.45);
    ui.hint('y3', { beat: 1 });
    this.canSing = true;
    G.free = true;
    let hum = 0;
    while (this.u < 0.985) {
      this.idle += G.dt;
      if (this.idle > 5) {
        this.idle = 2.2;
        const n = song[hum++ % song.length] - 1;
        au.note('mum', n, { v: 0.6, pan: -0.1 });
        mum.sing(n, 0.5);
        this.fx.pulse(mum.mouth(), '#ff9f6a', 0.9, 12, 9, 0.5);
      }
      if (this.count > 2) ui.hint(null);
      au.all(0.45 + 0.55 * this.u);
      yield null;
    }
    // the place was mine
    ui.hint(null);
    this.canSing = false;
    G.free = false;
    this.up = false;
    const p0 = bird.root.position.clone();
    this.ease(0.28, k => bird.root.position.lerpVectors(p0, V(HERE, LEDGE + 0.53, LZ), k));
    bird.fly = 0;
    bird.pitch = 0;
    bird.yawT = -OUT;
    yield 0.22;
    bird.hop(0.12);
    S.shake = 0.3;
    au.play('hop', { v: 0.9 });
    this.dark = true;
    this.ease(
      0.4,
      k => {
        this.ph.rotation.x = lerp(-0.16, 1.48, k);
        this.ph.position.z = lerp(-3.18, -2.98, k);
        this.ph.position.y = LEDGE + 0.03 * k;
      },
      k => k * k,
    );
    yield 0.38;
    au.play('clink', { v: 0.5, rate: 0.8 });
    bird.fadeT = 0;
    this.fx.burst(V(HERE, 0.4, LZ + 0.3), 14, '#ffd98a', 1, 1.3);
    S.to(0.2, 1.05, 2.5, 0.05, 0.74, LZ, 31, 1.3);
    mum.yawT = -0.4;
    dad.yawT = Math.PI + 0.42;
    gran.yawT = -0.34;
    for (const [i, q] of [mum, dad, gran].entries()) {
      q.hop(0.1 + i * 0.02);
      yield 0.1;
    }
    bird.yawT = Math.PI + 0.55;
    yield 0.9;
    yield* says('mum', 'm2');
    yield* ui.choose([T('y5')], () => [50, 76]);
    bird.sing(2, 0.25);
    yield* ui.talk(head(bird, 1.02), 'y5', 'b', { hold: 0.6 });
    gran.lookAt(0.1, 0);
    yield* says('gran', 'y6');
    bird.yawT = -0.5;
    this.puffs = 2.4;
    au.play('clink', { v: 0.45, rate: 0.62 });
    this.ease(0.3, k => {
      this.lid.position.y = 0.27 + Math.sin(k * Math.PI) * 0.09;
      this.lid.rotation.z = Math.sin(k * Math.PI) * 0.1;
    });
    yield* says('dad', 'y7');
    this.puffs = 1;
    yield 0.5;
    // the question nobody asked on the phone
    au.all(0.35);
    yield* says('dad', 'y8');
    mum.lookAt(-0.2, 0);
    bird.lookAt(0, -0.35);
    yield 0.6;
    const W = G.content.ways,
      n = yield* ui.choose(
        W.map(q => ui.L(q.t)),
        i => [50, 63 + i * 9.5],
      ),
      q = ui.last;
    bird.lookAt(0, 0.1);
    bird.sing(3, 0.3);
    const y0 = Math.min(q.y, S.h * 0.63 - 24 * ui.u),
      go = yield* this.stand(ui.L(W[n].t), q.x - 40 * ui.u, y0 - 6 * ui.u, q.w + 80 * ui.u, q.y - y0);
    yield 0.5;
    yield* ui.say('y9');
    this.go(go());
    const by = W[n].by in who ? W[n].by : 'mum';
    bird.yawT = by === 'dad' ? -0.5 : Math.PI + 0.55;
    mum.lookAt(0, 0);
    yield 0.2;
    yield* says(by, ui.L(W[n].r), { raw: true });
    yield 0.4;
    // lean in
    yield* this.press('y10');
    au.all(1);
    au.layer('mum', 0.2);
    au.layer('dad', 0.14);
    au.layer('all', 0.08);
    for (const b of [mum, dad, gran, bird]) {
      b.yawT = OUT;
      b.lookAt(0, 0);
    }
    const x = [mum, dad, gran].map(b => b.root.position.x),
      to = [HERE - 0.84, HERE + 0.9, HERE - 1.7];
    this.ease(1.3, k => [mum, dad, gran].forEach((b, i) => (b.root.position.x = lerp(x[i], to[i], k))));
    yield 0.55;
    mum.alT = 1;
    dad.arT = 1;
    gran.alT = 0.9;
    this.ease(1.6, k => {
      mum.roll = 0.17 * k;
      dad.roll = -0.17 * k;
      gran.roll = 0.15 * k;
      bird.roll = -0.05 * k;
      this.warm = k;
    });
    S.to(0.42, 1.3, 2.7, 0.42, 0.98, LZ, 31, 0.9);
    mum.yawT = OUT - 0.1;
    dad.yawT = OUT + 0.1;
    yield 0.5;
    au.play('yes', { v: 0.4 });
    this.fx.pulse(V(HERE, 0.6, LZ + 0.5), '#ffc27a', 1.5, 20, 7, 0.7);
    this.ease(9, k => (this.day = k));
    const me = this;
    this.go(
      (function* () {
        yield 0.8;
        for (const [w, b, pan] of [
          ['mum', mum, -0.2],
          ['reed', dad, 0.25],
          ['bird', bird, 0],
        ])
          for (const n of G.content.songs.home) {
            b.sing(n - 1, 0.3);
            au.note(w, n - 1, { v: w === 'reed' ? 0.34 : 0.5, pan });
            me.fx.pulse(b.mouth(), '#ffb868', 0.7, 9, 7, 0.4);
            yield 0.46;
          }
      })(),
    );
    yield 4.2;
    yield* ui.say('y11');
    S.to(0.35, 2.05, 6.9, 0.3, 2.02, LZ, 34, 0.3);
    yield 1.6;
    // his words
    this.over = true;
    const L = p => ui.L(p);
    const parts = s =>
      s
        .split(/(?<=[，。,.])\s*/)
        .filter(Boolean)
        .map(q => `<span>${q}</span>`)
        .join(G.lang ? ' ' : '');
    yield* this.big(`<p>${parts(T('y12'))}</p><p>${parts(T('y13'))}</p>`, 8.5, 'home');
    yield* this.big(`<h1 class="${G.lang ? 'en' : ''}">${T('title')}</h1>`, 4.2, 'home');
    const P = ui.add(
      'panel',
      `<h3>${T('e13')}</h3>` + G.content.leave.map((l, i) => `<button class="opt" data-i="${i}">${L(l)}</button>`).join(''),
    );
    let pick = -1;
    ui.choosing = G.content.leave.length;
    this.busy = '';
    P.addEventListener('click', e => {
      const b = e.target.closest('button');
      if (b) pick = +b.dataset.i;
    });
    while (pick < 0) {
      for (const n of this.inp.notes) pick = n;
      yield null;
    }
    ui.choosing = 0;
    G.finish(this.n);
    au.play('spark');
    G.save.left = pick;
    G.save.runs = (G.save.runs || 0) + 1;
    G.store();
    P.remove();
    yield* this.big(
      `<p style="color:#ffd48a">${L(G.content.leave[pick])}</p><p style="opacity:.75;font-size:calc(var(--u)*23)">${T('e14')}</p>`,
      3.0,
    );
    const E = ui.add(
      'panel',
      `<h3 style="font-size:calc(var(--u)*84);line-height:1.1">${T('title')}</h3><p style="font-size:calc(var(--u)*21)">${T('e17')}</p><div class="mel">${song.map(n => `<i style="height:${18 + n * 16}%"></i>`).join('')}</div><p>${ui.T('e15', { n: (G.save.sung ?? 467) + 3 })}</p><p style="opacity:.7">${G.content.credit}</p><button class="big" data-a="1">${T('e16')}</button><button class="lnk" data-a="2">${T('home')}</button>`,
    );
    E.style.background = 'radial-gradient(#0c0906b0,#0c090640)';
    let a = 0;
    E.addEventListener('click', e => {
      const b = e.target.closest('button');
      if (b) a = +b.dataset.a;
    });
    while (!a) yield null;
    if (a === 1) G.goto(1);
    else G.home();
  }
}
