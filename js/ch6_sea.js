// 6. Three hundred applications. The answers fill the cage, and the only way out is to stay on top of them.
import { THREE, V, MESH, Geo, mat, mesh, node, set, ss, lerp, clamp, Rng, noise2, crowd } from './engine.js';
import { Chapter } from './chapter.js';
import { NOTE, PERCH, CH, CR } from './actors.js';
export class Sea extends Chapter {
  build() {
    const { S, R } = this;
    S.skyc('#1a2430', '#5c6a74', '#27323c');
    S.amb('#9fb0bd', '#59636e', 0.82);
    S.sun([-0.45, 0.7, 0.42], '#ffe9cf', 1.35, 0.9);
    S.fog('#5f6e79', 11, 66, 0.95);
    S.clouds('#93a2ad', 0.85, 1.1, 0.4, 0.42, 0.006);
    S.bloom = 0.7;
    S.vig = 0.6;
    S.shSize = 8;
    S.drift = 0.09;
    S.light(0, 0, 1.6, 1.4, 5, '#ffc46a', 0.45);
    // near us they lie close together, far away they are bigger and fewer
    this.N = 1780;
    const m = mat({ double: true, spec: 0.1, gloss: 10 });
    this.kinds = [
      ['letter', 920],
      ['cv', 500],
      ['envelope', 360],
    ].map(([k, n]) => crowd(R, MESH[k], m, n, { shadow: false }));
    const r = new Rng(17),
      full = [0, 0, 0];
    this.p = [];
    for (let i = 0; i < this.N; i++) {
      const near = i < 420,
        mid = i < 720,
        far = i >= 1330,
        x = near ? r.r(-5.5, 5.5) : mid ? r.r(-7, 7) : far ? r.r(-34, 34) : r.r(-17, 17),
        z = near ? r.r(-4, 5) : mid ? r.r(4.5, 11.5) : far ? r.r(-40, -20) : r.r(-22, 5);
      let k = i % 15 < 8 ? 0 : i % 15 < 12 ? 1 : 2;
      while (full[k] >= this.kinds[k].count) k = (k + 1) % 3;
      const c = r.r(0.8, 1.02);
      this.p.push({
        x,
        z,
        y: r.r(-0.16, 0.12),
        a: r.r(0, 6.28),
        tx: r.r(-0.34, 0.34),
        tz: r.r(-0.34, 0.34),
        f: 0,
        m: this.kinds[k],
        i: full[k],
        s: far ? 1.9 : 1,
      });
      this.kinds[k].instanceColor.setXYZ(full[k]++, c, c * 0.995, c * r.r(0.95, 1));
    }
    // the water under them, that is paper too
    const f = new Geo().plane(88, 62, '#aeb8bf', null, 0, 44, 31).build();
    this.water = f.attributes;
    this.water.position.usage = this.water.normal.usage = THREE.DynamicDrawUsage;
    this.floor = mesh(R, f, mat({ double: true }), { shadow: false, always: true });
    // offices stand in it, their furniture swims
    set(R, 'offices', { shadow: false });
    this.swims = [
      ['sea_cabinet', -7.6, -4.6, 0.5, -0.35, 0.1, 1],
      ['sea_chair', 7.4, -5.6, -0.6, 0.15, 0.55, 1],
      ['sea_box', 5.4, -15, -0.35, -0.2, -0.28, 1.05],
      ['sea_phone', 5.9, 2.7, -0.5, 0.06, -0.12, 1],
      ['sea_cabinet', -15, -17, -0.7, 0.4, -0.5, 1.05],
      ['sea_chair', -11.5, -10.5, 1.2, -0.5, -1.1, 1],
    ].map(([k, x, z, ry, rx, rz, s], i) => {
      const n = node(R, x, 0, z);
      n.scale.setScalar(s);
      set(n, k);
      return { n, x, z, ry, rx, rz, i };
    });
    this.cageAndBird({ yaw: -0.9 });
    this.bird.fade = this.bird.fadeT = 0.85;
    this.cage.takeApart();
    this.cage.more.forEach(n => (n.visible = true));
    this.cage.strings.forEach(s => (s.n.visible = true));
    this.cage.dome.visible = true;
    this.lv = this.lvT = -2.3;
    this.by = PERCH + 0.53;
    this.bv = 0;
    this.fly = [];
    this.sent = 0;
    this.back = 0;
    this.days = this.G.num.daysLeft;
    this.under = 0;
    this.op = 0;
    S.cut(0.8, 2.6, 12.4, 0.55, 1.35, 0, 32);
    const plane = new Geo()
      .slab(
        [
          [-0.5, 0],
          [0.55, 0.02],
          [-0.5, 0.34],
        ],
        0.02,
        '#ffffff',
      )
      .slab(
        [
          [-0.5, 0],
          [0.55, -0.02],
          [-0.5, -0.34],
        ],
        0.02,
        '#e6e9ea',
      );
    this.pg = plane.build();
    const gold = this.G.num.planeGold,
      tint = c =>
        '#' +
        [1, 3, 5]
          .map(i =>
            Math.round(lerp(255, parseInt(c.slice(i, i + 2), 16), gold))
              .toString(16)
              .padStart(2, '0'),
          )
          .join('');
    this.pmat = NOTE.map(c => {
      const m = mat({ double: true, glow: 0, tint: tint(c) });
      m.uniforms.uTint.value.multiplyScalar(1.22);
      return m;
    });
    this.si = 0;
    this.turn = 1;
    this.rest = 0;
    this.st = this.ui.add('stat', '');
    this.st.style.cssText = 'left:4%;top:5%';
    this.dy = this.ui.add('stat', '');
    this.dy.style.cssText = 'left:4%;top:21%';
    this.list = this.ui.add('jobs', '');
    this.ji = 0;
    this.shown = -1;
    this.cover = this.ui.add('', '');
    this.cover.style.cssText =
      'position:absolute;inset:-5%;background:repeating-linear-gradient(8deg,#f4f1ea 0 7%,#e7e4dc 7% 7.3%),#efece4;opacity:0';
    this.au.start(this.G.content.music.sea);
    this.flood = false;
  }
  hud() {
    const k = this.sent * 1e6 + this.back * 1e3 + Math.ceil(this.days);
    if (k === this.shown) return;
    this.shown = k;
    const T = x => this.ui.T(x);
    this.st.innerHTML = `${T('a_sent')} / ${T('a_back')}<b>${this.sent} <span style="opacity:.45">/ ${this.back}</span></b>`;
    this.dy.innerHTML = `${T('a_days')}<b style="${this.days < 30 ? 'color:#ff8a66' : ''}">${Math.max(0, Math.ceil(this.days))} ${T('a_day')}</b>`;
  }
  surf(x, z, t) {
    // calm round the cage, a swell further out
    const far = ss(6.5, 24, Math.hypot(x, z * 0.9)),
      near = this.lv + (noise2(x * 0.45 + t * 0.22, z * 0.45 - t * 0.1) - 0.5) * 0.55 + Math.sin(x * 0.6 + t * 0.7) * 0.06;
    return (
      near +
      far *
        (Math.sin(x * 0.21 + z * 0.1 + t * 0.45) * 0.62 +
          Math.sin(z * 0.33 - x * 0.07 - t * 0.38) * 0.52 +
          (noise2(x * 0.16 + 9, z * 0.16 + t * 0.12) - 0.5) * 1.7)
    );
  }
  tick(dt, t) {
    this.lv = lerp(this.lv, this.lvT, Math.min(1, dt * 2.2));
    const w = this.water.position,
      nn = this.water.normal;
    for (let i = 0; i < w.count; i++) {
      const x = -44 + (i % 45) * 2,
        z = 16 - Math.floor(i / 45) * 2,
        y = this.surf(x, z, t);
      w.setXYZ(i, x, y - 0.3, z);
      const a = this.surf(x + 0.8, z, t) - y,
        b = this.surf(x, z + 0.8, t) - y,
        l = Math.hypot(a, 0.8, b);
      nn.setXYZ(i, -a / l, 0.8 / l, -b / l);
    }
    w.needsUpdate = nn.needsUpdate = true;
    for (const f of this.swims) {
      const y = this.surf(f.x, f.z, t),
        a = this.surf(f.x + 1, f.z, t) - y,
        b = this.surf(f.x, f.z + 1, t) - y;
      f.n.position.y = y - 0.15 + Math.sin(t * 0.8 + f.i * 2) * 0.08;
      f.n.rotation.set(
        f.rx - b * 0.6 + Math.sin(t * 0.6 + f.i) * 0.04,
        f.ry,
        f.rz + a * 0.6 + Math.sin(t * 0.7 + f.i * 1.7) * 0.05,
      );
    }
    const M = new THREE.Matrix4(),
      Q = new THREE.Quaternion(),
      E = new THREE.Euler(),
      P = V(0, 0, 0),
      O = V(1, 1, 1);
    for (let i = 0; i < this.N; i++) {
      const p = this.p[i];
      let y = this.surf(p.x, p.z, t) + p.y;
      if (p.f > 0) {
        p.f -= dt * 1.1;
        const k = Math.max(0, p.f);
        y += k * 3.2;
        E.set(p.tx + Math.sin(t * 3 + i) * 0.7 * Math.min(1, k), p.a + k * 2, p.tz + Math.cos(t * 2.3 + i) * 0.7 * Math.min(1, k));
        P.set(p.x + Math.sin(t * 1.7 + i) * 0.5 * Math.min(1, k), y, p.z);
      } else {
        E.set(p.tx, p.a, p.tz);
        P.set(p.x, y, p.z);
      }
      M.compose(P, Q.setFromEuler(E), O.setScalar(p.s));
      p.m.setMatrixAt(p.i, M);
    }
    this.kinds.forEach(k => (k.instanceMatrix.needsUpdate = true));
    for (const f of this.fly) {
      f.t += dt;
      const k = f.t / f.d,
        p = this.way(f, Math.min(1, k)),
        q = this.way(f, Math.min(1, k) + 0.02);
      if (k >= 1) {
        this.R.remove(f.m);
        f.e?.off();
        f.dead = 1;
        if (f.v) this.au.play('plop', { v: 0.5 * f.v, rate: 0.85 + Math.random() * 0.3, pan: clamp(p.x / 9, -1, 1) * 0.6 });
        for (let i = 0; i < (f.v ? 5 : 2); i++)
          this.fx.spark(p.x, this.lv + 0.2, p.z, (Math.random() - 0.5) * 1.4, 1.2, Math.random() - 0.5, 0.05, '#ffe2b0', 0.8, 0.7, {
            g: 3,
          });
        continue;
      }
      f.m.position.copy(p);
      f.p.set(p.x, p.y + 0.46, p.z);
      f.m.rotation.set(
        Math.sin(f.t * 5 + f.w) * 0.55,
        -Math.atan2(q.z - p.z, q.x - p.x),
        Math.atan2(q.y - p.y, Math.hypot(q.x - p.x, q.z - p.z)),
        'YZX',
      );
      if (f.e) f.e.a = Math.min(1, k * 12, (1 - k) * 5);
    }
    this.fly = this.fly.filter(f => !f.dead);
    if (this.rest > 0) {
      this.rest -= dt;
      if (this.rest <= 0) this.face(0.9);
    }
    if (this.flood) this.swim(dt, t);
    if (!this.top) {
      const h = Math.max(0, this.lv + 0.6);
      this.S.pos.y = 2.6 + h * 1.05;
      this.S.look.y = 1.35 + h * 0.42;
    }
    this.hud();
    this.op = lerp(this.op, this.under, Math.min(1, dt * 5));
    this.cover.style.opacity = (this.op * 0.93).toFixed(3);
    this.cover.style.transform = `translate(${Math.sin(t * 5) * 6}px,${Math.cos(t * 4) * 8}px)`;
    this.au.muffle(this.op);
  }
  swim(dt, t) {
    const b = this.bird,
      s = this.surf(0, 0, t),
      deep = s + 0.1 - this.by,
      k = this.top ? 0 : (this.load ?? 0) * this.G.num.floodWeight;
    this.bv -= (deep > 0 ? 1.6 + 6.5 * k : 7.5) * dt;
    this.bv *= Math.exp(-(deep > 0 ? 2.6 : 0.6) * dt);
    const sink = -(0.4 + 1.5 * k);
    if (deep < 0 && this.by <= s + 0.3 && this.bv < sink) this.bv = sink;
    this.by += this.bv * dt;
    const lo = this.top ? s + 0.56 : PERCH + 0.53;
    if (this.by < lo) {
      this.by = lo;
      this.bv = Math.max(0, this.bv);
    }
    const hi = CH + 0.28 + (this.top ? 9 : 0);
    if (this.by > hi) {
      this.by = hi;
      this.bv = Math.min(0, this.bv);
    }
    this.held = this.inp.down.has('Space') || this.inp.hold ? (this.held ?? 0) + dt : 0;
    let again = false;
    if (this.held > 0.27) {
      this.held = 0.001;
      again = true;
    }
    if (this.inp.acted() || again) {
      this.flaps = (this.flaps || 0) + 1;
      this.bv = Math.min(3.4, Math.max(this.bv, 0) + this.G.num.floodPush * 3.6 * (1 - 0.3 * k));
      b.flap(1.2);
      this.op *= 0.72;
      this.au.play('flap', { v: 1, rate: 0.9 + Math.random() * 0.25 });
      if (deep > -0.3) {
        this.au.play('paper' + (1 + ((Math.random() * 4) | 0)), { v: 0.8 });
        for (let i = 0; i < 4; i++) {
          const p = this.p[(Math.random() * 420) | 0];
          if (p.f <= 0 && Math.abs(p.x) < 2.5) p.f = 0.5 + Math.random() * 0.4;
        }
      }
    }
    b.root.position.y = this.by;
    b.pitch = lerp(b.pitch, clamp(this.bv * 0.12, -0.3, 0.35), 0.2);
    this.under = this.top ? 0 : ss(0.25, 0.95, deep);
  }
  // the way of a paper plane, k from 0 to 1
  way(f, k) {
    const a = f.a + f.c * k,
      r = lerp(CR + 0.12, f.r, 1 - Math.pow(1 - Math.min(1, k), 1.6));
    return V(Math.cos(a) * r, lerp(f.y, this.lv, k) + Math.sin(Math.min(1, k) * Math.PI) * f.h, Math.sin(a) * r);
  }
  // angles go round the cage: 0 right, a quarter turn towards us, half left
  face(a) {
    const b = this.bird,
      y = -a;
    b.yawT = y - Math.PI * 2 * Math.round((y - b.yaw) / (Math.PI * 2));
  }
  // towards the pointer, or else every time another way
  aim(n, click) {
    if (click) {
      const c = this.S.project(V(0, 1.7, 0)),
        x = (this.inp.x - c.x) / this.S.w,
        y = (this.inp.y - c.y) / this.S.h;
      if (Math.hypot(x, y) > 0.1) return Math.atan2(y * 1.4, x);
    }
    return [-0.35, -2.2, -1.2][n] ?? n * 2.4;
  }
  letter(a, i, v, name) {
    const near = Math.max(0, Math.sin(a)),
      u = Math.random(),
      f = {
        m: node(this.R),
        p: V(0, 1.6, 0),
        t: 0,
        a,
        c: this.turn * (0.15 + Math.random() * 0.5),
        y: 1.5 + u * 1.3,
        r: (4.2 + Math.random() * 7.5) * (1 - 0.5 * near),
        h: 1.1 + u * 2.6 * (1 - 0.4 * near),
        d: 1.2 + u * 0.7,
        v,
        w: Math.random() * 6,
      };
    if (name) {
      f.d *= 1.35;
      f.r = Math.max(f.r, 7);
      f.h = Math.max(f.h, 2);
      f.e = this.ui.tag(name, () => f.p, 'job', { a: 0, lim: true });
    }
    mesh(f.m, this.pg, this.pmat[i % 5]);
    f.m.position.copy(this.way(f, 0));
    this.fly.push(f);
  }
  // k letters for e jobs. One goes one way. Many go all ways: the bird turns on the spot and throws them like petals
  *scatter(k, e, n, click) {
    const b = this.bird,
      a0 = this.aim(n, click),
      paper = v => this.au.play('paper' + (1 + ((Math.random() * 4) | 0)), { v });
    this.rest = 0;
    if (k < 4) {
      this.face(a0);
      b.hop(0.1);
      b.flap(0.6);
      paper(0.7);
      this.au.play('bar' + ((n % 5) + 1), { v: 0.2 });
      this.fresh = 0;
      this.letter(a0, n, 1, this.job(1));
      this.rest = 1.1;
      return;
    }
    const c = Math.min(26, k),
      T = 0.28 + c * 0.012,
      all = Math.PI * 2,
      d = (this.turn = -this.turn),
      A = i => a0 + (d * all * i) / c,
      see = [],
      name = new Map(),
      many = i => Math.floor(k / e) + (i < k % e ? 1 : 0);
    let j = 0,
      t = 0,
      i = 0;
    // a few names fly along, where they can be read: to the right and away from us, not over the numbers on the left. All of them stand in the list
    for (let q = 0; q < c; q++) if (Math.sin(A(q)) < 0.2 && Math.cos(A(q)) > -0.55) see.push(q);
    const few = Math.min(4, e, see.length);
    for (let q = 0; q < few; q++)
      name.set(see[Math.floor(((q + 0.5) * see.length) / few)], this.jobName(this.ji + Math.floor(((q + 0.5) * e) / few)));
    this.fresh = 0;
    b.flap(1.4);
    b.hop(0.26);
    this.cage.kick(d * 0.04);
    const y0 = b.yaw,
      y1 = -a0 + all * Math.round((y0 + a0) / all);
    for (let q = 0; q < Math.min(34, k * 0.4); q++) {
      const p = this.p[(Math.random() * 420) | 0];
      if (p.f <= 0) p.f = 0.3 + Math.random() * 0.8;
    }
    while (t < T) {
      t += this.G.dt;
      const g = Math.min(1, t / T);
      b.yaw = b.yawT = lerp(y0, y1, Math.min(1, t / 0.1)) - d * all * g;
      while (i < c && i / c <= g) {
        const loud = i % 4 === 0;
        if (loud) paper(i ? 0.3 : 0.7);
        if (Math.floor((i * 5) / c) !== Math.floor(((i - 1) * 5) / c)) {
          const m = Math.floor((i * 5) / c);
          this.au.play('bar' + (d > 0 ? m + 1 : 5 - m), { v: 0.18, pan: Math.cos(A(i)) * 0.5 });
        }
        while (j < e && j / e <= i / c) this.job(many(j++));
        this.letter(A(i) + (Math.random() - 0.5) * 0.5, i, loud ? (i ? 0.4 : 1) : 0, name.get(i));
        i++;
      }
      yield null;
    }
    while (j < e) this.job(many(j++));
    this.rest = 0.35;
  }
  // what the letters are for: from what you came here to do, down to anything at all
  jobName(i) {
    const J = this.G.content.jobs;
    return this.ui.L(J[Math.min(J.length - 1, i)]);
  }
  job(m) {
    const { ui } = this,
      c = this.list.children,
      s = this.jobName(this.ji++);
    ui.add('', s + (m > 1 ? `<small>×${m}</small>` : ''), this.list);
    while (c.length > 11 - ui.cap * 2.6) c[0].remove();
    this.fresh++;
    for (let i = 0; i < c.length; i++) {
      const old = c.length - this.fresh - i;
      c[i].style.opacity = old <= 0 ? 1 : Math.max(0.12, 0.5 - old * 0.08);
    }
    return s;
  }
  // an answer comes down. One after the other, so that the same one is never there twice
  slip(o = {}) {
    const { ui, G } = this,
      i = this.si++,
      s = G.content.slips[i % G.content.slips.length][G.lang],
      x = o.x ?? lerp(G.lang ? -0.3 : -1.6, 6.2, ((i * 37) % 100) / 100),
      z = 2.2;
    let t = 0;
    const unit = this.S.project(V(0, 1, z)).y - this.S.project(V(0, 2, z)).y,
      p = V(x, Math.max(5.6, (this.above?.y ?? 0) + (50 * ui.u * ui.cap) / unit), z),
      e = ui.tag(ui.L([s, s]), () => p, 'note'),
      lean = clamp((1100 * ui.u) / e.el.offsetWidth, 1.6, 5);
    const me = this;
    this.above = p;
    this.back += o.n ?? 1;
    this.go(
      (function* () {
        while (p.y > me.lv + 0.1 && t < 9) {
          t += G.dt;
          p.y -= (o.v ?? 1.25) * G.dt;
          p.x += Math.sin(t * 2.2 + i) * 0.5 * G.dt;
          e.el.style.rotate = Math.sin(t * 1.8 + i) * lean + 'deg';
          yield null;
        }
        let a = 1;
        me.au.play('paper' + (1 + (i % 4)), { v: 0.35 });
        while (a > 0) {
          a -= G.dt * 2;
          e.a = a;
          yield null;
        }
        e.off();
      })(),
    );
    for (let k = 0; k < (o.sheets ?? 2); k++) {
      const q = this.p[(Math.random() * 420) | 0];
      if (q.f <= 0) q.f = 1.2 + Math.random();
    }
  }
  *run() {
    const { ui, G, bird } = this;
    yield 0.6;
    yield* ui.say('a1');
    let n = 0;
    const plan = [1, 1, 1, 4, 9, 18, 34, 52, 80, 100],
      more = [3, 8, 14, 21, 28, 35, 43],
      till = q => (q < 3 ? q + 1 : 3 + Math.round(((G.content.jobs.length - 3) * more[q - 3]) / 43)); // the jobs are shared out among the ten times, however many there are
    while (n < plan.length) {
      // the hint is there exactly as long as the key does something
      G.free = true;
      this.busy = null;
      ui.hint(n < 3 ? 'a2' : 'a2b', { beat: 1 });
      let click = false;
      while (!(this.inp.used('act') || (click = this.inp.used('click')) || this.inp.took('enter'))) yield null;
      ui.hint(null);
      this.busy = 's_send';
      const k = plan[n],
        e = Math.max(0, till(n) - this.ji);
      this.sent += k;
      this.days -= n < 3 ? 1 : 3 + n * 0.8;
      yield* this.scatter(k, e, n, click);
      n++;
      if (n === 1) {
        yield 2.2;
      } else if (n === 2) {
        yield 1.7;
        G.free = false;
        this.busy = null;
        yield* ui.say('a3');
      } else if (n === 3) {
        yield 0.9;
        this.slip({ x: 1.2 });
        this.lvT = -1.7;
        yield 2.4;
      } else if (n === 4) {
        this.busy = null;
        yield* this.sponsor();
      } else {
        this.lvT = lerp(-1.6, -0.25, (n - 4) / 6);
        for (let i = 0; i < Math.min(5, n - 2); i++) {
          this.slip({ n: Math.max(1, Math.round((k * 0.7) / Math.min(5, n - 2))) });
          yield 0.16;
        }
        this.au.bpm = 92 + n * 7;
        this.au.layer('rush', n * 0.016);
      }
    }
    ui.hint(null);
    G.free = true;
    yield 2.2;
    this.busy = null;
    this.list.style.opacity = 0;
    this.flood = true;
    this.au.layer('rush', 0.22);
    ui.hint('a4', { beat: 1 });
    const T = G.num.floodSeconds,
      top = CH + 0.35,
      l0 = this.lvT;
    let t = 0,
      s = 0;
    this.flaps = 0;
    while (t < T) {
      t += G.dt;
      const k = t / T;
      this.load = k;
      this.lvT = lerp(l0, top, Math.pow(k, 1.15) * G.num.seaRise);
      this.days = Math.max(1, this.days - ((G.dt * this.days) / (T - t + 1.5)) * 1.1);
      this.back = Math.min(299, this.back + (Math.random() < G.dt * 5 ? 1 : 0));
      s -= G.dt;
      if (s <= 0) {
        s = lerp(0.9, 0.22, k);
        this.slip({ v: lerp(1.4, 2.6, k), sheets: 5, n: 0 });
      }
      this.au.bpm = lerp(150, 205, k);
      this.S.shake = Math.max(this.S.shake, k * 0.16);
      ui.hintE.classList.toggle('beat', k < 0.25 || k > 0.8 || this.under > 0.5);
      yield null;
    }
    // the paper is under the roof now. It waits for you
    ui.hint('a4', { beat: 1 });
    this.flaps = 0;
    this.lvT = top + 0.1;
    while (this.flaps < 6) yield null;
    ui.hint(null);
    this.days = 0;
    this.au.start(null);
    this.top = true;
    this.au.play('latch', { v: 1 });
    this.S.shake = 0.7;
    this.under = 0;
    this.ease(
      0.7,
      k => this.cage.open(k),
      k => 1 - (1 - k) * (1 - k),
    );
    this.bv = 5.2;
    bird.flap(1.4);
    this.back = 300;
    for (let q = 0; q < 60; q++) {
      const p = this.p[(Math.random() * 420) | 0];
      if (p.f <= 0) p.f = 1 + Math.random() * 1.6;
    }
    yield 0.2;
    this.S.skyc('#0b1220', '#22344c', '#141d2a');
    this.S.sky.material.uniforms.stars.value = 0.8;
    this.S.to(0.5, 6.3, 12.5, 0.2, 3.35, 0, 32, 1.1);
    this.S.fog('#24364d', 11, 66, 0.95);
    this.S.clouds('#41587a', 0.5, 1.1, 0.46, 0.4, 0.004);
    this.S.amb('#5b708f', '#2b3648', 0.9);
    this.S.sun([-0.45, 0.7, 0.42], '#cfe0ff', 0.8, 0.9);
    this.S.light(0, 0, 4.2, 1.4, 6, '#ffc46a', 0.8);
    G.free = false;
    let w = 0;
    while (w < 2.2) {
      w += G.dt;
      yield null;
    }
    bird.pitch = 0;
    yield 0.6;
    yield* ui.say('a5');
    bird.lookAt(0, -0.6);
    yield* ui.say('a6');
    yield 0.6;
  }
  *sponsor() {
    const { ui, G } = this;
    G.free = false;
    yield 0.5;
    const p = V(3.6, 3.6, 0),
      e = yield* ui.talk(() => p, 'a_q', 'm', { keep: true, hold: 0.2 });
    for (;;) {
      const n = yield* ui.choose([ui.T('a_yes'), ui.T('a_no')], i => [62 + i * 12, 56]);
      if (n === 0) break;
      this.au.play('no', { v: 0.8 });
      e.el.textContent = ui.T('a_true');
      yield 1.1;
      e.el.textContent = ui.T('a_q');
    }
    yield 0.15;
    this.au.play('stamp', { v: 0.9 });
    e.el.textContent = ui.L(G.content.slips[0]) + ' ' + ui.T('a_fast');
    this.S.shake = 0.3;
    this.bird.shy = 0.8;
    yield 2.5;
    e.off();
    this.bird.shy = 0;
    this.back++;
    G.free = true;
  }
}
