"""The kit the sets are built with (sets.py): boxes with soft edges, turned and bent things, cloth, leaves, letters.
Every point has a colour and says what it is made of; bake.c then darkens the corners and lets coloured things shine on their neighbours.

pip install numpy scikit-image fonttools; a C compiler for bake.c (without one the corners stay bright)"""
import ctypes
import math
import os
import struct
import subprocess
import tempfile
from contextlib import contextmanager

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
DATA = os.path.join(HERE, '../Data')
TAU = math.pi * 2

# What a thing is made of. The shader reads this number (Data/Shaders/Set.shader and js/engine.js).
# 0 to 7 can be added: how polished wood is, how bright a lamp is. For leaves it is how far they sway, 0 at the stem
MATTE, WOODX, WOODY, WOODZ, PLASTER, CLOTH, PAINT, METAL, GLAZE, PAPER, LEAF, GLASS, CARPET, LEATHER, STONE, SCREEN, WATER = (i * 8 for i in range(17))
LAMP, WINDOW = 24 * 8, 25 * 8


def lin(c):
    """'#rrggbb' as light"""
    if not isinstance(c, str):
        return np.asarray(c, float)
    v = np.array([int(c[i : i + 2], 16) for i in (1, 3, 5)]) / 255
    return np.where(v <= 0.04045, v / 12.92, ((v + 0.055) / 1.055) ** 2.4)


def srgb(v):
    v = np.clip(v, 0, 1)
    return np.where(v <= 0.0031308, v * 12.92, 1.055 * v ** (1 / 2.4) - 0.055)


def mix(a, b, t):
    return lin(a) * (1 - t) + lin(b) * t


def dim(c, k):
    return lin(c) * k


def unit(v):
    v = np.asarray(v, float)
    return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-12)


def place(x=0, y=0, z=0, rx=0, ry=0, rz=0, k=1, sx=1, sy=1, sz=1):
    """turned about z first, then y, then x, like at() in the game"""
    a, b, c, d, e, f = math.cos(rx), math.sin(rx), math.cos(ry), math.sin(ry), math.cos(rz), math.sin(rz)
    X, Y, Z = np.array([[1, 0, 0], [0, a, -b], [0, b, a]]), np.array([[c, 0, d], [0, 1, 0], [-d, 0, c]]), np.array([[e, -f, 0], [f, e, 0], [0, 0, 1]])
    m = np.eye(4)
    m[:3, :3] = X @ Y @ Z @ np.diag([k * sx, k * sy, k * sz])
    m[:3, 3] = x, y, z
    return m


def lines(a, b, cut, near=()):
    """places to cut a surface: every cut, and closer together round (centre, reach) where something stands on it"""
    n = max(1, math.ceil((b - a) / cut - 1e-6))
    q = list(np.linspace(a, b, n + 1))
    for c, r in near:
        q += [c + s * r * f for s in (-1, 1) for f in (0, 0.55, 0.9, 1.08, 1.35, 1.8)]
    q = np.unique(np.round([v for v in q if a <= v <= b], 4))
    keep = [q[0]]
    for v in q[1:]:
        if v - keep[-1] > min(cut, b - a) * 0.12:
            keep.append(v)
    keep[-1] = b
    return np.array(keep if len(keep) > 1 else [a, b])


def spline(p, n=6, closed=False):
    """a smooth way through a few points"""
    p = np.asarray(p, float)
    N = len(p)
    out = []
    for i in range(N if closed else N - 1):
        g = (lambda j: p[j % N]) if closed else (lambda j: p[min(max(j, 0), N - 1)])
        a, b, c, d = g(i - 1), g(i), g(i + 1), g(i + 2)
        for t in np.arange(n) / n:
            out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t**3))
    if not closed:
        out.append(p[-1])
    return np.array(out)


def ears(poly):
    """cuts an outline (counter clockwise) into triangles"""
    p = np.asarray(poly, float)
    side = lambda a, b, c: (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0])
    ix, out, guard = list(range(len(p))), [], 0
    while len(ix) > 3 and guard < 5000:
        guard += 1
        best = None
        for k in range(len(ix)):
            a, b, c = ix[k - 1], ix[k], ix[(k + 1) % len(ix)]
            A, B, C = p[a], p[b], p[c]
            s = side(A, B, C)
            if s <= 1e-12:
                continue
            q = p[[i for i in ix if i not in (a, b, c)]]
            if len(q):
                same = (np.abs(q - A).sum(1) < 1e-9) | (np.abs(q - B).sum(1) < 1e-9) | (np.abs(q - C).sum(1) < 1e-9)
                e = 1e-12
                f = lambda u, v: (v[0] - u[0]) * (q[:, 1] - u[1]) - (v[1] - u[1]) * (q[:, 0] - u[0])
                if np.any((f(A, B) >= -e) & (f(B, C) >= -e) & (f(C, A) >= -e) & ~same):
                    continue
            best = k
            break
        if best is None:
            best = 0
        a, b, c = ix[best - 1], ix[best], ix[(best + 1) % len(ix)]
        out.append((a, b, c))
        ix.pop(best)
    if len(ix) == 3:
        out.append(tuple(ix))
    return out


def area(p):
    p = np.asarray(p, float)
    q = np.roll(p, -1, 0)
    return 0.5 * float(np.sum(p[:, 0] * q[:, 1] - q[:, 0] * p[:, 1]))


def bridge(outer, holes):
    """one outline out of an outline with holes: a cut to every hole"""
    o = [tuple(v) for v in outer]
    for h in sorted(holes, key=lambda h: -max(v[0] for v in h)):
        h = [tuple(v) for v in h]
        i = max(range(len(h)), key=lambda k: h[k][0])
        H = np.array(h[i])
        q = np.array(o)
        d = np.hypot(*(q - H).T)
        for k in np.argsort(d):
            A = q[k]
            ok = True
            for ring in [o] + [[tuple(v) for v in g] for g in holes]:
                r = np.array(ring)
                s = np.roll(r, -1, 0)
                c = lambda a, b, u: (b[..., 0] - a[..., 0]) * (u[..., 1] - a[..., 1]) - (b[..., 1] - a[..., 1]) * (u[..., 0] - a[..., 0])
                if np.any((c(H, A, r) * c(H, A, s) < -1e-14) & (c(r, s, H) * c(r, s, A) < -1e-14)):
                    ok = False
                    break
            if ok:
                break
        o = o[: k + 1] + h[i:] + h[: i + 1] + o[k:]
    return o


class Set:
    def __init__(self, seed=1):
        self.r = np.random.default_rng(seed)
        self.p, self.n, self.c, self.a, self.i, self.count = [], [], [], [], [], 0
        self.m = np.eye(4)
        self.shine = []  # parts that nothing darkens

    @contextmanager
    def at(self, *a, **k):
        old = self.m
        self.m = old @ place(*a, **k)
        yield self
        self.m = old

    def u(self, a=0.0, b=1.0):
        return float(self.r.uniform(a, b))

    def pick(self, q):
        return q[int(self.r.integers(len(q)))]

    def put(self, p, n, i, col, mat=0, w=None):
        p, n, i = np.asarray(p, float).reshape(-1, 3), np.asarray(n, float).reshape(-1, 3), np.asarray(i, int).reshape(-1, 3)
        m = self.m @ place(**w) if w else self.m
        q = p @ m[:3, :3].T + m[:3, 3]
        k = unit(n @ np.linalg.inv(m[:3, :3]))
        if np.linalg.det(m[:3, :3]) < 0:
            i = i[:, ::-1]
        c = lin(col)
        self.p.append(q)
        self.n.append(k)
        self.c.append(np.broadcast_to(c, (len(q), 3)).copy())
        self.a.append(np.broadcast_to(np.asarray(mat, float), (len(q),)).copy())
        self.i.append(i + self.count)
        self.count += len(q)
        return self

    # ---- boxes and flat things
    def box(self, w, h, d, col, mat=0, b=0.03, cut=None, near=None, **pos):
        """a box with softened edges round its middle. cut: how finely the faces are divided, for the shadows on them"""
        S = np.array([w, h, d]) / 2
        b = min(b, *(S * 0.9))
        near = near or {}
        L = [lines(-(S[k] - b), S[k] - b, cut or 1e9, near.get(k, ())) for k in range(3)]
        P, N, I, ix, c = [], [], [], {}, 0
        for a in range(3):
            u, v = (a + 1) % 3, (a + 2) % 3
            for s in (1, -1):
                U, V = np.meshgrid(L[u], L[v], indexing='ij')
                q = np.zeros(U.shape + (3,))
                q[..., u], q[..., v], q[..., a] = U, V, s * S[a]
                k = np.zeros(3)
                k[a] = s
                P.append(q.reshape(-1, 3))
                N.append(np.broadcast_to(k, (U.size, 3)))
                g = np.arange(U.size).reshape(U.shape) + c
                c += U.size
                ix[a, s] = g
                A, B, C, D = g[:-1, :-1].ravel(), g[1:, :-1].ravel(), g[1:, 1:].ravel(), g[:-1, 1:].ravel()
                t = np.concatenate([np.stack([A, B, C], 1), np.stack([A, C, D], 1)])
                I.append(t if s > 0 else t[:, ::-1])
        if b > 1e-5:
            for a in range(3):  # the edge between face a and the next one
                o = (a + 1) % 3
                for s in (1, -1):
                    for t in (1, -1):
                        A = ix[a, s][-1 if t > 0 else 0, :]  # runs along the third way
                        B = ix[o, t][:, -1 if s > 0 else 0]
                        q = np.concatenate([np.stack([A[:-1], B[:-1], B[1:]], 1), np.stack([A[:-1], B[1:], A[1:]], 1)])
                        I.append(q if s * t > 0 else q[:, ::-1])
            for x in (1, -1):
                for y in (1, -1):
                    for z in (1, -1):
                        e = lambda k: -1 if k > 0 else 0
                        t = [ix[0, x][e(y), e(z)], ix[1, y][e(z), e(x)], ix[2, z][e(x), e(y)]]
                        I.append(np.array([t if x * y * z > 0 else t[::-1]]))
        return self.put(np.concatenate(P), np.concatenate(N), np.concatenate(I), col, mat, pos)

    def rbox(self, w, h, d, col, mat=0, r=0.1, seg=3, cut=0.6, puff=0.0, **pos):
        """a box with really round edges. puff: how far its faces swell, for cushions"""
        S = np.array([w, h, d]) / 2
        r = min(r, *(S * 0.98))
        t = r * (1 - np.tan(np.linspace(math.pi / 4, 0, seg + 1)))
        L = []
        for k in range(3):
            m = lines(-(S[k] - r), S[k] - r, cut)
            L.append(np.concatenate([-S[k] + t[:-1], m, S[k] - t[:-1][::-1]]))
        for a in range(3):
            u, v = (a + 1) % 3, (a + 2) % 3
            U, V = np.meshgrid(L[u], L[v], indexing='ij')
            for s in (1, -1):
                q = np.zeros(U.shape + (3,))
                q[..., u], q[..., v], q[..., a] = U, V, s * S[a]
                c = np.clip(q, -(S - r), S - r)
                n = unit(q - c)
                p = c + n * r
                if puff:
                    p[..., a] += s * puff * (1 - (U / S[u]) ** 2) ** 0.7 * (1 - (V / S[v]) ** 2) ** 0.7
                    n[..., u] += puff * 1.6 * U / S[u] ** 2 * (np.abs(U) < S[u] - r * 0.5)
                    n[..., v] += puff * 1.6 * V / S[v] ** 2 * (np.abs(V) < S[v] - r * 0.5)
                g = np.arange(U.size).reshape(U.shape)
                A, B, C, D = g[:-1, :-1].ravel(), g[1:, :-1].ravel(), g[1:, 1:].ravel(), g[:-1, 1:].ravel()
                i = np.concatenate([np.stack([A, B, C], 1), np.stack([A, C, D], 1)])
                self.put(p, n, i if s > 0 else i[:, ::-1], col, mat, pos)
        return self

    def block(self, w, h, d, col, mat=0, y=0, **k):
        """a box that stands at height y"""
        return self.box(w, h, d, col, mat, y=y + h / 2, **k)

    def sheet(self, f, us, vs, col, mat=0, both=False, thick=0, **pos):
        """a bent surface: f(u, v) says where, col may be a function of (u, v) too"""
        us, vs = np.asarray(us, float), np.asarray(vs, float)
        U, V = np.meshgrid(us, vs, indexing='ij')
        P = np.array([[f(u, v) for v in vs] for u in us], float)
        du, dv = np.gradient(P, axis=0), np.gradient(P, axis=1)
        N = unit(np.cross(du, dv))
        C = np.array([[lin(col(u, v)) for v in vs] for u in us]).reshape(-1, 3) if callable(col) else col
        g = np.arange(U.size).reshape(U.shape)
        A, B, D, E = g[:-1, :-1].ravel(), g[1:, :-1].ravel(), g[1:, 1:].ravel(), g[:-1, 1:].ravel()
        t = np.concatenate([np.stack([A, B, D], 1), np.stack([A, D, E], 1)])
        self.put(P + N * thick / 2, N, t, C, mat, pos)
        if both or thick:
            self.put(P - N * thick / 2, -N, t[:, ::-1], C, mat, pos)
        return self

    def flat(self, w, h, col, mat=0, nx=1, ny=1, **pos):
        """a flat piece that looks towards the viewer"""
        return self.sheet(lambda u, v: (u, v, 0), np.linspace(-w / 2, w / 2, nx + 1), np.linspace(-h / 2, h / 2, ny + 1), col, mat, **pos)

    def shelf(self, w, h, d, col, mat=0, **pos):
        """a small box against a wall that is far away: hard edges, no back, few points"""
        x, y, z = w / 2, h / 2, d / 2
        P = [[-x, -y, z], [x, -y, z], [x, y, z], [-x, y, z], [-x, y, z], [x, y, z], [x, y, -z], [-x, y, -z], [-x, -y, -z], [x, -y, -z], [x, -y, z], [-x, -y, z], [x, -y, z], [x, -y, -z], [x, y, -z], [x, y, z], [-x, -y, -z], [-x, -y, z], [-x, y, z], [-x, y, -z]]
        N = [[0, 0, 1]] * 4 + [[0, 1, 0]] * 4 + [[0, -1, 0]] * 4 + [[1, 0, 0]] * 4 + [[-1, 0, 0]] * 4
        I = [t for k in range(5) for t in ([4 * k, 4 * k + 1, 4 * k + 2], [4 * k, 4 * k + 2, 4 * k + 3])]
        return self.put(P, N, I, col, mat, pos)

    def rail(self, prof, x0, x1, col, mat=0, cut=1.0, near=(), ends=False, **pos):
        """a moulding: an outline (z, y), given from the top at the back over the front down, drawn out along x. A point given twice makes an edge"""
        q = np.array(prof, float)
        xs = lines(x0, x1, cut, near)
        run = [0]
        for k in range(1, len(q) + 1):
            if k == len(q) or np.allclose(q[k], q[k - 1]):
                p = q[run[0] : k]
                d = np.gradient(p, axis=0) if len(p) > 1 else p
                n = unit(np.column_stack([0 * d[:, 0], d[:, 0], -d[:, 1]]))
                m, N = len(p), len(xs)
                P = np.array([[(x, y, z) for z, y in p] for x in xs]).reshape(-1, 3)
                g = np.arange(m * N).reshape(N, m)
                A, B, C, D = g[:-1, :-1].ravel(), g[1:, :-1].ravel(), g[1:, 1:].ravel(), g[:-1, 1:].ravel()
                self.put(P, np.tile(n, (N, 1)), np.concatenate([np.stack([A, C, B], 1), np.stack([A, D, C], 1)]), col, mat, pos)
                run = [k]
        if ends:
            t = [v for k, v in enumerate(q) if not k or not np.allclose(v, q[k - 1])]
            for x, e in ((x0, -1), (x1, 1)):
                with self.at(**pos):
                    self.slab([(v[0], v[1]) for v in t], 0.004, col, mat, x=x, ry=-math.pi / 2)
        return self

    def beam(self, a, way, side, w, long, col, k, nu=8, nv=6):
        """light in the air: for beamMat, that only adds colours. a: where it begins, way: where it goes, side: how it is wide"""
        a, way, side, c = np.array(a, float), unit(way), unit(side), lin(col)
        f = lambda u, v: c * k * math.sin(math.pi * u) ** 2 * min(1, v * 5) * (1 - v) ** 1.3
        return self.sheet(lambda u, v: a + way * v * long + side * (u - 0.5) * w * (1 + 0.35 * v), np.linspace(0, 1, nu + 1), np.linspace(0, 1, nv + 1), f)

    def slab(self, poly, d, col, mat=0, b=0.0, holes=(), **pos):
        """an outline pushed out in z, half to the front and half to the back"""
        o = np.asarray(poly, float)
        if area(o) < 0:
            o = o[::-1]
        H = [np.asarray(h, float) if area(h) < 0 else np.asarray(h, float)[::-1] for h in holes]

        def inset(p):
            a, c = np.roll(p, 1, 0), np.roll(p, -1, 0)
            u, v = unit(p - a), unit(c - p)
            n = unit(np.stack([-(u[:, 1] + v[:, 1]), u[:, 0] + v[:, 0]], 1))
            k = np.maximum(np.sum(n * np.stack([-u[:, 1], u[:, 0]], 1), 1), 0.35)
            return p + n * (b / k)[:, None]

        front = [inset(q) if b else q for q in [o] + H]
        q = np.array(bridge(front[0], front[1:]) if H else front[0])
        t = np.array(ears(q))
        for s in (1, -1):
            self.put(np.column_stack([q, np.full(len(q), s * d / 2)]), np.tile([0, 0, s], (len(q), 1)), t if s > 0 else t[:, ::-1], col, mat, pos)
        for ring, inner in zip([o] + H, front):
            for k in range(len(ring)):
                e = (k + 1) % len(ring)
                A, B, C, D = ring[k], ring[e], inner[k], inner[e]
                l = math.hypot(*(B - A)) or 1
                n = np.array([(B[1] - A[1]) / l, -(B[0] - A[0]) / l, 0])
                z = d / 2 - b
                self.put([[*A, -z], [*B, -z], [*B, z], [*A, z]], [n] * 4, [[0, 1, 2], [0, 2, 3]], col, mat, pos)
                if b:
                    f, g = [0, 0, 1], [0, 0, -1]
                    self.put([[*A, z], [*B, z], [*D, d / 2], [*C, d / 2]], [n, n, f, f], [[0, 1, 2], [0, 2, 3]], col, mat, pos)
                    self.put([[*A, -z], [*B, -z], [*D, -d / 2], [*C, -d / 2]], [n, n, g, g], [[0, 2, 1], [0, 3, 2]], col, mat, pos)
        return self

    # ---- round things
    def lathe(self, prof, seg, col, mat=0, crease=38, turn=TAU, **pos):
        """a profile (radius, height) turned round, from the bottom on the outside to the top and back down inside. A third entry changes the colour from there on"""
        q = [np.array([max(p[0], 1e-4), p[1]], float) for p in prof]
        c, cols = lin(col), []
        for p in prof:
            c = lin(p[2]) if len(p) > 2 and p[2] is not None else c
            cols.append(c)
        nr = []
        for k in range(len(q) - 1):
            d = q[k + 1] - q[k]
            nr.append(unit(np.array([d[1], -d[0]])))
        rings, pairs = [], []
        prev = None
        for k in range(len(q) - 1):
            if prev is not None and np.dot(nr[k - 1], nr[k]) > math.cos(math.radians(crease)) and np.allclose(cols[k - 1], cols[k]):
                n = unit(nr[k - 1] + nr[k])
                rings[prev] = (q[k], n, cols[k])
                a = prev
            else:
                rings.append((q[k], nr[k], cols[k]))
                a = len(rings) - 1
            rings.append((q[k + 1], nr[k], cols[k]))
            prev = len(rings) - 1
            pairs.append((a, prev))
        t = np.linspace(0, turn, seg + 1)
        C, S = np.cos(t), np.sin(t)
        P = np.concatenate([np.stack([p[0] * C, np.full_like(C, p[1]), p[0] * S], 1) for p, n, _ in rings])
        N = np.concatenate([np.stack([n[0] * C, np.full_like(C, n[1]), n[0] * S], 1) for p, n, _ in rings])
        K = np.concatenate([np.tile(c, (seg + 1, 1)) for *_, c in rings])
        I = []
        s = np.arange(seg)
        for a, b in pairs:
            a, b = a * (seg + 1) + s, b * (seg + 1) + s
            I += [np.stack([a, b, a + 1], 1), np.stack([a + 1, b, b + 1], 1)]
        return self.put(P, N, np.concatenate(I), K, mat, pos)

    def cyl(self, r, h, col, mat=0, r1=None, seg=20, b=None, y=0, **pos):
        """stands at height y"""
        r1 = r if r1 is None else r1
        b = min(0.02, r * 0.3, h * 0.3) if b is None else b
        return self.lathe([(0, 0), (r - b, 0), (r, b), (r1, h - b), (r1 - b, h), (0, h)], seg, col, mat, crease=50, y=y, **pos)

    def ball(self, wide, high=None, deep=None, col='#ffffff', mat=0, su=18, sv=12, **pos):
        a, b = np.meshgrid(np.linspace(0, TAU, su + 1), np.linspace(-math.pi / 2, math.pi / 2, sv + 1))
        q = np.stack([np.cos(b) * np.cos(a), np.sin(b), np.cos(b) * np.sin(a)], -1).reshape(-1, 3)
        s = np.array([wide, high or wide, deep or wide])
        g = np.arange(q.shape[0]).reshape(sv + 1, su + 1)
        A, B, C, D = g[:-1, :-1].ravel(), g[:-1, 1:].ravel(), g[1:, :-1].ravel(), g[1:, 1:].ravel()
        return self.put(q * s, unit(q / s), np.concatenate([np.stack([A, C, B], 1), np.stack([B, C, D], 1)]), col, mat, pos)

    def tube(self, pts, r, col, mat=0, seg=8, closed=False, cap=True, flat=1.0, **pos):
        """a wire, a pipe, a stem. r may be a list or a function of 0..1; flat below 1 makes a ribbon of it"""
        p = np.asarray(pts, float)
        N = len(p)
        R = np.array([r(k / max(1, N - 1)) for k in range(N)]) if callable(r) else np.broadcast_to(np.asarray(r, float), (N,))
        T = unit(np.roll(p, -1, 0) - np.roll(p, 1, 0)) if closed else unit(np.gradient(p, axis=0))
        A = np.zeros_like(p)
        up = np.array([0, 1, 0]) if abs(T[0][2]) > 0.9 else np.array([0, 0, 1])
        A[0] = unit(np.cross(T[0], up))
        for k in range(1, N):
            A[k] = unit(A[k - 1] - T[k] * np.dot(A[k - 1], T[k]))
        B = np.cross(T, A)
        t = np.arange(seg) / seg * TAU
        D = A[:, None] * np.cos(t)[None, :, None] + B[:, None] * np.sin(t)[None, :, None] * flat
        P = (p[:, None] + D * R[:, None, None]).reshape(-1, 3)
        M = unit(A[:, None] * np.cos(t)[None, :, None] * flat + B[:, None] * np.sin(t)[None, :, None]).reshape(-1, 3)
        I = []
        for k in range(N if closed else N - 1):
            a, b = k * seg + np.arange(seg), (k + 1) % N * seg + np.arange(seg)
            a1, b1 = np.roll(a, -1), np.roll(b, -1)
            I += [np.stack([a, a1, b], 1), np.stack([a1, b1, b], 1)]
        self.put(P, M, np.concatenate(I), col, mat, pos)
        if cap and not closed:
            for k, s in ((0, -1), (N - 1, 1)):
                if R[k] > 1e-3:
                    q = np.concatenate([[p[k]], P.reshape(N, seg, 3)[k]])
                    i = [[0, 1 + j, 1 + (j + 1) % seg] for j in range(seg)]
                    self.put(q, np.tile(T[k] * s, (seg + 1, 1)), i if s > 0 else [v[::-1] for v in i], col, mat, pos)
        return self

    def rod(self, a, b, r, col, mat=0, seg=8, **k):
        return self.tube([a, b], r, col, mat, seg, **k)

    def strut(self, p, q, w, d, col, mat=0, **k):
        """a squared beam from p to q, its broad side towards the viewer"""
        p, q = np.asarray(p, float), np.asarray(q, float)
        Y = unit(q - p)
        X = np.cross(Y, [0, 0, 1]) if abs(Y[2]) < 0.95 else np.cross(Y, [0, 1, 0])
        X = unit(X)
        m = np.eye(4)
        m[:3, 0], m[:3, 1], m[:3, 2], m[:3, 3] = X, Y, np.cross(X, Y), (p + q) / 2
        old = self.m
        self.m = old @ m
        self.box(w, float(np.linalg.norm(q - p)), d, col, mat, **k)
        self.m = old
        return self

    def ring(self, R, r, col, mat=0, seg=32, sr=8, **pos):
        """lies flat"""
        t = np.arange(seg) / seg * TAU
        return self.tube(np.stack([np.cos(t) * R, 0 * t, np.sin(t) * R], 1), r, col, mat, sr, closed=True, **pos)

    # ---- plants
    def leaf(self, l, w, col, bend=0.3, fold=0.25, sway=0, tip=None, n=4, **pos):
        """a pointed leaf along y that bends towards z. sway: 0 to 7 at the tip"""
        t = np.linspace(0, 1, n + 1)
        wide = w / 2 * np.sin(np.pi * np.clip(t * 0.82 + 0.16, 0, 1)) ** 0.8 * (1 - t**4)
        wide[-1] = 0
        y, z = l * np.sin(bend * t) / max(bend, 1e-3) if bend else l * t, l * (1 - np.cos(bend * t)) / max(bend, 1e-3) if bend else 0 * t
        c0, c1 = lin(col), lin(tip or col)
        for s in (1, -1):
            P = np.stack([np.stack([k * wide, y, z + abs(k) * wide * fold], 1) for k in (-1, 0, 1)], 1)
            du, dv = np.gradient(P, axis=0), np.gradient(P, axis=1)
            N = unit(np.cross(dv, du)) * s
            N[-1] = N[-2]
            C = np.stack([np.stack([(c0 * (1 - q) + c1 * q) * (0.86 if k == 0 else 1) for k in (-1, 0, 1)]) for q in t])
            g = np.arange((n + 1) * 3).reshape(n + 1, 3)
            A, B, D, E = g[:-1, :-1].ravel(), g[:-1, 1:].ravel(), g[1:, 1:].ravel(), g[1:, :-1].ravel()
            i = np.concatenate([np.stack([A, B, D], 1), np.stack([A, D, E], 1)])
            self.put(P, N, i if s > 0 else i[:, ::-1], C.reshape(-1, 3), LEAF + np.round(sway * np.repeat(t, 3)), pos)
        return self

    # ---- letters
    def word(self, text, size, d, col, mat=0, font='kai', b=0.0, gap=1.0, **pos):
        """characters cut out of a plate, in the middle of x and on the line y = 0"""
        x, out = 0, []
        for ch in text:
            shapes, adv = glyph(ch, font)
            out.append((x, shapes))
            x += adv * gap
        with self.at(**pos):
            for x0, shapes in out:
                for o, holes in shapes:
                    self.slab((np.array(o) + [x0 - x / 2, 0]) * size, d, col, mat, b, [(np.array(h) + [x0 - x / 2, 0]) * size for h in holes])
        return self

    def blob(self, f, lo, hi, step, col, mat=0, k=1, **pos):
        """the skin of a solid: f(x, y, z) is below zero inside"""
        from skimage.measure import marching_cubes

        ax = [np.arange(lo[i], hi[i] + step, step) for i in range(3)]
        X, Y, Z = np.meshgrid(*ax, indexing='ij')
        v = f(X, Y, Z)
        p, t, *_ = marching_cubes(v, 0, step_size=k)
        g = np.stack(np.gradient(v), -1)
        q = np.clip(np.round(p).astype(int), 0, np.array(v.shape) - 1)
        n = unit(g[q[:, 0], q[:, 1], q[:, 2]])
        P = p * step + np.array(lo)
        a = np.cross(P[t[:, 1]] - P[t[:, 0]], P[t[:, 2]] - P[t[:, 0]])
        if np.sum(a * n[t[:, 0]]) < 0:
            t = t[:, ::-1]
        C = np.array([lin(col(*x)) for x in P]) if callable(col) else col
        return self.put(P, n, t, C, mat, pos)

    # ---- at the end
    def add(self, o, **pos):
        """another set as one piece of this one"""
        for p, n, c, a in zip(o.p, o.n, o.c, o.a):
            m = self.m @ place(**pos)
            self.p.append(p @ m[:3, :3].T + m[:3, 3])
            self.n.append(unit(n @ np.linalg.inv(m[:3, :3])))
            self.c.append(c)
            self.a.append(a)
        flip = np.linalg.det((self.m @ place(**pos))[:3, :3]) < 0
        self.i += [(i[:, ::-1] if flip else i) + self.count for i in o.i]
        self.count += o.count
        return self

    def arrays(self):
        return np.concatenate(self.p), np.concatenate(self.n), np.concatenate(self.c), np.concatenate(self.a), np.concatenate(self.i)


_fonts = {}


def glyph(ch, name):
    """outlines of a character, one em high: [(outline, holes)], and how wide it is"""
    from fontTools.pens.recordingPen import DecomposingRecordingPen
    from fontTools.ttLib import TTFont

    if ch == '9':  # drawn with a line that crosses itself. A 6 upside down is a 9 too
        six, adv = glyph('6', name)
        turn = lambda q: np.array([adv, 2 * np.mean([six[0][0][:, 1].min(), six[0][0][:, 1].max()])]) - q
        return [(turn(o), [turn(h) for h in holes]) for o, holes in six], adv
    if name not in _fonts:
        _fonts[name] = TTFont(f'{DATA}/{name}.ttf')
    f = _fonts[name]
    gs, em, g = f.getGlyphSet(), f['head'].unitsPerEm, f.getBestCmap()[ord(ch)]
    pen = DecomposingRecordingPen(gs)
    gs[g].draw(pen)
    rings, cur = [], []
    for op, a in pen.value:
        if op == 'moveTo':
            cur = [a[0]]
        elif op == 'lineTo':
            cur.append(a[0])
        elif op == 'qCurveTo':
            pts = list(a)
            if pts[-1] is None:
                pts = pts[:-1]
                pts.append(((pts[0][0] + pts[-1][0]) / 2, (pts[0][1] + pts[-1][1]) / 2))
            for k in range(len(pts) - 1):
                c = pts[k]
                e = pts[k + 1] if k == len(pts) - 2 else ((c[0] + pts[k + 1][0]) / 2, (c[1] + pts[k + 1][1]) / 2)
                s = cur[-1]
                for t in (0.5, 1):
                    cur.append(tuple((1 - t) ** 2 * s[i] + 2 * t * (1 - t) * c[i] + t * t * e[i] for i in (0, 1)))
        elif op == 'curveTo':
            s, (c, d, e) = cur[-1], a
            for t in (1 / 3, 2 / 3, 1):
                cur.append(tuple((1 - t) ** 3 * s[i] + 3 * t * (1 - t) ** 2 * c[i] + 3 * t * t * (1 - t) * d[i] + t**3 * e[i] for i in (0, 1)))
        elif op in ('closePath', 'endPath') and len(cur) > 2:
            q = [cur[0]]
            for v in cur[1:]:
                if math.dist(v, q[-1]) > em * 0.004:
                    q.append(v)
            if math.dist(q[0], q[-1]) < em * 0.004:
                q.pop()
            if len(q) > 2:
                rings.append(np.array(q) / em)
    big = max(rings, key=lambda r: abs(area(r)))
    s = np.sign(area(big))

    def inside(p, r):
        a, b = r, np.roll(r, -1, 0)
        c = (a[:, 1] > p[1]) != (b[:, 1] > p[1])
        with np.errstate(divide='ignore', invalid='ignore'):
            x = (b[:, 0] - a[:, 0]) * (p[1] - a[:, 1]) / (b[:, 1] - a[:, 1]) + a[:, 0]
        return np.sum(c & (p[0] < x)) % 2 == 1

    outer, holes = [r for r in rings if np.sign(area(r)) == s], [r for r in rings if np.sign(area(r)) != s]
    return [(o, [h for h in holes if inside(h[0], o)]) for o in outer], f['hmtx'][g][0] / em


# ------------------------------------------------------------------ light in the corners
_bake = None


def baker():
    global _bake
    if _bake is None:
        so = os.path.join(tempfile.gettempdir(), 'birds_bake.so')
        src = os.path.join(HERE, 'bake.c')
        try:
            if not os.path.exists(so) or os.path.getmtime(so) < os.path.getmtime(src):
                subprocess.run(['cc', '-O3', '-march=native', '-shared', '-fPIC', '-o', so, src, '-lm', '-lpthread'], check=True)
            _bake = ctypes.CDLL(so)
        except (OSError, subprocess.CalledProcessError):
            print('no C compiler: the corners stay bright')
            _bake = False
    return _bake


def light(sets, far=1.6, rays=160, dark=1.0, back=0.7, extra=()):
    """darkens every point of the sets by what stands round it (closer than far). extra: sets that only throw shade"""
    lib = baker()
    if not lib:
        return
    tri, col = [], []
    for s in list(sets) + list(extra):
        p, n, c, a, i = s.arrays()
        tri.append(p[i].reshape(-1, 9))
        k = c[i[:, 0]]
        lamp = a[i[:, 0]] >= LAMP
        col.append(np.where(lamp[:, None], k * (1.2 + 0.5 * (a[i[:, 0]] % 8))[:, None], k))
    tri, col = np.ascontiguousarray(np.concatenate(tri), np.float32), np.ascontiguousarray(np.concatenate(col), np.float32)
    f = lambda x: x.ctypes.data_as(ctypes.POINTER(ctypes.c_float))
    for s in sets:
        p, n, c, a, i = s.arrays()
        P, N, out = np.ascontiguousarray(p, np.float32), np.ascontiguousarray(n, np.float32), np.zeros((len(p), 4), np.float32)
        lib.bake(len(tri), f(tri), f(col), len(P), f(P), f(N), ctypes.c_float(far), rays, f(out))
        m = np.clip(out[:, :1] ** dark + out[:, 1:] * back, 0, 1.25)
        c = np.where(a[:, None] >= LAMP, c, c * m)
        s.p, s.n, s.c, s.a, s.i = [p], [n], [c], [a], [i]


def pack(name, s):
    """one shape in the format of meshes.bytes: name, scale, places, normals, colours, triangles"""
    out = bytearray()
    pad = lambda: out.extend(b'\0' * (-len(out) % 4))
    p, n, c, a, i = s.arrays()
    k = float(np.abs(p).max()) * 1.0001
    q = np.round(p / k * 32767).astype(np.int16)
    m = np.round(n * 127).astype(np.int8)
    rgba = np.column_stack([np.round(srgb(c) * 255), np.clip(np.round(a), 0, 255)]).astype(np.uint8)
    key = np.column_stack([q, m, rgba]).astype(np.int32)
    _, first, back = np.unique(key, axis=0, return_index=True, return_inverse=True)
    order = np.argsort(first)  # in the order in which they were made: neighbours stay together
    rank = np.empty(len(order), int)
    rank[order] = np.arange(len(order))
    i = rank[back.ravel()][i]
    first = first[order]
    i = i[(i[:, 0] != i[:, 1]) & (i[:, 1] != i[:, 2]) & (i[:, 0] != i[:, 2])]
    nv = len(first)
    t = name.encode()
    out += struct.pack('<B', len(t)) + t + struct.pack('<fII', k, nv, i.size)
    pad()
    out += q[first].astype('<i2').tobytes()
    pad()
    out += m[first].tobytes()
    pad()
    out += rgba[first].tobytes()
    out += i.astype('<u4' if nv > 65535 else '<u2').tobytes()
    pad()
    print(f'  {name}: {nv} points, {i.size // 3} triangles')
    return bytes(out)


def unpack(path):
    """{name: one packed shape} of a file"""
    with open(path, 'rb') as f:
        b = f.read()
    even = lambda n: (n + 3) & ~3
    o, out = 8, {}
    for _ in range(struct.unpack_from('<I', b, 4)[0]):
        a, name = o, b[o + 1 : o + 1 + b[o]].decode()
        nv, ni = struct.unpack_from('<II', b, o + 5 + b[o])
        o = even(even(even(o + 13 + b[o]) + nv * 6) + nv * 3) + nv * 4
        o = even(o + ni * (4 if nv > 65535 else 2))
        out[name] = b[a:o]
    return out


def write(path, shapes):
    with open(path, 'wb') as f:
        f.write(b'SSM1' + struct.pack('<I', len(shapes)) + b''.join(shapes.values()))
    print(f'{os.path.basename(path)}: {os.path.getsize(path) // 1024} KB, {len(shapes)} shapes')
