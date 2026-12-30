// 1. The parents build the cage, one bar for every thing they gave up. The five bars are the five notes.
import { V, node, set, Rng } from './engine.js';
import { Chapter } from './chapter.js';
import { Flock } from './flock.js';
import { CTOP } from './actors.js';
// o.open: here the bars are gone and the window stands open. o.plain: no mug and no tools
export function balcony(ch, o = {}) {
  const { S, R } = ch;
  S.skyc('#ffcf93', '#ffdcae', '#f0b07c');
  S.amb('#c4a898', '#9a6a48', 1.0);
  S.sun([-0.62, 0.6, -0.36], '#ffcf8e', 3.0, 0.92);
  S.fog('#ffd4a0', 13, 62, 0.93);
  S.light(0, 2.5, 3.6, 8, 17, '#ffe9cc', 1.05);
  S.light(1, 0, 1.4, 1.2, 4, '#ffb648', 0.35);
  S.bloom = 0.75;
  S.expo = 0.92;
  S.shSize = 7.5;
  S.clouds('#fff3dc', 0.55, 1, 0.5, 0.3);
  const w = { rim: '#ffe7b0', rimK: 0.12 };
  set(R, 'home', w);
  set(R, 'roofs', { shadow: false });
  set(R, o.open == null ? 'bars_shut' : 'bars_open', w);
  if (!o.plain) set(R, 'tools', w);
  // the washing swings, every piece by itself
  ch.cloth = [];
  for (const [x, name] of [
    [-4.6, 'jacket'],
    [4.9, 'towel_red'],
    [6.3, 'towel_blue'],
    [-6.9, 'towel_gold'],
    [3.05, 'socks'],
  ]) {
    const n = node(R, x, 4.5 + 0.0031 * x * x, -2.6);
    set(n, name, { rim: '#fff0d0', rimK: 0.25 });
    ch.cloth.push(n);
  }
  ch.pigeons = ch.obj(new Flock(R, 13, [3, 4.6, -31], [11, 1.1, 5]));
  const r = new Rng(4);
  for (let i = 0; i < 16; i++) ch.fx.halo(r.r(-6, 6), r.r(-0.5, 4.5), r.r(-2, 3), r.r(0.02, 0.05), '#ffe3ad', 0.35);
}
export class Home extends Chapter {
  build() {
    balcony(this);
    this.cageAndBird({ yaw: -0.85, s: 0.86 });
    this.bird.root.position.y = 0.03 + 0.44;
    this.cage.takeApart();
    this.cage.perch.visible = false;
    this.S.cut(0.5, 2.0, 10.4, 0.25, 1.28, 0, 30);
    this.S.drift = 0.09;
    this.au.start(this.G.content.music.home);
    this.numbers(true);
    this.bird.shy = 0;
    this.ring = 9;
    this.soft = true;
  }
  tick(dt, t) {
    this.cloth.forEach((n, i) => {
      n.rotation.z = Math.sin(t * 0.9 + i * 1.7) * 0.035;
      n.rotation.x = Math.sin(t * 0.7 + i) * 0.05;
    });
    if (Math.random() < dt * 0.8)
      this.fx.spark(-6 + Math.random() * 12, 4, -1 + Math.random() * 3, 0.2, -0.12, 0, 0.03, '#ffe9bd', 0.6, 6, {
        sway: 0.3,
        drag: 0.1,
      });
  }
  hum(i, v = 0.9) {
    this.au.note('mum', i, { v, pan: 0.5 });
    this.fx.pulse(V(6.5, 2.2, 2.5), '#ff9f6a', 0.7 + 0.45 * v, 9, 8.5, 0.5);
    this.bird.lookAt(0.9, 0.15);
  }
  // at home somebody hums along with everything you sing, until the cage is shut
  *answer(a) {
    for (const i of a) {
      if (!this.murmurs || this.alone) return;
      this.hum(i, 0.45);
      yield 0.34;
    }
  }
  get reply() {
    return 0.45;
  }
  drop(i) {
    const s = this.cage.strings[i],
      c = this.cage;
    s.n.visible = true;
    s.n.position.y = 6;
    this.ease(
      0.42,
      k => {
        s.n.position.y = 6 * (1 - k);
      },
      k => k * k,
    );
    const go = this;
    this.go(
      (function* () {
        yield 0.42;
        s.n.position.y = 0;
        go.au.play('clang', { v: 0.8, rate: 0.8 + i * 0.08 });
        go.au.note('bar', i, { v: 0.9 });
        c.pluck(i, 1.4);
        c.kick((i - 2) * 0.05, 0.03);
        go.S.shake = 0.35;
        go.fx.burst(c.at(i, 0.1), 18, '#ffc25a', 1.4, 2.2);
      })(),
    );
  }
  // everything else closes by itself, and faster than you would like
  *close() {
    const c = this.cage;
    for (let k = 0; k < 13; k++) {
      const n = c.more[k < 7 ? k * 2 : 25 - k * 2] ?? c.more[k];
      n.visible = true;
      n.position.y = 5;
      this.ease(
        0.16,
        e => (n.position.y = 5 * (1 - e)),
        e => e * e,
      );
      yield Math.max(0.045, 0.16 - k * 0.011);
      this.au.play('clang', { v: 0.34 + k * 0.02, rate: 0.9 + k * 0.05 });
      this.S.shake = Math.min(0.5, 0.15 + k * 0.03);
      if (k === 3) {
        this.bird.hop(0.1);
        this.bird.yawT = 0.6;
      }
      if (k === 8) this.bird.yawT = -0.85;
    }
    yield 0.1;
    c.perch.visible = true;
    const b = this.bird,
      y0 = b.root.position.y;
    b.hop(0.3);
    this.ease(0.3, e => (b.root.position.y = y0 + (0.62 + 0.46 - y0) * e));
    yield 0.22;
    c.dome.visible = true;
    c.dome.position.y = 4;
    this.ease(
      0.34,
      e => (c.dome.position.y = 4 * (1 - e)),
      e => e * e * e,
    );
    yield 0.34;
    this.au.play('latch');
    this.au.play('clang', { v: 1, rate: 0.62 });
    this.S.shake = 0.8;
    c.kick(0.1, 0.05);
    c.whole();
    for (let i = 0; i < 5; i++) this.fx.burst(V((i - 2) * 0.6, 3.2, 0.4), 8, '#ffd27a', 1.6, 2);
    this.bird.hop(0.05);
  }
  *run() {
    const { ui, G, bird } = this;
    yield 0.6;
    yield* ui.say('h1');
    yield* ui.say('h2');
    let n = 0;
    for (const b of G.content.bars) {
      const i = b.s - 1;
      this.hum(i);
      this.go5(i);
      if (!n) {
        ui.hint('h3');
      }
      this.canSing = true;
      this.notes.length = 0;
      let w = 0;
      for (;;) {
        if (this.notes.length) {
          const k = this.notes.shift();
          if (k === i) break;
          this.au.play('no', { v: 0.5 });
          w = 3.2;
        }
        w += G.dt;
        if (w > 4.2) {
          w = 0;
          this.hum(i);
        }
        yield null;
      }
      this.canSing = false;
      this.go5(-1);
      ui.hint(null);
      bird.lookAt(0, 0.5);
      bird.hop(0.08);
      yield 0.3;
      this.drop(i);
      yield 0.55;
      // one thing after the other: what they are making, and what it cost them
      if (!n) yield* ui.say('h4');
      const t = ui.tag(`<b>${ui.L(b.t)}</b><span>${ui.L(b.q)}</span>`, () => this.cage.at(i, 2.72), 'price', { ay: 1 });
      bird.yawT = i > 2 ? -0.35 : -1.35;
      yield* this.read(ui.L(b.t).length + ui.L(b.q).length);
      if (n === 4) yield 0.5;
      t.off();
      bird.yawT = -0.85;
      n++;
    }
    bird.lookAt(0.9, 0.15);
    yield* ui.say('h5');
    // sung in one go, every note brings back what it was made of
    const paid = [];
    const price = i => {
      const b = G.content.bars.find(b => b.s === i + 1),
        d = i - 2;
      paid.push(
        ui.tag(`<b>${ui.L(b.t)}</b>`, () => this.cage.at(i, 1.6 - Math.abs(d) * 0.42), 'price', { ax: 0.5 - Math.sign(d) * 0.58 }),
      );
    };
    yield* this.learn(G.content.songs.home, {
      voice: 'mum',
      pan: 0.5,
      on: i => this.fx.pulse(V(6.5, 2.2, 2.5), '#ff9f6a', 1.1, 9, 8.5, 0.5),
      gap: 0.5,
      rit: true,
      help: true,
      good: (k, a) => price(a[k - 1] - 1),
    });
    yield 1.6;
    ui.staffOff();
    this.numbers(false);
    this.au.all(0.25);
    paid.forEach(t => t.off());
    this.alone = true;
    yield* this.close();
    yield 0.9;
    this.S.to(0.4, 2.2, 8.6, 0.15, 1.72, 0, 30, 0.8);
    yield* ui.say('h6');
    yield* ui.say('h7');
    yield 0.5;
    this.au.play('latch', { rate: 0.8 });
    this.S.shake = 0.3;
    bird.hop(0.08);
    const y = CTOP;
    this.ease(
      2.2,
      k => {
        this.cage.piv.position.y = y + k * 6.5;
      },
      k => k * k,
    );
    this.cage.kick(0.12);
    yield 1.2;
  }
}
