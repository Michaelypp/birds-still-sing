// The pause menu, the settings, the keys and the lines said so far. The Unity version has the same pages in HudMenus.cs.
import { mk, esc, $ } from './ui.js';
export const ACTIONS = ['n1', 'n2', 'n3', 'n4', 'n5', 'act', 'tab', 'hear', 'fast', 'shut', 'up', 'down', 'left', 'right'];
export class Menus {
  constructor(G) {
    this.G = G;
    this.E = G.ui.menuE;
    this.up = null;
  }
  T(k, o) {
    return this.G.ui.T(k, o);
  }
  // one page over the picture. acts: what the buttons do; up: where Esc leads
  page(html, acts, up) {
    const m = this.E;
    this.up = up;
    m.innerHTML = `<div class="pause">${html}</div>`;
    m.classList.add('on');
    m.onclick = e => {
      const b = e.target.closest('button');
      if (!b) return;
      const a = b.dataset.a,
        s = b.closest('.seg')?.dataset.id;
      if (a) acts[a]?.(b);
      else if (s) {
        this.G.save[s] = +b.dataset.v;
        this.G.store();
        this.G.ui.scale(this.G.stage.w, this.G.stage.h);
        b.parentNode.querySelectorAll('button').forEach(x => x.classList.toggle('on', x === b));
      }
    };
  }
  close() {
    this.up = null;
    this.G.rebind = null;
    this.E.classList.remove('on');
    this.E.innerHTML = '';
    this.E.onclick = null;
  }
  esc() {
    if (this.G.rebind) {
      this.G.rebind = null;
      this.keys(this.home);
    } else if (this.up) this.up();
  }
  pause() {
    const { G } = this,
      T = k => this.T(k),
      go = f => () => {
        G.resume();
        f && f();
      };
    this.home = () => this.pause();
    this.page(
      `<button class="big" data-a="go">${T('resume')}</button><button class="lnk" data-a="log">${T('log')}</button><button class="lnk" data-a="set">${T('settings')}</button><button class="lnk" data-a="re">${T('again')}</button><button class="lnk" data-a="ti">${T('home')}</button>`,
      {
        go: go(),
        log: () => this.log(),
        set: () => this.settings(() => this.pause()),
        re: go(() => G.goto(G.chapter.n)),
        ti: go(() => G.home()),
      },
      go(),
    );
  }
  row(k, id, list, cur) {
    return `<div class="row"><span>${this.T(k)}</span><div class="seg" data-id="${id}">${list.map((t, i) => `<button data-v="${i}" class="${i === (+cur || 0) ? 'on' : ''}">${t}</button>`).join('')}</div></div>`;
  }
  settings(back) {
    const { G } = this,
      T = (k, o) => this.T(k, o),
      s = G.save;
    this.home = back;
    const on = [T('off'), T('on')];
    this.page(
      `<h3>${T('settings')}</h3><div class="rows"><label class="row"><span>${T('volume')}</span><input id="vol" type="range" min="0" max="100" value="${Math.round(s.vol * 100)}"></label>${this.row('cap', 'cap', [T('cap0'), T('cap1'), T('cap2')], s.cap)}${this.row('stay', 'stay', [T('stay0'), T('stay1'), T('stay2', { k: G.input.name('act') })], s.stay)}${this.row('tips', 'tips', on, s.tips)}${this.row('marks', 'marks', on, s.marks)}<div class="row"><span>${T('keys')}</span><button class="lnk" data-a="keys">${['n1', 'n2', 'n3', 'n4', 'n5', 'act'].map(a => esc(G.input.name(a))).join(' ')} …</button></div></div><p class="demo"><span>${T('h2')}</span></p><button class="lnk" data-a="back">${T('back')}</button>`,
      { back, keys: () => this.keys(back) },
      back,
    );
    $('#vol').oninput = e => {
      s.vol = e.target.value / 100;
      G.audio.setVol(s.vol);
      G.store();
    };
  }
  // press a key for something: if another action had it, the two change places
  keys(back) {
    const { G } = this,
      I = G.input,
      T = (k, o) => this.T(k, o),
      up = () => this.settings(back);
    this.home = back;
    this.page(
      `<h3>${T('keys')}</h3><div class="rows cols">${ACTIONS.map(a => `<div class="row"><span>${/^n\d/.test(a) ? T('k_n', { n: a[1] }) : T('k_' + a)}</span><button class="keycap" data-a="set" data-k="${a}">${esc(I.name(a))}</button></div>`).join('')}</div><small>${T('arrows')}</small><button class="lnk" data-a="reset">${T('reset')}</button><button class="lnk" data-a="back">${T('back')}</button>`,
      {
        back: up,
        reset: () => {
          G.save.keys = {};
          G.store();
          this.keys(back);
        },
        set: b => {
          this.E.querySelectorAll('.wait').forEach(x => {
            x.classList.remove('wait');
            x.textContent = I.name(x.dataset.k);
          });
          b.classList.add('wait');
          b.textContent = T('press');
          G.rebind = (code, label) => {
            G.rebind = null;
            I.set(b.dataset.k, code, label);
            this.keys(back);
          };
        },
      },
      up,
    );
  }
  // everything that was said, chapter by chapter, also what somebody only thought
  log(back = () => this.pause()) {
    const { G } = this,
      z = G.lang === 0,
      S = G.save.said || {};
    const h = G.content.chapters
      .map((c, i) =>
        S[i + 1]?.length
          ? `<h4>${G.ui.T('chapter', { n: z ? '一二三四五六七八九十'[i] : i + 1 })} ${c[G.lang]}</h4>` +
            S[i + 1].map(([c, s]) => `<p class="${c}">${esc(s)}</p>`).join('')
          : '',
      )
      .join('');
    this.page(
      `<h3>${this.T('log')}</h3><div class="log" tabindex="0">${h || `<p>${this.T('nolog')}</p>`}</div><button class="lnk" data-a="back">${this.T('back')}</button>`,
      { back },
      back,
    );
    this.E.querySelector('.log').scrollTop = 1e6;
  }
}
