// 8. The mine. There is light only where somebody has already been, and where somebody sings.
import { V, Geo, at, mat, mesh, node, rad, ss, lerp, clamp, damp, Rng, noise2, rgb, TAU, col3 } from './engine.js';
import { Chapter } from './chapter.js';
import { Canary, Cage, Parrot, PV, NOTE, MINT, PERCH } from './actors.js';
import { Cave } from './cave.js';
import * as P from './props.js';
const PATH = [
  [-2, 0],
  [12, 0.3],
  [22, -0.4],
  [24.5, -7],
  [27, -14],
  [36, -20],
  [46, -19],
  [54, -23],
  [66, -27],
  [79, -28],
  [88, -36],
  [98, -40],
  [108, -37],
  [116, -33],
  [128, -33],
  [141, -32],
  [154, -31],
  [178, -31],
];
// the middle of the tunnels as one long line: where on it is a place, and what is at a distance s
const LEN = PATH.reduce((a, p, i) => {
  a.push(i ? a[i - 1] + Math.hypot(p[0] - PATH[i - 1][0], p[1] - PATH[i - 1][1]) : 0);
  return a;
}, []);
const onPath = (x, y) => {
  let best = 1e9,
    s = 0;
  for (let i = 1; i < PATH.length; i++) {
    const a = PATH[i - 1],
      b = PATH[i],
      bx = b[0] - a[0],
      by = b[1] - a[1],
      k = clamp(((x - a[0]) * bx + (y - a[1]) * by) / (bx * bx + by * by)),
      d = Math.hypot(x - a[0] - bx * k, y - a[1] - by * k);
    if (d < best) {
      best = d;
      s = lerp(LEN[i - 1], LEN[i], k);
    }
  }
  return s;
};
const along = s => {
  let i = 1;
  while (i < PATH.length - 1 && LEN[i] < s) i++;
  const k = clamp((s - LEN[i - 1]) / (LEN[i] - LEN[i - 1])),
    a = PATH[i - 1],
    b = PATH[i];
  return [lerp(a[0], b[0], k), lerp(a[1], b[1], k)];
};
const REACH = 8.5; // how close a sleeping bird has to be to hear you
// a bird that has stopped singing, or one that sings again
export class Sleeper {
  constructor(ch, x, y, tint, o = {}) {
    this.ch = ch;
    this.b = new Canary(o.parent ?? ch.R, {
      s: o.s ?? 0.84,
      yaw: o.yaw ?? (o.left ? Math.PI + 0.5 : -0.5),
      tint: '#6d6a68',
      rim: '#ffffff',
    });
    this.b.fade = this.b.fadeT = 1;
    this.b.sleep = 1;
    this.b.root.position.set(x, y + 0.44, 0);
    this.x = x;
    this.y = y + 0.5;
    this.tint = tint;
    this.on = false;
    this.k = 0;
    this.hit = 0;
    this.h = ch.fx.halo(x, y + 0.55, 0.3, 1.5, tint, 1);
    this.h.k = 0;
    this.o = o;
    this.hum = 1 + Math.random() * 3;
    this.ready = 0;
    const T = (h, c, y) => {
      const q = ch.ui.tag(h, () => this.b.root.localToWorld(V(0.05, y, 0)), c, { a: 0 });
      q.el.style.color = tint;
      return q;
    };
    this.note = T('♪', 'awake', 1.25);
    this.dots = o.count ? T('<i></i><i></i><i></i>', 'dots', 1.3) : null;
  }
  p() {
    return this.b.root.position;
  }
  head() {
    return this.b.root.localToWorld(V(0.1, 1.0, 0));
  }
  // three small circles say what a sleeping bird is waiting for: pale is too far away, bright can hear you, full is a note that arrived
  count(n) {
    if (this.dots) [...this.dots.el.children].forEach((e, i) => e.classList.toggle('on', i < n));
  }
  look(d, dt, busy) {
    if (this.dots) this.dots.a = damp(this.dots.a, this.on ? 0 : d < REACH ? 1 : d < 15 ? 0.38 : 0, 8, dt);
    this.note.a = damp(this.note.a, this.on && d < 17 && !busy ? 0.85 : 0, 3, dt);
    if (!this.on && d < REACH && (this.ready -= dt) <= 0) {
      this.ready = 1.5;
      this.ch.fx.pulse(this.p().clone(), this.tint, 0.55, 2.6, 2.8, 0.3);
    }
  }
  wake() {
    if (this.on) return;
    this.on = true;
    this.b.hop(0.2);
    this.ch.fx.burst(this.b.mouth(), 22, this.tint, 1.3, 2);
    this.ch.au.play('spark', { v: 0.7 });
    this.ch.cave?.remember(this.x, this.y, 0, 8, 0.9);
  }
  update(dt, t) {
    this.b.update(dt, t);
    this.k = damp(this.k, this.on ? 1 : 0, 2, dt);
    this.b.sleep = 1 - this.k;
    const a = rgb('#6d6a68'),
      c = rgb(this.tint, 1.15);
    this.b.m.uniforms.uTint.value.set(lerp(a[0], c[0], this.k), lerp(a[1], c[1], this.k), lerp(a[2], c[2], this.k));
    this.h.k = this.k * 0.2 + (this.glim ?? 0) * 0.5;
    this.glim = damp(this.glim ?? 0, 0, 4, dt);
  }
}
export function relics(g) {
  // abacus, typewriter, film camera, cassette, brick phone
  const W = '#6b4326',
    K = '#23262b';
  g[0]
    .box(1.9, 0.1, 0.16, W, at(0, 0.06, 0), 0.03)
    .box(1.9, 0.1, 0.16, W, at(0, 1.1, 0), 0.03)
    .box(0.1, 1.1, 0.16, W, at(-0.9, 0.58, 0), 0.03)
    .box(0.1, 1.1, 0.16, W, at(0.9, 0.58, 0), 0.03)
    .box(1.8, 0.06, 0.12, W, at(0, 0.78, 0), 0.02);
  for (let i = 0; i < 8; i++) {
    const x = -0.72 + i * 0.205;
    g[0].cyl(0.012, 0.012, 1.0, 5, '#b98f5a', at(x, 0.08, 0));
    for (let k = 0; k < 5; k++)
      g[0].ball(0.085, 0.052, 0.085, '#8f3f24', at(x, 0.17 + k * 0.108 + ((i * 3 + k) % 4 === 0 ? 0.05 : 0), 0), 0, 9, 6);
    g[0].ball(0.085, 0.052, 0.085, '#8f3f24', at(x, 0.92 + (i % 3) * 0.04, 0), 0, 9, 6);
  }
  g[1]
    .box(1.7, 0.34, 1.2, K, at(0, 0.18, 0), 0.08)
    .box(1.5, 0.42, 0.5, '#30353c', at(0, 0.52, -0.32), 0.1)
    .cyl(0.13, 0.13, 1.75, 14, '#15171a', at(-0.875, 0.82, -0.36, 0, 0, -Math.PI / 2))
    .box(1.0, 0.72, 0.02, '#efe8d6', at(0, 1.16, -0.42, -0.15), 0.005);
  for (let r = 0; r < 3; r++)
    for (let i = 0; i < 9; i++)
      g[1].cyl(0.055, 0.055, 0.05, 8, '#d9cdb0', at(-0.62 + i * 0.155 + r * 0.04, 0.36 + (2 - r) * 0.035, 0.48 - (2 - r) * 0.17));
  g[2]
    .box(1.4, 0.85, 0.5, K, at(0, 0.44, 0), 0.07)
    .box(1.42, 0.24, 0.52, '#b9b2a4', at(0, 0.8, 0), 0.05)
    .cyl(0.3, 0.28, 0.38, 24, '#15171a', at(0.05, 0.42, 0.24, Math.PI / 2))
    .cyl(0.2, 0.2, 0.05, 20, '#5a6f86', at(0.05, 0.42, 0.62, Math.PI / 2))
    .box(0.34, 0.18, 0.3, '#b9b2a4', at(0.05, 0.98, 0), 0.04)
    .cyl(0.07, 0.07, 0.08, 10, '#d9d2c2', at(-0.48, 0.92, 0));
  g[3]
    .box(1.5, 0.95, 0.2, '#d8b45a', at(0, 0.48, 0), 0.05)
    .box(1.16, 0.42, 0.22, '#f2ead6', at(0, 0.58, 0), 0.02)
    .box(0.62, 0.22, 0.23, K, at(0, 0.55, 0), 0.03);
  for (const s of [-1, 1]) g[3].ring(0.085, 0.028, 14, 6, '#ffffff', at(s * 0.27, 0.55, 0.115, Math.PI / 2, 0, 0));
  g[3].box(0.9, 0.13, 0.24, '#b78f3a', at(0, 0.1, 0), 0.02);
  g[4]
    .box(0.55, 1.45, 0.42, K, at(0, 0.73, 0), 0.08)
    .box(0.36, 0.22, 0.03, '#8fb06a', at(0, 1.1, 0.21), 0.01)
    .cyl(0.045, 0.03, 0.75, 8, '#15171a', at(0.17, 1.42, 0));
  for (let r = 0; r < 4; r++)
    for (let i = 0; i < 3; i++) g[4].box(0.09, 0.07, 0.03, '#d9cdb0', at(-0.12 + i * 0.12, 0.78 - r * 0.13, 0.215), 0.01);
  return g;
}
export class Mine extends Chapter {
  build() {
    const { S, R } = this;
    S.skyc('#020203', '#030303', '#020202');
    S.amb('#0d0b0c', '#070606', 1);
    S.fog('#020202', 24, 60, 1);
    S.bloom = 1.05;
    S.vig = 0.55;
    S.drift = 0;
    S.expo = 1.05;
    this.cave = new Cave(
      [
        [-4, 0.2, 34, 0.2, 4.3, 4.1],
        [23.5, -2, 27, -14, 2.7, 2.9],
        [27, -14, 36, -20, 2.9, 3.3],
        [36, -20, 46, -19, 3.4, 3.5],
        [46, -19, 56, -24, 3.2, 3.6],
        [56, -24, 79, -28, 4, 3.6],
        [79, -28, 88, -36, 3.3, 3.2],
        [88, -36, 98, -40, 3.2, 3.7],
        [98, -40, 109, -37, 3.6, 3.4],
        [109, -37, 118, -33, 3.4, 4.4],
        [138, -33, 156, -31, 4.0, 4.6],
        [156, -31, 190, -30, 6, 17],
      ],
      [
        [67.5, -27, 12.5, 7.4],
        [127, -33.5, 16, 9.4],
      ],
      [-18, -58, 176, 14],
    );
    this.cave.build(R, 0.5, false, true);
    this.obj(this.cave);
    this.bird = this.obj(new Canary(R, { s: 0.84, yaw: -0.4 }));
    this.bird.fade = this.bird.fadeT = 0.72;
    this.p = V(1, -2.2, 0);
    this.v = V(0, 0, 0);
    this.halo = this.fx.halo(0, 0, 0, 2.0, '#ffb648', 0.16);
    this.on = false;
    this.si = 0;
    this.cool = 0;
    this.quietT = 0;
    this.gasK = 0;
    this.lampK = 0;
    this.ring = this.G.num.ringReach;
    // the lit part: rails, carts, signs, the door
    const fy = (this.fy = this.cave.floor(12, 0) + 0.18);
    const c = (this.gc = this.obj(new Cage(R)));
    c.takeApart();
    c.more.forEach(n => (n.visible = true));
    c.strings.forEach(s => (s.n.visible = true));
    c.dome.visible = true;
    c.open(1);
    c.piv.scale.setScalar(0.84);
    c.piv.position.set(1, this.cave.floor(1, 0) + 3.62 * 0.84 + 0.1, -0.2);
    this.p.y = c.piv.position.y - 3.62 * 0.84 + (PERCH + 0.53) * 0.84;
    const g = new Geo();
    for (const z of [-1.35, 0.35]) g.box(33, 0.12, 0.12, '#8fa3aa', at(19, fy + 0.08, z), 0.03);
    for (let x = 3; x < 35; x += 1.3) g.box(0.28, 0.1, 2.5, '#3a3230', at(x, fy, -0.5), 0.03);
    g.box(1.2, 8.8, 5, '#48555c', at(33.6, 0.3, -0.8), 0.12);
    for (let i = 0; i < 5; i++) g.ring(0.26, 0.05, 24, 6, '#8fa3aa', at(32.96, 2.0 - i * 0.0, -2.2 + i * 0.75, 0, 0, Math.PI / 2));
    for (let k = 0; k < 4; k++) g.box(0.1, 0.3, 5, '#5f6f77', at(32.95, -2.6 + k * 0.42, -0.8), 0.02);
    const sb = new Geo();
    for (const [x, y, w] of [
      [8, 3.0, 5.6],
      [21.0, -2.35, 4.4],
      [29.9, 2.2, 5.6],
    ]) {
      sb.box(w, 0.95, 0.12, '#142024', at(x, y, -1.6), 0.04);
      if (y > 0)
        for (const s of [-1, 1])
          g.tube(
            [
              [x + s * 2.2, y + 0.4, -1.6],
              [x + s * 2.2, 5.2, -1.6],
            ],
            0.03,
            5,
            '#5f6f77',
          );
    }
    mesh(R, g, mat({ spec: 0.5, gloss: 26 }), { shadow: false });
    mesh(R, sb, mat({}), { shadow: false });
    this.lamps = [];
    for (let x = 6; x < 34; x += 6.5) {
      mesh(R, new Geo().box(1.7, 0.12, 0.4, '#e9fffa', at(x, 3.55, -1.4), 0.03, 3), mat({ tint: MINT }), { shadow: false });
      this.lamps.push({ x, y: 3.2, z: -0.6, r: 10, c: '#c9fff2', k: 5.0 });
    }
    this.carts = [];
    for (let i = 0; i < 4; i++) {
      const n = node(R, 5 + i * 7.5, fy + 0.55, -0.5),
        q = new Geo().box(1.8, 0.85, 1.3, '#59666d', at(0, 0.1, 0), 0.1);
      for (const [a, b] of [
        [-0.55, -0.75],
        [0.55, -0.75],
        [-0.55, 0.75],
        [0.55, 0.75],
      ])
        q.cyl(0.22, 0.22, 0.1, 14, '#2a3136', at(a, -0.38, b, Math.PI / 2));
      for (let k = 0; k < 7; k++)
        q.ball(
          0.28,
          0.22,
          0.28,
          k % 3 ? '#23211f' : '#caa04a',
          at(-0.6 + k * 0.2, 0.55 + (k % 2) * 0.1, ((k % 3) - 1) * 0.3),
          0,
          8,
          6,
        );
      mesh(n, q, mat({ spec: 0.4 }), { shadow: false });
      const pr = this.obj(new Parrot(n, 5, { s: 1.4 }));
      pr.root.position.set(0, 1.25, 0);
      this.carts.push({ n, pr, v: 2.4 });
    }
    this.tag1 = this.ui.tag(this.ui.T('w1'), V(8, 3.0, -1.5), 'sign');
    this.tag3 = this.ui.tag(this.ui.T('w3'), V(29.9, 2.2, -1.5), 'sign');
    this.tag4 = this.ui.tag(this.ui.T('w4') + ' ↓', V(21.0, -2.35, -1.5), 'sign');
    // sleepers
    const L = (x, y, t, o) => {
      this.cave.ledge(R, x, y);
      return this.obj(new Sleeper(this, x, y, t, o));
    };
    const fr = this.G.save.friend;
    this.first = L(47.5, -20.4, fr ? '#c9f08a' : '#f2c6a0', { left: true });
    this.gasB = L(99, -41.6, '#d8a0ff', { left: true, count: 1 });
    this.choir = [
      [115.5, -34.6, '#8fd8ff'],
      [119.2, -39.0, '#ffb0c0'],
      [122.4, -29.6, '#fff0a0'],
      [127.5, -40.4, '#a0ffd0'],
      [130.8, -29.2, '#ffc08a'],
      [134.6, -38.2, '#c0b4ff'],
      [138.4, -30.4, '#ff9a8a'],
    ].map(([x, y, t], i) => L(x, y, t, { left: i % 2 === 1 || i > 4, count: 1 }));
    this.choir.forEach((b, i) => (b.i = i));
    this.woke = 0;
    // everything that was once the newest thing
    const rg = relics([0, 1, 2, 3, 4].map(() => new Geo())),
      rm = mat({ spec: 0.4, gloss: 20 });
    this.rel = [
      [60, 0, 0.1],
      [63.4, 1, -0.12],
      [66.8, 2, 0.16],
      [74.4, 3, -0.2],
      [77.2, 4, 0.35],
    ].map(([x, k, a], i) => {
      const y = this.cave.floor(x, -26),
        n = node(R, x, y - 0.05, -0.7);
      n.rotation.set(0, a * 1.5, a);
      mesh(n, rg[k], rm, { shadow: false });
      const o = {
        x,
        y: y + 0.7,
        a: 0,
        seen: false,
        tag: this.ui.tag(this.ui.L(this.G.content.relics[k]), V(x, y + (k === 4 ? 3.15 : 2.35), -0.5), 'lt', { a: 0 }),
        h: this.fx.halo(x, y + 0.6, 0.6, 1.25, '#ffb95a', 0.42),
      };
      o.h.k = 0;
      return o;
    });
    [
      [69.0, 1, 1.9],
      [72.7, 2, -1.7],
      [75.9, 3, 0.4],
      [62.0, 2, 2.3],
    ].forEach(([x, k, a]) => {
      const n = node(R, x, this.cave.floor(x, -26) + 0.35, -1.7);
      n.rotation.set(0.3, a, a);
      mesh(n, PV[k](), rm, { shadow: false });
    });
    this.p1x = 70.6;
    const py = this.cave.floor(70.6, -26);
    this.par = this.obj(new Parrot(R, 1, { s: 0.95 }));
    this.par.root.position.set(70.6, py + 0.5, -0.2);
    this.par.tiltT = 0.42;
    this.par.tl = 0.42;
    this.par.yaw = this.par.yawT = -2.2;
    this.par.pow = this.par.powT = 0;
    this.parP = this.par.root.position;
    this.p1 = 0;
    this.p1tag = this.ui.tag(this.ui.L(this.G.content.relics[5]), V(70.6, py + 3.0, 0), 'lt', { a: 0 });
    this.line = mesh(
      R,
      new Geo().tube(
        [
          [0, 0, 0],
          [0, -1, 0],
        ],
        0.012,
        4,
        '#caa04a',
      ),
      mat({}),
      { shadow: false },
    );
    this.line.visible = false;
    for (let i = 0; i < 34; i++) {
      const x = lerp(83, 112, i / 33),
        k = PATH.findIndex(q => q[0] > x),
        a = PATH[k - 1],
        b = PATH[k],
        f = (x - a[0]) / (b[0] - a[0]);
      this.fx.halo(
        x + Math.random() * 2,
        lerp(a[1], b[1], f) + (Math.random() - 0.5) * 6,
        -1 + Math.random() * 2,
        2.6 + Math.random() * 1.6,
        '#7a5a9a',
        0.035,
      );
    }
    if (this.G.save.left != null && this.G.save.runs > 0) {
      const x = 109,
        y = -38.6;
      this.fx.halo(x, y, 0, 1.1, '#ffd27a', 0.35);
      this.left = { x, y, done: false };
    }
    this.edge = this.obj(new Parrot(R, 5, { s: 2.2 }));
    this.edge.root.position.set(155.0, -30.2, 0);
    S.cut(this.p.x + 2, this.p.y + 1.1, 15, this.p.x + 1.4, this.p.y + 0.6, 0, 42);
    this.au.start(this.G.content.music.mine);
    this.motes = 0;
    this.queue = [];
    this.speaking = false;
    this.pls = [];
    this.sungN = 0;
    this.gid = 0;
    this.lost = 0;
    this.best = 1e9;
    this.callT = 0;
    this.leadT = 0;
    this.blinkT = 2;
    this.lead = this.fx.halo(0, 0, 0, 0.7, '#ffe0a0', 1.7);
    this.lead.k = 0;
  }
  lightK() {
    return clamp(ss(36, 30, this.p.x) * ss(-7.5, -3.5, this.p.y));
  }
  // singing: a note runs out as light. In bad air almost nothing comes; then the old machine sings it for you
  sing(i, v = 1) {
    const b = this.bird,
      p = b.mouth(),
      g = this.gasK,
      lit = this.lightK();
    b.sing(i);
    this.ui.twang(i);
    this.quietT = 0;
    this.sungN++;
    if (g > 0.5) {
      this.au.play('cough', { v: 0.7 });
      this.fx.pulse(p, NOTE[i], 0.5, 2.2, 5, 0.2);
      if (this.p1 >= 2) {
        const s = this;
        this.go(
          (function* () {
            yield 0.26;
            const q = s.parP;
            s.par.sing(i);
            s.au.note('toy', i, { v: 1 });
            s.wave(V(q.x, q.y, 0), MINT, 1.5, s.ring);
            s.near(q, i, 1);
          })(),
        );
      }
      return;
    }
    this.au.note('bird', i, { v: 0.85 * v });
    this.puff(p, i, 4);
    this.wave(p, NOTE[i], lerp(1.75, 0.4, lit), this.ring * lerp(1, 0.5, lit));
    if (this.p1 >= 2) {
      const s = this;
      this.go(
        (function* () {
          yield 0.34;
          s.par.sing(i);
          s.au.note('toy', i, { v: 0.35 });
          s.wave(V(s.parP.x, s.parP.y, 0), MINT, 0.55, 10);
        })(),
      );
    }
    this.near(p, i, 1);
  }
  wave(p, c, k, max) {
    this.fx.pulse(p, c, k, max, 13, 0.42);
    this.pls.push({ x: p.x, y: p.y, r: 0, q: 0, max, k: Math.min(0.95, k * 0.55) });
  }
  // sleepers in reach of a note
  near(p, i, k) {
    let got = 0,
      far = 0;
    for (const b of [...this.choir, this.gasB]) {
      if (b.on || b.hit < 0) continue;
      const d = Math.hypot(b.x - p.x, b.y - p.y);
      if (d < REACH) {
        got = 1;
        b.hit += k;
        b.glim = 1;
        b.b.hop(0.05);
        b.count(b.hit);
        this.au.note('kal', [0, 2, 4][Math.min(2, b.hit - 1)], { v: 0.5, o: 1, at: d / 13 });
        if (b.hit >= 3) this.wakeUp(b, d / 13);
      } else if (d < 15) {
        far = 1;
        b.glim = Math.max(b.glim ?? 0, 0.35);
      }
    }
    if (got && this.ui.hintK === 'w30') this.ui.hint(null);
    if (far && !got && (this.farN ?? 0) < 2 && !this.ui.hintK && !this.speaking && !this.ui.talks.length) {
      this.farN = (this.farN ?? 0) + 1;
      const u = this.ui;
      u.hint('w30');
      this.go(
        (function* () {
          yield 2.6;
          if (u.hintK === 'w30') u.hint(null);
        })(),
      );
    }
  }
  wakeUp(b, w = 0) {
    const s = this,
      { G, ui, au } = this;
    b.hit = -99;
    this.go(
      (function* () {
        yield w;
        b.wake();
        const n = s.choir.indexOf(b);
        if (n >= 0) {
          s.woke++;
          au.layer('c' + n, [0.2, 0.18, 0.17, 0.34, 0.16, 0.13, 0.16][n]);
          au.note('reed', n % 5, { v: 0.8 });
          s.queue.push([b, ui.L(G.content.choir[n])]);
        } else {
          au.layer('c0', 0.2);
          s.gasOk = true;
        }
      })(),
    );
  }
  // ------------------------------------------------ the way on
  // where the story is waiting for you: the hole in the floor, the first bird, the old machine, the hall, somebody asleep, the edge
  way() {
    const p = this.p,
      F = this.first,
      S = this.G.content.songs;
    if (p.y < -5.4 && p.x > 18) this.below = true;
    if (!this.below) return { id: 1, x: 23.3, y: -4.2, k: 'n1' };
    if (!F.on && p.x < 58 && this.p1 === 0) return { id: 2, x: F.x, y: F.y, k: 'n2', v: 'reed', a: S.first, c: F.tint };
    if (this.p1 < 2)
      return { id: 3 + this.p1, x: this.p1x, y: this.parP.y + 0.3, k: this.p1 ? 'n4' : 'n3', v: 'toy', a: S.week1, c: MINT };
    if (p.x < 112 && !this.woke) return { id: 5, x: 117, y: -34, k: 'n5' };
    const b = this.choir.filter(q => !q.on).sort((a, c) => Math.hypot(a.x - p.x, a.y - p.y) - Math.hypot(c.x - p.x, c.y - p.y))[0];
    if (b && this.woke < 2 && p.x < 142) return { id: 6, x: b.x, y: b.y, k: 'n6', v: 'reed', a: [(b.i % 5) + 1], c: b.tint };
    return { id: 7, x: 154, y: -30.4, k: 'n7', c: '#bff5ea' };
  }
  // from the bird to a place, straight if there is no rock between, else through the tunnels: how long it is, and where one is after u of it
  route(g) {
    const x = this.p.x,
      y = this.p.y,
      l = Math.hypot(g.x - x, g.y - y) || 0.01;
    let free = l < 18;
    for (let k = 1; k < 12 && free; k++) if (this.cave.d(lerp(x, g.x, k / 12), lerp(y, g.y, k / 12)) > -0.2) free = false;
    if (free) return [l, u => [lerp(x, g.x, u / l), lerp(y, g.y, u / l)]];
    const s0 = onPath(x, y),
      s1 = onPath(g.x, g.y),
      a = along(s0),
      b = along(s1),
      d0 = Math.hypot(a[0] - x, a[1] - y),
      d1 = Math.hypot(g.x - b[0], g.y - b[1]),
      m = Math.abs(s1 - s0),
      e = Math.sign(s1 - s0);
    return [
      d0 + m + d1,
      u =>
        u < d0
          ? [lerp(x, a[0], u / d0), lerp(y, a[1], u / d0)]
          : u < d0 + m
            ? along(s0 + e * (u - d0))
            : [lerp(b[0], g.x, (u - d0 - m) / (d1 || 1)), lerp(b[1], g.y, (u - d0 - m) / (d1 || 1))],
    ];
  }
  // the place calls: a few notes from over there, a ring of light on the rock, a glow at the edge of the screen
  call(g) {
    const p = this.p,
      s = this,
      at = V(g.x, g.y, 0),
      v = lerp(0.62, 0.26, clamp(Math.hypot(g.x - p.x, g.y - p.y) / 45)),
      pan = clamp((g.x - p.x) / 14, -1, 1),
      c = g.c ?? '#ffd27a',
      q = this.S.project(at);
    this.go(
      (function* () {
        for (const n of g.a ?? [3, 5]) {
          s.au.note(g.v ?? 'kal', n - 1, { v, pan });
          s.fx.pulse(at, c, 1.0, 10, 9, 0.5);
          if (g.v === 'toy') {
            s.par.sing(n - 1);
            s.par.pow = Math.max(s.par.pow, 1.1);
          }
          yield 0.32;
        }
      })(),
    );
    this.cave.remember(g.x, g.y, 0, 7, 0.75);
    this.ui.edge(q.x, q.y, c);
  }
  // a small light flies ahead and shows the rock on its way
  *leadOn(g) {
    const [L, at] = this.route(g),
      h = this.lead,
      end = Math.min(L, 25);
    let u = 1.5;
    while (u < end && this.on) {
      u += this.G.dt * 9.5;
      const [x, y] = at(Math.min(u, L));
      h.p.set(x, y + Math.sin(u * 0.9) * 0.35, 0.5);
      h.k = clamp(Math.min((end - u) * 0.5, u * 0.4));
      this.cave.remember(x, y, 0, 3.0, 0.55);
      if (Math.random() < 0.7)
        this.fx.spark(x, h.p.y, 0.5, (Math.random() - 0.5) * 0.5, (Math.random() - 0.5) * 0.5, 0, 0.05, '#ffd98a', 1.2, 1.1, {
          drag: 1,
        });
      yield null;
    }
    h.k = 0;
  }
  // how long has nothing happened? First the place calls, later a light shows the way, and only after a good while there is a line, and it can be closed
  guide(dt) {
    const { G, ui } = this,
      N = G.num,
      g = this.way(),
      d = this.route(g)[0];
    if (g.id !== this.gid) {
      this.gid = g.id;
      this.lost = 0;
      this.best = d;
    }
    if (d < this.best - 4) {
      this.best = d;
      this.lost = 0;
    }
    const mine = this.told && ui.hintK === this.told;
    if (!mine) this.told = null;
    if (mine && (this.inp.took('shut') || this.lost < N.hintLine || !G.save.tips)) {
      if (this.lost >= N.hintLine) this.noLine = true;
      ui.hint(null);
      this.told = null;
    }
    if (!G.save.tips || this.echoing || this.speaking || ui.saying || ui.talks.length) return;
    this.lost += dt;
    this.callT -= dt;
    this.leadT -= dt;
    if (this.lost > N.hintCall && this.callT <= 0) {
      this.callT = 5;
      this.call(g);
    }
    if (this.lost > N.hintLight && this.leadT <= 0) {
      this.leadT = 7;
      this.go(this.leadOn(g));
    }
    if (this.lost > N.hintLine && !this.noLine && !ui.hintK) {
      const x = g.x - this.p.x,
        y = g.y - this.p.y;
      ui.hint(g.k, { d: ui.T(Math.abs(x) > Math.abs(y) * 0.8 ? (x < 0 ? 'd_l' : 'd_r') : y > 0 ? 'd_u' : 'd_d'), shut: 1 });
      this.told = g.k;
    }
  }
  // nobody gets through the bad air alone. Then something calls from behind
  *gate() {
    const { ui, G } = this;
    yield* ui.say('w28');
    this.call({ x: this.p1x, y: this.parP.y + 0.3, v: 'toy', a: G.content.songs.week1, c: MINT });
    yield 1.5;
    yield* ui.say('w29');
    if (this.p1 === 0) this.lost = Math.max(this.lost, G.num.hintLight);
  }
  state() {
    return this.echoing ? 's_echo' : this.on ? '' : super.state();
  }
  own() {
    const s = this.G.save.song || this.G.content.songs.default;
    return s[this.si++ % s.length] - 1;
  }
  tick(dt, t) {
    const { S, G, inp: I } = this,
      p = this.p,
      v = this.v;
    let ax = 0,
      ay = 0;
    if (this.on) {
      const a = I.axis();
      ax = a.x;
      ay = a.y;
      if (I.hold && !this.ui.choosing) {
        const q = S.project(p),
          dx = I.x - q.x,
          dy = q.y - I.y,
          l = Math.hypot(dx, dy);
        if (l > 24) {
          ax = dx / Math.max(l, 130);
          ay = dy / Math.max(l, 130);
        }
      }
      const l = Math.hypot(ax, ay);
      if (l > 1) {
        ax /= l;
        ay /= l;
      }
      this.cool -= dt;
      if (I.took('act') && this.cool <= 0) {
        this.cool = 0.13;
        this.onNote(this.own());
      }
    }
    const sp = G.num.flySpeed,
      busy = Math.hypot(ax, ay) > 0.05;
    v.x += (ax * sp - v.x) * Math.min(1, dt * (busy ? 4.2 : 1.7));
    v.y += ((busy ? ay * sp : -1.1) - v.y) * Math.min(1, dt * (busy ? 4.2 : 1.5));
    if (this.on && this.p1 < 2 && p.x > 84) {
      v.x -= (p.x - 84) * 11 * dt;
      if (p.x > 88) {
        p.x = 88;
        v.x = Math.min(0, v.x);
      }
      if ((this.choke = (this.choke ?? 0) - dt) <= 0) {
        this.choke = 1.7;
        this.au.play('cough', { v: 0.6 });
        this.bird.hop(0.06);
      }
      if (!this.gated) {
        this.gated = true;
        this.go(this.gate());
      }
    }
    if (!this.on) {
      v.x = v.y = 0;
    }
    p.x += v.x * dt;
    p.y += v.y * dt;
    const R = 0.5;
    let land = false;
    for (let k = 0; k < 3; k++) {
      const d = this.cave.d(p.x, p.y) + R;
      if (d > 0) {
        const g = this.cave.grad(p.x, p.y);
        p.x -= g[0] * d;
        p.y -= g[1] * d;
        const n = v.x * g[0] + v.y * g[1];
        if (n > 0) {
          v.x -= g[0] * n;
          v.y -= g[1] * n;
        }
        if (g[1] < -0.6) land = true;
      }
    }
    if (p.x > 33 - 0.5 && p.y > -5) {
      p.x = 32.5;
      v.x = Math.min(0, v.x);
    }
    p.x = clamp(p.x, -6, 174);
    if (this.on && !busy && land) {
      this.rest = Math.min(1, (this.rest ?? 0) + dt * 4);
      v.x *= 0.8;
    } else this.rest = busy || !land ? 0 : this.rest;
    const b = this.bird;
    if (this.on) {
      b.fly = damp(b.fly, this.rest ? 0 : 1, 8, dt);
      b.root.position.set(p.x, p.y - (this.rest ?? 0) * 0.06, 0);
      if (Math.abs(v.x) > 0.5) b.yawT = v.x > 0 ? -0.32 : Math.PI + 0.32;
      b.pitch = damp(b.pitch, clamp(v.y * 0.055, -0.45, 0.5) * (this.rest ? 0 : 1), 6, dt);
      b.flapA = Math.max(b.flapA, busy ? 0.55 + Math.max(0, ay) * 0.5 : 0.1);
      this.fl = (this.fl ?? 0) - dt;
      if (busy && this.fl <= 0) {
        this.fl = 0.3;
        this.au.play('flap', { v: 0.16, rate: 1.2 });
      }
    } else b.root.position.set(p.x, p.y, 0);
    this.halo.p.set(p.x, p.y + 0.2, 0.2);
    this.gasK = this.on ? ss(83, 85.5, p.x) * (1 - ss(109.5, 112, p.x)) : 0;
    this.halo.k = lerp(1, 0.3, this.gasK);
    this.quietT += dt;
    // memory of the walls
    for (const q of this.pls) {
      const r0 = q.r;
      q.r += 13 * dt;
      q.q += dt;
      if (q.r > q.max) {
        q.dead = 1;
        continue;
      }
      this.cave.remember(q.x, q.y, Math.max(0, r0 - 0.6), q.r + 0.2, q.k * (1 - (q.r / q.max) * 0.7));
    }
    this.pls = this.pls.filter(q => !q.dead);
    if (this.on) this.cave.remember(p.x, p.y, 0, 2.4, 0.3);
    // carts
    for (const c of this.carts) {
      c.n.position.x += c.v * dt;
      if (c.n.position.x > 31) {
        c.v = -2.4;
      }
      if (c.n.position.x < 4.5) {
        c.v = 2.4;
      }
    }
    // the old machine hangs from your leg
    if (this.p1 >= 2) {
      const q = this.parP,
        tx = p.x - 0.15 - v.x * 0.05,
        ty = p.y - 1.55;
      q.x = damp(q.x, tx, 7, dt);
      q.y = damp(q.y, ty, 9, dt);
      q.z = damp(q.z, 0.1, 4, dt);
      this.par.tiltT = clamp((q.x - p.x) * -0.4 - v.x * 0.02, -0.6, 0.6);
      this.par.yawT = Math.cos(b.yaw) > 0 ? -0.75 : Math.PI + 0.75;
      const d = this.cave.d(q.x, q.y) + 0.4;
      if (d > 0) {
        const g = this.cave.grad(q.x, q.y);
        q.x -= g[0] * d;
        q.y -= g[1] * d;
      }
      const L = this.line,
        ax2 = p.x,
        ay2 = p.y - 0.35,
        dx = q.x - ax2,
        dy = q.y + 0.42 - ay2,
        l = Math.hypot(dx, dy);
      L.visible = true;
      L.position.set(ax2, ay2, 0.05);
      L.rotation.z = Math.atan2(dx, -dy);
      L.scale.set(1, l, 1);
    }
    this.lampK = damp(this.lampK, this.p1 >= 2 ? 1 : this.p1 === 1 ? 0.35 : 0, 2, dt);
    // the nearest lights
    const c = [];
    const near = (x, y, z, r, col, k) => {
      const d = Math.hypot(x - p.x, y - p.y),
        f = k * (1 - ss(15, 24, d));
      if (f > 0.003) c.push([d, x, y, z, r, col, f]);
    };
    for (const l of this.lamps) near(l.x, l.y, l.z, l.r, l.c, l.k);
    for (const o of [this.first, this.gasB, ...this.choir]) if (o.k > 0.01) near(o.x, o.y + 0.4, 1.6, 6.8, o.tint, o.k * 0.62);
    near(this.parP.x, this.parP.y + 0.3, 1.3, G.num.p1Light, '#a8ffe8', this.lampK * 0.62);
    near(155, -30.2, 1.5, 11, '#bff5ea', 1.0);
    near(this.lead.p.x, this.lead.p.y, 1.4, 6, '#ffd98a', this.lead.k * 0.7);
    c.sort((a, b) => a[0] - b[0]);
    S.light(0, p.x, p.y + 0.5, 2.2, 5.2, '#ffb95a', lerp(0.55, 0.22, this.gasK));
    for (let i = 1; i < 6; i++) {
      const q = c[i - 1];
      if (q) S.light(i, q[1], q[2], q[3], q[4], q[5], q[6]);
      else S.light(i, 0, 0, 0, 1, '#000000', 0);
    }
    // camera
    const old = ss(53, 60, p.x) * (1 - ss(78, 86, p.x)), // the hall with the old things, and the one with the birds
      big = ss(112, 118, p.x) * (1 - ss(146, 152, p.x)),
      far = ss(150, 158, p.x),
      cz = 15 + old * 3.5 + big * 4.5 + far * 5;
    if (this.on) {
      let up = 0,
        dn = 0;
      while (up < 8 && this.cave.d(p.x, p.y + up) < 0) up += 0.8;
      while (dn < 8 && this.cave.d(p.x, p.y - dn) < 0) dn += 0.8;
      // it leans towards whoever there is to meet, and keeps you above the strings at the bottom of the screen
      let lx = 0,
        ly = 0,
        lk = 0;
      const lean = (x, y, k, r) => {
        const w = k * ss(r, r * 0.55, Math.hypot(x - p.x, y - p.y));
        if (w > lk) {
          lk = w;
          lx = (x - p.x) * w;
          ly = (y - p.y) * w;
        }
      };
      if (this.p1 < 2) lean(this.p1x, this.parP.y + 0.8, this.p1 ? 0.52 : 0.45, 21);
      for (const o of [this.first, this.gasB]) if (!o.on) lean(o.x, o.y, 0.3, 12);
      const wide = cz * Math.tan((S.cam.fov * Math.PI) / 360) * S.cam.aspect * 0.5,
        x = p.x + clamp(lx, -wide, wide) + far * 3,
        y = p.y + clamp((up - dn) * 0.38 - 0.35 + ly, cz * -0.24 - (this.p1 < 2 ? old * 1.3 : 0), 0.7) + v.y * 0.24;
      S.pos.set(x + v.x * 0.22 + 1.0, y + 0.5, cz);
      S.look.set(x + v.x * 0.26 + 0.8, y, 0);
      S.ease = 3.2;
    }
    // dust in the draught shows the way
    this.motes -= dt;
    if (this.motes <= 0) {
      this.motes = 0.09;
      const g = this.way(),
        e1 = Math.sign(onPath(g.x, g.y) - onPath(p.x, p.y)) || 1,
        x = p.x + (Math.random() - 0.5 + e1 * 0.15) * 20,
        k = PATH.findIndex(q => q[0] > x);
      if (k > 0) {
        const a = PATH[k - 1],
          e = PATH[k],
          f = (x - a[0]) / (e[0] - a[0]),
          l = Math.hypot(e[0] - a[0], e[1] - a[1]),
          y = lerp(a[1], e[1], f) + (Math.random() - 0.5) * 4;
        if (this.cave.d(x, y) < -0.6 && p.y < 3)
          this.fx.spark(
            x,
            y,
            -0.5 + Math.random() * 1.5,
            ((e[0] - a[0]) / l) * 2.0 * e1,
            ((e[1] - a[1]) / l) * 2.0 * e1,
            0,
            0.035,
            '#ffd89a',
            0.75,
            3.0,
            { drag: 0, sway: 0.25 },
          );
      }
    }
    for (const r of this.rel) {
      const d = Math.hypot(r.x - p.x, r.y - p.y);
      r.tag.a = damp(r.tag.a, ss(8.5, 5.5, d), 5, dt);
      if (d < 7 && !r.seen) {
        r.seen = true;
        this.seen = (this.seen ?? 0) + 1;
        this.au.play('ding', { v: 0.3, rate: 1.35, pan: clamp((r.x - p.x) / 14, -1, 1) });
      }
      r.h.k = damp(r.h.k, r.seen ? 1 : 0, 2.5, dt);
    }
    if (this.p1 === 0) this.p1tag.a = damp(this.p1tag.a, ss(8, 5, Math.hypot(this.p1x - p.x, this.parP.y - p.y)), 5, dt);
    else this.p1tag.a = damp(this.p1tag.a, 0, 5, dt);
    this.tag1.a = this.tag3.a = this.tag4.a = clamp(ss(42, 35, p.x) * ss(-7.5, -3.5, p.y));
    // the old machine is not quite off: now and then its eye flickers
    if (this.on && this.p1 === 0 && (this.blinkT -= dt) <= 0) {
      this.blinkT = 2.8;
      const q = this.parP,
        d = Math.hypot(q.x - p.x, q.y - p.y);
      if (d < 34) {
        this.par.pow = 1.0;
        this.au.play('beep', { v: 0.34 * ss(34, 8, d), pan: clamp((q.x - p.x) / 14, -1, 1) });
        this.fx.pulse(q.clone(), MINT, 0.5, 6, 6, 0.4);
        this.cave.remember(q.x, q.y, 0, 3, 0.4);
      }
    }
    if (this.on) {
      const busy = this.speaking || this.ui.talks.length > 0;
      for (const o of [this.first, this.gasB, ...this.choir]) o.look(Math.hypot(o.x - p.x, o.y - p.y), dt, busy);
      this.guide(dt);
    }
    // sleepers hum in their sleep so that you can find them
    if (this.on)
      for (const o of [this.first, this.gasB, ...this.choir]) {
        if (o.on) continue;
        const d = Math.hypot(o.x - p.x, o.y - p.y);
        o.hum -= dt;
        if (o.hum <= 0 && d < 34) {
          o.hum = 4.2 + Math.random() * 2;
          const n = o === this.first ? 2 : (o.i ?? 1) % 5;
          this.au.note('reed', n, { v: 0.5 * ss(34, 4, d), pan: clamp((o.x - p.x) / 14, -1, 1) });
          this.fx.pulse(o.p().clone(), o.tint, 0.42, 9, 7, 0.5);
          o.glim = 0.6;
        }
      }
    if (this.queue.length && this.still()) {
      const [o, s] = this.queue.shift();
      this.speaking = true;
      const me = this;
      this.go(
        (function* () {
          yield* me.ui.talk(() => o.head(), s, 'b', { raw: true, noskip: true, on: () => o.b.sing(2, 0.12) });
          me.speaking = false;
        })(),
      );
    }
  }
  // wait until the bird is close to a place
  *until(f) {
    while (!f()) yield null;
  }
  // nobody is talking right now
  still() {
    return !this.speaking && !this.ui.talks.some(b => !b.dead);
  }
  // somebody has a phrase and you sing it back, in your own time. It is sung again when you are stuck or ask for it
  *echo(a, o) {
    const { ui, inp } = this;
    this.echoing = true;
    ui.staff(a, { again: true });
    this.want = a[0] - 1;
    let k = 0,
      idle = 9,
      bad = 0;
    this.notes.length = 0;
    inp.took('hear');
    while (k < a.length) {
      idle += this.G.dt;
      const ask = inp.took('hear');
      if (idle > 5.5 || ask) {
        idle = 0;
        if (ask || k === 0 || bad) {
          bad = 0;
          if (!ask) {
            k = 0;
            ui.unlit();
          }
          for (let i = 0; i < a.length; i++) {
            o.sing(a[i] - 1);
            ui.flash(i);
            yield 0.42;
          }
          this.notes.length = 0;
        }
      }
      if (o.leave && o.leave()) {
        this.want = -1;
        ui.next(-1);
        ui.staffOff();
        this.echoing = false;
        return false;
      }
      this.want = a[k] - 1;
      this.ui.next(k === 0 && idle < 3 ? -1 : a[k] - 1);
      if (this.notes.length) {
        idle = 0;
        const n = this.notes.shift();
        if (n === a[k] - 1) ui.lit(k++);
        else {
          ui.miss(k, n + 1);
          if (this.keyed) {
            ui.bad();
            this.au.play('no', { v: 0.4 });
            bad++;
          }
        }
      }
      yield null;
    }
    this.want = -1;
    ui.next(-1);
    yield 0.12;
    ui.yes();
    yield 0.5;
    ui.staffOff();
    this.echoing = false;
    return true;
  }
  onNote(i) {
    if (!this.canSing) return;
    this.keyed = this.inp.notes.includes(i);
    this.sing(i);
    this.notes.push(i);
  }
  *run() {
    const { ui, G, bird, au, par, cave } = this,
      p = this.p,
      so = G.content.songs;
    yield 0.8;
    bird.hop(0.15);
    bird.lookAt(0.5, 0.4);
    yield 0.5;
    // the cage stays, the five bars come along
    for (let i = 0; i < 5; i++) {
      const s = this.gc.strings[i],
        w = s.n.localToWorld(V(0, 1.2, 0));
      au.note('bar', i, { v: 0.8 });
      s.hit = 1.5;
      this.fx.burst(w, 8, NOTE[i], 1.2, 1.5);
      this.ease(
        0.9,
        k => {
          s.n.position.y = k * 7;
          s.n.position.z = s.z + k * 5;
          s.n.scale.setScalar(1 - k * 0.9);
          s.n.visible = k < 1;
        },
        k => k * k,
      );
      yield 0.16;
    }
    yield 0.5;
    ui.lyre(true);
    for (let i = 0; i < 5; i++) {
      ui.twang(i);
      yield 0.06;
    }
    yield* ui.say('w0');
    this.on = true;
    G.free = true;
    this.canSing = true;
    bird.flap(1.2);
    this.v.y = 5;
    this.v.x = 3;
    ui.hint('w7');
    this.go(this.hello());
    this.go(this.door());
    this.go(this.firstBird());
    yield* this.until(() => p.y < -5.4 && p.x > 18);
    ui.hint('w8', { beat: 1 });
    yield* ui.say('w6');
    this.quietT = 0;
    const sung = this.sungN;
    yield* this.until(() => this.sungN > sung + 3 || p.x > 33);
    if (ui.hintK === 'w8') ui.hint(null);
    const off = () => Math.hypot(this.p1x - p.x, this.parP.y - p.y);
    yield* this.until(() => (this.seen ?? 0) >= 2 || off() < 9);
    yield* ui.say('w12');
    // one point zero. It waits for you: whoever flies past hears the next line when he is back
    yield* this.until(() => !this.echoing && off() < 7.5);
    this.p1 = 1;
    par.powT = 0.55;
    par.flick = 0.35;
    const me = this,
      ph = () => par.root.localToWorld(V(0, 0.95, 0)),
      foot = () => par.root.localToWorld(V(0, -0.1, 0)),
      ps = function* (k) {
        const mate = me.p1 >= 2;
        yield* me.until(() => me.still() && (mate || off() < 10));
        yield* ui.talk(mate ? foot : ph, k, 'm', { noskip: true, below: mate, on: () => par.talk() });
      };
    yield 0.5;
    yield* ps('w13');
    par.tiltT = 0.1;
    yield* ps('w14');
    par.hop();
    yield* ps('w15');
    yield 0.4;
    yield* ps('w16');
    let ok = false;
    while (!ok) {
      yield* this.until(() => off() < 10);
      ok = yield* this.echo(so.week1, {
        sing: i => {
          par.sing(i);
          au.note('toy', i, { v: 0.9 });
          this.fx.pulse(ph(), MINT, 0.8, 7, 7, 0.4);
        },
        leave: () => off() > 14,
      });
    }
    par.flick = 0;
    par.powT = 1.25;
    par.hop();
    au.play('spark', { v: 0.8 });
    this.mate();
    this.fx.burst(ph(), 20, MINT, 1.2, 1.8);
    if (G.save.recall === false) yield* ui.say('w17');
    yield* ps('w18');
    this.p1 = 2;
    // bad air
    yield* this.until(() => p.x > 84.5);
    yield* ps('w19');
    yield* ps('w20');
    if (this.left) {
      yield* this.until(() => p.x > 104);
      if (!this.left.done) {
        this.left.done = true;
        yield* ui.say(ui.T('w26') + ui.L(G.content.leave[G.save.left]), { raw: true, hold: 3 });
      }
    }
    yield* this.until(() => p.x > 111);
    ui.hint('w25');
    const w0 = this.woke;
    yield* this.until(() => this.woke > w0 + 1 || p.x > 142);
    ui.hint(null);
    // the edge of what is known
    yield* this.until(() => p.x > 148.5);
    const E = this.edge;
    yield* this.until(() => this.still());
    yield* ui.talk(() => E.root.localToWorld(V(0, 0.55, 0)), 'w21', 'm', { noskip: true, on: () => E.talk() });
    yield* ui.say('w22');
    yield* ps('w23');
    yield* ps('w24');
    yield* this.until(() => p.x > 158 || this.wt > 9 || ((this.wt = (this.wt ?? 0) + G.dt), false));
    G.save.woke = this.woke;
    G.store();
    this.on = false;
    this.canSing = false;
    G.free = false;
    const x0 = p.x;
    this.ease(1.6, k => {
      p.x = x0 + k * 7;
    });
    this.bird.fly = 1;
    yield 1.0;
  }
  // the first one. It can be woken whenever you come by
  *firstBird() {
    const { ui, G, au } = this,
      F = this.first,
      p = this.p;
    while (!F.on) {
      yield* this.until(() => !this.echoing && Math.hypot(F.x - p.x, F.y - p.y) < 7.5);
      ui.hint('w9');
      const ok = yield* this.echo(G.content.songs.first, {
        sing: i => {
          F.b.sing(i, 0.3);
          F.glim = 1;
          au.note('reed', i, { v: 0.8 });
          this.fx.pulse(F.b.mouth(), F.tint, 0.8, 7, 7, 0.4);
        },
        leave: () => Math.hypot(F.x - p.x, F.y - p.y) > 11,
      });
      if (ui.hintK === 'w9') ui.hint(null);
      if (ok) {
        F.wake();
        this.mate();
        au.layer('c0', 0.18);
        yield 0.6;
        yield* ui.talk(() => F.head(), G.save.friend ? 'w11' : 'w10', 'b', { noskip: true, on: () => F.b.sing(2, 0.12) });
      }
    }
  }
  mate() {
    this.woken = (this.woken ?? 0) + 1;
    this.bird.fadeT = Math.max(0, this.bird.fadeT - 0.3);
  }
  *hello() {
    const { ui } = this;
    yield* this.until(() => this.p.x > 7);
    const c = this.carts.slice().sort((a, b) => Math.abs(a.n.position.x - this.p.x) - Math.abs(b.n.position.x - this.p.x))[0];
    ui.hint(null);
    yield* ui.talk(() => c.pr.root.localToWorld(V(0, 0.5, 0)), 'w2', 'm', { noskip: true, on: () => c.pr.talk() });
  }
  *door() {
    const { ui } = this;
    yield* this.until(() => this.p.x > 28.5 || this.p.y < -6);
    if (this.p.y < -6) return;
    yield* ui.say('w27');
    yield* ui.say('w5');
  }
}
