// What all chapters share: somebody sings, somebody listens, somebody has to sing it back.
import { V, clamp, lerp, ss, node } from './engine.js';
import { Canary, Cage, NOTE, PERCH } from './actors.js';
export class Chapter {
  constructor(G) {
    this.G = G;
    this.S = G.stage;
    this.R = G.stage.root;
    this.fx = G.fx;
    this.au = G.audio;
    this.ui = G.ui;
    this.inp = G.input;
    this.objs = [];
    this.notes = [];
    this.canSing = false;
    this.nums = [];
    this.t = 0;
    this.jobs = [];
    this.tune = [];
    this.recent = [];
    this.rest = this.humT = 0;
  }
  // may the pointer pluck the bars? Not while the game waits for one key: then every tap is that key
  get plucks() {
    return this.canSing && !this.waiting;
  }
  build() {}
  *run() {}
  tick(dt, t) {}
  end() {}
  // whose turn it is, for the small sign in the corner (the texts are called s_... in content.json)
  state() {
    if (this.busy != null) return this.busy;
    return this.ui.choosing
      ? 's_pick'
      : this.recording
        ? 's_stop'
        : this.hearing
          ? 's_hear'
          : this.canSing
            ? 's_sing'
            : this.wantsTab || this.waiting || this.G.free
              ? 's_act'
              : 's_play';
  }
  // In the first five chapters (soft) the bird may hum to itself while the story goes on. Nothing changes by it, but somebody may hear it
  get murmurs() {
    if (!this.soft || !(this.G.num.hum > 0) || this.ui.carding) return false;
    const k = this.state();
    return k === 's_play' || (k === 's_act' && !this.wantsTab);
  }
  murmur(i) {
    const c = this.cage;
    this.bird.sing(i, 0.2);
    this.au.note('bird', i, { v: this.G.num.hum });
    c.wob[i] = Math.max(c.wob[i], 0.018);
    c.strings[i].hit = Math.max(c.strings[i].hit ?? 0, 0.35);
    this.puff(this.bird.mouth(), i, 1);
    if (this.ui.hintK === 'hum') this.ui.hint(null);
    this.humT = 1.6;
    this.tune = [...this.tune.slice(-3), i];
    this.recent = [...this.recent.slice(-7), i + 1];
    this.rest = 0;
    this.noticed(i);
  }
  // somebody notices every note at once, or answers the last four when it has been still for a moment (reply)
  noticed(i) {}
  *answer(a) {}
  get reply() {
    return 0.6;
  }
  // how many notes of a phrase have been hummed already, before anybody asked for it: all of them, or the first ones a moment ago
  begun(a) {
    for (let k = Math.min(a.length, this.recent.length); k > 0; k--)
      if (this.recent.slice(-k).join() === a.slice(0, k).join() && (k === a.length || this.rest < 0.8)) return k;
    return 0;
  }
  // a note at the wrong moment: the beak opens and nothing comes out
  mute(i) {
    if (this.murmurs) return this.murmur(i);
    this.bird?.sing(i, 0.14);
    this.au.play('mute', { v: 0.8 });
    this.ui.nudge();
  }
  obj(o) {
    this.objs.push(o);
    return o;
  }
  // something that goes on by itself beside the story
  go(f) {
    this.jobs.push(this.G.co(f));
  }
  ease(d, f, e = k => k * k * (3 - 2 * k)) {
    const s = this;
    this.go(
      (function* () {
        let t = 0;
        while (t < d) {
          t += s.G.dt;
          f(e(Math.min(1, t / d)));
          yield null;
        }
      })(),
    );
  }
  update(dt, t) {
    this.t += dt;
    this.humT = Math.max(0, this.humT - dt);
    this.rest += dt;
    if (this.tune.length && this.rest > this.reply) {
      if (this.murmurs) this.go(this.answer(this.tune));
      this.tune = [];
    }
    this.tick(dt, t);
    for (const j of this.jobs) j.step(dt);
    this.jobs = this.jobs.filter(j => !j.done);
    for (const o of this.objs) o.update(dt, t);
  }
  cageAndBird(o = {}) {
    this.cage = this.obj(new Cage(o.parent ?? this.R, o.cage));
    this.bird = this.obj(new Canary(this.cage.root, { yaw: o.yaw ?? -0.8, s: o.s ?? 1 }));
    this.bird.root.position.set(o.x ?? 0, PERCH + 0.53, 0);
  }
  numbers(on = true) {
    this.nums.forEach(n => n.off());
    this.nums = [];
    if (on)
      for (let i = 0; i < 5; i++)
        this.nums.push(
          this.ui.tag(
            this.ui.nn(i),
            () => this.cage.strings[i].n.parent.localToWorld(V(this.cage.strings[i].x, -0.09, this.cage.strings[i].z + 0.16)),
            'num',
          ),
        );
  }
  go5(i) {
    if (i >= 0) this.want = i;
    this.nums.forEach((n, k) => n.el.classList.toggle('go', k === i));
    if (this.cage) this.cage.strings.forEach((s, k) => (s.lit = k === i ? 0.8 : 0));
    this.ui.next(i);
  }
  onNote(i) {
    if (!this.canSing) return;
    this.sing(i);
    this.notes.push(i);
  }
  sing(i, v = 1) {
    const b = this.bird;
    b.sing(i);
    this.au.note('bird', i, { v: 0.8 * v });
    if (this.cage) {
      this.cage.pluck(i, v);
      this.au.note('bar', i, { v: 0.26 * v });
      this.cage.kick((i - 2) * 0.012);
    }
    const p = b.mouth();
    this.fx.pulse(p, NOTE[i], 1.5 * v, this.ring ?? 8, 7.5, 0.32);
    this.puff(p, i);
  }
  puff(p, i, n = 5) {
    for (let k = 0; k < n; k++)
      this.fx.spark(
        p.x,
        p.y,
        p.z,
        0.5 + Math.random() * 0.8,
        0.4 + Math.random() * 0.7,
        (Math.random() - 0.5) * 0.8,
        0.05 + Math.random() * 0.04,
        NOTE[i],
        1.3,
        0.9,
        { drag: 1.4 },
      );
  }
  // time to look at something with n letters. A key or a click hurries it
  *read(n) {
    const T = this.ui.stay(this.G.lang ? 1.0 + n * 0.05 : 0.9 + n * 0.12, true);
    let t = 0;
    while (t < T && !this.ui.skip()) {
      t += this.G.dt;
      yield null;
    }
  }
  // wait for the key
  *press(k) {
    const { ui } = this;
    ui.hint(k, { beat: 1 });
    this.waiting = true;
    yield null;
    while (!ui.skip()) yield null;
    this.waiting = false;
    ui.hint(null);
  }
  // big words over the whole picture
  *big(html, sec, cls = '') {
    const e = this.ui.add('finale ' + cls, html);
    yield 0.05;
    e.classList.add('on');
    let t = 0;
    while (t < sec) {
      t += this.G.dt;
      if (t > 1.2 && this.ui.skip()) break;
      yield null;
    }
    e.classList.remove('on');
    yield 1.3;
    e.remove();
  }
  // a teacher sings the phrase
  *demo(a, o = {}) {
    this.hearing = true;
    const voice = o.voice ?? 'reed',
      gap = o.gap ?? 0.44;
    for (let k = 0; k < a.length; k++) {
      const i = a[k] - 1;
      this.au.note(voice, i, { v: o.v ?? 0.8, o: o.o ?? 0, pan: o.pan ?? 0 });
      o.on && o.on(i, k);
      this.ui.flash(k);
      if (this.cage && o.ghost !== false) this.cage.strings[i].hit = 0.7;
      yield gap * (o.rit && k === a.length - 1 ? 1.5 : 1);
    }
    this.hearing = false;
  }
  // the player sings it back. Wrong notes do not move on; after three of them, or when asked for, the phrase is sung again
  *learn(a, o = {}) {
    const again = o.demo !== false;
    this.ui.staff(a, { ...o, again });
    yield 0.15;
    if (again) {
      this.canSing = false;
      yield* this.demo(a, o);
    }
    this.canSing = true;
    this.notes.length = 0;
    let k = 0,
      bad = 0,
      idle = 0;
    const show = () => this.go5(o.help || bad > 0 || idle > 5 ? a[k] - 1 : -1);
    show();
    while (k < a.length) {
      this.want = a[k] - 1;
      if (this.inp.took('hear') && again) {
        this.canSing = false;
        yield* this.demo(a, o);
        this.canSing = true;
        this.notes.length = 0;
        idle = 0;
        show();
        continue;
      }
      if (!this.notes.length) {
        idle += this.G.dt;
        if (idle > 5 && idle - this.G.dt <= 5) show();
        yield null;
        continue;
      }
      idle = 0;
      const n = this.notes.shift();
      if (n === a[k] - 1) {
        this.ui.lit(k);
        k++;
        bad = 0;
        o.good && o.good(k, a);
        if (o.stopAt && k >= o.stopAt) {
          this.go5(-1);
          return k;
        }
        if (k < a.length) show();
      } else {
        bad++;
        this.ui.miss(k, n + 1);
        this.ui.bad();
        this.au.play('no', { v: 0.6 });
        show();
        if (bad >= 3 && again) {
          bad = 1;
          this.canSing = false;
          yield 0.5;
          yield* this.demo(a, o);
          this.canSing = true;
          this.notes.length = 0;
          show();
        }
      }
    }
    this.go5(-1);
    this.want = -1;
    this.canSing = o.after ?? false;
    yield 0.1;
    this.ui.yes();
    yield 0.3;
    return k;
  }
}
