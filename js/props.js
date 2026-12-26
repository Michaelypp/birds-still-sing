// Things that stand around
import { Geo, at, mat, mesh, node, rad, Rng, TAU } from './engine.js';
import { soft } from './actors.js';
export function pot(g, m, c = '#b5593a', r = 0.34, h = 0.5) {
  return g.lathe(
    soft(
      [
        [0.01, 0],
        [r * 0.7, 0],
        [r * 0.76, 0.03],
        [r * 0.95, h * 0.82],
        [r * 1.06, h * 0.84],
        [r * 1.06, h],
        [r * 0.92, h],
        [r * 0.88, h * 0.9],
        [0.01, h * 0.88],
      ],
      3,
    ),
    22,
    c,
    m,
  );
}
export function blade(g, m, len, w, c, bend = 0.25) {
  const n = 7,
    st = g.p.length;
  const poly = [];
  for (let i = 0; i <= n; i++) {
    const t = i / n;
    poly.push([w * Math.sin(Math.PI * Math.min(1, t * 0.62 + 0.3)) * (1 - t * t * 0.9) + bend * t * t * len, t * len]);
  }
  for (let i = n; i >= 0; i--) {
    const t = i / n;
    poly.push([-w * Math.sin(Math.PI * Math.min(1, t * 0.62 + 0.3)) * (1 - t * t * 0.9) + bend * t * t * len, t * len]);
  }
  return g.slab(poly, 0.025, c, m);
}
export function leaf(g, m, s, c) {
  return g.slab(
    [
      [0, 0],
      [0.3 * s, 0.16 * s],
      [0.38 * s, 0.42 * s],
      [0.2 * s, 0.74 * s],
      [0, 1.0 * s],
      [-0.2 * s, 0.74 * s],
      [-0.38 * s, 0.42 * s],
      [-0.3 * s, 0.16 * s],
    ],
    0.02,
    c,
    m,
  );
}
export function city(parent, o = {}) {
  const g = new Geo(),
    r = new Rng(o.seed ?? 3),
    w = o.win ?? '#ffe6b0',
    body = o.body ?? ['#c98f6a', '#b9805f', '#d6a27a', '#a87460'];
  for (let i = 0; i < (o.n ?? 16); i++) {
    const W = r.r(3, 6),
      H = r.r(6, 17) * (o.h ?? 1),
      z = -r.r(18, 42),
      x = (i / (o.n ?? 16) - 0.5) * 62 + r.r(-2, 2),
      y0 = o.y ?? -12;
    g.box(W, H, 3, body[r.i(body.length)], at(x, y0 + H / 2, z), 0.02);
    const nx = Math.floor(W / 0.8),
      ny = Math.floor(H / 1.15);
    for (let a = 0; a < nx; a++)
      for (let b = 0; b < ny; b++) {
        if (r.f() > (o.lit ?? 0.55)) continue;
        g.plane(0.34, 0.52, w, at(x + (a - (nx - 1) / 2) * 0.8, y0 + 0.9 + b * 1.15, z + 1.52), o.glow ?? 0.0);
      }
    if (r.f() > 0.5) g.box(W * 0.3, 0.9, 1.2, body[0], at(x, y0 + H + 0.4, z), 0.02);
  }
  return mesh(parent, g, mat({ glow: 1 }), { shadow: false });
}
// the blue and white tracksuit every pupil in China has worn
export function jacket(g, m) {
  const B = '#2f6fae',
    W = '#f3efe4';
  g.slab(
    [
      [-0.62, 0],
      [0.62, 0],
      [0.66, 1.05],
      [-0.66, 1.05],
    ],
    0.1,
    W,
    m,
  );
  g.slab(
    [
      [-0.66, 1.02],
      [0.66, 1.02],
      [0.62, 1.55],
      [0.26, 1.72],
      [-0.26, 1.72],
      [-0.62, 1.55],
    ],
    0.11,
    B,
    m,
  );
  for (const s of [1, -1]) {
    const q = [
      [0.6 * s, 1.56],
      [0.92 * s, 1.3],
      [1.04 * s, 0.22],
      [0.76 * s, 0.18],
      [0.64 * s, 1.02],
    ];
    g.slab(s > 0 ? q.reverse() : q, 0.1, B, m);
    g.slab(
      s > 0
        ? [
            [0.71 * s, 0.6],
            [0.755 * s, 0.6],
            [0.82 * s, 1.35],
            [0.78 * s, 1.36],
          ].reverse()
        : [
            [0.71 * s, 0.6],
            [0.755 * s, 0.6],
            [0.82 * s, 1.35],
            [0.78 * s, 1.36],
          ],
      0.115,
      W,
      m,
    );
  }
  g.box(0.02, 1.6, 0.02, '#c7c2b4', m.clone().multiply(at(0, 0.82, 0.06)), 0.005);
  g.slab(
    [
      [-0.24, 1.7],
      [0.24, 1.7],
      [0.17, 1.86],
      [-0.17, 1.86],
    ],
    0.13,
    W,
    m,
  );
  g.box(0.62, 0.07, 0.02, B, m.clone().multiply(at(0, 0.42, 0.055)), 0.005);
  return g;
}
export function towel(g, m, a, b) {
  g.slab(
    [
      [-0.4, 0],
      [0.4, 0],
      [0.4, 1.3],
      [-0.4, 1.3],
    ],
    0.04,
    a,
    m,
  );
  for (const y of [0.12, 0.24, 1.0]) g.box(0.81, 0.05, 0.05, b, m.clone().multiply(at(0, y, 0)), 0.005);
  return g;
}
export function mug(g, m, c = '#f5f1e6', rim = '#2f6fae') {
  g.lathe(
    [
      [0.01, 0],
      [0.25, 0],
      [0.27, 0.02],
      [0.27, 0.5],
      [0.29, 0.53, rim],
      [0.27, 0.54, rim],
      [0.245, 0.5],
      [0.24, 0.06],
      [0.01, 0.05],
    ],
    26,
    c,
    m,
  );
  g.tube(
    [
      [0.26, 0.42, 0],
      [0.4, 0.4, 0],
      [0.43, 0.28, 0],
      [0.38, 0.16, 0],
      [0.26, 0.13, 0],
    ],
    0.028,
    7,
    c,
    m,
  );
  return g;
}
