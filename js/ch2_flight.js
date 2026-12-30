// 2. The first flight, sitting down.
import { V, MESH, at, mat, node, set, ss, lerp, clamp, col3, crowd, Rng } from './engine.js';
import { Chapter } from './chapter.js';
import { Goose } from './actors.js';
export class Flight extends Chapter {
  build() {
    const { S, R } = this;
    S.fog('#9fc6e8', 14, 70, 0.55);
    S.bloom = 0.7;
    S.vig = 0.6;
    S.shSize = 7;
    S.drift = 0.07;
    this.cabin = set(R, 'cabin').material;
    // the map in the seat in front of me: a small plane moves along the dots
    this.map = set(R, 'cabin_map', { shadow: false }).material;
    const a = node(R, 4.8, 1.6, 0),
      b = node(a, -0.545, 2.0, 0);
    a.rotation.z = 0.1;
    b.rotation.y = -Math.PI / 2;
    this.here = node(b, 0, 0, 0.092);
    set(this.here, 'cabin_here', { shadow: false });
    set(R, 'wing', { shadow: false });
    this.nav = this.fx.halo(1.0, 1.1, -27.3, 0.9, '#ff3020', 1.6);
    this.cageAndBird({ yaw: -1.15 });
    const r = new Rng(9);
    this.cl = [];
    this.cm = ['cloud_a', 'cloud_b'].map(k => crowd(R, MESH[k], mat({}), 45));
    // most of them lie below us like a field, a few are as high as we are
    for (let i = 0; i < 90; i++) {
      const b = Math.floor(i / 9),
        up = i % 6 === 0;
      this.cl.push({
        x: (b - 5) * 9 + r.r(-3.2, 3.2),
        y: up ? r.r(-1.2, 5.5) : -4.6 + r.r(-1, 1.2) + (i % 3) * 0.6,
        z: up ? -34 - r.r(0, 12) : -14 - r.r(0, 24),
        s: up ? r.r(1.0, 2.6) : r.r(1.7, 3.8),
        a: r.r(-0.4, 0.4),
      });
    }
    this.geese = [];
    const gm = mat({ rim: '#fff0d8', rimK: 0.4 });
    for (let i = 0; i < 7; i++) {
      const q = this.obj(new Goose(R, gm, i * 1.3));
      q.root.scale.setScalar(0.85);
      q.k = i;
      this.geese.push(q);
      q.root.position.set(-40, 0, -9);
    }
    this.gx = -16;
    this.look = 0;
    this.h = 0;
    this.day(0);
    S.cut(0.6, 2.35, 10.6, 0.45, 1.72, 0, 31);
    this.au.start(this.G.content.music.fly);
    this.tagE = null;
    this.flaps = 0;
    this.soft = true;
    this.told = this.lampT = 0;
  }
  // there are rules on board. Twice the sign lights up, then they give up
  noticed() {
    if (this.lampT > 0 || this.told > 1) return;
    this.lampT = 5;
    this.au.play('ding', { v: 0.5 });
    this.go(this.ui.notice(this.told++ ? 'f_no2' : 'f_no'));
    this.ease(1.4, k => (this.bird.shy = 0.7 * (1 - k)));
  }
  // 0 noon, .5 night over the ocean, 1 morning
  day(h) {
    const { S } = this,
      K = [
        ['#3f8fd6', '#bfe2f5', '#eaf6fb', 2.6, '#fff0d0', '#8fa6b8'],
        ['#5b3f7a', '#ff9d6a', '#ffcf9a', 2.0, '#ff9a5c', '#8a6f7c'],
        ['#070d1f', '#182a4a', '#0c1428', 0.35, '#8fb0e0', '#33425c'],
        ['#2f5f9a', '#ffc9a0', '#f7dcc0', 2.2, '#ffc58a', '#8f8c98'],
      ],
      x = clamp(h) * 3,
      i = Math.min(2, Math.floor(x)),
      f = ss(0, 1, x - i),
      m = (a, b) => col3(a).lerp(col3(b), f),
      A = K[i],
      B = K[i + 1],
      u = S.sky.material.uniforms;
    u.top.value.copy(m(A[0], B[0]));
    u.mid.value.copy(m(A[1], B[1]));
    u.bot.value.copy(m(A[2], B[2]));
    u.stars.value = ss(0.55, 0.66, h) * (1 - ss(0.78, 0.92, h));
    S.sun([-0.35, 0.52, -0.62], '#ffffff', 1, 0.9);
    const k = lerp(A[3], B[3], f),
      c = m(A[4], B[4]);
    S.sun([-0.35, lerp(0.55, 0.35, h), -0.62], [c.x, c.y, c.z], k * 1.15, 0.92);
    const a = m(A[5], B[5]);
    S.amb([a.x, a.y, a.z], [a.x * 0.55, a.y * 0.52, a.z * 0.55], 0.95);
    const fc = m(A[1], B[1]);
    S.fog([fc.x, fc.y, fc.z], 14, 60, 0.75);
    S.light(0, 1.5, 4.6, 5, 13, '#fff0d8', lerp(0.55, 0.85, u.stars.value));
    const hi = m(A[1], B[1]).lerp(col3('#ffffff'), 0.55);
    S.clouds([hi.x, hi.y, hi.z], 0.6 * (1 - 0.85 * u.stars.value), 1.3, 0.52, 0.3, 0.012);
    this.S.expo = 1;
  }
  tick(dt, t) {
    for (let i = 0; i < 90; i++) {
      const c = this.cl[i];
      c.x -= dt * (2.2 + (36 + c.z) * 0.05);
      if (c.x < -46) c.x += 90;
      this.cm[i % 2].setMatrixAt(i >> 1, at(c.x, c.y, c.z, 0, c.a, 0, c.s, c.s * 0.8, c.s));
    }
    this.cm.forEach(m => (m.instanceMatrix.needsUpdate = true));
    // the lamps come on when it gets dark
    const n = this.S.sky.material.uniforms.stars.value,
      u = this.h;
    this.cabin.uniforms.uGlow.value = 0.45 + 0.75 * n;
    this.map.uniforms.uGlow.value = 0.75 + 0.35 * n;
    this.here.position.set(-0.55 + 1.13 * u, 0.16 + 0.75 * u * (1 - u) - 0.05 * u, 0.092);
    this.here.rotation.z = 0.6 - 1.3 * u;
    this.nav.k = t % 1.6 < 0.12 ? 1 : 0.08;
    this.day(this.h);
    this.lampT -= dt;
    if (this.tagE) this.tagE.a = this.ui.paE && (this.ui.cap > 1 || this.S.w < this.S.h) ? 0 : 1;
    for (const g of this.geese) {
      const k = g.k,
        sd = k % 2 ? 1 : -1,
        r = Math.ceil(k / 2);
      let x = this.gx - r * 2.1,
        y = 2.5 + r * 0.55 * sd * 0.7 + Math.sin(t * 0.8 + k) * 0.1,
        z = -8.5 - r * 0.8 * sd;
      if (k === 0) {
        x = lerp(x, 2.25, this.look);
        y = lerp(y, 2.0, this.look) + Math.sin(t * 1.3) * 0.06;
        z = lerp(z, -4.6, this.look);
        g.root.scale.setScalar(0.85 + this.look * 0.1);
      }
      g.root.position.set(x, y, z);
    }
    if (this.canFlap && this.inp.acted()) {
      this.flaps++;
      const b = this.bird;
      b.flap(1.3);
      b.hop(0.62);
      this.au.play('flap', { v: 1 });
      this.cage.kick((Math.random() - 0.5) * 0.16, 0.05);
      const s = this;
      this.go(
        (function* () {
          yield 0.17;
          s.au.play('clang', { v: 0.35, rate: 1.3 });
          s.au.note('bar', (Math.random() * 5) | 0, { v: 0.4 });
          s.S.shake = 0.25;
          for (let i = 0; i < 3; i++)
            s.fx.spark(b.root.position.x, 2.1, 0.3, Math.random() - 0.5, 0.3, 0.4, 0.05, '#ffd98a', 0.8, 1.8, {
              g: 0.8,
              sway: 0.8,
            });
        })(),
      );
    }
  }
  *run() {
    const { ui, G, bird } = this;
    yield 0.7;
    if (G.save.tips && G.num.hum > 0) ui.hint('hum');
    yield* ui.pa('fa1');
    yield* ui.pa('fa2');
    ui.paOff();
    ui.hint(null);
    bird.lookAt(0.4, 0.5);
    yield 0.4;
    this.tagE = ui.tag(`<b>${ui.T('ftag')}</b>`, () => this.cage.root.localToWorld(V(-0.95, 3.05, 0.95)), 'price', { ax: 1 });
    this.au.play('clink', { v: 0.5 });
    yield 0.5;
    bird.lookAt(0, 0);
    yield* ui.say('f1');
    this.canFlap = G.free = true;
    ui.hint('f2', { beat: 1 });
    let t = 0;
    while (this.flaps < 3 && t < 10) {
      t += G.dt;
      yield null;
    }
    ui.hint(null);
    // that was me
    this.S.shake = 0.5;
    this.cage.kick(0.07, 0.03);
    yield 0.25;
    yield* ui.pa('fa3');
    ui.paOff();
    yield 0.3;
    this.ease(
      7,
      k => (this.gx = lerp(-16, 9, k)),
      k => k,
    );
    yield 3.0;
    bird.lookAt(-0.5, 0.4);
    bird.yawT = 0.5;
    this.ease(1.5, k => (this.look = k));
    yield 1.7;
    G.free = false;
    yield* ui.talk(() => this.geese[0].root.localToWorld(V(1.0, 0.95, 0)), 'f3', 'b');
    yield 0.7;
    this.ease(1.8, k => {
      this.look = 1 - k;
    });
    this.ease(
      3.2,
      k => (this.gx = lerp(9, 30, k)),
      k => k * k,
    );
    yield 1.2;
    bird.yawT = -1.15;
    bird.lookAt(0, 0);
    // twelve hours, four of them backwards
    const H = ui.add('stat', ''),
      M = ui.add('stat', '');
    H.style.cssText = 'left:7%;top:9%';
    // beside the screen in the seat, not on it
    const edge = Math.min(84, (this.S.project(V(3.98, 3.6, -1)).x / this.S.w) * 100 - 2);
    M.style.cssText = `right:${100 - edge}%;top:9%;text-align:right`;
    const f = m => {
      m = ((m % 1440) + 1440) % 1440;
      const h = Math.floor(m / 60);
      return (h < 10 ? '0' : '') + h + ':' + String(Math.floor(m % 60)).padStart(2, '0');
    };
    let tk = 0;
    this.ease(
      9,
      k => {
        this.h = k;
        const a = 720 + 720 * k,
          b = 720 - 240 * k;
        H.innerHTML = ui.T('fhome') + `<b>${f(a)}</b>`;
        M.innerHTML = ui.T('fme') + `<b>${f(b)}</b>`;
        if (Math.floor(k * 48) !== tk) {
          tk = Math.floor(k * 48);
          this.au.play('tick', { v: 0.35 });
        }
      },
      k => k,
    );
    yield 5.5;
    yield* ui.say('f6');
    yield* ui.say('f4');
    yield* ui.say('f5');
    yield 0.4;
    this.canFlap = false;
    this.S.shake = 0.7;
    this.au.play('lift', { v: 0.7 });
    this.cage.kick(0.12, 0.06);
    yield 1.0;
    H.remove();
    M.remove();
    G.free = false;
    yield* ui.pa('fa4');
    yield* ui.pa('fa5');
    ui.paOff();
    yield 0.35;
    yield* ui.say('f7');
    yield 0.3;
  }
}
