// 9. There is nothing out there for the light to fall on. Sing anyway.
import { V, node, set, ss, clamp, damp, Rng } from './engine.js';
import { Chapter } from './chapter.js';
import { Canary, Parrot, NOTE } from './actors.js';
import { Cave } from './cave.js';
import { Sleeper } from './ch8_mine.js';
import { makePhone } from './ch5_call.js';
export class Dawn extends Chapter {
  build() {
    const { S, R } = this,
      r = new Rng(77);
    S.skyc('#020205', '#050509', '#020203');
    S.amb('#121019', '#0a080b', 1);
    S.fog('#020203', 60, 200, 1);
    S.bloom = 1.1;
    S.vig = 0.5;
    S.drift = 0.12;
    this.cave = new Cave([], [[37, 1, 40, 46]], [-30, -30, 9, 30]);
    this.cave.build(R, 0.5, true);
    this.obj(this.cave);
    set(R, 'cliff', { shadow: false, cave: this.cave });
    // the land behind is there the whole time. It takes a little light to see it
    this.land = set(R, 'ridges', { shadow: false }).material;
    this.bird = this.obj(new Canary(R, { s: 0.84, yaw: -0.32 }));
    this.bird.fly = 1;
    this.bird.fade = this.bird.fadeT = 0.12;
    this.p = V(-3, 0.5, 0);
    this.pT = V(2.4, 0.9, 0);
    this.halo = this.fx.halo(0, 0, 0, 2.2, '#ffb648', 0.18);
    const n = clamp((this.G.save.woke ?? 4) + 2, 3, 9),
      at9 = [
        [-2.4, '#c9f08a'],
        [1.6, '#f2c6a0'],
        [5.4, '#8fd8ff'],
        [-7.6, '#ffb0c0'],
        [9.2, '#fff0a0'],
        [-11.4, '#a0ffd0'],
        [13.2, '#ffc08a'],
        [-15.4, '#c0b4ff'],
        [17.4, '#ff9a8a'],
      ];
    this.mates = at9.slice(0, n).map(([y, t]) => {
      const x = this.cave.edge(y) + 1.0;
      this.cave.ledge(R, x - 0.3, y, 3.0);
      set(node(R, x, y - 0.02, 0), 'nest', { shadow: false, cave: this.cave });
      const o = this.obj(new Sleeper(this, x, y, t, { yaw: -0.35 }));
      o.on = true;
      o.k = 1;
      return o;
    });
    this.par = this.obj(new Parrot(R, 1, { s: 0.95 }));
    this.par.pow = this.par.powT = 1.1;
    const px = this.cave.edge(-4.9) + 1.1;
    this.cave.ledge(R, px - 0.3, -5.0, 3.0);
    this.par.root.position.set(px, -4.5, 0.1);
    this.px = px;
    this.par.yaw = this.par.yawT = -0.45;
    this.far = [];
    for (let i = 0; i < 460; i++) {
      const z = -Math.pow(r.f(), 0.7) * 85 + 6,
        w = 26 - z * 0.75,
        x = r.r(-1, 1) * w + 8,
        y = r.r(-1, 1) * w * 0.56 + 2;
      if (z > -14 && x < 10) continue;
      const c = ['#ffc65a', '#ffb04a', '#ffd98a', '#ffe9b8', '#ff9a5a', '#c9f0a0', '#a8e4ff'][
          Math.min(6, Math.floor(Math.pow(r.f(), 1.7) * 7))
        ],
        h = this.fx.halo(x, y, z, r.r(0.35, 0.75) * (1 - z * 0.012), c, 0.55);
      h.k = 0;
      this.far.push({ h, d: Math.hypot(x - 14, y - 3, z * 0.7), on: false, k: 0, w: 0, ph: r.r(0, 9), n: r.i(5) });
    }
    this.far.sort((a, b) => a.d - b.d);
    this.lit = 0;
    const ph = (this.phone = makePhone(this, R, 8.4, -1.2, -1.5));
    ph.p.rotation.y = -0.34;
    ph.p.scale.setScalar(1.12);
    ph.scr.visible = false;
    ph.p.visible = false;
    this.room = 0;
    this.sun = 0.12;
    this.si = 0;
    this.count = 0;
    this.waves = [];
    S.cut(1.6, 0.9, 17, 1.4, 0.1, 0, 40);
    this.au.start(null);
    this.ring = 40;
  }
  onNote(i) {
    if (!this.canSing) return;
    const b = this.bird,
      p = b.mouth();
    this.count++;
    b.sing(i);
    this.ui.twang(i);
    this.au.note('bird', i, { v: 0.85 });
    this.puff(p, i, 6);
    this.fx.pulse(p, NOTE[i], 1.6, 34, 15, 0.55);
    this.cave.remember(p.x, p.y, 0, 12, 0.5);
    this.waves.push({ r: 0, i });
    const s = this;
    if (this.join) {
      this.mates.forEach((m, k) => {
        if (k >= this.join) return;
        this.go(
          (function* () {
            yield 0.1 + k * 0.045;
            m.b.sing(i, 0.3);
            m.glim = 1;
            m.b.hop(0.06);
            if (k % 3 === 0)
              s.au.note(['reed', 'mar', 'kal'][((k / 3) % 3) | 0], (i + (k ? 2 : 0)) % 5, { v: 0.5, o: k > 5 ? 1 : 0, pan: -0.4 });
          })(),
        );
      });
    }
  }
  tick(dt, t) {
    const { S, G, inp: I } = this,
      p = this.p,
      b = this.bird;
    if (this.canSing && I.acted()) {
      const s = G.save.song || G.content.songs.default;
      this.onNote(s[this.si++ % s.length] - 1);
    }
    p.x = damp(p.x, this.pT.x, 1.1, dt);
    p.y = damp(p.y, this.pT.y + Math.sin(t * 1.3) * 0.16, 2.0, dt);
    b.root.position.copy(p);
    b.flapA = Math.max(b.flapA, 0.35);
    this.halo.p.set(p.x, p.y + 0.2, 0.2);
    S.light(0, p.x, p.y + 0.5, 2.2, 7, '#ffb95a', 0.75);
    const l = this.room,
      sun = this.sun,
      // the first grey over the mountains: enough to see where one is, not yet a morning
      g = 0.16 + 0.84 * ss(0.15, 1.05, sun) + 0.12 * ss(0, 300, this.lit),
      u = S.sky.material.uniforms;
    u.top.value.set(0.0008 + 0.0012 * g, 0.0008 + 0.0016 * g, 0.0018 + 0.005 * g);
    u.mid.value.set(0.0016 + 0.015 * g * g, 0.0016 + 0.012 * g * g, 0.0032 + 0.029 * g);
    this.land.uniforms.uTint.value.setScalar(0.5 + 2.6 * g);
    this.phone.p.visible = l > 0.02;
    this.phone.wm.uniforms.uGlow.value = l * sun * 2.4;
    const w = this.phone.p.localToWorld(V(0, 2.7, 0.3)),
      q = this.phone.p.localToWorld(V(0.1, 3.0, -0.7));
    S.light(1, w.x, w.y, w.z + 1, 6 + sun * 14, '#ffbf70', l * (0.15 + sun * 1.9));
    S.light(2, q.x, q.y, q.z, 4.2, '#ffe2b0', l * (0.35 + sun * 1.3));
    const pw = this.par.pow;
    S.light(3, this.px + 0.3, -4.0, 1.4, 5.5, '#a8ffe8', pw * 0.5);
    const m = this.mates;
    S.light(4, m[0].x, m[0].y + 0.4, 1.6, 7, m[0].tint, 0.5);
    if (m[1]) S.light(5, m[1].x, m[1].y + 0.4, 1.6, 7, m[1].tint, 0.5);
    for (const a of this.waves) a.r += dt * 26;
    this.waves = this.waves.filter(a => a.r < 110);
    for (const f of this.far) {
      f.k = damp(f.k, f.on ? 1 : 0, 1.4, dt);
      if (f.k < 0.004) {
        f.h.k = 0;
        continue;
      }
      let g = 0;
      for (const a of this.waves) {
        const d = Math.abs(f.d + 6 - a.r);
        if (d < 5) g = Math.max(g, 1 - d / 5);
      }
      f.w = Math.max(damp(f.w, 0, 2.4, dt), g);
      f.h.k = f.k * (0.5 + 0.2 * Math.sin(t * 1.4 + f.ph) + f.w * 2.2);
    }
    if (this.spread) {
      this.lit = Math.min(this.far.length, this.lit + dt * this.spread);
      for (let i = 0; i < this.lit; i++)
        if (!this.far[i].on) {
          const f = this.far[i];
          f.on = true;
          f.w = 1;
          if (i % 7 === 0)
            this.au.note(['reed', 'kal', 'bird'][i % 3], f.n, { v: 0.16, pan: clamp(f.h.p.x / 40, -1, 1), o: i % 2 });
        }
    }
  }
  *run() {
    const { ui, G, S, au, par } = this,
      mp = () => this.phone.p.localToWorld(V(0, 4.25, 0)),
      bp = () => this.bird.root.localToWorld(V(0.1, 1.05, 0)),
      T = k => ui.T(k),
      mum = this.phone.mum,
      says = (k, o) => ui.talk(mp, k, 'mum', { on: () => mum.sing(2, 0.12), ...o });
    yield 1.6;
    ui.lyre(true, 57);
    ui.hint('e1', { beat: 1 });
    this.canSing = true;
    G.free = true;
    while (this.count < 3) yield null;
    ui.hint(null);
    this.busy = 's_play';
    yield 0.6;
    yield* ui.say('e2');
    this.busy = null;
    this.join = 1;
    let c = this.count;
    ui.hint('e1', { beat: 1 });
    while (this.count < c + 1) yield null;
    ui.hint(null);
    this.busy = 's_play';
    yield* ui.say('e3', { hold: 0.8 });
    this.busy = null;
    ui.hint('e1');
    c = this.count;
    const need = Math.max(6, (G.save.song || []).length);
    while (this.count < c + need) {
      this.join = Math.min(this.mates.length, 1 + Math.ceil(((this.count - c) / need) * this.mates.length));
      yield null;
    }
    ui.hint(null);
    this.busy = 's_play';
    yield 0.8;
    this.busy = null;
    this.canSing = false;
    G.free = false;
    ui.lyre(false);
    yield 0.6;
    par.hop();
    yield* ui.talk(() => par.root.localToWorld(V(0, 0.95, 0)), 'e4', 'm', { on: () => par.talk() });
    par.powT = 0;
    this.mates.forEach(m => (m.on = true));
    yield 3.0;
    // tomorrow is calling
    S.to(4.4, 1.4, 16.5, 4.5, 1.1, 0, 40, 0.7);
    this.room = 0.03;
    au.play('buzz', { v: 0.8, pan: 0.4 });
    this.ease(1.8, k => (this.room = Math.max(0.03, k * 0.6)));
    this.bird.lookAt(-0.1, 0.1);
    yield 1.6;
    au.play('buzz', { v: 0.8, pan: 0.4 });
    ui.hint('m_ans', { beat: 1 });
    this.waiting = true;
    while (!ui.skip()) yield null;
    this.waiting = false;
    ui.hint(null);
    au.play('ding', { v: 0.5 });
    this.ease(0.8, k => (this.room = 0.6 + k * 0.4));
    yield 0.7;
    yield* says('e5');
    yield* ui.choose([T('e6')], () => [30, 70]);
    yield* ui.talk(bp, 'e6', 'b', { hold: 0.9 });
    yield 0.5;
    this.ease(4.5, k => (this.sun = 0.12 + k * 0.95));
    yield 1.0;
    yield* says('e7');
    yield* says('e8');
    this.bird.fadeT = 0;
    yield 0.5;
    mum.nod = 0.8;
    yield* says('e9');
    yield* says('e10');
    yield 1.0;
    // somebody answers
    au.start(G.content.music.dawn);
    au.all(0.15);
    const song = G.save.song || G.content.songs.default;
    for (const n of song) {
      const f = this.far[Math.min(3, this.lit | 0)];
      this.lit = Math.min(4, this.lit + 0.5);
      for (let i = 0; i < this.lit; i++) {
        this.far[i].on = true;
        this.far[i].w = 1;
      }
      au.note('reed', n - 1, { v: 0.55, pan: 0.6 });
      yield 0.42;
    }
    yield 0.5;
    au.all(1);
    this.spread = 9;
    S.to(6, 4, 30, 8, 3.2, 0, 42, 0.28);
    this.pT.set(2.5, 2.6, 0);
    yield 2.4;
    this.canSing = true;
    G.free = true;
    ui.lyre(true, 57);
    this.join = 9;
    ui.hint('e1', { beat: 1 });
    c = this.count;
    let t = 0;
    while (t < 26 && (this.count < c + 9 || t < 9)) {
      t += G.dt;
      this.spread = 14 + t * 6 + (this.count - c) * 8;
      if (this.count > c + 1) ui.hint(null);
      yield null;
    }
    ui.hint(null);
    ui.lyre(false);
    this.spread = 90;
    S.to(9, 7, 46, 10, 5, -10, 44, 0.22);
    yield 1.2;
    this.canSing = false;
    G.free = false;
    this.over = true;
    this.ease(3, k => (this.room = 1 - k));
    yield 1.4;
    yield* this.big(`<p style="font-size:calc(var(--u)*46)">${T('e11')}</p>`, 3.0);
    yield* this.big(`<p>${T('e12')}</p>`, 4.0);
    const F = G.content.facts,
      L = p => ui.L(p);
    yield* this.big(`<p>${L(F[0])}</p><p style="color:#ffd48a">${L(F[1])}</p>`, 7.0);
    yield* this.big(`<p>${L(F[2])}</p><p style="color:#ffd48a">${L(F[3])}</p>`, 7.5);
    G.save.sung = this.mates.length + 1 + this.far.length;
  }
}
