"""The places in which the story happens, one function each. Writes ../Data/sets.bytes, which both versions of the game read:

  python3 sets.py             all of them
  python3 sets.py home party  only these, the others stay as they are

Afterwards python3 tools/web.py --shapes brings them into the browser version.
One unit is about 18 cm: a mug is half a unit high, a sheet of paper 1.2 by 1.65. x goes to the right, y up, z towards the viewer."""
import sys

from kit import *

SETS = {}  # name of the function: it returns {name of the shape: Set}


def scene(f):
    SETS[f.__name__] = f
    return f


# ------------------------------------------------------------------ things that are used more than once
def pot(s, r, h, col, mat=MATTE, earth='#4a3526', **pos):
    with s.at(**pos):
        s.lathe([(0, 0), (r * 0.7, 0), (r * 0.74, 0.02), (r * 0.93, h * 0.78), (r * 1.04, h * 0.8), (r * 1.07, h * 0.83), (r * 1.07, h * 0.97), (r * 1.04, h), (r * 0.95, h), (r * 0.92, h * 0.9), (0, h * 0.92, earth)], 28, col, mat)


def spider(s, n=16, long=1.6, col='#6f9a55', edge='#b9c77e', seed=4, sway=5):
    """a pot of long arching leaves"""
    r = np.random.default_rng(seed)
    for i in range(n):
        a, l = i * 2.4 + r.uniform(-0.3, 0.3), long * r.uniform(0.6, 1.05)
        s.leaf(l, 0.13, mix(col, edge, r.uniform(0, 0.5)), bend=r.uniform(0.7, 2.0), fold=0.35, sway=sway, tip=edge, n=6, x=0.08 * math.sin(a), z=0.08 * math.cos(a), ry=a, rx=r.uniform(0.02, 0.35))


def mug(s, col, rim, inside, full=0.06, **pos):
    with s.at(**pos):
        s.lathe([(0, 0), (0.25, 0), (0.27, 0.02), (0.27, 0.50), (0.285, 0.525, rim), (0.27, 0.54), (0.245, 0.50, col), (0.24, full + 0.01), (0.0, full, inside)], 28, col, GLAZE)
        s.tube(spline([(0.26, 0.42, 0), (0.40, 0.40, 0), (0.43, 0.28, 0), (0.38, 0.16, 0), (0.26, 0.13, 0)], 4), 0.028, col, GLAZE, 7)


def pages(s, w, h, n, col='#f4efe2', **pos):
    """a pile of paper, not quite straight"""
    with s.at(**pos):
        for i in range(n):
            s.box(w, 0.018, h, mix(col, '#d8cfba', s.u(0, 0.5)), PAPER, b=0.004, x=s.u(-0.02, 0.02), y=0.009 + i * 0.019, z=s.u(-0.02, 0.02), ry=s.u(-0.05, 0.05))


def rows(s, w, h, n, col='#8d8a84', head=None, z=0.004, seed=1):
    """writing, seen from too far away to read it"""
    r = np.random.default_rng(seed)
    for i in range(n):
        y = h / 2 - (i + 0.5) * h / n
        l = w * r.uniform(0.55, 1.0) if i else w * 0.5
        s.flat(l, h / n * 0.34, head if head and i == 0 else col, PAPER, x=(l - w) / 2, y=y, z=z)


def feather(s, l, col='#ffc24a', tip='#fff0c0', **pos):
    """lies along x, a little curled"""
    with s.at(**pos):
        q = np.linspace(0, 1, 15)
        way = lambda t: np.array([l * (t - 0.5), 0.02 + 0.09 * l * (t - 0.35) ** 2, 0.10 * l * math.sin(t * 2.2)])
        s.tube([way(t) for t in q], lambda t: 0.008 * (1.1 - t), '#fff4dc', PAPER, 5)
        wide = lambda t: l * 0.13 * math.sin(math.pi * min(1, max(0, (t - 0.16) / 0.84)) ** 0.7) if t > 0.16 else 0.0
        for k in (1, -1):
            for j in range(46):
                t = 0.16 + 0.82 * j / 45
                a, w = way(t), wide(t)
                b = a + np.array([w * 0.75, 0.012 + 0.05 * w, k * w * (1 - 0.12 * ((j * 7) % 5 == 0))])
                s.sheet(lambda u, v: a + (b - a) * u + np.array([(v - 0.5) * l * 0.024 * (1 - 0.6 * u), 0.01 * math.sin(3 * u), 0]), np.linspace(0, 1, 4), [0, 1], lambda u, v: mix(col, tip, u * 0.4 + t * 0.4), PAPER, both=True)


@scene
def title():
    """the old table on which the cage waits, and the light of a window somewhere"""
    s = Set(21)
    z = -7.0
    for k in range(9):
        w = s.u(1.15, 1.5)
        c = mix('#5a3a24', '#7a5232', s.u())
        XS, ZS = lines(-15, 15, 1.2, [(1.9, 1.75), (4.6, 0.6)]), lines(z, z + w - 0.025, 0.35)
        s.sheet(lambda u, v: (u, -0.1 - 0.004 * (k % 2), v), XS, ZS[::-1], lambda u, v: c * (0.62 + 0.38 * min(1, max(0, (u + 4.5) / 5))), WOODX + 3)  # darker where the words are
        s.box(30, 0.05, 0.03, '#1c110a', MATTE, y=-0.135, z=z + w - 0.012, b=0.004)
        for e in range(2):
            x = s.u(-9, 9)
            s.cyl(0.035, 0.012, '#2a1a10', PAINT, seg=10, x=x, y=-0.108, z=z + 0.2, b=0.004)
            s.cyl(0.035, 0.012, '#2a1a10', PAINT, seg=10, x=x, y=-0.108, z=z + w - 0.25, b=0.004)
        z += w
    # the wall behind, boards again
    x = -15.0
    while x < 15:
        w = s.u(1.3, 1.9)
        s.sheet(lambda u, v: (u, v, -8.2), np.linspace(x, x + w - 0.04, 3), np.linspace(-1, 17, 13), mix('#4a3222', '#5d402a', s.u()), WOODY + 1)
        s.box(0.05, 18, 0.05, '#150c07', MATTE, x=x + w - 0.02, y=8, z=-8.22, b=0.01)
        x += w
    s.box(30, 0.5, 0.18, '#4a3222', WOODX + 2, y=0.15, z=-8.05, b=0.05, cut=1.5)
    # the cover that was over the cage lies beside it
    f = lambda u, v: np.array([
        4.72 + 1.15 * u * (1 + 0.12 * math.sin(v * 5)), 
        -0.08 + 0.42 * max(0, 1 - (u * u + v * v) ** 0.9) + 0.1 * math.sin(u * 6 + v * 3) * math.cos(v * 5 - u) * (1 - 0.6 * (u * u + v * v)) + 0.09 * max(0, 1 - abs(u + v * 0.5) * 2.2), 
        -0.15 + 0.95 * v * (1 + 0.1 * math.sin(u * 4 + 1))])  # fmt: skip
    g = lambda u, v: f(u * math.sqrt(1 - v * v / 2), v * math.sqrt(1 - u * u / 2))
    s.sheet(lambda u, v: np.maximum(g(u, v), [-99, -0.085, -99]), np.linspace(-1, 1, 37), np.linspace(1, -1, 33), lambda u, v: mix('#5f2f38', '#7a3f45', 0.5 + 0.5 * math.sin(u * 6 + v * 3)) if max(abs(u), abs(v)) < 0.93 else lin('#c9963c'), CLOTH, both=True)
    # what it sings, written down
    with s.at(x=-0.12, y=-0.095, z=1.62, ry=0.22):
        s.box(1.65, 0.012, 1.17, '#e6d9b8', PAPER, b=0.004)
        for k in range(3):
            for i in range(5):
                s.box(1.4, 0.002, 0.007, '#8d7a5a', PAPER, y=0.008, z=-0.42 + k * 0.36 + i * 0.045, b=0.0005)
            for i, n in enumerate(((3, 5, 4, 2, 1), (1, 2, 4, 5, 3), (5, 4, 3, 3, 1))[k]):
                s.ball(0.03, 0.006, 0.024, '#3a2a1c', PAPER, su=9, sv=4, x=-0.55 + i * 0.25, y=0.009, z=-0.24 + k * 0.36 - n * 0.0225 * 2, ry=0.4)
                s.box(0.006, 0.003, 0.15, '#3a2a1c', PAPER, x=-0.522 + i * 0.25, y=0.009, z=-0.32 + k * 0.36 - n * 0.045, b=0.0005)
    feather(s, 0.85, x=1.0, y=-0.095, z=2.35, ry=-0.5)
    with s.at(x=3.95, y=-0.1, z=1.55):
        s.cyl(0.21, 0.13, '#7a5a2c', METAL, seg=26)
        s.cyl(0.217, 0.04, '#a87d3a', METAL, seg=26, x=0.36, z=0.18, ry=0.3)
        s.cyl(0.19, 0.01, '#d9c08a', MATTE, seg=24, y=0.122)
    base = Set()
    base.cyl(1.7, 0.2, '#e8a62e', seg=40, x=1.9, y=-0.1)
    light([s], far=1.2, rays=96, extra=[base])
    # the window: six panes of light on the wall and on the table
    t = Set()
    c = lin('#ffb060')
    for i in range(2):
        for j in range(3):
            x, y = 2.9 + i * 1.75 + j * 0.42, 1.2 + j * 1.5
            k = lambda u, v: c * 0.055 * min(1, 9 * u) * min(1, 9 * (1 - u)) * min(1, 9 * v) * min(1, 9 * (1 - v))
            t.sheet(lambda u, v: (x + u * 1.5 + v * 0.4, y + v * 1.35 + u * 0.1, -8.1), np.linspace(0, 1, 11), np.linspace(0, 1, 11), k)
    for i in range(3):
        t.beam((-1.6 + i * 1.7, 6.4, 2.4 - i * 0.4), (0.72, -0.95, -0.72), (1, 0.12, 0), 1.0, 10.5, '#ffb468', 0.022)
    return {'title': s, 'title_light': t}


# ------------------------------------------------------------------ 1 and 10: the window at home
def tiles(s, x0, x1, y0, y1, a, col, others=(), z=0.0, gap=0.035, seed=5):
    r = np.random.default_rng(seed)
    nx, ny = round((x1 - x0) / a), round((y1 - y0) / a)
    w, h = (x1 - x0) / nx, (y1 - y0) / ny
    s.flat(x1 - x0, y1 - y0, dim('#8f8778', 0.55), PLASTER, nx=nx // 2, ny=ny, x=(x0 + x1) / 2, y=(y0 + y1) / 2, z=z - 0.02)
    for j in range(ny):
        for i in range(nx):
            c = mix(col, r.choice(['#d9cdb4', '#efe6d2', '#c9bfa6']), r.uniform(0, 0.55))
            k = r.random()
            for p, o in others:
                if k < p:
                    c = mix(o, col, r.uniform(0, 0.25))
                    break
                k -= p
            X, Y, W, H, b = x0 + (i + 0.5) * w, y0 + (j + 0.5) * h, (w - gap) / 2, (h - gap) / 2, 0.03
            q = [[X - W, Y - H, z - 0.02], [X + W, Y - H, z - 0.02], [X + W, Y + H, z - 0.02], [X - W, Y + H, z - 0.02], [X - W + b, Y - H + b, z], [X + W - b, Y - H + b, z], [X + W - b, Y + H - b, z], [X - W + b, Y + H - b, z]]
            n = [[-0.7, -0.7, 0.5], [0.7, -0.7, 0.5], [0.7, 0.7, 0.5], [-0.7, 0.7, 0.5]] + [[0, 0, 1]] * 4
            t = [[4, 5, 6], [4, 6, 7]] + [v for e in range(4) for v in ([e, (e + 1) % 4, 4 + (e + 1) % 4], [e, 4 + (e + 1) % 4, 4 + e])]
            s.put(q, n, t, c, GLAZE)


def flats(s, x, z, bays, floors, wall, y0=-6.4, seed=1, trim='#e8dcc4', bay=1.05, floor=1.2, lit=0.0):
    """an old block of flats: balconies, cages before the windows, washing, machines that hum"""
    r = np.random.default_rng(seed)
    w, h = bays * bay + 0.5, floors * floor + 0.5
    wall = lin(wall)
    pane = lambda W, H, c, m, X, Y, Z: s.flat(W, H, c, m, x=X, y=Y, z=Z)
    with s.at(x=x, y=y0, z=z):
        US, VS = np.linspace(-w / 2, w / 2, bays * 2 + 1), np.linspace(0, h, floors * 2 + 1)
        dirt = r.random((len(US), len(VS)))
        tone = lambda u, v: wall * (0.86 + 0.18 * v / h) * (0.90 + 0.18 * dirt[int(round((u + w / 2) / w * (len(US) - 1))), int(round(v / h * (len(VS) - 1)))])
        s.sheet(lambda u, v: (u, v, 0), US, VS, tone, PLASTER)
        for k in (-1, 1):
            s.flat(4, h, wall * 0.8, PLASTER, x=k * w / 2, y=h / 2, z=-2, ry=k * math.pi / 2, ny=4)
        s.shelf(w + 0.2, 0.22, 4.2, trim, PLASTER, y=h + 0.05, z=-1.95)
        kind = r.choice(['window', 'cage', 'balcony'], bays, p=[0.4, 0.3, 0.3])
        for i in range(bays):
            X = (i - (bays - 1) / 2) * bay
            for j in range(floors):
                Y = 0.55 + j * floor
                on = r.random() < lit
                glass = '#ffd890' if on else mix('#46525a', '#7d8a8c', r.random())
                gm = WINDOW + int(r.integers(8)) if on else GLASS
                if kind[i] == 'balcony':
                    s.shelf(0.98, 0.42, 0.5, mix(wall, trim, 0.4), PLASTER, x=X, y=Y - 0.12, z=0.25)
                    s.shelf(1.0, 0.05, 0.56, trim, PLASTER, x=X, y=Y + 0.74, z=0.26)
                    pane(0.94, 0.56, glass, gm, X, Y + 0.42, 0.44)
                    for v in (-0.47, -0.16, 0.16, 0.47):
                        pane(0.035, 0.6, '#dfe3da', PAINT, X + v, Y + 0.42, 0.45)
                    for v in range(int(r.integers(2, 5)) if r.random() < 0.45 else 0):
                        pane(0.16, r.uniform(0.2, 0.42), r.choice(['#d9695a', '#e8e2d0', '#5f86ad', '#e3b04f', '#8fb39a']), CLOTH, X - 0.35 + v * 0.2, Y + 0.5, 0.55)
                else:
                    s.shelf(0.62, 0.72, 0.04, trim, PLASTER, x=X, y=Y + 0.22)
                    pane(0.5, 0.6, glass, gm, X, Y + 0.22, 0.024)
                    pane(0.03, 0.6, '#dfe3da', PAINT, X, Y + 0.22, 0.028)
                    pane(0.5, 0.03, '#dfe3da', PAINT, X, Y + 0.36, 0.028)
                    if r.random() < 0.3:
                        pane(0.22, 0.56, '#ffcf8a' if on else mix(r.choice(['#d98f7a', '#c9b98f', '#8fa9b5']), glass, 0.3), gm if on else CLOTH, X - 0.13, Y + 0.22, 0.026)
                    s.shelf(0.7, 0.05, 0.14, trim, PLASTER, x=X, y=Y - 0.13, z=0.06)
                    if kind[i] == 'cage':
                        for v in np.linspace(-0.36, 0.36, 5):
                            pane(0.02, 0.86, '#d7d9cf', PAINT, X + v, Y + 0.2, 0.34)
                        for v in (-0.23, 0.2, 0.63):
                            pane(0.74, 0.022, '#d7d9cf', PAINT, X, Y + v, 0.345)
                        if r.random() < 0.5:
                            for v in range(3):
                                s.ball(0.1, 0.11, 0.08, mix('#5d7f45', '#8fa55a', r.random()), LEAF, su=5, sv=3, x=X - 0.22 + v * 0.2, y=Y - 0.1, z=0.24)
                    elif r.random() < 0.5:
                        s.shelf(0.44, 0.28, 0.24, '#d9d6c9', PAINT, x=X + 0.12, y=Y - 0.33, z=0.14)
                        pane(0.2, 0.2, '#6d6f69', PAINT, X + 0.05, Y - 0.33, 0.265)
                    if r.random() < 0.18:
                        s.flat(0.9, 0.36, r.choice(['#5f93a8', '#6f9a78', '#b86a55']), PAINT, x=X, y=Y + 0.68, z=0.18, rx=-0.9)
        s.block(w * 0.28, 1.0, 1.6, wall * 0.95, PLASTER, x=w * r.uniform(-0.25, 0.25), y=h + 0.1, z=-1.6, b=0.03)
        for v in range(int(r.integers(1, 4))):
            q = r.uniform(-w / 2 + 0.6, w / 2 - 0.6)
            if r.random() < 0.55:  # hot water from the sun
                with s.at(x=q, y=h + 0.16, z=-0.6):
                    s.flat(0.8, 0.62, '#2f3d52', GLASS, y=0.3, rx=-0.7)
                    s.lathe([(0.13, 0), (0.13, 0.86)], 8, '#d3d8da', METAL, x=-0.43, y=0.62, z=-0.25, rz=-math.pi / 2)
            else:
                s.lathe([(0.42, 0), (0.42, 0.8), (0, 0.84)], 12, r.choice(['#c9b49a', '#8fa7b0', '#b7b9ae']), PLASTER, x=q, y=h + 0.16, z=-0.9)
        q = r.uniform(-w / 2 + 0.4, w / 2 - 0.4)
        pane(0.04, 1.5, '#6d6f69', PAINT, q, h + 0.75, -0.4)
        for v in range(4):
            pane(0.6 - v * 0.06, 0.025, '#6d6f69', PAINT, q, h + 1.0 + v * 0.13, -0.39)


def crown(s, x, y, z, r, col='#7d9a55', top='#c2c47a', seed=1, n=9, step=0.27, flat=0.8):
    """the top of a tree"""
    q = np.random.default_rng(seed)
    c = np.column_stack([q.normal(0, 0.45, n), q.normal(0, 0.28, n), q.normal(0, 0.4, n)]) * r
    R = q.uniform(0.42, 0.68, n) * r
    f = lambda X, Y, Z: -np.log(sum(np.exp(-5 / r * (np.sqrt((X - a[0]) ** 2 + ((Y - a[1]) / flat) ** 2 + (Z - a[2]) ** 2) - b)) for a, b in zip(c, R))) * r / 5 + 0.07 * r * np.sin(X * 7 / r + 1) * np.sin(Y * 8 / r) * np.sin(Z * 7 / r + 2)
    a, b = lin(col), lin(top)
    s.blob(f, (-1.7 * r,) * 3, (1.7 * r,) * 3, step * r, lambda u, v, w: a + (b - a) * np.clip(0.4 + v / r * 0.7 + 0.25 * math.sin(u * 9 / r) * math.sin(w * 8 / r), 0, 1), LEAF, x=x, y=y, z=z)


@scene
def home():
    s = Set(3)
    # the wall under the window
    with s.at(z=-2.86):
        tiles(s, -10.4, 10.4, -2.74, -0.42, 0.58, '#ddd2ba', others=((0.05, '#7f9f8d'), (0.04, '#b9785a')))
        s.box(21, 0.46, 0.12, '#6f8776', GLAZE, y=-2.97, z=0.02, b=0.03, cut=0.9)
    # floor
    US, VS = lines(-10.4, 10.4, 0.9, [(4.55, 1.2), (-4.6, 1.3)]), lines(-2.85, 9, 0.9, [(-1.6, 1.0), (0, 2.6)])
    s.sheet(lambda u, v: (u, -3.2, v), US, VS[::-1], '#a98a6c', STONE)
    for k in range(-3, 4):
        s.box(0.03, 0.012, 12, '#7d6650', MATTE, x=k * 3.3 + 1.2, y=-3.198, z=3.1, b=0.004)
    for k in range(4):
        s.box(21, 0.012, 0.03, '#7d6650', MATTE, y=-3.198, z=-1.2 + k * 3.3, b=0.004)
    # small slippers and big ones
    for x, z, a, k, c in ((-1.62, 0.55, 0.35, 0.72, '#d9695a'), (-1.2, 0.8, 0.1, 0.72, '#d9695a'), (1.9, 1.3, -0.5, 1.1, '#5f7f96'), (2.45, 1.05, -0.2, 1.1, '#5f7f96')):
        with s.at(x=x, y=-3.2, z=z, ry=a, k=k):
            s.slab([(0.2, -0.62), (0.24, -0.2), (0.3, 0.3), (0.24, 0.58), (0.05, 0.68), (-0.16, 0.6), (-0.26, 0.3), (-0.2, -0.2), (-0.2, -0.62), (0, -0.72)], 0.1, mix(c, '#3a2a22', 0.4), LEATHER, b=0.02, y=0.05, rx=-math.pi / 2)
            t = np.linspace(-1, 1, 11)
            s.sheet(lambda u, v: (u * (0.27 + 0.02 * v), 0.1 + (0.2 + 0.05 * (1 - v)) * math.sqrt(max(0, 1 - u * u)), -0.12 - v * 0.4), t, np.linspace(0, 1, 5), c, CLOTH, both=True)
    # the ledge of ground stone
    s.box(21, 0.3, 1.62, '#c9bba4', STONE, y=-0.2, z=-3.72, b=0.05, cut=0.32, near={2: [(0.2, 0.3)], 0: [(3.1, 0.35), (4.5, 0.3), (-3.7, 0.8), (5.9, 0.35), (-5.75, 0.7)]})
    s.box(21, 0.1, 0.06, '#a8957a', STONE, y=-0.39, z=-2.93, b=0.02)
    # window frame, green paint on wood, and the wall that holds it
    for x in (-8.0, 8.2):
        s.box(0.42, 7.9, 0.5, '#7f9c88', WOODY + 3, x=x, y=3.85, z=-3.95, b=0.05, cut=0.8)
        s.box(3, 12, 0.5, '#cdb896', PLASTER, x=x + math.copysign(1.7, x), y=2.8, z=-3.9, b=0.03, cut=1.0)
    s.box(17, 0.42, 0.5, '#7f9c88', WOODX + 3, x=0.1, y=7.9, z=-3.95, b=0.05, cut=0.8)
    s.box(24, 4, 0.6, '#cdb896', PLASTER, y=10.1, z=-3.9, b=0.03, cut=1.2)
    s.box(24, 0.3, 12, '#d6c6a8', PLASTER, y=11.6, z=2, b=0.03, cut=1.6)
    # things on the ledge. Garlic that grows by itself in an old dish
    with s.at(x=-3.7, y=-0.05, z=-3.5):
        s.box(1.62, 0.42, 0.8, '#eef0ea', GLAZE, y=0.21, b=0.09)
        s.box(1.63, 0.05, 0.81, '#4f7ba8', GLAZE, y=0.34, b=0.02)
        s.box(1.46, 0.02, 0.64, '#5b4634', MATTE, y=0.425, b=0.005)
        for i in range(27):
            x, z = -0.62 + i % 9 * 0.155 + s.u(-0.03, 0.03), -0.2 + i // 9 * 0.2 + s.u(-0.03, 0.03)
            s.ball(0.075, 0.07, 0.075, mix('#f1e6da', '#c9a3b4', s.u(0, 0.7)), MATTE, su=8, sv=6, x=x, y=0.45, z=z)
            for k in range(2):
                s.leaf(s.u(0.6, 1.15), 0.055, mix('#7fae58', '#4f8443', s.u()), bend=s.u(0.05, 0.7), fold=0.5, sway=4, tip='#a8c46a', n=4, x=x, y=0.48, z=z, ry=s.u(0, 6.3), rx=s.u(0, 0.12))
    # the long leaves in the red pot
    with s.at(x=3.1, y=-0.05, z=-3.55):
        pot(s, 0.42, 0.62, '#b5593a')
        s.ring(0.52, 0.03, '#a04a2e', MATTE, 28, 6, y=0.03)
        for i in range(11):
            a, l = i * 2.4, s.u(1.15, 1.95)
            s.leaf(l, 0.21, mix('#5f8a4a', '#86a85a', s.u()), bend=s.u(0.05, 0.45), fold=0.3, sway=3, tip='#b5bf6a', n=6, x=0.16 * math.sin(a), y=0.52, z=0.13 * math.cos(a), ry=a, rx=s.u(0.02, 0.2))
    # ivy that wants to get out
    with s.at(x=4.5, y=-0.05, z=-3.45):
        pot(s, 0.34, 0.44, '#e8dcc2', GLAZE)
        for i in range(9):
            a = i * 0.72 + s.u(-0.2, 0.2)
            out, fall = s.u(0.3, 0.62), s.u(0.2, 0.95) if math.cos(a) > -0.2 else s.u(-0.3, 0.1)
            p = spline([(0, 0.42, 0), (math.sin(a) * out * 0.6, 0.62 + s.u(0, 0.25), math.cos(a) * out * 0.6), (math.sin(a) * out, 0.42, math.cos(a) * out), (math.sin(a) * out * 1.25, 0.3 - fall, math.cos(a) * out * 1.05)], 5)
            s.tube(p, 0.012, '#6d7f3f', LEAF, 5)
            for k in range(2, len(p), 2):
                q = p[k]
                s.leaf(s.u(0.2, 0.32), s.u(0.2, 0.28), mix('#5d8a45', '#a6bf63', s.u()), bend=0.6, fold=0.2, sway=3, n=3, x=q[0], y=q[1], z=q[2], ry=s.u(0, 6.3), rx=s.u(0.6, 2.0))
    # hot water for the whole day
    with s.at(x=5.95, y=-0.05, z=-3.6):
        s.lathe([(0, 0), (0.33, 0), (0.35, 0.03), (0.35, 0.16, '#c9cfd0'), (0.34, 0.17, '#b8432f'), (0.34, 1.22), (0.35, 1.23, '#c9cfd0'), (0.35, 1.32), (0.3, 1.42), (0.2, 1.52), (0.17, 1.6, '#e9d8b0'), (0.17, 1.74), (0.12, 1.8), (0, 1.8)], 30, '#c9cfd0', PAINT)
        for k in range(5):  # a peony
            s.leaf(0.24, 0.2, mix('#f3c9c0', '#ffffff', s.u(0, 0.4)), bend=0.4, n=3, x=0.02, y=0.72, z=0.345, rz=k * TAU / 5, rx=0.12)
        s.ball(0.05, 0.05, 0.03, '#e9c255', MATTE, su=8, sv=6, y=0.72, z=0.36)
        for k in (-1, 1):
            s.leaf(0.26, 0.13, '#6f9a5a', bend=0.2, n=3, x=k * 0.08, y=0.66, z=0.34, rz=-k * 2.0, rx=0.05)
        s.tube(spline([(0, 1.22, -0.36), (0.02, 1.05, -0.62), (0.02, 0.6, -0.66), (0, 0.4, -0.36)], 5), 0.035, '#c9cfd0', PAINT, 7, ry=1.1)
    # the wireless
    with s.at(x=-5.75, y=-0.05, z=-3.65, ry=0.22):
        s.box(1.42, 0.86, 0.42, '#8a5232', WOODX + 6, y=0.43, b=0.07)
        s.box(1.3, 0.72, 0.03, '#e6d9b8', LEATHER, y=0.44, z=0.215, b=0.015)
        s.box(0.72, 0.6, 0.02, '#a8885c', CLOTH, x=-0.24, y=0.44, z=0.232, b=0.01)
        for k in range(7):
            s.box(0.72, 0.022, 0.03, '#7a5636', WOODX + 4, x=-0.24, y=0.2 + k * 0.08, z=0.24, b=0.006)
        s.box(0.42, 0.2, 0.02, '#f6e6b4', PAPER, x=0.4, y=0.62, z=0.235, b=0.01)
        for k in range(9):
            s.box(0.008, 0.07 + 0.05 * (k % 3 == 0), 0.01, '#5a4632', MATTE, x=0.23 + k * 0.042, y=0.6, z=0.247, b=0.001)
        s.box(0.012, 0.18, 0.012, '#c8402c', MATTE, x=0.44, y=0.62, z=0.252, b=0.002)
        for k in (0.29, 0.52):
            s.cyl(0.085, 0.07, '#c9a35a', METAL, seg=18, x=k, y=0.3, z=0.232, rx=math.pi / 2)
        s.rod((0.6, 0.84, -0.1), (1.25, 2.1, -0.25), 0.014, '#d5d8d6', METAL, 6)
        s.ball(0.03, col='#d5d8d6', mat=METAL, su=8, sv=6, x=1.25, y=2.1, z=-0.25)
    # a stool with a basin of greens that somebody was sorting
    with s.at(x=4.55, y=-3.2, z=-1.55, ry=0.3):
        s.cyl(0.98, 0.14, '#9a5a34', WOODX + 3, seg=34, y=2.2, b=0.04)
        for k in range(4):
            a = k * TAU / 4 + 0.78
            s.rod((math.sin(a) * 0.62, 2.22, math.cos(a) * 0.62), (math.sin(a) * 0.92, 0, math.cos(a) * 0.92), 0.085, '#8a4d2c', WOODY + 3, 9)
            b = a + TAU / 4
            s.rod((math.sin(a) * 0.8, 0.85, math.cos(a) * 0.8), (math.sin(b) * 0.8, 0.85, math.cos(b) * 0.8), 0.05, '#8a4d2c', WOODX + 3, 7)
        with s.at(y=2.34):
            s.lathe([(0, 0), (0.58, 0), (0.62, 0.03), (0.86, 0.42), (0.97, 0.46), (0.99, 0.48, '#3f6fa3'), (0.97, 0.5), (0.84, 0.46, '#f3f1e8'), (0.6, 0.06), (0, 0.05)], 40, '#f3f1e8', GLAZE)
            for i in range(24):
                a, d = s.u(0, TAU), s.u(0, 0.38)
                s.leaf(s.u(0.4, 0.62), s.u(0.2, 0.32), mix('#5f9348', '#8cb35a', s.u()), bend=s.u(0.4, 1.3), fold=0.3, n=4, x=math.sin(a) * d, y=0.3 + s.u(0, 0.16), z=math.cos(a) * d, ry=s.u(0, 6.3), rx=s.u(0.5, 1.15))
                s.rod((math.sin(a) * d, 0.2, math.cos(a) * d), (math.sin(a) * d + s.u(-0.3, 0.3), 0.36, math.cos(a) * d + s.u(-0.3, 0.3)), 0.028, '#dfe8c4', LEAF, 6)
    # what the school gave the little singer
    for k, (x, y, rz) in enumerate([(-5.95, -1.42, 0.025), (-3.9, -1.5, -0.03)]):
        with s.at(x=x, y=y, z=-2.83, rz=rz):
            s.box(1.86, 1.32, 0.03, '#b8322a', PAPER, b=0.01)
            s.box(1.7, 1.16, 0.012, '#f7e7b8', PAPER, z=0.018, b=0.004)
            s.box(1.6, 1.06, 0.012, '#c8402c', PAPER, z=0.02, b=0.004)
            s.box(1.56, 1.02, 0.012, '#fbf0cc', PAPER, z=0.024, b=0.004)
            s.word('奖状', 0.3, 0.01, '#c02a22', PAPER, gap=1.35, y=0.2, z=0.034)
            with s.at(y=-0.17):
                rows(s, 1.16, 0.42, 4, '#a08a70', z=0.034, seed=k + 2)
            s.cyl(0.11, 0.008, '#c8402c', PAPER, seg=16, x=0.5, y=-0.3, z=0.032, rx=math.pi / 2, b=0.002)
            for e in (-1, 1):
                for i in range(3):
                    s.leaf(0.16, 0.07, '#d9a53a', bend=0.1, n=2, x=e * (0.55 + i * 0.05), y=0.24 + i * 0.05, z=0.034, rz=-e * (1.0 - i * 0.3))
            s.box(0.16, 0.05, 0.01, '#e9dfb0', PAPER, x=-0.85, y=0.62, z=0.03, rz=0.8, b=0.002)
            s.box(0.16, 0.05, 0.01, '#e9dfb0', PAPER, x=0.85, y=0.62, z=0.03, rz=-0.8, b=0.002)
    # how tall I was
    with s.at(x=3.55, y=-2.74, z=-2.835, rz=-0.012):
        s.box(0.62, 2.06, 0.012, '#f4ead0', PAPER, y=1.22, b=0.003, cut=0.5)
        for e in (-1, 1):
            s.box(0.035, 2.02, 0.004, '#86a878', PAPER, x=e * 0.275, y=1.22, z=0.008, b=0.001)
        for k in range(28):
            s.box(0.13 if k % 4 == 0 else 0.07, 0.010, 0.003, '#86a878', PAPER, x=-0.255 + (0.065 if k % 4 == 0 else 0.035), y=0.30 + k * 0.07, z=0.008, b=0.0005)
        for k, v in enumerate((0.42, 0.72, 0.99, 1.24, 1.50, 1.73)):
            s.box(0.26 - 0.03 * (k % 2), 0.020, 0.004, '#c0453a', PAPER, x=-0.04, y=v, z=0.009, rz=0.03 * (k % 3 - 1), b=0.001)
            s.word(str(4 + k), 0.17, 0.004, '#6a4a3a', PAPER, font='hei', x=0.16, y=v - 0.06, z=0.009)
        for e in (-1, 1):
            s.box(0.17, 0.06, 0.004, '#e9dfb0', PAPER, x=e * 0.27, y=2.22, z=0.010, rz=-e * 0.7, b=0.001)
    # the table
    with s.at(y=-0.24):
        table(s)
    # the line for the washing
    s.tube([(x, 4.5 + 0.0031 * x * x, -2.6) for x in np.linspace(-9.5, 9.5, 21)], 0.022, '#8a6a4a', CLOTH, 6)
    light([s], far=1.5, rays=128)
    return {'home': s}


def table(s, R=2.5):
    """a round one, with the marks of many dinners"""
    a = np.linspace(0, TAU, 73)
    rr = np.array([0.0, 0.5, 1.0, 1.35, 1.6, 1.75, 1.95, 2.15, 2.3, R - 0.09])
    s.sheet(lambda u, v: (v * math.sin(u), 0.14, v * math.cos(u)), a[::-1], rr, lambda u, v: lin('#8d5632') * (0.94 + 0.1 * math.sin(v * 9) * math.sin(u * 5)), WOODX + 4)
    s.lathe([(0, -0.12), (R - 0.16, -0.12), (R - 0.05, -0.08), (R, 0.0), (R, 0.06), (R - 0.03, 0.12), (R - 0.09, 0.14)], 72, '#7a4526', WOODX + 4, crease=60)
    s.lathe([(R - 0.45, -0.46), (R - 0.42, -0.46), (R - 0.4, -0.12)], 60, '#6b3b22', WOODX + 3)
    for k in range(4):
        t = k * TAU / 4 + 0.6
        s.tube([(math.sin(t) * (R - 0.55), -0.2, math.cos(t) * (R - 0.55)), (math.sin(t) * (R - 0.2), -2.96, math.cos(t) * (R - 0.2))], lambda q: 0.13 - 0.045 * q, '#6b3b22', WOODY + 3, 10)


@scene
def bars():
    """the bars before the window, shut and open, with the curls that every smith had his own of"""
    out = {}
    for name, gap in (('bars_shut', 0), ('bars_open', 1.62)):
        s, W = Set(2), '#e9eee0'
        for k in range(23):
            x = -8 + k * 0.72
            if abs(x) > gap or not gap:
                s.box(0.07, 9, 0.07, mix(W, '#c9a98a', s.u(0, 0.25)), PAINT, x=x, y=3, z=-4.1, b=0.02, cut=1.5)
            m = x + 0.36
            if k < 22 and abs(m) > 2.3:
                for e in (-1, 1):
                    q = spline([(0, 0, 0), (0.03, 0.26, 0), (0.12, 0.47, 0), (0.23, 0.48, 0), (0.27, 0.37, 0), (0.2, 0.31, 0), (0.15, 0.37, 0)], 4)
                    s.tube(q * [e, 1, 1], 0.017, W, PAINT, 5, x=m, y=2.93, z=-4.1)
                s.ball(0.04, col=W, mat=PAINT, su=8, sv=6, x=m, y=2.98, z=-4.08)
        for y in (0.62, 2.9, 5.2):
            for a, b in [(-8.5, 8.5)] if not gap or y > 5 else [(-8.5, -gap), (gap, 8.5)]:
                s.box(b - a, 0.09, 0.09, W, PAINT, x=(a + b) / 2, y=y, z=-4.06, b=0.02, cut=1.5)
        for e in (-1, 1) if gap else ():
            s.box(0.12, 5.2, 0.12, '#dfe5d6', PAINT, x=e * gap, y=2.6, z=-4.08, b=0.02)
            with s.at(x=e * gap, z=-4.1, ry=e * -2.05):
                for x, y, w, h in ((-e * 0.8, 0.08, 1.6, 0.1), (-e * 0.8, 5.1, 1.6, 0.1), (-e * 1.58, 2.6, 0.1, 5.1)):
                    s.box(w, h, 0.09, W, PAINT, x=x, y=y, b=0.02)
                for k in (1, 2):
                    s.box(0.06, 5.1, 0.06, W, PAINT, x=-e * k * 0.53, y=2.6, b=0.02)
        light([s], far=0.8, rays=64)
        out[name] = s
    return out


@scene
def washing():
    """what hangs on the line. y = 0 is the line, every piece swings by itself"""
    out = {}
    pegs = lambda s, *xs: [s.box(0.05, 0.22, 0.07, c, LEATHER, x=x, y=0.0, z=0.0, b=0.015) for x, c in zip(xs, ('#d9b56a', '#7fa9b8', '#d98a7a', '#d9b56a'))]
    # the blue and white tracksuit that every pupil has worn
    s = Set(5)
    B, W = lin('#2f6fae'), lin('#f3efe4')
    wide = lambda v: 0.66 - 0.05 * (1 - v) + (-(max(0, v - 0.80) / 0.2) ** 1.6 * 0.36)

    def cloth(front):
        def f(u, v):
            z = 0.15 * math.sqrt(max(0, 1 - u * u)) * (0.75 + 0.25 * v)
            z += (1 - v) * 0.035 * math.sin(u * 8 + 1.5 * v) + 0.012 * math.sin(u * 19 + v * 9)
            return u * wide(v) * (1 if front else -1), -1.92 + 1.72 * v, z if front else -z

        def c(u, v):
            if v > 0.62:
                return B
            if 0.585 < v or (0.20 < v < 0.245 and front and u < 0.62 and u > -0.62):
                return B if v < 0.3 else W * 0.72
            return W * (0.94 + 0.06 * math.cos(u * 8))

        return f, c

    VS = np.unique(np.concatenate([np.linspace(0, 1, 19), [0.199, 0.201, 0.244, 0.246, 0.584, 0.586, 0.619, 0.621]]))
    for front in (True, False):
        f, c = cloth(front)
        s.sheet(f, np.linspace(-1, 1, 25), VS, c, CLOTH)
    for e in (-1, 1):
        arm = spline([(0.5, -0.36, 0), (0.74, -0.58, 0.01), (0.88, -1.05, 0.04), (0.95, -1.62, 0.06)], 6)
        s.tube(arm * [e, 1, 1], lambda q: 0.2 - 0.05 * q, B, CLOTH, 14, flat=0.62)
        s.tube((arm + [0.11, 0.05, 0.085])[2:-1] * [e, 1, 1], 0.022, W, CLOTH, 5)
        s.tube((arm + [0.05, 0.02, 0.115])[2:-1] * [e, 1, 1], 0.022, W, CLOTH, 5)
        s.tube([(e * 0.95, -1.6, 0.06), (e * 0.96, -1.75, 0.065)], 0.135, W * 0.9, CLOTH, 14, flat=0.62)
    s.tube([(-0.25, -0.24, 0), (-0.15, -0.14, 0.09), (0, -0.2, 0.14), (0.15, -0.14, 0.09), (0.25, -0.24, 0), (0.12, -0.12, -0.08), (-0.12, -0.12, -0.08)], 0.05, W, CLOTH, 8, closed=True)
    s.box(0.035, 1.55, 0.02, '#c7c2b4', METAL, y=-1.08, z=0.165, b=0.006, rx=-0.02)
    s.box(0.05, 0.1, 0.03, '#a9a79c', METAL, y=-0.42, z=0.175, b=0.01)
    s.cyl(0.085, 0.012, '#e9b23c', CLOTH, seg=16, x=0.33, y=-0.62, z=0.15, rx=math.pi / 2 - 0.1, b=0.003)
    s.leaf(0.11, 0.06, '#c23b2e', bend=0.1, n=2, x=0.33, y=-0.68, z=0.168)
    s.tube(spline([(0, -0.16, 0), (0, -0.02, 0), (0.05, 0.05, 0), (0.0, 0.1, 0), (-0.05, 0.05, 0)], 5), 0.016, '#8f9290', METAL, 6)
    light([s], far=0.6, rays=96)
    out['jacket'] = s
    for k, (name, a, b, h) in enumerate([('towel_red', '#f3b9a8', '#dd7463', 1.36), ('towel_blue', '#f6f0de', '#6b9ac2', 1.3), ('towel_gold', '#ffe3a1', '#eda63a', 1.42)]):
        s, a, b = Set(6 + k), lin(a), lin(b)
        fold = lambda u, v: 0.028 * math.sin(u * 7 + k * 2) * v + 0.02 * math.sin(u * 15 + k) * v * v
        c = lambda u, v: b if any(q < v * h < q + 0.055 for q in (h - 0.18, h - 0.30, h - 1.06)) else a * (0.97 + 0.05 * math.cos(u * 15 + k))
        VS = np.unique(np.concatenate([np.linspace(0, 1, 15)] + [np.array([q - 0.001, q + 0.001, q + 0.054, q + 0.056]) / h for q in (h - 0.18, h - 0.30, h - 1.06)]))
        for t in (1, -1):
            long = h if t > 0 else h * 0.86
            s.sheet(lambda u, v: (u * t * (0.41 - 0.02 * math.sin(v * 3)), 0.025 - v * long, t * (0.028 + 0.012 * v) + fold(u, v)), np.linspace(-1, 1, 21), VS[::-1], c, CLOTH, both=True)
        s.tube([(-0.41, 0.022, 0), (0.41, 0.022, 0)], 0.03, a, CLOTH, 8, cap=False)
        for i in range(27):
            x = -0.39 + i * 0.03
            s.rod((x, -h + 0.03, 0.04), (x + s.u(-0.01, 0.01), -h - 0.07, 0.04), 0.008, a, CLOTH, 4, cap=False)
        pegs(s, -0.3, 0.3)
        light([s], far=0.5, rays=64)
        out[name] = s
    s = Set(12)
    for x, t in ((-0.17, 0.06), (0.2, -0.05)):  # somebody still has small feet
        with s.at(x=x, rz=t):
            s.tube(spline([(0, -0.02, 0), (0, -0.3, 0), (0.02, -0.46, 0), (0.12, -0.56, 0.02), (0.25, -0.6, 0.03)], 5), lambda q: 0.085 if q < 0.93 else 0.05, '#c9463a', CLOTH, 10, flat=0.5)
            for y in (-0.06, -0.12):
                s.tube([(0, y, 0), (0, y - 0.03, 0)], 0.09, '#f3ece0', CLOTH, 10, flat=0.52)
            pegs(s, 0)
    light([s], far=0.4, rays=64)
    out['socks'] = s
    return out


@scene
def tools():
    """what you need to build a cage: lies on the table in the first chapter"""
    s = Set(7)
    with s.at(y=-0.10):
        # the plan, drawn on squared paper
        with s.at(x=-1.62, z=1.42, ry=0.5):
            s.sheet(lambda u, v: (u, 0.012 + 0.05 * max(0, abs(u) - 0.42) + 0.03 * max(0, v - 0.3), -v), np.linspace(-0.62, 0.62, 9), np.linspace(-0.45, 0.45, 5), '#eef0e6', PAPER, thick=0.008)
            for k in range(9):
                s.box(0.006, 0.002, 0.86, '#b9cfd8', PAPER, x=-0.52 + k * 0.13, y=0.022 + 0.05 * max(0, abs(-0.52 + k * 0.13) - 0.42), b=0.0005)
            for k in range(6):
                s.box(1.0, 0.002, 0.006, '#b9cfd8', PAPER, y=0.022, z=-0.36 + k * 0.14, b=0.0005)
            t = np.linspace(0, math.pi, 13)
            for q in [np.stack([0.2 * np.cos(t), 0 * t, -0.08 - 0.2 * np.sin(t)], 1)] + [np.array([(x, 0, -0.08), (x, 0, 0.25)]) for x in (-0.2, -0.1, 0, 0.1, 0.2)] + [np.array([(-0.25, 0, 0.25), (0.25, 0, 0.25)])]:
                s.tube(q, 0.008, '#3f6a9a', PAPER, 4, y=0.027)
        # gold wire
        with s.at(x=2.03, z=0.95):
            for k in range(5):
                s.ring(0.27 + 0.012 * (k % 3), 0.017, '#e8a62e', METAL, 30, 6, y=0.018 + k * 0.028, x=s.u(-0.01, 0.01), z=s.u(-0.01, 0.01), rx=s.u(-0.03, 0.03))
            s.tube(spline([(0.27, 0.13, 0), (0.24, 0.15, 0.25), (0.02, 0.06, 0.5), (-0.28, 0.02, 0.56)], 5), 0.015, '#e8a62e', METAL, 6)
        # pliers with red handles
        with s.at(x=1.3, z=1.72, ry=-0.45, y=0.05):
            for e in (-1, 1):
                s.tube(spline([(-0.02, 0, 0), (0.14, 0, e * 0.05), (0.36, 0, e * 0.13), (0.6, 0, e * 0.1)], 5), lambda q: 0.026 + 0.012 * math.sin(q * 3), '#c23b2e', LEATHER, 8)
                s.tube([(0.02, 0, 0), (-0.16, 0, -e * 0.035), (-0.3, 0, -e * 0.012)], lambda q: 0.045 * (1 - 0.72 * q), '#8f9698', METAL, 8)
            s.cyl(0.05, 0.07, '#a9b0b2', METAL, seg=12, y=-0.035)
        # a screwdriver, and the screws it lost
        with s.at(x=-0.62, z=2.02, ry=2.85, y=0.055):
            s.lathe([(0, -0.02), (0.045, 0), (0.055, 0.1), (0.05, 0.3), (0.035, 0.34), (0, 0.35)], 12, '#e3a83a', LEATHER, rz=-math.pi / 2)
            s.rod((0.34, 0, 0), (0.78, -0.02, 0), 0.018, '#b9c0c2', METAL, 8)
        for x, z in ((-0.12, 1.9), (0.02, 2.06), (0.2, 1.93), (-1.95, 0.72), (0.5, 2.1)):
            s.cyl(0.028, 0.014, '#d9b45a', METAL, seg=9, x=x, z=z)
            s.rod((x, 0.018, z), (x + s.u(-0.1, 0.1), 0.014, z + s.u(-0.1, 0.1)), 0.009, '#d9b45a', METAL, 5)
        # polish, and the rag for it
        with s.at(x=-2.12, z=0.2):
            s.cyl(0.19, 0.12, '#4f7f6a', PAINT, seg=24)
            s.cyl(0.196, 0.035, '#e6c98a', PAINT, seg=24, y=0.12)
            s.sheet(lambda u, v: (u * 0.42 + 0.02 * math.sin(v * 5), 0.17 + 0.05 * math.cos(u * 4) * math.cos(v * 3) - 0.16 * (u * u + v * v) ** 1.2 * 0.7, v * 0.34), np.linspace(-1, 1, 13), np.linspace(1, -1, 11), lambda u, v: lin('#e3d3b4') if (int((u + 1) * 5) + int((v + 1) * 4)) % 2 else lin('#d98f7a'), CLOTH, both=True, ry=0.4)
    mug(s, '#f5f1e6', '#2f6fae', '#d9d2c2', x=-2.15, y=-0.05, z=-3.3, ry=2.4)
    # more bars lean against the wall
    for k in range(6):
        s.rod((2.62 + k * 0.075, -3.18, -1.95 + 0.05 * (k % 3)), (2.8 + k * 0.06, -0.62 - 0.12 * (k % 4), -2.72 + 0.02 * (k % 2)), 0.034, '#a87a34', METAL, 8)
    s.tube(spline([(2.62, -1.86, -2.3), (2.86, -1.86, -2.2), (3.14, -1.82, -2.3), (2.9, -1.82, -2.48)], 4, closed=True), 0.022, '#c23b2e', CLOTH, 6, closed=True)
    t = Set()
    t.box(5, 0.2, 5, '#8d5632', y=-0.2, b=0.01, cut=0.8)
    t.box(18, 0.34, 1.5, '#d9c3a0', y=-0.22, z=-3.7, b=0.01, cut=0.8)
    light([s], far=0.5, rays=96, extra=[t])
    return {'tools': s}


@scene
def dinner():
    """it has been kept warm the whole time"""
    s = Set(11)
    T = -0.10  # the table

    def rice(x, z, ry):
        with s.at(x=x, y=T, z=z, ry=ry):
            s.lathe([(0, 0.0), (0.12, 0), (0.13, 0.03), (0.17, 0.06), (0.235, 0.14), (0.265, 0.225), (0.276, 0.25), (0.268, 0.262), (0.25, 0.235), (0.23, 0.19)], 34, '#f4f1e8', GLAZE)
            s.lathe([(0.262, 0.205), (0.271, 0.229)], 34, '#3f74ad', GLAZE)
            for i in range(12):
                a = i * TAU / 12
                s.leaf(0.08, 0.045, '#3f74ad', bend=0.1, n=2, x=0.213 * math.cos(a), y=0.10, z=0.213 * math.sin(a), ry=math.pi / 2 - a, rx=0.62)
            f = lambda a, d: 0.205 + 0.095 * (1 - (d / 0.235) ** 2) + 0.006 * math.sin(a * 9 + d * 60)
            s.sheet(lambda a, d: (d * math.cos(a), f(a, d), d * math.sin(a)), np.linspace(0, TAU, 33), np.linspace(0.0, 0.238, 7), '#fffaf0', PLASTER)
            for i in range(46):
                a, d = s.u(0, TAU), 0.225 * math.sqrt(s.u())
                s.ball(0.017, 0.008, 0.008, '#fffdf6', PAPER, su=5, sv=4, x=d * math.cos(a), y=f(a, d) + 0.003, z=d * math.sin(a), ry=s.u(0, 3), rz=s.u(-0.4, 0.4))
            for e in (0, 0.045):
                s.tube([(-0.36, 0.292, 0.09 + e), (0.62, 0.262, -0.03 + e * 1.6)], lambda q: 0.0125 - 0.005 * q, '#8a4a2a', WOODX + 5, 7)

    rice(-1.38, -1.0, 0.5)
    rice(-0.72, -0.58, -0.35)
    rice(0.02, -0.44, 0.15)
    rice(0.62, -0.86, -0.9)

    def plate(R, h, rim='#3f74ad'):
        s.lathe([(0, 0), (R * 0.6, 0), (R * 0.62, 0.02), (R * 0.96, h * 0.9), (R, h), (R * 0.985, h + 0.012), (R * 0.9, h * 0.86, rim), (R * 0.86, h * 0.8, '#f6f4ec'), (R * 0.6, 0.045), (0, 0.04)], 44, '#f6f4ec', GLAZE)

    # tomatoes and eggs
    with s.at(x=-0.42, y=T, z=-1.52):
        plate(0.42, 0.13)
        for i in range(26):
            a, d = s.u(0, TAU), 0.29 * math.sqrt(s.u())
            egg = i % 2
            s.ball(s.u(0.05, 0.085), s.u(0.03, 0.05), s.u(0.045, 0.075), mix('#f2b93a', '#f8d56a', s.u()) if egg else mix('#d43c22', '#ee6a3a', s.u()), GLAZE if not egg else MATTE, su=8, sv=6, x=d * math.cos(a), y=0.09 + 0.09 * (1 - d / 0.3) + s.u(0, 0.03), z=d * math.sin(a), ry=s.u(0, 3), rz=s.u(-0.6, 0.6))
        for i in range(14):
            a, d = s.u(0, TAU), s.u(0, 0.24)
            s.ring(0.018, 0.006, '#7fb04a', LEAF, 7, 4, x=d * math.cos(a), y=0.2 + 0.05 * (1 - d / 0.24), z=d * math.sin(a), rx=s.u(-0.6, 0.6))
    # greens
    with s.at(x=-1.55, y=T, z=-1.72):
        plate(0.4, 0.12)
        for i in range(26):
            a = s.u(0, TAU)
            d = s.u(0, 0.2)
            s.leaf(s.u(0.2, 0.34), s.u(0.1, 0.17), mix('#3f7a33', '#6fa545', s.u()), bend=s.u(0.6, 1.4), n=3, x=d * math.cos(a), y=0.08 + s.u(0, 0.09), z=d * math.sin(a), ry=s.u(0, 6.3), rx=s.u(0.7, 1.4))
        for i in range(9):
            a = s.u(0, TAU)
            s.ball(0.028, 0.02, 0.024, '#f3ead0', MATTE, su=6, sv=4, x=0.16 * math.cos(a), y=0.19, z=0.16 * math.sin(a))
    # a fish, because somebody comes home
    with s.at(x=0.6, y=T, z=-1.88, ry=0.22):
        with s.at(sx=1.55):
            plate(0.42, 0.1)
        q = np.linspace(0, 1, 15)
        body = np.column_stack([-0.46 + 0.84 * q, 0.11 + 0.012 * np.sin(q * 3), 0.03 * np.sin(q * 5)])
        s.tube(body, lambda t: 0.135 * math.sqrt(max(0.004, 1 - ((t - 0.4) / 0.4) ** 2)) if t < 0.4 else 0.022 + 0.113 * (1 - ((t - 0.4) / 0.6) ** 1.5), '#a8622c', GLAZE, 14, flat=0.62)
        s.slab([(0.34, -0.02), (0.56, -0.13), (0.52, 0.0), (0.57, 0.12), (0.34, 0.03)], 0.02, '#8a4c22', GLAZE, y=0.11, rx=-math.pi / 2)
        s.ball(0.02, col='#f4f1e6', mat=GLAZE, su=8, sv=6, x=-0.38, y=0.165, z=0.06)
        for i in range(3):
            s.box(0.012, 0.012, 0.13, '#f0d3a4', MATTE, x=-0.16 + i * 0.13, y=0.196 - 0.006 * i, z=0.02, ry=0.35, b=0.003)
        for i in range(20):
            x = s.u(-0.26, 0.24)
            s.tube(spline([(x, 0.2, -0.1), (x + s.u(-0.06, 0.06), 0.225, 0), (x + s.u(-0.1, 0.1), 0.19, 0.12)], 3), 0.007, mix('#86b552', '#e3ecc0', s.u()) if i % 4 else '#d9502e', LEAF, 5)
    # pickles, vinegar
    with s.at(x=1.02, y=T, z=-0.42):
        plate(0.19, 0.06)
        for i in range(12):
            a, d = s.u(0, TAU), 0.1 * math.sqrt(s.u())
            s.box(0.05, 0.03, 0.03, mix('#d9a63a', '#b9702a', s.u()), GLAZE, x=d * math.cos(a), y=0.055 + s.u(0, 0.03), z=d * math.sin(a), ry=s.u(0, 3), b=0.008)
    with s.at(x=-2.0, y=T, z=-1.3):
        s.lathe([(0, 0), (0.1, 0), (0.105, 0.02), (0.105, 0.3), (0.09, 0.36), (0.035, 0.45), (0.035, 0.53, '#c23b2e'), (0.045, 0.53), (0.045, 0.6), (0, 0.6)], 20, '#4a2a1c', GLASS)
        s.lathe([(0.107, 0.08), (0.107, 0.27)], 20, '#efd9a0', PAPER)
    # the pot stands on a ring of straw
    with s.at(x=1.36, y=T, z=-1.18):
        for k in range(3):
            s.ring(0.42 - k * 0.09, 0.03, mix('#c9a25a', '#a8803f', k / 3), WOODX, 30, 7, y=0.0)
        with s.at(y=0.025):
            s.lathe([(0, 0), (0.36, 0), (0.41, 0.02), (0.435, 0.06), (0.45, 0.3), (0.45, 0.33), (0.435, 0.34)], 44, '#4d6478', GLAZE)
            s.lathe([(0.442, 0.115), (0.451, 0.12), (0.4535, 0.15), (0.446, 0.155)], 44, '#e9e2cf', GLAZE)
            for k in (-1, 1):
                s.tube(spline([(k * 0.43, 0.24, -0.09), (k * 0.56, 0.255, -0.07), (k * 0.585, 0.25, 0), (k * 0.56, 0.255, 0.07), (k * 0.43, 0.24, 0.09)], 4), 0.022, '#2f3a44', PAINT, 7)
    t = Set()
    t.box(5, 0.2, 5, '#8d5632', y=T - 0.1, b=0.01, cut=0.8)
    l = Set()
    l.lathe([(0.41, 0.0), (0.452, 0.0), (0.455, 0.015), (0.43, 0.045), (0.26, 0.105), (0.07, 0.13), (0.05, 0.14), (0.045, 0.17), (0.075, 0.19), (0.085, 0.21), (0.07, 0.225), (0, 0.23)], 44, '#5d778c', GLAZE)
    l.lathe([(0.27, 0.1035), (0.3, 0.095)], 44, '#e9e2cf', GLAZE)
    light([s], far=0.5, rays=128, extra=[t])
    light([l], far=0.3, rays=48)
    return {'dinner': s, 'lid': l}


@scene
def pigeon():
    """somebody's pigeons go round over the roofs. The wings point up; turned over they point down"""
    s = Set()
    s.ball(0.26, 0.085, 0.08, '#8d8f96', su=8, sv=6)
    s.ball(0.07, 0.065, 0.06, '#6d7a80', su=8, sv=6, x=0.24, y=0.03)
    s.slab([(-0.2, -0.05), (-0.42, -0.1), (-0.44, 0.1), (-0.2, 0.05)], 0.015, '#6f727a', rx=-math.pi / 2)
    for k in (-1, 1):
        s.sheet(lambda u, v: (0.13 - 0.05 * u - v * (0.2 - 0.08 * u) - 0.12 * u * u, 0.03 + 0.3 * u - 0.12 * u * u, k * 0.62 * u), np.linspace(0, 1, 5), np.linspace(0, 1, 3), lambda u, v: mix('#a9abb0', '#5b5d66', u), both=True)
    return {'pigeon': s}


@scene
def roofs():
    """what can be seen from the window: other people's windows"""
    s = Set(8)
    for i, (x, z, b, f, c) in enumerate([
        (-25, -29, 7, 7, '#c9a07a'), (-15.6, -27, 8, 8, '#d3aa84'), (-8.6, -33, 5, 6, '#c69a86'),
        (0.9, -40, 7, 3, '#d8b48c'), (8.6, -29, 6, 9, '#cfa27c'), (15.6, -34, 6, 7, '#c9a88e'), (23, -27, 8, 5, '#d5ae82'), (31, -36, 7, 8, '#c79c7e')]):  # fmt: skip
        flats(s, x, z, b, f, c, seed=i + 3)
    # lower roofs in front of them, with tiles on
    r = np.random.default_rng(5)
    for i, (x, z, w, y) in enumerate([(-13, -18, 9, -3.0), (-3.4, -21, 8, -3.6), (6.2, -17.5, 9, -2.9), (15.5, -19, 9, -3.2), (-22, -20, 8, -2.6)]):
        c = lin(r.choice(['#8f6a58', '#7f7468', '#9a5f48']))
        for k in (0, 1):
            US, VS = np.linspace(-w / 2, w / 2, int(w * 5) + 1), np.linspace(0, 1, 3)
            s.sheet(lambda u, v: (x + u, y + 1.35 * v + 0.05 * abs(math.sin(u * 5 * math.pi / 2)), z + (2.6 * (1 - v)) * (1 if k == 0 else -1)), US if k == 0 else US[::-1], VS, lambda u, v: c * (0.8 + 0.3 * abs(math.sin(u * 5 * math.pi / 2))), MATTE)
        s.box(w, 0.16, 0.22, c * 0.7, MATTE, x=x, y=y + 1.42, z=z, b=0.05)
        s.box(w - 0.6, 6, 4.4, '#cdb18c', PLASTER, x=x, y=y - 3.0, z=z, b=0.02)
        s.block(0.5, 0.9, 0.5, '#a5806a', PLASTER, x=x + w * 0.27, y=y + 0.9, z=z - 0.3, b=0.03)
        s.block(0.6, 0.12, 0.6, '#8a6a56', PLASTER, x=x + w * 0.27, y=y + 1.8, z=z - 0.3, b=0.03)
    for i in range(17):
        x = -26 + i * 3.3 + r.uniform(-0.8, 0.8)
        crown(s, x, -3.6 + r.uniform(-0.7, 0.5) - (1.0 if abs(x) < 4 else 0), -15.5 - r.uniform(0, 7), r.uniform(1.3, 2.1), mix('#6d8a4a', '#8f9a50', r.random()), mix('#c2c47a', '#e0c480', r.random()), seed=i + 20)
    light([s], far=1.8, rays=72)
    # far away, where they are still building
    t = Set(9)
    for x, z, w, h in [(-34, -54, 5, 19), (-27, -57, 4, 23), (-19.5, -58, 4.4, 17), (14.5, -56, 4.6, 17), (20.5, -58, 4, 23), (26.5, -56, 4.4, 19), (37, -55, 6, 18)]:
        t.box(w, h, 3, '#c09a80', PLASTER, x=x, y=-12 + h / 2, z=z, b=0.05)
        for k in range(int(h / 0.9) - 2):
            t.box(w * 0.92, 0.3, 0.05, '#8f7a6c', MATTE, x=x, y=-11 + k * 0.9, z=z + 1.53, b=0.01)
    X, Z, H = 9.4, -52, 7.0
    t.rod((X, -12, Z), (X, H, Z), 0.11, '#a8604a', PAINT, 4)
    t.rod((X - 3.2, H - 0.5, Z), (X + 7.5, H - 0.5, Z), 0.08, '#a8604a', PAINT, 4)
    t.rod((X, H + 0.9, Z), (X + 5.5, H - 0.5, Z), 0.025, '#a8604a', PAINT, 4)
    t.rod((X, H + 0.9, Z), (X - 2.8, H - 0.5, Z), 0.025, '#a8604a', PAINT, 4)
    t.rod((X, H - 0.5, Z), (X, H + 0.9, Z), 0.07, '#a8604a', PAINT, 4)
    t.block(1.1, 0.7, 0.5, '#8d8578', PLASTER, x=X - 2.7, y=H - 1.1, z=Z)
    t.rod((X + 5, H - 0.5, Z), (X + 5, H - 3.6, Z), 0.02, '#6d5a50', PAINT, 4)
    # wires, on which others sit
    for x in (-19.5, 17.5):
        t.rod((x, -9, -13.5), (x, 1.75, -13.5), 0.09, '#8b7a68', WOODY, 7)
        t.rod((x - 0.55, 1.35, -13.5), (x + 0.55, 1.35, -13.5), 0.05, '#7a6a5a', WOODX, 6)
    for k in (-0.5, 0, 0.5):
        u = np.linspace(0, 1, 25)
        t.tube(np.column_stack([-19.5 + k + 37 * u, 1.42 - 5.2 * u * (1 - u), 0 * u - 13.5 + k * 0.4]), 0.018, '#6b5a4c', MATTE, 4, cap=False)
    s.add(t)
    return {'roofs': s}


# ------------------------------------------------------------------ 2: a seat by the window
def oval(t, rx, ry, e=3.0):
    C, S = math.cos(t), math.sin(t)
    q = (abs(C) ** e + abs(S) ** e) ** (-1 / e)
    return C * q * rx, S * q * ry


def goose_sign(s, k, col, **pos):
    """the mark of the airline: a goose in a ring"""
    with s.at(k=k, **pos):
        s.ring(1.0, 0.07, col, PAINT, 32, 6, rx=math.pi / 2)
        s.slab([(-0.72, -0.02), (-0.30, 0.02), (-0.42, 0.62), (0.0, 0.18), (0.38, 0.14), (0.62, 0.30), (0.80, 0.24), (0.62, 0.14), (0.40, -0.06), (0.05, -0.18), (-0.35, -0.16)], 0.05, col, PAINT)


@scene
def cabin():
    s = Set(31)
    bend = lambda y: -2.7 + 0.03 * (y - 1.6) ** 2 * (1 if y > 1.6 else 0.55)
    WALL, RIM, NAVY, NAVY2 = '#cdd4d8', '#e9edef', '#34506e', '#4a6d90'
    ang = np.unique(np.concatenate([np.linspace(0, TAU, 49), [math.atan2(3.55, 1.75), math.pi - math.atan2(3.55, 1.75), math.pi + math.atan2(3.55, 1.75), TAU - math.atan2(3.55, 1.75)]]))
    for k in range(-3, 4):
        X, Y = -0.35 + k * 3.5, 2.15
        P, N, I = [], [], []
        ts = (0, 0.1, 0.28, 0.55, 1)
        for a in ang:
            x0, y0 = oval(a, 1.13, 1.53)
            C, S = math.cos(a), math.sin(a)
            r = min(1.75 / max(abs(C), 1e-6), 3.55 / max(abs(S), 1e-6))
            for t in ts:
                x, y = x0 + (C * r - x0) * t, y0 + (S * r - y0) * t
                P.append((X + x, Y + y, bend(Y + y)))
                d = (bend(Y + y + 0.01) - bend(Y + y - 0.01)) / 0.02
                N.append(unit((0, -d, 1)))
        m = len(ts)
        for i in range(len(ang) - 1):
            for j in range(m - 1):
                a, b, c, d = i * m + j, i * m + j + 1, (i + 1) * m + j + 1, (i + 1) * m + j
                I += [(a, b, c), (a, c, d)]
        s.put(P, N, I, WALL, LEATHER)
        prof = [(0.03, -0.01), (0.02, 0.035), (-0.03, 0.05), (-0.10, 0.03), (-0.135, -0.02), (-0.17, -0.14), (-0.21, -0.34), (-0.24, -0.50), (-0.30, -0.52)]
        f = lambda a, j: (lambda q: (X + q[0], Y + q[1], bend(Y + q[1]) + prof[int(j)][1]))(oval(a, 1.13 + prof[int(j)][0], 1.53 + prof[int(j)][0]))
        s.sheet(f, np.linspace(0, TAU, 49), np.arange(len(prof)), lambda a, j: lin(RIM) * (1 if j < 7 else 0.55), LEATHER)
        # the blind, pulled down a little further by some than by others
        down = {-1: 0.62, 2: 0.45, -2: 0.2}.get(k, 0.16)
        top, bot = 1.36, 1.36 - 2.72 * down
        n = 12
        ys = np.linspace(bot, top, n)
        half = lambda y: 0.93 * (max(0.0, 1 - abs(y / 1.36) ** 3)) ** (1 / 3) if abs(y) < 1.36 else 0.0
        s.sheet(lambda u, v: (X + u * half(v), Y + v, bend(Y + v) - 0.30 + 0.01 * math.sin(v * 40)), np.linspace(-1, 1, 7), ys, '#dfe3e2', LEATHER)
        s.box(max(0.2, half(bot) * 2 - 0.02), 0.07, 0.06, '#c3c9cc', LEATHER, x=X, y=Y + bot, z=bend(Y + bot) - 0.28, b=0.02)
        s.box(0.34, 0.05, 0.06, '#aab2b8', LEATHER, x=X, y=Y + bot + 0.05, z=bend(Y + bot) - 0.25, b=0.02)
        s.cyl(0.028, 0.004, '#8fa3b0', GLASS, seg=10, x=X + 0.02, y=Y - 1.02, z=bend(Y - 1.02) - 0.49, rx=math.pi / 2, b=0.001)
        # the gap between two panels, and the screws that hold them
        s.tube([(X + 1.75, y, bend(y) + 0.004) for y in np.linspace(-0.6, 5.2, 12)], 0.022, '#7f8b94', LEATHER, 6)
        # warm air comes from down here
        for i in range(13):
            s.box(0.13, 0.36, 0.05, '#5c666e', MATTE, x=X - 1.45 + i * 0.242, y=-1.25, z=-2.52, b=0.02)
    s.sheet(lambda u, v: (u, -0.56 - v * 2.55, -2.62 + 0.10 * min(1, v * 6)), np.linspace(-12.5, 12.5, 40), np.linspace(0, 1, 13)[::-1], '#b3bcc2', LEATHER)
    s.box(25, 0.10, 0.34, '#dfe4e6', LEATHER, y=-0.50, z=-2.50, b=0.04, cut=0.9)
    s.box(25, 0.16, 0.12, '#8d99a3', LEATHER, y=-1.78, z=-2.50, b=0.03, cut=1.5)
    # the light under the lockers, the lockers, the ceiling
    s.sheet(lambda u, v: (u, 5.18 + 0.55 * v, -2.42 + 0.55 * v ** 2.2), np.linspace(-12.5, 12.5, 24), np.linspace(0, 1, 6), '#dfe4e6', LEATHER)
    s.box(25, 0.06, 0.05, '#ffe9c4', LAMP + 1, y=5.14, z=-2.34, b=0.015)
    s.box(25, 0.07, 0.10, '#aab4bb', LEATHER, y=5.07, z=-2.36, b=0.02)
    s.box(25, 0.30, 3.0, '#c6ced3', LEATHER, y=6.0, z=-0.7, b=0.10, cut=0.8)
    s.rbox(25, 2.4, 2.9, '#d9dfe2', LEATHER, r=0.45, cut=0.9, y=7.4, z=-0.75)
    s.box(25, 0.2, 9, '#cfd6da', LEATHER, y=9.2, z=2, b=0.05, cut=1.8)
    for k in range(-2, 3):
        X = -0.2 + k * 5.0
        s.box(0.05, 2.2, 0.03, '#98a4ad', MATTE, x=X + 2.5, y=7.35, z=0.72, b=0.01)
        s.box(0.7, 0.16, 0.08, '#8d99a3', LEATHER, x=X, y=6.55, z=0.73, b=0.03)
        s.box(1.9, 0.08, 1.3, '#aeb8bf', LEATHER, x=X, y=5.83, z=-0.4, b=0.03)
        for e in (-0.55, 0, 0.55):
            s.cyl(0.12, 0.06, '#e9edef', LEATHER, seg=16, x=X + e, y=5.75, z=-0.1)
            s.cyl(0.075, 0.03, '#fff0d0', LAMP + 1, seg=14, x=X + e, y=5.735, z=-0.1, b=0.005)
            s.ball(0.085, 0.06, 0.085, '#5c666e', LEATHER, su=12, sv=6, x=X + e, y=5.76, z=-0.65)
    # carpet
    US, VS = np.linspace(-12.5, 12.5, 60), np.linspace(-2.6, 8, 28)
    s.sheet(lambda u, v: (u, -3.05, v), US, VS[::-1], lambda u, v: mix('#33465e', '#3f5874', 0.5 + 0.5 * math.sin(u * 3.1) * math.sin(v * 3.1)), CARPET)

    def seat(back):
        """seen from the side: a shell, five cushions on it, a headrest. back: the back of the one in front, with everything that is in it"""
        s.rbox(0.24, 6.5, 3.30, '#76848f', LEATHER, r=0.09, cut=0.8, x=-0.44)
        for k in range(5):
            q = [0.07, 0.14, 0.10, 0.03, 0.0][k]
            s.rbox(0.72 + q, 1.03, 2.36, mix(NAVY, NAVY2, 0.10 * (k % 2)), CLOTH, r=0.13, cut=0.5, puff=0.035, x=0.02 + q / 2, y=-2.55 + k * 1.0)
        for e in (-1, 1):  # what holds you when it shakes
            s.rbox(0.92, 4.9, 0.46, mix(NAVY, NAVY2, 0.25), LEATHER, r=0.16, cut=0.6, x=0.06, y=-0.58, z=e * 1.36)
            y = np.linspace(-2.75, 1.65, 34)
            for a, b in zip(y[::1], y[1::1]):
                s.rod((-0.17, a, e * 1.594), (-0.17, a + (b - a) * 0.55, e * 1.594), 0.009, '#9fc0de', CLOTH, 4, cap=False)
        s.rbox(0.66, 1.62, 2.52, NAVY2, LEATHER, r=0.20, cut=0.42, puff=0.03, x=0.12, y=2.98)
        for e in (-1, 1):
            s.rbox(0.40, 1.30, 0.42, NAVY2, LEATHER, r=0.15, cut=0.5, x=0.34, y=2.92, z=e * 1.22, ry=e * 0.42)
            s.rod((0.0, 1.7, e * 0.6), (0.0, 2.4, e * 0.6), 0.04, '#b9c2c8', METAL, 8)
        s.rbox(0.70, 1.02, 2.10, '#eef1f2', CLOTH, r=0.21, cut=0.4, puff=0.03, x=0.115, y=3.34)
        s.box(0.012, 0.05, 1.7, '#d5533c', CLOTH, x=0.488, y=2.96, b=0.004)
        goose_sign(s, 0.20, '#d5533c', x=0.115, y=3.36, z=1.058)
        goose_sign(s, 0.26, '#d5533c', x=0.492, y=3.40, z=0, ry=math.pi / 2)
        if not back:
            return
        # behind it: a screen, a table that folds down, a pocket
        with s.at(x=-0.545, ry=-math.pi / 2):  # now x runs along the seat, z comes out of its back
            s.box(2.9, 5.9, 0.05, '#8794a0', LEATHER, y=-0.1, b=0.02, cut=0.6)
            s.box(2.06, 1.34, 0.07, '#15191e', LEATHER, y=2.0, z=0.04, b=0.03)
            for k in range(3):
                s.cyl(0.03, 0.01, '#59646d', LEATHER, seg=9, x=0.75 + k * 0.1, y=1.385, z=0.07, rx=math.pi / 2, b=0.002)
            s.rbox(2.30, 1.52, 0.12, '#b6c0c7', LEATHER, r=0.05, cut=0.5, y=0.42, z=0.04)
            s.box(2.02, 1.24, 0.012, '#a3aeb6', LEATHER, y=0.42, z=0.096, b=0.004)
            s.ring(0.22, 0.012, '#87939c', LEATHER, 24, 5, x=0.62, y=0.42, z=0.102, rx=math.pi / 2)
            s.box(0.34, 0.15, 0.10, '#e3e8ea', LEATHER, y=1.235, z=0.10, b=0.04)
            s.rbox(2.42, 1.34, 0.22, NAVY2, CLOTH, r=0.09, cut=0.4, puff=0.05, y=-1.32, z=0.10)
            s.tube([(-1.18, -0.66, 0.16), (0, -0.70, 0.20), (1.18, -0.66, 0.16)], 0.035, '#1f2f42', CLOTH, 7)
            s.box(0.86, 1.18, 0.02, '#f3f1ea', PAPER, x=-0.62, y=-0.62, z=0.05, rz=0.04, b=0.004)
            s.box(0.86, 0.26, 0.022, '#d5533c', PAPER, x=-0.63, y=-0.18, z=0.052, rz=0.04, b=0.004)
            for k in range(4):
                s.box(0.15, 0.13, 0.004, '#7f98ad', PAPER, x=-0.92 + k * 0.19, y=-0.44, z=0.063, rz=0.04, b=0.001)
            s.box(0.92, 1.24, 0.03, '#5fa0b8', PAPER, x=0.28, y=-0.66, z=0.02, rz=-0.05, b=0.006)
            s.ball(0.22, 0.22, 0.012, '#f6d58a', PAPER, su=14, sv=6, x=0.34, y=-0.32, z=0.036)
            s.box(0.44, 0.82, 0.015, '#e9e4d6', PAPER, x=0.93, y=-0.62, z=0.05, rz=0.06, b=0.004)
            s.tube(spline([(0.95, -0.55, 0.17), (1.02, -0.2, 0.2), (0.86, 0.1, 0.17), (1.05, 0.55, 0.15), (1.0, 1.0, 0.14), (0.86, 1.38, 0.09)], 6), 0.014, '#20262d', LEATHER, 6)

    with s.at(x=-3.15, y=1.6, rz=0.13):
        seat(False)
    with s.at(x=4.80, y=1.6, rz=0.10):
        seat(True)
    # what I sit on
    s.rbox(5.5, 0.64, 3.40, NAVY, CLOTH, r=0.17, cut=0.32, x=-0.10, y=-0.465)
    s.rbox(5.3, 0.50, 3.10, '#5d6a75', LEATHER, r=0.12, cut=0.8, x=-0.10, y=-1.00)
    for e in (-1, 1):
        s.tube(spline([(-2.66, -0.30, e * 1.69), (2.46, -0.30, e * 1.69)], 1), 0.018, '#8fb0cf', CLOTH, 6)
        x = np.linspace(-2.45, 2.3, 60)
        for a in x:
            s.rod((a, -0.146, e * 1.42), (a + 0.045, -0.146, e * 1.42), 0.009, '#7fa3c6', CLOTH, 4, cap=False)
    for x in (-2.1, 1.9):
        s.box(0.22, 1.7, 2.4, '#98a4ad', METAL, x=x, y=-2.1, b=0.05)
    # arm rest on the window side
    s.rbox(4.3, 0.30, 0.50, '#59697a', LEATHER, r=0.13, cut=0.5, x=-0.2, y=1.00, z=-1.98)
    s.rbox(4.1, 0.40, 0.18, '#aab4bb', LEATHER, r=0.06, cut=0.6, x=-0.2, y=0.74, z=-1.98)
    s.cyl(0.075, 0.03, '#d3dadd', METAL, seg=14, x=1.45, y=0.76, z=-1.89, rx=math.pi / 2)
    s.cyl(0.04, 0.02, '#20262d', LEATHER, seg=10, x=1.12, y=0.76, z=-1.89, rx=math.pi / 2)
    # the belt goes round the cage
    s.lathe([(1.545, 0.70), (1.60, 0.70), (1.612, 0.72), (1.612, 0.94), (1.60, 0.96), (1.545, 0.96)], 72, '#26364a', CLOTH)
    for y in (0.745, 0.915):
        s.lathe([(1.611, y), (1.618, y + 0.006), (1.611, y + 0.012)], 72, '#5f7f9f', CLOTH)
    s.rbox(0.66, 0.44, 0.12, '#dfe6ea', METAL, r=0.05, x=-0.18, y=0.83, z=1.61)
    s.box(0.50, 0.30, 0.05, '#c9d2d8', METAL, x=-0.18, y=0.83, z=1.675, b=0.02)
    goose_sign(s, 0.10, '#d5533c', x=-0.18, y=0.83, z=1.703)
    for a, b in (((-1.35, 0.80, 0.92), (-2.80, 0.05, 1.30)), ((1.22, 0.80, 1.08), (2.45, 0.02, 1.30))):
        a, b = np.array(a), np.array(b)
        q = np.linspace(0, 1, 7)
        s.sheet(lambda u, v: a + (b - a) * u + np.array([0, (v - 0.5) * 0.25 - 0.10 * math.sin(math.pi * u), 0.02 * math.sin(u * 5)]), q, [0, 1], '#26364a', CLOTH, thick=0.03)
    cage = Set()
    cage.cyl(1.68, 0.12, '#e8a62e', seg=40, y=-0.10)
    light([s], far=1.5, rays=96, extra=[cage])
    # the map on the screen, in the place where the screen is
    m = Set()
    with m.at(x=4.80, y=1.6, rz=0.10):
        with m.at(x=-0.545, ry=-math.pi / 2):
            with m.at(y=2.0, z=0.08):
                m.flat(1.84, 1.14, '#17456e', SCREEN + 5)
                for poly, c in (([(-0.92, 0.1), (-0.62, 0.02), (-0.44, 0.2), (-0.36, 0.42), (-0.5, 0.57), (-0.92, 0.57)], '#3c8a63'), ([(-0.92, -0.32), (-0.72, -0.2), (-0.66, -0.38), (-0.8, -0.57), (-0.92, -0.57)], '#3c8a63'), ([(0.92, 0.57), (0.46, 0.57), (0.5, 0.36), (0.62, 0.16), (0.7, -0.08), (0.84, -0.3), (0.92, -0.34)], '#3c8a63')):
                    m.slab(poly, 0.004, c, SCREEN + 5, z=0.003)
                for k in range(17):
                    t = k / 16
                    m.flat(0.035, 0.014, '#ffd070', SCREEN + 7, x=-0.55 + 1.13 * t, y=0.16 + 0.75 * t * (1 - t) - 0.05 * t, z=0.008, rz=0.65 - 1.3 * t)
                for x, y in ((-0.58, 0.15), (0.61, 0.10)):
                    m.cyl(0.035, 0.004, '#ff8a4a', SCREEN + 7, seg=12, x=x, y=y, z=0.006, rx=math.pi / 2, b=0.001)
    d = Set()
    d.slab([(0.09, 0), (0.03, 0.012), (0.0, 0.075), (-0.025, 0.075), (-0.012, 0.012), (-0.06, 0.01), (-0.075, 0.032), (-0.088, 0.032), (-0.08, 0), (-0.088, -0.032), (-0.075, -0.032), (-0.06, -0.01), (-0.012, -0.012), (-0.025, -0.075), (0, -0.075), (0.03, -0.012)], 0.004, '#ffffff', SCREEN + 7)
    return {'cabin': s, 'cabin_map': m, 'cabin_here': d}


@scene
def outside():
    """the wing, and two clouds of which there are many"""
    s = Set(32)
    # from the root to the tip: leading edge, trailing edge, height, thickness
    span = [(0.0, 11.5, 3.0, -1.2, 0.85), (0.35, 8.8, 2.4, -0.35, 0.55), (0.7, 6.0, 1.6, 0.35, 0.33), (1.0, 3.6, 1.0, 1.0, 0.16)]
    g = lambda t, i: float(np.interp(t, [q[0] for q in span], [q[i] for q in span]))
    foil = [(1.0, 0.0), (0.97, 0.22), (0.85, 0.42), (0.6, 0.5), (0.3, 0.32), (0.0, 0.03), (0.0, -0.03), (0.3, -0.2), (0.7, -0.34), (0.95, -0.2), (1.0, 0.0)]
    pt = lambda t, k: (g(t, 2) + (g(t, 1) - g(t, 2)) * foil[int(k)][0], g(t, 3) + g(t, 4) * foil[int(k)][1], -4.2 - 23 * t)
    s.sheet(pt, np.linspace(0, 1, 22), np.arange(len(foil))[::-1], lambda t, k: lin('#d3dade') * (0.82 if int(t * 21) % 5 == 0 else 1) * (0.7 if k in (4, 5) else 1), PAINT)
    # the winglet, in the colour of the airline
    tip = np.array(pt(1, 5)), np.array(pt(1, 0))
    for e in (1, -1):
        s.sheet(lambda u, v: (tip[0][0] + (tip[1][0] - tip[0][0]) * (u * (1 - 0.55 * v)) - 0.9 * v, 1.0 + 2.1 * v, -27.2 - 0.5 * v + e * 0.06 * math.sin(math.pi * u) * (1 - v * 0.6)), np.linspace(0, 1, 7)[::e], np.linspace(0, 1, 7), lambda u, v: mix('#e9edef', '#c8695a', 1 if v > 0.25 else 0), PAINT)
    for t in (0.18, 0.40, 0.62):  # the housings of the flaps
        x, y, z = g(t, 2), g(t, 3) - 0.12, -4.2 - 23 * t
        s.ball(1.1, 0.16, 0.2, '#c3ccd1', PAINT, su=12, sv=8, x=x - 0.1, y=y, z=z)
    for t in np.linspace(0.1, 0.92, 7):
        a, b = np.array(pt(t, 4)), np.array(pt(t, 1))
        s.tube([a + [0, 0.02, 0], (a + b) / 2 + [0, 0.09 * g(t, 4), 0], b + [0, 0.02, 0]], 0.012, '#8d99a3', PAINT, 4)
    light([s], far=1.5, rays=48)
    out = {'wing': s}
    for k in range(2):
        c, r = Set(40 + k), np.random.default_rng(50 + k)
        n = 15
        x = r.uniform(-1, 1, n)
        P = np.column_stack([x * 1.15, r.uniform(0.0, 0.62, n) * (1 - x * x), r.uniform(-0.45, 0.45, n)])
        R = r.uniform(0.24, 0.46, n) * (1 - 0.35 * x * x)
        f = lambda X, Y, Z: np.maximum(-np.log(sum(np.exp(-11 * (np.sqrt((X - p[0]) ** 2 + (Y - p[1]) ** 2 + (Z - p[2]) ** 2) - q)) for p, q in zip(P, R))) / 11 + 0.03 * np.sin(X * 9 + k) * np.sin(Y * 11) * np.sin(Z * 10), -0.12 - Y + 0.03 * np.sin(X * 6))
        c.blob(f, (-2.1, -0.4, -1.3), (2.1, 1.5, 1.3), 0.115, lambda x, y, z: mix('#c3d0de', '#ffffff', min(1, max(0, 0.35 + y * 1.3))), MATTE)
        light([c], far=0.7, rays=48, back=0.9)
        out[f'cloud_{"ab"[k]}'] = c
    return out

# ------------------------------------------------------------------ 3: the lecture hall
def framed(s, w, h, col, mat, x=0.0, y=0.0, z=0.0, rim=0.17, cut=0.6):
    """a panel in a frame, as doors and desks used to have them"""
    with s.at(x=x, y=y, z=z):
        for e in (-1, 1):
            s.box(rim, h, 0.10, col, WOODY + mat, x=e * (w - rim) / 2, b=0.015, cut=cut)
            s.box(w - 2 * rim, rim, 0.10, col, WOODX + mat, y=e * (h - rim) / 2, b=0.015, cut=cut)
        W, H = w - 2 * rim, h - 2 * rim
        q = [(0, -0.03), (0.05, -0.05), (0.05, -0.05), (0.22, 0.0), (0.22, 0.0)]
        for k in range(len(q) - 1):
            (a, za), (b, zb) = q[k], q[k + 1]
            if (a, za) == (b, zb):
                continue
            A = [(-W / 2 + a, -H / 2 + a), (W / 2 - a, -H / 2 + a), (W / 2 - a, H / 2 - a), (-W / 2 + a, H / 2 - a)]
            B = [(-W / 2 + b, -H / 2 + b), (W / 2 - b, -H / 2 + b), (W / 2 - b, H / 2 - b), (-W / 2 + b, H / 2 - b)]
            for i, n in enumerate(((0, -1), (1, 0), (0, 1), (-1, 0))):
                j = (i + 1) % 4
                t = (zb - za) / (b - a)
                N = unit((-n[0] * -t, -n[1] * -t, 1)) if t > 0 else unit((n[0] * t, n[1] * t, 1))
                s.put([(*A[i], za), (*A[j], za), (*B[j], zb), (*B[i], zb)], [N] * 4, [(0, 1, 2), (0, 2, 3)], dim(col, 0.92), WOODY + mat)
        s.flat(W - 0.44, H - 0.44, col, WOODY + mat, nx=3, ny=3)


def book(s, w, h, t, col, page='#efe6cf', **pos):
    """lies with its back to the viewer"""
    with s.at(**pos):
        s.box(w - 0.04, t * 0.8, h - 0.04, page, PAPER, y=t / 2, z=-0.01, b=0.004)
        for y in (t * 0.06, t * 0.94):
            s.box(w, t * 0.12, h, col, LEATHER, y=y, b=0.006)
        s.rbox(w, t, 0.05, col, LEATHER, r=0.024, seg=2, cut=2, y=t / 2, z=h / 2 - 0.01)
        for e in (-0.32, 0.32):
            s.box(0.012, t * 0.98, 0.006, '#d9b45a', METAL, x=e * w, y=t / 2, z=h / 2 + 0.016, b=0.002)


@scene
def hall():
    """where one line is learned every week. The lamps on the desks are a shape by themselves, so that they can go out"""
    s, W, W2, W3 = Set(41), '#6b4a33', '#84603f', '#553a28'
    lamps, desk = Set(42), s
    # the desk in front
    top = [(-1.80, -0.14), (1.70, -0.14), (1.70, -0.14), (1.80, -0.17), (1.84, -0.23), (1.80, -0.29), (1.76, -0.30), (1.76, -0.30), (1.70, -0.34), (1.62, -0.42), (1.62, -0.42), (1.30, -0.42)]
    near = [(0, 1.65), (4.65, 1.6), (-4.3, 1.0), (7.1, 0.7), (-2.6, 0.6)]
    s.sheet(lambda u, v: (u, -0.14, v), lines(-5.55, 7.95, 0.5, near), lines(-1.8, 1.7, 0.4, [(0, 1.6)])[::-1], W2, WOODX + 4)
    s.rail(top[2:], -5.55, 7.95, W2, WOODX + 4, cut=0.6)
    for x, e in ((-5.55, -1), (7.95, 1)):
        s.box(0.05, 0.28, 3.55, W2, WOODZ + 4, x=x, y=-0.28, b=0.02)
    for k in range(5):
        framed(s, 2.62, 1.78, W, 3, x=-4.02 + k * 2.61, y=-1.36, z=1.24)
    s.box(13.2, 0.30, 0.16, W3, WOODX + 3, x=1.2, y=-2.32, z=1.30, b=0.04, cut=0.8)
    for x in (-5.3, 7.7):
        s.box(0.10, 2.1, 2.9, W, WOODY + 2, x=x, y=-1.4, z=-0.25, b=0.03, cut=0.7)
    # the lectern, with the mark of the house on it
    with s.at(x=-4.3, z=0.6):
        framed(s, 1.52, 2.36, W, 4, y=-1.20, z=0.52, rim=0.2)
        for e in (-1, 1):
            s.box(0.08, 2.36, 1.0, W, WOODY + 3, x=e * 0.74, y=-1.20, b=0.02, cut=0.6)
        s.rbox(1.76, 0.22, 1.26, W3, WOODX + 4, r=0.07, cut=0.8, y=-2.36)
        s.rbox(1.70, 0.12, 1.20, W3, WOODX + 4, r=0.05, cut=0.8, y=0.04)
        with s.at(y=0.36, rx=0.22):
            s.rbox(1.94, 0.15, 1.42, W2, WOODX + 5, r=0.05, cut=0.4)
            s.box(1.94, 0.12, 0.06, W2, WOODX + 5, y=0.10, z=0.69, b=0.02)
            # somebody's old lecture notes
            for e in (-1, 1):
                s.sheet(lambda u, v: (e * (0.02 + u * 0.66), 0.085 + 0.13 * math.sin(min(1, u * 1.6) * math.pi * 0.62) * (1 - 0.45 * u), -v), np.linspace(0, 1, 9)[::e], np.linspace(-0.50, 0.42, 5), '#f3ead2', PAPER)
                s.box(0.70, 0.06, 0.96, '#7a3a30', LEATHER, x=e * 0.36, y=0.09, z=0.04, b=0.01)
                for k in range(7):
                    s.box(0.44 - 0.12 * (k % 3 == 2), 0.002, 0.018, '#8a7f6e', PAPER, x=e * 0.38, y=0.186 - 0.016 * abs(k * 0), z=-0.30 + k * 0.105, rz=-e * 0.10, b=0.0005)
            s.box(0.05, 0.004, 1.1, '#b8322a', CLOTH, x=0.04, y=0.115, z=0.16, b=0.001)
        s.tube(spline([(0.72, 0.36, -0.36), (0.74, 0.86, -0.40), (0.58, 1.20, -0.22), (0.36, 1.27, 0.02)], 7), 0.022, '#3a3f42', METAL, 8)
        s.rbox(0.13, 0.13, 0.26, '#22262a', CARPET, r=0.06, x=0.34, y=1.27, z=0.08, ry=-0.9)
        # the mark: a heron in a ring, over an open book
        with s.at(x=0.28, y=-0.98, z=0.70, k=0.36):
            s.ring(1.0, 0.075, '#d9a94a', METAL, 44, 8, rx=math.pi / 2)
            s.ring(0.84, 0.025, '#d9a94a', METAL, 40, 6, rx=math.pi / 2)
            s.slab([(0.06, -0.42), (0.10, -0.42), (0.12, -0.05), (0.32, 0.08), (0.26, 0.30), (0.02, 0.36), (-0.10, 0.52), (-0.14, 0.66), (-0.42, 0.60), (-0.44, 0.56), (-0.24, 0.54), (-0.22, 0.38), (-0.16, 0.14), (0.02, -0.04)], 0.07, '#d9a94a', METAL, x=0.05)
            for e in (-1, 1):
                s.slab([(0, -0.62), (e * 0.52, -0.52), (e * 0.52, -0.42), (0, -0.52)], 0.07, '#d9a94a', METAL)
    # what lies about on the desk
    with s.at(x=-2.52, y=-0.14, z=0.55, ry=0.28):
        pages(s, 0.92, 1.24, 9)
        with s.at(y=0.182):
            for k in range(8):
                s.box(0.60 - 0.13 * (k % 3), 0.002, 0.018, '#8f8a80', PAPER, x=-0.06 - 0.06 * (k % 3), z=-0.34 + k * 0.105, b=0.0005)
            s.tube(spline([(0.16, 0.002, 0.26), (0.24, 0.002, 0.40), (0.42, 0.002, 0.06)], 5), 0.014, '#c8322a', PAPER, 5)
        s.tube([(0.55, 0.035, -0.42), (0.62, 0.035, 0.36)], 0.032, '#c8402c', PAINT, 7)
        s.lathe([(0.032, 0), (0.0, 0.10)], 7, '#e9d0a0', MATTE, x=0.62, y=0.035, z=0.36, rx=math.pi / 2)
    with s.at(x=-1.92, y=-0.14, z=-0.62):  # three seconds in it, not more
        for y in (0.03, 0.83):
            s.cyl(0.24, 0.05, W3, WOODX + 5, seg=22, y=y - 0.025)
        for k in range(3):
            a = k * TAU / 3 + 0.4
            s.rod((0.19 * math.cos(a), 0.03, 0.19 * math.sin(a)), (0.19 * math.cos(a), 0.83, 0.19 * math.sin(a)), 0.016, '#c9a35a', METAL, 7)
        s.lathe([(0.0, 0.055), (0.13, 0.07), (0.155, 0.16), (0.12, 0.32), (0.022, 0.425), (0.022, 0.435), (0.12, 0.54), (0.155, 0.70), (0.13, 0.79), (0, 0.805)], 20, '#9fb3b8', GLASS)
        s.lathe([(0.0, 0.05), (0.157, 0.07), (0.158, 0.16), (0.10, 0.24), (0, 0.27)], 16, '#e3b45a', MATTE)
    with s.at(x=6.98, y=-0.14, z=-0.35, ry=-0.2):
        book(s, 1.30, 0.92, 0.17, '#7a3a30')
        book(s, 1.18, 0.86, 0.14, '#3f5f6e', y=0.17, x=0.04, ry=0.12)
        book(s, 1.05, 0.80, 0.16, '#c0954a', y=0.31, x=-0.05, ry=-0.14)
        s.lathe([(0, 0.47), (0.10, 0.47), (0.12, 0.50), (0.05, 0.56), (0.035, 0.72)], 16, '#c9a35a', METAL)
        s.ball(0.33, col='#5f8fa8', mat=LEATHER, su=26, sv=18, y=1.06)
        for a, b, c, d in ((0.3, 0.3, 0.7, 0.35), (1.1, 0.1, 0.5, 0.5), (2.4, 0.4, 0.9, 0.3), (3.6, -0.3, 0.5, 0.4), (4.6, 0.35, 0.8, 0.35), (5.4, -0.2, 0.4, 0.45)):  # invented continents
            q = [(a + c * 0.5 * math.cos(t) * (1 + 0.3 * math.sin(3 * t + a)), b + d * 0.6 * math.sin(t) * (1 + 0.25 * math.cos(2 * t + a))) for t in np.linspace(0, TAU, 13)[:-1]]
            m = np.mean(q, 0)
            on = lambda u, v, r=0.334: (r * math.cos(v) * math.cos(u), 1.06 + r * math.sin(v), r * math.cos(v) * math.sin(u))
            P = [on(*m)] + [on(*v) for v in q]
            s.put(P, [np.array(p) - (0, 1.06, 0) for p in P], [(0, 1 + (k + 1) % 12, 1 + k) for k in range(12)], mix('#c9b36a', '#7fa35a', a / 6), LEATHER)
        t = np.linspace(-1.9, 1.5, 18)
        s.tube(np.stack([0.38 * np.cos(t) * 0.35, 1.06 + 0.38 * np.sin(t), 0.38 * np.cos(t)], 1), 0.014, '#c9a35a', METAL, 6)
    # the rows. Every place has a number, some have a notebook, a cup, a bag of books
    s = Set(47)
    s.sheet(lambda u, v: (u, -2.4, v), np.linspace(-30, 30, 31), lines(-5.2, 8, 1.2)[::-1], '#5a4232', WOODX + 3)
    seen = np.random.default_rng(43)
    for r in range(8):
        z, y = -5.6 - r * 3.1, -1.2 + r * 1.32
        s.sheet(lambda u, v: (u, y - 0.5, v), np.linspace(-25, 25, 21), np.linspace(z - 1.75, z + 1.35, 3)[::-1], '#4a3a35' if r % 2 else '#51403a', CARPET)
        s.sheet(lambda u, v: (u, v, z + 1.35), np.linspace(-25, 25, 21), np.linspace(y - 1.82, y - 0.5, 3), '#3d2f2a', WOODX + 1)
        s.box(50, 0.05, 0.09, '#8a7350', METAL, y=y - 0.49, z=z + 1.33, b=0.015, cut=3)
        s.sheet(lambda u, v: (u, y + 0.12, v), lines(-22, 22, 1.375), np.array([z - 0.85, z - 0.2, z + 0.4, z + 0.78])[::-1], W2, WOODX + 3)
        s.rail([(z + 0.78, y + 0.12), (z + 0.85, y + 0.10), (z + 0.87, y + 0.04), (z + 0.85, y - 0.03), (z + 0.78, y - 0.06)], -22, 22, W2, WOODX + 4, cut=2.75)
        s.sheet(lambda u, v: (u, v, z + 0.76), lines(-22, 22, 1.1), np.array([y - 0.50, y - 0.28, y - 0.06]), W, WOODX + 2)
        n = 9 + r
        for i in range(n):
            x = (i - (n - 1) / 2) * 2.75 + (0.4 if r % 2 else 1.1)
            s.shelf(0.05, 0.46, 0.05, W3, WOODY + 2, x=x + 1.375, y=y - 0.28, z=z + 0.79)
            s.shelf(0.20, 0.10, 0.02, '#c9a35a', METAL, x=x, y=y - 0.26, z=z + 0.775)
            k = seen.random()
            with s.at(x=x + seen.uniform(-0.25, 0.25), y=y + 0.12, z=z + 0.50):
                if k < 0.32:  # a notebook
                    c = seen.choice(['#b8493f', '#4f7f96', '#d9b45a', '#6f8f5a', '#efe6d2'])
                    s.shelf(0.52, 0.05, 0.36, c, LEATHER, y=0.025, ry=seen.uniform(-0.3, 0.3))
                    s.rod((-0.3, 0.07, 0.05), (0.12, 0.07, -0.02), 0.016, '#e3b04f', PAINT, 5)
                elif k < 0.52:  # coffee
                    c = seen.choice(['#efe9dc', '#7fa9b0', '#c96a4f'])
                    s.lathe([(0.085, 0), (0.115, 0.27), (0.12, 0.28, '#4a3428'), (0.0, 0.285)], 12, c, PAPER)
                    s.lathe([(0.106, 0.09), (0.116, 0.20)], 12, '#b98a5a', PAPER)
                elif k < 0.72:  # books, somebody means it
                    for j in range(int(seen.integers(2, 5))):
                        s.shelf(0.56 - seen.uniform(0, 0.1), 0.085, 0.40, seen.choice(['#7a3a30', '#3f5f6e', '#c0954a', '#5a6f4a', '#8a7f9a']), LEATHER, y=0.043 + j * 0.087, ry=seen.uniform(-0.12, 0.12))
            if seen.random() < 0.34 and r < 7:  # a lamp with a green shade
                q = x + 1.375 + seen.uniform(-0.12, 0.12)
                with s.at(x=q, y=y + 0.12, z=z + 0.30):
                    s.lathe([(0, 0), (0.13, 0), (0.12, 0.03), (0.02, 0.05), (0.016, 0.46)], 12, '#c9a35a', METAL)
                with lamps.at(x=q, y=y + 0.12, z=z + 0.30, ry=seen.uniform(-0.35, 0.35)):
                    lamps.tube([(-0.23, 0.48, 0), (0.23, 0.48, 0)], 0.10, '#1f5a44', GLAZE, 8)
                    lamps.shelf(0.42, 0.03, 0.14, '#ffd88a', LAMP + 4, y=0.395, z=0.02)
    # the wall at the back: panels below, tall windows, a clock
    with s.at(z=-31.9):
        for i in range(-9, 10):
            framed(s, 3.0, 4.4, W, 2, x=i * 3.1, y=6.0, z=0.08, rim=0.24, cut=9)
        s.rail([(0.0, 8.42), (0.42, 8.42), (0.42, 8.42), (0.50, 8.34), (0.46, 8.22), (0.34, 8.16), (0.24, 8.02), (0.0, 7.98)], -30, 30, W2, WOODX + 3, cut=3)
        P = '#a7a391'
        for i in range(-5, 5):
            s.box(2.9, 17, 0.5, P, PLASTER, x=i * 6.2 + 3.1, y=16.4, b=0.06, cut=1.1)
            s.box(0.9, 17, 0.35, '#b9b5a2', PLASTER, x=i * 6.2 + 3.1, y=16.4, z=0.35, b=0.08, cut=1.1)
            s.box(1.2, 0.5, 0.5, '#c6c2ae', PLASTER, x=i * 6.2 + 3.1, y=8.9, z=0.36, b=0.08)
        s.box(60, 5, 0.6, P, PLASTER, y=22.2, b=0.05, cut=1.4)
        s.box(60, 0.5, 0.9, '#c6c2ae', PLASTER, y=19.6, z=0.2, b=0.1, cut=2)
        for i in range(-4, 5):
            X = i * 6.2
            s.box(3.4, 0.22, 0.9, '#c6c2ae', PLASTER, x=X, y=8.52, z=0.25, b=0.05)
            for e in (-1, 0, 1):
                s.box(0.16 if e else 0.10, 11.2, 0.20, '#39352d', PAINT, x=X + e * 1.62, y=14.0, z=-0.05, b=0.03, cut=2.5)
            for j in range(5):
                s.box(3.3, 0.12, 0.16, '#39352d', PAINT, x=X, y=8.75 + j * 2.72, z=-0.03, b=0.03)
        with s.at(x=3.1, y=11.4, z=0.62):
            s.cyl(0.98, 0.16, W3, WOODX + 4, seg=36, rx=math.pi / 2, b=0.05)
            s.cyl(0.84, 0.02, '#f3ead2', PAPER, seg=36, rx=math.pi / 2, z=0.16, b=0.005)
            for k in range(12):
                a = k * TAU / 12
                s.box(0.05 if k % 3 else 0.08, 0.14 if k % 3 else 0.20, 0.012, '#2a2622', MATTE, x=0.68 * math.sin(a), y=0.68 * math.cos(a), z=0.185, rz=-a, b=0.003)
            s.rod((0, 0, 0.195), (0.30, 0.24, 0.195), 0.032, '#2a2622', MATTE, 6)
            s.rod((0, 0, 0.20), (-0.12, 0.60, 0.20), 0.022, '#2a2622', MATTE, 6)
    # beams and hanging globes
    for k in range(5):
        s.box(62, 0.9, 0.9, W3, WOODX + 2, y=19.4, z=-2 - k * 7.2, b=0.08, cut=2.5)
    s.box(62, 0.3, 44, '#5d4a3a', WOODX + 1, y=20.2, z=-11, b=0.05, cut=3)
    for r, z in enumerate((-13.0, -22.5)):
        for i in range(-3, 4):
            x, y = i * 6.2 + 3.1 * (r % 2), 8.9 + 2.9 * r
            s.rod((x, y + 0.6, z), (x, 19.2, z), 0.035, '#6d5a3a', METAL, 5)
            s.lathe([(0.10, 0.75), (0.22, 0.62), (0.40, 0.42), (0.42, 0.36)], 16, '#8a6a3a', METAL, x=x, y=y, z=z)
            lamps.ball(0.40, 0.38, 0.40, '#ffdf9e', LAMP + 2, su=16, sv=10, x=x, y=y + 0.10, z=z)
    birds = Set()  # the cages stand on the rows; they are drawn by the game, their shade is here
    for r in range(8):
        for i in range(9 + r):
            birds.cyl(0.95, 0.06, '#c08a3c', seg=12, x=(i - (8 + r) / 2) * 2.75 + (0.4 if r % 2 else 1.1), y=-1.2 + r * 1.32 + 0.16, z=-5.6 - r * 3.1)
    birds.cyl(1.68, 0.1, '#e8a62e', seg=30, y=-0.10)
    light([desk, s], far=1.8, rays=72, extra=[birds])
    out = {'hall': desk, 'hall_rows': s, 'hall_lamps': lamps}
    # outside: what the year does
    leaves, twigs, sky = Set(44), Set(45), Set(46)
    for i in range(-4, 5):
        sky.sheet(lambda u, v: (i * 6.2 + u, v, -33.9), [-3.1, 0, 3.1], np.linspace(8, 21, 5), lambda u, v: mix('#ffeec8', '#f3f6ee', (v - 8) / 13), LAMP + 2)
    for i, (x, y, r) in enumerate([(-24.5, 11.4, 2.3), (-17.6, 10.0, 2.0), (-11.0, 12.6, 2.6), (-5.2, 9.8, 1.9), (1.2, 11.9, 2.4), (8.1, 10.2, 2.0), (13.0, 12.9, 2.6), (19.6, 10.4, 2.1), (25.2, 12.0, 2.4)]):
        g = np.random.default_rng(60 + i)
        with leaves.at(z=-33.2, sz=0.2):
            crown(leaves, x, y, 0, r, '#5f7f45', '#a9bd72', seed=i + 70, n=14, step=0.24, flat=1.1)
        twigs.tube(spline([(x, 5, -33.3), (x + 0.1, 8.5, -33.3), (x - 0.1, y - 0.6, -33.3), (x + 0.15, y + r * 0.6, -33.3)], 4), lambda q: 0.20 * (1 - q) + 0.03, '#5a4a40', LAMP, 7)
        for k in range(9):
            a, h = g.uniform(-1.25, 1.25), g.uniform(-0.8, 0.9)
            b = np.array([x + 0.05 * g.normal(), y + h * r * 0.5, -33.3])
            e = b + np.array([math.sin(a) * r * 0.85, abs(math.cos(a)) * r * 0.75, g.uniform(-0.2, 0.1)])
            m = (b + e) / 2 + [0, 0.18, 0]
            twigs.tube(spline([b, m, e], 3), lambda q: 0.055 * (1 - q) + 0.010, '#5a4a40', LAMP, 5)
            for _ in range(2):
                f = m + (e - m) * g.uniform(0.2, 0.8)
                twigs.tube([f, f + [g.uniform(-0.5, 0.5), g.uniform(0.2, 0.6), 0]], lambda q: 0.022 * (1 - q) + 0.006, '#5a4a40', LAMP, 4)
    for q in leaves.a:
        q[:] = LAMP + 1
    out.update(hall_sky=sky, hall_leaves=leaves, hall_twigs=twigs)
    # light that falls in
    b = Set()
    for i in range(-3, 4):
        b.beam((i * 6.2 + 0.2, 15.5, -31), (0.16, -0.52, 0.84), (1, 0, 0), 2.9, 30, '#ffe6b4', 0.012 + 0.004 * (i % 2), nu=10, nv=8)
    out['hall_beams'] = b
    return out

# ------------------------------------------------------------------ 4: a party in somebody's living room
def cup(s, x, y, z, k=1.0, tilt=0.0, turn=0.0):
    s.lathe([(0.0, 0), (0.17, 0), (0.18, 0.02), (0.245, 0.50), (0.262, 0.51), (0.262, 0.53), (0.24, 0.525, '#f2ece2'), (0.17, 0.06)], 14, '#d42f2c', LEATHER, x=x, y=y, z=z, k=k, rx=tilt, ry=turn)


@scene
def party():
    s = Set(51)
    FLOOR, BACK = -4.1, -25.0
    # boards on the floor, darker towards the walls, with a rug and a square that lights up
    XS, ZS = np.linspace(-32, 32, 33), np.linspace(BACK, 12, 20)
    s.sheet(lambda u, v: (u, FLOOR, v), XS, ZS[::-1], '#4a3040', WOODX + 5)
    for k in range(18):
        s.box(64, 0.012, 0.03, '#1a0f18', MATTE, y=FLOOR + 0.002, z=BACK + 1 + k * 2.05, b=0.003, cut=20)
    # walls: boards below, paper above
    s.sheet(lambda u, v: (u, v, BACK), np.linspace(-32, 32, 65), np.linspace(FLOOR + 5.0, 16, 14), lambda u, v: mix('#5a4468', '#6b5278', 0.5 + 0.5 * (int((u + 32) / 0.5) % 2)), PLASTER)
    for i in range(-10, 11):
        framed(s, 3.0, 4.6, '#4a3a5c', 1, x=i * 3.05, y=FLOOR + 2.55, z=BACK + 0.08, rim=0.22, cut=9)
    s.box(64, 0.30, 0.26, '#5a486c', WOODX + 2, y=FLOOR + 5.0, z=BACK + 0.12, b=0.08, cut=4)
    s.box(64, 0.44, 0.22, '#3d2f4e', WOODX + 2, y=FLOOR + 0.22, z=BACK + 0.14, b=0.06, cut=4)
    s.box(64, 0.6, 0.6, '#5a486c', PLASTER, y=14.6, z=BACK + 0.3, b=0.2, cut=4)
    s.box(64, 0.4, 40, '#3a2c48', PLASTER, y=15.2, z=-6, b=0.05, cut=4)
    # the kitchen door stands open
    X = -14.5
    for e in (-1, 1):
        s.box(0.5, 11.6, 0.5, '#7a6480', WOODY + 3, x=X + e * 2.75, y=FLOOR + 5.8, z=BACK + 0.3, b=0.08, cut=2)
    s.box(6.0, 0.55, 0.5, '#7a6480', WOODX + 3, x=X, y=FLOOR + 11.6, z=BACK + 0.3, b=0.08, cut=2)
    s.box(4.6, 11.0, 0.3, '#6a5674', WOODY + 3, x=X + 4.3, y=FLOOR + 5.6, z=BACK + 1.6, ry=-0.62, b=0.05, cut=2)
    s.ball(0.2, col='#d9b45a', mat=METAL, su=12, sv=8, x=X + 5.9, y=FLOOR + 5.2, z=BACK + 3.0)
    with s.at(x=X, y=FLOOR, z=BACK + 0.12):  # what is in the kitchen
        s.flat(5.0, 11.4, '#ffb765', LAMP + 1, y=5.7)
        s.box(5.0, 3.6, 0.2, '#8a5a3a', LAMP, y=1.8, z=0.1)
        s.box(5.0, 0.24, 0.3, '#c98a55', LAMP + 1, y=3.7, z=0.15, b=0.02)
        for x, h, c in ((-1.8, 0.9, '#6d8f4a'), (-1.35, 1.2, '#7a3f2c'), (-0.95, 1.0, '#4f7f96'), (1.5, 0.6, '#d9d0bd')):
            s.lathe([(0.0, 0), (0.17, 0), (0.17, h * 0.6), (0.06, h * 0.75), (0.06, h), (0, h)], 10, c, LAMP, x=x, y=3.82, z=0.3)
        s.box(2.0, 1.5, 0.2, '#a86a3f', LAMP, x=-1.2, y=8.6, z=0.1)
        s.box(1.7, 6.6, 0.3, '#d9cbb0', LAMP, x=1.5, y=7.0, z=0.05, b=0.05)
    # posters of bands that do not exist
    def poster(x, y, w, h, rz, bg, draw):
        with s.at(x=x, y=y, z=BACK + 0.06, rz=rz):
            s.box(w, h, 0.03, bg, PAPER, b=0.008, cut=1.2)
            draw(w, h)
    def sun(w, h):
        for k in range(4):
            s.cyl(w * (0.36 - 0.07 * k), 0.006, ('#ff8a5a', '#ffd06a', '#ff8a5a', '#ffd06a')[k], PAPER, seg=26, y=h * 0.1, z=0.018 + k * 0.006, rx=math.pi / 2, b=0.001)
        for k in range(4):
            s.box(w * 0.8, h * 0.03, 0.008, '#ffd06a', PAPER, y=-h * (0.20 + 0.07 * k), z=0.022, b=0.002)
    def wave(w, h):
        for k in range(7):
            x = np.linspace(-0.42, 0.42, 25)
            s.tube(np.column_stack([x * w, 0.08 * h * np.sin(x * 14 + k * 0.7) * (1 - np.abs(x) * 1.6) + h * (0.30 - 0.1 * k), 0 * x + 0.025]), 0.035, mix('#5ad8ff', '#ff6ab8', k / 6), PAPER, 4)
    def moth(w, h):
        for e in (-1, 1):
            s.slab([(0, -0.1 * h), (e * 0.38 * w, 0.02 * h), (e * 0.42 * w, 0.24 * h), (e * 0.12 * w, 0.16 * h), (0, 0.02 * h)], 0.012, '#f2e6c8', PAPER, z=0.024)
            s.slab([(0, -0.1 * h), (e * 0.26 * w, -0.06 * h), (e * 0.22 * w, -0.28 * h), (e * 0.05 * w, -0.2 * h)], 0.012, '#d9b45a', PAPER, z=0.024)
        for k in range(3):
            s.box(w * (0.6 - 0.14 * k), h * 0.03, 0.008, '#f2e6c8', PAPER, y=-h * (0.34 + 0.05 * k), z=0.022, b=0.002)
    poster(-7.6, 6.6, 3.0, 4.2, 0.03, '#2f2a66', sun)
    poster(-3.4, 5.6, 2.6, 3.7, -0.05, '#1c2438', wave)
    poster(16.6, 6.2, 2.9, 4.1, -0.03, '#7a2f4a', moth)
    poster(20.4, 5.2, 2.5, 3.5, 0.05, '#234a4a', sun)
    # a window with a blind; the street lamp outside does not dance
    with s.at(x=10.6, y=6.0, z=BACK + 0.1):
        s.flat(5.6, 7.0, '#5f7fd0', LAMP, z=0.0)
        s.cyl(0.42, 0.02, '#ffd9a0', LAMP + 4, seg=20, x=1.2, y=1.1, z=0.03, rx=math.pi / 2)
        for k in range(17):
            s.box(5.6, 0.24, 0.05, '#cfc3dc', PAINT, y=-3.3 + k * 0.41, z=0.18, rx=0.55, b=0.01, cut=9)
        for x in (-1.8, 1.8):
            s.box(0.06, 7.0, 0.03, '#a99bb8', CLOTH, x=x, z=0.26, b=0.01)
        for e in (-1, 1):
            s.box(0.36, 7.8, 0.36, '#7a6480', WOODY + 3, x=e * 3.0, z=0.12, b=0.05)
            s.box(6.4, 0.36, 0.36, '#7a6480', WOODX + 3, y=e * 3.7, z=0.12, b=0.05)
    # the sofa, on which nobody sits as it was meant
    with s.at(x=-6.2, y=FLOOR, z=-20.6, ry=0.12):
        C = '#8a4a6a'
        s.rbox(9.4, 1.5, 4.0, C, CLOTH, r=0.4, cut=1.2, y=1.3)
        s.rbox(9.4, 3.2, 1.3, C, CLOTH, r=0.5, cut=1.2, puff=0.1, y=3.2, z=-1.5)
        for e in (-1, 1):
            s.rbox(1.3, 2.7, 4.2, C, CLOTH, r=0.5, cut=1.2, x=e * 5.0, y=1.9)
            s.rbox(4.3, 0.9, 3.0, mix(C, '#b86a8a', 0.4), CLOTH, r=0.35, cut=1.0, puff=0.12, x=e * 2.2, y=2.35, z=0.3)
        s.rbox(1.9, 1.9, 0.6, '#d9a53a', CLOTH, r=0.3, cut=0.8, puff=0.16, x=-3.2, y=3.6, z=-0.5, rx=-0.3, rz=0.3)
        s.rbox(1.7, 1.7, 0.6, '#4f86a8', CLOTH, r=0.3, cut=0.8, puff=0.16, x=3.3, y=3.5, z=-0.4, rx=-0.35, rz=-0.5)
        for e in (-1, 1):
            for f in (-1, 1):
                s.cyl(0.16, 0.6, '#2a1c22', WOODY, seg=10, x=e * 4.4, z=f * 1.6)
    # a lamp with a scarf over it
    with s.at(x=1.3, y=FLOOR, z=-22.8):
        s.cyl(0.9, 0.14, '#3a2c34', METAL, seg=24)
        s.rod((0, 0.1, 0), (0, 8.4, 0), 0.08, '#8a7a5a', METAL, 8)
        s.lathe([(1.35, 7.6), (0.8, 9.5)], 24, '#ff9a6a', LAMP + 1)
        s.sheet(lambda u, v: (1.42 * math.cos(u) * (1 - 0.4 * v), 7.5 + 1.95 * v - 0.45 * (1 - v) * abs(math.sin(u * 2.5)), 1.42 * math.sin(u) * (1 - 0.4 * v)), np.linspace(-0.4, 2.6, 19), np.linspace(0, 1, 6)[::-1], '#c23f6a', LAMP)
    # the music comes from here
    with s.at(x=6.2, y=FLOOR, z=-19.4, ry=-0.10):
        s.box(8.2, 0.22, 2.6, '#2a2436', LEATHER, y=3.9, b=0.05, cut=1.0)
        s.box(8.0, 3.7, 0.2, '#1f1a2a', LEATHER, y=1.95, z=1.2, b=0.05, cut=1.0)
        for e in (-1, 1):
            with s.at(x=e * 2.2, y=4.02):
                s.box(2.3, 0.22, 2.0, '#3a3546', LEATHER, y=0.1, b=0.05)
                s.cyl(0.88, 0.05, '#15131c', LEATHER, seg=32, y=0.21, b=0.01)
                for q in (0.75, 0.6, 0.45):
                    s.ring(q, 0.008, '#4a4658', LEATHER, 32, 4, y=0.262)
                s.cyl(0.28, 0.012, ('#ff6ab8', '#5ad8ff')[e > 0], LAMP + 1, seg=18, y=0.26, b=0.002)
                s.tube(spline([(0.95, 0.36, -0.75), (0.98, 0.38, 0.1), (0.6, 0.33, 0.42)], 5), 0.03, '#b9b6c6', METAL, 6)
        s.box(1.6, 0.14, 1.8, '#2f2a3c', LEATHER, y=4.08, b=0.03)
        for i in range(4):
            for j in range(3):
                s.cyl(0.07, 0.10, ('#ff6ab8', '#ffd06a', '#5ad8ff')[j], LAMP + 1, seg=8, x=-0.5 + i * 0.33, y=4.15, z=-0.4 + j * 0.4)
        with s.at(y=4.15, z=-1.0, rx=-0.25):
            s.box(1.5, 1.0, 0.06, '#1a1820', LEATHER, y=0.55, b=0.02)
            s.flat(1.36, 0.86, '#8a7aff', LAMP + 1, y=0.55, z=-0.04, ry=math.pi)
    for X, Z, a in ((0.5, -20.2, 0.10), (12.4, -19.4, -0.18)):
        with s.at(x=X, y=FLOOR, z=Z, ry=a):
            s.box(2.9, 5.6, 2.4, '#1c1826', LEATHER, y=2.8, b=0.10, cut=1.0)
            for y, r in ((1.55, 1.12), (3.95, 0.80)):
                s.ring(r, 0.10, '#4a4458', METAL, 36, 8, y=y, z=1.22, rx=math.pi / 2)
                for k in range(8):
                    s.cyl(0.05, 0.05, '#8a869a', METAL, seg=6, x=(r + 0.02) * math.cos(k * TAU / 8), y=y + (r + 0.02) * math.sin(k * TAU / 8), z=1.26, rx=math.pi / 2)
            s.box(1.4, 0.34, 0.06, '#0d0b12', LEATHER, y=5.15, z=1.2, b=0.02)
    # a folding table with cups, pizza, somebody's jacket
    with s.at(x=16.5, y=FLOOR, z=-15.0, ry=-0.42):
        s.box(8.4, 0.22, 3.6, '#cfc7d6', LEATHER, y=4.0, b=0.06, cut=0.9)
        for e in (-1, 1):
            for f in (-1, 1):
                s.rod((e * 3.6, 0, f * 1.4), (e * 3.4, 3.9, f * 1.3), 0.08, '#6d687a', METAL, 7)
        n = 0
        for j in range(4):
            for i in range(4 - j):
                cup(s, -2.6 + i * 0.56 + j * 0.28, 4.11 + j * 0.54, 0.9)
        for i in range(9):
            cup(s, s.u(-1.0, 3.6), 4.11, s.u(-1.4, 1.4))
        cup(s, 0.6, 4.33, 1.3, tilt=math.pi / 2, turn=0.6)
        for k in range(3):
            s.box(2.2, 0.24, 2.2, '#c9a27a', PAPER, x=2.4, y=4.24 + k * 0.25, z=-0.4, ry=s.u(-0.2, 0.2), b=0.03)
        for x, c in ((-3.5, '#3f7a4a'), (-3.1, '#7a3f2c'), (-3.7, '#c9b98a')):
            s.lathe([(0, 0), (0.22, 0), (0.23, 0.9), (0.09, 1.2), (0.09, 1.55), (0.11, 1.56), (0.11, 1.65), (0, 1.65)], 14, c, GLASS, x=x, y=4.11, z=s.u(-1.0, 0.2))
    # cups that fell, streamers, balloons under the ceiling
    for x, z, a in ((-3.6, -9.5, 0.4), (8.2, -10.5, 2.2), (-10.5, -12, 4.0), (3.0, -13.5, 5.2), (11.8, -8.4, 1.2)):
        cup(s, x, FLOOR + 0.25, z, tilt=math.pi / 2, turn=a)
    for i in range(260):
        s.flat(0.16, 0.09, s.pick(['#ff6ab8', '#5ad8ff', '#ffd06a', '#b98aff', '#f2ece2']), PAPER, x=s.u(-18, 18), y=FLOOR + 0.012, z=s.u(-22, -4), rx=-math.pi / 2, rz=s.u(0, 3))
    for i in range(18):
        x, z, l = s.u(-19, 19), s.u(-23, -9), s.u(2.2, 5.0)
        t = np.linspace(0, 1, 26)
        s.sheet(lambda u, v: (x + 0.22 * math.cos(u * l * 5 + i) + v, 15.0 - u * l, z + 0.22 * math.sin(u * l * 5 + i)), t, [0, 0.13], s.pick(['#ff6ab8', '#5ad8ff', '#ffd06a', '#b98aff']), PAPER, both=True)
    for i in range(15):
        x, z = [(-17, -21), (-15.4, -22), (-18.2, -22.5), (18.4, -22), (20, -21.4), (17.3, -22.8), (-2.6, -23.4), (-1.2, -23.0), (6.0, -23.5), (7.3, -23), (13.8, -22.6), (-10.6, -23.2), (-9.4, -22.6), (22.4, -20.4), (-21.6, -20.6)][i]
        r, y = s.u(0.85, 1.15), 13.4 + s.u(-0.7, 0.5)
        s.ball(r, r * 1.16, r, s.pick(['#e85a9a', '#4fa8d9', '#e3b04f', '#8f6ad9']), GLAZE, su=16, sv=12, x=x, y=y, z=z)
        s.tube(spline([(x, y - r * 1.15, z), (x + 0.2, y - 3, z), (x - 0.15, y - 4.4, z), (x + 0.1, y - 6.0, z)], 4), 0.018, '#cfc3dc', CLOTH, 4)
    # lamps on a bar
    for y, z in ((11.9, -9.6), (12.5, -9.6), (12.2, -10.2)):
        s.rod((-26, y, z), (26, y, z), 0.08, '#6d687a', METAL, 7)
    for k in range(27):
        x = -26 + k * 2
        s.rod((x, 11.9, -9.6), (x + 1, 12.5, -9.6), 0.045, '#6d687a', METAL, 5)
        s.rod((x + 1, 12.5, -9.6), (x + 2, 11.9, -9.6), 0.045, '#6d687a', METAL, 5)
    for x in (-9.0, -3.6, 4.4, 9.8):
        with s.at(x=x, y=11.4, z=-9.6, rx=-0.35):
            s.cyl(0.42, 0.9, '#1c1826', LEATHER, seg=18, y=-0.7, r1=0.34)
            s.box(0.08, 0.7, 0.9, '#3a3546', METAL, x=0.48, y=-0.1)
            s.box(0.08, 0.7, 0.9, '#3a3546', METAL, x=-0.48, y=-0.1)
    # the string of bulbs, on a wire at last
    y = lambda u: 6.7 + 0.7 * math.sin(u * math.pi * 3) ** 2 - abs(math.sin(u * math.pi * 2))
    s.tube([(-10 + 20 * u, y(u) + 0.17, -3.2) for u in np.linspace(0, 1, 76)], 0.016, '#1d1522', MATTE, 5)
    for i in range(26):
        u = i / 25
        s.cyl(0.045, 0.10, '#1d1522', MATTE, seg=8, x=-10 + 20 * u, y=y(u) + 0.07, z=-3.2, b=0.01)
        s.ball(0.062, 0.085, 0.062, '#ffcf7a', LAMP + 3, su=9, sv=7, x=-10 + 20 * u, y=y(u), z=-3.2)
    s.cyl(0.16, 0.20, '#8a869a', METAL, seg=16, x=-1.4, y=7.02, z=-4.5)
    s.cyl(0.30, 0.10, '#8a869a', METAL, seg=20, x=-1.4, y=7.2, z=-4.5)
    light([s], far=3.0, rays=64)
    out = {'party': s}
    # a sign made of light: a bird, singing
    n = Set(52)
    bird = spline([(-1.9, 0.1, 0), (-1.0, 0.0, 0), (-0.3, -0.75, 0), (0.8, -0.70, 0), (1.35, 0.1, 0), (1.25, 0.8, 0), (0.75, 1.15, 0), (0.3, 0.85, 0), (0.1, 0.30, 0), (-0.6, 0.15, 0), (-1.9, 0.1, 0)], 7)
    n.tube(bird, 0.055, '#ff5aa8', LAMP + 4, 7)
    n.tube(spline([(-0.35, 0.05, 0.05), (0.15, -0.35, 0.05), (0.7, -0.15, 0.05), (0.35, 0.12, 0.05)], 6), 0.045, '#ffb060', LAMP + 4, 7)
    n.tube([(1.28, 0.72, 0), (1.68, 0.62, 0), (1.34, 0.48, 0)], 0.05, '#ffd06a', LAMP + 4, 7)
    n.ball(0.07, col='#fff4d8', mat=LAMP + 4, su=8, sv=6, x=0.88, y=0.76, z=0.05)
    for k in range(3):
        a = np.linspace(-0.55, 0.65, 11)
        n.tube(np.column_stack([1.65 + (0.42 + 0.38 * k) * np.cos(a), 0.66 + (0.42 + 0.38 * k) * np.sin(a), 0 * a]), 0.045, '#5ad8ff', LAMP + 4, 7)
    out['party_sign'] = n
    # cones that jump, and two sets of tiles that take turns
    c = Set(53)
    for X, Z, a in ((0.5, -20.2, 0.10), (12.4, -19.4, -0.18)):
        with c.at(x=X, y=FLOOR, z=Z, ry=a):
            for y0, r in ((1.55, 1.05), (3.95, 0.74)):
                c.lathe([(r, 0.02), (r * 0.86, 0.10), (r * 0.80, 0.02), (r * 0.34, -0.22), (r * 0.34, -0.22), (r * 0.30, -0.12), (0, -0.06)][::-1], 28, '#3a3546', LEATHER, y=y0, z=1.24, rx=math.pi / 2)
    out['party_cones'] = c
    for e in (0, 1):
        t = Set(54 + e)
        for i in range(9):
            for j in range(7):
                if (i + j) % 2 != e:
                    continue
                col = ['#c23f9a', '#3f7fd9', '#7a4fd9', '#d98a4f'][(i * 3 + j * 5) % 4]
                f = lambda u, v: lin(col) * (0.10 + 0.20 * math.cos(u * 1.3) * math.cos(v * 1.3))
                with t.at(x=-9.2 + i * 2.3, y=FLOOR + 0.02, z=-20.0 + j * 2.3):
                    t.sheet(lambda u, v: (u, 0, v), np.linspace(-1.06, 1.06, 5), np.linspace(-1.06, 1.06, 5)[::-1], f, LAMP)
        out[f'party_tiles{e}'] = t
    # beams of the lamps, light from the kitchen on the floor
    for k, col in enumerate(('#ff5aa8', '#5ab8ff', '#ffc66a', '#a87aff')):
        b = Set()
        for a in (0, math.pi / 2):
            with b.at(ry=a):
                b.sheet(lambda u, v: (u * (0.34 + 2.1 * v), -0.3 - 15.5 * v, 0), np.linspace(-1, 1, 11), np.linspace(0, 1, 9), lambda u, v: lin(col) * 0.085 * (math.cos(u * math.pi / 2) ** 2) * (1 - v) ** 0.8 * min(1, 0.25 + v * 6))
        out[f'party_beam{k}'] = b
    b = Set()
    b.sheet(lambda u, v: (-14.5 + u * 2.4 + v * (2.6 + u * 1.6), FLOOR + 0.03, BACK + 0.6 + 11 * v), np.linspace(-1, 1, 9), np.linspace(0, 1, 9)[::-1], lambda u, v: lin('#ffb060') * 0.16 * min(1, (1 - abs(u)) * 5) * (1 - v) ** 1.2)
    b.beam((-14.5, 4.5, BACK + 0.6), (0.18, -0.30, 1), (1, 0, 0), 4.8, 13, '#ffb060', 0.035)
    b.sheet(lambda u, v: (u, v, BACK + 0.4), np.linspace(1.3 - 5, 1.3 + 5, 13), np.linspace(-1, 13, 13), lambda u, v: lin('#ff8a5a') * 0.10 * max(0, 1 - math.hypot((u - 1.3) / 5, (v - 4.6) / 6.5)) ** 2)
    out['party_glow'] = b
    return out

# ------------------------------------------------------------------ 5: a desk far away from home, at night
def redwood(s, x, y, z, h, col='#16243a', seed=0):
    r = np.random.default_rng(seed)
    s.tube([(x, y, z), (x, y + h * 0.35, z)], h * 0.028, dim(col, 0.8), MATTE, 5, cap=False)
    n = 6
    for k in range(n):
        t = k / n
        a = h * 0.17 * (1 - t) ** 0.8 * r.uniform(0.85, 1.1)
        y0 = y + h * (0.16 + 0.80 * t)
        s.lathe([(a, y0), (a * 0.5, y0 + h * 0.10), (0.0, y0 + h * 0.24)], 7, mix(col, '#2a3f58', r.uniform(0, 0.5)), MATTE, x=x + r.uniform(-0.02, 0.02) * h, z=z, ry=r.uniform(0, 1))


@scene
def dorm():
    s = Set(61)
    WOOD, FRAME = '#6a5348', '#3b4a68'
    # window: frame, sashes, latch, ledge
    for k in range(-4, 5):
        s.box(0.20, 9.4, 0.26, FRAME, PAINT, x=k * 3.3 - 0.5, y=3, z=-3.62, b=0.04, cut=1.2)
        for e in (-1, 1):
            s.box(0.06, 9.4, 0.10, dim(FRAME, 1.25), PAINT, x=k * 3.3 - 0.5 + e * 0.15, y=3, z=-3.66, b=0.015, cut=2)
    s.box(30, 0.22, 0.26, FRAME, PAINT, x=-0.5, y=5.30, z=-3.62, b=0.04, cut=1.2)
    s.box(30, 0.28, 0.26, FRAME, PAINT, x=-0.5, y=0.22, z=-3.62, b=0.04, cut=1.2)
    s.box(30, 0.5, 0.5, '#46536f', PLASTER, x=-0.5, y=7.7, z=-3.5, b=0.05, cut=2)
    s.box(30, 6, 0.5, '#3a4560', PLASTER, x=-0.5, y=10.8, z=-3.5, b=0.05, cut=2)
    s.box(30, 0.24, 1.30, '#4a5674', PAINT, x=-0.5, y=-0.02, z=-3.30, b=0.05, cut=0.45)
    s.box(30, 5.6, 0.2, '#333e58', PLASTER, x=-0.5, y=-3.0, z=-2.92, b=0.02, cut=0.8)
    for i in range(22):  # the heating
        s.rbox(0.30, 2.1, 0.22, '#5a6680', PAINT, r=0.08, cut=3, x=-3.0 + i * 0.36, y=-2.2, z=-2.62)
    for x in (-3.8, 2.8):
        s.box(0.10, 0.44, 0.10, '#9aa6b8', METAL, x=x + 0.16, y=2.4, z=-3.42, b=0.03)
        s.box(0.09, 0.09, 0.34, '#9aa6b8', METAL, x=x + 0.16, y=2.52, z=-3.32, b=0.03)
    # the desk with its drawers
    near = [(0, 1.7), (4.4, 1.1), (-4.4, 0.9), (-2.6, 0.45), (6.7, 0.9)]
    s.sheet(lambda u, v: (u, -0.11, v), lines(-6.0, 8.6, 0.42, near), lines(-2.3, 2.34, 0.36, [(0, 1.65), (1.3, 0.4)])[::-1], WOOD, WOODX + 4)
    s.rail([(2.34, -0.11), (2.42, -0.13), (2.45, -0.20), (2.45, -0.20), (2.45, -0.28), (2.45, -0.28), (2.38, -0.33), (2.30, -0.34)], -6.0, 8.6, WOOD, WOODX + 4, cut=0.8)
    s.box(14.2, 3.4, 0.10, '#4a3a34', WOODX + 2, x=1.3, y=-2.0, z=-1.9, b=0.02, cut=1)
    for x in (-4.45, 7.05):
        s.box(2.9, 3.2, 4.2, '#54413a', WOODX + 3, x=x, y=-1.92, z=0.05, b=0.03, cut=0.8)
        for k in range(3):
            s.box(2.66, 0.92, 0.10, '#6a5348', WOODX + 4, x=x, y=-0.86 - k * 1.0, z=2.20, b=0.03, cut=0.8)
            s.tube(spline([(x - 0.42, -0.78 - k, 2.26), (x - 0.36, -0.82 - k, 2.38), (x + 0.36, -0.82 - k, 2.38), (x + 0.42, -0.78 - k, 2.26)], 4), 0.035, '#a7a29a', METAL, 7)
    s.box(8.4, 0.5, 0.10, '#5d4940', WOODX + 4, x=1.3, y=-0.62, z=2.16, b=0.03, cut=0.8)
    # what one learns, and tea on top of it
    with s.at(x=-4.4, y=-0.11, z=-0.45):
        y = 0
        for k, (w, h, t, c) in enumerate([(1.70, 1.26, 0.22, '#7a4a4a'), (1.62, 1.22, 0.17, '#3f627a'), (1.56, 1.16, 0.20, '#7a6c4a'), (1.60, 1.20, 0.13, '#5b4a7a'), (1.44, 1.10, 0.18, '#7a4a4a'), (1.36, 1.02, 0.12, '#4a7a6c')]):
            with s.at(y=y, ry=s.u(-0.13, 0.13), x=s.u(-0.05, 0.05)):
                book(s, w, h, t, c)
                for i in range(int(s.u(0, 5))):
                    s.box(0.07, 0.006, 0.16, s.pick(['#e3b04f', '#e36a8a', '#7fc0d9', '#a9d96a']), PAPER, x=s.u(0.2, w / 2 - 0.1) * s.pick([-1, 1]), y=t * s.u(0.3, 0.7), z=h / 2 + 0.05, b=0.001)
            y += t
        with s.at(x=0.05, y=y, z=0.06, ry=0.7):
            mug(s, '#e8e4da', '#5a78a0', '#6a4426', full=0.39)
            s.tube(spline([(0.1, 0.42, 0.2), (0.2, 0.56, 0.2), (0.28, 0.40, 0.18), (0.29, 0.26, 0.17)], 4), 0.006, '#efe6d2', CLOTH, 4)
            s.box(0.10, 0.13, 0.01, '#d9b45a', PAPER, x=0.30, y=0.20, z=0.17, ry=0.5, b=0.002)
    # yes, I have eaten
    with s.at(x=-2.72, y=-0.11, z=1.32):
        s.lathe([(0, 0), (0.29, 0), (0.30, 0.03), (0.40, 0.62), (0.425, 0.64), (0.425, 0.67), (0.395, 0.665, '#efe6d2'), (0.375, 0.50), (0, 0.48, '#c98a4a')], 32, '#d94a34', PAPER)
        s.lathe([(0.334, 0.20), (0.365, 0.38)], 32, '#f3ead6', PAPER)
        for i in range(10):
            a = i * TAU / 10
            s.leaf(0.13, 0.07, '#d94a34', bend=0.05, n=2, x=0.352 * math.cos(a), y=0.225, z=0.352 * math.sin(a), ry=math.pi / 2 - a, rx=0.17)
        for i in range(24):
            a, d = s.u(0, TAU), s.u(0.02, 0.3)
            p = np.array([d * math.cos(a), 0.505, d * math.sin(a)])
            s.tube(spline([p, p + [s.u(-0.1, 0.1), 0.03, s.u(-0.1, 0.1)], p + [s.u(-0.2, 0.2) * 0.6, 0.0, s.u(-0.2, 0.2) * 0.6]], 3), 0.014, '#f0cd7a', GLAZE, 5)
        with s.at(x=-0.34, y=0.68, z=-0.12, rz=0.95):  # the lid, half torn off
            s.sheet(lambda u, v: (0.36 + 0.36 * v * math.cos(u), 0.10 * v * v * math.cos(u) ** 2, 0.36 * v * math.sin(u)), np.linspace(0, TAU, 21), np.linspace(0, 1, 5), '#f3ead6', PAPER, both=True)
        s.tube([(0.10, 0.5, 0.05), (0.34, 0.98, 0.18)], 0.022, '#f2f2ee', LEATHER, 6)
        s.box(0.09, 0.15, 0.018, '#f2f2ee', LEATHER, x=0.365, y=1.05, z=0.195, rz=-0.45, b=0.006)
    # a string with pictures from home, and small lamps on it
    line = lambda x: 4.98 - 0.045 * (x + 4.0) * (3.6 - x) * (1 if x < 3.6 else 0)
    s.tube([(x, line(x), -3.36) for x in np.linspace(-4.0, 3.6, 41)], 0.012, '#c9b98f', CLOTH, 4)
    for i in range(15):
        x = -3.8 + i * 0.52
        s.ball(0.045, 0.06, 0.045, '#ffcf80', LAMP + 2, su=8, sv=6, x=x, y=line(x) - 0.05, z=-3.36)
    for i, (x, c, d) in enumerate([(-3.2, '#e8b070', 0), (-1.75, '#8fb4c9', 1), (0.95, '#e0a080', 2), (2.35, '#a9c08a', 3)]):
        with s.at(x=x, y=line(x) - 0.52, z=-3.35, rz=s.u(-0.10, 0.10)):
            s.box(0.74, 0.90, 0.012, '#eeeae0', PAPER, b=0.003)
            s.box(0.62, 0.62, 0.012, c, LAMP, y=0.08, z=0.004, b=0.002)
            s.box(0.05, 0.16, 0.05, '#c9a35a', WOODY + 2, y=0.47, z=0.01, b=0.01)
            if d == 0:  # three of us
                for k, (a, r) in enumerate(((-0.17, 0.11), (0.0, 0.13), (0.17, 0.10))):
                    s.ball(r, r * 1.15, 0.006, ('#f2dcc4', '#f0a040', '#d98a3a')[k], LAMP, su=12, sv=6, x=a, y=-0.02, z=0.012)
                    s.ball(r * 0.62, r * 0.62, 0.006, ('#f2dcc4', '#f0a040', '#d98a3a')[k], LAMP, su=10, sv=6, x=a + 0.02, y=0.13, z=0.012)
            elif d == 1:  # the window
                for k in range(5):
                    s.box(0.012, 0.56, 0.006, '#f2f2ea', LAMP, x=-0.24 + k * 0.12, y=0.08, z=0.012, b=0.001)
                s.box(0.16, 0.12, 0.008, '#b5593a', LAMP, x=0.1, y=-0.15, z=0.014, b=0.002)
                s.leaf(0.24, 0.10, '#6f9a4a', n=3, x=0.1, y=-0.08, z=0.016)
            elif d == 2:  # me, small, on a table
                s.ball(0.16, 0.18, 0.006, '#f5b93a', LAMP, su=12, sv=6, y=0.0, z=0.012)
                s.ball(0.10, 0.10, 0.006, '#f5b93a', LAMP, su=10, sv=6, x=0.05, y=0.20, z=0.013)
                s.box(0.62, 0.10, 0.006, '#8d5632', LAMP, y=-0.18, z=0.012, b=0.001)
            else:  # the bowl of greens
                s.box(0.62, 0.26, 0.006, '#8d6a4a', LAMP, y=-0.10, z=0.011, b=0.001)
                s.ball(0.21, 0.09, 0.006, '#f3f1e8', LAMP, su=14, sv=6, y=-0.02, z=0.013)
                for k in range(5):
                    s.leaf(0.2, 0.09, '#5f9348', n=2, x=-0.12 + k * 0.06, y=0.0, z=0.016, rz=0.5 - k * 0.25)
    # two clocks: here, and at home
    for x, c, h in ((2.32, '#5f8fa3', 7.5), (3.12, '#c8553f', 11.5)):
        with s.at(x=x, y=0.10, z=-3.12):
            s.cyl(0.33, 0.20, c, PAINT, seg=28, y=0.42, z=-0.1, rx=math.pi / 2, b=0.04)
            s.cyl(0.285, 0.012, '#f3efe2', PAPER, seg=28, y=0.42, z=0.10, rx=math.pi / 2, b=0.003)
            for k in range(12):
                a = k * TAU / 12
                s.box(0.018, 0.045 if k % 3 else 0.075, 0.006, '#2a2a30', MATTE, x=0.235 * math.sin(a), y=0.42 + 0.235 * math.cos(a), z=0.116, rz=-a, b=0.001)
            a, m = h / 12 * TAU, (h % 1) * TAU
            s.rod((0, 0.42, 0.122), (0.13 * math.sin(a), 0.42 + 0.13 * math.cos(a), 0.122), 0.016, '#2a2a30', MATTE, 5)
            s.rod((0, 0.42, 0.127), (0.21 * math.sin(m), 0.42 + 0.21 * math.cos(m), 0.127), 0.010, '#2a2a30', MATTE, 5)
            for e in (-1, 1):
                s.rod((e * 0.16, 0.18, 0), (e * 0.24, 0.0, 0.04), 0.028, c, PAINT, 7)
                s.ball(0.10, 0.075, 0.10, '#d9d2c2', METAL, su=12, sv=8, x=e * 0.17, y=0.77, rz=-e * 0.5)
    # a cactus: the only thing here that needs nothing
    with s.at(x=6.55, y=0.10, z=-3.15):
        pot(s, 0.24, 0.34, '#d9cbb2', GLAZE, earth='#5a4636')
        s.lathe([(0.02, 0.28), (0.17, 0.36), (0.21, 0.55), (0.20, 0.80), (0.12, 0.96), (0.0, 1.0)], 14, '#5f8a5a', LEAF)
        for a in range(10):
            for k in range(5):
                y = 0.42 + k * 0.11
                r = 0.205 - 0.02 * abs(k - 1.5)
                s.rod((r * math.cos(a * 0.628), y, r * math.sin(a * 0.628)), ((r + 0.05) * math.cos(a * 0.628), y + 0.02, (r + 0.05) * math.sin(a * 0.628)), 0.004, '#efe6c8', MATTE, 3, cap=False)
        s.ball(0.06, 0.045, 0.06, '#e36a8a', LEAF, su=8, sv=6, x=0.05, y=1.0, z=0.05)
    # the laptop is shut for tonight; someone has put birds on it
    with s.at(x=6.75, y=-0.11, z=0.35, ry=-0.24):
        s.rbox(2.05, 0.10, 1.42, '#8a93a3', METAL, r=0.045, cut=0.5, y=0.05)
        s.box(1.98, 0.012, 1.35, '#4a5262', LEATHER, y=0.052, b=0.004)
        goose_sign(s, 0.22, '#d5533c', x=-0.55, y=0.108, z=0.25, rx=-math.pi / 2)
        s.cyl(0.20, 0.004, '#ffcf5a', PAPER, seg=20, x=0.30, y=0.10, z=-0.22, b=0.001)
        s.ball(0.10, 0.006, 0.08, '#f39a2f', PAPER, su=12, sv=4, x=0.28, y=0.106, z=-0.20)
        s.box(0.44, 0.004, 0.30, '#7fc0a9', PAPER, x=0.50, y=0.103, z=0.34, ry=0.3, b=0.001)
        s.box(0.42, 0.012, 0.42, '#f3e38a', PAPER, x=-0.12, y=0.105, z=-0.36, ry=-0.2, b=0.002)
        for k in range(3):
            s.box(0.28 - 0.07 * (k == 2), 0.002, 0.018, '#8a7f4a', PAPER, x=-0.12, y=0.113, z=-0.46 + k * 0.09, ry=-0.2, b=0.0005)
    with s.at(x=5.95, y=-0.11, z=1.75, ry=0.5):  # a pen, a rubber, thoughts that were thrown away
        s.tube([(-0.35, 0.03, 0), (0.30, 0.03, 0)], 0.028, '#2f4a7a', LEATHER, 8)
        s.lathe([(0.026, 0), (0.006, 0.10)], 8, '#c9c5ba', METAL, x=0.30, y=0.03, rz=-math.pi / 2)
    for x, z, r in ((-3.55, 0.55, 0.15), (2.45, 1.75, 0.13), (-3.42, 1.95, 0.11)):
        q = np.random.default_rng(int(x * 100) % 97)
        f = q.uniform(-1, 1, (6, 3)) * 7
        g = lambda a, b: r * (1 + 0.22 * sum(math.sin(np.dot(k, (math.cos(b) * math.cos(a), math.sin(b), math.cos(b) * math.sin(a)))) for k in f) / 3)
        s.sheet(lambda a, b: (x + g(a, b) * math.cos(b) * math.cos(a), -0.11 + r * 0.9 + g(a, b) * math.sin(b), z + g(a, b) * math.cos(b) * math.sin(a)), np.linspace(0, TAU, 15), np.linspace(-1.5, 1.5, 11), '#e6e2d6', PAPER)
    # the lamp is off. On it hangs the label of a flight
    with s.at(x=8.05, y=-0.11, z=-1.35):
        s.lathe([(0, 0), (0.46, 0), (0.47, 0.04), (0.40, 0.09), (0.06, 0.12), (0, 0.12)], 28, '#c9c5ba', PAINT)
        a, b, c = np.array([0, 0.1, 0]), np.array([0.42, 2.5, -0.1]), np.array([-1.05, 4.3, 0.35])
        for q in ((a, b), (b, c)):
            for e in (-0.05, 0.05):
                s.rod(q[0] + [0, 0, e], q[1] + [0, 0, e], 0.024, '#c9c5ba', PAINT, 7)
        for q in (a + [0, 0.05, 0], b, c):
            s.cyl(0.08, 0.18, '#8a8f96', METAL, seg=12, x=q[0], y=q[1], z=q[2] - 0.09, rx=math.pi / 2)
        with s.at(x=c[0] - 0.10, y=c[1] - 0.05, z=c[2], rz=-0.65):
            s.lathe([(0.12, 0.10), (0.16, 0.02), (0.44, -0.46), (0.45, -0.48), (0.42, -0.46, '#efe6d2'), (0.13, 0.0)], 26, '#c9c5ba', PAINT)
            s.ball(0.12, 0.16, 0.12, '#d9d2c2', GLASS, su=12, sv=8, y=-0.24)
        s.tube(spline([(0.05, 3.0, 0.02), (0.02, 2.8, 0.10), (0.04, 2.6, 0.12)], 4), 0.008, '#efe6d2', CLOTH, 4)
        with s.at(x=0.04, y=2.20, z=0.12, rz=0.08, ry=-0.3):
            s.box(0.42, 0.80, 0.012, '#f0eee6', PAPER, b=0.004)
            s.box(0.42, 0.14, 0.016, '#d5533c', PAPER, y=0.30, b=0.002)
            goose_sign(s, 0.13, '#d5533c', y=0.08, z=0.010)
            for k in range(7):
                s.box(0.022 + 0.012 * (k % 3), 0.18, 0.004, '#2a2a30', PAPER, x=-0.14 + k * 0.047, y=-0.24, z=0.008, b=0.0005)
    cage = Set()
    cage.cyl(1.68, 0.1, '#e8a62e', seg=40, y=-0.10)
    cage.box(2.3, 4.1, 1.4, '#0d1014', x=4.35, y=2.0, z=0.0, ry=-0.38)
    light([s], far=1.4, rays=96, extra=[cage])
    return {'dorm': s}


@scene
def bay():
    """a town by the sea, sixteen hours behind"""
    s, r = Set(62), np.random.default_rng(62)
    SEA = -5.5
    s.sheet(lambda u, v: (u, SEA, v), np.linspace(-190, 190, 20), np.array([-24, -34, -48, -66, -95, -140, -210, -330])[::-1][::-1], '#16264a', WATER)
    # hills: far, middle, near. Houses with windows on them
    def ridge(x0, x1, z, f, col, base=-14.0):
        X = np.linspace(x0, x1, int((x1 - x0) / 1.4))
        s.sheet(lambda u, v: (u, base + (f(u) - base) * v, z - 5 * v), X, np.linspace(0, 1, 4), lambda u, v: mix(col, dim(col, 0.55), 1 - v), MATTE)
    far = lambda x: SEA + 6.5 + 3.4 * math.sin(x * 0.035 + 1) + 1.5 * math.sin(x * 0.11) + (4.0 if x > 60 else 0) * (x - 60) / 60
    ridge(24, 150, -135, far, '#1a2c4e')
    ridge(-170, -44, -150, lambda x: SEA + 5 + 3 * math.sin(x * 0.04) + 1.2 * math.sin(x * 0.13), '#1a2c4e')
    mid = lambda x: SEA + 0.4 + 7.4 * (1 / (1 + math.exp(-(x - 23) * 0.22))) + 0.7 * math.sin(x * 0.35)
    ridge(6, 78, -58, mid, '#16243f')
    left = lambda x: SEA + 0.3 + 5.5 * (1 / (1 + math.exp((x + 25) * 0.28))) + 0.5 * math.sin(x * 0.4)
    ridge(-78, -8, -62, left, '#16243f')
    for f, x0, x1, z, n in ((mid, 13, 60, -57.5, 74), (left, -60, -13, -61.5, 60)):
        for i in range(n):
            x = r.uniform(x0, x1)
            v = r.uniform(0.15, 0.95)
            y, zz = -14 + (f(x) + 14) * v, z - 5 * v + 0.9
            if y < SEA + 0.4:
                continue
            w, h = r.uniform(1.0, 2.0), r.uniform(0.8, 1.5)
            c = mix('#2a3a5e', '#3a4668', r.random())
            s.shelf(w, h, 1.2, c, MATTE, x=x, y=y + h / 2 - 0.2, z=zz)
            s.put([(x - w / 2 - 0.12, y + h - 0.2, zz + 0.7), (x + w / 2 + 0.12, y + h - 0.2, zz + 0.7), (x, y + h + 0.45, zz + 0.7), (x + w / 2 + 0.12, y + h - 0.2, zz - 0.6), (x, y + h + 0.45, zz - 0.6), (x - w / 2 - 0.12, y + h - 0.2, zz - 0.6)], [(0, 0.3, 1)] * 3 + [(0.6, 0.7, 0.2)] * 2 + [(-0.6, 0.7, 0.2)], [(0, 1, 2), (1, 3, 4), (1, 4, 2), (5, 0, 2), (5, 2, 4)], dim(c, 0.6), MATTE)
            for k in range(int(w / 0.45)):
                if r.random() < 0.52:
                    s.flat(0.20, 0.26, r.choice(['#ffcf80', '#ffe0a8', '#ffb866', '#bcd8ff'], p=[0.45, 0.3, 0.17, 0.08]), WINDOW + int(r.integers(8)), x=x - w / 2 + 0.3 + k * 0.45, y=y + h * 0.45 - 0.1, z=zz + 0.62)
    # the road along the water, and its lamps
    for i in range(44):
        x = -62 + i * 2.9
        if -13 < x < 9:
            continue
        z = -52.5
        s.rod((x, SEA + 0.1, z), (x, SEA + 1.5, z), 0.03, '#3a4668', MATTE, 3, cap=False)
        s.ball(0.10, 0.10, 0.10, '#ffc070', LAMP + 4, su=6, sv=4, x=x, y=SEA + 1.55, z=z)
    # the wharf on its wooden legs, with sheds and lamps
    for i in range(34):
        x = -2.4 + i * 0.75
        for z in (-47.2, -44.8):
            s.rod((x, SEA - 1, z), (x, SEA + 1.05, z), 0.07, '#1f2a44', MATTE, 4, cap=False)
    s.box(26, 0.22, 3.0, '#2f3a56', WOODX, x=10, y=SEA + 1.1, z=-46, b=0.03, cut=5)
    for i in range(14):
        x = -2.6 + i * 1.95
        s.rod((x, SEA + 1.2, -44.6), (x, SEA + 2.5, -44.6), 0.03, '#3a4668', MATTE, 4, cap=False)
        s.ball(0.11, col='#ffc878', mat=LAMP + 4, su=7, sv=5, x=x, y=SEA + 2.55, z=-44.6)
    for x, w, c in ((0.4, 2.0, '#8a4a4a'), (12.8, 2.4, '#4a6a7a'), (16.4, 3.0, '#7a6a4a'), (20.4, 2.2, '#5a4a7a')):
        s.shelf(w, 1.2, 1.6, dim(c, 0.5), MATTE, x=x, y=SEA + 1.8, z=-46.4)
        s.flat(w * 0.8, 0.5, '#ffd28a', LAMP + 2, x=x, y=SEA + 1.7, z=-45.58)
        for k in range(int(w / 0.3)):
            s.flat(0.28, 0.24, '#d9564a' if k % 2 else '#efe6d2', LAMP, x=x - w / 2 + 0.16 + k * 0.3, y=SEA + 2.28, z=-45.4, rx=-0.5)
    # the big slide with the lamps on it
    rail = spline([(7.6, 0.9, 0), (8.8, 3.2, -0.6), (10.0, 5.0, -1.0), (11.0, 3.4, -1.2), (11.8, 1.6, -1.2), (12.9, 2.9, -1.0), (13.9, 3.9, -0.8), (14.9, 2.3, -0.6), (15.8, 1.1, -0.4), (17.2, 2.1, -0.2), (18.4, 1.2, 0)], 5) + [0, SEA + 0.4, -47.4]
    for d in (0, 0.28):
        s.tube(rail + [0, d * 0.1, d], 0.05, '#c9d2e8', PAINT, 5)
    for k, p in enumerate(rail):
        s.rod(p, (p[0], SEA + 1.1, p[2]), 0.028, '#5a688a', MATTE, 3, cap=False)
        s.ball(0.075, col=('#ff8ab0', '#ffd28a', '#8ad8ff')[k % 3], mat=LAMP + 4, su=6, sv=4, x=p[0], y=p[1] + 0.16, z=p[2])
    # the wheel turns by itself, here are only its legs
    for e in (-1, 1):
        for d in (-0.5, 0.5):
            s.rod((4.6 + e * 1.5, SEA + 1.1, -46 + d), (4.6, SEA + 5.9, -46 + d), 0.08, '#8a96b8', PAINT, 5)
    # a light for ships
    X, Z = -21.5, -50.0
    s.ball(3.4, 1.3, 2.2, '#1d2740', MATTE, su=14, sv=8, x=X, y=SEA, z=Z)
    s.lathe([(0.62, 1.0), (0.44, 4.6), (0.62, 4.65), (0.62, 4.75), (0.36, 4.76), (0.36, 5.4), (0.5, 5.42), (0.0, 5.95)], 14, '#c9d2e8', PLASTER, x=X, y=SEA, z=Z)
    s.lathe([(0.545, 2.1), (0.50, 3.0)], 14, '#b8453a', PLASTER, x=X, y=SEA, z=Z + 0.01)
    s.lathe([(0.33, 4.8), (0.33, 5.38)], 12, '#fff0c0', LAMP + 5, x=X, y=SEA, z=Z)
    # boats that sleep
    for x, z, k in ((-9.5, -40, 1.0), (-4.4, -43.5, 0.8), (27.0, -41, 1.1), (-15.2, -44, 0.8)):
        with s.at(x=x, y=SEA, z=z, k=k, ry=r.uniform(-0.5, 0.5)):
            s.slab([(-1.1, 0.45), (-0.95, 0), (0.8, 0), (1.25, 0.5)], 0.7, '#5a688a', PAINT, b=0.1)
            s.rod((0.1, 0.4, 0), (0.1, 3.2, 0), 0.035, '#8a96b8', PAINT, 4)
            s.rod((0.1, 0.9, 0), (-1.0, 0.85, 0), 0.03, '#8a96b8', PAINT, 4)
            s.ball(0.06, col='#fff0c0', mat=LAMP + 4, su=6, sv=4, x=0.1, y=3.25)
    # trees between us and the water, and the house of the others who are still awake
    for i in range(46):
        side = 1 if i % 2 else -1
        x = side * r.uniform(10, 34) + (3 if side > 0 else -2)
        z = -r.uniform(17, 33)
        k = 1 - (z + 33) / 16 * 0.25
        redwood(s, x, -16, z, r.uniform(11, 17.5) * k * (0.72 + 0.28 * min(1, (abs(x) - 8) / 12)), '#13203a', seed=i)
    with s.at(x=21.5, y=-13, z=-21, ry=-0.45):
        s.box(12, 15.5, 6, '#26324e', PLASTER, y=5.5, b=0.05, cut=2)
        s.box(12.4, 0.4, 6.4, '#36425e', PLASTER, y=13.3, b=0.05)
        for i in range(9):
            for j in range(8):
                on = r.random() < 0.36
                s.shelf(0.9, 1.1, 0.06, '#36425e', PLASTER, x=-5.1 + i * 1.28, y=0.4 + j * 1.6, z=3.02)
                s.flat(0.74, 0.94, r.choice(['#ffcf80', '#ffe0a8', '#ffb866', '#b8c8ff']) if on else '#1a2540', WINDOW + int(r.integers(8)) if on else GLASS, x=-5.1 + i * 1.28, y=0.4 + j * 1.6, z=3.07)
    light([s], far=1.6, rays=32)
    w = Set(63)  # the wheel
    R = 3.7
    for z in (-0.32, 0.32):
        w.ring(R, 0.055, '#a9b6d8', PAINT, 48, 5, z=z, rx=math.pi / 2)
        w.ring(R * 0.62, 0.035, '#a9b6d8', PAINT, 40, 4, z=z, rx=math.pi / 2)
    for k in range(16):
        a = k * TAU / 16
        c, d = math.cos(a), math.sin(a)
        for z in (-0.32, 0.32):
            w.rod((0, 0, z), (R * c, R * d, z), 0.028, '#8a96b8', PAINT, 3, cap=False)
        for q in range(1, 7):
            w.ball(0.055, col=('#ff6a9a', '#ffd06a', '#6ad0ff', '#ffffff')[(k + q) % 4], mat=LAMP + 4, su=5, sv=4, x=R * c * q / 6.4, y=R * d * q / 6.4, z=0.36)
    for k in range(48):
        a = k * TAU / 48
        w.ball(0.075, col=('#ff8ab0', '#ffe0a0')[k % 2], mat=LAMP + 5, su=6, sv=4, x=R * math.cos(a), y=R * math.sin(a), z=0.40)
    w.cyl(0.26, 1.0, '#c9d2e8', PAINT, seg=14, z=-0.5, rx=math.pi / 2)
    # what the lamps do on the water, and the moon
    g = Set(64)
    g.sheet(lambda u, v: (-23 + 3.1 * v * math.cos(u), 17.5 + 3.1 * v * math.sin(u), -110), np.linspace(0, TAU, 33), [0, 0.93, 1.0], lambda u, v: lin('#e8efff') * (1.5 if v < 0.95 else 0), MATTE)
    g.sheet(lambda u, v: (-23 + 13 * v * math.cos(u), 17.5 + 13 * v * math.sin(u), -111), np.linspace(0, TAU, 33), np.linspace(0.2, 1, 9), lambda u, v: lin('#8fb0ee') * 0.16 * (1 - v) ** 2.2, MATTE)
    for i in range(150):
        z = -48 - 60 * r.random() ** 1.4
        x = -23 * (13.2 - z) / 123 * 1.02 + r.normal() * (1.2 + (z + 104) * 0.035)
        l = r.uniform(0.3, 1.5)
        g.sheet(lambda u, v: (x + u * l, SEA + 0.06 + v * (0.07 - z * 0.0016), z), np.linspace(-1, 1, 5), [-0.5, 0.5], lambda u, v: lin('#bcd0ff') * 0.55 * (1 - abs(u)), MATTE)
    lamps = [(-2.6 + i * 1.95, '#ffc070', 0.30) for i in range(14)] + [(4.6 + d, c, 0.42) for d, c in ((-2.6, '#ff6a9a'), (-1.2, '#ffd06a'), (0, '#ff8ab0'), (1.3, '#6ad0ff'), (2.6, '#ffd06a'))]
    for x, c, k in lamps:
        for j in range(6):
            z = -50.0 - j * 2.6 + r.uniform(-0.6, 0.6)
            l = r.uniform(0.16, 0.36)
            X = x * (13.2 - z) / 58 + 1.7 * (1 - (13.2 - z) / 58) + r.uniform(-0.2, 0.2)
            g.sheet(lambda u, v: (X + u * l, SEA + 0.12 + v * 0.26, z), np.linspace(-1, 1, 5), [-0.5, 0, 0.5], lambda u, v: lin(c) * k * (1 - j / 7) * (1 - abs(u)) * (1 - abs(v) * 1.8), MATTE)
    return {'bay': s, 'bay_wheel': w, 'bay_light': g}

@scene
def phone():
    """the phone is a small lit room: the window at home, where it is already tomorrow"""
    b = Set(65)
    W, H = 2.15, 4.0
    def round_rect(w, h, r, n=6):
        q = []
        for cx, cy, a in ((w / 2 - r, h / 2 - r, 0), (-w / 2 + r, h / 2 - r, 1), (-w / 2 + r, -h / 2 + r, 2), (w / 2 - r, -h / 2 + r, 3)):
            q += [(cx + r * math.cos((a + t) * math.pi / 2), cy + r * math.sin((a + t) * math.pi / 2)) for t in np.linspace(0, 1, n)]
        return q
    b.slab(round_rect(W + 0.22, H + 0.26, 0.24), 0.24, '#12161c', LEATHER, b=0.05, holes=[round_rect(W - 0.02, H - 0.02, 0.12)], y=H / 2 + 0.06)
    b.slab(round_rect(W + 0.24, H + 0.28, 0.25), 0.08, '#8a93a3', METAL, b=0.02, holes=[round_rect(W + 0.10, H + 0.14, 0.2)], y=H / 2 + 0.06)
    b.box(0.04, 0.44, 0.09, '#8a93a3', METAL, x=W / 2 + 0.13, y=2.9, b=0.015)
    for y in (3.15, 2.75):
        b.box(0.04, 0.30, 0.09, '#8a93a3', METAL, x=-W / 2 - 0.13, y=y, b=0.015)
    b.rbox(0.44, 0.075, 0.02, '#05070a', GLASS, r=0.03, y=H - 0.06, z=0.10)
    b.ball(0.022, 0.022, 0.01, '#2f4f7a', GLASS, su=8, sv=5, x=0.12, y=H - 0.06, z=0.112)
    # what it leans on, and the cable
    b.rbox(1.5, 0.10, 1.25, '#4a4038', WOODX + 4, r=0.04, cut=0.5, y=-0.02, z=-0.18)
    b.box(1.5, 0.12, 0.07, '#4a4038', WOODX + 4, y=0.05, z=0.24, b=0.025)
    b.tube(spline([(0.0, -0.02, 0.16), (0.02, -0.01, 0.52), (0.42, 0.0, 0.82), (1.05, 0.0, 0.70), (1.75, 0.0, 0.95), (2.35, 0.0, 0.55), (2.9, 0.0, -0.6)], 6), 0.026, '#c9c5ba', LEATHER, 7)
    light([b], far=0.7, rays=64)
    s = Set(66)
    S = '#f0cfa0'
    s.sheet(lambda u, v: (-W / 2, v, u), np.linspace(-1.52, -0.02, 6)[::-1], np.linspace(1.5, H + 0.06, 8), S, PLASTER)
    with s.at(x=-W / 2, ry=math.pi / 2):
        tiles(s, 0.02, 1.50, 0.08, 1.52, 0.29, '#ead9b8', others=((0.08, '#7f9f8d'), (0.05, '#b9785a')), gap=0.02, seed=8)
        s.box(1.48, 0.05, 0.05, '#d9c3a0', STONE, x=0.76, y=1.545, z=0.015, b=0.012, cut=0.4)
    s.sheet(lambda u, v: (W / 2, v, u), np.linspace(-1.52, -0.02, 6), np.linspace(0.06, H + 0.06, 10), S, PLASTER)
    s.sheet(lambda u, v: (u, H + 0.04, v), np.linspace(-W / 2, W / 2, 7), np.linspace(-1.52, -0.02, 6), '#fbe9c8', PLASTER)
    s.sheet(lambda u, v: (u, 0.08, v), np.linspace(-W / 2, W / 2, 7), np.linspace(-1.52, -0.02, 6)[::-1], '#a8805a', STONE)
    with s.at(z=-1.50):
        tiles(s, -W / 2, W / 2, 0.08, 1.52, 0.29, '#ead9b8', others=((0.08, '#7f9f8d'), (0.05, '#b9785a')), gap=0.02)
        s.box(W, 0.08, 0.16, '#d9c3a0', STONE, y=1.56, z=0.06, b=0.02, cut=0.4)
        for x, w in ((-W / 2 + 0.2, 0.2), (W / 2 - 0.19, 0.17)):  # nothing may look out behind the phone
            s.sheet(lambda u, v: (x + u, v, 0.0), [-w, w], np.linspace(1.58, H + 0.06, 6), S, PLASTER)
        s.sheet(lambda u, v: (u, v, 0.0), np.linspace(-W / 2, W / 2, 5), [3.62, H + 0.06], S, PLASTER)
        # tomorrow
        s.sheet(lambda u, v: (u, v, -0.30), np.linspace(-W / 2, W / 2 - 0.12, 7), np.linspace(1.4, 3.8, 9), lambda u, v: mix('#ffdfa0', '#f7c07a', (v - 1.4) / 2.4), LAMP + 1)
        for x, w, h in ((-0.62, 0.42, 0.62), (-0.18, 0.30, 0.40), (0.42, 0.46, 0.82), (0.86, 0.30, 0.52)):
            s.flat(w, h, '#d09468', LAMP, x=x, y=1.58 + h / 2, z=-0.26)
            for i in range(int(w / 0.1)):
                for j in range(int(h / 0.13)):
                    s.flat(0.045, 0.06, '#a8704c', LAMP, x=x - w / 2 + 0.07 + i * 0.1, y=1.66 + j * 0.13, z=-0.255)
        for k in range(7):
            s.box(0.022, 2.1, 0.03, '#eef0e2', PAINT, x=-0.78 + k * 0.27, y=2.62, z=-0.10, b=0.006, cut=0.5)
        for y in (1.86, 2.72, 3.4):
            s.box(1.9, 0.026, 0.034, '#eef0e2', PAINT, y=y, z=-0.09, b=0.006, cut=0.5)
        for x in (-0.84, 0.92):
            s.box(0.09, 2.10, 0.12, '#7f9c88', WOODY + 3, x=x, y=2.60, z=0.02, b=0.02, cut=0.5)
        s.box(1.84, 0.09, 0.12, '#7f9c88', WOODX + 3, x=0.04, y=3.62, z=0.02, b=0.02, cut=0.5)
        s.sheet(lambda u, v: (-0.98 + 0.30 * u * (1 - 0.35 * v), 3.70 - 1.95 * v, 0.14 + 0.035 * math.sin(u * 19)), np.linspace(0, 1, 25), np.linspace(0, 1, 9)[::-1], lambda u, v: mix('#d98a6a', '#efc79a', 0.5 + 0.5 * math.sin(u * 19)), CLOTH, both=True)
        with s.at(x=0.62, y=1.60, z=0.08):
            pot(s, 0.17, 0.24, '#b5593a')
            for i in range(9):
                a = i * 2.4
                s.leaf(s.u(0.45, 0.75), 0.085, mix('#5f8a4a', '#86a85a', s.u()), bend=s.u(0.05, 0.5), sway=3, tip='#b5bf6a', n=4, x=0.06 * math.sin(a), y=0.2, z=0.05 * math.cos(a), ry=a, rx=s.u(0.02, 0.2))
        with s.at(x=0.22, y=1.60, z=0.08):
            s.lathe([(0, 0), (0.07, 0), (0.075, 0.24), (0.04, 0.30), (0.04, 0.34, '#c23b2e'), (0, 0.35)], 12, '#9fc0a0', GLASS)
    # a calendar from which somebody tears off the days, and a certificate even here
    with s.at(x=W / 2 - 0.012, y=2.72, z=-0.78, ry=-math.pi / 2):
        s.box(0.52, 0.74, 0.03, '#c8402c', PAPER, b=0.008)
        s.box(0.42, 0.46, 0.05, '#f8f2e2', PAPER, y=-0.08, z=0.02, b=0.006)
        s.word('29', 0.24, 0.008, '#c8402c', PAPER, font='hei', y=-0.16, z=0.05)
    with s.at(x=-W / 2 + 0.012, y=2.55, z=-0.80, ry=math.pi / 2):
        s.box(0.78, 0.56, 0.02, '#b8322a', PAPER, b=0.005)
        s.box(0.68, 0.46, 0.02, '#fbf0cc', PAPER, z=0.006, b=0.003)
        s.word('奖状', 0.13, 0.006, '#c02a22', PAPER, y=0.08, z=0.018)
        with s.at(y=-0.08):
            rows(s, 0.46, 0.18, 3, '#a08a70', z=0.018)
    s.rbox(1.96, 0.11, 0.56, '#8a5a34', WOODX + 4, r=0.04, cut=0.4, y=0.715, z=-0.70)
    for e in (-1, 1):
        s.box(0.09, 0.62, 0.44, '#7a4c2c', WOODY + 3, x=e * 0.80, y=0.36, z=-0.72, b=0.02)
    with s.at(x=0.72, y=0.77, z=-0.62):
        s.lathe([(0, 0), (0.10, 0), (0.11, 0.02), (0.115, 0.19), (0.12, 0.20, '#3f74ad'), (0.11, 0.205), (0.10, 0.17, '#f4f1e8'), (0, 0.165, '#a8703a')], 18, '#f4f1e8', GLAZE)
    light([s], far=0.9, rays=96)
    return {'phone_body': b, 'phone_room': s}

# ------------------------------------------------------------------ 6: a sea of paper
@scene
def letters():
    """three kinds of paper that fill the sea. They lie flat, a little bent"""
    W, H = 0.92, 1.26
    bend = lambda x, z: math.sin(x * 2.4) * 0.045 + z * z * 0.05
    lie = lambda s, w, h, x, z, c, up=0.006: s.sheet(lambda u, v: (x + u * w / 2, bend(x + u * w / 2, z + v * h / 2) + up, z + v * h / 2), [-1, 1], [1, -1], c)
    base = lambda s, c, w=W, h=H, nx=3, ny=4: s.sheet(lambda u, v: (u, bend(u, v), v), np.linspace(-w / 2, w / 2, nx + 1), np.linspace(-h / 2, h / 2, ny + 1)[::-1], c)
    a = Set(71)  # no, but thank you
    base(a, '#f6f3ec')
    lie(a, 0.13, 0.10, -0.33, -0.50, '#7f8fa0')
    lie(a, 0.30, 0.035, -0.08, -0.51, '#8d97a1')
    for i, w in enumerate((0.36, 0.70, 0.66, 0.72, 0.52, 0.70, 0.60)):
        lie(a, w, 0.024, -0.37 + w / 2, -0.32 + i * 0.095, '#5b6672' if i == 0 else '#adb4ba')
    lie(a, 0.22, 0.05, 0.20, 0.48, '#6f86b0')
    b = Set(72)  # me, on one page
    base(b, '#f8f6f0')
    lie(b, 0.20, 0.25, -0.30, -0.44, '#d9b46a')
    lie(b, 0.10, 0.10, -0.30, -0.47, '#8a6a3a', 0.009)
    lie(b, 0.46, 0.06, 0.12, -0.52, '#4a5562')
    lie(b, 0.34, 0.026, 0.06, -0.43, '#9aa3ab')
    for i in range(6):
        w = (0.24, 0.72, 0.62, 0.28, 0.70, 0.54)[i]
        lie(b, w, 0.030 if i % 3 == 0 else 0.022, -0.38 + w / 2, -0.20 + i * 0.115, '#6d7884' if i % 3 == 0 else '#b3bac0')
    c = Set(73)  # an envelope
    base(c, '#ece4d2', 1.08, 0.72, 3, 2)
    for e in (-1, 1):
        c.sheet(lambda u, v: (e * 0.54 * (1 - u), bend(e * 0.54 * (1 - u), -0.36 + 0.42 * u) + 0.010 - 0.004 * v, -0.36 + 0.42 * u + 0.016 * v), np.linspace(0, 1, 4)[::e], [1, 0], '#bcae90')
    lie(c, 0.30, 0.10, 0.10, 0.18, '#c9bfa8')
    lie(c, 0.15, 0.17, 0.41, -0.22, '#b8605a')
    out = {'letter': a, 'cv': b, 'envelope': c}
    return out


@scene
def flotsam():
    """what swims in it: the furniture of offices"""
    out = {}
    s = Set(74)  # a cabinet, one drawer open
    C = '#6f7f86'
    s.box(1.9, 4.2, 2.1, C, PAINT, y=0.2, b=0.05, cut=0.7)
    for k in range(3):
        o = 1.15 if k == 2 else 0.0
        y = -1.15 + k * 1.33
        s.box(1.72, 1.20, 0.10, mix(C, '#9fb0b6', 0.35), PAINT, y=y, z=1.08 + o, b=0.03, cut=0.6)
        s.box(0.52, 0.09, 0.10, '#c9cfd0', METAL, y=y + 0.02, z=1.18 + o, b=0.03)
        s.box(0.52, 0.22, 0.03, '#e9e4d6', PAPER, y=y + 0.34, z=1.14 + o, b=0.008)
        if o:
            for e in (-1, 1):
                s.box(0.05, 0.9, 1.2, dim(C, 0.8), PAINT, x=e * 0.82, y=y - 0.12, z=1.1, b=0.01)
            s.box(1.6, 0.05, 1.2, dim(C, 0.8), PAINT, y=y - 0.55, z=1.1, b=0.01)
            for i in range(9):
                s.box(1.46, 0.92, 0.03, s.pick(['#d9b46a', '#c9a05a', '#e3c98a', '#b8605a']), PAPER, y=y + s.u(-0.02, 0.10), z=0.62 + i * 0.12, rx=s.u(-0.10, 0.16), b=0.004)
    light([s], far=0.9, rays=64)
    out['sea_cabinet'] = s
    s = Set(75)  # a chair with wheels
    F, M = '#3f4f5e', '#8a9298'
    s.rbox(2.3, 0.42, 2.2, F, CLOTH, r=0.18, cut=0.5, puff=0.06, y=0.0)
    s.rbox(2.1, 2.3, 0.36, F, CLOTH, r=0.17, cut=0.5, puff=0.05, y=1.95, z=-1.15, rx=-0.14)
    s.tube(spline([(0, -0.2, -0.5), (0, -0.1, -1.25), (0, 0.8, -1.42), (0, 1.5, -1.38)], 5), 0.09, M, METAL, 8, flat=0.6)
    s.rod((0, -0.2, 0), (0, -1.5, 0), 0.12, M, METAL, 10)
    for k in range(5):
        a = k * TAU / 5
        s.tube([(0, -1.45, 0), (1.15 * math.cos(a), -1.62, 1.15 * math.sin(a))], lambda q: 0.11 - 0.05 * q, M, METAL, 7)
        s.ball(0.15, 0.17, 0.13, '#23292e', LEATHER, su=10, sv=7, x=1.15 * math.cos(a), y=-1.82, z=1.15 * math.sin(a))
    for e in (-1, 1):
        s.tube(spline([(e * 1.0, -0.1, 0.1), (e * 1.36, 0.1, 0.1), (e * 1.38, 0.85, 0.1)], 4), 0.07, M, METAL, 7)
        s.rbox(0.30, 0.16, 1.3, '#23292e', LEATHER, r=0.07, cut=0.6, x=e * 1.38, y=0.92, z=0.05)
    light([s], far=0.9, rays=64)
    out['sea_chair'] = s
    s = Set(76)  # a letter box that is full
    R = '#a8483e'
    s.sheet(lambda u, v: (0.95 * math.cos(u), 1.35 + 0.95 * math.sin(u), v), np.linspace(0, math.pi, 17), np.linspace(-0.9, 0.9, 5), R, PAINT)
    for e in (-1, 1):
        s.slab([(0.95 * math.cos(a), 1.35 + 0.95 * math.sin(a)) for a in np.linspace(0, math.pi, 17)] + [(-0.95, -1.4), (0.95, -1.4)], 0.06, R, PAINT, z=e * 0.9)
        s.sheet(lambda u, v: (e * 0.95, v, u), np.linspace(-0.9, 0.9, 5)[::-e], np.linspace(-1.4, 1.35, 6), R, PAINT)
        s.box(0.14, 0.9, 0.14, '#4a4f55', PAINT, x=e * 0.75, y=-1.7, z=0.6)
    s.box(1.5, 0.12, 0.10, dim(R, 0.7), PAINT, y=1.30, z=0.96, b=0.03)
    s.box(1.36, 0.62, 0.05, '#1a1d22', MATTE, y=1.66, z=0.915, b=0.01)
    s.box(1.4, 0.06, 0.70, mix(R, '#ffffff', 0.12), PAINT, y=1.30, z=1.22, rx=0.75, b=0.02)
    s.box(0.9, 0.62, 0.03, '#f2ead6', PAPER, y=0.35, z=0.95, b=0.006)
    for i in range(3):
        s.box(0.62 - 0.12 * i, 0.05, 0.01, '#8a8f96', PAPER, y=0.50 - i * 0.14, z=0.97, b=0.002)
    for i in range(9):
        s.box(0.92, 0.025, 0.62, s.pick(['#f4efe2', '#ece4d2', '#f8f6f0']), PAPER, x=s.u(-0.18, 0.18), y=1.42 + i * 0.05, z=1.02 + s.u(-0.10, 0.22), rx=s.u(-0.25, 0.30), ry=s.u(-0.3, 0.3), b=0.004)
    light([s], far=0.9, rays=64)
    out['sea_box'] = s
    s = Set(77)  # nobody hung up
    K = '#2b3238'
    s.slab([(-0.85, -0.1), (0.85, -0.1), (0.72, 0.42), (0.40, 0.62), (-0.40, 0.62), (-0.72, 0.42)], 1.3, K, LEATHER, b=0.08)
    s.cyl(0.40, 0.08, '#d9d6cc', LEATHER, seg=26, y=0.36, z=0.56, rx=1.05)
    for k in range(10):
        a = 0.6 + k * 0.55
        with s.at(y=0.36, z=0.56, rx=1.05):
            s.cyl(0.055, 0.012, K, LEATHER, seg=9, x=0.27 * math.cos(a), y=0.08, z=0.27 * math.sin(a), b=0.002)
    with s.at(x=1.5, y=-0.02, z=0.75, ry=0.8, rz=0.12):
        s.tube(spline([(-0.62, 0.0, 0), (-0.40, 0.16, 0), (0.40, 0.16, 0), (0.62, 0.0, 0)], 5), 0.095, K, LEATHER, 10)
        for e in (-1, 1):
            s.cyl(0.20, 0.17, K, LEATHER, seg=18, x=e * 0.60, y=-0.12, rz=-e * 0.25)
    t = np.linspace(0, 1, 60)
    way = spline([(-0.6, 0.05, 0.62), (-0.2, -0.05, 1.15), (0.5, 0.0, 1.35), (1.05, 0.0, 1.18)], 20)
    q = np.array([way[int(x * (len(way) - 1))] for x in t])
    s.tube(q + np.stack([0.05 * np.cos(t * 95), 0.05 + 0.05 * np.sin(t * 95), 0 * t], 1), 0.018, K, LEATHER, 5)
    light([s], far=0.7, rays=64)
    out['sea_phone'] = s
    return out


@scene
def offices():
    """where the letters go"""
    s, r = Set(78), np.random.default_rng(78)
    for i, (x, z, w, h, d, c) in enumerate([
        (-37, -50, 6.0, 12, 6, '#5f6f7c'), (-26.5, -56, 5.2, 17, 6, '#66747f'), (-18.6, -50, 4.2, 8.5, 5, '#5a6874'), (-8.6, -60, 4.4, 13, 5, '#6b7883'),
        (6.2, -59, 5.0, 10, 5, '#5f6d78'), (15.8, -51, 4.4, 14.5, 5, '#667480'), (24.8, -57, 5.8, 19, 6, '#5c6a76'), (36, -50, 5.2, 10, 6, '#66737e')]):  # fmt: skip
        c = lin(c)
        s.box(w, h + 12, d, c, PLASTER, x=x, y=h / 2 - 6, z=z, b=0.10, cut=3)
        if i % 3 == 1:
            s.box(w * 0.7, 3.2, d * 0.7, c, PLASTER, x=x, y=h + 1.4, z=z, b=0.10)
            s.rod((x, h + 3, z), (x, h + 7, z), 0.09, '#8a959e', PAINT, 5)
            s.ball(0.16, col='#ff6a50', mat=LAMP + 4, su=7, sv=5, x=x, y=h + 7, z=z)
        elif i % 3 == 2:
            s.lathe([(w * 0.40, 0), (w * 0.40, 1.4), (0.2, 3.2), (0, 3.2)], 4, c, PLASTER, x=x, y=h, z=z, ry=math.pi / 4)
        n, m = int(w / 0.62), int(h / 0.95)
        for a in range(n):
            for b in range(m):
                X, Y = x + (a - (n - 1) / 2) * 0.62, 0.6 + b * 0.95
                on = r.random() < 0.15
                s.flat(0.46, 0.62, '#ffd9a0' if on else '#3f4c58', LAMP + 2 if on else GLASS, x=X, y=Y, z=z + d / 2 + 0.02)
        for b in range(0, m, 6):
            s.shelf(w + 0.14, 0.14, 0.2, c * 1.25, PLASTER, x=x, y=0.6 + b * 0.95 - 0.48, z=z + d / 2)
    light([s], far=2.5, rays=24)
    return {'offices': s}

# ------------------------------------------------------------------ 7: the ceremony, and the lift
def lattice(n):
    """smooth noise between 0 and 1 for hills and stones"""
    g = np.random.default_rng(n).random((64, 64))

    def f(x, y=0.0):
        i, j = math.floor(x), math.floor(y)
        u, v = x - i, y - j
        u, v = u * u * (3 - 2 * u), v * v * (3 - 2 * v)
        q = lambda a, b: g[a % 64, b % 64]
        return (q(i, j) * (1 - u) + q(i + 1, j) * u) * (1 - v) + (q(i, j + 1) * (1 - u) + q(i + 1, j + 1) * u) * v

    return f


@scene
def pit():
    """Everything stands on y = -4. The red carpet does not lead to the stage"""
    s, G, W = Set(81), -4.0, '#4a372c'
    # the ground, with a hole in it
    nz = lattice(3)
    US = np.linspace(0, TAU, 73)
    RS = np.array([4.25, 4.6, 5.2, 6.0, 7.2, 9, 11.5, 15, 20, 27, 36, 50, 70])

    def land(a, r):
        x, z = r * math.cos(a), r * math.sin(a)
        return x, G + (nz(x * 0.35, z * 0.35) - 0.5) * 0.35 * min(1, (r - 4.2) / 4) + (nz(x * 0.06 + 9, z * 0.06) - 0.5) * 2.2 * min(1, max(0, r - 14) / 20), z

    def soil(a, r):
        x, z = r * math.cos(a), r * math.sin(a)
        k = min(1, max(0, (r - 6 + 5 * (nz(x * 0.5 + 3, z * 0.5) - 0.5)) / 5))
        return mix(mix('#5a4636', '#4a3a2e', nz(x * 1.7, z * 1.7)), mix('#6f6a3c', '#8a7a44', nz(x * 0.8, z * 0.8 + 7)), k)

    s.sheet(land, US, RS, soil, PLASTER)
    # the mouth of the shaft: stones, and planks round it
    s.lathe([(4.30, G - 0.5), (4.75, G - 0.4), (4.75, G + 0.02), (4.68, G + 0.16), (4.18, G + 0.18), (4.08, G + 0.06), (4.08, G - 3.2)], 72, '#6a5a4c', STONE)
    for k in range(26):
        a = k * TAU / 26
        s.box(0.04, 0.6, 0.72, '#2c221c', MATTE, x=4.42 * math.cos(a), y=G - 0.05, z=4.42 * math.sin(a), ry=-a + math.pi / 2, b=0.01)
    # the frame: squared timber, iron at the joints
    top = {e: np.array([e * 0.95, 7.6, -1.2]) for e in (-1, 1)}
    foot = {e: np.array([e * 4.7, G, -1.2]) for e in (-1, 1)}
    for e in (-1, 1):
        s.strut(foot[e], top[e] + [0, 0.5, 0], 0.36, 0.36, W, WOODY + 2, b=0.04, cut=1.0)
        s.strut((e * 4.7, G, 1.8), (e * 0.95, 8.1, 0.4), 0.36, 0.36, W, WOODY + 2, b=0.04, cut=1.0)
        s.box(1.0, 0.34, 1.0, '#6a5a4c', STONE, x=e * 4.7, y=G + 0.1, z=-1.2, b=0.06)
        s.box(1.0, 0.34, 1.0, '#6a5a4c', STONE, x=e * 4.7, y=G + 0.1, z=1.8, b=0.06)
        for k in range(4):
            y = -2 + k * 2.4
            x = 4.7 + (0.95 - 4.7) * (y + 4) / 11.6
            s.strut((e * x, y, -1.2), (e * x, y, 1.75 - 0.1 * k), 0.24, 0.24, W, WOODZ + 2, b=0.03)
            for z in (-1.2, 1.72 - 0.11 * k):
                s.box(0.46, 0.46, 0.44, '#3a3a3c', METAL, x=e * x, y=y, z=z, rz=e * 0.31, b=0.03)
                s.ball(0.05, col='#8a8a86', mat=METAL, su=8, sv=5, x=e * x - 0.12, y=y + 0.12, z=z + 0.23)
                s.ball(0.05, col='#8a8a86', mat=METAL, su=8, sv=5, x=e * x + 0.12, y=y - 0.12, z=z + 0.23)
            if k < 3:
                x2 = 4.7 + (0.95 - 4.7) * (y + 2.4 + 4) / 11.6
                s.strut((e * x, y, -1.2), (e * x2, y + 2.4, 1.5 - 0.1 * k), 0.13, 0.13, W, WOODY + 2, b=0.02)
    for k in range(1, 5):
        y = 1.8 + k * 1.5
        x = 4.7 + (0.95 - 4.7) * (y + 4) / 11.6
        if y > 4.4:
            s.strut((-x, y, -1.2), (x, y, -1.2), 0.26, 0.26, W, WOODX + 2, b=0.03, cut=0.8)
    x = 4.7 + (0.95 - 4.7) * 8.8 / 11.6
    s.strut((-x, 4.8, -1.2), (x, 4.8, -1.2), 0.30, 0.30, W, WOODX + 2, b=0.03, cut=0.8)
    for k in range(15):  # a ladder up the left leg
        t = 0.05 + k * 0.066
        p = foot[-1] * (1 - t) + top[-1] * t + [-0.45, 0, 0.0]
        s.rod(p + [0, 0, -0.34], p + [0, 0, 0.34], 0.035, '#6b5443', WOODZ, 6)
    for z in (-0.34, 0.34):
        s.rod(foot[-1] + [-0.45, 0, z], top[-1] + [-0.45, 0, z], 0.05, '#5a463a', WOODY + 1, 6)
    s.box(3.4, 0.22, 2.6, W, WOODX + 2, y=8.2, z=-0.4, b=0.04)
    for e in (-1, 1):
        s.box(0.16, 0.9, 2.6, W, WOODZ + 1, x=e * 1.66, y=8.7, z=-0.4, b=0.03)
    # the wheel and what it is wound on
    s.ring(1.05, 0.09, '#6b6660', METAL, 44, 8, y=8.0, z=0.1, x=1.05, rx=math.pi / 2)
    s.ring(0.95, 0.05, '#8a857c', METAL, 44, 6, y=8.0, z=0.1, x=1.05, rx=math.pi / 2)
    for k in range(8):
        a = k * TAU / 8
        s.rod((1.05, 8.0, 0.1), (1.05 + math.cos(a), 8.0 + math.sin(a), 0.1), 0.035, '#6b6660', METAL, 6)
    s.cyl(0.16, 0.5, '#8a857c', METAL, seg=14, x=1.05, y=8.0, z=-0.15, rx=math.pi / 2)
    s.tube([(1.3, 9.05, 0.1), (6.5, 4.9, -4.2), (11.9, -0.4, -8.6)], 0.028, '#3a322c', METAL, 6)
    # a lantern somebody forgot to put out
    s.rod((-1.95, 4.7, -1.0), (-1.95, 4.15, -1.0), 0.02, '#3a3a3c', METAL, 5)
    s.lathe([(0.0, 0), (0.19, 0), (0.19, 0.08), (0.15, 0.10)], 14, '#4a4038', METAL, x=-1.95, y=3.42, z=-1.0)
    s.lathe([(0.13, 0.10), (0.16, 0.30), (0.13, 0.50)], 14, '#ffc46a', LAMP + 4, x=-1.95, y=3.42, z=-1.0)
    s.lathe([(0.17, 0.50), (0.17, 0.56), (0.05, 0.70), (0.0, 0.74)], 14, '#4a4038', METAL, x=-1.95, y=3.42, z=-1.0)
    # rails to the hole, a cart, sleepers, a pile of props
    for z in (-7.3, -8.7):
        s.box(34, 0.12, 0.10, '#8a857c', METAL, x=12.5, y=G + 0.18, z=z, b=0.02, cut=3)
    for k in range(26):
        s.box(0.34, 0.12, 2.2, '#4a3a30', WOODZ, x=-3.6 + k * 1.3, y=G + 0.08, z=-8.0, b=0.03)
    with s.at(x=8.4, y=G + 0.2, z=-8.0):
        s.slab([(-1.5, 0.5), (1.5, 0.5), (1.85, 1.9), (-1.85, 1.9)], 1.7, '#5a6066', PAINT, b=0.06)
        s.box(3.9, 0.14, 1.9, '#474c52', PAINT, y=1.92, b=0.03)
        for a in (-0.9, 0.9):
            for e in (-1, 1):
                s.cyl(0.36, 0.14, '#34383c', METAL, seg=18, x=a, y=0.33, z=e * 0.72 - 0.07, rx=math.pi / 2)
        for i in range(22):
            s.ball(s.u(0.22, 0.40), s.u(0.18, 0.30), s.u(0.2, 0.34), mix('#1f1d1c', '#3a3634', s.u()), LEATHER, su=6, sv=4, x=s.u(-1.5, 1.5), y=1.95 + s.u(0, 0.35), z=s.u(-0.6, 0.6), ry=s.u(0, 3), rz=s.u(0, 3))
    for i in range(14):
        r, q = int((math.sqrt(8 * i + 1) - 1) / 2), 0
        q = i - r * (r + 1) // 2
        row = 4 - r
        if row < 0:
            continue
        s.cyl(0.30, 5.0, mix('#7a5c44', '#5f4636', s.u()), WOODX, seg=12, x=3.6, y=G + 0.32 + (4 - r) * 0.52, z=-15.4 - (q - r / 2) * 0.62, rz=-math.pi / 2)
    # the house of the winch
    with s.at(x=13.6, y=G, z=-10.5, ry=-0.25):
        for k in range(12):
            s.box(0.56, 5.0, 0.12, mix('#6a5242', '#7d6250', s.u()), WOODY + 1, x=-3.1 + k * 0.565, y=2.5, z=1.6, b=0.02, cut=1.2)
        for e in (-1, 1):
            s.box(0.12, 5.0, 3.3, '#5a4638', WOODY + 1, x=e * 3.4, y=2.5, b=0.02, cut=1.2)
            s.sheet(lambda u, v: (e * 3.8 * u, 7.0 - 2.1 * u, -2.1 + 4.2 * v), np.linspace(0, 1, 5)[::e], np.linspace(1, 0, 6), '#6a4438', WOODZ, thick=0.12)
        s.slab([(-3.4, 5.0), (3.4, 5.0), (0, 6.9)], 0.12, '#6a5242', WOODY + 1, z=1.6)
        s.box(1.5, 1.3, 0.10, '#3a2c24', WOODX + 2, x=1.6, y=2.9, z=1.68, b=0.02)
        s.flat(1.26, 1.06, '#ffc27a', LAMP + 2, x=1.6, y=2.9, z=1.74)
        s.box(0.06, 1.1, 0.03, '#3a2c24', WOODY, x=1.6, y=2.9, z=1.75, b=0.006)
        s.box(1.2, 0.06, 0.03, '#3a2c24', WOODX, x=1.6, y=2.9, z=1.75, b=0.006)
        s.box(1.7, 3.4, 0.10, '#4a382c', WOODY + 2, x=-1.4, y=1.7, z=1.68, b=0.02, cut=1)
        s.cyl(0.24, 1.6, '#4a4a4a', METAL, seg=12, x=2.2, y=6.4, z=-0.6)
    # white chairs for the parents
    def chair(x, z, a, on):
        with s.at(x=x, y=G - 0.02, z=z, ry=a):
            C = '#efe9dc'
            s.shelf(1.5, 0.10, 1.35, C, PAINT, y=1.35)
            s.shelf(1.45, 0.62, 0.08, C, PAINT, y=2.75, z=-0.72)
            for e in (-0.72, 0.72):
                s.rod((e, 3.1, -0.76), (e, 0, 0.55), 0.05, C, PAINT, 5, cap=False)
                s.rod((e, 1.4, 0.55), (e, 0, -0.65), 0.05, C, PAINT, 5, cap=False)
            if on == 1:
                s.box(0.62, 0.02, 0.84, '#f8f4e8', PAPER, y=1.42, ry=s.u(-0.4, 0.4), b=0.004)
                s.box(0.40, 0.004, 0.10, '#b8322a', PAPER, y=1.433, z=-0.2, b=0.001)
            elif on == 2:
                s.box(0.9, 0.06, 0.9, '#1b1d24', CLOTH, y=1.60, ry=s.u(0, 1), b=0.015)
                s.cyl(0.32, 0.2, '#1b1d24', CLOTH, seg=12, y=1.40)
    r = np.random.default_rng(5)
    for j in range(3):
        for i in range(5):
            chair(-9.4 - i * 2.15 - j * 0.3, -11.2 - j * 2.6, 0.32 + r.uniform(-0.14, 0.14), r.choice([0, 1, 2], p=[0.5, 0.36, 0.14]))
            if j < 2:
                chair(17.8 + i * 2.2, -13.8 - j * 2.6, -0.35 + r.uniform(-0.14, 0.14), r.choice([0, 1, 2], p=[0.5, 0.36, 0.14]))
    # the stage with its arch of balloons. The carpet goes from there to the shaft
    with s.at(x=-6.2, y=G, z=-20.5, ry=0.12):
        s.box(12, 1.1, 5.0, '#e6dcc8', WOODX + 2, y=0.55, b=0.05, cut=1.5)
        s.box(12.1, 0.16, 5.1, '#c9b99a', WOODX + 3, y=1.14, b=0.04, cut=1.5)
        for k in range(3):
            s.box(3.4, 0.38 * (k + 1), 0.7, '#d9cdb6', WOODX + 2, y=0.19 * (k + 1), z=4.4 - k * 0.65, b=0.03)
        with s.at(x=-2.6, y=1.2, z=0.8):
            s.box(1.7, 3.0, 1.1, '#7a4a34', WOODY + 4, y=1.5, b=0.05, cut=0.8)
            s.box(2.0, 0.16, 1.4, '#7a4a34', WOODX + 4, y=3.08, rx=0.25, b=0.04)
            s.ring(0.42, 0.06, '#d9a94a', METAL, 24, 6, y=1.8, z=0.58, rx=math.pi / 2)
            s.tube(spline([(0.4, 3.1, 0), (0.45, 3.7, 0.0), (0.2, 3.9, 0.25)], 5), 0.03, '#2a2a2c', METAL, 6)
        for i in range(34):
            a = math.pi * (i + 0.5) / 34
            for e in (0, 1):
                q = 5.3 + 0.55 * e
                s.ball(0.52, 0.56, 0.52, ('#d9a53a', '#f3ead6', '#a83a3a')[(i + e) % 3], GLAZE, su=9, sv=7, x=q * math.cos(a), y=1.1 + q * 1.22 * math.sin(a), z=-1.4 + 0.5 * e)
        for e in (-1, 1):
            s.rod((e * 7.3, 0, 0), (e * 7.3, 9.4, 0), 0.08, '#8a857c', METAL, 7)
            s.rod((e * 7.3, 9.2, 0), (e * 7.3 + e * 1.9, 9.2, 0), 0.05, '#8a857c', METAL, 6)
            s.sheet(lambda u, v: (e * 7.4 + e * u * 1.7, 9.1 - 5.0 * v - 0.5 * abs(u - 0.5) * v, 0.10 * math.sin(v * 5 + u * 2) * v), np.linspace(0, 1, 7)[::e], np.linspace(0, 1, 11)[::-1], lambda u, v: '#a83a3a' if 0.12 < u < 0.88 else '#d9a53a', CLOTH, both=True)
    path = spline([(-6.0, -15.6), (-5.0, -12.5), (-4.4, -9.4), (-3.1, -6.6), (-1.9, -4.5)], 5)
    side = np.gradient(path, axis=0)
    side = unit(np.column_stack([-side[:, 1], side[:, 0]]))
    s.sheet(lambda u, v: (path[int(u)][0] + side[int(u)][0] * v, G + 0.13 + 0.03 * math.sin(u * 1.7), path[int(u)][1] + side[int(u)][1] * v), np.arange(len(path)), np.linspace(-1.35, 1.35, 5), lambda u, v: '#a8302c' if abs(v) < 1.2 else '#d9a53a', CARPET, both=True)
    # flags on strings
    for a, b, sag in (((-1.9, 5.2, -1.2), (-17, 5.6, -7), 1.7), ((1.9, 5.2, -1.2), (18, 5.9, -8), 1.9), ((-2.7, 2.6, 1.6), (-19, 4.0, -1), 1.6)):
        a, b = np.array(a), np.array(b)
        p = [a + (b - a) * t - [0, 4 * sag * t * (1 - t), 0] for t in np.linspace(0, 1, 25)]
        s.tube(p, 0.018, '#e6dcc8', CLOTH, 4, cap=False)
        for k in range(24):
            m = (p[k] + p[k + 1]) / 2
            d = unit(p[k + 1] - p[k]) * 0.24
            t = [m - d, m + d, m - [0, 0.62, 0.05 * math.sin(k)]]
            c = ('#d9a53a', '#a83a3a', '#f3ead6', '#4f7f96')[k % 4]
            s.put(t, [(0, 0, 1)] * 3, [(0, 1, 2)] if d[0] < 0 else [(0, 2, 1)], c, PAPER)
            s.put(t, [(0, 0, -1)] * 3, [(0, 2, 1)] if d[0] < 0 else [(0, 1, 2)], c, PAPER)
        s.rod(b, (b[0], G, b[2]), 0.07, '#6b5443', WOODY, 6)
    # grass and stones
    for i in range(170):
        a, q = r.uniform(0, TAU), 5.4 + 22 * r.random() ** 1.3
        x, y, z = land(a, q)
        if z > 4 or (abs(z + 8) < 1.4 and x > -4):
            continue
        for k in range(5):
            s.leaf(r.uniform(0.4, 1.0), 0.09, mix('#8a8a44', '#b59a54', r.random()), bend=r.uniform(0.3, 1.0), sway=4, n=2, x=x + r.uniform(-0.2, 0.2), y=y - 0.03, z=z + r.uniform(-0.2, 0.2), ry=r.uniform(0, 6.3))
    for i in range(46):
        a, q = r.uniform(0, TAU), 5.1 + 14 * r.random() ** 1.6
        x, y, z = land(a, q)
        k = r.uniform(0.08, 0.34)
        s.ball(k * 1.4, k * 0.8, k, mix('#7a6a5a', '#5f5248', r.random()), STONE, su=7, sv=5, x=x, y=y, z=z, ry=r.uniform(0, 3))
    # inside the shaft: rings of timber, a ladder, pipes, a lamp every now and then
    above, s = s, Set(83)
    for k in range(11):
        y, n = G - 3.4 - k * 3.3, 8
        for i in range(n):
            a, b = i * TAU / n + 0.39, (i + 1) * TAU / n + 0.39
            q = 4.02
            A, B = (q * math.cos(a), y, q * math.sin(a)), (q * math.cos(b), y, q * math.sin(b))
            s.strut(A, B, 0.34, 0.30, mix(W, '#6a5040', s.u(0, 0.4)), WOODX + 1, b=0.04)
            if k < 10:
                s.strut((A[0], y - 3.3, A[2]), A, 0.24, 0.24, W, WOODY + 1, b=0.03)
        if k % 2 == 0:
            a = 2.4 + k * 0.2
            with s.at(x=3.72 * math.cos(a), y=y - 0.75, z=3.72 * math.sin(a)):
                s.lathe([(0.0, 0.0), (0.15, 0.02), (0.17, 0.2), (0.12, 0.40), (0, 0.42)], 12, '#ffbe6a', LAMP + 4)
                s.rod((0, 0.4, 0), (0, 0.72, 0), 0.025, '#3a3a3c', METAL, 5)
    for e in (-0.30, 0.30):
        s.rod((-3.55, G, -1.35 + e), (-3.55, G - 36, -1.35 + e), 0.045, '#6b5443', WOODY, 6)
    for k in range(60):
        s.rod((-3.55, G - 0.4 - k * 0.6, -1.65), (-3.55, G - 0.4 - k * 0.6, -1.05), 0.032, '#7a614e', WOODZ, 5, cap=False)
    for a, q in ((0.55, 0.13), (0.68, 0.08)):
        s.rod((3.72 * math.cos(a), G, -3.72 * math.sin(a)), (3.72 * math.cos(a), G - 36, -3.72 * math.sin(a)), q, '#5f6468', METAL, 8)
    light([above, s], far=2.0, rays=64)
    return {'pit': above, 'pit_well': s}


@scene
def hills():
    """behind the ceremony: four rows of mountains, and the place where all this was learned"""
    s = Set(82)
    n = [lattice(20 + i) for i in range(4)]
    for i, (z, base, high, col, f) in enumerate([(-96, -3, 21, '#8a6a66', 0.045), (-70, -4, 14.5, '#7d5c55', 0.06), (-50, -5, 9.0, '#6f5146', 0.085), (-33, -5, 4.6, '#66503a', 0.13)]):
        w = 60 + abs(z) * 0.55
        h = lambda x: base + high * (0.55 * n[i](x * f + 5) + 0.30 * n[i](x * f * 2.7, 3) + 0.15 * n[i](x * f * 7, 9)) * (0.72 + 0.28 * min(1, abs(x - 2) / 22))
        X = np.linspace(-w, w, 90)
        s.sheet(lambda u, v: (u, -8 + (h(u) + 8) * v, z - 6 * v + 3 * n[i](u * 0.5, v * 4)), X, np.linspace(0, 1, 6), lambda u, v: mix(col, dim(col, 0.72), n[i](u * 0.9, v * 5)), PLASTER)
        if i == 3:
            for x in np.arange(-44, 44, 1.15):
                q = 0.5 + 0.9 * n[2](x * 0.7, 2)
                x += 0.5 * n[1](x, 1)
                s.ball(q * 0.85, q, q * 0.7, mix('#5a5a34', '#7a6a3a', n[0](x, 4)), LEAF, su=7, sv=5, x=x, y=h(x) + q * 0.4, z=z - 5.4)
    # the university on its hill
    with s.at(x=-17.5, y=0.6, z=-46):
        C = '#b08a72'
        s.box(11, 3.4, 4, C, PLASTER, y=1.0, b=0.05, cut=1.5)
        s.lathe([(4.2, 0), (3.1, 0.9), (0.1, 1.8)], 4, '#7a4a3c', MATTE, y=2.7, ry=math.pi / 4)
        s.box(2.2, 9.2, 2.2, C, PLASTER, x=3.6, y=4.6, z=0.6, b=0.05, cut=1.5)
        s.box(2.6, 0.3, 2.6, '#d9b89a', PLASTER, x=3.6, y=9.2, z=0.6, b=0.05)
        s.lathe([(1.5, 0), (0.0, 3.0)], 4, '#7a4a3c', MATTE, x=3.6, y=9.3, z=0.6, ry=math.pi / 4)
        s.cyl(0.72, 0.06, '#f6e6c4', LAMP + 1, seg=20, x=3.6, y=7.8, z=1.72, rx=math.pi / 2)
        s.rod((3.6, 7.8, 1.82), (3.6, 8.3, 1.82), 0.05, '#4a3a32', MATTE, 4)
        s.rod((3.6, 7.8, 1.82), (3.95, 7.65, 1.82), 0.05, '#4a3a32', MATTE, 4)
        for i in range(8):
            s.flat(0.62, 1.2, '#ffd9a0', LAMP + 1, x=-4.8 + i * 1.02, y=1.0, z=2.03)
    light([s], far=3.0, rays=32)
    return {'hills': s}


@scene
def shaft():
    """five pieces of the wall, one above the other, for ever. In each somebody has left his tools"""
    out = {}
    W = '#5f4838'
    for k in range(5):
        s = Set(90 + k)
        # what the lift runs along, a ladder, a pipe: they go through all five
        for e in (-1, 1):
            s.box(0.16, 12.0, 0.20, W, WOODY + 2, x=e * 2.35, y=6, z=1.62, b=0.02, cut=1.5)
            for y in (1.5, 4.5, 7.5, 10.5):
                s.box(0.30, 0.16, 1.2, '#4a4a4c', METAL, x=e * 2.35, y=y, z=1.1, b=0.02)
        for x in (-3.42, -2.82):
            s.box(0.10, 12.0, 0.12, W, WOODY + 1, x=x, y=6, z=1.75, b=0.02, cut=1.5)
        for i in range(20):
            s.rod((-3.42, 0.3 + i * 0.6, 1.75), (-2.82, 0.3 + i * 0.6, 1.75), 0.036, '#7a614e', WOODX, 6, cap=False)
        s.rod((2.95, 0, 1.7), (2.95, 12, 1.7), 0.12, '#6a6f72', METAL, 10, cap=False)
        for y in (0.9, 6.9):
            s.cyl(0.21, 0.22, '#7a7f82', METAL, seg=14, x=2.95, y=y, z=1.7)
        # one frame of timber in every piece, never in the same place
        y = (2.2, 7.6, 4.4, 9.4, 1.4)[k]
        s.box(24, 0.52, 0.50, mix(W, '#7a5f4c', 0.3), WOODX + 1, y=y, z=0.9, b=0.05, cut=1.0)
        for e in (-1, 1):
            s.strut((e * 9.6, y - 3.0, 1.2), (e * 7.4, y - 0.1, 1.2), 0.32, 0.30, W, WOODY + 1, b=0.04)
            s.box(0.5, 0.5, 0.2, '#4a4a4c', METAL, x=e * 7.4, y=y, z=1.2, b=0.03)

        def shelf(x, y, w=3.0):
            s.box(w, 0.22, 1.5, '#6a5040', WOODX + 1, x=x, y=y - 0.11, z=1.9, b=0.04, cut=0.6)
            for e in (-1, 1):
                s.strut((x + e * w * 0.36, y - 0.9, 1.0), (x + e * w * 0.36, y - 0.18, 2.2), 0.16, 0.16, W, WOODY + 1, b=0.02)

        a, b = (7.55, 5.2), (-7.55, 8.0)
        A = lambda **q: s.at(x=a[0], y=a[1], z=2.0, **q)
        B = lambda **q: s.at(x=b[0], y=b[1], z=2.0, **q)
        shelf(*a), shelf(*b)
        if k == 0:  # the copyist, the night watch
            with B():
                for i in range(4):
                    book(s, 1.1 - 0.08 * i, 0.8, 0.16, s.pick(['#6a5a7a', '#4f6f7f', '#8a6a4a']), page='#e6d6b0', y=0.16 * i, x=-0.6, ry=s.u(-0.2, 0.2))
                s.lathe([(0, 0), (0.24, 0), (0.28, 0.1), (0.22, 0.55), (0.25, 0.6), (0.2, 0.58), (0.0, 0.5)], 18, '#7f9fa8', GLAZE, x=0.7)
                for i in range(5):
                    t = i * 1.3
                    s.rod((0.7, 0.3, 0), (0.7 + 0.28 * math.cos(t), 1.5 + 0.1 * i, 0.28 * math.sin(t)), 0.028, '#c9a05a', WOODY + 3, 6)
                    s.lathe([(0.035, 0), (0.05, 0.1), (0.0, 0.32)], 7, '#3a2c24', CLOTH, x=0.7 + 0.28 * math.cos(t), y=1.5 + 0.1 * i, z=0.28 * math.sin(t))
            with A():
                s.lathe([(0, 0), (0.5, 0), (0.62, 0.35), (0.62, 1.0), (0.5, 1.35), (0, 1.35)], 8, '#e0a04a', PAPER, x=-0.5)
                for t in range(8):
                    q = t * TAU / 8
                    s.rod((-0.5 + 0.63 * math.cos(q), 0.32, 0.63 * math.sin(q)), (-0.5 + 0.63 * math.cos(q), 1.02, 0.63 * math.sin(q)), 0.025, '#7a3a2a', WOODY, 5)
                s.tube(spline([(-0.9, 1.4, 0), (-0.5, 2.0, 0), (-0.1, 1.4, 0)], 5), 0.03, '#7a3a2a', WOODY, 6)
                s.cyl(0.56, 0.12, '#c9963c', METAL, seg=26, x=0.8, y=0.62, z=0.1, rx=math.pi / 2 - 0.15)
        elif k == 1:  # letters by horse, water by hand
            with B():
                s.rbox(1.7, 1.2, 0.6, '#7a4f34', LEATHER, r=0.16, y=0.62)
                s.rbox(1.76, 0.75, 0.66, '#8a5a3c', LEATHER, r=0.16, y=0.95)
                for e in (-0.45, 0.45):
                    s.box(0.14, 0.9, 0.7, '#5a3826', LEATHER, x=e, y=0.75, b=0.02)
                    s.box(0.2, 0.2, 0.06, '#d9b45a', METAL, x=e, y=0.5, z=0.36, b=0.03)
                for i in range(3):
                    s.box(0.7, 0.5, 0.02, '#f0e4c4', PAPER, x=-0.2 + i * 0.2, y=1.4, z=-0.1 + i * 0.08, rz=s.u(-0.2, 0.2), b=0.003)
            with A():
                for e in (-0.8, 0.8):
                    s.lathe([(0, 0), (0.42, 0), (0.54, 0.85), (0.50, 0.85), (0.40, 0.1), (0, 0.1)], 18, '#8a6a4a', WOODY + 1, x=e)
                    for q in (0.2, 0.65):
                        s.lathe([(0.445 + q * 0.12, q), (0.46 + q * 0.12, q + 0.08)], 18, '#5f6468', METAL, x=e)
                    s.rod((e, 0.85, 0.5), (e, 2.1, 0), 0.02, '#c9b48a', CLOTH, 4)
                    s.rod((e, 0.85, -0.5), (e, 2.1, 0), 0.02, '#c9b48a', CLOTH, 4)
                s.tube(spline([(-1.3, 2.0, 0), (0, 2.25, 0), (1.3, 2.0, 0)], 6), 0.07, '#9a7a4a', WOODX + 3, 8)
        elif k == 2:  # spinning, weaving
            with B():
                s.ring(0.95, 0.06, '#8a6a4a', WOODX + 2, 30, 7, x=0.25, y=1.25, rx=math.pi / 2)
                for i in range(8):
                    t = i * TAU / 8
                    s.rod((0.25, 1.25, 0), (0.25 + 0.95 * math.cos(t), 1.25 + 0.95 * math.sin(t), 0), 0.03, '#8a6a4a', WOODY + 2, 6)
                s.box(2.5, 0.14, 0.6, '#7a5a3e', WOODX + 2, y=0.2, b=0.03)
                s.strut((0.25, 0.2, 0.2), (0.25, 1.3, 0.2), 0.12, 0.12, '#7a5a3e', WOODY + 2, b=0.02)
                s.ball(0.24, 0.32, 0.24, '#efe6d2', CARPET, su=12, sv=9, x=-1.0, y=0.62)
                s.rod((-0.85, 0.62, 0), (0.25, 2.2, 0), 0.008, '#efe6d2', CLOTH, 4)
            with A():
                for e in (-1.2, 1.2):
                    s.box(0.14, 2.3, 0.14, '#7a5a3e', WOODY + 2, x=e, y=1.15, b=0.02)
                for y0 in (0.35, 2.2):
                    s.box(2.7, 0.16, 0.18, '#7a5a3e', WOODX + 2, y=y0, b=0.02)
                for i in range(24):
                    s.rod((-1.05 + i * 0.091, 0.35, 0.02), (-1.05 + i * 0.091, 2.2, 0.02), 0.010, '#e6dcc4', CLOTH, 3, cap=False)
                for i in range(7):
                    s.box(2.12, 0.10, 0.04, ('#b8493f', '#d9a53a', '#4f7f96')[i % 3], CLOTH, y=0.52 + i * 0.105, z=0.03, b=0.01)
        elif k == 3:  # light, ice
            with A():
                s.lathe([(0.3, 0), (0.3, 0.12), (0.12, 0.25), (0.08, 2.4), (0.14, 2.45)], 12, '#3a4a48', PAINT)
                s.lathe([(0.16, 2.45), (0.34, 3.2)], 6, '#ffd28a', LAMP + 2)
                s.lathe([(0.40, 3.2), (0.40, 3.28), (0.08, 3.65), (0.0, 3.8)], 6, '#3a4a48', PAINT)
                s.rod((-0.9, 0, 0.3), (-1.15, 3.0, -0.1), 0.03, '#8a6a4a', WOODY, 6)
            with B():
                s.rbox(1.5, 1.0, 1.0, '#9fc4d4', GLASS, r=0.10, x=-0.3, y=0.52)
                s.rbox(1.0, 0.7, 0.8, '#b4d4e0', GLASS, r=0.08, x=0.1, y=1.36, ry=0.4)
                for e in (-1, 1):
                    s.tube(spline([(1.15, 1.9, 0), (1.15 + e * 0.1, 1.2, 0), (1.15 + e * 0.42, 0.6, 0), (1.15 + e * 0.12, 0.1, 0)], 5), 0.04, '#5f6468', METAL, 7)
        else:  # connecting people, showing them pictures
            with B():
                s.box(2.2, 2.2, 0.7, '#7a4f34', WOODY + 4, y=1.1, b=0.05, cut=0.6)
                s.box(1.9, 1.2, 0.06, '#2a2622', LEATHER, y=1.45, z=0.36, b=0.02)
                for i in range(7):
                    for j in range(3):
                        s.cyl(0.05, 0.03, '#d9b45a', METAL, seg=9, x=-0.75 + i * 0.25, y=1.1 + j * 0.34, z=0.39, rx=math.pi / 2, b=0.005)
                for i, (p, q) in enumerate(((0, 4), (2, 5), (3, 1), (6, 2))):
                    s.tube(spline([(-0.75 + p * 0.25, 1.1 + 0.34 * (i % 3), 0.42), (-0.7 + (p + q) * 0.125, 0.75, 0.75), (-0.75 + q * 0.25, 1.44, 0.42)], 6), 0.02, ('#b8493f', '#d9a53a', '#4f7f96', '#e6dcc4')[i], CLOTH, 5)
            with A():
                s.box(1.1, 1.0, 0.7, '#4a5054', PAINT, y=0.7, b=0.05)
                s.cyl(0.2, 0.5, '#2a2c2e', METAL, seg=16, x=-0.55, y=0.75, rz=math.pi / 2)
                for x0, y0 in ((-0.35, 1.75), (0.75, 1.75)):
                    s.ring(0.55, 0.05, '#8a8f92', METAL, 28, 6, x=x0, y=y0, rx=math.pi / 2)
                    for i in range(5):
                        t = i * TAU / 5
                        s.rod((x0, y0, 0), (x0 + 0.55 * math.cos(t), y0 + 0.55 * math.sin(t), 0), 0.05, '#8a8f92', METAL, 5)
                s.box(1.6, 0.14, 1.0, '#3a3e42', PAINT, y=0.1, b=0.03)
        light([s], far=1.4, rays=48)
        out[f'shaft{k}'] = s
    return out

# ------------------------------------------------------------------ 8: the mine
def hash2(x, y):
    """the same numbers as in the game, so that things stand on its ground"""
    w = lambda v: ((v + 2**31) % 2**32) - 2**31
    h = w(w(x * 374761393) + w(y * 668265263))
    h = w((h ^ ((h % 2**32) >> 13)) * 1274126177)
    return ((h ^ ((h % 2**32) >> 16)) % 2**32) / 4294967296


def noise2(x, y):
    i, j = math.floor(x), math.floor(y)
    u, v = x - i, y - j
    a, b = u * u * (3 - 2 * u), v * v * (3 - 2 * v)
    p, q = hash2(i, j), hash2(i, j + 1)
    p += (hash2(i + 1, j) - p) * a
    q += (hash2(i + 1, j + 1) - q) * a
    return p + (q - p) * b


class Cave:
    """js/cave.js: tunnels [ax, ay, bx, by, ra, rb] and halls [x, y, rx, ry]. Below zero is air"""

    def __init__(self, T, E):
        self.T, self.E = T, E

    def d(self, x, y):
        def smin(a, b, k):
            h = min(1, max(0, 0.5 + 0.5 * (b - a) / k))
            return b + (a - b) * h - k * h * (1 - h)

        d = 1e9
        for t in self.T:
            bx, by = t[2] - t[0], t[3] - t[1]
            k = min(1, max(0, ((x - t[0]) * bx + (y - t[1]) * by) / (bx * bx + by * by)))
            d = smin(d, math.hypot(x - t[0] - bx * k, y - t[1] - by * k) - (t[4] + (t[5] - t[4]) * k), 2.2)
        for e in self.E:
            ux, uy = (x - e[0]) / e[2], (y - e[1]) / e[3]
            l, g = math.hypot(ux, uy), math.hypot(ux / e[2], uy / e[3]) or 1e-6
            d = smin(d, -min(e[2], e[3]) * (1 - l) if l < 0.05 else l * (l - 1) / g, 2.6)
        return d + (noise2(x * 0.33 + 5, y * 0.33) - 0.5) * 1.9 + (noise2(x * 1.1, y * 1.1 + 40) - 0.5) * 0.7

    def way(self, x, y, s):
        for _ in range(400):
            if self.d(x, y) > -0.02:
                return y
            y += 0.05 * s
        return y

    def floor(self, x, y):
        return self.way(x, y, -1)

    def roof(self, x, y):
        return self.way(x, y, 1)


MINE = Cave(
    [(-4, 0.2, 34, 0.2, 4.3, 4.1), (23.5, -2, 27, -14, 2.7, 2.9), (27, -14, 36, -20, 2.9, 3.3), (36, -20, 46, -19, 3.4, 3.5), (46, -19, 56, -24, 3.2, 3.6), (56, -24, 79, -28, 4, 3.6),
     (79, -28, 88, -36, 3.3, 3.2), (88, -36, 98, -40, 3.2, 3.7), (98, -40, 109, -37, 3.6, 3.4), (109, -37, 118, -33, 3.4, 4.4), (138, -33, 156, -31, 4.0, 4.6), (156, -31, 190, -30, 6, 17)],
    [(67.5, -27, 12.5, 7.4), (127, -33.5, 16, 9.4)],
)  # fmt: skip


def old_cage(s, x, y, z, k, open_door=True, **pos):
    """a cage from the time when they were carried down here"""
    R = '#8a5a34'
    with s.at(x=x, y=y, z=z, k=k, **pos):
        s.lathe([(0, 0), (0.86, 0), (0.9, 0.05), (0.86, 0.10), (0, 0.10)], 20, R, METAL)
        for i in range(12):
            a = i * TAU / 12
            if open_door and i in (2, 3):
                continue
            q = [(0.8 * math.cos(a), 0.1, 0.8 * math.sin(a)), (0.8 * math.cos(a), 1.2, 0.8 * math.sin(a)), (0.62 * math.cos(a), 1.62, 0.62 * math.sin(a)), (0.2 * math.cos(a), 1.92, 0.2 * math.sin(a)), (0, 1.98, 0)]
            s.tube(q, 0.022, R, METAL, 4, cap=False)
        for y1 in (0.5, 1.2):
            s.ring(0.8, 0.026, R, METAL, 24, 4, y=y1)
        s.ring(0.10, 0.02, R, METAL, 12, 4, y=2.08, rx=math.pi / 2)
        if open_door:
            with s.at(x=0.8 * math.cos(0.9), y=0.3, z=0.8 * math.sin(0.9), ry=-2.6):
                for i in range(4):
                    s.rod((i * 0.13, 0, 0), (i * 0.13, 0.75, 0), 0.018, R, METAL, 4)
                for y1 in (0, 0.75):
                    s.rod((0, y1, 0), (0.39, y1, 0), 0.02, R, METAL, 4)


def stone_teeth(s, cave, x, y, n, r, col='#8a7868', up=True):
    """what drips from the roof, and what grows below it"""
    for _ in range(n):
        q, z = x + r.uniform(-1.8, 1.8), r.uniform(-3.0, -1.2)
        top = cave.roof(q, y)
        l = r.uniform(0.6, 2.2)
        w = l * r.uniform(0.13, 0.2)
        s.lathe([(0.015, top - l), (w * 0.35, top - l * 0.6), (w * 0.6, top - l * 0.25), (w * 1.3, top + 0.4)], 7, col, STONE, x=q, z=z)
        if up and r.random() < 0.6:
            f, k = cave.floor(q, y), l * r.uniform(0.35, 0.6)
            s.lathe([(w * 1.5, f - 0.5), (w * 0.9, f + k * 0.3), (w * 0.5, f + k * 0.7), (0.02, f + k)], 7, col, STONE, x=q, z=z)


@scene
def works():
    """the lit part, where nobody works any more"""
    s, C = Set(101), MINE
    fy = C.floor(12, 0) + 0.18
    ST, DK = '#8fa3aa', '#48555c'
    for z in (-1.35, 0.35):
        s.rail([(z - 0.09, fy + 0.16), (z + 0.05, fy + 0.16), (z + 0.05, fy + 0.16), (z + 0.05, fy + 0.10), (z + 0.02, fy + 0.09), (z + 0.02, fy + 0.03), (z + 0.09, fy + 0.01), (z + 0.09, fy - 0.03)], 2.4, 35.6, ST, METAL, cut=3)
    for k in range(25):
        x = 3 + k * 1.3
        s.box(0.34, 0.12, 2.7, '#4a4644', STONE, x=x, y=fy - 0.02, z=-0.5, b=0.03)
        for z in (-1.35, 0.35):
            s.box(0.22, 0.07, 0.30, '#6a7a82', METAL, x=x, y=fy + 0.05, z=z, b=0.015)
    r = np.random.default_rng(101)
    for _ in range(170):
        x, z = r.uniform(2.5, 35), r.uniform(-1.9, 0.9)
        k = r.uniform(0.05, 0.13)
        s.ball(k * 1.3, k * 0.8, k, mix('#4a4d4f', '#2f3234', r.random()), STONE, su=6, sv=4, x=x, y=fy - 0.02, z=z, ry=r.uniform(0, 3))
    # what the rails lie on, with the hole in it, and the end of the line
    for a, b in ((2.0, 20.7), (26.6, 33.1)):
        nz = lattice(7)
        US, VS = np.linspace(a, b, int((b - a) * 2.2)), np.linspace(-2.9, 1.15, 9)
        h = lambda u, v: fy - 0.05 - 0.55 * max(0, (v - 0.75) / 0.4) ** 2 + (nz(u * 1.9, v * 1.9) - 0.5) * 0.14 + 0.35 * max(0, (-1.9 - v)) ** 1.5
        s.sheet(lambda u, v: (u, h(u, v), v), US, VS[::-1], lambda u, v: mix('#3a3d40', '#54595c', nz(u * 3, v * 3)), STONE)
        s.sheet(lambda u, v: (u, h(u, 1.15) - v, 1.15 + 0.25 * v), US, np.linspace(0, 0.9, 4)[::-1], lambda u, v: mix('#2c2f31', '#404446', nz(u * 3, v * 5)), STONE)
        for x, e in ((a, -1), (b, 1)):
            s.sheet(lambda u, v: (x + e * 0.2 * v, h(x, u) - v, u), VS[::e][::-1], np.linspace(0, 0.9, 4)[::-1], '#33373a', STONE)
    with s.at(x=2.7, y=fy, z=-0.5):
        for e in (-0.85, 0.85):
            s.strut((0.0, 0, e), (0.0, 1.15, e), 0.22, 0.22, DK, PAINT, b=0.03)
            s.strut((0.75, 0.05, e), (0.0, 1.0, e), 0.16, 0.16, DK, PAINT, b=0.02)
        s.box(0.24, 0.42, 2.5, '#a8483e', PAINT, x=0.06, y=0.98, b=0.05)
        s.box(0.26, 0.42, 0.5, '#d9dfe0', PAINT, x=0.06, y=0.98, b=0.05)
        s.ball(0.10, col='#ff6a50', mat=LAMP + 4, su=10, sv=7, x=0.06, y=1.34)
    # steel rings hold the roof
    for k in range(6):
        x = 3.6 + k * 5.7
        yf, yr = C.floor(x, 0) - 0.3, C.roof(x, 0) + 0.15
        q = spline([(x, yf, -2.3), (x, yf + 2.2, -2.75), (x, yr - 1.7, -2.6), (x, yr - 0.35, -1.6), (x, yr - 0.1, 0.1)], 5)
        s.tube(q, 0.17, DK, PAINT, 6, flat=0.75)
        s.tube(q + [0, 0, 0.20], 0.06, ST, METAL, 5)
        for i in (4, 12):
            s.box(0.5, 0.5, 0.36, '#5f6f77', PAINT, x=x, y=q[i][1], z=q[i][2], b=0.04)
            for e in (-0.13, 0.13):
                s.ball(0.05, col=ST, mat=METAL, su=7, sv=5, x=x + e, y=q[i][1] + e, z=q[i][2] + 0.2)
    # cables, pipes, lamps
    for j, (y, z, q, c) in enumerate(((2.95, -2.35, 0.11, '#5f6f77'), (2.68, -2.40, 0.07, '#7a5a3a'), (2.52, -2.36, 0.045, '#2f3a40'))):
        s.tube([(x, y + 0.05 * math.sin(x * 1.1 + j) * (j > 0), z) for x in np.linspace(2.4, 33, 36)], q, c, PAINT if j == 0 else LEATHER, 7)
    for k in range(11):
        s.box(0.10, 0.75, 0.5, DK, PAINT, x=3.2 + k * 2.85, y=2.72, z=-2.45, b=0.02)
    for k in range(5):
        x = 6 + k * 6.5
        s.box(2.0, 0.16, 0.62, DK, PAINT, x=x, y=3.67, z=-1.42, b=0.04)
        s.box(1.72, 0.10, 0.40, '#aefce9', LAMP + 6, x=x, y=3.55, z=-1.4, b=0.02)
        for e in (-0.8, 0.8):
            s.rod((x + e, 3.7, -1.42), (x + e, 5.2, -1.6), 0.028, '#5f6f77', METAL, 5)
        for e in (-1, 1):
            s.box(0.06, 0.24, 0.66, '#5f6f77', PAINT, x=x + e * 0.98, y=3.6, z=-1.42, b=0.015)
    # boards for the signs
    for x, y, w in ((8, 3.0, 5.6), (21.0, -2.35, 4.4), (29.9, 2.2, 5.6)):
        zb = -0.95 if y > 0 else -1.6
        s.box(w, 0.95, 0.12, '#142024', LEATHER, x=x, y=y, z=zb, b=0.04)
        s.box(w + 0.12, 1.07, 0.06, '#5f6f77', PAINT, x=x, y=y, z=zb - 0.06, b=0.02)
        if y > 0:
            for e in (-1, 1):
                s.rod((x + e * 2.2, y + 0.4, zb - 0.03), (x + e * 2.2, 5.2, zb - 0.03), 0.03, '#5f6f77', METAL, 5)
    # eyes that look along the tunnel
    for x in (12.6, 25.2):
        s.rod((x, 4.6, -1.9), (x, 3.5, -1.9), 0.05, DK, PAINT, 6)
        s.rbox(0.62, 0.34, 0.36, '#dfe8ea', LEATHER, r=0.12, x=x + 0.1, y=3.36, z=-1.85, rz=-0.35)
        s.cyl(0.12, 0.08, '#14181a', GLASS, seg=14, x=x + 0.36, y=3.27, z=-1.85, rz=-math.pi / 2 - 0.35)
        s.ball(0.035, col='#ff5040', mat=LAMP + 5, su=6, sv=4, x=x + 0.1, y=3.44, z=-1.66)
    # a cabinet that decides
    with s.at(x=16.2, y=C.floor(16.2, 0), z=-2.25):
        s.box(1.9, 3.2, 0.9, '#5f6f77', PAINT, y=1.6, b=0.06, cut=0.8)
        s.box(1.6, 1.1, 0.06, '#0f1719', LEATHER, y=2.35, z=0.46, b=0.02)
        for i in range(6):
            s.box(1.3 * (0.35 + 0.65 * r.random()), 0.05, 0.02, '#7ff0d8', LAMP + 2, x=-0.2, y=2.72 - i * 0.15, z=0.5, b=0.004)
        for i in range(5):
            s.ball(0.055, col=('#7ff0d8', '#7ff0d8', '#ffc05a', '#7ff0d8', '#ff5a4a')[i], mat=LAMP + 4, su=8, sv=5, x=-0.6 + i * 0.3, y=1.55, z=0.46)
        for i in range(7):
            s.box(1.3, 0.05, 0.05, '#48555c', PAINT, y=0.35 + i * 0.13, z=0.45, b=0.012)
    # the door behind which one has to be already
    with s.at(x=33.6, y=0.3, z=-0.8):
        s.box(1.2, 8.8, 5.0, DK, PAINT, b=0.12, cut=1.2)
        for k in range(5):
            s.box(0.14, 0.34, 4.9, '#5f6f77', PAINT, x=-0.64, y=-2.9 + k * 1.45, b=0.04, cut=1.2)
        for z in (-1.9, 1.9):
            s.box(0.18, 7.8, 0.40, '#5f6f77', PAINT, x=-0.66, z=z, b=0.05, cut=1.2)
        s.ring(1.05, 0.10, ST, METAL, 40, 8, x=-0.85, y=0.35, rz=math.pi / 2)
        for k in range(5):
            a = k * TAU / 5
            s.rod((-0.85, 0.35, 0), (-0.85, 0.35 + 1.05 * math.sin(a), 1.05 * math.cos(a)), 0.055, ST, METAL, 7)
        s.cyl(0.24, 0.3, ST, METAL, seg=18, x=-0.72, y=0.35, rz=math.pi / 2)
        for k in range(11):  # black and yellow round the foot
            s.box(0.05, 0.62, 0.23, '#d9a53a' if k % 2 else '#23282b', PAINT, x=-0.62, y=-3.72, z=-2.3 + k * 0.46, rx=0.5, b=0.005)
        for y in (-2.0, 2.9):
            for e in (-1, 1):
                s.cyl(0.26, 0.7, '#7a8a92', METAL, seg=16, x=-0.8, y=y, z=e * 2.3 - 0.35, rx=math.pi / 2)
        s.box(0.08, 0.42, 0.9, '#0f1719', LEATHER, x=-0.68, y=2.05, z=0.9, b=0.02)
        s.box(0.04, 0.16, 0.6, '#ff5a4a', LAMP + 3, x=-0.73, y=2.05, z=0.9, b=0.01)
    light([s], far=1.6, rays=64)
    c = Set(102)  # one of the carts
    c.slab([(-0.78, -0.34), (0.78, -0.34), (0.98, 0.50), (-0.98, 0.50)], 1.34, '#59666d', PAINT, b=0.05)
    c.box(2.06, 0.09, 1.44, '#7a8a92', PAINT, y=0.51, b=0.025)
    for e in (-1, 1):
        for a in (-0.55, 0.55):
            c.cyl(0.24, 0.10, '#2a3136', METAL, seg=18, x=a, y=-0.38, z=e * 0.75 - 0.05, rx=math.pi / 2)
            c.cyl(0.07, 0.14, ST, METAL, seg=10, x=a, y=-0.38, z=e * 0.75 - 0.07, rx=math.pi / 2)
        c.box(1.2, 0.10, 0.03, '#d9a53a', PAINT, y=0.12, z=e * 0.70, b=0.008)
    c.box(1.7, 0.12, 0.9, '#2f3a40', PAINT, y=-0.42, b=0.03)
    for i in range(20):
        c.ball(c.u(0.14, 0.26), c.u(0.12, 0.2), c.u(0.13, 0.24), '#caa04a' if i % 4 == 0 else mix('#23211f', '#3a3634', c.u()), METAL if i % 4 == 0 else LEATHER, su=6, sv=4, x=c.u(-0.75, 0.75), y=0.52 + c.u(0, 0.16), z=c.u(-0.5, 0.5), ry=c.u(0, 3), rz=c.u(0, 3))
    light([c], far=0.7, rays=48)
    return {'works': s, 'cart': c}


@scene
def mine():
    """the dark part. All of it can only be seen for as long as somebody sings"""
    s, C, r = Set(103), MINE, np.random.default_rng(103)
    W, I = '#8a6a50', '#8a7a68'
    # old props hold the roof
    def prop(x, y, tilt=0.0, z=-2.3, lamp=False):
        f, t = C.floor(x, y) - 0.3, C.roof(x, y) + 0.2
        a, b = (x - tilt, f, z), (x + tilt, t - 0.25, z)
        s.strut(a, b, 0.42, 0.42, mix(W, '#6a5040', r.random() * 0.5), WOODY + 1, b=0.06, cut=1.2)
        s.box(0.46, 0.44, 3.4, W, WOODZ + 1, x=x + tilt, y=t - 0.2, z=z + 1.3, b=0.06, cut=1.2)
        s.strut((x + tilt * 0.5, t - 1.6, z), (x + tilt + 0.05, t - 0.45, z + 1.1), 0.2, 0.2, W, WOODY + 1, b=0.03)
        for y1 in (f + 0.9, t - 1.0):
            s.box(0.50, 0.12, 0.50, '#5f5f60', METAL, x=x, y=y1, z=z, b=0.02)
        if lamp:  # it went out long ago
            with s.at(x=x + tilt, y=t - 1.35, z=z + 0.9):
                s.rod((0, 0.62, 0), (0, 1.0, 0), 0.02, I, METAL, 5)
                s.lathe([(0, 0), (0.18, 0), (0.18, 0.07), (0.13, 0.09), (0.15, 0.28), (0.13, 0.44), (0.17, 0.46), (0.05, 0.62), (0, 0.64)], 12, I, METAL)
    for x, y, t, l in ((39.5, -20, 0.05, 1), (43.2, -19.4, -0.08, 0), (51.6, -21.6, 0.10, 1), (55.6, -23.6, -0.04, 0), (57.4, -24.2, 0.05, 0), (81.6, -30.2, 0.22, 0), (92.6, -37.8, 0.05, 1), (95.8, -39.2, -0.18, 0), (103.8, -38.6, 0.04, 0), (107.6, -37.4, -0.06, 1), (112.2, -35.6, 0.10, 0), (144.6, -32.4, 0.06, 1), (149.8, -31.8, -0.05, 0)):  # fmt: skip
        prop(x, y, t, lamp=bool(l))
    # one that gave way
    f = C.floor(48.9, -20.4)
    s.strut((47.6, f + 0.1, -2.4), (50.4, f + 1.9, -2.0), 0.42, 0.42, W, WOODX + 1, b=0.06)
    # the drop: a ladder, a rope
    x0, y0, x1, y1 = 24.0, -3.2, 26.6, -15.2
    d = unit(np.array([x1 - x0, y1 - y0, 0.0]))
    n = np.array([-d[1], d[0], 0])
    for e in (-0.32, 0.32):
        s.rod(np.array([x0, y0, -2.5]) + n * e, np.array([x1, y1, -2.5]) + n * e, 0.06, W, WOODY + 1, 6)
    for k in range(24):
        if k in (9, 10, 17):
            continue
        q = np.array([x0, y0, -2.5]) + d * (0.4 + k * 0.5)
        s.rod(q - n * 0.32, q + n * 0.32, 0.045, W, WOODX + 1, 5)
    s.tube(spline([(25.6, 1.2, -1.9), (25.9, -4, -1.7), (26.6, -9, -1.8), (27.0, -13.2, -1.6), (26.8, -14.6, -1.5)], 6), 0.05, '#b39a6a', CLOTH, 6)
    s.lathe([(0, 0), (0.30, 0), (0.42, 0.62), (0.44, 0.64), (0.40, 0.62), (0.29, 0.05), (0, 0.05)], 16, I, METAL, x=26.8, y=-15.6, z=-1.5, rz=0.12)
    # rails that lead nowhere now
    for a, b, y in ((37.5, 45.5, -20), (91.0, 97.0, -38.5), (143.5, 153.0, -32)):
        X = np.linspace(a, b, int((b - a) * 1.5))
        F = np.array([C.floor(x, y) for x in X])
        F = np.convolve(np.pad(F, 3, mode='edge'), np.ones(7) / 7, 'valid') + 0.12
        for z in (-1.75, -0.65):
            s.tube(np.column_stack([X, F + 0.10, 0 * X + z]), 0.055, '#8a6a50', METAL, 5)
        for x, y1 in zip(X[::2], F[::2]):
            s.box(0.26, 0.12, 1.7, W, WOODZ, x=x, y=y1, z=-1.2, b=0.03, rz=r.uniform(-0.1, 0.1))
    # tools, boots, hats of those who went home
    def helmet(x, y, z, a):
        with s.at(x=x, y=y, z=z, ry=a, rz=r.uniform(-0.2, 0.2)):
            s.ball(0.34, 0.26, 0.30, '#b98a3a', LEATHER, su=14, sv=8)
            s.lathe([(0.40, 0.0), (0.33, 0.04)], 16, '#b98a3a', LEATHER)
            s.cyl(0.09, 0.08, I, METAL, seg=12, x=0.30, y=0.10, rz=-math.pi / 2 + 0.3)
    def pick(x, y, z, a):
        with s.at(x=x, y=y, z=z, rz=a):
            s.rod((0, 0, 0), (0, 1.9, 0), 0.05, W, WOODY + 2, 7)
            s.tube(spline([(-0.75, 1.62, 0), (-0.35, 1.84, 0), (0, 1.9, 0), (0.35, 1.84, 0), (0.75, 1.62, 0)], 4), lambda q: 0.025 + 0.055 * math.sin(math.pi * q), I, METAL, 6)
    def shovel(x, y, z, a):
        with s.at(x=x, y=y, z=z, rz=a):
            s.rod((0, 0.5, 0), (0, 2.1, 0), 0.045, W, WOODY + 2, 7)
            s.slab([(-0.24, 0.55), (-0.26, 0.15), (0, -0.12), (0.26, 0.15), (0.24, 0.55)], 0.04, I, METAL)
            s.rod((-0.16, 2.1, 0), (0.16, 2.1, 0), 0.04, W, WOODX + 2, 6)
    def boots(x, y, z):
        for e in (-0.17, 0.17):
            with s.at(x=x + e, y=y, z=z + r.uniform(-0.1, 0.1), ry=r.uniform(-0.5, 0.2)):
                s.rbox(0.24, 0.55, 0.26, '#6a4a34', LEATHER, r=0.08, seg=2, y=0.36)
                s.rbox(0.46, 0.20, 0.26, '#6a4a34', LEATHER, r=0.08, seg=2, x=0.10, y=0.11)
    def crate(x, y, z, k, a):
        with s.at(x=x, y=y, z=z, k=k, ry=a):
            s.box(1.2, 0.86, 0.9, W, WOODX + 1, y=0.45, b=0.03)
            for e in (-1, 1):
                s.box(0.12, 0.92, 0.96, dim(W, 0.8), WOODY + 1, x=e * 0.48, y=0.46, b=0.02)
    G = lambda x, y: C.floor(x, y) + 0.02
    helmet(41.6, G(41.6, -20) + 0.2, -1.0, 0.5), pick(41.0, G(41.0, -20), -1.9, -0.32), shovel(44.6, G(44.6, -19.5) + 0.1, -2.0, 0.26), boots(45.4, G(45.4, -19.5), -1.0)
    crate(53.4, G(53.4, -22.6), -1.9, 1.0, 0.3), crate(53.7, G(53.4, -22.6) + 0.88, -1.9, 0.8, -0.2), helmet(54.6, G(54.6, -23) + 0.2, -1.1, -0.6)
    pick(93.9, G(93.9, -38.4), -1.8, 0.4), helmet(94.6, G(94.6, -38.8) + 0.2, -0.9, 0.2), boots(101.6, G(101.6, -39), -1.0), crate(105.4, G(105.4, -38), -1.9, 1.05, -0.3), shovel(106.4, G(106.4, -37.8) + 0.1, -2.0, -0.24)
    crate(146.4, G(146.4, -32), -1.9, 1.0, 0.2), helmet(147.6, G(147.6, -32) + 0.2, -1.0, 0.7), pick(148.3, G(148.3, -32), -1.8, 0.3)
    # the cages of those who came before. All of them are open
    for x, y, z, k, drop in ((41.8, -20, -1.6, 0.62, 1.1), (49.8, -21, -1.7, 0.7, 1.5), (102.2, -38.8, -1.6, 0.66, 1.2), (109.4, -36.6, -1.8, 0.62, 0.9), (151.6, -31.6, -1.7, 0.7, 1.4)):
        t = C.roof(x, y)
        old_cage(s, x, t - drop - 2.1 * k, z, k, ry=r.uniform(0, 6), rz=r.uniform(-0.08, 0.08))
        s.rod((x, t - drop, z), (x, t + 0.3, z), 0.018, I, METAL, 4)
    old_cage(s, 56.4, G(56.4, -24) + 0.35, -1.2, 0.62, rz=1.25, ry=0.6)
    old_cage(s, 97.0, G(97.0, -39.6) + 0.35, -1.3, 0.62, rz=-1.2, ry=2.0)
    # teeth of stone
    for x, y, k in ((31.5, -17.4, 5), (35.5, -19.8, 4), (47.4, -19.2, 4), (60.5, -25.5, 5), (74.5, -27, 6), (84.0, -33, 5), (89.0, -36.6, 5), (99.5, -39.6, 6), (105.5, -38, 4), (114.4, -34.6, 5), (118.5, -33, 7), (124, -33, 7), (131, -33, 7), (137, -33, 6), (141.5, -32.8, 4), (154, -31.4, 6)):  # fmt: skip
        stone_teeth(s, C, x, y, k, r)
    # crystals where the air is bad
    for x, y, k in ((82.8, -31.6, 5), (86.2, -35.0, 6), (90.4, -37.2, 6), (98.4, -40.2, 5), (133.6, -34, 5), (121.0, -34, 5)):
        fy = C.floor(x, y)
        for i in range(k):
            a, l = r.uniform(-0.8, 0.8), r.uniform(0.5, 1.6)
            s.lathe([(l * 0.13, -0.2), (l * 0.15, l * 0.7), (0.0, l)], 6, mix('#a58ad0', '#d8c0f0', r.random()), GLASS, x=x + r.uniform(-0.7, 0.7), y=fy, z=-1.6 + r.uniform(-0.5, 0.5), rz=a, rx=r.uniform(-0.3, 0.4), crease=20)
    # small things that grow in the dark
    for x, y in ((38.2, -20), (50.6, -21.5), (62.4, -26), (72.0, -27), (88.0, -36), (104.4, -38.4), (116.6, -34), (122.6, -34), (129.4, -34), (139.6, -33), (152.6, -31.6)):
        fy = C.floor(x, y)
        for i in range(6):
            q, h = x + r.uniform(-0.7, 0.7), r.uniform(0.18, 0.5)
            z = r.uniform(-1.9, -0.9)
            s.rod((q, fy - 0.1, z), (q + 0.04, fy + h, z), 0.03, '#d9cbb2', LEAF, 5, cap=False)
            s.lathe([(h * 0.42, 0), (h * 0.36, h * 0.2), (0.0, h * 0.36)], 9, mix('#c98a5a', '#e6c08a', r.random()), LEAF, x=q + 0.04, y=fy + h - 0.02, z=z)
    # everything that was once new lies in a heap behind the rest
    def tv(x, y, z, k, a, t):
        with s.at(x=x, y=y, z=z, k=k, ry=a, rz=t):
            s.rbox(1.7, 1.4, 1.2, '#6a5a4a', WOODX + 4, r=0.10, y=0.72)
            s.rbox(1.14, 0.94, 0.12, '#3a4a4a', GLASS, r=0.10, x=-0.18, y=0.76, z=0.58)
            for i in range(2):
                s.cyl(0.09, 0.08, I, METAL, seg=12, x=0.62, y=1.05 - i * 0.28, z=0.60, rx=math.pi / 2)
            for i in range(5):
                s.box(0.24, 0.025, 0.02, '#2a2622', MATTE, x=0.62, y=0.52 - i * 0.07, z=0.61, b=0.004)
            for e in (-1, 1):
                s.rod((0, 1.4, 0), (e * 0.55, 2.2, -0.1), 0.02, I, METAL, 5)
    def tower(x, y, z, k, a, t):
        with s.at(x=x, y=y, z=z, k=k, ry=a, rz=t):
            s.box(0.8, 1.8, 1.7, '#b9ae94', LEATHER, y=0.9, b=0.04)
            for i in range(3):
                s.box(0.62, 0.16, 0.04, '#a39878', LEATHER, y=1.55 - i * 0.22, z=0.86, b=0.012)
            s.cyl(0.05, 0.03, '#7a8a5a', LEATHER, seg=10, y=0.75, z=0.85, rx=math.pi / 2)
            for i in range(6):
                s.box(0.5, 0.03, 0.02, '#8a7f64', MATTE, y=0.5 - i * 0.06, z=0.86, b=0.004)
    def horn(x, y, z, k, a, t):
        with s.at(x=x, y=y, z=z, k=k, ry=a, rz=t):
            s.box(1.3, 0.5, 1.3, '#7a4f34', WOODX + 4, y=0.25, b=0.05)
            s.cyl(0.55, 0.05, '#1f1d1c', LEATHER, seg=24, y=0.52)
            s.tube(spline([(0.5, 0.6, -0.4), (0.62, 1.1, -0.5), (0.4, 1.4, -0.3), (0.15, 1.5, 0.0)], 5), lambda q: 0.04 + 0.05 * q, '#c9963c', METAL, 8)
            s.lathe([(0.10, 0), (0.20, 0.35), (0.42, 0.65), (0.78, 0.85)], 22, '#c9963c', METAL, x=0.15, y=1.48, z=0.0, rx=0.9)
            s.lathe([(0.78, 0.85), (0.40, 0.65), (0.18, 0.35), (0.08, 0)], 22, '#a87a2c', METAL, x=0.15, y=1.48, z=0.01, rx=0.9)
    def printer(x, y, z, k, a, t):
        with s.at(x=x, y=y, z=z, k=k, ry=a, rz=t):
            s.rbox(1.7, 0.8, 1.3, '#c9c0a8', LEATHER, r=0.08, y=0.4)
            s.box(1.3, 0.04, 0.8, '#efe9da', PAPER, y=0.5, z=0.85, rx=0.35, b=0.005)
            s.box(1.2, 0.1, 0.5, '#3a3c3e', LEATHER, y=0.82, z=-0.1, b=0.02)
    fl = lambda x: C.floor(x, -26)
    tv(58.6, fl(58.6), -2.4, 1.0, 0.3, 0.05), tv(65.2, fl(65.2) + 0.1, -2.6, 1.15, -0.2, -0.1), tv(66.2, fl(65.2) + 1.7, -2.8, 0.9, 0.3, 0.16), tower(64.0, fl(64.0), -2.5, 1.1, 0.5, 0.08)
    horn(69.2, fl(69.2), -2.6, 1.15, 0.4, -0.05), tower(72.0, fl(72.0) + 0.1, -2.7, 1.1, -0.4, -0.35), tv(73.3, fl(73.3), -2.6, 1.05, 0.2, 0.1), printer(67.6, fl(67.6) + 0.1, -2.4, 1.0, 0.2, 0.06)
    printer(76.0, fl(76.0) + 0.2, -2.6, 1.05, -0.3, 0.2), tv(78.6, fl(78.6) + 0.1, -2.4, 1.0, -0.4, -0.12), printer(61.6, fl(61.6) + 0.1, -2.5, 0.95, -0.2, -0.1), horn(56.9, fl(56.9) + 0.0, -2.7, 0.9, -0.5, 0.1)
    for i in range(70):  # discs, tapes, keys
        x, z = r.uniform(57.5, 79.5), r.uniform(-2.6, -0.9)
        y = fl(x) + 0.05
        if i % 3 == 0:
            s.cyl(0.24, 0.012, '#b9c4cc', METAL, seg=16, x=x, y=y, z=z, rx=r.uniform(-0.5, 0.5), rz=r.uniform(-0.5, 0.5), b=0.003)
        elif i % 3 == 1:
            s.box(0.42, 0.03, 0.42, r.choice(['#3f5f7a', '#23282b', '#7a3a3a', '#c9b98a']), LEATHER, x=x, y=y, z=z, ry=r.uniform(0, 3), rz=r.uniform(-0.4, 0.4), b=0.008)
        else:
            s.box(0.16, 0.10, 0.16, '#d9cfb4', LEATHER, x=x, y=y, z=z, ry=r.uniform(0, 3), rz=r.uniform(-0.4, 0.4), b=0.03)
    # roots come through the roof of the big hall, water stands on its floor
    for i in range(16):
        x = r.uniform(114, 140)
        t = C.roof(x, -33)
        l = r.uniform(1.2, 4.2)
        z = r.uniform(-2.6, -1.0)
        s.tube(spline([(x, t + 0.4, z), (x + r.uniform(-0.3, 0.3), t - l * 0.35, z), (x + r.uniform(-0.5, 0.5), t - l * 0.7, z), (x + r.uniform(-0.6, 0.6), t - l, z)], 4), lambda q: 0.09 * (1 - q) + 0.012, '#7a5f48', WOODY, 5)
    light([s], far=1.2, rays=48)
    n = Set(104)  # somebody made it soft
    for i in range(120):
        a, q = n.u(0, TAU), n.u(0.35, 0.95)
        l = n.u(0.25, 0.6)
        n.tube(spline([(q * math.cos(a), n.u(0.0, 0.16), q * 0.62 * math.sin(a)), (q * math.cos(a + l * 0.5), n.u(0.05, 0.24), q * 0.62 * math.sin(a + l * 0.5)), (q * math.cos(a + l), n.u(0.0, 0.16), q * 0.62 * math.sin(a + l))], 2), 0.014, mix('#a8884a', '#d9c08a', n.u()), LEAF, 3, cap=False)
    n.ball(0.86, 0.09, 0.54, '#8a6f42', CARPET, su=16, sv=6, y=0.02)
    feather(n, 0.42, '#d9c9a8', '#efe6d2', x=0.72, y=0.12, z=0.42, ry=0.6)
    light([n], far=0.3, rays=32)
    return {'mine': s, 'nest': n}

@scene
def relics():
    """abacus, typewriter, film camera, cassette, brick phone: each of them was the future once"""
    out = {}
    W, K = '#6b4326', '#23262b'
    s = Set(111)
    for y, h, d in ((0.06, 0.12, 0.20), (1.12, 0.12, 0.20), (0.78, 0.07, 0.14)):
        s.box(1.94, h, d, W, WOODX + 5, y=y, b=0.025, cut=0.5)
    for e in (-1, 1):
        s.box(0.12, 1.18, 0.20, W, WOODY + 5, x=e * 0.91, y=0.59, b=0.025, cut=0.5)
        for y in (0.06, 1.12):
            s.box(0.16, 0.15, 0.215, '#c9963c', METAL, x=e * 0.90, y=y, b=0.02)
    for i in range(8):
        x = -0.72 + i * 0.205
        s.rod((x, 0.10, 0), (x, 1.08, 0), 0.012, '#b98f5a', METAL, 6, cap=False)
        up = [0, 1, 0, 2, 0, 1, 3, 0][i]
        for k in range(5):
            s.lathe([(0.015, -0.05), (0.06, -0.04), (0.09, 0.0), (0.06, 0.04), (0.015, 0.05)], 14, '#8f3f24', GLAZE, x=x, y=0.17 + k * 0.105 + (0.06 if k >= 5 - up else 0), crease=20)
        s.lathe([(0.015, -0.05), (0.06, -0.04), (0.09, 0.0), (0.06, 0.04), (0.015, 0.05)], 14, '#8f3f24', GLAZE, x=x, y=0.98 if i % 3 else 0.87, crease=20)
    out['relic0'] = s
    s = Set(112)
    s.rbox(1.74, 0.30, 1.30, K, LEATHER, r=0.09, cut=0.4, y=0.17, z=0.02)
    s.rbox(1.54, 0.46, 0.60, '#30353c', LEATHER, r=0.12, cut=0.4, y=0.50, z=-0.34)
    s.lathe([(0.0, 0), (0.135, 0.0), (0.135, 1.50), (0.0, 1.50)], 20, '#15171a', LEATHER, x=0.75, y=0.82, z=-0.40, rz=math.pi / 2)
    for e in (-1, 1):
        s.cyl(0.16, 0.09, '#8a8f96', METAL, seg=18, x=e * 0.82 + 0.045, y=0.82, z=-0.40, rz=math.pi / 2)
    s.tube(spline([(-0.80, 0.88, -0.30), (-0.96, 0.98, -0.10), (-1.02, 0.98, 0.06)], 4), 0.022, '#8a8f96', METAL, 6)
    s.sheet(lambda u, v: (u, 0.86 + 0.72 * v, -0.44 - 0.14 * v - 0.10 * v * v), np.linspace(-0.5, 0.5, 5), np.linspace(0, 1, 6), '#efe8d6', PAPER, both=True)
    for i in range(6):
        w = (0.7, 0.62, 0.74, 0.5, 0.68, 0.3)[i]
        s.box(w, 0.022, 0.006, '#5a5248', PAPER, x=-0.38 + w / 2, y=1.46 - i * 0.075, z=-0.555 + i * 0.012, rx=-0.28, b=0.001)
    a = np.linspace(math.pi * 0.15, math.pi * 0.85, 22)
    for q in a:  # the letters lie in a half circle
        s.rod((0.36 * math.cos(q), 0.66, -0.10 + 0.0 * q), (0.46 * math.cos(q), 0.60 + 0.12 * math.sin(q), 0.02), 0.010, '#b9bec4', METAL, 4)
    for r in range(4):
        for i in range(10):
            if r == 3 and i not in (4,):
                continue
            x, y, z = -0.63 + i * 0.14 + r * 0.035, 0.37 + (3 - r) * 0.045, 0.56 - (3 - r) * 0.15
            if r == 3:
                s.rbox(0.86, 0.05, 0.10, '#15171a', LEATHER, r=0.02, seg=2, x=0.0, y=y, z=z + 0.02)
                continue
            s.rod((x, 0.30, z), (x, y, z), 0.016, '#8a8f96', METAL, 5, cap=False)
            s.cyl(0.055, 0.03, '#efe6cc', GLAZE, seg=12, x=x, y=y, z=z, b=0.006)
            s.ring(0.055, 0.009, '#b9bec4', METAL, 12, 4, x=x, y=y + 0.02, z=z)
    out['relic1'] = s
    s = Set(113)
    s.rbox(1.42, 0.62, 0.50, K, LEATHER, r=0.08, cut=0.4, y=0.36)
    s.rbox(1.44, 0.24, 0.50, '#b9b2a4', METAL, r=0.07, cut=0.4, y=0.79)
    s.rbox(1.44, 0.10, 0.50, '#b9b2a4', METAL, r=0.04, cut=0.4, y=0.06)
    for z0, z1, q, c, m in ((0.24, 0.40, 0.32, '#b9b2a4', METAL), (0.40, 0.56, 0.29, '#1a1c20', LEATHER), (0.56, 0.62, 0.31, '#b9b2a4', METAL)):
        s.cyl(q, z1 - z0, c, m, seg=32, x=0.05, y=0.42, z=z0, rx=math.pi / 2, b=0.012)
    s.ball(0.23, 0.23, 0.06, '#34506a', GLASS, su=24, sv=10, x=0.05, y=0.42, z=0.605)
    for i in range(24):
        t = i * TAU / 24
        s.box(0.025, 0.05, 0.13, '#33363c', LEATHER, x=0.05 + 0.295 * math.sin(t), y=0.42 + 0.295 * math.cos(t), z=0.48, rz=-t, b=0.005)
    s.rbox(0.40, 0.20, 0.34, '#b9b2a4', METAL, r=0.05, x=0.05, y=0.97)
    s.box(0.26, 0.11, 0.03, '#34506a', GLASS, x=0.05, y=0.97, z=0.17, b=0.01)
    s.cyl(0.11, 0.08, '#d9d2c2', METAL, seg=20, x=-0.48, y=0.90), s.cyl(0.09, 0.10, '#d9d2c2', METAL, seg=20, x=0.52, y=0.90), s.cyl(0.035, 0.05, '#b8322a', LEATHER, seg=12, x=-0.26, y=0.90)
    for e in (-1, 1):
        s.ring(0.05, 0.012, '#d9d2c2', METAL, 12, 5, x=e * 0.72, y=0.78, rz=math.pi / 2)
    s.tube(spline([(-0.74, 0.76, 0), (-0.98, 0.45, 0.1), (-0.92, 0.08, 0.35), (-0.4, 0.03, 0.62), (0.3, 0.03, 0.72), (0.88, 0.05, 0.42), (0.98, 0.45, 0.1), (0.74, 0.76, 0)], 6), 0.045, '#6b4326', LEATHER, 6, flat=0.35)
    out['relic2'] = s
    s = Set(114)
    s.rbox(1.52, 0.97, 0.20, '#d8b45a', LEATHER, r=0.06, cut=0.4, y=0.485)
    for e in (-1, 1):
        s.rbox(1.24, 0.60, 0.02, '#f2ead6', PAPER, r=0.01, seg=1, y=0.58, z=e * 0.102)
        s.box(1.24, 0.14, 0.006, '#b8493f', PAPER, y=0.81, z=e * 0.113, b=0.001)
        for k in range(2):
            s.box(0.9 - 0.3 * k, 0.018, 0.004, '#5a5248', PAPER, x=-0.08 - 0.15 * k, y=0.735 - k * 0.055, z=e * 0.114, b=0.0005)
        s.rbox(0.66, 0.26, 0.02, K, LEATHER, r=0.01, seg=1, y=0.50, z=e * 0.110)
        s.box(0.24, 0.17, 0.012, '#6a4a34', GLASS, y=0.50, z=e * 0.118, b=0.003)
        for q in (-0.22, 0.22):
            s.ring(0.075, 0.022, '#ffffff', LEATHER, 20, 6, x=q, y=0.50, z=e * 0.121, rx=math.pi / 2)
            for t in range(6):
                s.box(0.018, 0.035, 0.02, '#ffffff', LEATHER, x=q + 0.052 * math.sin(t * TAU / 6), y=0.50 + 0.052 * math.cos(t * TAU / 6), z=e * 0.121, rz=-t * TAU / 6, b=0.003)
        for x, y in ((-0.69, 0.06), (0.69, 0.06), (-0.69, 0.91), (0.69, 0.91), (0, 0.17)):
            s.cyl(0.026, 0.01, '#8a8f96', METAL, seg=9, x=x, y=y, z=e * 0.10, rx=e * math.pi / 2, b=0.002)
    s.slab([(-0.52, 0.0), (0.52, 0.0), (0.44, 0.20), (-0.44, 0.20)], 0.26, '#b78f3a', LEATHER, b=0.02)
    q = np.random.default_rng(9)  # somebody pulled at the tape
    way = spline([(-0.3, 0.02, 0.06), (-0.55, -0.02, 0.4), (0.1, 0.05, 0.62), (0.6, 0.0, 0.42), (0.95, 0.04, 0.75), (0.5, 0.02, 1.0), (1.25, 0.03, 0.95), (1.5, 0.02, 0.55)], 6)
    s.sheet(lambda u, v: way[int(u)] + [0.02 * math.sin(u * 0.9) * v, 0.07 * v + 0.02 * math.sin(u * 1.3), 0.03 * math.cos(u * 0.7) * v], np.arange(len(way)), [0, 1], '#4a3226', GLASS, both=True)
    out['relic3'] = s
    s = Set(115)
    s.rbox(0.56, 1.46, 0.42, K, LEATHER, r=0.09, cut=0.4, y=0.73)
    s.rbox(0.50, 0.36, 0.05, '#15171a', LEATHER, r=0.02, y=1.12, z=0.20)
    s.box(0.38, 0.22, 0.02, '#8fb06a', SCREEN + 1, y=1.12, z=0.228, b=0.005)
    s.word('88:88', 0.13, 0.004, '#2a3a22', LEATHER, font='hei', y=1.07, z=0.241)
    for r in range(4):
        for i in range(3):
            s.rbox(0.105, 0.075, 0.05, '#d9cdb0', LEATHER, r=0.02, seg=2, x=-0.135 + i * 0.135, y=0.78 - r * 0.125, z=0.215)
    for i in range(5):
        s.box(0.20, 0.014, 0.01, '#0d0e10', MATTE, y=1.36 - i * 0.026, z=0.212, b=0.002)
        s.box(0.13, 0.014, 0.01, '#0d0e10', MATTE, y=0.23 - i * 0.026, z=0.212, b=0.002)
    s.lathe([(0.055, 0), (0.05, 0.10), (0.032, 0.14), (0.028, 0.74), (0.034, 0.76), (0, 0.80)], 14, '#15171a', LEATHER, x=0.17, y=1.44)
    s.box(0.03, 0.30, 0.16, '#3a3e44', LEATHER, x=-0.285, y=0.95, b=0.01)
    out['relic4'] = s
    light(list(out.values())[:1], far=0.5, rays=64)
    for k in range(1, 5):
        light([out[f'relic{k}']], far=0.5, rays=64)
    return out

# ------------------------------------------------------------------ 9: before the light
@scene
def cliff():
    """what holds on to the rock, and the land behind it, for when it gets a little lighter"""
    s, C, r = Set(121), Cave([], [(37, 1, 40, 46)]), np.random.default_rng(121)

    def edge(y, x=12.0):
        for _ in range(800):
            if C.d(x, y) > -0.05:
                return x
            x -= 0.05
        return x

    # nothing but rock to the left of it
    ys = np.linspace(-46, 46, 47)
    E = [edge(y) - 3.0 for y in ys]
    s.sheet(lambda u, v: (-130 + (E[int(v)] + 130) * u, ys[int(v)], 2.2), [0, 1], np.arange(len(ys)), (0, 0, 0), MATTE)
    births = [-2.4, 1.6, 5.4, -7.6, 9.2, -11.4, 13.2, -15.4, 17.4, -5.0]
    for y in np.arange(-19, 21, 0.62):
        if min(abs(y - b) for b in births) < 0.5:
            continue
        y += r.uniform(-0.2, 0.2)
        x, z = edge(y), r.uniform(-1.4, 0.4)
        k = r.random()
        if k < 0.5:  # a tuft of grass that leans out
            for _ in range(int(r.integers(5, 10))):
                s.leaf(r.uniform(0.5, 1.3), 0.075, mix('#7f8a4a', '#b9a860', r.random()), bend=r.uniform(0.6, 1.7), sway=5, n=3, x=x - 0.12, y=y, z=z + r.uniform(-0.15, 0.15), ry=math.pi / 2 + r.uniform(-0.9, 0.9), rx=r.uniform(0.2, 1.0))
        elif k < 0.8:  # something that hangs down and flowers
            p = spline([(x - 0.2, y, z), (x + 0.35, y + 0.08, z + 0.05), (x + 0.5, y - 0.5, z + 0.1), (x + 0.42 + r.uniform(-0.1, 0.2), y - r.uniform(1.0, 1.9), z + 0.1)], 5)
            s.tube(p, 0.018, '#6f7f48', LEAF, 5)
            for q in range(3, len(p)):
                for e in (-1, 1):
                    s.leaf(r.uniform(0.14, 0.24), 0.12, mix('#7f9a55', '#a8b46a', r.random()), bend=0.4, sway=4, n=2, x=p[q][0], y=p[q][1], z=p[q][2], rz=e * r.uniform(0.8, 1.6), rx=r.uniform(-0.5, 0.5))
                if q % 4 == 0:
                    for a in range(5):
                        s.leaf(0.09, 0.07, '#f0d9c4', bend=0.3, n=2, sway=4, x=p[q][0], y=p[q][1], z=p[q][2] + 0.06, rz=a * TAU / 5, rx=0.4)
        else:
            for _ in range(3):
                q = r.uniform(0.15, 0.4)
                s.ball(q, q * 0.8, q * 0.8, '#8a7a68', STONE, su=7, sv=5, x=x + r.uniform(-0.2, 0.15), y=y + r.uniform(-0.3, 0.3), z=z + r.uniform(-0.4, 0.4), rz=r.uniform(0, 3))
    # a small pine has been living here for a hundred years
    x = edge(-9.6)
    t = spline([(x - 0.5, -9.9, -0.9), (x + 0.6, -9.5, -0.8), (x + 1.5, -9.0, -0.7), (x + 2.0, -8.2, -0.7), (x + 2.9, -8.0, -0.6), (x + 3.6, -7.5, -0.6)], 5)
    s.tube(t, lambda q: 0.20 * (1 - q) + 0.05, '#8a6a4c', WOODX, 9)
    for q, l in ((12, 0.9), (16, 1.1), (20, 1.0), (24, 1.0)):
        a = t[min(q, len(t) - 1)]
        for e in (-1, 1):
            b = a + np.array([l * 0.55 * e, 0.42, 0.25 * e])
            s.tube([a, (a + b) / 2 + [0, 0.06, 0], b], lambda q: 0.05 - 0.03 * q, '#8a6a4c', WOODX, 5)
            for _ in range(26):
                p = b + r.normal(0, 1, 3) * [0.34, 0.10, 0.28]
                s.leaf(r.uniform(0.22, 0.36), 0.035, mix('#4f7a4a', '#7f9a55', r.random()), bend=0.2, n=2, sway=3, x=p[0], y=p[1], z=p[2], rz=r.uniform(-1.2, 1.2), rx=r.uniform(-1.0, 1.0))
    light([s], far=0.8, rays=40)
    g = Set(122)
    n = [lattice(40 + i) for i in range(4)]
    for i, (z, base, high, col, f) in enumerate([(-118, -20, 15, '#2a3358', 0.035), (-92, -22, 12.5, '#212947', 0.05), (-70, -22, 9, '#1a2038', 0.07), (-52, -21, 6, '#12172a', 0.10)]):
        w = 58 + abs(z) * 0.62
        h = lambda x: base + high * (0.58 * n[i](x * f + 11) + 0.28 * n[i](x * f * 2.6, 3) + 0.14 * n[i](x * f * 6, 9)) * (1.0 - 0.45 * math.exp(-((x - 14) / 26) ** 2))
        X = np.linspace(-w, w + 20, 100)
        g.sheet(lambda u, v: (u, -170 + (h(u) + 170) * v, z), X, np.array([0, 0.85, 0.96, 1.0]), lambda u, v: mix(dim(col, 0.35), col, v), MATTE)
        if i >= 2:
            for x in np.arange(-w, w + 20, 2.3 if i == 2 else 1.5):
                q = (1.3 if i == 2 else 1.7) * (0.6 + 0.8 * n[0](x * 0.9, 5))
                x += 0.8 * n[1](x, 7)
                g.lathe([(q * 0.30, 0), (q * 0.22, q * 0.5), (0.0, q * 1.35)], 5, col, MATTE, x=x, y=h(x) - 0.2, z=z + 0.2)
    return {'cliff': s, 'ridges': g}


# ------------------------------------------------------------------
if __name__ == '__main__':
    path = f'{DATA}/sets.bytes'
    done = unpack(path) if sys.argv[1:] else {}
    for name in sys.argv[1:] or SETS:
        print(name)
        for k, s in SETS[name]().items():
            done[k] = pack(k, s)
    write(path, done)
