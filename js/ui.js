// Everything that is written on the screen. The Unity version has a class with the same methods (Hud.cs).
import { clamp } from './engine.js';
const $ = s => document.querySelector(s),
  mk = (t, c, h) => {
    const e = document.createElement(t);
    if (c) e.className = c;
    if (h != null) e.innerHTML = h;
    return e;
  };
const esc = s => String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;');
// a text of which n letters can be seen; the rest already takes up its room
const part = (s, n) => esc(s.slice(0, n)) + '<i>' + esc(s.slice(n)) + '</i>';
export class Hud {
  constructor(G) {
    this.G = G;
    this.tags = [];
    this.talks = [];
    for (const k of ['sub', 'hint', 'staff', 'lyre', 'wipe', 'card', 'menu', 'extra', 'tags', 'top', 'state', 'marks'])
      this[k + 'E'] = $('#' + k);
    this.cap = 1;
    this.stateE.addEventListener('pointerdown', e => {
      G.input.fastHeld = true;
      e.stopPropagation();
    });
    this.staffE.addEventListener('pointerdown', e => {
      if (e.target.closest('.hear')) {
        e.stopPropagation();
        G.audio.unlock();
        G.input.press('hear');
      }
      // the numbers of the phrase can be touched as well
      const dot = e.target.closest('g[data-n]');
      if (dot) {
        e.stopPropagation();
        G.audio.unlock();
        G.input.note(+dot.dataset.n);
      }
    });
    this.hintE.addEventListener('pointerdown', e => {
      if (e.target.closest('.shut')) {
        e.stopPropagation();
        G.input.press('shut');
      }
    });
    this.wipeE.innerHTML = '<i></i>'.repeat(9);
    this.lyreE.innerHTML =
      '<button class="own" data-n="own"></button>' +
      [1, 2, 3, 4, 5].map(i => `<button data-n="${i}" aria-label="${i}"><b>${i}</b></button>`).join('');
    this.lyreE.addEventListener('pointerdown', e => {
      const b = e.target.closest('button');
      if (!b) return;
      e.stopPropagation();
      G.audio.unlock();
      b.dataset.n === 'own' ? G.input.press('act') : G.input.note(+b.dataset.n - 1);
    });
  }
  // played with a finger: other words, and no keys drawn where one can simply tap
  get touch() {
    return document.body.classList.contains('touch');
  }
  set touch(on) {
    document.body.classList.toggle('touch', on);
  }
  scale(w, h) {
    this.u = clamp(Math.min(w / 1280, h / 720), 0.64, 2.4);
    if (w < h) this.u = clamp(Math.min(w / 640, h / 1000), 0.5, 1.5);
    this.cap = [1, 1.25, 1.5][this.G.save.cap || 0];
    const r = document.documentElement.style;
    r.setProperty('--u', this.u + 'px');
    r.setProperty('--cap', this.cap);
    r.setProperty('--tall', h + 'px');
  }
  T(k, o) {
    const t = (this.touch && this.G.content.touch?.[k]) || this.G.text[k];
    let s = t ? t[this.G.lang] : k;
    if (o) for (const n in o) s = s.replace('{' + n + '}', o[n]);
    return s;
  }
  L(p) {
    return p[this.G.lang];
  }
  // what stands on the key of a note, 0 to 4
  nn(i) {
    return esc(this.G.input.name('n' + (i + 1)));
  }
  // the title on two lines, broken where it is best said
  two(s) {
    const i =
      this.G.lang === 0
        ? Math.max(1, s.length - 3)
        : s
            .split(' ')
            .slice(0, Math.ceil(s.split(' ').length / 2))
            .join(' ').length;
    return esc(s.slice(0, i)) + '<br>' + esc(s.slice(i).trim());
  }
  // keys are called what they are set to. What stands in [ ] looks like a key as well
  named(s, f) {
    const I = this.G.input;
    return s.replace(/\[(.+?)\]|空格|Space|Tab|WASD|1–5|Arrows|方向键/g, (m, own) =>
      f(
        own ??
          (m === '空格' || m === 'Space'
            ? I.name('act')
            : m === 'Tab'
              ? I.name('tab')
              : m === '1–5'
                ? I.range('n1', 'n5')
                : m === 'WASD'
                  ? I.range('up', 'right')
                  : m),
      ),
    );
  }
  keys(s) {
    return this.named(esc(s), k => `<kbd>${esc(k)}</kbd>`);
  }
  // how long a line stays, as the settings say. While the player is busy it cannot wait for a key
  stay(h, busy) {
    const m = this.G.save.stay || 0;
    return m === 1 ? h * 1.7 : m === 2 ? (busy ? h * 2 : 1e6) : h;
  }
  // the narrator, one line at a time. Goes on by itself; a key or a click hurries it
  *say(k, o = {}) {
    while (this.saying) yield null;
    this.saying = true;
    const s = o.raw ? k : this.T(k, o),
      zh = this.G.lang === 0,
      sp = zh ? 13 : 32,
      full = o.hold ?? (zh ? 0.95 + s.length * 0.105 : 1.05 + s.length * 0.042),
      hold = this.stay(full, this.G.free);
    let t = 0;
    this.G.heard('n', s);
    this.line(s, 0);
    while (t * sp < s.length) {
      t += this.G.dt;
      if (this.skip()) t = 1e3;
      this.line(s, Math.floor(t * sp));
      yield null;
    }
    this.line(s, 1e4);
    this.subE.classList.toggle('more', hold > 1e5);
    let w = 0;
    while (w < hold) {
      w += this.G.dt;
      if (this.skip(w > full)) break;
      yield null;
    }
    this.off();
    yield 0.28;
    this.saying = false;
  }
  line(s, n) {
    const e = this.subE;
    e.innerHTML = esc(s.slice(0, n)) + '<i>' + esc(s.slice(n)) + '</i>';
    e.classList.add('on');
    if (this.subR && s === this.subS) return;
    // a soft dark cloud as large as the words: they can be read on paper and on white bowls as well
    const rg = document.createRange();
    rg.selectNodeContents(e);
    const r = (this.subR = rg.getBoundingClientRect()),
      q = e.getBoundingClientRect();
    this.subS = s;
    e.style.cssText = `--x:${r.left - q.left}px;--y:${r.top - q.top}px;--w:${r.width}px;--h:${r.height}px`;
  }
  off() {
    this.subE.classList.remove('on', 'more');
    this.subR = null;
  }
  // a key or a click hurries the words. Somebody who is still flapping or singing with it doesn't mean them, only a press after a short rest does.
  // late: the words have stood there long enough
  skip(late) {
    const g = this.G,
      I = g.input;
    if (g.free) return false;
    if (g.chapter?.waiting) return I.acted() || I.took('enter');
    return ['act', 'click', 'enter'].some(k => (late || !I.play[k]) && I.took(k));
  }
  // o.beat: the key moves. o.shut: the hint can be closed
  hint(k, o) {
    const s = k ? this.T(k, o) : '';
    this.hintK = k;
    this.hintO = o;
    this.hintT = this.touch;
    if (s)
      this.hintE.innerHTML =
        '<span>' +
        this.keys(s) +
        (o && o.shut
          ? `<button class="shut" aria-label="${this.T('k_shut')}"><kbd>${esc(this.G.input.name('shut'))}</kbd>×</button>`
          : '') +
        '</span>';
    this.hintE.classList.toggle('on', !!s);
    this.hintE.classList.toggle('beat', !!(o && o.beat));
  }
  // whose turn it is, small in the corner. A key that does nothing right now makes it shake
  state(k, o = {}) {
    if (k !== this.stK) {
      this.stK = k;
      this.stT = 0;
    } else this.stT += this.G.dt;
    if (k === 's_play' && this.stT < 0.4) return;
    const e = this.stateE,
      s = k
        ? this.named(this.T(k), q => q) +
          (o.fast ? ' · ' + (this.touch ? this.T('s_hold') : this.T('s_fast', { k: this.G.input.name('fast') })) : '')
        : '';
    if (s !== this.stS) {
      this.stS = s;
      if (s) e.innerHTML = `<i></i><span>${esc(s)}</span>`;
    }
    e.classList.toggle('on', !!s);
    e.classList.toggle('go', !!k && !/play|hum|send|hear/.test(k));
    e.classList.toggle('fast', !!o.fast);
    e.style.setProperty('--q', (o.q ?? 0).toFixed(2));
  }
  nudge() {
    const e = this.stateE;
    e.classList.remove('nudge');
    e.offsetWidth;
    e.classList.add('nudge');
    clearTimeout(this.nudgeT);
    this.nudgeT = setTimeout(() => e.classList.remove('nudge'), 420);
  }
  // for people who play without sound: every note as its number, high notes higher up, left and right as they are heard
  mark(voice, i, pan = 0) {
    if (!this.G.save.marks) return;
    const c = { bird: 'b', flock: 'o', reed: 'o', mum: 'u', toy: 'm', perfect: 'm' }[voice];
    if (!c) return;
    const e = mk('b', c, this.nn(i));
    e.style.left = 50 + clamp(pan, -1, 1) * 40 + (Math.random() - 0.5) * 4 + '%';
    e.style.top = 34 - i * 3 + '%';
    this.marksE.append(e);
    if (this.marksE.children.length > 24) this.marksE.firstChild.remove();
    setTimeout(() => e.remove(), 1100);
  }
  // a glow at the edge of the screen: something is over there
  edge(x, y, c) {
    const S = this.G.stage;
    if (x > 0 && x < S.w && y > 0 && y < S.h) return;
    const e = mk('i', '', '');
    e.style.cssText = `left:${clamp(x, 0, S.w)}px;top:${clamp(y, 0, S.h)}px;background:radial-gradient(closest-side,${c}77,${c}30 45%,${c}00)`;
    this.marksE.append(e);
    setTimeout(() => e.remove(), 1700);
  }
  // somebody speaks: the words hang over their head
  *talk(who, k, c = 'b', o = {}) {
    const s = o.raw ? k : this.T(k, o),
      two = s.indexOf('\n'),
      show = m => {
        e.el.innerHTML =
          two < 0
            ? part(s, m)
            : part(s.slice(0, two), m) + '<br><small>' + part(s.slice(two + 1), Math.max(0, m - two - 1)) + '</small>';
      },
      zh = this.G.lang === 0 && two < 0,
      sp = zh ? 12 : 27,
      e = this.bubble(who, c + (o.below ? ' below' : ''));
    this.G.heard(c, s);
    let t = 0,
      n = -1;
    while (t * sp < s.length) {
      t += this.G.dt;
      if (!o.noskip && this.skip()) t = 1e3;
      const m = Math.min(s.length, Math.floor(t * sp));
      if (m !== n) {
        if (m % (zh ? 1 : 3) === 0 && /[^\s，。！？….,!?…]/.test(s[m - 1] ?? '')) {
          this.G.audio.play(c === 'm' ? 'beep' : c === 'mum' ? 'muh' : 'peep', {
            v: 0.55,
            rate: (o.rate ?? 1) * (0.92 + ((m * 7) % 5) * 0.05),
          });
          o.on && o.on();
        }
        n = m;
        show(m);
      }
      yield null;
    }
    show(s.length);
    let w = 0;
    const full = o.hold ?? (o.keep ? 0 : zh ? 0.9 + s.length * 0.1 : 1.0 + s.length * 0.04),
      hold = o.keep ? full : this.stay(full, o.noskip || this.G.free);
    e.el.classList.toggle('more', hold > 1e5);
    while (w < hold) {
      w += this.G.dt;
      if (!o.noskip && this.skip(w > full)) break;
      yield null;
    }
    if (o.keep) return e;
    e.off();
    yield 0.2;
  }
  bubble(who, c) {
    const el = mk('div', 'talk ' + c);
    this.tagsE.append(el);
    const b = {
      el,
      who,
      ay: /below/.test(c) ? -0.3 : 1.12,
      dead: 0,
      off: () => {
        el.classList.remove('on');
        b.dead = 0.25;
      },
    };
    this.talks.push(b);
    el.offsetWidth;
    el.classList.add('on');
    return b;
  }
  // the loudspeaker of a plane. The English line is spoken, the Chinese one stands below it
  *pa(k, o = {}) {
    const p = this.G.text[k],
      [zh, en] = p,
      au = this.G.audio;
    let e = this.paE;
    if (!e) {
      e = this.paE = this.add('pa', `<small><b></b>${this.T('fa0')}</small><p></p><p class="zh"></p>`);
      e.offsetWidth;
      e.classList.add('on');
      au.play('chime', { v: 0.95 });
      yield 1.0;
    }
    const [a, b] = e.querySelectorAll('p');
    this.G.heard('a', p[this.G.lang]);
    let t = 0,
      n = -1;
    e.classList.remove('more');
    e.classList.add('say');
    while (t < 1) {
      t = Math.min(1, t + (this.G.dt * 27) / en.length);
      if (this.skip()) t = 1;
      const m = Math.floor(t * en.length);
      if (m !== n) {
        if (m % 3 === 0 && /[A-Za-z0-9]/.test(en[m - 1] ?? '')) au.play('pa', { v: 0.6, rate: 0.9 + ((m * 7) % 5) * 0.05 });
        n = m;
        a.innerHTML = part(en, m);
        b.innerHTML = part(zh, Math.ceil(t * zh.length));
      }
      yield null;
    }
    e.classList.remove('say');
    const full = o.hold ?? 0.9 + en.length * 0.021,
      hold = this.stay(full, this.G.free);
    e.classList.toggle('more', hold > 1e5);
    let w = 0;
    while (w < hold) {
      w += this.G.dt;
      if (this.skip(w > full)) break;
      yield null;
    }
  }
  // the loudspeaker lights up a sign: in the head of its panel, or alone in the same place
  *notice(k) {
    const own = !this.paE,
      e = this.paE ?? this.add('pa', '<small></small>'),
      h = e.querySelector('small'),
      was = h.innerHTML;
    h.innerHTML = `<b></b>${this.T(k)}`;
    e.offsetWidth;
    e.classList.add('on', 'lamp');
    let t = 0;
    while (t < 2.4 && !(own && this.paE)) {
      t += this.G.dt;
      yield null;
    }
    e.classList.remove('lamp');
    if (!own) h.innerHTML = was;
    else {
      e.classList.remove('on');
      setTimeout(() => e.remove(), 500);
    }
  }
  paOff() {
    const e = this.paE;
    if (!e) return;
    this.paE = null;
    e.classList.remove('on');
    setTimeout(() => e.remove(), 500);
  }
  // a small label that follows a place in the world
  tag(html, pos, cls = '', o = {}) {
    const el = mk('div', 'tag ' + cls, html);
    this.tagsE.append(el);
    const t = {
      el,
      pos,
      a: o.a ?? 1,
      ax: o.ax ?? 0.5,
      ay: o.ay ?? 0.5,
      lim: o.lim ?? /note|price|lay|lt/.test(cls),
      soft: cls === 'lt',
      off: () => {
        t.dead = 1;
        el.remove();
      },
    };
    this.tags.push(t);
    return t;
  }
  update(dt) {
    if (this.hintK && this.hintT !== this.touch) this.hint(this.hintK, this.hintO);
    const S = this.G.stage,
      P = (e, v, ax, ay, lim) => {
        const q = S.project(typeof v === 'function' ? v() : v),
          w = e.offsetWidth,
          h = e.offsetHeight;
        let x = q.x - w * ax,
          y = q.y - h * ay;
        if (lim) {
          x = clamp(x, 10, S.w - w - 10);
          if (lim !== 2) y = clamp(y, 8, S.h - h - 60 * this.u);
        }
        e.style.translate = `${x.toFixed(1)}px ${y.toFixed(1)}px`;
        return q.on;
      };
    this.tags = this.tags.filter(t => !t.dead);
    // labels that belong to things step back behind what is being said
    const said = this.tags.some(t => t.soft && t.a > 0.01)
      ? this.talks.filter(b => !b.dead).map(b => b.el.getBoundingClientRect())
      : [];
    if (this.subR) said.push(this.subR);
    for (const t of this.tags) {
      let a = P(t.el, t.pos, t.ax, t.ay, t.lim ? 2 : 0) ? t.a : 0;
      if (a && t.soft && said.length) {
        const b = t.el.getBoundingClientRect();
        if (said.some(z => b.top < z.bottom + 6 && b.bottom > z.top - 6 && b.left < z.right + 12 && b.right > z.left - 12))
          a *= 0.12;
      }
      t.el.style.opacity = a;
    }
    for (const b of this.talks) {
      P(b.el, b.who, 0.5, b.ay, true);
      if (b.dead > 0) {
        b.dead -= dt;
        if (b.dead <= 0) {
          b.el.remove();
          b.gone = 1;
        }
      }
    }
    this.talks = this.talks.filter(b => !b.gone);
    if (this.cap > 1 || S.w < S.h) this.apart();
  }
  // in a narrow window, or with large texts, the hint goes above the small sign in the corner
  apart() {
    const h = this.hintE,
      a = h.firstChild?.getBoundingClientRect?.(),
      b = this.stateE.getBoundingClientRect(),
      up = this.up ?? 0,
      n =
        a && b.width && this.stateE.classList.contains('on') && a.left < b.right + 8 && a.bottom + up > b.top - 4
          ? a.bottom + up - b.top + 8 * this.u
          : 0;
    if (Math.abs(n - up) > 0.5) {
      this.up = n;
      h.style.translate = `0 ${-n}px`;
    }
  }
  // the phrase to sing: five lines, a dot for every note with the key on it
  staff(a, o = {}) {
    const u = this.u,
      n = a.length,
      d = Math.min(62, 760 / n, ((this.G.stage.w / u) * 0.96 - 40) / n),
      W = (n * d + 40) * u,
      H = 146 * u,
      X = i => (20 + d * (i + 0.5)) * u,
      Y = v => H - 26 * u - (v - 1) * 23.5 * u;
    let s = `<svg width="${W}" height="${H}">`;
    for (let k = 1; k <= 5; k++)
      s += `<line x1="${10 * u}" x2="${W - 10 * u}" y1="${Y(k)}" y2="${Y(k)}" stroke="#ffd48a" stroke-opacity=".22"/>`;
    if (!o.blind)
      s += `<polyline points="${a.map((v, i) => X(i) + ',' + Y(v)).join(' ')}" fill="none" stroke="#ffd48a" stroke-opacity=".35" stroke-width="${2 * u}"/>`;
    s +=
      a
        .map(
          (v, i) =>
            `<g data-i="${i}"${o.blind ? '' : ` data-n="${v - 1}"`}><circle cx="${X(i)}" cy="${o.blind ? H / 2 : Y(v)}" r="${15 * u}" fill="#2a1a0e" stroke="#ffc65a" stroke-width="${2 * u}"/><text x="${X(i)}" y="${o.blind ? H / 2 : Y(v)}" fill="#ffdf9e">${o.blind ? '' : this.nn(v - 1)}</text></g>`,
        )
        .join('') + '</svg>';
    if (o.again) s += `<button class="hear"><kbd>${esc(this.G.input.name('hear'))}</kbd>${this.T('k_hear')}</button>`;
    this.staffE.innerHTML = s;
    this.staffE.classList.remove('yes', 'bad');
    this.staffE.classList.add('on');
    this.st = { a, X, Y, blind: o.blind };
  }
  // the note that was sung instead: heard, but not this one. It stands higher or lower than the one that is wanted
  miss(i, v) {
    const q = this.st,
      u = this.u,
      S = this.staffE.querySelector('svg');
    if (!q || q.blind || !S || i >= q.a.length) return;
    S.querySelector('.miss')?.remove();
    const g = document.createElementNS('http://www.w3.org/2000/svg', 'g');
    g.setAttribute('class', 'miss');
    g.innerHTML = `<circle cx="${q.X(i)}" cy="${q.Y(v)}" r="${14 * u}" fill="#26323a" stroke="#a9c3d2" stroke-width="${2 * u}"/><text x="${q.X(i)}" y="${q.Y(v)}" fill="#d5e6ef">${this.nn(v - 1)}</text>`;
    S.append(g);
    setTimeout(() => g.remove(), 900);
  }
  // that was it
  yes() {
    const e = this.staffE;
    e.classList.remove('yes');
    e.offsetWidth;
    e.classList.add('yes');
    this.G.audio.play('yes', { v: 0.8 });
  }
  lit(i, c = '#ffc65a', t = '#3a2008') {
    const g = this.staffE.querySelector(`[data-i="${i}"]`);
    if (g) {
      g.children[0].setAttribute('fill', c);
      g.children[1].setAttribute('fill', t);
    }
  }
  unlit() {
    this.staffE.querySelectorAll('g').forEach(g => {
      g.children[0].setAttribute('fill', '#2a1a0e');
      g.children[1].setAttribute('fill', '#ffdf9e');
    });
  }
  flash(i) {
    const g = this.staffE.querySelector(`[data-i="${i}"]`);
    if (!g) return;
    const c = g.children[0],
      f = c.getAttribute('fill');
    c.setAttribute('fill', '#fff');
    setTimeout(() => {
      if (c.getAttribute('fill') === '#fff') c.setAttribute('fill', f);
    }, 240);
  }
  bad() {
    this.staffE.classList.remove('bad');
    this.staffE.offsetWidth;
    this.staffE.classList.add('bad');
  }
  staffOff() {
    this.staffE.classList.remove('on');
  }
  // at: where on the screen, in percent. In chapter nine somebody sits at the left
  lyre(on, at = 50) {
    this.lyreE.style.left = at + '%';
    $('#ui').classList.toggle('low', on);
    this.lyreE.classList.toggle('on', on);
    this.lyreE.querySelector('.own').textContent = this.T('sing');
    this.lyreE.querySelectorAll('b').forEach((b, i) => (b.textContent = this.G.input.name('n' + (i + 1))));
  }
  twang(i) {
    const b = this.lyreE.querySelector(`[data-n="${i + 1}"]`);
    if (b) {
      b.classList.remove('hit');
      b.offsetWidth;
      b.classList.add('hit');
    }
  }
  next(i) {
    this.lyreE.querySelectorAll('button').forEach(b => b.classList.toggle('go', b.dataset.n === String(i + 1)));
  }
  *card(n, mid) {
    this.carding = true;
    const [z, e] = this.G.content.chapters[n - 1],
      zh = this.G.lang === 0;
    this.wipe(true);
    yield 0.85;
    mid && mid();
    this.cardE.innerHTML = `<small>${this.T('chapter', { n: zh ? '一二三四五六七八九十'[n - 1] : n })}</small><h2 class="${zh ? '' : 'en'}">${zh ? z : e}</h2><p>${zh ? e : z}</p>`;
    this.cardE.classList.add('on');
    let t = 0;
    while (t < 2.3) {
      t += this.G.dt;
      if (t > 0.5 && this.skip()) break;
      yield null;
    }
    this.cardE.classList.remove('on');
    yield 0.4;
    this.wipe(false);
    yield 0.35;
    this.carding = false;
  }
  wipe(on) {
    if (on) {
      this.wipeE.classList.add('vis');
      this.wipeE.offsetWidth;
      this.wipeE.classList.add('on');
      this.G.audio.play('swish', { v: 0.5 });
      this.wt = 0;
    } else {
      this.wipeE.classList.remove('on');
      this.wt = 1;
      setTimeout(() => {
        if (this.wt) this.wipeE.classList.remove('vis');
      }, 900);
    }
  }
  // pick one of several sentences; returns its number
  *choose(list, at = (i, n) => [50, 60 + i * 11]) {
    const E = list.map((s, i) => {
      const b = mk('button', 'choice', `<kbd>${this.nn(i)}</kbd><span>${esc(s)}</span>`);
      const [x, y] = at(i, list.length);
      b.style.visibility = 'hidden';
      this.extraE.append(b);
      b.at = [x, y];
      return b;
    });
    {
      const W = this.G.stage.w,
        H = this.G.stage.h,
        g = 10 * this.u;
      let low = -1e9,
        B = E.map(b => {
          const t = b.lastChild;
          if (t.offsetHeight > parseFloat(getComputedStyle(t).lineHeight) * 1.5)
            b.style.fontSize = 'calc(var(--u)*21.5*var(--cap))';
          const w = b.offsetWidth,
            h = b.offsetHeight,
            x = clamp((b.at[0] / 100) * W - w / 2, 8, Math.max(8, W - w - 8));
          let y = (b.at[1] / 100) * H - h / 2;
          if (list.length > 1 && b.at[0] === E[0].at[0]) {
            y = Math.max(y, low);
            low = y + h + g;
          }
          return { b, x, y, h };
        });
      const over = Math.max(0, ...B.map(q => q.y + q.h - (H - 14 * this.u)));
      for (const q of B) {
        q.b.style.left = q.x + 'px';
        q.b.style.top = q.y - over + 'px';
        q.b.style.visibility = '';
      }
    }
    let r = -1;
    E.forEach((b, i) =>
      b.addEventListener('pointerdown', e => {
        e.stopPropagation();
        r = i;
      }),
    );
    this.choosing = list.length;
    while (r < 0) {
      for (const n of this.G.input.notes) if (n < list.length) r = n;
      if (list.length === 1 && (this.G.input.used('act') || this.G.input.took('enter'))) r = 0;
      yield null;
    }
    this.choosing = 0;
    const q = E[r].getBoundingClientRect();
    this.last = { x: q.left, y: q.top, w: q.width, h: q.height };
    E.forEach(b => b.remove());
    return r;
  }
  // the player writes a line. done gets it, or null when it was put away. Has to begin with a click, or a phone does not show its letters
  write(panel, old, done) {
    const q = mk(
        'form',
        'write',
        `<input type="text" autocomplete="off" spellcheck="false" enterkeyhint="done" aria-label="${this.T('e18')}">` +
          `<div><button class="big">${this.T('e19')}</button><button type="button" class="lnk">${this.T('e20')}</button></div>`,
      ),
      [I, ok, no] = q.querySelectorAll('input, button'),
      most = this.G.num.leaveLong * 2,
      // a Chinese character is as wide as two letters
      cut = s => {
        let n = 0,
          r = '';
        for (const c of s) {
          n += c > '\u2e7f' ? 2 : 1;
          if (n > most) break;
          r += c;
        }
        return r;
      },
      fits = () => {
        const s = cut(I.value);
        if (s !== I.value) I.value = s;
        ok.disabled = !s.trim();
      },
      end = s => {
        I.blur();
        q.remove();
        panel.classList.remove('writes');
        done(s, I.value);
      };
    I.value = old;
    fits();
    I.addEventListener('input', e => e.isComposing || fits());
    I.addEventListener('compositionend', fits);
    // what is typed here is not for the bird
    for (const k of ['keydown', 'keyup', 'click']) q.addEventListener(k, e => e.stopPropagation());
    q.addEventListener('keydown', e => e.key === 'Escape' && !e.isComposing && end(null));
    no.addEventListener('click', () => end(null));
    q.addEventListener('submit', e => {
      e.preventDefault();
      if (I.value.trim()) end(cut(I.value).trim());
    });
    panel.classList.add('writes');
    panel.append(q);
    I.focus();
  }
  // the letters of a sentence, each for itself, on a dark cloud. What stands in [ ] is marked with keep. o.head: whose thought it is, then the cloud hangs over that head
  letters(src, x0, y0, W, color, o = {}) {
    const u = this.u,
      zh = this.G.lang === 0,
      fs = (zh ? 34 : 31) * u * (1 + (this.cap - 1) * 0.6),
      box = this.add('', '');
    box.style.cssText = `position:absolute;left:${x0}px;top:${y0}px;width:${W}px;font-size:${fs}px;line-height:1.5;text-align:center;text-wrap:balance;visibility:hidden`;
    const plain = [];
    let keep = false;
    for (const c of src) {
      if (c === '[') keep = true;
      else if (c === ']') keep = false;
      else plain.push({ c, keep });
    }
    box.innerHTML = plain
      .map(p => `<span>${p.c === ' ' ? '&nbsp;' : p.c}</span>`)
      .join('')
      .replace(/<span>&nbsp;<\/span>/g, '<span> </span>');
    const B = box.getBoundingClientRect();
    let R0 = [...box.children].map(e => e.getBoundingClientRect());
    box.remove();
    if (o.head) {
      const up = Math.max(16 * u, o.head.y - 66 * u - B.height) - y0;
      R0 = R0.map(r => ({ left: r.left, top: r.top + up, width: r.width }));
      y0 += up;
    }
    const xs = Math.min(...R0.map(r => r.left)),
      xe = Math.max(...R0.map(r => r.left + r.width)),
      cloud = this.add('cloud' + (o.head ? '' : ' own'), '');
    cloud.style.cssText =
      `left:${xs - 24 * u}px;top:${y0 - 4 * u}px;width:${xe - xs + 48 * u}px;height:${B.height + 8 * u}px;` +
      (o.head ? `--tx:${o.head.x - xs + 24 * u}px` : '');
    cloud.offsetWidth;
    cloud.classList.add('on');
    const L = plain.map((p, i) => {
      const r = R0[i],
        e = this.add('ch', p.c === ' ' ? '' : p.c);
      e.style.fontSize = fs + 'px';
      if (color) {
        e.style.color = color;
      }
      return { e, c: p.c, keep: p.keep, x: r.left, y: r.top, w: r.width, vx: 0, vy: 0, a: 0, va: 0, on: false };
    });
    const put = q => (q.e.style.transform = `translate(${q.x}px,${q.y}px) rotate(${q.a}rad)`);
    L.forEach(put);
    return { L, cloud, plain, fs, put };
  }
  add(cls, html, parent) {
    const e = mk('div', cls, html);
    (parent || this.extraE).append(e);
    return e;
  }
  clear() {
    this.tags.forEach(t => t.el.remove());
    this.tags = [];
    this.talks.forEach(t => t.el.remove());
    this.talks = [];
    this.extraE.innerHTML = '';
    this.staffOff();
    this.cardE.classList.remove('on');
    this.lyre(false);
    this.paE = null;
    this.off();
    this.saying = false;
    this.hint(null);
    this.marksE.innerHTML = '';
    this.choosing = 0;
  }
}
export { mk, esc, part, $ };
