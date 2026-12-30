// The mine as a map: tunnels and halls joined softly together, turned into one relief of rock
import { THREE, Geo, at, mesh, rockMat, ss, lerp, clamp, noise2 } from './engine.js';
const smin = (a, b, k) => {
  const h = clamp(0.5 + (0.5 * (b - a)) / k);
  return lerp(b, a, h) - k * h * (1 - h);
};
export class Cave {
  // T: [ax, ay, bx, by, ra, rb]  E: [x, y, rx, ry]
  constructor(T, E, box) {
    this.T = T;
    this.E = E;
    [this.x0, this.y0, this.x1, this.y1] = box;
  }
  // below zero is air
  d(x, y) {
    let d = 1e9;
    for (const t of this.T) {
      const bx = t[2] - t[0],
        by = t[3] - t[1],
        k = clamp(((x - t[0]) * bx + (y - t[1]) * by) / (bx * bx + by * by));
      d = smin(d, Math.hypot(x - t[0] - bx * k, y - t[1] - by * k) - lerp(t[4], t[5], k), 2.2);
    }
    for (const e of this.E) {
      const ux = (x - e[0]) / e[2],
        uy = (y - e[1]) / e[3],
        l = Math.hypot(ux, uy),
        g = Math.hypot(ux / e[2], uy / e[3]) || 1e-6;
      d = smin(d, l < 0.05 ? -Math.min(e[2], e[3]) * (1 - l) : (l * (l - 1)) / g, 2.6);
    }
    return d + (noise2(x * 0.33 + 5, y * 0.33) - 0.5) * 1.9 + (noise2(x * 1.1, y * 1.1 + 40) - 0.5) * 0.7;
  }
  grad(x, y) {
    const e = 0.12,
      a = this.d(x + e, y) - this.d(x - e, y),
      b = this.d(x, y + e) - this.d(x, y - e),
      l = Math.hypot(a, b) || 1;
    return [a / l, b / l];
  }
  floor(x, y) {
    for (let k = 0; k < 200; k++) {
      if (this.d(x, y) > -0.02) return y;
      y -= 0.1;
    }
    return y;
  }
  build(parent, step = 0.5, cliff = false, fade = false) {
    const nx = Math.round((this.x1 - this.x0) / step),
      ny = Math.round((this.y1 - this.y0) / step),
      W = nx + 1,
      D = new Float32Array(W * (ny + 1)),
      Z = new Float32Array(W * (ny + 1)),
      X = new Float32Array(W * (ny + 1)),
      Y = new Float32Array(W * (ny + 1)),
      E = new Float32Array(W * (ny + 1)),
      g = new Geo(),
      G1 = new Float32Array(W * (ny + 1));
    for (let j = 0; j <= ny; j++)
      for (let i = 0; i <= nx; i++) {
        let x = this.x0 + i * step,
          y = this.y0 + j * step,
          d = (D[j * W + i] = this.d(x, y));
        // the edge of a cliff is seen against the sky: its points move onto one smooth line
        if (cliff && d < -0.4 && d > -1.7) {
          const [a, b] = this.grad(x, y);
          x -= a * (0.4 + d);
          y -= b * (0.4 + d);
          d = -0.4;
        }
        X[j * W + i] = x;
        Y[j * W + i] = y;
        E[j * W + i] = d;
        const n = noise2(x * 0.42 + 9, y * 0.42 + 2) * 1.5 + noise2(x * 1.3, y * 1.3 + 7) * 0.55,
          back = -3.0 - ss(0, 3.2, -d) * 2.2 + n * 0.9,
          front = 1.9 + Math.min(d * 0.28, 1.6) + n * 0.5;
        Z[j * W + i] = lerp(back, front, ss(-0.55, 0.75, d));
      }
    for (let j = 0; j <= ny; j++)
      for (let i = 0; i <= nx; i++) {
        const k = j * W + i,
          z = Z[k],
          zx = (Z[k + (i < nx ? 1 : 0)] - Z[k - (i > 0 ? 1 : 0)]) / (2 * step),
          zy = (Z[k + (j < ny ? W : 0)] - Z[k - (j > 0 ? W : 0)]) / (2 * step),
          l = Math.hypot(zx, zy, 1),
          x = X[k],
          y = Y[k],
          b = 0.55 + 0.6 * noise2(x * 0.8, y * 0.8 + 3);
        const f = (G1[k] = fade ? 1 - ss(this.x1 - 13, this.x1 - 3, x + (noise2(x * 0.45, y * 0.45 + 70) - 0.5) * 9) : 1),
          e = clamp(E[k] * 0.25 + 0.5, 0.02, 0.98);
        g.v(
          x,
          y,
          z,
          -zx / l,
          -zy / l,
          1 / l,
          [0.085 * b * f, (1 - ss(-0.1, 0.5, E[k])) * f, e],
          z * 0.62 + E[k] * 0.22 + noise2(x * 0.2, y * 0.2 + 11) * 1.2,
        );
      }
    for (let j = 0; j < ny; j++)
      for (let i = 0; i < nx; i++) {
        const a = j * W + i;
        if (fade && G1[a] + G1[a + 1] + G1[a + W] + G1[a + W + 1] < 0.08) continue;
        if (D[a] > 4.5 && D[a + 1] > 4.5 && D[a + W] > 4.5 && D[a + W + 1] > 4.5) continue;
        if (cliff && Math.min(D[a], D[a + 1], D[a + W], D[a + W + 1]) < -1.3) continue;
        g.quad(a, a + 1, a + W + 1, a + W);
      }
    this.mw = Math.ceil((this.x1 - this.x0) / 0.5);
    this.mh = Math.ceil((this.y1 - this.y0) / 0.5);
    this.mem = new Uint8Array(this.mw * this.mh);
    this.tex = new THREE.DataTexture(this.mem, this.mw, this.mh, THREE.RedFormat);
    this.tex.minFilter = this.tex.magFilter = THREE.LinearFilter;
    this.tex.unpackAlignment = 1;
    this.tex.needsUpdate = true;
    this.m = rockMat({ mem: this.tex, freq: 1.9, line: 1.0 });
    this.m.uniforms.uMemR.value.set(this.x0, this.y0, this.x1 - this.x0, this.y1 - this.y0);
    this.dc = 0;
    return mesh(parent, g, this.m, { shadow: false, always: true });
  }
  // where the rock begins, coming from the right
  edge(y, x = 12) {
    for (let k = 0; k < 400; k++) {
      if (this.d(x, y) > -0.05) return x;
      x -= 0.1;
    }
    return x;
  }
  // what a ring has touched is remembered
  remember(x, y, r0, r1, k) {
    const s = 0.5,
      v = clamp(k) * 255;
    for (let j = Math.max(0, Math.floor((y - r1 - this.y0) / s)); j <= Math.min(this.mh - 1, (y + r1 - this.y0) / s); j++)
      for (let i = Math.max(0, Math.floor((x - r1 - this.x0) / s)); i <= Math.min(this.mw - 1, (x + r1 - this.x0) / s); i++) {
        const q = Math.hypot(this.x0 + (i + 0.5) * s - x, this.y0 + (j + 0.5) * s - y);
        if (q < r0 || q > r1) continue;
        const n = j * this.mw + i;
        if (this.mem[n] < v) this.mem[n] = v;
      }
    this.dirty = true;
  }
  update(dt) {
    this.dc += dt;
    if (this.dc > 0.12) {
      const f = Math.exp(-this.dc * 0.33);
      this.dc = 0;
      for (let i = 0; i < this.mem.length; i++) {
        const v = this.mem[i];
        if (v > 30) this.mem[i] = Math.max(30, v * f);
      }
      this.dirty = true;
    }
    if (this.dirty) {
      this.tex.needsUpdate = true;
      this.dirty = false;
    }
  }
  ledge(parent, x, y, w = 2.4) {
    const g = new Geo().box(w, 0.55, 2.6, [0.12, 1, 0], at(x, y - 0.28, -0.9, 0, 0, (noise2(x, y) - 0.5) * 0.12), 0.16);
    for (let i = 0; i < g.c.length / 4; i++) g.c[i * 4 + 3] = g.p[i * 3 + 1] * 1.4 + g.p[i * 3 + 2] * 0.5;
    return mesh(parent, g, this.m, { shadow: false });
  }
}
