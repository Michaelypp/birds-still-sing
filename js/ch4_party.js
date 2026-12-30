// 4. You have to laugh before you understand: whatever you press comes out three quarters of a second late.
import { V, MESH, Geo, at, mat, beamMat, mesh, node, set, ss, lerp, Rng, TAU } from './engine.js';
import { Chapter } from './chapter.js';
import { Cage, Canary, Hall, PERCH, CTOP } from './actors.js';
export class Party extends Chapter {
  build() {
    const { S, R } = this;
    S.skyc('#1a0d2b', '#2c1546', '#0f0719');
    S.amb('#6a4a92', '#2c1738', 0.75);
    S.sun([-0.4, 0.8, 0.5], '#d9b8ff', 0.85, 0.8);
    S.fog('#231038', 13, 40, 0.95);
    S.bloom = 1.0;
    S.vig = 0.6;
    S.shSize = 9;
    S.drift = 0.12;
    const r = new Rng(21),
      seats = [],
      ln = new Geo();
    for (let i = 0; i < 58; i++) {
      const z = -r.r(4.5, 22),
        x = r.r(-1, 1) * (7 - z * 0.75),
        y = r.r(-2.6, 6.5) + (z < -12 ? 1 : 0);
      if (z > -7 && Math.abs(x) < 3.2) continue;
      const s = r.r(0.55, 0.8);
      seats.push({ m: at(x, y, z, 0, r.r(0, 6), 0, s), yaw: -Math.PI / 2 + r.r(-1.5, 1.5) });
      ln.tube(
        [
          [x, y + CTOP * s, z],
          [x, 17, z],
        ],
        0.012,
        3,
        '#c9a06a',
      );
    }
    mesh(R, ln, mat({}), { shadow: false });
    this.hall = this.obj(new Hall(R, seats, { bob: 0.16, cage: '#d59a4a', seed: 8 }));
    // somebody's living room
    this.room = set(R, 'party', { shadow: false }).material;
    const n0 = node(R, 4.9, 8.6, -24.8);
    n0.rotation.z = 0.05;
    n0.scale.setScalar(1.25);
    this.sign = set(n0, 'party_sign', { shadow: false }).material;
    this.cones = node(R);
    set(this.cones, 'party_cones', { shadow: false });
    this.tiles = [0, 1].map(i => set(R, 'party_tiles' + i, { shadow: false }).material);
    this.beams = [-9.0, -3.6, 4.4, 9.8].map((x, i) => {
      const q = node(R, x, 11.4, -9.6),
        m = beamMat();
      mesh(q, MESH['party_beam' + i], m, { shadow: false, order: 41 });
      return { q, m };
    });
    this.warm = beamMat();
    mesh(R, MESH.party_glow, this.warm, { shadow: false, order: 40 });
    const b = new Geo(),
      n = 9;
    for (let j = 0; j < n; j++) {
      const t = ((j + 0.5) / n) * Math.PI,
        m = Math.max(5, Math.round(20 * Math.sin(t)));
      for (let i = 0; i < m; i++) {
        const a = (i / m) * TAU + j;
        b.box(
          0.155 * 1.05,
          0.155 * 1.05,
          0.02,
          '#ffffff',
          at(Math.sin(t) * Math.cos(a) * 0.66, Math.cos(t) * 0.66, Math.sin(t) * Math.sin(a) * 0.66)
            .multiply(at(0, 0, 0, 0, Math.PI / 2 - a, 0))
            .multiply(at(0, 0, 0, Math.PI / 2 - t > 0 ? -(Math.PI / 2 - t) : -(Math.PI / 2 - t), 0, 0)),
          0.004,
        );
      }
    }
    b.ball(0.62, 0.62, 0.62, '#8a7aa8', at(0, 0, 0));
    this.ball = mesh(node(R, -1.4, 6.4, -4.5), b, mat({ metal: 0.9, spec: 2, gloss: 60 }));
    mesh(
      R,
      new Geo().tube(
        [
          [-1.4, 7, -4.5],
          [-1.4, 14, -4.5],
        ],
        0.02,
        4,
        '#888888',
      ),
      mat({}),
    );
    this.dots = [];
    for (let i = 0; i < 46; i++)
      this.dots.push({
        a: r.r(0, TAU),
        y: r.r(-3.6, 8),
        r: r.r(8, 18),
        s: r.r(0.14, 0.34),
        h: this.fx.halo(0, 0, 0, 1, ['#ff6ab8', '#6ad8ff', '#ffd06a', '#b98aff'][i % 4], 0.28, 1),
      });
    for (let i = 0; i < 26; i++) {
      const u = i / 25;
      this.fx.halo(
        lerp(-10, 10, u),
        6.7 - Math.sin(u * Math.PI * 3) ** 2 * -0.7 - Math.abs(Math.sin(u * Math.PI * 2)) * 1.0,
        -3.2,
        0.22,
        '#ffc66a',
        0.9,
      );
    }
    // smoke, and somewhere in it everybody's eyes
    this.smoke = [];
    for (let i = 0; i < 34; i++) {
      const z = r.r(-8, 4.5),
        low = i % 3 === 0;
      this.smoke.push({
        x: r.r(-12, 12),
        y: low ? r.r(-2.8, -1.2) : r.r(-1, 4.6),
        z,
        v: r.r(0.15, 0.55) * (i % 2 ? 1 : -1),
        ph: r.r(0, 9),
        h: this.fx.halo(0, 0, z, r.r(3.0, 5.6), ['#7a52e0', '#e04f9a', '#4f86e0', '#b79ae8'][i % 4], 0.115, 3 + r.f() * 0.98),
      });
    }
    this.smokeK = 0.3;
    this.stare = 0;
    this.sick = 0;
    this.eyes = [];
    for (const q of seats) {
      const p = V(0, PERCH + 0.78, 0).applyMatrix4(q.m),
        s = q.m.elements[5];
      for (const k of [-1, 1]) this.eyes.push(this.fx.halo(p.x + k * 0.13 * s, p.y, p.z + 0.34 * s, 0.085 * s, '#fff4d8', 2.2));
    }
    this.eyes.forEach(h => (h.k = 0));
    this.cup = node(R, 9, 0, 0);
    mesh(
      this.cup,
      new Geo().lathe(
        [
          [0.01, 0],
          [0.165, 0],
          [0.175, 0.02],
          [0.196, 0.17],
          [0.206, 0.19],
          [0.212, 0.33],
          [0.222, 0.35],
          [0.242, 0.52],
          [0.262, 0.535],
          [0.262, 0.555, '#f4efe6'],
          [0.236, 0.555, '#f4efe6'],
          [0.216, 0.5, '#f4efe6'],
          [0.165, 0.05, '#d9d2c6'],
          [0.01, 0.05, '#d9d2c6'],
        ],
        30,
        '#d42f2c',
      ),
      mat({ spec: 0.9, gloss: 50, rim: '#ffb0a0', rimK: 0.3 }),
    );
    this.brew = mat({ glow: 1.5 });
    mesh(this.cup, new Geo().cyl(0.222, 0.222, 0.012, 26, '#ffffff', at(0, 0.455, 0), 1), this.brew, { shadow: false });
    this.cup.visible = false;
    this.cup.scale.setScalar(1.3);
    this.cageAndBird({ yaw: -0.75 });
    this.lineUp(this.cage);
    this.group = [];
    for (const [x, y, z, yaw, tint] of [
      [4.35, 0.55, -0.4, -2.7, '#c9b6f2'],
      [7.3, -0.35, -1.5, -2.6, '#f2b6d2'],
      [-4.5, 0.25, -1.0, -0.3, '#b6d6f2'],
    ]) {
      const p = node(R, x, y, z),
        c = this.obj(new Cage(p, { mat: { tint: '#d08c44' } })),
        q = this.obj(new Canary(c.root, { yaw, tint, rim: '#ffffff' }));
      q.fade = q.fadeT = 1;
      q.root.position.set(0, PERCH + 0.53, 0);
      this.lineUp(c);
      this.group.push({ p, c, q, tint, y });
    }
    this.qn = node(R, -14, -0.6, 1.9);
    this.qc = this.obj(new Cage(this.qn, { mat: { tint: '#8f8a86' } }));
    this.q = this.obj(new Canary(this.qc.root, { yaw: -0.9, tint: '#b8c4b4' }));
    this.q.fade = this.q.fadeT = 0.85;
    this.q.root.position.set(0, PERCH + 0.53, 0);
    this.lineUp(this.qc);
    this.qn.visible = false;
    this.qn.scale.setScalar(0.86);
    S.cut(0.7, 1.9, 14.6, 0.8, 1.75, 0, 32);
    this.au.start(this.G.content.music.party);
    this.beat = 0;
    this.won = 0;
    this.wait = [];
    this.canSing = true;
    this.heard = [];
    this.last = null;
    this.ring = 7;
    this.soft = true;
    this.lost = this.lostT = 0;
  }
  // you may sing all through the party. The translator listens, but it has no word for it
  onNote(i) {
    super.onNote(i);
    if (this.state() !== 's_play') return;
    this.humT = 1.6;
    if (this.spin || this.lostT > 0 || this.lost > 2) return;
    this.lost++;
    this.lostT = 7;
    this.go(this.noWord());
  }
  *noWord() {
    const { ui, bird } = this,
      e = (this.spin = ui.tag('<i class="spin"></i>' + ui.T('p4'), () => bird.root.localToWorld(V(0.15, 1.15, 0)), 'sign device'));
    yield 1.0;
    if (this.spin !== e) return;
    e.el.innerHTML = ui.T('p23');
    this.au.play('tick', { v: 0.7, rate: 0.8 });
    yield 1.3;
    if (this.spin !== e) return;
    e.off();
    this.spin = null;
  }
  lineUp(c) {
    mesh(
      c.root,
      new Geo().tube(
        [
          [0, CTOP + 0.02, 0],
          [0, CTOP + 14, 0],
        ],
        0.018,
        4,
        '#c9a06a',
      ),
      mat({}),
      { shadow: false },
    );
  }
  tick(dt, t) {
    const S = this.S,
      k = this.dim ?? 1;
    this.beat += (dt * 116) / 60;
    this.lostT -= dt;
    const b = Math.pow(1 - (this.beat % 1), 2) * k;
    this.ball.rotation.y = t * 0.5;
    this.hall.jump = Math.max(this.hall.jump ?? 0, b * 0.5);
    for (const d of this.dots) {
      d.a += dt * 0.16;
      d.h.p.set(Math.cos(d.a) * d.r, d.y, -4 + Math.sin(d.a) * d.r * 0.8 - 5);
      d.h.s = d.s;
      d.h.k = k * (0.6 + b * 0.5) * (Math.sin(d.a) > 0.55 ? 0 : 1);
    }
    // the room moves with the music
    this.room.uniforms.uGlow.value = 0.25 + 0.75 * k;
    this.sign.uniforms.uGlow.value = k * (Math.sin(t * 11) > 0.985 ? 0.3 : 1);
    const one = Math.floor(this.beat) % 2;
    this.tiles.forEach((m, i) => (m.uniforms.uGlow.value = k * (i === one ? 0.9 + b * 1.1 : 0.12)));
    this.cones.position.z = b * 0.05;
    this.beams.forEach((p, i) => {
      p.q.rotation.set(0.42 + 0.26 * Math.sin(t * 0.43 + i * 1.9), 0, 0.42 * Math.sin(t * 0.61 + i * 2.3));
      p.m.uniforms.uK.value = k * (0.55 + 0.45 * b);
    });
    this.warm.uniforms.uK.value = 0.35 + 0.65 * k;
    S.light(0, Math.sin(t * 0.7) * 7, 4.5, 3.5, 13, '#ff4f9e', (1.0 + b * 0.6) * k);
    S.light(1, Math.cos(t * 0.55) * 7, 3.0, 4.0, 13, '#4fb8ff', (1.0 + b * 0.5) * k);
    S.light(2, 0.3, 3.6, 6.5, 10, '#ffe6c0', 0.8 * (0.35 + 0.65 * k));
    S.light(3, 0, 7, -10, 26, '#9a5aff', 0.9 * k);
    this.group.forEach((q, i) => {
      q.p.position.y = q.y + Math.sin(this.beat * Math.PI + i) * 0.05 * k;
      if (b > 0.97) q.q.hop(0.07);
    });
    if (this.G.free && this.inp.acted()) {
      this.wait.push(this.G.num.laughDelay);
      if (!this.spin)
        this.spin = this.ui.tag(
          '<i class="spin"></i>' + this.ui.T('p4'),
          () => this.bird.root.localToWorld(V(0.15, 1.15, 0)),
          'sign device',
        );
    }
    if (this.wait.length) {
      this.wait = this.wait.map(x => x - dt);
      if (this.wait[0] <= 0) {
        this.wait.shift();
        this.out();
        if (!this.wait.length) {
          this.spin?.off();
          this.spin = null;
        }
      }
    }
    if (this.quiet) this.listen();
    for (const p of this.smoke) {
      p.x += p.v * dt * (1 + this.S.sway);
      if (Math.abs(p.x) > 12) p.x = -12 * Math.sign(p.x);
      p.h.p.set(p.x, p.y + Math.sin(t * 0.3 + p.ph) * 0.5, p.z);
      p.h.k = this.smokeK * (0.75 + 0.25 * Math.sin(t * 0.5 + p.ph * 3)) * (0.35 + 0.65 * k) * ss(12, 9, Math.abs(p.x));
    }
    S.fog('#231038', lerp(18, 8.5, this.smokeK), lerp(78, 27, ss(0, 0.8, this.smokeK)), 0.95);
    this.eyes.forEach((h, i) => (h.k = this.stare * (Math.sin(t * 0.7 + (i >> 1) * 2.4) > 0.96 ? 0 : 1)));
    const hue = i => 0.55 + 0.45 * Math.sin(t * 1.6 + i * 2.1);
    this.brew.uniforms.uTint.value.set(hue(0), hue(1) * 0.7, hue(2));
    this.sick = Math.max(0, this.sick - dt * 0.06);
    const q = this.sick,
      B = this.bird;
    B.m.uniforms.uTint.value.set(lerp(1, 0.62, q), lerp(1, 1.02, q), lerp(1, 0.5, q));
    B.roll = Math.sin(t * 1.5) * 0.1 * S.sway + (this.shiver > 0 ? Math.sin(t * 44) * 0.07 : 0);
    this.shiver = Math.max(0, (this.shiver ?? 0) - dt);
  }
  out() {
    const b = this.bird;
    b.sing(3, 0.7);
    b.hop(0.14);
    this.au.play('laugh1', { v: 0.95 });
    this.ha(() => b.root.localToWorld(V(0.2, 1.0, 0)), '#ffd98a');
    this.last = this.G.time;
  }
  ha(p, c, word) {
    const e = this.ui.tag(word ?? this.G.content.laughs[this.G.lang], p, 'pop');
    e.el.style.color = c;
    e.el.style.fontSize = 'calc(var(--u)*30)';
    const s = this;
    this.go(
      (function* () {
        let t = 0;
        const q = typeof p === 'function' ? p() : p;
        e.pos = () => V(q.x, q.y + t * 0.8, q.z);
        while (t < 1) {
          t += s.G.dt;
          e.a = 1 - t * t;
          yield null;
        }
        e.off();
      })(),
    );
  }
  listen() {
    while (this.notes.length) {
      this.heard.push(this.notes.shift() + 1);
    }
    const s = this.G.content.songs.quiet,
      h = this.heard;
    if (h.length >= s.length && h.slice(-s.length).join() === s.join()) {
      this.friend = true;
    }
  }
  // while a joke is told a tap is a laugh, wherever it lands
  get plucks() {
    return super.plucks && !this.telling;
  }
  // while a joke is told the sign says what the key does. When somebody quiet drifts past it says nothing
  state() {
    return this.ui.choosing ? 's_pick' : this.waiting ? 's_act' : this.telling ? 's_laugh' : this.quiet ? '' : 's_play';
  }
  *joke(k) {
    const { ui, G } = this,
      J = G.content.jokes,
      g = this.group[k % 3],
      s = J[k % J.length][0],
      e = ui.bubble(() => g.q.root.localToWorld(V(0.1, 1.0, 0)), 'mask'),
      w = s.split(' ');
    G.free = this.telling = true;
    this.last = null;
    this.bird.yawT = g.p.position.x > 0 ? -0.35 : -2.8;
    let t = 0;
    for (let i = 0; i < w.length; i++) {
      e.el.textContent = w.slice(0, i + 1).join(' ');
      g.q.sing(1, 0.12);
      this.au.play('peep', { v: 0.4, rate: 0.8 + (k % 3) * 0.16 + (i % 3) * 0.07, pan: g.p.position.x * 0.1 });
      yield 0.15 + Math.min(0.12, w[i].length * 0.012);
    }
    if (k === 0) {
      ui.hint('p3', { beat: 1 });
    }
    yield 0.92;
    const L = G.time;
    e.off();
    this.au.play('laugh', { v: 1 });
    this.hall.hopAll(1.3);
    for (const q of this.group) {
      q.q.sing(3, 0.8);
      q.q.hop(0.16);
      this.ha(() => q.q.root.localToWorld(V(0.1, 1.0, 0)), q.tint);
    }
    yield 0.75;
    const ok = this.last != null && Math.abs(this.last - L) < G.num.laughWindow;
    this.telling = false;
    ui.hint(null);
    return ok;
  }
  *hang() {
    // everybody has stopped laughing. You have not started
    const k0 = this.dim ?? 1;
    this.ease(0.25, k => (this.dim = lerp(k0, 0.28, k)));
    this.au.all(0);
    this.group.forEach(q => q.q.lookAt(0, 0));
    yield 0.9;
    this.au.play('cricket', { v: 1 });
    this.bird.shy = 1;
    yield 1.2;
  }
  *run() {
    const { ui, G, bird } = this;
    yield 0.4;
    yield* ui.say('p1');
    yield* ui.say('p2');
    const give = [12, 14, 17];
    let k = 0,
      told = false;
    while (this.won < G.num.jokesToWin) {
      const ok = yield* this.joke(k++);
      if (ok) {
        const m = give[Math.min(2, this.won)];
        this.won++;
        bird.fadeT = Math.min(0.92, this.won * 0.32);
        this.au.play('ding', { v: 0.8 });
        const e = ui.tag(ui.T('p7', { n: m }), () => bird.root.localToWorld(V(0, 1.35, 0)), 'note');
        this.go(
          (function* () {
            yield 1.7;
            e.off();
          })(),
        );
        yield 1.5;
      } else {
        yield* this.hang();
        if (!told) {
          G.free = false;
          yield* ui.say('p5');
          yield* ui.say('p6');
          told = true;
        }
        this.ease(0.5, q => (this.dim = lerp(0.28, 1, q)));
        this.au.all(1);
        bird.shy = 0;
        yield 0.4;
      }
      if (!this.drank && (this.won >= 1 || k >= 3)) {
        this.drank = true;
        yield* this.drink();
      }
      if (!this.seen && (this.won >= 2 || k >= 5)) {
        this.seen = true;
        yield* this.someone();
      }
    }
    G.free = false;
    this.canSing = false;
    yield 0.5;
    this.ease(2.6, q => (this.dim = 1 - q * 0.93));
    this.au.all(0);
    bird.yawT = -0.8;
    this.S.to(0.25, 1.75, 8.4, 0.1, 1.6, 0, 32, 0.8);
    yield 1.6;
    yield* ui.say('p9');
    bird.shy = 0.5;
    yield* ui.say('p10');
    if (G.save.friend) {
      bird.shy = 0;
      yield* ui.say('p11');
    }
    yield 0.4;
    this.au.start(null);
  }
  // somebody holds out a cup. Nobody says what is in it, and everybody waits for what you say
  *drink() {
    const { ui, G, S, au, bird, cup } = this,
      g = this.group[0],
      h = i => () => this.group[i].q.root.localToWorld(V(0.1, 1.0, 0)),
      bp = () => bird.root.localToWorld(V(0.1, 1.05, 0)),
      x0 = 4.35,
      P = (x, y, z) => V(x, y, z),
      slide = (a, b, d, up = 0.25) => {
        cup.position.copy(a);
        this.ease(d, k => {
          cup.position.lerpVectors(a, b, k);
          cup.position.y += Math.sin(k * Math.PI) * up;
          cup.rotation.z = Math.sin(k * Math.PI) * -0.18;
        });
      };
    G.free = false;
    this.ease(3, k => (this.smokeK = lerp(0.3, 1, k)));
    bird.yawT = -0.9;
    yield 1.0;
    au.play('cough', { v: 0.75 });
    bird.hop(0.05);
    bird.shy = 0.45;
    yield 0.55;
    au.play('cough', { v: 0.5, rate: 1.1 });
    yield 0.75;
    bird.shy = 0;
    bird.yawT = -0.35;
    this.ease(1.0, k => (g.p.position.x = lerp(x0, 3.72, k)));
    g.c.kick(0.1, 0.02);
    yield 0.35;
    cup.visible = true;
    au.play('clink', { v: 0.7 });
    slide(P(2.55, 1.15, 1.2), P(1.72, 1.02, 1.15), 0.9);
    g.q.sing(2, 0.2);
    yield 0.7;
    yield* ui.talk(h(0), 'p13', 'mask', { on: () => g.q.sing(1, 0.12) });
    bird.lookAt(-0.2, -0.3);
    yield* this.press('p14');
    au.play('clink', { v: 0.8, rate: 1.15 });
    slide(cup.position.clone(), P(0.78, 0.86, 0.4), 0.7, 0.12);
    this.cage.kick(-0.05);
    bird.lookAt(0, -0.6);
    this.ease(1.2, k => (g.p.position.x = lerp(3.72, x0, k)));
    yield 0.9;
    yield* this.press('p15');
    // the sip
    this.ease(0.35, k => {
      bird.pitch = -0.42 * k;
      cup.rotation.z = 0.4 * k;
    });
    yield 0.45;
    au.play('gulp');
    bird.nod = 0.5;
    yield 0.5;
    this.ease(0.3, k => {
      bird.pitch = -0.42 * (1 - k);
      cup.rotation.z = 0.4 * (1 - k);
    });
    yield 0.35;
    slide(cup.position.clone(), P(1.45, 0.9, 0.95), 0.5, 0.08);
    yield 0.35;
    const d0 = this.dim ?? 1,
      hic = () => {
        au.play('hic', { v: 0.9, rate: 0.95 + Math.random() * 0.15 });
        bird.hop(0.1);
        bird.sing(4, 0.12);
        const m = bird.mouth();
        for (let i = 0; i < 6; i++)
          this.fx.spark(
            m.x,
            m.y,
            m.z,
            0.2 + Math.random() * 0.5,
            0.5 + Math.random() * 0.6,
            (Math.random() - 0.5) * 0.5,
            0.05 + Math.random() * 0.06,
            ['#ff8ad0', '#9ad8ff', '#d8ff9a'][i % 3],
            1.2,
            1.7,
            { drag: 1.2, g: -0.35, shape: 1 },
          );
      };
    this.hic = hic;
    hic();
    this.shiver = 0.9;
    this.sick = 1;
    S.swayT = 1;
    au.hush(1);
    bird.flap(0.7);
    this.ease(0.9, k => {
      this.dim = lerp(d0, 0.3, k);
    });
    yield 0.55;
    au.play('mute', { v: 1 });
    bird.shy = 0.8;
    yield 0.7;
    this.ease(1.2, k => (this.stare = k));
    this.group.forEach(q => {
      q.q.lookAt(0, -0.05);
      q.q.hop(0.03);
    });
    yield 0.7;
    bird.shy = 0.4;
    bird.lookAt(0.8, 0.1);
    yield 0.5;
    bird.lookAt(-0.8, 0.1);
    yield* ui.say('p21');
    bird.lookAt(0, 0.1);
    yield* ui.talk(h(2), 'p16', 'mask', { on: () => this.group[2].q.sing(2, 0.12), hold: 0.7 });
    this.shiver = 0.4;
    for (let i = 0; i < 2; i++) {
      au.play('tick', { v: 0.8, rate: 0.9 });
      yield 0.38;
    }
    const w = ['p17', 'p18'],
      n = yield* ui.choose(
        w.map(k => ui.T(k)),
        i => [38, 68 + i * 12],
      );
    G.heard('t', ui.T(w[n]));
    // what you think goes through the translator
    this.spin?.off();
    this.spin = ui.tag('<i class="spin"></i>' + ui.T('p4'), () => bird.root.localToWorld(V(0.15, 1.15, 0)), 'sign device');
    bird.shy = 0.6;
    yield 1.15;
    this.spin.off();
    this.spin = null;
    bird.shy = 0;
    bird.sing(3, 0.3);
    yield* ui.talk(bp, 'p19', 'b', { on: () => bird.sing(1, 0.12) });
    yield* ui.talk(bp, 'p20', 'b', { on: () => bird.sing(1, 0.12), hold: 0.6 });
    // that was the right answer
    this.ease(0.25, k => {
      this.stare = 1 - k;
      this.dim = lerp(0.3, 1, k);
    });
    au.hush(0);
    au.play('woo', { v: 1 });
    au.play('laugh', { v: 0.45, at: 0.25 });
    this.hall.hopAll(1.7);
    S.shake = 0.4;
    for (const q of this.group) {
      q.q.sing(4, 0.9);
      q.q.hop(0.2);
      this.ha(() => q.q.root.localToWorld(V(0.1, 1.0, 0)), q.tint, G.content.cheer[G.lang]);
    }
    for (let i = 0; i < 4; i++)
      this.fx.burst(V((i - 1.5) * 2.6, 3.6, 0.5), 14, ['#ff6ab8', '#6ad8ff', '#ffd06a', '#b98aff'][i], 1.3, 2.6, 0.075, 1.7);
    bird.fadeT = Math.min(0.92, bird.fadeT + 0.12);
    this.group.forEach(q => q.q.lookAt(0, 0));
    yield 1.2;
    slide(cup.position.clone(), P(2.7, 1.2, 1.3), 0.7, 0.2);
    this.ease(2.5, k => (this.smokeK = lerp(1, 0.55, k)));
    yield 0.7;
    cup.visible = false;
    S.swayT = 0.45;
    const me = this;
    this.go(
      (function* () {
        yield 4.5;
        me.hic();
        yield 9;
        me.hic();
        S.swayT = 0;
      })(),
    );
    yield 0.5;
  }
  // somebody who isn't laughing drifts past. Nobody tells you what to do
  *someone() {
    const { ui, G, bird } = this;
    G.free = false;
    this.qn.visible = true;
    this.friend = false;
    this.heard = [];
    this.notes.length = 0;
    this.quiet = true;
    this.au.hush(1);
    const d0 = this.dim;
    this.ease(1.2, q => (this.dim = lerp(d0, 0.42, q)));
    this.group.forEach(g => (g.q.yawT += Math.PI));
    bird.yawT = -2.6;
    let x = -11.5,
      t = 0,
      h = 1.6,
      c = 0;
    const s = G.content.songs.quiet,
      pos = () => this.q.root.localToWorld(V(0.1, 0.95, 0));
    while (!this.friend && x < 12.5) {
      const v = Math.abs(x + 3.1) < 1.6 ? 0.55 : 2.6;
      x += v * G.dt;
      t += G.dt;
      this.qn.position.x = x;
      h -= G.dt;
      if (h <= 0 && x < 1 && x > -7) {
        h = 2.7;
        c++;
        const me = this;
        this.go(
          (function* () {
            for (const n of s) {
              me.q.sing(n - 1);
              me.au.note('reed', n - 1, { v: 1, pan: -0.4 });
              me.fx.pulse(me.q.mouth(), '#bfe6a8', 1.0, 6, 6, 0.3);
              me.cage.strings[n - 1].hit = 1.0;
              me.cage.wob[n - 1] = 0.02;
              yield 0.5;
            }
          })(),
        );
        if (c === 2) this.go(ui.say('p12'));
      }
      yield null;
    }
    if (this.friend) {
      G.save.friend = true;
      G.store();
      this.q.fadeT = 0;
      this.q.m.uniforms.uTint.value.set(0.62, 0.98, 0.42);
      this.fx.burst(this.q.mouth(), 20, '#c8f0a0', 1.2, 1.5);
      this.q.yawT = -0.5;
      this.q.hop(0.14);
      const x0 = this.qn.position.x;
      this.ease(1.0, q => (this.qn.position.x = lerp(x0, -3.4, q)));
      yield 1.1;
      bird.fadeT = Math.max(0, bird.fadeT - 0.2);
      yield* ui.talk(pos, 'p8', 'b', { on: () => this.q.sing(2, 0.12) });
      if (this.drank) yield* ui.talk(pos, 'p22', 'b', { on: () => this.q.sing(1, 0.12) });
      yield 0.5;
      bird.hop(0.1);
      this.ease(3, q => (this.qn.position.x = lerp(-3.4, -13, q * q)));
      yield 1.3;
    }
    this.quiet = false;
    this.au.hush(0);
    this.ease(0.8, q => (this.dim = lerp(0.42, 1, q)));
    this.group.forEach(g => (g.q.yawT -= Math.PI));
    yield 0.6;
  }
}
