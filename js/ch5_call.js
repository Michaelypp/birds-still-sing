// 5. The call home. Whatever you say, the letters fall off until only "I'm fine" is left. The same thing happens to her.
import { V, MESH, Geo, at, mat, beamMat, mesh, node, set, lerp, clamp } from './engine.js';
import { Chapter } from './chapter.js';
import { Canary, MINT } from './actors.js';
export function glasses(b) {
  const gl = new Geo();
  for (const s of [1, -1]) gl.ring(0.092, 0.01, 24, 5, '#5a2c18', at(0.262, 0.2, 0.168 * s, 0, -s * 0.72, -Math.PI / 2));
  gl.tube(
    [
      [0.328, 0.205, 0.1],
      [0.35, 0.222, 0],
      [0.328, 0.205, -0.1],
    ],
    0.01,
    5,
    '#5a2c18',
  );
  mesh(b.head, gl, mat({}));
}
// the phone is a small lit room with mum in it
export function makePhone(ch, parent, x, y, z) {
  const p = node(parent, x, y, z),
    q = node(p);
  set(p, 'phone_body');
  const wm = set(q, 'phone_room', { shadow: false, glow: 0 }).material,
    mum = ch.obj(new Canary(q, { s: 0.98, yaw: -1.75, tint: '#fff0dc' }));
  mum.root.position.set(-0.05, 1.28, -0.72);
  mum.fade = mum.fadeT = 0.2;
  glasses(mum);
  const scr = mesh(p, new Geo().plane(2.15, 4.0, '#05070b', at(0, 2.06, 0.02)), mat({ spec: 2, gloss: 90 }));
  return { p, room: q, wm, mum, scr };
}
export class Call extends Chapter {
  build() {
    const { S, R } = this;
    S.skyc('#0a1326', '#172440', '#0a0f1c');
    S.amb('#3a5078', '#22243a', 0.95);
    S.sun([-0.55, 0.55, -0.55], '#8fb0ee', 1.05, 0.9);
    S.fog('#141f38', 18, 170, 0.92);
    S.clouds('#2c3d62', 0.55, 1.1, 0.48, 0.35, 0.0015);
    S.bloom = 0.9;
    S.vig = 0.62;
    S.shSize = 7;
    S.drift = 0.08;
    S.light(0, 1.0, 4.2, 6.5, 12, '#c9d8ff', 0.62);
    set(R, 'dorm');
    // a town by the sea. A wheel turns there, a light looks for ships, cars go home
    set(R, 'bay', { shadow: false });
    this.wheel = node(R, 4.6, 0.4, -46);
    set(this.wheel, 'bay_wheel', { shadow: false });
    this.water = beamMat();
    mesh(R, MESH.bay_light, this.water, { shadow: false, order: 40 });
    this.tower = this.fx.halo(-21.5, -0.4, -49.6, 2.4, '#fff0c0', 1.2);
    this.plane = [this.fx.halo(0, 0, 0, 0.34, '#ff5040', 1.6), this.fx.halo(0, 0, 0, 0.26, '#ffffff', 1.4)];
    this.cars = Array.from({ length: 9 }, (_, i) => ({
      x: i * 17,
      v: i % 3 ? 2.6 : -2.2,
      h: this.fx.halo(0, 0, 0, 0.32, i % 3 ? '#ff6a50' : '#ffe6b0', 1.1),
    }));
    const jk = node(R, 8.75, 5.05, -3.05); // it came along
    jk.rotation.z = 0.03;
    set(jk, 'jacket');
    this.cageAndBird({ yaw: -0.5 });
    this.bird.fade = this.bird.fadeT = 0.62;
    this.cage.root.position.x = 0;
    const ph = makePhone(this, R, 4.35, -0.08, 0.55);
    this.ph = ph.p;
    this.ph.rotation.y = -0.38;
    this.room = ph.room;
    this.wm = ph.wm;
    this.mum = ph.mum;
    this.scr = ph.scr;
    this.lit = 0;
    this.litT = 0;
    S.cut(1.7, 2.35, 13.2, 1.75, 1.72, 0, 31);
    this.buzz = 0;
    this.soft = true;
    this.talkT = 0;
  }
  // over the phone she hears it a second later, and only the end of it. When the screen is dark something else is listening
  noticed() {
    if (this.litT || this.waiting) return;
    this.fx.pulse(this.ph.localToWorld(V(0, 2.4, 0.2)), MINT, 0.5, 2.6, 5, 0.3);
    this.ear = 0.5;
  }
  get reply() {
    return 1.05;
  }
  *answer(a) {
    if (!this.litT || this.falling) return;
    this.mum.nod = 0.6;
    if (this.talkT > 0) return;
    const i = a[a.length - 1];
    this.mum.sing(i, 0.3);
    this.au.note('mum', i, { v: 0.5, pan: 0.4 });
    this.fx.pulse(this.mum.mouth(), '#ffb27a', 0.5, 5, 6, 0.35);
  }
  tick(dt, t) {
    const S = this.S;
    this.talkT -= dt;
    this.ear = Math.max(0, (this.ear ?? 0) - dt * 0.8);
    this.lit = lerp(this.lit, this.litT, Math.min(1, dt * 4));
    this.wheel.rotation.z = t * 0.07;
    this.water.uniforms.uK.value = 0.8 + 0.2 * Math.sin(t * 0.9);
    this.tower.k = Math.pow(Math.max(0, Math.sin(t * 0.8)), 24) * 1.6 + 0.06;
    const fl = (t * 0.9) % 90;
    this.plane.forEach((h, i) => {
      h.p.set(38 - fl * 0.95 + i * 0.5, 13.5 + fl * 0.05, -90);
      h.k = i ? (t % 1.3 < 0.08 ? 1 : 0) : t % 1.3 > 0.65 && t % 1.3 < 0.75 ? 1 : 0.25;
    });
    for (const c of this.cars) {
      const x = ((((c.x + c.v * t) % 150) + 150) % 150) - 62;
      c.h.p.set(x, -4.9, -52.2);
      c.h.k = x > -13 && x < 9 ? 0 : 1;
    }
    const l = this.lit;
    this.scr.visible = l < 0.5;
    this.room.visible = l >= 0.5;
    this.dim = lerp(this.dim ?? 0, this.dimT ?? 0, Math.min(1, dt * 3));
    const d = 1 - 0.72 * this.dim;
    this.wm.uniforms.uGlow.value = l * 1.6 * d;
    const w = this.ph.localToWorld(V(0, 2.6, 0.2));
    S.light(1, w.x, w.y, w.z, 9, '#ffbf70', l * 1.7 * d);
    const i = this.ph.localToWorld(V(0.1, 3.0, -0.7));
    S.light(2, i.x, i.y, i.z, 3.4, '#ffe2b0', l * 1.5 * (0.45 + 0.55 * d));
    const m = Math.max(this.mint ?? 0, this.ear);
    S.light(3, w.x, w.y - 0.4, w.z + 0.2, 9, MINT, m * 1.6);
    if (this.buzz > 0) {
      this.buzz -= dt;
      this.ph.rotation.z = Math.sin(t * 90) * 0.012;
      this.ph.position.x = 4.35 + Math.sin(t * 77) * 0.012;
    } else this.ph.rotation.z = 0;
  }
  mp() {
    return this.mum.root.localToWorld(V(0, 0.88, 0));
  }
  bp() {
    return this.bird.root.localToWorld(V(0.1, 1.0, 0));
  }
  says(k, o) {
    const on = () => {
      this.mum.sing(2, 0.12);
      this.talkT = 0.5;
    };
    return this.ui.talk(() => this.mp(), k, 'mum', { on, ...o });
  }
  // letters let go one after the other; the ones in [ ] stay and move together. The sentence stands on a dark cloud, so that it can be read in front of anything, and long enough to be read.
  // o.head: whose thought it is (then the cloud hangs over that head), o.read: seconds for a letter
  *crumble(src, x0, y0, W, color, o = {}) {
    const { ui, G } = this,
      u = ui.u,
      zh = G.lang === 0,
      { L, cloud, plain, fs, put } = ui.letters(src, x0, y0, W, color, o);
    this.falling = true;
    G.heard('t', src.replace(/[\[\]]/g, ''));
    {
      const hold = ui.stay(0.9 + plain.length * (o.read ?? (zh ? 0.055 : 0.024)), true);
      let w = 0;
      while (w < hold) {
        w += G.dt;
        if (w > 0.5 && ui.skip()) break;
        yield null;
      }
    }
    const go = L.filter(q => !q.keep && q.c !== ' '),
      ord = go.map((_, i) => i).sort((a, b) => ((a * 37) % 101) - ((b * 37) % 101));
    let n = 0,
      t = 0,
      live = true;
    const H = this.S.h;
    this.go(
      (function* () {
        while (live) {
          for (const q of go)
            if (q.on) {
              q.vy += 1500 * u * G.dt;
              q.x += q.vx * G.dt;
              q.y += q.vy * G.dt;
              q.a += q.va * G.dt;
              if (q.y > H - fs * 1.1 && q.vy > 0) {
                q.y = H - fs * 1.1;
                q.vy *= -0.28;
                q.vx *= 0.5;
                q.va *= 0.3;
              }
              put(q);
            }
          yield null;
        }
      })(),
    );
    while (n < ord.length || t < 2) {
      t += G.dt;
      while (n < ord.length && t > n * (1.5 / ord.length)) {
        const q = go[ord[n++]];
        q.on = true;
        q.vx = (Math.random() - 0.5) * 60 * u;
        q.vy = -60 * u * Math.random();
        q.va = (Math.random() - 0.5) * 7;
        if (n % 2) this.au.play('tick', { v: 0.5, rate: 0.7 + Math.random() * 0.5 });
      }
      yield null;
    }
    // what is left moves together
    const K = L.filter(q => q.keep),
      gap = zh ? 0 : 0.5 * u;
    let w = K.reduce((s, q) => s + q.w + gap, 0) + (zh ? 0 : fs * 0.22),
      x = x0 + W / 2 - w / 2;
    const y = K.reduce((s, q) => s + q.y, 0) / K.length;
    K.forEach((q, i) => {
      q.x1 = x;
      x += q.w + gap;
      if (!zh && i === 2) x += fs * 0.22;
      q.x0 = q.x;
      q.y0 = q.y;
      q.y1 = y;
      if (q.c === 'N') q.e.textContent = 'n';
    });
    let k = 0;
    while (k < 1) {
      k = Math.min(1, k + G.dt / 0.55);
      const e = k * k * (3 - 2 * k);
      for (const q of K) {
        q.x = lerp(q.x0, q.x1, e);
        q.y = lerp(q.y0, q.y1, e);
        put(q);
      }
      yield null;
    }
    yield 0.25;
    this.falling = false;
    const s = this;
    this.go(
      (function* () {
        let a = 1;
        cloud.classList.remove('on');
        while (a > 0) {
          a -= s.G.dt / 1.4;
          L.forEach(q => (q.e.style.opacity = Math.max(0, q.keep ? 1 - (1 - a) * 4 : a)));
          yield null;
        }
        live = false;
        L.forEach(q => q.e.remove());
        cloud.remove();
      })(),
    );
  }
  *tell(i) {
    const { ui, G, bird } = this,
      T = G.content.truths[i];
    ui.hint('m17');
    const n = yield* ui.choose(
      T.map(t => t[G.lang].replace(/[\[\]]/g, '')),
      (k, m) => [34, 64 + k * 12.5],
    );
    ui.hint(null);
    const q = ui.last;
    bird.shy = 0.5;
    bird.sing(1, 0.25);
    yield* this.crumble(T[n][G.lang], q.x - 60, q.y + 4, q.w + 120);
    bird.sing(2, 0.3);
    bird.shy = 0;
    yield* ui.talk(() => this.bp(), G.content.fine[G.lang], 'b', { raw: true, hold: 0.7 });
  }
  *run() {
    const { ui, G, bird, au } = this;
    yield 0.9;
    bird.sleep = 0.0;
    const tag = ui.tag('', () => this.ph.localToWorld(V(0, 2.4, 0.1)), 'sign');
    tag.el.style.color = '#ffe0b0';
    let t = 9,
      a = false;
    this.fx.halo(0, 0, 0, 0, '#000', 0);
    ui.hint('m_ans', { beat: 1 });
    this.waiting = true;
    while (!a) {
      t += G.dt;
      if (t > 1.7) {
        t = 0;
        this.buzz = 0.55;
        au.play('buzz', { v: 1, pan: 0.4 });
        this.lit = 0.4;
        tag.el.textContent = ui.T('m_ring');
        bird.yawT = -0.15;
        bird.lookAt(-0.3, 0.1);
      }
      a = this.inp.acted() || this.inp.took('enter');
      yield null;
    }
    this.waiting = false;
    ui.hint(null);
    tag.off();
    this.litT = 1;
    au.play('ding', { v: 0.5 });
    au.start(G.content.music.call);
    yield 0.8;
    yield* ui.say('m1');
    yield* this.says('m2');
    yield* ui.choose([ui.T('m2a')], () => [34, 68]);
    bird.sing(2, 0.25);
    yield* ui.talk(() => this.bp(), 'm2a', 'b', { hold: 0.5 });
    yield* this.says('m3');
    yield* this.tell(0);
    yield* this.says('m6');
    yield* this.says('m4');
    yield* this.tell(1);
    yield* this.says('m6');
    yield* this.says('m5');
    yield* this.tell(2);
    this.mum.lookAt(0, -0.4);
    yield 0.7;
    yield* this.says('m7');
    this.mum.lookAt(0, 0);
    yield* ui.choose([ui.T('m8')], () => [34, 68]);
    bird.sing(3, 0.25);
    yield* ui.talk(() => this.bp(), 'm8', 'b', { hold: 0.5 });
    this.mum.shy = 0.6;
    this.dimT = 1;
    const z = this.S.project(this.mp()),
      w = Math.min(560 * ui.u * (1 + (ui.cap - 1) * 0.6), this.S.w * 0.86),
      x = clamp(z.x - w / 2, 34 * ui.u, this.S.w - w - 34 * ui.u);
    yield 0.45;
    yield* this.crumble(G.content.momTruth[G.lang], x, 0, w, '#ffe6bd', { head: z, read: G.lang === 0 ? 0.115 : 0.046 });
    this.mum.shy = 0;
    this.dimT = 0;
    this.mum.sing(2, 0.3);
    yield* this.says(G.content.fine[G.lang], { raw: true, hold: 1.0 });
    yield 0.3;
    yield* ui.say('m9');
    this.recent = [];
    yield* this.says('m10');
    au.all(0.2);
    this.numbers(true);
    ui.hint('m11');
    this.canSing = true;
    this.notes.length = 0;
    // what was hummed while she was still asking counts as well
    const song = this.recent.slice(-5);
    let q = 0;
    this.recording = true;
    while (song.length < 8) {
      q += G.dt;
      if (this.notes.length) {
        song.push(this.notes.shift() + 1);
        q = 0;
        ui.hint(null);
        this.mum.nod = 0.6;
      }
      this.waited = song.length >= 3 ? clamp(q / 2.1) : 0;
      if (song.length >= 3 && q > 2.1) break;
      if (q > 16) break;
      yield null;
    }
    this.recording = false;
    this.waited = 0;
    yield 0.5;
    this.canSing = false;
    ui.hint(null);
    this.numbers(false);
    G.save.song = song.length >= 3 ? song : G.content.songs.default.slice();
    G.store();
    yield 0.5;
    for (const n of G.save.song.slice(-3)) {
      this.mum.sing(n - 1);
      au.note('mum', n - 1, { v: 0.8, pan: 0.4 });
      this.fx.pulse(this.mum.mouth(), '#ffb27a', 0.8, 7, 6, 0.35);
      yield 0.5;
    }
    yield 0.6;
    yield* this.says('m12');
    yield* ui.choose([ui.T('m13')], () => [34, 68]);
    yield* ui.talk(() => this.bp(), 'm13', 'b', { hold: 0.5 });
    yield* this.says('m14');
    yield 0.3;
    yield* this.says('m15');
    yield 0.3;
    this.litT = 0;
    au.play('tick', { v: 0.8 });
    au.start(null);
    bird.lookAt(0, -0.4);
    yield 2.4;
    // and then
    this.ease(0.3, k => (this.mint = k));
    au.play('ding', { v: 0.8, rate: 1.2 });
    bird.lookAt(-0.3, 0.2);
    bird.hop(0.05);
    const pp = () => this.ph.localToWorld(V(0, 3.3, 0.1));
    // now the machine has it. From here to the bottom of the mine nothing comes out of the beak
    this.soft = false;
    yield* ui.talk(pp, 'm16', 'm');
    for (const n of G.save.song) {
      au.note('perfect', n - 1, { v: 0.8, pan: 0.4 });
      au.note('perfect', (n + 1) % 5, { v: 0.35, pan: 0.4, o: n > 3 ? 1 : 0 });
      this.fx.pulse(pp(), MINT, 0.9, 9, 10, 0.3);
      this.mint = 1.6;
      yield 0.15;
    }
    this.ease(1.2, k => (this.mint = 1 - k));
    bird.shy = 1;
    bird.fadeT = 0.85;
    yield 1.8;
  }
}
