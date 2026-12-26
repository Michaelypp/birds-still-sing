// Everybody on the stage: the canary, the cage that is also an instrument, Parrot in five versions, the crowd, the professor, the geese.
import { THREE, V, Geo, MESH, U, mat, node, mesh, crowd, at, rgb, clamp, lerp, damp, ss, rad, TAU, Rng } from './engine.js';

export const NOTE = ['#ff842a', '#ff982c', '#ffac38', '#ffbe58', '#ffd084'];
export class Canary {
  constructor(parent, o = {}) {
    this.o = o;
    this.root = node(parent);
    this.tilt = node(this.root);
    const s = o.s ?? 1;
    this.root.scale.setScalar(s);
    const m = (this.m = mat({ rim: o.rim ?? '#ffe2a0', rimK: 0.55, spec: 0.1, gloss: 10, tint: o.tint ?? '#ffffff' })),
      e = (this.me = mat({ spec: 1.4, gloss: 60, glow: 1.4 }));
    this.body = mesh(this.tilt, MESH.body, m);
    this.head = node(this.tilt, 0.19, 0.27, 0);
    this.hm = mesh(this.head, MESH.head, m);
    this.bu = node(this.head, 0.285, 0.135, 0);
    this.bl = node(this.head, 0.285, 0.125, 0);
    mesh(this.bu, MESH.beakU, m);
    mesh(this.bl, MESH.beakL, m);
    this.eyes = [1, -1].map(k => {
      const n = node(this.head, 0.218, 0.2, 0.176 * k);
      const q = mesh(n, MESH.eye, e);
      n.rotation.y = -k * 0.95 + (k < 0 ? Math.PI : 0) * 0;
      if (k < 0)
        ((q.scale.z = -1),
          (q.material = this.me2 =
            this.me2 ||
            (() => {
              const z = mat({ spec: 1.4, gloss: 60, glow: 1.4 });
              z.side = THREE.BackSide;
              return z;
            })()));
      return n;
    });
    this.wl = node(this.tilt, 0.13, 0.13, 0.315);
    this.wr = node(this.tilt, 0.13, 0.13, -0.315);
    this.wl.scale.setScalar(1.18);
    this.wr.scale.setScalar(1.18);
    mesh(this.wl, MESH.wingL, m);
    mesh(this.wr, MESH.wingR, m);
    this.legs = node(this.tilt, 0.03, -0.32, 0);
    mesh(this.legs, MESH.legs, m).position.set(-0.03, 0.32, 0);
    this.yaw = o.yaw ?? -0.65;
    this.yawT = this.yaw;
    this.lookX = 0;
    this.lookY = 0;
    this.lx = 0;
    this.ly = 0;
    this.blink = 1.5;
    this.sing_ = 0;
    this.singP = 0;
    this.hopT = -1;
    this.hopH = 0.16;
    this.flapA = 0;
    this.flapP = 0;
    this.spread = 0;
    this.fly = 0;
    this.pitch = 0;
    this.roll = 0;
    this.sleep = 0;
    this.shy = 0;
    this.t = Math.random() * 9;
    this.fade = 0;
    this.fadeT = 0;
    this.squash = 0;
    this.home = V(0, 0, 0);
    this.nod = 0;
    this.al = this.ar = this.alT = this.arT = 0; // al, ar: a wing round the one next to it
  }
  sing(i = 2, d = 0.3) {
    this.sing_ = d;
    this.singP = i / 4;
    this.squash = 0.5;
  }
  hop(h = 0.16) {
    if (this.hopT < 0) {
      this.hopT = 0;
      this.hopH = h;
    }
  }
  flap(p = 1) {
    this.flapA = Math.min(1.4, this.flapA + p);
  }
  lookAt(x, y) {
    this.lookX = x;
    this.lookY = y;
  }
  mouth() {
    return this.bu.localToWorld(V(0.1, 0, 0));
  }
  update(dt, t) {
    this.t += dt;
    const T = this.t;
    this.yaw = damp(this.yaw, this.yawT, 7, dt);
    this.fade = damp(this.fade, this.fadeT, 1.4, dt);
    this.m.uniforms.uFade.value = this.fade;
    this.squash = damp(this.squash, 0, 9, dt);
    let hy = 0,
      sq = 0;
    if (this.hopT >= 0) {
      this.hopT += dt / 0.34;
      const k = this.hopT;
      if (k >= 1) {
        this.hopT = -1;
        this.squash = 0.8;
      } else {
        hy = Math.sin(k * Math.PI) * this.hopH;
        sq = -Math.sin(k * Math.PI) * 0.05;
      }
    }
    this.flapA = damp(this.flapA, 0, this.fly ? 2.5 : 4.5, dt);
    const fa = Math.max(this.flapA, this.fly * 0.35);
    this.flapP += dt * (12 + 16 * Math.min(1, fa));
    this.spread = damp(this.spread, clamp(fa * 2.2 + this.fly * 0.9), 10, dt);
    this.root.rotation.y = this.yaw;
    this.tilt.rotation.set(this.roll, 0, this.pitch + this.sleep * -0.05);
    this.tilt.position.y = hy + (this.fly ? Math.sin(this.flapP) * -0.035 * this.spread : 0);
    const br = Math.sin(T * (this.sleep > 0.5 ? 1.5 : 3.1)) * 0.012,
      s = this.squash * 0.1 + sq;
    this.body.scale.set(1 + s * 0.6, 1 - s + br, 1 + s * 0.6 + br);
    this.sing_ = Math.max(0, this.sing_ - dt);
    const o = this.sing_ > 0 ? 1 : 0;
    this.op = damp(this.op ?? 0, o * (0.75 + 0.25 * Math.sin(T * 42)), 26, dt);
    this.bu.rotation.z = this.op * 0.3;
    this.bl.rotation.z = -this.op * 0.52;
    this.lx = damp(this.lx, this.lookX, 6, dt);
    this.ly = damp(this.ly, this.lookY, 6, dt);
    const cock = Math.sin(T * 0.53) > 0.86 ? 0.28 : 0;
    this.ck = damp(this.ck ?? 0, cock, 7, dt);
    this.nod = damp(this.nod, 0, 5, dt);
    this.head.rotation.set(
      this.ck,
      -this.lx * 0.75,
      this.ly * 0.5 + this.op * (0.22 + 0.28 * this.singP) - this.sleep * 0.55 - this.nod * 0.5 - this.shy * 0.35,
      'YXZ',
    );
    this.head.position.set(0.19 - this.sleep * 0.05, 0.27 - this.sleep * 0.1 + this.op * 0.02, 0);
    this.hm.scale.set(1, 1, 1 + this.op * 0.03);
    this.blink -= dt;
    if (this.blink < -0.12) this.blink = 1.2 + Math.random() * 3.6;
    const cl = Math.max(this.sleep, this.blink < 0 ? 1 : 0, 0);
    this.ec = damp(this.ec ?? 0, cl, 30, dt);
    for (const e of this.eyes) e.scale.set(1, 1 - 0.9 * this.ec, 1);
    this.al = damp(this.al, this.alT, 3, dt);
    this.ar = damp(this.ar, this.arT, 3, dt);
    const f = Math.sin(this.flapP) * this.spread,
      u = this.spread,
      L = this.al,
      Q = this.ar;
    const jig = this.op * 0.08 * Math.sin(T * 30);
    this.wl.rotation.set(0.1 - u * (0.35 + f * 1.05) - jig - L * 0.1, lerp(u * 1.12, 0.8, L), 0.1 - u * 0.1 - L * 0.65, 'XYZ');
    this.wr.rotation.set(-0.1 + u * (0.35 + f * 1.05) + jig + Q * 0.1, -lerp(u * 1.12, 0.8, Q), 0.1 - u * 0.1 - Q * 0.65, 'XYZ');
    const lg = this.fly;
    this.legs.rotation.z = -lg * 1.25;
    this.legs.position.set(0.03 - lg * 0.1, -0.32 + lg * 0.06, 0);
    this.legs.scale.setScalar(1 - lg * 0.25);
  }
}

const GOLD = { tint: '#ff9f33', metal: 1, spec: 0.8, gloss: 46 };
export const CR = 1.5,
  CH = 2.35,
  CTOP = 3.62,
  PERCH = 0.62;
export function cageGeo(o = {}) {
  const g = new Geo(),
    N = o.n ?? 18,
    r = o.r ?? 0.021,
    sg = o.seg ?? 6,
    w = '#ffffff',
    skip = o.skip ?? (() => false),
    dome = [];
  for (let k = 0; k < N; k++) {
    const a = (k / N) * TAU,
      x = Math.sin(a) * CR,
      z = Math.cos(a) * CR;
    if (!skip(k))
      g.tube(
        [
          [x, 0.08, z],
          [x, CH, z],
        ],
        r,
        sg,
        w,
      );
    const p = [];
    for (let i = 0; i <= (o.d ?? 9); i++) {
      const u = i / (o.d ?? 9),
        e = Math.cos((u * Math.PI) / 2) * 0.93 + 0.07;
      p.push([Math.sin(a) * CR * e, CH + Math.sin((u * Math.PI) / 2) * 1.02, Math.cos(a) * CR * e]);
    }
    dome.push(p);
    if (!o.nodome) g.tube(p, r, sg, w);
  }
  if (!o.nodome) {
    g.ring(CR, 0.034, o.rs ?? 54, sg, w, at(0, CH, 0));
    g.ball(0.13, 0.1, 0.13, w, at(0, CH + 1.04, 0), 0, 12, 8);
    g.ring(0.15, 0.024, 18, sg, w, at(0, CTOP - 0.08, 0, Math.PI / 2, 0, 0));
    g.ring(CR, 0.022, o.rs ?? 54, sg, w, at(0, 2.02, 0));
  }
  if (!o.nobase) {
    const q = o.rs ?? 54;
    g.lathe(
      [
        [0.01, -0.1],
        [1.5, -0.1],
        [1.64, -0.05],
        [1.68, 0.02],
        [1.66, 0.08],
        [1.6, 0.095],
        [1.56, 0.06],
        [1.52, 0.03],
        [0.01, 0.03],
      ],
      q,
      w,
    );
    g.ring(CR, 0.03, q, sg, w, at(0, 0.1, 0));
  }
  return g;
}
export class Cage {
  // o.build: the bars are still missing (chapter one)
  constructor(parent, o = {}) {
    this.piv = node(parent, 0, CTOP, 0);
    this.root = node(this.piv, 0, -CTOP, 0);
    this.m = mat({ ...GOLD, ...o.mat });
    this.a = 0;
    this.av = 0;
    this.b = 0;
    this.bv = 0;
    this.wob = [0, 0, 0, 0, 0];
    this.tint = (o.mat && o.mat.tint) || GOLD.tint;
    const front = k => k <= 2 || k >= 16;
    this.base = mesh(this.root, cageGeo({ skip: () => true, nodome: true }), this.m);
    this.rest = mesh(this.root, cageGeo({ skip: front, nobase: true }), this.m);
    this.restBars = null;
    this.strings = [];
    for (let i = 0; i < 5; i++) {
      const a = rad((i - 2) * 20),
        x = Math.sin(a) * CR,
        z = Math.cos(a) * CR,
        m = mat({ ...GOLD, ...o.mat });
      m.uniforms.uWobY.value.set(0.1, CH);
      const p = [];
      for (let k = 0; k <= 26; k++) p.push([0, 0.08 + ((CH - 0.08) * k) / 26, 0]);
      const n = node(this.root, x, 0, z),
        q = mesh(n, new Geo().tube(p, 0.029, 8, '#ffffff'), m);
      q.frustumCulled = false;
      this.strings.push({ n, q, m, x, z, y: 0 });
    }
    this.perch = mesh(
      this.root,
      new Geo().cyl(0.036, 0.036, CR * 2 - 0.06, 10, '#8a5a34', at(CR - 0.03, PERCH, 0, 0, 0, Math.PI / 2)),
      mat({}),
    );
  }
  // chapter one: the cage does not exist yet. Five strings, thirteen more bars, a dome
  takeApart() {
    this.rest.visible = false;
    this.perch.visible = true;
    for (const s of this.strings) s.n.visible = false;
    this.more = [];
    for (let k = 3; k < 16; k++) {
      const n = node(this.root);
      mesh(n, cageGeo({ skip: j => j !== k, nobase: true, nodome: true }), this.m);
      n.visible = false;
      this.more.push(n);
    }
    this.dome = node(this.root);
    mesh(this.dome, cageGeo({ skip: () => true, nobase: true }), this.m);
    this.dome.visible = false;
  }
  // k = 0 shut, 1 thrown back: the dome turns on its left edge
  open(k) {
    const a = k * 2.05,
      c = Math.cos(a),
      s = Math.sin(a);
    this.dome.rotation.z = a;
    this.dome.position.set(-CR + CR * c + CH * s, CH - CR * -s * 1 - CH * c + 0, 0);
    this.dome.position.set(-CR - (-CR * c - CH * s), CH - (-CR * s + CH * c), 0);
  }
  whole() {
    this.more.forEach(n => (n.visible = false));
    this.dome.visible = false;
    this.rest.visible = true;
    for (const s of this.strings) {
      s.n.visible = true;
      s.n.position.y = 0;
    }
  }
  pluck(i, k = 1) {
    this.wob[i] = Math.max(this.wob[i], 0.055 * k);
    this.strings[i].hit = 1;
  }
  kick(v, w = 0) {
    this.av += v;
    this.bv += w;
  }
  at(i, y = 1.2) {
    const s = this.strings[i];
    return s.n.localToWorld(V(0, y, 0));
  }
  update(dt, t) {
    this.av += (-7.5 * this.a - 0.9 * this.av) * dt;
    this.a += this.av * dt;
    this.bv += (-7.5 * this.b - 0.9 * this.bv) * dt;
    this.b += this.bv * dt;
    this.piv.rotation.z = this.a;
    this.piv.rotation.x = this.b;
    for (let i = 0; i < 5; i++) {
      this.wob[i] *= Math.exp(-3.6 * dt);
      const s = this.strings[i];
      s.hit = (s.hit ?? 0) * Math.exp(-3 * dt);
      s.m.uniforms.uWob.value = this.wob[i] < 0.0006 ? 0 : this.wob[i];
      s.m.uniforms.uTint.value.set(...rgb(this.tint, 1 + s.hit * 2.2 + (s.lit ?? 0) * 1.6));
    }
  }
}

// a rounder outline from a few points
export function soft(p, k = 5) {
  const o = [];
  for (let i = 0; i < p.length - 1; i++) {
    const a = p[Math.max(0, i - 1)],
      b = p[i],
      c = p[i + 1],
      d = p[Math.min(p.length - 1, i + 2)];
    for (let j = 0; j < k; j++) {
      const t = j / k,
        f = n =>
          0.5 *
          (2 * b[n] +
            (c[n] - a[n]) * t +
            (2 * a[n] - 5 * b[n] + 4 * c[n] - d[n]) * t * t +
            (3 * b[n] - a[n] - 3 * c[n] + d[n]) * t * t * t);
      o.push([Math.max(0.002, f(0)), f(1)]);
    }
  }
  o.push(p[p.length - 1]);
  return o;
}
// ------------------------------------------------------------------ Parrot. Every version needs less of a body
export const MINT = '#7dffe0';
export const PV = [
  () =>
    new Geo()
      .lathe(
        soft([
          [0.01, -0.5],
          [0.22, -0.5],
          [0.36, -0.42],
          [0.44, -0.22],
          [0.455, 0.02],
          [0.43, 0.26],
          [0.36, 0.46],
          [0.24, 0.6],
          [0.1, 0.665],
          [0.01, 0.67],
        ]),
        40,
        '#f4efe2',
      )
      .ring(0.452, 0.02, 32, 6, '#67c9b4', at(0, -0.03, 0))
      .ball(0.13, 0.29, 0.055, '#e4ddcc', at(-0.02, -0.04, 0.435, 0.1, 0, 0.2))
      .ball(0.13, 0.29, 0.055, '#e4ddcc', at(-0.02, -0.04, -0.435, -0.1, 0, 0.2))
      .lathe(
        [
          [0.075, 0],
          [0.055, 0.09],
          [0.005, 0.16],
        ],
        14,
        '#ffb23e',
        at(0.4, 0.16, 0, 0, 0, -Math.PI / 2 - 0.12),
      )
      .ball(0.055, 0.2, 0.2, '#12181b', at(0.375, 0.335, 0, 0, 0, 0.2))
      .tube(
        [
          [0, 0.66, 0],
          [-0.02, 0.8, 0],
          [0.03, 0.9, 0],
        ],
        0.013,
        6,
        '#b9b3a4',
      )
      .ball(0.042, 0.042, 0.042, '#ff7a55', at(0.03, 0.92, 0), 0.5)
      .tube(
        [
          [-0.42, 0.05, 0],
          [-0.6, 0.05, 0],
        ],
        0.025,
        8,
        '#c9a24a',
      )
      .ring(0.085, 0.028, 16, 6, '#c9a24a', at(-0.66, 0.05, 0.1, Math.PI / 2, 0, 0))
      .ring(0.085, 0.028, 16, 6, '#c9a24a', at(-0.66, 0.05, -0.1, Math.PI / 2, 0, 0))
      .cyl(0.045, 0.06, 0.06, 10, '#c9a24a', at(0.06, -0.55, 0.15))
      .cyl(0.045, 0.06, 0.06, 10, '#c9a24a', at(0.06, -0.55, -0.15)),
  () =>
    new Geo()
      .lathe(
        soft([
          [0.01, -0.52],
          [0.2, -0.52],
          [0.32, -0.44],
          [0.385, -0.25],
          [0.395, 0.1],
          [0.38, 0.4],
          [0.31, 0.6],
          [0.17, 0.7],
          [0.01, 0.72],
        ]),
        40,
        '#f7f9fb',
      )
      .ball(0.045, 0.15, 0.25, '#0f1417', at(0.352, 0.4, 0, 0, 0, 0.1))
      .lathe(
        [
          [0.05, 0],
          [0.035, 0.05],
          [0.004, 0.085],
        ],
        12,
        '#c8d2d8',
        at(0.375, 0.2, 0, 0, 0, -Math.PI / 2 - 0.1),
      )
      .ring(0.396, 0.008, 40, 5, '#aeb9c0', at(0, 0.1, 0)),
  () =>
    new Geo()
      .lathe(
        soft([
          [0.01, -0.5],
          [0.17, -0.485],
          [0.31, -0.38],
          [0.39, -0.18],
          [0.4, 0.06],
          [0.35, 0.32],
          [0.24, 0.54],
          [0.11, 0.655],
          [0.01, 0.675],
        ]),
        44,
        '#fcfdff',
      )
      .ball(0.03, 0.028, 0.2, '#0f1417', at(0.365, 0.22, 0, 0, 0, 0.2)),
  () => new Geo().ball(0.36, 0.36, 0.36, '#ffffff', at(0, 0.05, 0), 0, 40, 28),
  () => new Geo().ball(0.07, 0.07, 0.07, '#ffffff', at(0, 0.1, 0), 5),
];
export class Parrot {
  constructor(parent, v = 1, o = {}) {
    this.root = node(parent);
    this.root.scale.setScalar(o.s ?? 1);
    this.tilt = node(this.root);
    this.m = mat({ spec: 0.9, gloss: 70, rim: '#bfeee4', rimK: 0.5 });
    this.bod = PV.map((f, i) => {
      const q = mesh(this.tilt, f(), this.m);
      q.visible = false;
      return q;
    });
    this.em = mat({ glow: 1, tint: MINT });
    const E = [
      new Geo()
        .ring(0.115, 0.026, 24, 6, '#ffffff', at(0.425, 0.345, 0, 0, 0, Math.PI / 2 + 0.2), 2.4)
        .ball(0.02, 0.04, 0.04, '#ffffff', at(0.43, 0.35, 0), 3.2),
      new Geo()
        .ball(0.012, 0.05, 0.05, '#ffffff', at(0.396, 0.41, 0), 3.4)
        .ball(0.01, 0.018, 0.1, '#ffffff', at(0.394, 0.33, 0), 1.8),
      new Geo().ball(0.012, 0.013, 0.16, '#ffffff', at(0.392, 0.22, 0), 4.5),
      new Geo().ring(0.52, 0.007, 48, 5, '#ffffff', at(0, 0.05, 0, 0.35, 0, 0.2), 2.5),
      new Geo().ring(0.22, 0.004, 40, 5, '#ffffff', at(0, 0.1, 0, 0.3, 0, 0.2), 2.2),
    ];
    this.eye = E.map(g => {
      const q = mesh(this.tilt, g, this.em, { shadow: false });
      q.visible = false;
      return q;
    });
    this.yaw = -0.9;
    this.yawT = this.yaw;
    this.t = 3;
    this.pow = 1;
    this.powT = 1;
    this.k = 0;
    this.tiltT = 0;
    this.tl = 0;
    this.hopT = -1;
    this.set(v);
  }
  set(v) {
    this.v = v;
    this.bod.forEach((b, i) => (b.visible = i === v - 1));
    this.eye.forEach((b, i) => (b.visible = i === v - 1));
  }
  sing(i) {
    this.k = 1;
  }
  talk() {
    this.k = Math.max(this.k, 0.55);
  }
  hop() {
    this.hopT = 0;
  }
  update(dt, t) {
    this.t += dt;
    this.k = damp(this.k, 0, 7, dt);
    this.pow = damp(this.pow, this.powT, 3, dt);
    this.yaw = damp(this.yaw, this.yawT, 6, dt);
    this.tl = damp(this.tl, this.tiltT, 6, dt);
    let h = 0;
    if (this.hopT >= 0) {
      this.hopT += dt / 0.3;
      h = Math.sin(Math.min(1, this.hopT) * Math.PI) * 0.13;
      if (this.hopT >= 1) this.hopT = -1;
    }
    const fl = this.v >= 4 ? Math.sin(this.t * 1.6) * 0.06 + 0.1 : 0;
    this.root.rotation.y = this.yaw;
    this.tilt.rotation.set(this.tl, 0, this.k * 0.07);
    this.tilt.position.y = h + fl;
    const f = this.flick ? (Math.sin(this.t * 31) * Math.sin(this.t * 7.3) > this.flick ? 0.15 : 1) : 1;
    const g = (0.55 + this.k * 1.3) * this.pow * f;
    const c = rgb(MINT, g + 0.02);
    this.em.uniforms.uTint.value.set(c[0], c[1], c[2]);
  }
}
export const miniMachine = () =>
  new Geo()
    .lathe(
      [
        [0.01, -0.5],
        [0.2, -0.47],
        [0.34, -0.32],
        [0.39, -0.05],
        [0.35, 0.28],
        [0.22, 0.52],
        [0.01, 0.62],
      ],
      14,
      '#eef4f6',
    )
    .ball(0.03, 0.07, 0.07, MINT, at(0.36, 0.22, 0), 5, 8, 6);
export const miniCage = () => cageGeo({ n: 10, r: 0.02, seg: 3, d: 4, rs: 20 });

// many birds in many cages: seats are matrices, any bird can turn into a machine
export class Hall {
  constructor(parent, seats, o = {}) {
    this.n = seats.length;
    this.seats = seats;
    this.bm = mat({ rim: '#ffffff', rimK: 0.12, bob: o.bob ?? 0.05 });
    this.birds = crowd(parent, MESH.crowd, this.bm, this.n);
    this.cages = crowd(parent, miniCage(), mat({ tint: o.cage ?? '#c08a3c', metal: 1, spec: 0.5, gloss: 30 }), this.n);
    this.mm = mat({ spec: 0.6, gloss: 40 });
    this.mach = crowd(parent, miniMachine(), this.mm, this.n);
    this.is = new Uint8Array(this.n);
    const r = new Rng(o.seed ?? 5),
      M = new THREE.Matrix4();
    this.gone = new THREE.Matrix4().makeScale(0, 0, 0);
    this.bmx = [];
    const pal = o.pal ?? ['#cfd6da', '#b8a99a', '#a9b7c4', '#d9cbb2', '#9fb0a6', '#c9b8c6'];
    seats.forEach((s, i) => {
      this.cages.setMatrixAt(i, s.m);
      const b = new THREE.Matrix4().multiplyMatrices(s.m, at(0, PERCH + 0.53, 0, 0, (s.yaw ?? -Math.PI / 2) + r.r(-0.5, 0.5), 0));
      this.bmx.push(b);
      this.birds.setMatrixAt(i, b);
      this.mach.setMatrixAt(i, this.gone);
      const c = rgb(pal[r.i(pal.length)], r.r(0.75, 1.1));
      this.birds.instanceColor.setXYZ(i, c[0], c[1], c[2]);
      if (s.empty) {
        this.birds.setMatrixAt(i, this.gone);
        this.is[i] = 2;
      }
    });
  }
  turn(i) {
    if (this.is[i]) return;
    this.is[i] = 1;
    this.birds.setMatrixAt(i, this.gone);
    this.mach.setMatrixAt(i, this.bmx[i]);
    this.birds.instanceMatrix.needsUpdate = this.mach.instanceMatrix.needsUpdate = true;
  }
  left() {
    let n = 0;
    for (const x of this.is) if (!x) n++;
    return n;
  }
  hopAll(k) {
    this.jump = k;
  }
  update(dt) {
    this.jump = (this.jump ?? 0) * Math.exp(-1.2 * dt);
    this.bm.uniforms.uBob.value = 0.03 + this.jump * 0.35;
  }
}
export class Heron {
  constructor(parent) {
    this.root = node(parent);
    const m = (this.m = mat({ rim: '#dfeaf0', rimK: 0.3 }));
    mesh(this.root, MESH.heron, m);
    mesh(this.root, MESH.heronLegs, m);
    this.head = node(this.root, 0.31, 2.12, 0);
    mesh(this.head, MESH.heronHead, m);
    mesh(
      this.head,
      new Geo()
        .ring(0.058, 0.008, 20, 5, '#2a2320', at(0.1, 0.035, 0.1, Math.PI / 2, 0, 0.1))
        .ring(0.058, 0.008, 20, 5, '#2a2320', at(0.1, 0.035, -0.1, Math.PI / 2, 0, 0.1))
        .tube(
          [
            [0.15, 0.045, 0.07],
            [0.17, 0.055, 0],
            [0.15, 0.045, -0.07],
          ],
          0.007,
          5,
          '#2a2320',
        ),
      m,
    );
    mesh(
      this.root,
      new Geo()
        .slab(
          [
            [0, 0],
            [0.13, 0.07],
            [0.13, -0.07],
          ],
          0.03,
          '#a8453a',
          at(0.46, 1.42, 0, 0, Math.PI / 2, 0),
        )
        .slab(
          [
            [0, 0],
            [-0.13, 0.07],
            [-0.13, -0.07],
          ],
          0.03,
          '#a8453a',
          at(0.46, 1.42, 0, 0, Math.PI / 2, 0),
        ),
      m,
    );
    this.k = 0;
    this.t = 0;
  }
  talk() {
    this.k = 1;
  }
  update(dt) {
    this.t += dt;
    this.k = damp(this.k, 0, 5, dt);
    this.head.rotation.z = Math.sin(this.t * 0.8) * 0.04 - this.k * 0.14;
    this.head.rotation.y = Math.sin(this.t * 0.37) * 0.18;
  }
}
export class Goose {
  constructor(parent, m, ph = 0) {
    this.root = node(parent);
    this.b = mesh(this.root, MESH.goose, m);
    this.l = node(this.root, 0.12, 0.08, 0.12);
    this.r = node(this.root, 0.12, 0.08, -0.12);
    mesh(this.l, MESH.gwingL, m);
    mesh(this.r, MESH.gwingR, m);
    this.p = ph;
  }
  update(dt, k = 5.2) {
    this.p += dt * k;
    const f = Math.sin(this.p);
    this.l.rotation.x = -f * 0.62 - 0.12;
    this.r.rotation.x = f * 0.62 + 0.12;
    this.b.position.y = -f * 0.05;
  }
}
