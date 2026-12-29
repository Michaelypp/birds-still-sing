// 7. Graduation. The lift goes down, past everybody who went before.
import { V, Geo, at, mat, mesh, node, rad, ss, lerp, clamp, Rng, noise2, TAU, rockMat } from './engine.js';
import { Chapter } from './chapter.js';
import { NOTE, CTOP, PERCH } from './actors.js';
// A wall that goes round: after ROUND it begins again, and nobody sees where. This is the piece of it from y0 up
const ROUND = 60,
  LINES = 1.6;
export function rockWall(parent, y0, h, m, w = 16) {
  const g = new Geo(),
    nx = 26,
    ny = Math.round(h * 1.65),
    c0 = 0.06,
    c1 = 0.115;
  const loop = f => (x, y) => lerp(f(x, y), f(x, y - ROUND), ss(ROUND - 8, ROUND, y)),
    f = loop((x, y) => noise2(x * 0.55, y * 0.55) * 1.6 + noise2(x * 1.7, y * 1.7) * 0.5 + noise2(x * 4, y * 4) * 0.16),
    bend = loop((x, y) => noise2(x * 0.35, y * 0.3) * 1.5),
    stripe = loop((x, y) => 0.75 + 0.5 * noise2(3, y * 2.3));
  for (let j = 0; j <= ny; j++)
    for (let i = 0; i <= nx; i++) {
      const x = (i / nx - 0.5) * w,
        y = y0 + (j / ny) * h,
        e = 0.08,
        z = f(x, y),
        nX = -(f(x + e, y) - z) / e,
        nY = -(f(x, y + e) - z) / e,
        l = Math.hypot(nX, nY, 1),
        k = clamp(z * 0.5);
      // 55 lines to a round, every fifth one strong
      g.v(
        x,
        y - y0,
        z,
        nX / l,
        nY / l,
        1 / l,
        [lerp(c0, c1, k) * stripe(x, y), 1, 0],
        (y * 55) / ROUND / LINES + bend(x, y) + z * 0.35,
      );
    }
  for (let j = 0; j < ny; j++)
    for (let i = 0; i < nx; i++) {
      const a = j * (nx + 1) + i;
      g.quad(a, a + 1, a + nx + 2, a + nx + 1);
    }
  return mesh(parent, g, m, { shadow: false });
}
export class Shaft extends Chapter {
  build() {
    const { S, R } = this;
    this.dusk(0);
    S.bloom = 0.9;
    S.vig = 0.6;
    S.shSize = 8;
    S.drift = 0.1;
    this.world = node(R);
    const g = new Geo(),
      W = '#3a2c25'; // headframe
    for (const s of [-1, 1]) {
      g.tube(
        [
          [s * 4.6, -4, -1.2],
          [s * 0.9, 7.6, -1.2],
        ],
        0.16,
        8,
        W,
      ).tube(
        [
          [s * 4.6, -4, 1.6],
          [s * 0.9, 7.6, 0.4],
        ],
        0.16,
        8,
        W,
      );
      for (let k = 0; k < 4; k++) {
        const y = -2 + k * 2.4,
          x = lerp(4.6, 0.9, (y + 4) / 11.6);
        g.tube(
          [
            [s * x, y, -1.2],
            [s * x, y, 1.3],
          ],
          0.07,
          6,
          W,
        );
      }
    }
    for (let k = 1; k < 4; k++) {
      const y = 1.8 + k * 1.9,
        x = lerp(4.6, 0.9, (y + 4) / 11.6);
      g.tube(
        [
          [-x, y, -1.2],
          [x, y, -1.2],
        ],
        0.09,
        6,
        W,
      );
    }
    g.ring(0.75, 0.07, 32, 8, '#6b5443', at(0, 7.4, 0.1, Math.PI / 2, 0, 0));
    for (let k = 0; k < 6; k++) {
      const a = (k / 6) * TAU;
      g.tube(
        [
          [0, 7.4, 0.1],
          [Math.cos(a) * 0.75, 7.4 + Math.sin(a) * 0.75, 0.1],
        ],
        0.03,
        5,
        '#6b5443',
      );
    }
    g.lathe(
      [
        [4.05, -5.2],
        [4.05, -4.02],
        [4.25, -4.0],
        [34, -4.0],
      ],
      64,
      '#4a3b30',
    );
    mesh(this.world, g, mat({ spec: 0.15 }));
    this.hill = mesh(
      this.world,
      new Geo().slab(
        [
          [-40, 0],
          [-30, 4.5],
          [-21, 2.4],
          [-12, 6.4],
          [-3, 3.0],
          [8, 5.6],
          [17, 2.8],
          [27, 6.0],
          [40, 0],
        ],
        0.4,
        '#5a4338',
        at(0, -5, -26),
      ),
      mat({}),
      { shadow: false },
    );
    this.well = mesh(
      this.world,
      (() => {
        const q = new Geo(),
          N = 72,
          M = 60,
          st = 0;
        for (let j = 0; j <= M; j++)
          for (let i = 0; i <= N; i++) {
            const a = (i / N) * TAU,
              y = -4 - j * 1.5,
              r = 4.1 + noise2((i % N) * 0.5, j * 0.8) * 0.55,
              C = Math.cos(a),
              S2 = Math.sin(a),
              b = 0.6 + noise2(j * 1.7, 3) * 0.9;
            q.v(C * r, y, S2 * r, -C, 0.1, -S2, [0.1 * b, 1, 0], j * 0.8 + noise2((i % N) * 0.4, j * 0.5) * 1.2);
          }
        for (let j = 0; j < M; j++)
          for (let i = 0; i < N; i++) {
            const a = j * (N + 1) + i;
            q.quad(a, a + 1, a + N + 2, a + N + 1);
          }
        return q;
      })(),
      rockMat({ freq: 1.1, double: true }),
      { shadow: false },
    );
    this.cageAndBird({ yaw: -0.9 });
    this.bird.fade = this.bird.fadeT = 0.8;
    mesh(
      this.cage.root,
      new Geo().tube(
        [
          [0, CTOP, 0],
          [0, CTOP + 40, 0],
        ],
        0.022,
        5,
        '#8a7258',
      ),
      mat({}),
      { shadow: false },
    );
    this.caps = [];
    const cap = new Geo()
      .box(0.62, 0.05, 0.62, '#1b1d24', at(0, 0.12, 0), 0.015)
      .lathe(
        [
          [0.2, -0.02],
          [0.24, 0.12],
        ],
        14,
        '#1b1d24',
      )
      .tube(
        [
          [0, 0.15, 0],
          [0.3, 0.13, 0.3],
          [0.31, -0.12, 0.31],
        ],
        0.014,
        5,
        '#e0a83a',
      );
    const cg = cap.build(),
      cm = mat({ double: true });
    const r = new Rng(12);
    for (let i = 0; i < 16; i++) {
      const n = node(this.world, r.r(-7, 7), -6, r.r(-4, 2.5));
      mesh(n, cg, cm);
      n.v = 0;
      n.w = r.r(-3, 3);
      this.caps.push(n);
    }
    this.rm = rockMat({ freq: LINES, line: 1.0 });
    this.walls = [];
    for (let k = 0; k < 5; k++) {
      const w = node(R, 0, -100, -3.4);
      rockWall(w, (ROUND - 12 * k) % ROUND, 12, this.rm, 22);
      w.k = k;
      this.walls.push(w);
    }
    this.deep = 0;
    this.vy = 0;
    this.lay = [];
    this.si = 0;
    S.cut(0.9, 2.2, 13.5, 0.5, 1.9, 0, 33);
    this.au.start(this.G.content.music.shaft);
  }
  dusk(k) {
    const { S } = this;
    S.skyc('#7f9fce', '#ffb27a', '#a86a58', 1 - k * 0.55);
    S.sun([-0.6, 0.34, -0.55], '#ffb070', 2.2 * (1 - k), 0.9);
    S.amb('#b48f8a', '#6a4a42', lerp(0.85, 0.05, k));
    S.fog(k > 0.5 ? '#050404' : '#e09a78', 14, 60, k > 0.5 ? 0.9 : 0.75);
    S.light(0, 1.5, 3.4, 6, 12, '#ffe0c0', lerp(0.85, 0.1, k));
    S.light(1, 0, 1.7, 1.0, 5.5, '#ffb648', lerp(0.2, 0.62, k));
  }
  onNote(i) {
    if (this.canSing) {
      super.onNote(i);
      this.show();
    }
  }
  show() {
    for (const l of this.lay) {
      const d = Math.abs(l.y0 + this.deep - 1.6);
      if (d < 6.2)
        this.go(
          (function* () {
            yield d / 9;
            l.a = 1;
            l.hold = 2.2;
            l.min = 0.16;
          })(),
        );
    }
  }
  tick(dt, t) {
    for (const c of this.caps) {
      if (!c.on) continue;
      c.v -= 5.2 * dt;
      if (c.v < -1.5) c.v = -1.5;
      c.position.y += c.v * dt;
      c.rotation.x += c.w * dt;
      c.rotation.z += c.w * 0.7 * dt;
      c.position.x += Math.sin(t + c.w) * 0.3 * dt;
    }
    this.deep += this.vy * dt;
    this.world.position.y = this.deep;
    if (this.vy > 0.1 && Math.random() < dt * 6) this.cage.kick((Math.random() - 0.5) * 0.02);
    for (const w of this.walls) {
      let y = -18.4 - w.k * 12 + this.deep;
      while (this.deep > 8 && y > 14) y -= ROUND;
      w.position.y = y;
    }
    for (const l of this.lay) {
      l.hold -= dt;
      if (l.hold < 0) l.a = Math.max(l.min ?? 0, l.a - dt * 0.7);
      l.tag.a = l.a;
    }
    if (this.canSing && this.inp.acted()) {
      const s = this.G.save.song || this.G.content.songs.default,
        n = s[this.si++ % s.length] - 1;
      this.onNote(n);
    }
  }
  *cutTo(f) {
    const S = this.S;
    this.ease(0.3, k => (S.expo = 1 - k));
    yield 0.34;
    f();
    this.ease(0.5, k => (S.expo = k));
    yield 0.1;
  }
  *run() {
    const { ui, G, bird, au } = this;
    yield 0.4;
    [
      [0, 0],
      [2, 0.14],
      [3, 0.28],
      [4, 0.42],
      [2, 0.62],
      [4, 0.62],
      [0, 0.62, 1],
    ].forEach(([i, at, o]) => au.note('flock', i, { v: 0.8, at, o: o ?? 0 }));
    this.caps.forEach((c, i) => {
      c.on = true;
      c.v = 7.5 + (i % 5) * 0.9;
      c.position.y = -5;
    });
    for (let i = 0; i < 60; i++)
      this.fx.spark(
        -7 + Math.random() * 14,
        7 + Math.random() * 3,
        -2 + Math.random() * 4,
        0,
        -0.8,
        0,
        0.07,
        ['#ffcf5a', '#ff7a5a', '#7ad0ff', '#ffffff'][i % 4],
        0.8,
        5,
        { sway: 1.2, drag: 0.1 },
      );
    const b = ui.tag(`<b>${ui.T('g1')}</b>`, V(0, 5.0, 1), 'price');
    b.el.style.fontSize = 'calc(var(--u)*27)';
    yield 3.6;
    yield* ui.say('g2');
    yield 0.3;
    const s = ui.tag(ui.T('g3'), () => this.cage.root.localToWorld(V(0, 2.75, 1.4)), 'num');
    s.el.style.cssText += 'width:auto;border-radius:.4em;padding:.55em .9em;height:auto;';
    au.play('lift', { v: 1 });
    this.S.shake = 0.5;
    this.cage.kick(0.08);
    yield 1.1;
    b.off();
    // down
    this.ease(2.4, k => (this.vy = k * 3.1));
    this.ease(4.6, k => this.dusk(k));
    this.S.to(0.55, 2.6, 9.5, 0.3, 1.6, 0, 36, 0.8);
    au.play('lift', { v: 0.7, rate: 0.8 });
    yield 1.5;
    yield* this.cutTo(() => {
      s.off();
      this.S.cut(2.3, -6.2, 1.5, 1.15, 8, -0.1, 66);
      this.S.drift = 0.05;
    });
    yield 0.4;
    yield* ui.say('g4');
    yield 1.2;
    yield* this.cutTo(() => {
      this.well.visible = false;
      this.S.cut(0.6, 1.9, 12.4, 0.4, 1.7, 0, 33);
      this.S.drift = 0.1;
    });
    yield 0.5;
    ui.hint('g5', { beat: 1 });
    this.canSing = true;
    G.free = true;
    s.off();
    // a wall of names, left and right, large and small. The last one stands alone
    const L = G.content.strata,
      gap = G.num.shaftGap,
      tall = this.S.cam.aspect < 1,
      N = L.length - 1,
      col = [
        [5.0, 34],
        [3.9, 23],
        [5.9, 27],
        [4.5, 30],
      ];
    this.vy = 3.1;
    const y = -this.deep - 5.5;
    L.forEach((l, i) => {
      const [cx, size] = i === N ? [3.9, 64] : col[(i >> 1) % 4],
        x = i % 2 ? cx : -cx,
        y0 = y - i * gap - (i === N ? 3 : 0),
        o = { y0, a: 0, hold: 0 };
      o.tag = ui.tag(ui.L(l), () => V(x * (tall ? 1 : Math.min(1, this.S.cam.aspect / 1.55)), y0 + this.deep, -1.6), 'lay', {
        a: 0,
      });
      o.tag.el.style.fontSize = `calc(var(--u)*${tall ? size * 0.76 : size})`;
      this.lay.push(o);
    });
    const end = -this.lay[N].y0 + 0.55;
    let told = 0,
      idle = 0;
    while (this.deep < end) {
      idle += G.dt;
      if (this.lay.some(l => l.a > 0.5)) {
        idle = 0;
        if (!told) {
          told = 1;
          ui.hint(null);
        }
      }
      if (idle > 6) {
        ui.hint('g5', { beat: 1 });
        told = 0;
        idle = 0;
      }
      if (Math.random() < G.dt * 0.5) au.play('lift', { v: 0.12, rate: 1.3 });
      yield null;
    }
    ui.hint(null);
    // here the lift stops for a moment
    const last = this.lay[N];
    last.a = 1;
    last.hold = 5;
    this.canSing = false;
    G.free = false;
    this.ease(0.7, k => (this.vy = 3.1 * (1 - k)));
    yield 0.5;
    au.play('lift', { v: 0.6, rate: 0.75 });
    this.cage.kick(0.04);
    bird.lookAt(0.7, 0.05);
    yield 2.9;
    bird.lookAt(0, 0);
    this.ease(1.4, k => (this.vy = 3.1 * k));
    yield 1.6;
    yield* ui.say('g6');
    yield* ui.say('g7');
    yield* ui.say('g8', { hold: 2.6 });
    this.ease(1.2, k => (this.vy = 3.1 * (1 - k)));
    yield 1.2;
    au.play('lift', { v: 1, rate: 0.7 });
    this.S.shake = 0.7;
    this.cage.kick(0.05);
    yield 1.0;
  }
}
