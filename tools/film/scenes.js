// What the films show. A scene builds a chapter and then plays its own short story in it, with the same birds, texts and sounds as the game.
// Times are beats: 96 a minute, four to a bar, so that every cut and every bar of the cage falls on the music (score.js).
import { Co, V, Geo, at, mat, mesh, lerp, clamp } from '../../js/engine.js';
import { CHAPTERS, Title } from '../../js/chapters.js';
import { MINT } from '../../js/actors.js';
export const BEAT = 0.625,
  FPS = 30;
export class Director {
  constructor(G, o = {}) {
    this.G = G;
    this.o = o;
    this.t = 0;
    this.log = [];
    const au = G.audio;
    // nothing is heard while filming: every sound is written down with its time and put together afterwards
    au.play = (name, q = {}) =>
      this.log.push([this.t + (q.at ?? 0), name, (q.v ?? 1) * (this.s?.loud?.[name] ?? 1), q.rate ?? 1, q.pan ?? 0]);
    au.start = () => {
      au.def = { layers: [] };
      au.tr = [];
    };
    au.update = au.muffle = au.hush = () => {};
    const st = document.createElement('style');
    st.textContent = `#top,#state{display:none!important}
#film{position:absolute;inset:0;pointer-events:none;z-index:60;color:#fff3da;font-family:Song,serif}
#film>div{position:absolute;opacity:0;transform:translateY(calc(var(--u)*10));transition:opacity .4s,transform .6s cubic-bezier(.2,.8,.3,1)}
#film>div.on{opacity:1;transform:none}
#film>div.gone{opacity:0;transform:none;transition:opacity .3s}
#film .mid{left:0;right:0;text-align:center;text-shadow:0 0 calc(var(--u)*26) #000,0 0 calc(var(--u)*8) #000a}
#film .dim::before{content:'';position:absolute;z-index:-1;left:50%;top:50%;width:calc(var(--u)*900);height:calc(var(--u)*210);transform:translate(-50%,-50%);background:radial-gradient(closest-side,#000c,#0008 45%,#0000)}
#film .end{left:6.6%;top:19%;text-align:left}
#film .end h1{margin:0;font-size:calc(var(--u)*104);line-height:1.02;letter-spacing:-.01em;font-weight:900;color:#ffeccb;text-shadow:0 0 calc(var(--u)*34) #ff9a3a55}
#film .end h2{margin:calc(var(--u)*14) 0 0;font-size:calc(var(--u)*34);color:#ffc65a}
#film .end p{margin:calc(var(--u)*22) 0 0;font:400 calc(var(--u)*27)/1.5 Kai,serif;color:#f3dfc0}
#film .end b{font:500 calc(var(--u)*24) Hei,sans-serif;color:#ffc65a;letter-spacing:.01em}
#film .end small{display:block;margin-top:calc(var(--u)*16);font:400 calc(var(--u)*22) Kai,serif;color:#c9ab86}
#film .black{inset:0;background:#000;transform:none;transition:none}`;
    st.textContent += `.tag.think{font:italic 400 calc(var(--u)*27)/1.2 Kai,serif;color:#e4f0d8;background:#0c0716d9;border-radius:1.2em;padding:.35em .9em .45em;box-shadow:0 0 0 calc(var(--u)*1.5) #b9d6a255}`;
    document.head.append(st);
    if (o.tall) {
      // upright: big words at the top, nothing of importance at the bottom or at the right edge, where an app puts its own buttons
      st.textContent += `#hint,#sub,#lyre{display:none!important}
@font-face{font-family:Big;src:url(/unity/Assets/BirdsStillSing/Data/song.ttf);font-weight:900}
@font-face{font-family:Hand;src:url(/unity/Assets/BirdsStillSing/Data/kai.ttf)}
#film::before{content:'';position:absolute;left:0;right:0;top:0;height:40%;background:linear-gradient(#0009,#0006 55%,#0000);opacity:var(--dim,1)}
#film .top{left:0;right:0;top:12.5%;text-align:center;font:900 calc(var(--u)*57)/1.34 Big,serif;color:#fff4dc;text-shadow:0 0 calc(var(--u)*22) #000,0 calc(var(--u)*2) calc(var(--u)*5) #000c}
#film .top em{font-style:normal;color:#ffc65a}
#film i{font-style:normal;display:inline-block;width:0}
#extra>div:not([class]){white-space:pre-line}
.tag.sign{font-size:calc(var(--u)*25)}
.tag.price b{font-size:calc(var(--u)*27)}
#film .top small{display:block;font:400 calc(var(--u)*43)/1.4 Hand,serif;margin-top:.15em;color:#fff4dc}
#film .end{left:0;right:0;top:9.5%;text-align:center}
#film .end h1{font:900 calc(var(--u)*118)/1.12 Big,serif}
#film .end p{font:400 calc(var(--u)*34)/1.5 Hand,serif;margin-top:calc(var(--u)*16)}
#film .end b{font-size:calc(var(--u)*25)}
#film .ask{left:0;right:0;top:71%;text-align:center;font:400 calc(var(--u)*41)/1.5 Hand,serif;color:#ffe3ad;text-shadow:0 0 calc(var(--u)*18) #000}`;
      const ui = G.ui,
        scale = ui.scale.bind(ui);
      ui.scale = (w, h) => {
        scale(w, h);
        ui.u = w / 720;
        document.documentElement.style.setProperty('--u', ui.u + 'px');
      };
      G.fit();
    }
    this.layer = document.createElement('div');
    this.layer.id = 'film';
    document.querySelector('#ui').append(this.layer);
  }
  begin(name) {
    const { G } = this,
      s = (this.s = SCENES[name]),
      S = G.stage;
    this.layer.innerHTML = '';
    this.layer.style.cssText = '';
    G.ui.tagsE.style.opacity = '';
    const load = document.querySelector('#load');
    if (load) load.style.display = 'none';
    G.menus.close();
    G.story = null;
    G.lang = this.o.lang ?? 1;
    Object.assign(G.save, {
      cap: this.o.tall ? 2 : 0,
      ch: 10,
      friend: true,
      woke: 7,
      song: null,
      recall: true,
      tips: 1,
      runs: 0,
      left: null,
    });
    G.ui.scale(S.w, S.h);
    G.input.x = S.w / 2;
    G.input.y = S.h / 2;
    G.input.down.clear();
    this.t = 0;
    this.said = null;
    const c = (this.c = G.scene(s.ch ? CHAPTERS[s.ch - 1] : Title, s.ch));
    G.ui.stK = null;
    s.pre?.(this, c);
    for (let i = 0; i < (s.warm ?? 1) * FPS; i++) G.frame(1 / FPS, false);
    this.log = [];
    this.t0 = G.time + 1 / FPS;
    this.n = 0;
    G.story = new Co(s.run(this, c));
    return Math.round(s.bars * 4 * BEAT * FPS);
  }
  // one picture further
  frame(draw = true) {
    this.t = this.n++ / FPS;
    this.G.frame(1 / FPS, draw);
  }
  *at(b) {
    while (this.t < b * BEAT - 1e-4) yield null;
  }
  // do this on that beat, beside the scene
  on(b, f) {
    const d = this;
    this.c.go(
      (function* () {
        yield* d.at(b);
        const r = f();
        if (r?.next) yield* r;
      })(),
    );
  }
  T(k, o) {
    return this.G.ui.T(k, o);
  }
  // the narrator, from one beat to another
  say(s, a, b, cps = 60) {
    const { ui } = this.G,
      d = this;
    this.on(a, function* () {
      d.said = s;
      let n = 0;
      while (n < s.length) {
        n += d.G.dt * cps;
        ui.line(s, Math.floor(n));
        yield null;
      }
      ui.line(s, 1e4);
      yield* d.at(b);
      if (d.said === s) ui.off();
    });
  }
  // words of the film itself
  cap(html, a, b, css = '', cls = 'mid') {
    const e = document.createElement('div');
    e.className = cls;
    e.style.cssText = css;
    e.innerHTML = html;
    this.layer.append(e);
    this.on(a, () => {
      e.offsetWidth;
      e.classList.add('on');
    });
    if (b) this.on(b, () => e.classList.add('gone'));
    return e;
  }
  black(a, b) {
    const e = this.cap('', a, null, '', 'black');
    if (b) this.on(b, () => e.remove());
  }
  press(k, ...beats) {
    for (const b of beats) this.on(b, () => this.G.input.press(k));
  }
}
const talk = (d, who, k, cls, o = {}) => d.G.ui.talk(who, k, cls, { noskip: true, ...o });
export const SCENES = {
  // a bar for everything they gave up
  cage: {
    ch: 1,
    bars: 5,
    *run(d, c) {
      const { ui, S, bird, G } = c,
        hits = [2, 5, 8, 10.5, 12.5];
      S.cut(0.45, 1.75, 9.3, 0.2, 1.16, 0, 30);
      S.to(0.42, 1.8, 8.6, 0.18, 1.2, 0, 30, 0.1);
      d.say(d.T('h1'), 0.1, 4.7);
      c.hum(2, 0.5);
      G.content.bars.forEach((b, k) => {
        const i = b.s - 1;
        d.on(hits[k] - 1.25, () => c.sing(i));
        d.on(hits[k] - 0.672, () => {
          bird.lookAt(0, 0.5);
          c.drop(i);
        });
        d.on(hits[k] + 0.08, function* () {
          const t = ui.tag(`<b>${ui.L(b.t)}</b><span>${ui.L(b.q)}</span>`, () => c.cage.at(i, 2.72), 'price', { ay: 1 });
          bird.yawT = i > 2 ? -0.35 : -1.35;
          yield* d.at((hits[k + 1] ?? 15) - 0.1);
          t.off();
        });
      });
      d.on(13.45, () => {
        c.numbers(false);
        return c.close();
      });
      d.say(d.T('h6'), 14.4, 19.8);
      yield* d.at(16.2);
      S.to(0.4, 2.25, 10.6, 0.15, 1.72, 0, 30, 1.6);
    },
  },
  flight: {
    ch: 2,
    bars: 2,
    warm: 2,
    *run(d, c) {
      const { ui, G, S, bird } = c;
      c.canFlap = G.free = true;
      c.tagE = ui.tag(`<b>${ui.T('ftag')}</b>`, () => c.cage.root.localToWorld(V(-0.95, 3.05, 0.95)), 'price', { ax: 1 });
      S.to(0.6, 2.3, 9.7, 0.45, 1.75, 0, 31, 0.2);
      c.ease(
        5.2,
        k => (c.h = k * 0.4),
        k => k,
      );
      d.press('act', 0.5, 1.5, 2.25, 3, 5.5, 6.25, 7);
      bird.lookAt(0.3, 0.4);
      yield* ui.pa('fa3', { hold: 9 });
    },
  },
  // a week for you, once for the machine, and then nobody listens any more
  parrot: {
    ch: 3,
    bars: 5,
    *run(d, c) {
      const { ui, G, S, bird, par, au } = c,
        so = G.content.songs,
        px = () => par.root.localToWorld(V(0, 0.95, 0));
      bird.lookAt(0.8, 0.3);
      ui.staff(so.week1);
      d.say(d.T('c2'), 0.2, 4.7);
      so.week1.forEach((n, k) =>
        d.on(0.75 + k * 0.5, () => {
          c.sing(n - 1);
          ui.lit(k);
        }),
      );
      d.on(2.5, () => c.chorus(so.week1, { v: 0.8, gap: 0.3125 }));
      yield* d.at(4);
      ui.staffOff();
      au.play('swish', { v: 0.55 });
      c.ease(0.95, k => (c.pn.position.x = lerp(11, 4.7, k)));
      yield* d.at(5);
      bird.yawT = -0.35;
      par.hop();
      d.on(5.1, () => talk(d, px, 'c4', 'm', { on: () => par.talk(), hold: 0.5 }));
      yield* d.at(7.9);
      ui.staff(so.week1);
      for (let k = 0; k < 3; k++) {
        yield* d.at(8.25 + k * 0.25);
        c.psing(so.week1[k] - 1);
        ui.lit(k, MINT, '#06322a');
      }
      par.hop();
      d.say(d.T('c10'), 8.5, 10.7);
      // the weeks go by
      const tab = '<span>' + ui.keys('Tab') + ' ' + ui.T('c14') + '</span>',
        when = [10.5, 11, 11.5, 12, 12.4, 12.75, 13.1, 13.4, 13.7, 14, 14.25, 14.5];
      for (let k = 0; k < when.length; k++) {
        yield* d.at(when[k]);
        if (k === 0) par.set(2);
        if (k === 3) par.set(3);
        if (k === 7) {
          par.set(4);
          c.heron.root.visible = false;
          c.prof2.root.visible = true;
        }
        c.week(k + 4);
        ui.staff(c.vary(so.week4, k + 1));
        ui.hintE.innerHTML = tab;
        ui.hintE.classList.add('on');
        au.play('tab');
        for (let i = 0; i < 12; i++) ui.lit(i, MINT, '#06322a');
        c.psing((k * 2) % 5, 'perfect', { h: true, v: 0.5 });
        c.aplus(k === 0);
        if (k > 3) c.aplus();
        c.turn(8 + k * 2);
        c.mood((k / 12) * 0.75);
        bird.shy = k / 16;
      }
      for (let k = 0; k < 8; k++) {
        yield* d.at(14.75 + k * 0.14);
        c.aplus();
        c.turn(12);
      }
      yield* d.at(16);
      c.turn(999);
      ui.hint(null);
      ui.staffOff();
      c.mood(1);
      c.drop();
      c.wk.innerHTML = '';
      par.set(5);
      c.prof2.set(5);
      S.to(0.2, 2.1, 9.4, 0.1, 1.7, 0, 32, 0.7);
      d.say(d.T('c18'), 16.5, 19.9);
      yield* d.at(17.6);
      bird.lookAt(-0.6, 0.1);
      yield* d.at(18.6);
      bird.lookAt(0.6, 0.1);
    },
  },
  // half a beat late, and then a drink
  party: {
    ch: 4,
    bars: 4,
    warm: 2,
    *run(d, c) {
      const { ui, G, S, bird, au } = c,
        g = c.group[0],
        head = i => () => c.group[i].q.root.localToWorld(V(0.1, 1.0, 0));
      bird.fade = bird.fadeT = 0.35;
      bird.yawT = -0.35;
      S.cut(0.9, 1.9, 13.4, 1.0, 1.75, 0, 32);
      const w = G.content.jokes[0][0].split(' '),
        e = ui.bubble(head(0), 'mask');
      ui.hint('p3', { beat: 1 });
      for (let i = 0; i < w.length; i++) {
        yield* d.at(0.2 + i * 0.24);
        e.el.textContent = w.slice(0, i + 1).join(' ');
        g.q.sing(1, 0.12);
        au.play('peep', { v: 0.4, rate: 0.8 + (i % 3) * 0.07, pan: 0.4 });
      }
      yield* d.at(4);
      e.off();
      au.play('laugh', { v: 1 });
      c.hall.hopAll(1.3);
      for (const q of c.group) {
        q.q.sing(3, 0.8);
        q.q.hop(0.16);
        c.ha(() => q.q.root.localToWorld(V(0.1, 1.0, 0)), q.tint);
      }
      const s = ui.tag('<i class="spin"></i>' + ui.T('p4'), () => bird.root.localToWorld(V(0.15, 1.15, 0)), 'sign device');
      yield* d.at(5.5);
      s.off();
      ui.hint(null);
      c.out();
      yield* d.at(5.75);
      c.ease(0.2, k => (c.dim = lerp(1, 0.28, k)));
      c.group.forEach(q => q.q.lookAt(0, 0));
      d.say(d.T('p5'), 6, 7.4);
      yield* d.at(6.25);
      au.play('cricket', { v: 1 });
      bird.shy = 1;
      yield* d.at(8);
      // Yo.
      const { cup } = c,
        P = (x, y, z) => V(x, y, z),
        slide = (a, b, t, up) =>
          c.ease(t, k => {
            cup.position.lerpVectors(a, b, k);
            cup.position.y += Math.sin(k * Math.PI) * up;
            cup.rotation.z = Math.sin(k * Math.PI) * -0.18;
          });
      S.cut(1.35, 1.75, 9.6, 1.35, 1.62, 0, 31);
      S.to(1.2, 1.75, 8.8, 1.2, 1.6, 0, 31, 0.25);
      c.dim = 1;
      c.smokeK = 1;
      bird.shy = 0;
      bird.yawT = bird.yaw = -0.35;
      g.p.position.x = 3.75;
      cup.visible = true;
      slide(P(2.55, 1.15, 1.2), P(1.72, 1.02, 1.15), 0.7, 0.2);
      au.play('clink', { v: 0.7 });
      d.on(8.1, () => talk(d, head(0), 'p13', 'mask', { on: () => g.q.sing(1, 0.12), hold: 0.6 }));
      yield* d.at(10);
      slide(cup.position.clone(), P(0.78, 0.86, 0.4), 0.4, 0.12);
      au.play('clink', { v: 0.8, rate: 1.15 });
      yield* d.at(10.7);
      c.ease(0.25, k => {
        bird.pitch = -0.42 * k;
        cup.rotation.z = 0.4 * k;
      });
      yield* d.at(11);
      au.play('gulp');
      bird.nod = 0.5;
      yield* d.at(11.6);
      c.ease(0.2, k => {
        bird.pitch = -0.42 * (1 - k);
        cup.rotation.z = 0.4 * (1 - k);
      });
      yield* d.at(12);
      slide(cup.position.clone(), P(1.45, 0.9, 0.95), 0.4, 0.08);
      au.play('hic', { v: 0.9 });
      bird.hop(0.1);
      c.shiver = 0.9;
      c.sick = 1;
      S.swayT = 1;
      c.ease(0.4, k => {
        c.dim = lerp(1, 0.32, k);
        c.stare = k;
      });
      c.group.forEach(q => q.q.lookAt(0, -0.05));
      const m = bird.mouth();
      for (let i = 0; i < 7; i++)
        c.fx.spark(
          m.x,
          m.y,
          m.z,
          0.2 + Math.random() * 0.5,
          0.5 + Math.random() * 0.6,
          Math.random() - 0.5,
          0.08,
          ['#ff8ad0', '#9ad8ff', '#d8ff9a'][i % 3],
          1.2,
          1.7,
          { drag: 1.2, g: -0.35, shape: 1 },
        );
      const no = ui.tag(ui.T('p17'), () => bird.root.localToWorld(V(0.15, 1.2, 0)), 'think');
      yield* d.at(13.6);
      no.off();
      bird.sing(3, 0.3);
      d.on(13.6, () =>
        talk(d, () => bird.root.localToWorld(V(0.1, 1.05, 0)), 'p19', 'b', { on: () => bird.sing(1, 0.12), hold: 2 }),
      );
      yield* d.at(14.9);
      c.ease(0.2, k => {
        c.stare = 1 - k;
        c.dim = lerp(0.32, 1, k);
      });
      au.play('woo', { v: 1 });
      au.play('laugh', { v: 0.45, at: 0.2 });
      c.hall.hopAll(1.7);
      S.shake = 0.4;
      for (const q of c.group) {
        q.q.sing(4, 0.9);
        q.q.hop(0.2);
        c.ha(() => q.q.root.localToWorld(V(0.1, 1.0, 0)), q.tint, G.content.cheer[G.lang]);
      }
      for (let i = 0; i < 4; i++)
        c.fx.burst(V((i - 1) * 1.9, 3.4, 0.5), 14, ['#ff6ab8', '#6ad8ff', '#ffd06a', '#b98aff'][i], 1.3, 2.6, 0.075, 1.7);
    },
  },
  // whatever you say, the letters fall until "I'm fine" is left
  call: {
    ch: 5,
    bars: 4,
    loud: { tick: 2.6, muh: 1.5, peep: 1.5 }, // quiet, but to be heard
    warm: 1.5,
    pre(d, c) {
      c.lit = c.litT = 1;
    },
    *run(d, c) {
      const { ui, G, S, bird } = c;
      S.to(1.7, 2.3, 12.4, 1.75, 1.72, 0, 31, 0.12);
      bird.yawT = -0.15;
      yield* d.at(0.2);
      d.on(0.2, () => c.says('m3', { noskip: true, hold: 0.95 }));
      yield* d.at(3);
      bird.shy = 0.5;
      bird.sing(1, 0.25);
      const W = Math.min(720 * ui.u, S.w * 0.9),
        z = d.tall ? 0.5 : 0.36;
      yield* c.crumble(G.content.truths[0][0][G.lang], S.w * z - W / 2, S.h * 0.655, W);
      bird.sing(2, 0.3);
      bird.shy = 0;
      d.on(0, () => talk(d, () => c.bp(), G.content.fine[G.lang], 'b', { raw: true, hold: 9 }));
      yield* d.at(12.6);
      c.mum.nod = 0.8;
      yield* c.says('m6', { noskip: true, hold: 3 });
    },
  },
  sea: {
    ch: 6,
    bars: 4,
    warm: 0.5,
    *run(d, c) {
      const { ui, G, S, bird } = c,
        plan = [1, 1, 4, 9, 18, 34, 52, 80, 101],
        jobs = [1, 2, 6, 11, 17, 24, 31, 38, 46],
        // the answers worth reading
        ans = [1, 2, 3, 18, 10, 20, 13, 19, 22, 21, 24, 15, 27];
      ui.hint('a2', { beat: 1 });
      G.free = true;
      c.busy = '';
      plan.forEach((k, n) =>
        d.on(n, () => {
          if (n === 2) ui.hint('a2b', { beat: 1 });
          c.sent += k;
          c.days -= n < 3 ? 1 : 3 + n * 1.1;
          c.lvT = lerp(-1.9, -0.35, n / 8);
          return c.scatter(k, Math.max(0, jobs[n] - c.ji), n, false);
        }),
      );
      ans.forEach((a, k) =>
        d.on(3.4 + k * 0.85, () => {
          c.si = a;
          c.slip({ v: 1.95, n: 10 + k * 2, sheets: 4 });
        }),
      );
      yield* d.at(9);
      ui.hint('a4', { beat: 1 });
      c.list.style.transition = 'opacity .5s';
      c.list.style.opacity = 0;
      c.flood = true;
      for (let b = 9; b < 15.6; b += 0.42) d.press('act', b);
      const l0 = c.lvT,
        d0 = c.days;
      while (d.t < 16 * BEAT) {
        const k = clamp((d.t / BEAT - 9) / 6.4);
        c.load = k * 0.9;
        c.lvT = lerp(l0, 4.55, Math.pow(k, 1.25));
        c.days = Math.max(1, lerp(d0, 1, k));
        c.back = Math.min(299, c.back + (Math.random() < 0.3 ? 2 : 0));
        S.shake = Math.max(S.shake, k * 0.2);
        yield null;
      }
    },
  },
  // everybody who went before. The last name is yours
  shaft: {
    ch: 7,
    bars: 3,
    warm: 0,
    pre(d, c) {
      c.well.visible = c.rings.visible = false;
      c.dusk(1);
      c.deep = 34;
      c.vy = 6.4;
      c.canSing = true;
      c.S.cut(0.6, 1.9, 12.4, 0.4, 1.7, 0, 33);
      c.S.drift = 0.1;
      c.bird.fade = c.bird.fadeT = 0.8;
    },
    *run(d, c) {
      const { ui, G, S, au } = c,
        all = G.content.strata,
        pick = [7, 15, 16, 19, 22, 23, 24, 26, 30, 31, 35, 36, 37, 38, 40, 42].map(i => all[i]),
        col = [
          [5.0, 34],
          [3.9, 25],
          [5.3, 28],
          [4.4, 31],
        ],
        wide = d.tall ? 0.62 : Math.min(1, S.cam.aspect / 1.55),
        put = (l, x, size, y0) => {
          const o = { y0, a: 0, hold: 0 };
          o.tag = ui.tag(ui.L(l), () => V(x * wide, y0 + c.deep, -1.6), 'lay', { a: 0 });
          o.tag.el.style.fontSize = `calc(var(--u)*${size})`;
          c.lay.push(o);
        };
      // each of them passes the cage on a half beat
      pick.forEach((l, i) => {
        const [cx, size] = col[(i >> 1) % 4];
        put(l, i % 2 ? cx : -cx, size, 1.7 - c.deep - c.vy * (0.2 + i * 0.5) * BEAT);
      });
      const stop = 34 + 6.4 * 8.6 * BEAT;
      put(all[all.length - 1], d.tall ? 0 : 4.9, d.tall ? 60 : 62, (d.tall ? 4.9 : 1.75) - stop);
      const you = c.lay[c.lay.length - 1];
      [2, 1, 4, 3, 1, 0, 3, 0].forEach((n, k) => d.on(k, () => c.onNote(n)));
      for (let b = 0; b < 8; b += 1.7) d.on(b, () => au.play('lift', { v: 0.14, rate: 1.3 }));
      yield* d.at(7.2);
      c.canSing = false;
      // slows down and stops at the last name
      const a = c.deep,
        t0 = d.t,
        T = (2 * (stop - a)) / 6.4;
      while (d.t - t0 < T) {
        c.vy = 6.4 * (1 - (d.t - t0) / T);
        yield null;
      }
      c.vy = 0;
      yield* d.at(9);
      au.play('lift', { v: 0.9, rate: 0.7 });
      S.shake = 0.6;
      c.cage.kick(0.05);
      you.a = 1;
      you.hold = 9;
      yield* d.at(11.2);
      au.play('tick', { v: 0.9 });
      d.black(11.2);
    },
  },
  // sing first
  dark: {
    ch: 8,
    bars: 4,
    warm: 0.2,
    pre(d, c) {
      const p = c.p;
      p.set(112.6, -35.2, 0);
      c.on = true;
      c.canSing = true;
      c.p1 = 2;
      c.lampK = 0.0;
      c.parP.set(112.4, -36.8, 0.1);
      c.par.pow = c.par.powT = 0.9;
      c.G.num.flySpeed = 4.4;
      c.G.free = true;
      c.guide = () => {};
      c.gasOk = true;
      c.S.cut(p.x + 1, p.y + 0.2, 15, p.x + 0.8, p.y - 0.3, 0, 42);
      c.S.expo = 0;
      c.ui.tagsE.style.opacity = 0;
    },
    *run(d, c) {
      const { G, S, ui, inp } = c,
        so = [3, 4, 5, 4, 3, 2, 1, 1];
      d.cap('Sing first.', 1.6, 4.3, 'bottom:10%;font-size:calc(var(--u)*62)', 'mid dim');
      d.cap('Then you see.', 4.7, 8, 'bottom:10%;font-size:calc(var(--u)*62)', 'mid dim');
      yield* d.at(1);
      S.expo = 1.05;
      ui.tagsE.style.opacity = '';
      const sing = [1, 3.5, 5, 6, 7, 8, 9, 9.5, 10, 11, 12, 12.5, 13, 14, 14.5, 15];
      sing.forEach((b, k) => d.on(b, () => c.onNote(so[k % 8] - 1)));
      yield* d.at(4);
      inp.down.add('KeyD');
      yield* d.at(5.6);
      inp.down.add('KeyW');
      yield* d.at(7.2);
      inp.down.delete('KeyW');
      yield* d.at(9.4);
      inp.down.add('KeyS');
      yield* d.at(10.8);
      inp.down.delete('KeyS');
    },
  },
  chorus: {
    ch: 9,
    bars: 3,
    warm: 1.5,
    pre(d, c) {
      c.par.pow = c.par.powT = 0.9;
    },
    *run(d, c) {
      const { S } = c,
        tune = [3, 5, 4, 2, 1, 3, 5, 4, 5, 4, 2, 1];
      c.join = 9;
      c.canSing = true;
      S.cut(3.4, 1.4, 17.5, 3.6, 1.1, 0, 40);
      S.to(9, 7, 44, 10, 5, -10, 44, 0.42);
      c.pT.set(2.6, 2.2, 0);
      c.spread = 12;
      tune.forEach((n, k) => d.on(k < 5 ? k : 5 + (k - 5) * 0.75, () => c.onNote(n - 1)));
      d.cap(d.T('e12'), 4, 11.6, 'bottom:10%;font-size:calc(var(--u)*40)', 'mid dim');
      while (d.t < 12 * BEAT) {
        c.spread = 14 + d.t * 26;
        yield null;
      }
    },
  },
  title: {
    ch: 0,
    bars: 3,
    warm: 2,
    *run(d, c) {
      const { ui, bird, S, G } = c;
      ui.menuE.classList.remove('on');
      ui.menuE.innerHTML = '';
      bird.sleep = 0;
      c.idle = -99;
      const t = d.cap(
        `<h1>The Birds<br>Still Sing</h1><h2>${G.text.title[0]}</h2><p>A story game you play with five notes.<br>In the browser and in Unity.</p><p><b>michaelypp.github.io/birds-still-sing</b></p><small>A game by Michaelyp</small>`,
        0,
        null,
        '',
        'end',
      );
      [2, 4, 3, 1, 0].forEach((n, k) => d.on([1, 2, 3, 4, 5.5][k], () => c.sing(n)));
      yield* d.at(10.4);
      t.style.transition = 'opacity .9s';
      t.classList.remove('on');
      c.ease(0.9, k => (S.expo = 1 - k));
    },
  },
};
// ---------------------------------------------------------------- upright, for a phone
const hang = s => s.replace(/([，。？！”]+)(?=<br>|<small>|<\/small>|$)/g, '<i>$1</i>'),
  top = (d, html, a, b, css = '') => {
    const e = d.cap(hang(html), a, b, (a ? '' : 'transition:none;') + css, 'top');
    if (!a) e.classList.add('on'); // there from the first picture on
    return e;
  };
Object.assign(SCENES, {
  // the question first, then what happens to the answer
  u_call: {
    ch: 5,
    bars: 4,
    loud: { tick: 2.6, muh: 1.6, peep: 1.6 },
    warm: 1,
    pre(d, c) {
      c.cage.root.position.x = 0.95;
      d.layer.style.setProperty('--dim', 0);
    },
    *run(d, c) {
      const { ui, G, S, bird, au } = c;
      S.cut(2.52, 2.2, 10.2, 2.52, 2.05, 0, 31);
      S.to(2.52, 2.2, 9.3, 2.52, 2.05, 0, 31, 0.15);
      const q = top(d, '你上一次跟妈妈说<em>实话</em>，<br>是什么时候？', 0, 4.4);
      d.on(2, () => (q.style.transition = 'opacity .3s'));
      const tag = ui.tag(ui.T('m_ring'), () => c.ph.localToWorld(V(0, 2.4, 0.1)), 'sign');
      tag.el.style.color = '#ffe0b0';
      const ring = () => {
        c.buzz = 0.5;
        au.play('buzz', { v: 0.9, pan: 0.3 });
        c.lit = 0.42;
        bird.yawT = -0.15;
        bird.lookAt(-0.3, 0.1);
      };
      ring();
      d.on(1.5, ring);
      yield* d.at(2.6);
      tag.off();
      c.litT = 1;
      au.play('ding', { v: 0.5 });
      d.on(3.3, () => c.says('m3', { noskip: true, hold: 1.3 }));
      yield* d.at(5.2);
      bird.shy = 0.5;
      bird.sing(1, 0.25);
      ui.cap = 2.1; // three short lines, as large as they get
      const W = 34 * 1.66 * ui.u * 7.6;
      yield* c.crumble('其实[挺]吃力的，\n怎么也学不[好]，\n真[的]。', S.w * 0.5 - W / 2, S.h * 0.105, W, undefined, {
        read: 0.05,
      });
      ui.cap = 1.5;
      bird.sing(2, 0.3);
      bird.shy = 0;
      d.on(0, () => talk(d, () => c.bp(), G.content.fine[G.lang], 'b', { raw: true, hold: 9 }));
      yield* d.at(13.9);
      c.mum.nod = 0.8;
      yield* c.says('m6', { noskip: true, hold: 3 });
    },
  },
  u_cage: {
    ch: 1,
    bars: 1.5,
    warm: 0.5,
    pre(d, c) {
      c.numbers(false);
      for (const s of c.cage.strings) s.n.visible = true;
    },
    *run(d, c) {
      c.S.cut(0.3, 2.3, 8.6, 0.1, 2.35, 0, 30);
      top(d, '我是留学生。<br>我把这件事<br>做成了<em>一个游戏</em>。', 0, 5.9);
      c.go(c.close());
      yield* d.at(3.2);
      c.S.to(0.3, 2.3, 7.5, 0.1, 2.45, 0, 30, 0.9);
      yield* d.at(5);
      c.bird.lookAt(0, 0.2);
    },
  },
  u_flight: {
    ch: 2,
    bars: 1.25,
    warm: 2,
    *run(d, c) {
      const { ui, G, S } = c;
      c.canFlap = G.free = true;
      S.cut(0.35, 2.2, 8.6, 0.2, 2.35, 0, 31);
      S.to(0.35, 2.2, 7.9, 0.2, 2.35, 0, 31, 0.3);
      c.tagE = ui.tag(`<b>${ui.T('ftag')}</b>`, () => c.cage.root.localToWorld(V(0, -0.62, 1.8)), 'price', { ax: 0.5 });
      c.h = 0.05;
      c.ease(3, k => (c.h = 0.05 + k * 0.3));
      top(d, '你是一只出国留学的<br><em>金丝雀</em>。', 0, 4.8);
      d.press('act', 0.5, 1.5, 2.5, 3.5, 4.5);
      yield 9;
    },
  },
  u_party: {
    ch: 4,
    bars: 1.5,
    warm: 2,
    *run(d, c) {
      const { ui, S, bird, au } = c,
        g = c.group[0],
        head = i => () => c.group[i].q.root.localToWorld(V(0.1, 1.0, 0)),
        say = ['So', 'my', 'roommate', '▇▇▇▇', 'the', '▇▇▇▇', 'like,', '▇▇▇▇?!'];
      bird.fade = bird.fadeT = 0.2;
      bird.yawT = bird.yaw = -0.35;
      g.p.position.x = 3.75;
      S.cut(1.85, 1.9, 10.4, 1.85, 2.3, 0, 32);
      S.to(1.85, 1.9, 9.8, 1.85, 2.3, 0, 32, 0.3);
      top(d, '听不懂的笑话，<br>要<em>跟着笑</em>。', 0, 5.9);
      const e = ui.bubble(head(0), 'mask');
      for (let i = 0; i < say.length; i++) {
        yield* d.at(0.1 + i * 0.22);
        e.el.textContent = say.slice(0, i + 1).join(' ');
        g.q.sing(1, 0.12);
        au.play('peep', { v: 0.4, rate: 0.8 + (i % 3) * 0.07, pan: 0.4 });
      }
      yield* d.at(2.5);
      e.off();
      au.play('laugh', { v: 1 });
      c.hall.hopAll(1.3);
      for (const q of c.group) {
        q.q.sing(3, 0.8);
        q.q.hop(0.16);
        c.ha(() => q.q.root.localToWorld(V(0.1, 1.0, 0)), q.tint);
      }
      const s = ui.tag('<i class="spin"></i>' + ui.T('p4'), () => bird.root.localToWorld(V(0.15, 1.15, 0)), 'sign device');
      yield* d.at(3.7);
      s.off();
      c.out();
      yield* d.at(3.9);
      c.ease(0.2, k => (c.dim = lerp(1, 0.3, k)));
      c.group.forEach(q => q.q.lookAt(0, 0));
      yield* d.at(4.4);
      au.play('cricket', { v: 1 });
      bird.shy = 1;
    },
  },
  u_parrot: {
    ch: 3,
    bars: 1.75,
    *run(d, c) {
      const { ui, G, S, bird, par, au } = c,
        so = G.content.songs;
      S.cut(1.85, 2.5, 10.2, 1.85, 2.3, 0, 32);
      c.pn.position.x = 3.7;
      mesh(c.R, new Geo().box(90, 40, 0.4, '#8d8a7c', at(0, 43.8, -32), 0.01), mat({ spec: 0.15 }), { shadow: false });
      c.wk.innerHTML = '';
      bird.lookAt(0.8, 0.3);
      top(d, '练了<em>一个星期</em>的歌，', 0, 2.5);
      so.week1.forEach((n, k) => d.on(0.5 + k * 0.5, () => c.sing(n - 1)));
      yield* d.at(2.6);
      top(d, '练了一个星期的歌，<br>AI <em>听一遍</em>就会。', 2.5, 6.9, 'transition:none');
      par.hop();
      for (let k = 0; k < 3; k++) {
        yield* d.at(2.75 + k * 0.25);
        c.psing(so.week1[k] - 1);
      }
      const when = [4, 4.35, 4.7, 5, 5.25, 5.5, 5.7, 5.9, 6.1, 6.3, 6.5];
      for (let k = 0; k < when.length; k++) {
        yield* d.at(when[k]);
        if (k === 0) par.set(2);
        if (k === 3) par.set(3);
        if (k === 6) par.set(4);
        au.play('tab');
        c.psing((k * 2) % 5, 'perfect', { h: true, v: 0.5 });
        c.aplus();
        c.pops.at(-1).style.top = 34 + Math.random() * 36 + '%'; // below the words
        c.turn(10 + k * 3);
        c.mood((k / 11) * 0.8);
        bird.shy = k / 14;
      }
    },
  },
  u_sea: {
    ch: 6,
    bars: 2.25,
    warm: 0.5,
    *run(d, c) {
      const { ui, G, S, bird } = c,
        plan = [1, 4, 18, 52, 80, 145],
        jobs = [1, 5, 14, 26, 36, 46],
        ans = [1, 3, 2, 20, 18, 19, 22];
      c.list.style.display = 'none';
      c.dy.style.display = c.st.style.display = 'none';
      G.free = true;
      S.cut(0.3, 2.6, 9.8, 0.3, 1.9, 0, 32);
      ui.tagsE.style.cssText = 'position:absolute;inset:0;mask-image:linear-gradient(transparent 29.5%,#000 34%)'; // nothing falls through the words
      top(d, '投了<em>三百份</em>简历，', 0, 4.4);
      top(d, '投了三百份简历，<br><em>炸鸡店</em>说：<small>“您可能误会了这个岗位。”</small>', 4.4, 8.9, 'transition:none');
      plan.forEach((k, n) =>
        d.on(n * 0.95, () => {
          c.lvT = lerp(-1.9, -0.6, n / 5);
          return c.scatter(k, Math.max(0, jobs[n] - c.ji), n + 1, false);
        }),
      );
      ans.forEach((a, k) =>
        d.on(2.4 + k * 0.85, () => {
          c.si = a;
          c.slip({ v: 2.1, x: [0.2, 1.4, -0.6, 1.2, 0.1, 1.2, -0.4][k], sheets: 4 });
        }),
      );
      yield 9;
    },
  },
  u_dark: {
    ch: 8,
    bars: 2,
    warm: 0.2,
    pre(d, c) {
      SCENES.dark.pre(d, c);
      c.p.set(118.4, -35.4, 0);
      c.parP.set(118.2, -37, 0.1);
      c.S.cut(118.9, -34.5, 10.5, 118.9, -34.9, 0, 42);
      c.S.expo = 0;
      c.queue.push = () => 0;
      const tick = c.tick.bind(c);
      c.tick = (dt, t) => {
        tick(dt, t);
        c.S.pos.z = 10.5;
        c.S.pos.y = c.p.y + 0.9;
        c.S.look.y = c.p.y + 0.5;
      };
    },
    *run(d, c) {
      const { S, ui, inp } = c,
        so = [3, 5, 4, 2, 1, 3, 5, 4];
      top(d, '我也不知道<br>以后会怎么样。', 0.1, 3.5);
      yield* d.at(0.75);
      S.expo = 1.05;
      ui.tagsE.style.opacity = '';
      top(d, '但你唱一声，<br><em>会有人应你</em>。', 3.8, null);
      [0.75, 2.25, 3.5, 4.5, 5.5, 6.25, 7, 7.5].forEach((b, k) => d.on(b, () => c.onNote(so[k] - 1)));
      yield* d.at(3);
      inp.down.add('KeyD');
      yield* d.at(4.2);
      inp.down.add('KeyW');
      yield* d.at(5.2);
      inp.down.delete('KeyW');
    },
  },
  u_chorus: {
    ch: 9,
    bars: 1.75,
    warm: 1.5,
    pre(d, c) {
      c.par.pow = c.par.powT = 0.9;
    },
    *run(d, c) {
      const { S } = c;
      c.join = 9;
      c.canSing = true;
      S.cut(2.4, 1.2, 15, 2.4, 1.0, 0, 40);
      S.to(6, 6, 42, 6.5, 4.5, -10, 44, 0.7);
      c.pT.set(2.6, 2.2, 0);
      top(d, '但你唱一声，<br><em>会有人应你</em>。', 0, null);
      [3, 5, 4, 2, 1].forEach((n, k) => d.on(k, () => c.onNote(n - 1)));
      while (d.t < 9) {
        c.spread = 40 + d.t * 60;
        yield null;
      }
    },
  },
  u_title: {
    ch: 0,
    bars: 2.5,
    warm: 2,
    pre(d) {
      d.layer.style.setProperty('--dim', 0);
    },
    *run(d, c) {
      const { ui, bird, S, G } = c;
      ui.menuE.classList.remove('on');
      ui.menuE.innerHTML = '';
      bird.sleep = 0;
      c.idle = -99;
      S.cut(1.9, 2.9, 12.2, 1.9, 2.4, 0, 30);
      S.to(1.9, 2.9, 11.4, 1.9, 2.4, 0, 30, 0.2);
      d.cap(
        '<h1>鸟儿<br>还在唱</h1><p>电脑浏览器打开就能玩<br>免费 · 15 分钟</p>', // no address: the app this is for doesn't like them
        0,
        null,
        '',
        'end',
      );
      d.cap(hang('你上一次说“挺好的”，<br>是跟谁说的？'), 3.4, null, '', 'ask');
      [2, 4, 3, 1, 0].forEach((n, k) => d.on([0.5, 1.5, 2.5, 3.5, 5][k], () => c.sing(n)));
      yield* d.at(9.2);
      c.ease(0.5, k => (S.expo = 1 - k));
    },
  },
});
// the picture people see before they press play
SCENES.u_cover = {
  ...SCENES.u_call,
  *run(d, c) {
    const { S, bird } = c;
    c.lit = c.litT = 1;
    S.cut(2.52, 2.2, 9.6, 2.52, 3.75, 0, 31);
    top(
      d,
      '你上一次<br>跟妈妈说<em>实话</em>，<br>是什么时候？<small>我做了一个游戏：鸟儿还在唱</small>',
      0,
      null,
      'top:14%;font-size:calc(var(--u)*82)',
    );
    bird.yawT = -0.15;
    bird.shy = 0.4;
    yield 9;
  },
};
export const UPRIGHT = ['u_call', 'u_cage', 'u_flight', 'u_party', 'u_parrot', 'u_sea', 'u_dark', 'u_chorus', 'u_title'];
export const fonts = async which => {
  if (which === 'upright')
    await Promise.all(['900 60px Big', '400 40px Hand'].map(f => document.fonts.load(f, '你上一次跟妈妈说实话')));
};
export const TRAILER = ['cage', 'flight', 'parrot', 'party', 'call', 'sea', 'shaft', 'dark', 'chorus', 'title'];
