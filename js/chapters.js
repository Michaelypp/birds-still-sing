import { V, Geo, at, mat, mesh, node, rad } from './engine.js';
import { Chapter } from './chapter.js';
import { NOTE, PERCH } from './actors.js';
import { Home } from './ch1_home.js';
import { Flight } from './ch2_flight.js';
import { Classroom } from './ch3_class.js';
import { Party } from './ch4_party.js';
import { Call } from './ch5_call.js';
import { Sea } from './ch6_sea.js';
import { Shaft } from './ch7_shaft.js';
import { Mine } from './ch8_mine.js';
import { Dawn } from './ch9_dawn.js';
import { Back } from './ch10_back.js';
export const CHAPTERS = [Home, Flight, Classroom, Party, Call, Sea, Shaft, Mine, Dawn, Back];
// The title: the cage in the dark. It can be played.
export class Title extends Chapter {
  build() {
    this.title = true;
    const { S, R } = this;
    S.skyc('#120c08', '#1d120a', '#0a0705');
    S.amb('#3a2c22', '#1c120b');
    S.sun([-0.5, 0.8, 0.45], '#ffb765', 1.5, 1);
    S.fog('#120b07', 11, 26, 1);
    S.light(0, 1.9, 0.55, 0.9, 4.6, '#ffb84a', 0.85);
    S.light(1, 5, 4, -3, 9, '#ff9340', 0.9);
    S.bloom = 1.0;
    S.shSize = 6;
    S.shAt.set(1.9, 1.5, 0);
    const root = node(R, 1.9, 0, 0);
    mesh(R, new Geo().plane(60, 40, '#4a3222', at(0, -0.1, 0, -Math.PI / 2)), mat({ spec: 0.2, gloss: 12 }));
    this.cageAndBird({ parent: root, yaw: -1.05 });
    this.bird.sleep = 1;
    if (S.cam.aspect < 1) S.cut(1.9, 4.1, 11.2, 1.9, 3.75, 0, 28);
    else S.cut(0, 2.0, 11.2, 0, 1.75, 0, 29);
    this.S.drift = 0.1;
    this.glow = this.fx.halo(1.9, 1.5, 0.3, 2.6, '#ffb040', 0.1);
    this.idle = 0;
    this.canSing = true;
    this.ring = 14;
    for (let i = 0; i < 26; i++)
      this.fx.halo(
        -7 + Math.random() * 14,
        -0.05 + Math.random() * 5,
        -5 + Math.random() * 6,
        0.015 + Math.random() * 0.03,
        '#ffcf80',
        0.4,
      );
    this.au.start(this.G.content.music.title);
    this.menu();
  }
  menu(chs = false) {
    const { G } = this,
      m = G.ui.menuE,
      T = k => G.text[k][G.lang],
      en = G.lang === 1,
      s = G.save;
    m.innerHTML =
      `<div class="title${chs ? ' small' : ''}"><h1 class="${en ? 'en' : ''}">${this.G.ui.two(T('title'))}</h1><h3>${en ? G.text.title[0] : G.text.title[1]}</h3><p>${T('sub')}</p>` +
      (chs
        ? `<nav><div class="chs${en ? ' en' : ''}">${G.content.chapters.map((c, i) => `<button data-c="${i + 1}" ${i + 1 > (s.ch || 1) ? 'disabled' : ''}>${i + 1} · ${c[G.lang]}</button>`).join('')}</div><div class="two"><button class="lnk" data-b="1">← ${T('back')}</button><button class="lnk" data-r="1">${T('log')}</button></div></nav>`
        : `<nav><button class="big" data-g="1">${T((s.ch || 1) > 1 ? 'continue' : 'begin')}</button><div class="two">${(s.ch || 1) > 1 ? `<button class="lnk" data-l="1">${T('chapters')}</button>` : ''}<button class="lnk" data-s="1">${T('settings')}</button></div><p style="font-size:calc(var(--u)*18);opacity:.7">${T('pluck')}<br>${T('ears')}</p></nav>`) +
      `</div>`;
    m.classList.add('on');
    m.onclick = e => {
      const d = e.target.closest('button')?.dataset;
      if (!d) return;
      G.audio.unlock();
      if (d.g) G.goto(Math.min(CHAPTERS.length, s.ch || 1));
      if (d.c) G.goto(+d.c);
      if (d.l) this.menu(true);
      if (d.s) this.settings();
      if (d.r)
        G.menus.log(() => {
          G.menus.close();
          this.menu(true);
        });
      if (d.b) this.menu(false);
    };
  }
  settings() {
    this.G.menus.settings(() => {
      this.G.menus.close();
      this.menu();
    });
  }
  onNote(i) {
    this.bird.sleep = 0;
    this.wake = 1;
    this.idle = 0;
    this.sing(i);
  }
  tick(dt, t) {
    this.idle += dt;
    if (this.idle > 12) this.bird.sleep = Math.min(1, this.bird.sleep + dt * 0.7);
    const I = this.inp;
    this.bird.lookAt(
      Math.max(-1, Math.min(1, (I.x / this.S.w - 0.66) * -1.6)),
      Math.max(-0.6, Math.min(0.6, (0.5 - I.y / this.S.h) * 1.2)),
    );
    if (!this.ui.carding && !this.ui.menuE.querySelector('.pause') && (I.has('enter') || (I.has('act') && this.t > 0.5)))
      this.G.goto(Math.min(CHAPTERS.length, this.G.save.ch || 1));
  }
}
