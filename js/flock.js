// Pigeons that go round over the roofs. Others are free to fly, that is all they are here for
import { at, MESH, mat, crowd, Rng } from './engine.js';
export class Flock {
  // c: the middle, r: how far they go out in x, y and z
  constructor(parent, n, c, r, o = {}) {
    this.c = c;
    this.r = r;
    this.k = o.k ?? 1; // 0: nobody is out
    this.s = o.s ?? 0.62;
    this.speed = o.speed ?? 0.3;
    const g = new Rng(o.seed ?? 6);
    this.b = Array.from({ length: n }, () => ({
      a: g.r(-0.42, 0.42),
      x: g.r(-1.1, 1.1),
      y: g.r(-0.8, 0.8),
      z: g.r(-1.2, 1.2),
      w: g.r(7.5, 10),
      p: g.r(0, 6),
    }));
    this.m = crowd(parent, MESH.pigeon, mat({ tint: o.tint }), n);
  }
  update(dt, t) {
    this.b.forEach((b, i) => {
      const a = t * this.speed + b.a,
        glide = Math.sin(t * 0.7 + b.p) > 0.55,
        s = this.k * this.s;
      this.m.setMatrixAt(
        i,
        at(
          this.c[0] + Math.cos(a) * this.r[0] + b.x,
          this.c[1] + Math.sin(a * 2 + 0.6) * this.r[1] + b.y,
          this.c[2] + Math.sin(a) * this.r[2] + b.z,
          0,
          Math.atan2(-Math.cos(a) * this.r[2], -Math.sin(a) * this.r[0]),
          0,
          s,
          s * (glide ? 0.5 : Math.sin(t * b.w + b.p)),
          s,
        ),
      );
    });
    this.m.instanceMatrix.needsUpdate = true;
  }
}
