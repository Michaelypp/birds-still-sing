// 3. Every line you learn, the machine learns too: in two days, in one hearing, before you finish, before you begin.
import { V, Geo, at, mat, mesh, node, rad, ss, lerp, clamp, Rng } from './engine.js';
import { Chapter } from './chapter.js';
import { Cage, Parrot, Hall, Heron, NOTE, PERCH, MINT } from './actors.js';
export class Classroom extends Chapter {
  build() {
    const { S, R } = this;
    this.day = 1;
    this.mood(0);
    S.bloom = 0.7;
    S.vig = 0.5;
    S.shSize = 9;
    S.shAt.set(1, 1, 0);
    S.drift = 0.09;
    const g = new Geo(),
      seats = [],
      W = '#6b4a33',
      W2 = '#84603f';
    g.box(60, 0.2, 14, '#4b3a30', at(0, -2.4, 0), 0.01);
    g.box(13.5, 0.28, 3.6, W2, at(1.2, -0.26, 0), 0.06);
    g.box(13.0, 2.0, 0.3, W, at(1.2, -1.35, 1.2), 0.04);
    for (let r = 0; r < 8; r++) {
      const z = -5.6 - r * 3.1,
        y = -1.2 + r * 1.32;
      g.box(50, 3, 3.1, r % 2 ? '#51403a' : '#4a3a35', at(0, y - 2.0, z - 0.2), 0.02);
      g.box(44, 0.2, 1.7, W2, at(0, y + 0.02, z), 0.05);
      g.box(44, 0.9, 0.16, W, at(0, y - 0.45, z + 0.75), 0.03);
      const n = 9 + r;
      for (let i = 0; i < n; i++) {
        const x = (i - (n - 1) / 2) * 2.75 + (r % 2 ? 0.4 : 1.1);
        seats.push({ m: at(x, y + 0.19, z, 0, 0, 0, 0.6) });
      }
    }
    g.box(70, 30, 0.4, '#8d8a7c', at(0, 9, -32), 0.01);
    for (let i = -4; i <= 4; i++) {
      g.box(3.1, 11.5, 0.3, '#5d5a50', at(i * 6.2, 12.6, -31.7), 0.05);
    }
    g.box(1.6, 2.7, 1.1, W, at(-4.3, -1.05, 0.6), 0.06);
    g.box(1.9, 0.16, 1.4, W2, at(-4.3, 0.36, 0.6, 0.22), 0.04);
    g.box(0.62, 0.07, 0.8, '#f3ead2', at(-4.3, 0.5, 0.6, 0.22), 0.02);
    mesh(R, g, mat({ spec: 0.15, gloss: 16 }));
    const w = new Geo();
    for (let i = -4; i <= 4; i++) for (let j = 0; j < 4; j++) w.plane(2.6, 2.55, '#fff6dc', at(i * 6.2, 8.2 + j * 2.8, -31.5), 1);
    this.win = mat({ glow: 1.5 });
    mesh(R, w, this.win, { shadow: false });
    this.hall = this.obj(new Hall(R, seats, { bob: 0.03 }));
    this.order = seats.map((_, i) => i).sort((a, b) => ((a * 7919) % 104729) - ((b * 7919) % 104729));
    this.cageAndBird({ yaw: -1.0 });
    this.heron = this.obj(new Heron(R));
    this.heron.root.position.set(-5.9, -1.35, -1.0);
    this.heron.root.scale.setScalar(1.45);
    this.pn = node(R, 11, 0, 0.1);
    this.pcage = this.obj(new Cage(this.pn, { mat: { tint: '#c9d6dc' } }));
    this.par = this.obj(new Parrot(this.pcage.root, 1, { s: 0.95 }));
    this.par.root.position.set(0, PERCH + 0.56, 0);
    this.par.yaw = this.par.yawT = -2.5;
    this.prof2 = this.obj(new Parrot(R, 4, { s: 1.5 }));
    this.prof2.root.position.set(-4.3, 2.0, 0.3);
    this.prof2.root.visible = false;
    this.prof2.yaw = this.prof2.yawT = -0.4;
    S.cut(0.9, 2.7, 14.2, 0.75, 1.95, 0, 32);
    this.au.start(this.G.content.music.class);
    this.sung = 0;
    this.ring = 13;
    this.wk = this.ui.add('stat', '');
    this.wk.style.cssText = 'left:4%;top:5%';
    this.week(1);
    this.pops = [];
    this.soft = true;
  }
  // who hears you hum: nobody but the class (0) until the machine is there. 1.0 repeats it, 2.0 finishes it for you, 3 and 4 hand it in after your first note. 5.0 has no use for it
  get pupil() {
    return this.pn.position.x > 8 ? 0 : this.par.v;
  }
  get reply() {
    return [0.45, 0.8, 0.22][this.pupil] ?? 0.6;
  }
  noticed(i) {
    const v = this.pupil;
    if (!v) this.heron.talk();
    if ((v === 3 || v === 4) && !(this.t < this.done)) {
      this.done = this.t + 2.2;
      this.go(this.handIn(i));
    }
  }
  *answer(a) {
    const v = this.pupil,
      x = a[a.length - 1];
    if (!v)
      for (const i of a) {
        if (!this.murmurs) return;
        this.au.note('flock', i, { v: 0.34, pan: i % 2 ? 0.35 : -0.3 });
        this.hall.hopAll(0.3);
        this.fx.pulse(V(-3 + i * 1.6, 1.2, -8), NOTE[i], 0.4, 9, 13, 0.5);
        yield 0.3;
      }
    else if (v === 1) {
      // it is still learning: the last note is a little off, until you have taught it
      for (let k = 0; k < a.length; k++) {
        if (!this.murmurs) return;
        const off = k === a.length - 1 && !this.taught;
        this.psing(off ? (a[k] + 1) % 5 : a[k], 'toy', { v: 0.5, k: 0.6 });
        if (off) this.par.tiltT = 0.35;
        yield 0.36;
      }
      yield 0.5;
      if (!this.taught) this.par.tiltT = 0;
    } else if (v === 2)
      for (const i of [x + 1, x + 4, x > 2 ? 0 : 4]) {
        if (!this.murmurs) return;
        this.psing(i % 5, 'toy', { v: 0.5, k: 0.6, h: true });
        yield 0.15;
      }
  }
  *handIn(i) {
    yield 0.06;
    for (const d of [0, 2, 1, 3, 0]) {
      if (!this.murmurs) return;
      this.psing((i + d) % 5, 'perfect', { v: 0.45, k: 0.6 });
      yield 0.07;
    }
    const e = this.aplus(false, 0.42 + Math.random() * 0.1, 0.3 + Math.random() * 0.08);
    yield 1.3;
    e.remove();
  }
  mood(k) {
    const { S } = this;
    S.skyc('#1d2326', '#30383a', '#141718');
    S.sun([-0.62, 0.62, 0.5], '#ffe2b4', lerp(2.5, 0.22, k), 0.9);
    S.amb('#8fa0a4', '#5b4a3c', lerp(0.95, 0.22, k));
    S.fog('#97a39f', 16, 62, lerp(0.62, 0.3, k));
    if (k > 0.5) S.fog('#1a2a2e', 16, 62, 0.75);
    S.light(0, 0, 3.8, 6, 13, '#ffe9c8', lerp(0.75, 0.35, k));
    S.light(1, 4.6, 2.0, 1.6, 7, MINT, lerp(0, 0.5, k));
    S.light(2, 0, 9, -14, 34, '#9ff5e2', lerp(0, 0.55, k));
    if (this.win) this.win.uniforms.uGlow.value = lerp(1.5, 0.12, k);
  }
  week(n) {
    this.wk.innerHTML = `<b>${this.ui.T('c_w', { n })}</b>`;
  }
  sing(i, v) {
    super.sing(i, v);
    this.sung++;
  }
  pm() {
    return this.par.root.localToWorld(V(0.3, 0.5, 0));
  }
  psing(i, voice = 'toy', o = {}) {
    this.par.sing(i);
    this.au.note(voice, i, { v: o.v ?? 0.8, pan: 0.45, o: o.o ?? 0 });
    if (o.h) {
      this.au.note(voice, (i + 2) % 5, { v: 0.4, pan: 0.5, o: i >= 3 ? 1 : 0 });
      this.au.note('low', i % 5, { v: 0.5 });
    }
    this.fx.pulse(this.pm(), MINT, o.k ?? 1.0, 9, 9, 0.3);
    this.pcage.pluck(i, 0.6);
  }
  seeds(x, n = 18) {
    for (let i = 0; i < n; i++)
      this.fx.spark(
        x + (Math.random() - 0.5) * 1.6,
        4.6 + Math.random() * 1.6,
        0.4 + Math.random(),
        0,
        -0.4,
        0,
        0.06,
        '#ffcf6a',
        1.4,
        1.5,
        { g: 5, drag: 0.2, floor: 0.1 },
      );
    this.au.play('seed', { v: 0.8, pan: x * 0.1 });
  }
  turn(n) {
    while (n-- > 0 && this.order.length) this.hall.turn(this.order.pop());
    this.au.layer('class', 0.09 * this.birds());
  }
  birds() {
    return this.hall.left() / this.hall.n;
  }
  // the rows behind sing the phrase after you, in two voices. The more seats are taken by machines, the more it is they who sing
  *chorus(a, o = {}) {
    const b = this.birds(),
      v = o.v ?? 1,
      g = o.gap ?? 0.32;
    for (let k = 0; k < a.length; k++) {
      const i = a[k] - 1,
        h = (i + 2) % 5,
        up = i >= 3 ? 1 : 0;
      if (b > 0.05) {
        const q = v * Math.sqrt(b);
        this.au.note('flock', i, { v: 0.85 * q, pan: -0.25 });
        this.au.note('flock', h, { v: 0.42 * q, pan: 0.3, o: up });
      }
      if (b < 0.95) {
        const q = v * (1 - b);
        this.au.note('perfect', i, { v: 0.45 * q, pan: 0.3 });
        this.au.note('perfect', h, { v: 0.25 * q, pan: -0.3, o: up });
      }
      this.hall.hopAll(0.62 * v);
      this.fx.pulse(
        V(lerp(-7, 7, a.length > 1 ? k / (a.length - 1) : 0.5), 1.2, -8),
        b > 0.5 ? NOTE[i] : MINT,
        0.75 * v,
        15,
        15,
        0.5,
      );
      yield g * (k === a.length - 1 ? 2 : 1);
    }
  }
  aplus(big, x = big ? 0.5 : 0.08 + Math.random() * 0.84, y = big ? 0.3 : 0.1 + Math.random() * 0.62) {
    const u = this.ui,
      e = u.add('pop', 'A+');
    e.style.cssText = `left:${x * 100}%;top:${y * 100}%;transform:translate(-50%,-50%) rotate(${(Math.random() - 0.5) * 34}deg) scale(${big ? 2.1 : 0.8 + Math.random() * 0.7});opacity:.92`;
    this.pops.push(e);
    if (this.pops.length > 60) this.pops.shift().remove();
    this.au.play('stamp', { v: 0.55, rate: 0.95 + Math.random() * 0.1 });
    return e;
  }
  drop() {
    this.pops.forEach(p => p.remove());
    this.pops = [];
  }
  // the machine fills in what is left
  *finish(a, k, gap) {
    for (; k < a.length; k++) {
      this.psing(a[k] - 1, 'perfect', { h: true, v: 0.7, k: 0.9 });
      this.ui.lit(k, MINT, '#06322a');
      yield gap;
    }
  }
  *run() {
    const { ui, G, bird, par, heron } = this,
      so = G.content.songs,
      prof = () => heron.head.localToWorld(V(0.1, 0.35, 0)),
      px = () => par.root.localToWorld(V(0, 0.95, 0)),
      T = {
        voice: 'reed',
        pan: -0.5,
        on: () => {
          heron.talk();
          this.fx.pulse(prof(), '#cfe3ea', 0.9, 9, 9, 0.4);
        },
      },
      say = k => ui.talk(prof, k, 'b', { on: () => heron.talk() }),
      ps = (k, o) => ui.talk(px, k, 'm', { on: () => par.talk(), ...o });
    // week one
    yield 0.5;
    bird.lookAt(0.8, 0.3);
    yield* say('c1');
    yield* this.learn(so.week1, { ...T, help: true });
    yield 0.2;
    ui.staffOff();
    this.seeds(0);
    bird.hop(0.18);
    yield 0.25;
    yield* this.chorus(so.week1, { v: 0.8 });
    yield 0.2;
    yield* ui.say('c2');
    this.ease(1.3, k => (this.pn.position.x = lerp(11, 4.7, k)));
    this.au.play('swish', { v: 0.55 });
    yield* say('c3');
    bird.yawT = -0.35;
    bird.lookAt(-0.4, 0);
    par.hop();
    yield* ps('c4');
    yield 0.3;
    ui.staff(so.week1);
    yield 0.3;
    for (const [i, k] of [
      [so.week1[0] - 1, 0],
      [so.week1[1] - 1, 1],
      [1, 2],
    ]) {
      this.psing(i);
      if (k < 2) ui.lit(k, MINT, '#06322a');
      else {
        ui.bad();
        this.au.play('no', { v: 0.6 });
      }
      yield 0.55;
    }
    this.hall.hopAll(0.5);
    for (const [q, w] of [
      [4, 0],
      [3, 0.13],
      [3, 0.26],
    ])
      this.au.note('flock', q, { v: 0.4, at: w, o: 1 });
    par.tiltT = 0.35;
    yield 0.5;
    yield* ps('c5');
    yield* ps('c6');
    par.tiltT = 0.2;
    yield* this.learn(so.week1, {
      demo: false,
      help: true,
      good: () => {
        par.talk();
        par.tiltT = -par.tiltT;
      },
    });
    yield 0.5;
    par.tiltT = 0;
    ui.unlit();
    for (let k = 0; k < so.week1.length; k++) {
      this.psing(so.week1[k] - 1);
      ui.lit(k, MINT, '#06322a');
      yield 0.42;
    }
    par.hop();
    yield 0.15;
    ui.staffOff();
    yield* this.chorus(so.week1);
    this.taught = true;
    yield* ps('c7');
    yield* ui.say('c8');
    // week two
    yield* this.next(2);
    yield* this.learn(so.week2, T);
    yield 0.25;
    bird.hop(0.12);
    ui.unlit();
    for (let k = 0; k < so.week2.length; k++) {
      this.psing(so.week2[k] - 1, 'toy', { h: true, o: 0 });
      ui.lit(k, MINT, '#06322a');
      yield 0.19;
    }
    this.seeds(4.7, 26);
    bird.lookAt(-0.6, 0.1);
    yield 0.2;
    ui.staffOff();
    yield* this.chorus(so.week2, { v: 1.15, gap: 0.26 });
    yield* ui.say('c9');
    yield* ui.say('c10');
    // week three: two point zero
    yield* this.next(3, () => {
      par.set(2);
      this.turn(14);
    });
    yield* ps('c11');
    yield* this.learn(so.week3, { ...T, stopAt: 3 });
    this.canSing = false;
    yield* this.finish(so.week3, 3, 0.11);
    this.aplus(true);
    this.seeds(4.7, 30);
    bird.shy = 0.4;
    yield 0.2;
    yield* this.chorus(so.week3, { v: 1.15, gap: 0.22 });
    yield 0.2;
    ui.staffOff();
    this.drop();
    yield* ui.say('c12');
    bird.shy = 0;
    // week four: due in three seconds
    yield* this.next(4, () => {
      par.set(3);
      this.turn(22);
    });
    yield* say('c13');
    let lim = G.num.deadline,
      won = 0;
    while (won < 2) {
      const ok = yield* this.timed(so.week4, lim);
      if (!ok) break;
      won++;
      lim -= 0.9;
      yield 0.4;
    }
    this.wantsTab = true;
    const sung0 = this.sung;
    let tabs = 0,
      wk = 5;
    const N = G.num.tabs;
    while (tabs < N) {
      this.week(wk);
      const a = this.vary(so.week4, tabs);
      ui.staff(a);
      ui.hintE.innerHTML = '<span>' + ui.keys('Tab') + ' ' + ui.T('c14') + '</span>';
      ui.hintE.classList.add('on', 'beat');
      this.inp.hits.delete('tab');
      let t = 0;
      while (!this.inp.took('tab') && !this.inp.used('click')) {
        t += G.dt;
        yield null;
      }
      this.au.play('tab');
      tabs++;
      ui.hint(null);
      yield* this.finish(a, 0, Math.max(0.014, 0.05 - tabs * 0.005));
      this.aplus(tabs === 1);
      this.turn(6 + tabs * 2);
      this.au.layer('machine', 0.05 + tabs * 0.022);
      this.au.bpm = 104 + tabs * 7;
      this.mood((tabs / N) * 0.55);
      wk++;
      if (tabs === 1) {
        yield 0.3;
        ui.staffOff();
        this.busy = 's_play';
        yield* ui.say('c15');
        this.busy = null;
      } else yield 0.12;
    }
    // from here on it presses the key itself
    par.set(4);
    this.heron.root.visible = false;
    this.prof2.root.visible = true;
    ui.staffOff();
    this.wantsTab = false;
    yield* ps('c16', { hold: 1.3 });
    let gap = 0.42;
    for (let k = 0; k < 16; k++) {
      this.week(wk++);
      ui.staff(this.vary(so.week4, k + 9));
      ui.hintE.innerHTML = '<span>' + ui.keys('Tab') + ' ' + ui.T('c14') + '</span>';
      ui.hintE.classList.add('on');
      yield gap * 0.3;
      this.au.play('tab');
      for (let i = 0; i < 12; i++) ui.lit(i, MINT, '#06322a');
      const i = (k * 2) % 5;
      this.psing(i, 'perfect', { h: true, v: 0.5 });
      this.aplus();
      this.turn(9);
      this.mood(0.55 + (k / 16) * 0.45);
      this.au.bpm = 160 + k * 8;
      yield gap * 0.7;
      gap = Math.max(0.07, gap * 0.82);
    }
    this.turn(999);
    ui.hint(null);
    ui.staffOff();
    this.au.start(null);
    this.mood(1);
    this.drop();
    par.set(5);
    this.prof2.set(5);
    yield 1.2;
    const c = ui.add('stat sung', ui.T('c_sung', { n: `<b>${this.sung - sung0}</b>` }));
    c.style.cssText = 'left:50%;top:9%;translate:-50% 0;text-align:center';
    yield 1.8;
    c.remove();
    yield* ui.say('c17');
    yield* ui.say('c18');
    this.S.to(0.2, 2.0, 7.4, 0.1, 1.6, 0, 32, 0.9);
    this.recent = [];
    yield* ui.say('c19');
    // no dots, no keys to follow: do you remember? Whoever hums it before being asked does
    const had = this.begun(so.week1);
    let ok = had === so.week1.length;
    for (let n = 0; n < 2 && !ok; n++) {
      ui.staff(so.week1, { blind: true });
      this.canSing = true;
      this.want = -1;
      this.recalling = so.week1;
      this.notes.length = 0;
      const got = n ? [] : so.week1.slice(0, had);
      got.forEach((_, i) => ui.lit(i, '#ffc65a', '#3a2008'));
      let t = 0;
      while (got.length < so.week1.length && t < 14) {
        t += G.dt;
        if (this.notes.length) {
          t = 0;
          got.push(this.notes.shift() + 1);
          ui.lit(got.length - 1, '#ffc65a', '#3a2008');
        }
        yield null;
      }
      this.canSing = false;
      ok = got.join() === so.week1.join();
      yield 0.6;
      if (!ok) {
        ui.bad();
        this.au.play('no', { v: 0.5 });
        yield 0.7;
      }
      if (!got.length) break;
    }
    this.recalling = null;
    ui.staffOff();
    G.save.recall = ok;
    G.store();
    if (ok) {
      this.fx.burst(bird.mouth(), 22, '#ffcf6a', 1.4, 1.6);
      bird.hop(0.1);
    }
    yield* ui.say(ok ? 'c20' : 'c21');
    yield 0.5;
  }
  vary(a, k) {
    return a.map((v, i) => ((v - 1 + ((k * 3 + i * k) % 5)) % 5) + 1);
  }
  *next(n, mid) {
    this.canSing = false;
    const S = this.S,
      e = S.expo;
    this.ease(0.35, k => (S.expo = lerp(e, 0, k)));
    yield 0.4;
    this.week(n);
    this.au.play('tick', { v: 0.8 });
    mid && mid();
    this.bird.yawT = -1.0;
    this.bird.lookAt(0.4, 0.2);
    yield 0.25;
    this.ease(0.5, k => (S.expo = lerp(0, 1, k)));
    yield 0.5;
  }
  *timed(a, lim) {
    const { ui, G } = this;
    ui.staff(a);
    const b = ui.add('', '');
    b.style.cssText = `position:absolute;left:50%;top:29%;width:calc(var(--u)*360);height:calc(var(--u)*7);translate:-50% 0;background:#0006;border-radius:9px;overflow:hidden`;
    b.innerHTML = '<i style="display:block;height:100%;background:#ffc65a;transform-origin:left"></i>';
    const f = b.firstChild;
    this.canSing = true;
    this.notes.length = 0;
    let k = 0,
      t = 0;
    while (t < lim && k < a.length) {
      t += G.dt;
      f.style.transform = `scaleX(${1 - t / lim})`;
      if (t > lim * 0.6) f.style.background = '#ff6a45';
      this.want = -1;
      if (this.notes.length) {
        if (this.notes.shift() === a[k] - 1) {
          ui.lit(k++);
        } else {
          ui.bad();
          this.au.play('no', { v: 0.4 });
        }
      }
      yield null;
    }
    this.canSing = false;
    b.remove();
    if (k >= a.length) {
      this.aplus(true);
      this.seeds(0);
      yield 0.9;
      this.drop();
      ui.staffOff();
      return true;
    }
    this.au.play('no', { v: 0.9, rate: 0.8 });
    ui.bad();
    const e = ui.add('pop', ui.T('c_late'));
    e.style.cssText = 'left:50%;top:34%;translate:-50% 0;font-size:calc(var(--u)*34)';
    yield 1.3;
    e.remove();
    ui.staffOff();
    return false;
  }
}
