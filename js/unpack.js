// Shapes come packed: only the differences from point to point, squeezed (tools/web.py). Here they are taken apart again
import { THREE, MESH, s2l } from './engine.js';
// the opposite of zip, after RFC 1951
function inflate(src) {
  let out = new Uint8Array(src.length * 6),
    n = 0,
    p = 2,
    bit = 0,
    nb = 0;
  const need = k => {
      while (nb < k) {
        bit |= src[p++] << nb;
        nb += 8;
      }
    },
    take = k => {
      if (!k) return 0;
      need(k);
      const v = bit & ((1 << k) - 1);
      bit >>>= k;
      nb -= k;
      return v;
    },
    room = k => {
      if (n + k <= out.length) return;
      const b = new Uint8Array(Math.max(out.length * 2, n + k));
      b.set(out);
      out = b;
    },
    table = len => {
      const count = new Uint16Array(16),
        first = new Uint16Array(16),
        sym = new Uint16Array(len.length);
      for (const l of len) count[l]++;
      count[0] = 0;
      for (let i = 1; i < 16; i++) first[i] = first[i - 1] + count[i - 1];
      len.forEach((l, i) => l && (sym[first[l]++] = i));
      return { count, sym };
    },
    read = t => {
      let code = 0,
        first = 0,
        at = 0;
      for (let l = 1; l < 16; l++) {
        code |= take(1);
        const c = t.count[l];
        if (code - c < first) return t.sym[at + code - first];
        at += c;
        first = (first + c) << 1;
        code <<= 1;
      }
      throw new Error('broken file');
    },
    LB = [3, 4, 5, 6, 7, 8, 9, 10, 11, 13, 15, 17, 19, 23, 27, 31, 35, 43, 51, 59, 67, 83, 99, 115, 131, 163, 195, 227, 258],
    LX = [0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 4, 4, 4, 4, 5, 5, 5, 5, 0],
    DB = [
      1, 2, 3, 4, 5, 7, 9, 13, 17, 25, 33, 49, 65, 97, 129, 193, 257, 385, 513, 769, 1025, 1537, 2049, 3073, 4097, 6145, 8193,
      12289, 16385, 24577,
    ],
    ORD = [16, 17, 18, 0, 8, 7, 9, 6, 10, 5, 11, 4, 12, 3, 13, 2, 14, 1, 15];
  for (let last = 0; !last;) {
    last = take(1);
    const kind = take(2);
    if (kind === 0) {
      bit = nb = 0;
      const l = src[p] | (src[p + 1] << 8);
      p += 4;
      room(l);
      out.set(src.subarray(p, p + l), n);
      n += l;
      p += l;
      continue;
    }
    let L, D;
    if (kind === 1) {
      const a = new Uint8Array(288).fill(8);
      a.fill(9, 144, 256).fill(7, 256, 280);
      L = table(a);
      D = table(new Uint8Array(30).fill(5));
    } else {
      const nl = take(5) + 257,
        nd = take(5) + 1,
        nc = take(4) + 4,
        cl = new Uint8Array(19),
        a = new Uint8Array(nl + nd);
      for (let i = 0; i < nc; i++) cl[ORD[i]] = take(3);
      const C = table(cl);
      for (let i = 0; i < nl + nd;) {
        const s = read(C);
        if (s < 16) a[i++] = s;
        else {
          const v = s === 16 ? a[i - 1] : 0;
          let r = s === 16 ? 3 + take(2) : s === 17 ? 3 + take(3) : 11 + take(7);
          while (r--) a[i++] = v;
        }
      }
      L = table(a.slice(0, nl));
      D = table(a.slice(nl));
    }
    for (;;) {
      const s = read(L);
      if (s < 256) {
        room(1);
        out[n++] = s;
      } else if (s === 256) break;
      else {
        const l = LB[s - 257] + take(LX[s - 257]),
          e = read(D),
          d = DB[e] + take(e < 4 ? 0 : (e >> 1) - 1);
        room(l);
        for (let i = 0; i < l; i++, n++) out[n] = out[n - d];
      }
    }
  }
  return out.subarray(0, n);
}
const LIN = Float32Array.from({ length: 256 }, (_, i) => s2l(i / 255));
export function readShapes(buf) {
  const b = inflate(new Uint8Array(buf)),
    head = new DataView(b.buffer, b.byteOffset).getUint32(0, true),
    list = JSON.parse(new TextDecoder().decode(b.subarray(4, 4 + head)));
  let o = 4 + head;
  for (const [name, scale, nv, ni] of list) {
    const p = new Float32Array(nv * 3),
      n = new Float32Array(nv * 3),
      c = new Float32Array(nv * 4),
      big = nv > 65535,
      ix = big ? new Uint32Array(ni) : new Uint16Array(ni);
    for (let a = 0; a < 3; a++, o += nv * 2)
      for (let i = 0, v = 0; i < nv; i++) {
        const d = b[o + i] | (b[o + nv + i] << 8);
        v += (d >>> 1) ^ -(d & 1);
        p[i * 3 + a] = (((v << 16) >> 16) / 32767) * scale;
      }
    for (let a = 0; a < 3; a++, o += nv) for (let i = 0; i < nv; i++) n[i * 3 + a] = ((b[o + i] << 24) >> 24) / 127;
    for (let a = 0; a < 4; a++, o += nv)
      for (let i = 0, v = 0; i < nv; i++) {
        v = (v + b[o + i]) & 255;
        c[i * 4 + a] = a === 3 ? v / 255 : LIN[v];
      }
    for (let i = 0, top = 0; i < ni; i++) {
      const v = (top - (b[o + i] | (b[o + ni + i] << 8) | (big ? b[o + ni * 2 + i] << 16 : 0))) & (big ? 0xffffff : 0xffff);
      ix[i] = v;
      if (v >= top) top = v + 1;
    }
    o += ni * (big ? 3 : 2);
    const g = new THREE.BufferGeometry();
    g.setAttribute('position', new THREE.BufferAttribute(p, 3));
    g.setAttribute('normal', new THREE.BufferAttribute(n, 3));
    g.setAttribute('color', new THREE.BufferAttribute(c, 4));
    g.setIndex(new THREE.BufferAttribute(ix, 1));
    MESH[name] = g;
  }
}
