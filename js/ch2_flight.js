// 2. The first flight, sitting down.
import { V, Geo, at, mat, mesh, node, rad, ss, lerp, clamp, col3, crowd, Rng, rgb } from './engine.js';
import { Chapter } from './chapter.js';
import { Goose, CTOP, PERCH } from './actors.js';
export class Flight extends Chapter {
  build() {
    const { S, R } = this;
    S.fog('#9fc6e8', 14, 70, 0.55);
    S.bloom = 0.7;
    S.vig = 0.6;
    S.shSize = 7;
    S.drift = 0.07;
    const g = new Geo();
    for (let k = -2; k <= 2; k++) g.hole(3.5, 7, 0.98, 1.38, '#cfd6da', at(-0.35 + k * 3.5, 2.15, -2.7), 0.5, '#eef2f4');
    g.box(20, 0.5, 1.4, '#aeb9c0', at(0, 6.0, -2.4), 0.1);
    g.box(20, 1.2, 0.5, '#8d9aa4', at(0, -1.7, -2.7), 0.1);
    g.box(24, 0.2, 12, '#4d5966', at(0, -3.1, 1), 0.02);
    const C = '#2f4a66',
      C2 = '#3b5c7d';
    g.box(0.95, 6.2, 3.3, C, at(-3.15, 1.6, 0, 0, 0, 0.13), 0.3);
    g.box(1.05, 1.6, 2.2, C2, at(-3.55, 4.2, 0, 0, 0, 0.13), 0.35);
    g.box(5.6, 0.95, 3.5, C, at(-0.15, -0.62, 0), 0.3);
    g.box(4.2, 0.35, 0.42, '#aab4bb', at(-0.2, 1.0, -1.95), 0.12);
    g.box(0.9, 6.2, 3.3, C, at(4.75, 1.6, 0, 0, 0, 0.1), 0.3);
    g.box(0.1, 1.3, 2.3, C2, at(4.26, 0.5, 0, 0, 0, 0.1), 0.04);
    g.box(0.05, 0.9, 0.62, '#f4ead2', at(4.2, 1.0, 0.3, 0, 0, 0.08), 0.02);
    g.box(0.06, 0.25, 0.62, '#d5533c', at(4.185, 1.2, 0.3, 0, 0, 0.08), 0.02);
    g.box(0.12, 0.1, 2.2, '#c3ccd2', at(4.28, 2.35, 0, 0, 0, 0.1), 0.04);
    g.lathe(
      [
        [1.545, 0.7],
        [1.6, 0.7],
        [1.61, 0.72],
        [1.61, 0.94],
        [1.6, 0.96],
        [1.545, 0.96],
      ],
      60,
      '#22303f',
      at(0, 0.0, 0),
    );
    g.box(0.62, 0.4, 0.1, '#dfe6ea', at(-0.18, 0.83, 1.6), 0.05);
    g.box(0.3, 0.22, 0.06, '#d5533c', at(-0.18, 0.83, 1.67), 0.03);
    g.box(2.0, 0.24, 0.06, '#22303f', at(-2.2, 0.45, 1.1, 0, 0.6, 0.42), 0.02);
    g.box(1.6, 0.24, 0.06, '#22303f', at(1.9, 0.42, 1.15, 0, -0.6, -0.42), 0.02);
    mesh(R, g, mat({ spec: 0.25, gloss: 20 }));
    this.cageAndBird({ yaw: -1.15 });
    const r = new Rng(9);
    this.cl = [];
    const cg = new Geo().ball(1, 0.62, 0.8, '#ffffff', at(0, 0, 0), 0, 14, 10);
    this.cm = crowd(R, cg, mat({}), 90);
    for (let i = 0; i < 90; i++) {
      const b = Math.floor(i / 9);
      this.cl.push({
        x: (b - 5) * 9 + r.r(-3.2, 3.2),
        y: -4.5 + r.r(-1, 1.1) + (i % 3) * 0.5,
        z: -14 - r.r(0, 22),
        s: r.r(1.4, 3.6),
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
    this.S.expo = 1;
  }
  tick(dt, t) {
    const M = this.cm,
      q = at();
    for (let i = 0; i < 90; i++) {
      const c = this.cl[i];
      c.x -= dt * (2.2 + (36 + c.z) * 0.05);
      if (c.x < -46) c.x += 90;
      q.makeScale(c.s, c.s, c.s);
      q.setPosition(c.x, c.y, c.z);
      M.setMatrixAt(i, q);
    }
    M.instanceMatrix.needsUpdate = true;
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
    M.style.cssText = 'right:16%;top:9%;text-align:right';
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
