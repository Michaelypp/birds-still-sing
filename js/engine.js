// The small engine under the game: geometry, one shader for everything, shadows, bloom, light that spreads when somebody sings.
// The Unity project has the same pieces under the same names (Geo, Env, Fx, Co), so a change here is easy to carry over.
import * as THREE from '../lib/three.module.min.js';
export { THREE };
export const V = (x, y, z) => new THREE.Vector3(x, y, z);
export const clamp = (x, a = 0, b = 1) => (x < a ? a : x > b ? b : x);
export const lerp = (a, b, t) => a + (b - a) * t;
export const ss = (a, b, x) => {
  const t = clamp((x - a) / (b - a));
  return t * t * (3 - 2 * t);
};
export const damp = (a, b, k, dt) => lerp(a, b, 1 - Math.exp(-k * dt));
export const TAU = Math.PI * 2,
  rad = d => (d * Math.PI) / 180;
export class Rng {
  constructor(s) {
    this.s = s | 0;
  }
  f() {
    this.s = (this.s + 0x6d2b79f5) | 0;
    let t = Math.imul(this.s ^ (this.s >>> 15), 1 | this.s);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  }
  r(a, b) {
    return a + (b - a) * this.f();
  }
  i(n) {
    return Math.floor(this.f() * n);
  }
}
export function hash2(x, y) {
  let h = (Math.imul(x, 374761393) + Math.imul(y, 668265263)) | 0;
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
}
export function noise2(x, y) {
  const i = Math.floor(x),
    j = Math.floor(y),
    u = x - i,
    v = y - j,
    a = u * u * (3 - 2 * u),
    b = v * v * (3 - 2 * v);
  return lerp(lerp(hash2(i, j), hash2(i + 1, j), a), lerp(hash2(i, j + 1), hash2(i + 1, j + 1), a), b);
}
export const fbm = (x, y) => noise2(x, y) * 0.55 + noise2(x * 2.1 + 7, y * 2.1 + 3) * 0.3 + noise2(x * 4.3 + 1, y * 4.3 + 9) * 0.15;
const s2l = c => (c <= 0.04045 ? c / 12.92 : Math.pow((c + 0.055) / 1.055, 2.4));
export function rgb(h, k = 1) {
  if (Array.isArray(h)) return [h[0] * k, h[1] * k, h[2] * k];
  const n = typeof h === 'number' ? h : parseInt(h.slice(1), 16);
  return [s2l(((n >> 16) & 255) / 255) * k, s2l(((n >> 8) & 255) / 255) * k, s2l((n & 255) / 255) * k];
}
export const col3 = (h, k = 1) => {
  const c = rgb(h, k);
  return V(c[0], c[1], c[2]);
};

// ------------------------------------------------------------------ geometry
const _m = new THREE.Matrix4(),
  _q = new THREE.Quaternion(),
  _e = new THREE.Euler(),
  _v = V(0, 0, 0),
  _n = V(0, 0, 0);
export function at(x = 0, y = 0, z = 0, rx = 0, ry = 0, rz = 0, sx = 1, sy = sx, sz = sx) {
  return new THREE.Matrix4().compose(V(x, y, z), new THREE.Quaternion().setFromEuler(new THREE.Euler(rx, ry, rz)), V(sx, sy, sz));
}
export class Geo {
  constructor() {
    this.p = [];
    this.n = [];
    this.c = [];
    this.i = [];
  }
  v(x, y, z, nx, ny, nz, c, g, m) {
    if (m) {
      _v.set(x, y, z).applyMatrix4(m);
      _n.set(nx, ny, nz).transformDirection(m);
      this.p.push(_v.x, _v.y, _v.z);
      this.n.push(_n.x, _n.y, _n.z);
    } else {
      this.p.push(x, y, z);
      this.n.push(nx, ny, nz);
    }
    this.c.push(c[0], c[1], c[2], g || 0);
    return this.p.length / 3 - 1;
  }
  quad(a, b, c, d) {
    this.i.push(a, b, c, a, c, d);
  }
  // a box with softened edges: every face is inset, the bevel takes the light
  box(w, h, d, col, m, b = 0.04, g = 0) {
    const c = rgb(col),
      W = w / 2,
      H = h / 2,
      D = d / 2;
    b = Math.min(b, W * 0.9, H * 0.9, D * 0.9);
    const F = [
        [0, 1, 2, 1],
        [0, 1, 2, -1],
        [1, 2, 0, 1],
        [1, 2, 0, -1],
        [2, 0, 1, 1],
        [2, 0, 1, -1],
      ],
      S = [W, H, D];
    const id = {},
      key = (x, y, z, f) => x + ',' + y + ',' + z + ',' + f;
    for (const [u, v, a, s] of F) {
      const n = [0, 0, 0];
      n[a] = s;
      const q = [];
      for (const [i, j] of [
        [-1, -1],
        [1, -1],
        [1, 1],
        [-1, 1],
      ]) {
        const p = [0, 0, 0];
        p[u] = i * (S[u] - b);
        p[v] = j * (S[v] - b);
        p[a] = s * S[a];
        const k = this.v(p[0], p[1], p[2], n[0], n[1], n[2], c, g, m);
        const sg = [0, 0, 0];
        sg[u] = i;
        sg[v] = j;
        sg[a] = s;
        id[key(sg[0], sg[1], sg[2], a)] = k;
        q.push(k);
      }
      s > 0 ? this.quad(q[0], q[1], q[2], q[3]) : this.quad(q[0], q[3], q[2], q[1]);
    }
    if (b > 0.0001)
      for (const [a, o, e] of [
        [0, 1, 2],
        [1, 2, 0],
        [2, 0, 1],
      ])
        for (const s of [-1, 1])
          for (const t of [-1, 1]) {
            const P = (x, f) => {
              const g3 = [0, 0, 0];
              g3[a] = s;
              g3[o] = t;
              g3[e] = x;
              return id[key(g3[0], g3[1], g3[2], f)];
            };
            const q = [P(-1, a), P(1, a), P(1, o), P(-1, o)];
            s * t > 0 ? this.quad(q[0], q[3], q[2], q[1]) : this.quad(q[0], q[1], q[2], q[3]);
          }
    if (b > 0.0001)
      for (const x of [-1, 1])
        for (const y of [-1, 1])
          for (const z of [-1, 1]) {
            const q = [id[key(x, y, z, 0)], id[key(x, y, z, 1)], id[key(x, y, z, 2)]];
            x * y * z > 0 ? this.i.push(q[0], q[1], q[2]) : this.i.push(q[0], q[2], q[1]);
          }
    return this;
  }
  // profile turned round the y axis: [[r, y], ...] from bottom to top
  lathe(prof, seg, col, m, g = 0) {
    const c0 = rgb(col),
      st = this.p.length / 3,
      N = prof.length;
    for (let k = 0; k < N; k++) {
      const a = prof[Math.max(0, k - 1)],
        b = prof[Math.min(N - 1, k + 1)],
        dx = b[0] - a[0],
        dy = b[1] - a[1],
        l = Math.hypot(dx, dy) || 1,
        c = prof[k][2] ? rgb(prof[k][2]) : c0,
        gl = prof[k][3] ?? g;
      for (let s = 0; s <= seg; s++) {
        const t = (s / seg) * TAU,
          C = Math.cos(t),
          S = Math.sin(t);
        this.v(prof[k][0] * C, prof[k][1], prof[k][0] * S, (dy / l) * C, -dx / l, (dy / l) * S, c, gl, m);
      }
    }
    for (let k = 0; k < N - 1; k++)
      for (let s = 0; s < seg; s++) {
        const a = st + k * (seg + 1) + s,
          b = a + 1,
          c = a + seg + 1,
          d = c + 1;
        this.i.push(a, c, b, b, c, d);
      }
    return this;
  }
  cyl(r0, r1, h, seg, col, m, g = 0) {
    const e = 1e-4;
    return this.lathe(
      [
        [e, 0],
        [r0, 0],
      ],
      seg,
      col,
      m,
      g,
    )
      .lathe(
        [
          [r0, 0],
          [r1, h],
        ],
        seg,
        col,
        m,
        g,
      )
      .lathe(
        [
          [r1, h],
          [e, h],
        ],
        seg,
        col,
        m,
        g,
      );
  }
  ball(rx, ry, rz, col, m, g = 0, su = 18, sv = 12) {
    const c = rgb(col),
      st = this.p.length / 3;
    for (let j = 0; j <= sv; j++)
      for (let i = 0; i <= su; i++) {
        const a = (i / su) * TAU,
          b = (j / sv) * Math.PI - Math.PI / 2,
          x = Math.cos(b) * Math.cos(a),
          y = Math.sin(b),
          z = Math.cos(b) * Math.sin(a),
          l = Math.hypot(x / rx, y / ry, z / rz);
        this.v(x * rx, y * ry, z * rz, x / rx / l, y / ry / l, z / rz / l, c, g, m);
      }
    for (let j = 0; j < sv; j++)
      for (let i = 0; i < su; i++) {
        const a = st + j * (su + 1) + i,
          b = a + 1,
          c2 = a + su + 1,
          d = c2 + 1;
        this.i.push(a, c2, b, b, c2, d);
      }
    return this;
  }
  // tube along points
  tube(pts, r, seg, col, m, closed = false, g = 0) {
    const c = rgb(col),
      st = this.p.length / 3,
      N = pts.length,
      up = V(0, 0, 1),
      T = V(0, 0, 0),
      A = V(0, 0, 0),
      B = V(0, 0, 0);
    let pa = null;
    for (let k = 0; k < N; k++) {
      const a = pts[closed ? (k + N - 1) % N : Math.max(0, k - 1)],
        b = pts[closed ? (k + 1) % N : Math.min(N - 1, k + 1)];
      T.set(b[0] - a[0], b[1] - a[1], b[2] - a[2]).normalize();
      if (!pa) {
        A.crossVectors(T, Math.abs(T.z) > 0.9 ? V(0, 1, 0) : up).normalize();
        pa = A.clone();
      } else {
        A.copy(pa).addScaledVector(T, -pa.dot(T)).normalize();
        pa.copy(A);
      }
      B.crossVectors(T, A);
      const rr = typeof r === 'function' ? r(k / (N - 1)) : r;
      for (let s = 0; s <= seg; s++) {
        const t = (s / seg) * TAU,
          C = Math.cos(t),
          S = Math.sin(t),
          x = A.x * C + B.x * S,
          y = A.y * C + B.y * S,
          z = A.z * C + B.z * S;
        this.v(pts[k][0] + x * rr, pts[k][1] + y * rr, pts[k][2] + z * rr, x, y, z, c, g, m);
      }
    }
    const M = closed ? N : N - 1;
    for (let k = 0; k < M; k++)
      for (let s = 0; s < seg; s++) {
        const a = st + k * (seg + 1) + s,
          b = a + 1,
          c2 = st + ((k + 1) % N) * (seg + 1) + s,
          d = c2 + 1;
        this.i.push(a, b, c2, b, d, c2);
      }
    return this;
  }
  ring(R, r, seg, sr, col, m, g = 0) {
    const p = [];
    for (let i = 0; i < seg; i++) {
      const a = (i / seg) * TAU;
      p.push([Math.cos(a) * R, 0, Math.sin(a) * R]);
    }
    return this.tube(p, r, sr, col, m, true, g);
  }
  // a sheet, seen from both sides when the material is double
  plane(w, h, col, m, g = 0, nx = 1, ny = 1, f = null) {
    const st = this.p.length / 3,
      base = rgb(col);
    for (let j = 0; j <= ny; j++)
      for (let i = 0; i <= nx; i++) {
        const x = (i / nx - 0.5) * w,
          y = (j / ny - 0.5) * h,
          q = f ? f(x, y, i / nx, j / ny) : null;
        this.v(x, y, q ? q.z || 0 : 0, 0, 0, 1, q && q.c ? rgb(q.c) : base, q && q.g != null ? q.g : g, m);
      }
    for (let j = 0; j < ny; j++)
      for (let i = 0; i < nx; i++) {
        const a = st + j * (nx + 1) + i;
        this.quad(a, a + 1, a + nx + 2, a + nx + 1);
      }
    return this;
  }
  // a flat outline pushed out in z
  slab(poly, d, col, m, g = 0) {
    const c = rgb(col),
      n = poly.length,
      f = THREE.ShapeUtils.triangulateShape(
        poly.map(p => new THREE.Vector2(p[0], p[1])),
        [],
      );
    for (const s of [1, -1]) {
      const st = this.p.length / 3;
      for (const p of poly) this.v(p[0], p[1], (s * d) / 2, 0, 0, s, c, g, m);
      for (const t of f) s > 0 ? this.i.push(st + t[0], st + t[1], st + t[2]) : this.i.push(st + t[0], st + t[2], st + t[1]);
    }
    for (let i = 0; i < n; i++) {
      const a = poly[i],
        b = poly[(i + 1) % n],
        dx = b[0] - a[0],
        dy = b[1] - a[1],
        l = Math.hypot(dx, dy) || 1,
        q = [
          this.v(a[0], a[1], -d / 2, dy / l, -dx / l, 0, c, g, m),
          this.v(b[0], b[1], -d / 2, dy / l, -dx / l, 0, c, g, m),
          this.v(b[0], b[1], d / 2, dy / l, -dx / l, 0, c, g, m),
          this.v(a[0], a[1], d / 2, dy / l, -dx / l, 0, c, g, m),
        ];
      this.quad(q[0], q[1], q[2], q[3]);
    }
    return this;
  }
  // a panel w x h with an oval window in it, and a rim that goes back by d
  hole(w, h, rx, ry, col, m, d = 0.3, rim = col) {
    const c = rgb(col),
      c2 = rgb(rim),
      k0 = Math.atan2(h, w),
      A = [k0, Math.PI - k0, Math.PI + k0, TAU - k0],
      a = [],
      b = [],
      e = [],
      f = [];
    for (let i = 0; i <= 48; i++) A.push((i / 48) * TAU);
    A.sort((x, y) => x - y);
    const N = A.length - 1;
    for (let i = 0; i <= N; i++) {
      const t = A[i],
        C = Math.cos(t),
        S = Math.sin(t),
        q = 1 / Math.pow(Math.pow(Math.abs(C), 3) + Math.pow(Math.abs(S), 3), 1 / 3),
        x = C * q * rx,
        y = S * q * ry,
        k = Math.min(w / 2 / Math.max(Math.abs(C), 1e-6), h / 2 / Math.max(Math.abs(S), 1e-6));
      a.push(this.v(x, y, 0, 0, 0, 1, c, 0, m));
      b.push(this.v(C * k, S * k, 0, 0, 0, 1, c, 0, m));
      e.push(this.v(x, y, 0, -C, -S, 0.35, c2, 0, m));
      f.push(this.v(x * 0.9, y * 0.93, -d, -C, -S, 0.35, c2, 0, m));
    }
    for (let i = 0; i < N; i++) {
      this.quad(a[i], b[i], b[i + 1], a[i + 1]);
      this.quad(f[i], e[i], e[i + 1], f[i + 1]);
    }
    return this;
  }
  add(o, m) {
    const st = this.p.length / 3;
    for (let k = 0; k < o.p.length / 3; k++)
      this.v(
        o.p[k * 3],
        o.p[k * 3 + 1],
        o.p[k * 3 + 2],
        o.n[k * 3],
        o.n[k * 3 + 1],
        o.n[k * 3 + 2],
        [o.c[k * 4], o.c[k * 4 + 1], o.c[k * 4 + 2]],
        o.c[k * 4 + 3],
        m,
      );
    for (const x of o.i) this.i.push(x + st);
    return this;
  }
  build() {
    const g = new THREE.BufferGeometry();
    g.setAttribute('position', new THREE.Float32BufferAttribute(this.p, 3));
    g.setAttribute('normal', new THREE.Float32BufferAttribute(this.n, 3));
    g.setAttribute('color', new THREE.Float32BufferAttribute(this.c, 4));
    g.setIndex(this.p.length / 3 > 65535 ? new THREE.Uint32BufferAttribute(this.i, 1) : new THREE.Uint16BufferAttribute(this.i, 1));
    return g;
  }
}
export const MESH = {};
export function readMeshes(buf) {
  const d = new DataView(buf);
  let o = 4;
  const n = d.getUint32(o, true);
  o += 4;
  const al = () => {
    while (o % 4) o++;
  };
  for (let k = 0; k < n; k++) {
    const nl = d.getUint8(o++);
    let name = '';
    for (let i = 0; i < nl; i++) name += String.fromCharCode(d.getUint8(o++));
    const s = d.getFloat32(o, true),
      nv = d.getUint32(o + 4, true),
      ni = d.getUint32(o + 8, true);
    o += 12;
    al();
    const G = new Geo();
    const p = new Float32Array(nv * 3),
      nn = new Float32Array(nv * 3),
      c = new Float32Array(nv * 4);
    for (let i = 0; i < nv * 3; i++, o += 2) p[i] = (d.getInt16(o, true) / 32767) * s;
    al();
    for (let i = 0; i < nv * 3; i++, o++) nn[i] = d.getInt8(o) / 127;
    al();
    for (let i = 0; i < nv * 4; i++, o++) {
      const x = d.getUint8(o) / 255;
      c[i] = i % 4 === 3 ? x : s2l(x);
    }
    const big = nv > 65535,
      ix = big ? new Uint32Array(ni) : new Uint16Array(ni);
    for (let i = 0; i < ni; i++) {
      ix[i] = big ? d.getUint32(o, true) : d.getUint16(o, true);
      o += big ? 4 : 2;
    }
    al();
    const g = new THREE.BufferGeometry();
    g.setAttribute('position', new THREE.BufferAttribute(p, 3));
    g.setAttribute('normal', new THREE.BufferAttribute(nn, 3));
    g.setAttribute('color', new THREE.BufferAttribute(c, 4));
    g.setIndex(new THREE.BufferAttribute(ix, 1));
    MESH[name] = g;
  }
}

// ------------------------------------------------------------------ what every material knows
export const NL = 6,
  NP = 8;
const arr = (n, f) => Array.from({ length: n }, f),
  V4 = (x = 0, y = 0, z = 0, w = 0) => new THREE.Vector4(x, y, z, w);
export const U = {
  uTime: { value: 0 },
  uSunDir: { value: V(0, 1, 0) },
  uSunCol: { value: V(0, 0, 0) },
  uSky: { value: V(0.2, 0.2, 0.2) },
  uGnd: { value: V(0.1, 0.1, 0.1) },
  uFogC: { value: V(0, 0, 0) },
  uFogR: { value: V(20, 60, 1) },
  uLP: { value: arr(NL, () => V4(0, 0, 0, 1)) },
  uLC: { value: arr(NL, () => V(0, 0, 0)) },
  uPP: { value: arr(NP, () => V4()) },
  uPC: { value: arr(NP, () => V4(0, 0, 0, 1)) },
  uShTex: { value: null },
  uShM: { value: new THREE.Matrix4() },
  uShK: { value: 0 },
};
const COMMON = `
#define NL ${NL}
#define NP ${NP}
  uniform float uTime,uShK;
  uniform vec3 uSunDir,uSunCol,uSky,uGnd,uFogC,uFogR;
  uniform vec4 uLP[NL];
  uniform vec3 uLC[NL];
  uniform vec4 uPP[NP],uPC[NP];
  uniform sampler2D uShTex;
  uniform mat4 uShM;
  float sun(vec3 P,vec3 N){
    if(uShK<=0.) return 1.;
    vec4 q=uShM*vec4(P+N*.035,1.);
    vec3 s=q.xyz/q.w*.5+.5;
    if(s.x<0.||s.x>1.||s.y<0.||s.y>1.||s.z>1.) return 1.;
    float t=1./2048.,r=0.;
    for(int i=-1;i<=1;i++) for(int j=-1;j<=1;j++) r+=step(s.z-.0012,texture(uShTex,s.xy+vec2(float(i),float(j))*t*1.4).r);
    return mix(1.,r/9.,uShK);
  }
  vec3 pulses(vec3 P){
    vec3 c=vec3(0.);
    for(int i=0;i<NP;i++){
      float w=uPC[i].w;
      if(uPC[i].x+uPC[i].y+uPC[i].z<=0.) continue;
      float d=distance(P,uPP[i].xyz)-uPP[i].w;
      float r=d>0.?exp(-d*d/(w*w)):exp(-d*d/(w*w*9.))*.55+exp(d/(w*7.))*.22;
      c+=uPC[i].rgb*r;
    }
    return c;
  }
  vec3 fog(vec3 c,vec3 P){
    float d=distance(P,cameraPosition);
    return mix(c,uFogC,clamp((d-uFogR.x)/(uFogR.y-uFogR.x),0.,1.)*uFogR.z);
  }
`;
const VERT =
  COMMON +
  `
    varying vec3 vW,vN;
    varying vec4 vC;
    uniform float uWob,uBob;
    uniform vec2 uWobY;
    void main(){
      vec3 p=position,n=normal;
      vC=color;
      if(uWob!=0.){
        float s=sin(clamp((p.y-uWobY.x)/(uWobY.y-uWobY.x),0.,1.)*3.14159);
        p.x+=s*uWob*sin(uTime*62.);
      }
      mat4 m=modelMatrix;
#ifdef USE_INSTANCING
      m=m*instanceMatrix;
      float ph=fract(sin(dot(instanceMatrix[3].xyz,vec3(12.99,78.23,37.72)))*43758.5);
      p.y+=uBob*max(0.,sin(uTime*(5.+ph*2.)+ph*40.));
#endif
#ifdef USE_INSTANCING_COLOR
      vC.rgb*=instanceColor;
#endif
      vec4 w=m*vec4(p,1.);
      vW=w.xyz;
      vN=mat3(m)*n;
      gl_Position=projectionMatrix*viewMatrix*w;
    }
  `;
export const SHADE = `
  uniform vec3 uTint,uRim;
  uniform float uGlow,uSpec,uGloss,uMetal,uAlpha,uFade;
  varying vec3 vW,vN;
  varying vec4 vC;
  vec3 shade(vec3 base,float glow,vec3 P,vec3 N,vec3 Vw){
    vec3 L=mix(uGnd,uSky,N.y*.5+.5),S=vec3(0.);
    float sh=sun(P,N),w=clamp((dot(N,uSunDir)+.22)/1.22,0.,1.);
    w=mix(w*w,w,.5);
    L+=uSunCol*w*sh;
    vec3 H=normalize(uSunDir+Vw);
    S+=uSunCol*sh*pow(max(dot(N,H),0.),uGloss)*uSpec*step(0.,dot(N,uSunDir));
    for(int i=0;i<NL;i++){
      vec3 q=uLP[i].xyz-P;
      float r=length(q),a=clamp(1.-r/uLP[i].w,0.,1.);
      if(a<=0.) continue;
      a*=a;
      q/=max(r,.001);
      L+=uLC[i]*a*clamp((dot(N,q)+.4)/1.4,0.,1.);
      H=normalize(q+Vw);
      S+=uLC[i]*a*pow(max(dot(N,H),0.),uGloss)*uSpec;
    }
    vec3 pu=pulses(P);
    L+=pu;
    vec3 c=base*L;
    float f=1.-max(dot(N,Vw),0.);
    vec3 R=reflect(-Vw,N);
    float bd=.42+1.15*smoothstep(-.12,.30,R.y)*(1.-.62*smoothstep(.34,.62,R.y))+.75*smoothstep(.72,.95,R.y)+.35*smoothstep(-.35,-.8,R.y);
    vec3 env=mix(uGnd,uSky,smoothstep(-.25,.45,R.y))*1.5*bd+uSunCol*sh*(smoothstep(.55,.98,dot(R,uSunDir))*1.4+.10)+pu*.8;
    for(int i=0;i<NL;i++){
      vec3 q=uLP[i].xyz-P;
      float r=length(q),a=clamp(1.-r/uLP[i].w,0.,1.);
      env+=uLC[i]*a*a*(smoothstep(.3,.95,dot(R,q/max(r,.001)))*1.3+.12);
    }
    c=mix(c,base*env,uMetal);
    c+=S*mix(vec3(1.),base,uMetal);
    c+=uRim*f*f*f*(L+.15);
    c+=base*glow*uGlow;
    return c;
  }
`;
const FRAG =
  COMMON +
  SHADE +
  `
    void main(){
      vec3 N=normalize(vN);
      vec3 Vw=normalize(cameraPosition-vW);
#ifdef DOUBLE_SIDED
      if(!gl_FrontFacing) N=-N;
#endif
      vec3 base=vC.rgb;
      float g=dot(base,vec3(.3,.6,.1));
      base=mix(base,vec3(g)*vec3(.92,.97,1.05),uFade)*uTint;
      vec3 c=shade(base,vC.a,vW,N,Vw);
      gl_FragColor=vec4(fog(c,vW),uAlpha);
    }
  `;
export function mat(o = {}) {
  const m = new THREE.ShaderMaterial({
    vertexShader: VERT,
    fragmentShader: FRAG,
    vertexColors: true,
    side: o.double ? THREE.DoubleSide : THREE.FrontSide,
    transparent: !!o.blend,
    depthWrite: !o.blend,
    uniforms: {
      ...U,
      uTint: { value: col3(o.tint ?? '#ffffff') },
      uRim: { value: col3(o.rim ?? '#000000', o.rimK ?? 1) },
      uGlow: { value: o.glow ?? 1 },
      uSpec: { value: o.spec ?? 0 },
      uGloss: { value: o.gloss ?? 24 },
      uMetal: { value: o.metal ?? 0 },
      uAlpha: { value: o.alpha ?? 1 },
      uFade: { value: 0 },
      uWob: { value: 0 },
      uWobY: { value: new THREE.Vector2(0, 1) },
      uBob: { value: o.bob ?? 0 },
    },
  });
  return m;
}
// rock: black until somebody sings. The light runs along contour lines (vertex alpha is the height) and what has been seen stays faintly visible (uMem)
const FROCK =
  COMMON +
  SHADE +
  `
    uniform sampler2D uMem;
    uniform vec4 uMemR;
    uniform vec3 uGold;
    uniform float uFreq,uLine;
    // vertex colour: r brightness, g 1 where there is air in front of it and 0 inside the rock, b distance to the edge (.5 = on it), a contour height
    void main(){
      vec3 N=normalize(vN),Vw=normalize(cameraPosition-vW);
      float air=smoothstep(.35,.75,vC.g);
      vec3 base=vec3(1.,.82,.72)*vC.r*uTint;
      float h=vC.a*uFreq,fw=max(fwidth(h),1e-4),f=abs(fract(h-.5)-.5)/fw,ln=(1.-smoothstep(.55,1.7,f))*clamp(1.6-fw*1.5,.12,1.);
      float f5=abs(fract(h/5.-.5)-.5)/(fw/5.);
      ln=max(ln*.62,(1.-smoothstep(.8,2.2,f5))*clamp(1.6-fw*.4,.2,1.))*air;
      float eb=abs(vC.b-.5),ew=max(fwidth(vC.b),1e-4),edge=vC.b<.01?0.:(1.-smoothstep(1.2,3.2,eb/ew))*clamp(vC.g*3.,0.,1.);
      vec3 pu=pulses(vW);
      vec2 q=(vW.xy-uMemR.xy)/uMemR.zw;
      float m=(q.x<0.||q.y<0.||q.x>1.||q.y>1.)?0.:texture2D(uMem,q).r;
      float df=(.35+.65*clamp(dot(N,normalize(vec3(-.3,.5,.8))),0.,1.))*air;
      vec3 c=(shade(base,0.,vW,N,Vw)-base*pu)*mix(.25,1.,air);
      c+=pu*(ln*uLine+edge*1.5+df*.10+base*1.2*air)+uGold*m*(ln*.34+edge*.95+df*.022);
      gl_FragColor=vec4(fog(c,vW),1.);
    }
  `;
export function rockMat(o = {}) {
  const t =
    o.mem ??
    (() => {
      const d = new THREE.DataTexture(new Uint8Array(4), 1, 1);
      d.needsUpdate = true;
      return d;
    })();
  return new THREE.ShaderMaterial({
    vertexShader: VERT,
    fragmentShader: FROCK,
    vertexColors: true,
    side: o.double ? THREE.DoubleSide : THREE.FrontSide,
    uniforms: {
      ...U,
      uTint: { value: col3(o.tint ?? '#ffffff') },
      uRim: { value: V(0, 0, 0) },
      uGlow: { value: 0 },
      uSpec: { value: o.spec ?? 0.25 },
      uGloss: { value: 14 },
      uMetal: { value: 0 },
      uAlpha: { value: 1 },
      uFade: { value: 0 },
      uWob: { value: 0 },
      uWobY: { value: new THREE.Vector2(0, 1) },
      uBob: { value: 0 },
      uMem: { value: t },
      uMemR: { value: V4(0, 0, 1, 1) },
      uGold: { value: col3(o.gold ?? '#ffb54a') },
      uFreq: { value: o.freq ?? 2 },
      uLine: { value: o.line ?? 0.9 },
    },
  });
}
export const node = (parent, x = 0, y = 0, z = 0) => {
  const o = new THREE.Object3D();
  o.position.set(x, y, z);
  if (parent) parent.add(o);
  return o;
};
export function mesh(parent, geo, m, o = {}) {
  const g = geo instanceof Geo ? geo.build() : geo,
    k = new THREE.Mesh(g, m);
  k.frustumCulled = !o.always;
  if (o.shadow !== false) k.layers.enable(1);
  if (o.order) k.renderOrder = o.order;
  if (parent) parent.add(k);
  return k;
}
export function crowd(parent, geo, m, n, o = {}) {
  const g = geo instanceof Geo ? geo.build() : geo,
    k = new THREE.InstancedMesh(g, m, n);
  k.frustumCulled = false;
  k.instanceColor = new THREE.InstancedBufferAttribute(new Float32Array(n * 3).fill(1), 3);
  if (o.shadow) k.layers.enable(1);
  parent.add(k);
  return k;
}

// ------------------------------------------------------------------ the stage: camera, light, sky, image
export class Stage {
  constructor(canvas) {
    this.r = new THREE.WebGLRenderer({ canvas, antialias: false, alpha: false, powerPreference: 'high-performance' });
    this.r.outputColorSpace = THREE.LinearSRGBColorSpace;
    this.r.autoClear = false;
    this.r.info.autoReset = false;
    THREE.ColorManagement.enabled = false;
    this.scene = new THREE.Scene();
    this.root = node(this.scene);
    this.cam = new THREE.PerspectiveCamera(32, 16 / 9, 0.1, 400);
    this.cam.position.set(0, 2, 10);
    this.pos = V(0, 2, 10);
    this.look = V(0, 1, 0);
    this.fov = 32;
    this.shake = 0;
    this.drift = 0.06;
    this.pan = V(0, 0, 0);
    this.lights = arr(NL, () => ({ p: V(0, 0, 0), r: 1, c: V(0, 0, 0) }));
    this.shSize = 7;
    this.shAt = V(0, 1, 0);
    this.bloom = 0.55;
    this.expo = 1;
    this.vig = 0.45;
    this.sat = 1;
    this.grain = 0.035;
    this.quality = 1;
    this.warm = V(1, 1, 1);
    this.sway = 0;
    this.swayT = 0;
    this.lcam = new THREE.OrthographicCamera(-1, 1, 1, -1, 0.1, 60);
    this.lcam.layers.set(1);
    this.srt = new THREE.WebGLRenderTarget(2048, 2048, {
      minFilter: THREE.NearestFilter,
      magFilter: THREE.NearestFilter,
      depthBuffer: true,
    });
    this.srt.depthTexture = new THREE.DepthTexture(2048, 2048);
    this.srt.depthTexture.type = THREE.UnsignedIntType;
    U.uShTex.value = this.srt.depthTexture;
    this.dmat = new THREE.ShaderMaterial({
      side: THREE.DoubleSide,
      colorWrite: false,
      vertexShader: `
        void main(){
          mat4 m=modelMatrix;
#ifdef USE_INSTANCING
          m=m*instanceMatrix;
#endif
          gl_Position=projectionMatrix*viewMatrix*m*vec4(position,1.);
        }
      `,
      fragmentShader: 'void main(){ gl_FragColor=vec4(1.); }',
    });
    const fs = (f, u) =>
      new THREE.ShaderMaterial({
        depthTest: false,
        depthWrite: false,
        uniforms: u,
        vertexShader: 'varying vec2 vU; void main(){ vU=uv; gl_Position=vec4(position.xy,0.,1.); }',
        fragmentShader: f,
      });
    this.tri = new THREE.Mesh(new THREE.PlaneGeometry(2, 2));
    this.tri.frustumCulled = false;
    this.fsScene = new THREE.Scene();
    this.fsScene.add(this.tri);
    this.fsCam = new THREE.Camera();
    this.down = fs(
      `
        varying vec2 vU;
        uniform sampler2D t;
        uniform vec2 px;
        uniform float k;
        void main(){
          vec3 c=vec3(0.);
          for(int i=0;i<4;i++){
            vec2 o=vec2(i<2?-1.:1.,(i==0||i==2)?-1.:1.);
            vec3 s=texture2D(t,vU+o*px).rgb;
            s=min(s,vec3(24.));
            c+=s;
          }
          c*=.25;
          float l=max(c.r,max(c.g,c.b));
          if(k>0.) c*=smoothstep(k,k*2.6,l);
          gl_FragColor=vec4(c,1.);
        }
      `,
      { t: { value: null }, px: { value: new THREE.Vector2() }, k: { value: 0 } },
    );
    this.up = fs(
      `
        varying vec2 vU;
        uniform sampler2D t,b;
        uniform vec2 px;
        uniform float k;
        void main(){
          vec3 c=vec3(0.);
          float w=0.;
          for(int i=-1;i<=1;i++) for(int j=-1;j<=1;j++){
            float g=(i==0?2.:1.)*(j==0?2.:1.);
            c+=texture2D(t,vU+vec2(float(i),float(j))*px).rgb*g;
            w+=g;
          }
          gl_FragColor=vec4(c/w*k+texture2D(b,vU).rgb,1.);
        }
      `,
      { t: { value: null }, b: { value: null }, px: { value: new THREE.Vector2() }, k: { value: 1 } },
    );
    this.comp = fs(
      `
        varying vec2 vU;
        uniform sampler2D t,b;
        uniform float bloom,expo,vig,sat,grain,time,asp;
        uniform vec3 warm;
        vec3 aces(vec3 x){ return clamp((x*(2.51*x+.03))/(x*(2.43*x+.59)+.14),0.,1.); }
        void main(){
          vec3 c=texture2D(t,vU).rgb+texture2D(b,vU).rgb*bloom;
          c*=expo*warm;
          vec2 q=(vU-.5)*vec2(min(asp,1.9)*.72,1.);
          c*=1.-vig*smoothstep(.28,.95,length(q)*1.25);
          c*=.92;
          float mx=max(max(c.r,c.g),max(c.b,1e-4));
          c=mix(aces(c),c/mx*aces(vec3(mx)).r,.62);
          c=mix(vec3(dot(c,vec3(.3,.59,.11))),c,sat);
          c=pow(c,vec3(1./2.2));
          float n=fract(sin(dot(vU*vec2(913.,717.)+time,vec2(12.9898,78.233)))*43758.5453);
          c+=(n-.5)*grain;
          gl_FragColor=vec4(c,1.);
        }
      `,
      {
        t: { value: null },
        b: { value: null },
        bloom: { value: 1 },
        expo: { value: 1 },
        vig: { value: 0.4 },
        sat: { value: 1 },
        grain: { value: 0.03 },
        time: { value: 0 },
        asp: { value: 1.7 },
        warm: { value: V(1, 1, 1) },
      },
    );
    this.sky = new THREE.Mesh(
      new THREE.PlaneGeometry(2, 2),
      new THREE.ShaderMaterial({
        depthTest: false,
        depthWrite: false,
        uniforms: {
          ...U,
          top: { value: V(0, 0, 0) },
          mid: { value: V(0, 0, 0) },
          bot: { value: V(0, 0, 0) },
          inv: { value: new THREE.Matrix4() },
          glowD: { value: V(0, 0, -1) },
          glowC: { value: V(0, 0, 0) },
          stars: { value: 0 },
          sharp: { value: 1 },
        },
        vertexShader: 'varying vec2 q; void main(){ q=position.xy; gl_Position=vec4(position.xy,1.,1.); }',
        fragmentShader:
          COMMON +
          `
            varying vec2 q;
            uniform vec3 top,mid,bot,glowD,glowC;
            uniform mat4 inv;
            uniform float stars,sharp;
            float h3(vec3 p){ return fract(sin(dot(p,vec3(127.1,311.7,74.7)))*43758.5453); }
            void main(){
              vec4 w=inv*vec4(q,1.,1.);
              vec3 d=normalize(w.xyz/w.w-cameraPosition);
              float y=d.y;
              vec3 c=y>0.?mix(mid,top,1.-exp(-y*3.2*sharp)):mix(mid,bot,1.-exp(y*3.2*sharp));
              float g=max(dot(d,glowD),0.);
              c+=glowC*(pow(g,9.)*.35+pow(g,90.)*.6+smoothstep(.9992,.9996,g)*4.);
              if(stars>0.){
                vec3 s=d*90.;
                vec3 i=floor(s);
                float h=h3(i);
                float a=step(.985,h)*smoothstep(.5,.0,length(fract(s)-.5));
                c+=vec3(.9,.95,1.)*a*stars*(.5+.5*sin(uTime*2.+h*900.));
              }
              gl_FragColor=vec4(c,1.);
            }
          `,
      }),
    );
    this.sky.frustumCulled = false;
    this.sky.renderOrder = -1000;
    this.scene.add(this.sky);
    this.resize(1280, 720, 1);
  }
  resize(w, h, dpr) {
    this.w = w;
    this.h = h;
    const q = dpr * this.quality;
    this.r.setPixelRatio(1);
    const W = Math.max(2, Math.round(w * q)),
      H = Math.max(2, Math.round(h * q));
    this.r.setSize(W, H, false);
    this.W = W;
    this.H = H;
    this.cam.aspect = w / h;
    this.hdr?.dispose();
    this.mips?.forEach(m => m.dispose());
    this.ups?.forEach(m => m.dispose());
    const o = { type: THREE.HalfFloatType, minFilter: THREE.LinearFilter, magFilter: THREE.LinearFilter, depthBuffer: false };
    this.hdr = new THREE.WebGLRenderTarget(W, H, { ...o, depthBuffer: true, samples: 4 });
    this.mips = [];
    this.ups = [];
    let a = W,
      b = H;
    for (let i = 0; i < 6; i++) {
      a = Math.max(2, a >> 1);
      b = Math.max(2, b >> 1);
      this.mips.push(new THREE.WebGLRenderTarget(a, b, o));
      this.ups.push(new THREE.WebGLRenderTarget(a, b, o));
    }
  }
  skyc(top, mid, bot, k = 1) {
    const u = this.sky.material.uniforms;
    u.top.value.copy(col3(top, k));
    u.mid.value.copy(col3(mid, k));
    u.bot.value.copy(col3(bot, k));
    u.glowC.value.set(0, 0, 0);
    u.stars.value = 0;
    u.sharp.value = 1;
  }
  sun(dir, col, k, sh = 1) {
    U.uSunDir.value.set(dir[0], dir[1], dir[2]).normalize();
    U.uSunCol.value.copy(col3(col, k));
    U.uShK.value = k > 0 ? sh : 0;
  }
  amb(sky, gnd, k = 1) {
    U.uSky.value.copy(col3(sky, k));
    U.uGnd.value.copy(col3(gnd, k));
  }
  fog(c, a, b, k = 1) {
    U.uFogC.value.copy(col3(c));
    U.uFogR.value.set(a, b, k);
  }
  light(i, x, y, z, r, c, k) {
    const l = this.lights[i];
    l.p.set(x, y, z);
    l.r = r;
    const q = rgb(c, k);
    l.c.set(q[0], q[1], q[2]);
    return l;
  }
  reset() {
    while (this.root.children.length) this.root.remove(this.root.children[0]);
    this.root.position.set(0, 0, 0);
    this.root.rotation.set(0, 0, 0);
    for (const l of this.lights) {
      l.r = 1;
      l.c.set(0, 0, 0);
    }
    this.sun([0, 1, 0], '#000000', 0, 0);
    this.amb('#404040', '#202020');
    this.fog('#000000', 50, 200, 0);
    this.skyc('#000000', '#000000', '#000000');
    this.bloom = 0.55;
    this.expo = 1;
    this.vig = 0.45;
    this.sat = 1;
    this.warm.set(1, 1, 1);
    this.shSize = 7;
    this.shAt.set(0, 1, 0);
    this.shake = 0;
    this.drift = 0.06;
    this.pan.set(0, 0, 0);
    this.sway = this.swayT = 0;
  }
  // put the camera somewhere at once
  cut(px, py, pz, lx, ly, lz, fov) {
    this.pos.set(px, py, pz);
    this.look.set(lx, ly, lz);
    this.fov = fov ?? this.fov;
    this._p = this.pos.clone();
    this._l = this.look.clone();
    this._f = this.fov;
  }
  to(px, py, pz, lx, ly, lz, fov, k = 1.6) {
    this.pos.set(px, py, pz);
    this.look.set(lx, ly, lz);
    if (fov) this.fov = fov;
    this.ease = k;
  }
  update(dt, t, mx, my) {
    const k = this.ease ?? 1.6;
    if (!this._p) this.cut(this.pos.x, this.pos.y, this.pos.z, this.look.x, this.look.y, this.look.z, this.fov);
    const e = 1 - Math.exp(-k * dt);
    this._p.lerp(this.pos, e);
    this._l.lerp(this.look, e);
    this._f = lerp(this._f, this.fov, e);
    this.shake = Math.max(0, this.shake - dt * 1.6);
    const s = this.shake * this.shake * 0.25,
      d = this.drift,
      c = this.cam;
    const wide = clamp(1.5 / c.aspect, 1, 2.4),
      w = (this.sway = damp(this.sway, this.swayT, 1.8, dt));
    c.position.set(
      this._p.x + Math.sin(t * 0.31) * d + mx * d * 2.2 + (noise2(t * 24, 1) - 0.5) * s,
      this._p.y + Math.sin(t * 0.43) * d * 0.6 - my * d * 1.4 + (noise2(t * 24, 5) - 0.5) * s,
      this._p.z,
    );
    c.lookAt(
      this._l.x + this.pan.x + Math.sin(t * 0.9) * 0.25 * w,
      this._l.y + this.pan.y + Math.sin(t * 1.24) * 0.12 * w,
      this._l.z,
    );
    if (w > 0.002) c.rotateZ(Math.sin(t * 1.5) * 0.085 * w);
    c.fov = (2 * Math.atan(Math.tan(rad(this._f) / 2) * wide * (1 + Math.sin(t * 2.1) * 0.05 * w)) * 180) / Math.PI;
    c.updateProjectionMatrix();
    c.updateMatrixWorld();
  }
  draw(t) {
    const r = this.r,
      c = this.cam;
    U.uTime.value = t;
    for (let i = 0; i < NL; i++) {
      const l = this.lights[i];
      U.uLP.value[i].set(l.p.x, l.p.y, l.p.z, l.r);
      U.uLC.value[i].copy(l.c);
    }
    r.info.reset();
    this.sky.material.uniforms.inv.value.multiplyMatrices(c.matrixWorld, c.projectionMatrixInverse);
    if (U.uShK.value > 0) {
      const d = U.uSunDir.value,
        L = this.lcam,
        s = this.shSize;
      L.left = -s;
      L.right = s;
      L.top = s;
      L.bottom = -s;
      L.position.copy(this.shAt).addScaledVector(d, 28);
      L.up.set(0, Math.abs(d.y) > 0.95 ? 0 : 1, Math.abs(d.y) > 0.95 ? 1 : 0);
      L.lookAt(this.shAt);
      L.updateProjectionMatrix();
      L.updateMatrixWorld();
      U.uShM.value.multiplyMatrices(L.projectionMatrix, L.matrixWorldInverse);
      this.scene.overrideMaterial = this.dmat;
      r.setRenderTarget(this.srt);
      r.clear();
      r.render(this.scene, L);
      this.scene.overrideMaterial = null;
    }
    r.setRenderTarget(this.hdr);
    r.setClearColor(0, 1);
    r.clear();
    r.render(this.scene, c);
    const go = (m, to) => {
      this.tri.material = m;
      r.setRenderTarget(to);
      r.render(this.fsScene, this.fsCam);
    };
    let s = this.hdr;
    for (let i = 0; i < 6; i++) {
      const u = this.down.uniforms;
      u.t.value = s.texture;
      u.px.value.set(0.5 / s.width, 0.5 / s.height);
      u.k.value = i === 0 ? 0.55 : 0;
      go(this.down, this.mips[i]);
      s = this.mips[i];
    }
    let a = this.mips[5];
    for (let i = 4; i >= 0; i--) {
      const u = this.up.uniforms;
      u.t.value = a.texture;
      u.b.value = this.mips[i].texture;
      u.px.value.set(1 / a.width, 1 / a.height);
      u.k.value = 0.86;
      go(this.up, this.ups[i]);
      a = this.ups[i];
    }
    const u = this.comp.uniforms;
    u.t.value = this.hdr.texture;
    u.b.value = a.texture;
    u.bloom.value = this.bloom * 0.3;
    u.expo.value = this.expo;
    u.vig.value = this.vig;
    u.sat.value = this.sat;
    u.grain.value = this.grain;
    u.time.value = (t * 7.13) % 10;
    u.asp.value = c.aspect;
    u.warm.value.copy(this.warm);
    go(this.comp, null);
  }
  project(v) {
    _v.copy(v).project(this.cam);
    return { x: (_v.x * 0.5 + 0.5) * this.w, y: (-_v.y * 0.5 + 0.5) * this.h, z: _v.z, on: _v.z < 1 };
  }
  // a point on the plane z = 0 under the pointer
  pick(x, y, z = 0) {
    _v.set((x / this.w) * 2 - 1, 1 - (y / this.h) * 2, 0.5)
      .unproject(this.cam)
      .sub(this.cam.position);
    const k = (z - this.cam.position.z) / _v.z;
    return V(this.cam.position.x + _v.x * k, this.cam.position.y + _v.y * k, z);
  }
}

// ------------------------------------------------------------------ glows, dust, sparks and the rings of song
export class Fx {
  constructor(stage, n = 2400) {
    this.n = n;
    this.stage = stage;
    this.halos = [];
    this.parts = [];
    this.pul = [];
    const g = new THREE.InstancedBufferGeometry();
    g.setAttribute('position', new THREE.Float32BufferAttribute([-1, -1, 0, 1, -1, 0, 1, 1, 0, -1, 1, 0], 3));
    g.setIndex([0, 1, 2, 0, 2, 3]);
    this.a = new THREE.InstancedBufferAttribute(new Float32Array(n * 4), 4);
    this.b = new THREE.InstancedBufferAttribute(new Float32Array(n * 4), 4);
    g.setAttribute('iA', this.a);
    g.setAttribute('iB', this.b);
    g.instanceCount = 0;
    this.g = g;
    this.m = new THREE.Mesh(
      g,
      new THREE.ShaderMaterial({
        transparent: true,
        depthWrite: false,
        blending: THREE.CustomBlending,
        blendSrc: THREE.OneFactor,
        blendDst: THREE.OneFactor,
        uniforms: U,
        vertexShader: `
          attribute vec4 iA,iB;
          varying vec2 q;
          varying vec4 c;
          void main(){
            q=position.xy;
            c=iB;
            vec4 v=viewMatrix*vec4(iA.xyz,1.);
            v.xy+=position.xy*iA.w;
            v.z+=iB.w>1.5?0.:min(iA.w*.35,.4);
            gl_Position=projectionMatrix*v;
          }
        `,
        fragmentShader: `
          varying vec2 q;
          varying vec4 c;
          uniform float uTime;
          void main(){
            float r=length(q);
            if(r>1.) discard;
            float a;
            if(c.w<.5){
              float k=1.-r;
              a=k*k*k+pow(k,14.)*2.5;
            }
            else if(c.w<1.5){ a=(smoothstep(1.,.86,r))*(.5+.5*smoothstep(.55,.95,r)); }
            else if(c.w>2.5){
              float k=1.-r,s=fract(c.w)*40.;
              a=k*k*(3.-2.*k)*(.62+.38*sin(q.x*3.4+s+uTime*.22)*sin(q.y*2.9-s*1.3+uTime*.17));
            }
            else { a=smoothstep(1.,.72,r)*smoothstep(.55,.95,r); }
            gl_FragColor=vec4(c.rgb*a,1.);
          }
        `,
      }),
    );
    this.m.frustumCulled = false;
    this.m.renderOrder = 50;
    stage.scene.add(this.m);
  }
  clear() {
    this.halos = [];
    this.parts = [];
    this.pul = [];
    for (const p of U.uPC.value) p.set(0, 0, 0, 1);
  }
  // shape 0 soft glow, 1 out-of-focus disc, 3 to 4 smoke
  halo(x, y, z, size, c, k = 1, shape = 0) {
    const q = rgb(c, k),
      h = { p: V(x, y, z), s: size, c: V(q[0], q[1], q[2]), k: 1, shape, node: null, off: V(0, 0, 0) };
    this.halos.push(h);
    return h;
  }
  spark(x, y, z, vx, vy, vz, size, c, k, life, o = {}) {
    if (this.parts.length > 1500) this.parts.shift();
    const q = rgb(c, k);
    this.parts.push({
      x,
      y,
      z,
      vx,
      vy,
      vz,
      s: size,
      r: q[0],
      g: q[1],
      b: q[2],
      t: 0,
      life,
      gr: o.g ?? 0,
      dr: o.drag ?? 1,
      sw: o.sway ?? 0,
      grow: o.grow ?? 0,
      shape: o.shape ?? 0,
      ph: Math.random() * 9,
      fl: o.floor ?? -1e9,
    });
  }
  burst(p, n, c, k = 1, sp = 1.6, size = 0.07, life = 1.1) {
    for (let i = 0; i < n; i++) {
      const a = Math.random() * TAU,
        e = Math.random() * 1.6 - 0.4,
        s = sp * (0.35 + Math.random() * 0.9);
      this.spark(
        p.x,
        p.y,
        p.z,
        Math.cos(a) * s,
        e * s,
        Math.sin(a) * s * 0.6,
        size * (0.6 + Math.random() * 0.8),
        c,
        k,
        life * (0.6 + Math.random() * 0.8),
        { drag: 2.2, g: 0.5 },
      );
    }
  }
  // a ring of light that runs outwards: what a note does to the world
  pulse(p, c, k = 1, max = 9, speed = 7, w = 0.35, r0 = 0.2) {
    if (this.pul.length >= NP) this.pul.shift();
    const q = rgb(c, k);
    const u = { p: p.clone(), c: q, r: r0, max, speed, w, r0 };
    this.pul.push(u);
    return u;
  }
  update(dt, t) {
    for (const p of this.pul) p.r += p.speed * dt;
    this.pul = this.pul.filter(p => p.r < p.max * 1.6);
    for (let i = 0; i < NP; i++) {
      const p = this.pul[i],
        A = U.uPP.value[i],
        B = U.uPC.value[i];
      if (!p) {
        B.set(0, 0, 0, 1);
        continue;
      }
      const f = Math.pow(clamp(1 - (p.r - p.r0) / (p.max * 1.6)), 1.6);
      A.set(p.p.x, p.p.y, p.p.z, p.r);
      B.set(p.c[0] * f, p.c[1] * f, p.c[2] * f, p.w * (1 + p.r * 0.06));
    }
    let k = 0;
    const a = this.a.array,
      b = this.b.array,
      W = V(0, 0, 0);
    for (const h of this.halos) {
      if (k >= this.n) break;
      if (h.node) {
        h.node.getWorldPosition(W);
        W.add(h.off);
      } else W.copy(h.p);
      const s = h.k;
      if (s <= 0) continue;
      a[k * 4] = W.x;
      a[k * 4 + 1] = W.y;
      a[k * 4 + 2] = W.z;
      a[k * 4 + 3] = h.s;
      b[k * 4] = h.c.x * s;
      b[k * 4 + 1] = h.c.y * s;
      b[k * 4 + 2] = h.c.z * s;
      b[k * 4 + 3] = h.shape;
      k++;
    }
    let w = 0;
    for (const p of this.parts) {
      p.t += dt;
      if (p.t >= p.life) continue;
      const d = Math.exp(-p.dr * dt);
      p.vx *= d;
      p.vz *= d;
      p.vy = p.vy * d - p.gr * dt;
      p.x += (p.vx + Math.sin(t * 1.7 + p.ph) * p.sw) * dt;
      p.y += p.vy * dt;
      p.z += p.vz * dt;
      if (p.y < p.fl) {
        p.y = p.fl;
        p.vy = 0;
        p.vx *= 0.8;
      }
      this.parts[w++] = p;
      if (k >= this.n) continue;
      const q = p.t / p.life,
        f = Math.min(1, q * 8) * (1 - q) * (1 - q * 0.3);
      a[k * 4] = p.x;
      a[k * 4 + 1] = p.y;
      a[k * 4 + 2] = p.z;
      a[k * 4 + 3] = p.s * (1 + p.grow * q);
      b[k * 4] = p.r * f;
      b[k * 4 + 1] = p.g * f;
      b[k * 4 + 2] = p.b * f;
      b[k * 4 + 3] = p.shape;
      k++;
    }
    this.parts.length = w;
    this.g.instanceCount = k;
    this.a.needsUpdate = true;
    this.b.needsUpdate = true;
  }
}

// ------------------------------------------------------------------ stories run as generators: yield a number to wait, a function to wait until it is true, another generator to run it first
export class Co {
  constructor(it) {
    this.s = [it];
    this.w = 0;
    this.u = null;
    this.done = false;
  }
  step(dt) {
    if (this.done) return;
    if (this.w > 0) {
      this.w -= dt;
      if (this.w > 0) return;
    }
    if (this.u) {
      if (!this.u()) return;
      this.u = null;
    }
    for (let g = 0; g < 256; g++) {
      const it = this.s[this.s.length - 1];
      if (!it) {
        this.done = true;
        return;
      }
      const r = it.next();
      if (r.done) {
        this.s.pop();
        continue;
      }
      const v = r.value;
      if (v == null) return;
      if (typeof v === 'number') {
        if (v > 0) {
          this.w = v;
          return;
        }
        continue;
      }
      if (typeof v === 'function') {
        if (v()) continue;
        this.u = v;
        return;
      }
      this.s.push(v);
    }
  }
}
