// Plays the 94 little sounds and the music, which is written as text in content.json: 1-5 notes, a-e an octave up, A-E an octave down, x a hit, . a rest.
import { clamp } from './engine.js';
export class Sound {
  constructor() {
    this.buf = {};
    this.vol = 0.9;
    this.tr = [];
    this.step = 0;
    this.next = 0;
    this.bpm = 90;
    this.log = [];
    try {
      this.ctx = new (window.AudioContext || window.webkitAudioContext)();
      this.out = this.ctx.createGain();
      const c = this.ctx.createDynamicsCompressor();
      c.threshold.value = -14;
      c.ratio.value = 4;
      this.out.connect(c);
      c.connect(this.ctx.destination);
      this.mus = this.ctx.createGain();
      this.mlp = this.ctx.createBiquadFilter();
      this.mlp.type = 'lowpass';
      this.mlp.frequency.value = 20000;
      this.mus.connect(this.mlp);
      this.mlp.connect(this.out);
      this.lpf = this.ctx.createBiquadFilter();
      this.lpf.type = 'lowpass';
      this.lpf.frequency.value = 20000;
      this.sfx = this.ctx.createGain();
      this.sfx.connect(this.lpf);
      this.lpf.connect(this.out);
      this.out.gain.value = this.vol;
    } catch (e) {
      this.ctx = null;
    }
  }
  async load(ab, prog) {
    const d = new DataView(ab),
      n = d.getUint32(0, true),
      ix = JSON.parse(new TextDecoder().decode(new Uint8Array(ab, 4, n)));
    let k = 0;
    if (!this.ctx) return;
    await Promise.all(
      ix.map(async ([name, o, l]) => {
        try {
          const b = await this.ctx.decodeAudioData(ab.slice(4 + n + o, 4 + n + o + l)),
            x = b.getChannelData(0);
          let i = 0;
          while (i < x.length && Math.abs(x[i]) < 0.004) i++;
          this.buf[name] = { b, o: Math.max(0, i / b.sampleRate - 0.001) };
        } catch (e) {}
        prog && prog(++k / ix.length);
      }),
    );
  }
  unlock() {
    if (this.ctx && this.ctx.state !== 'running') this.ctx.resume();
  }
  setVol(v) {
    this.vol = clamp(v);
    if (this.ctx) this.out.gain.value = this.vol;
  }
  muffle(k) {
    if (this.ctx)
      (this.lpf.frequency.setTargetAtTime(k > 0 ? 20000 * Math.pow(0.035, k) : 20000, this.ctx.currentTime, 0.06),
        this.mus.gain.setTargetAtTime(1 - 0.7 * k, this.ctx.currentTime, 0.08));
  }
  // the music steps back so that somebody quiet can be heard
  hush(k) {
    if (this.ctx)
      (this.mlp.frequency.setTargetAtTime(k > 0 ? 20000 * Math.pow(0.022, k) : 20000, this.ctx.currentTime, 0.15),
        this.mus.gain.setTargetAtTime(1 - 0.45 * k, this.ctx.currentTime, 0.15));
  }
  play(name, o = {}) {
    this.log.push(name);
    if (this.log.length > 400) this.log.shift();
    const s = this.buf[name];
    if (!s || !this.ctx || this.ctx.state !== 'running') return;
    const c = this.ctx,
      n = c.createBufferSource(),
      g = c.createGain();
    n.buffer = s.b;
    n.playbackRate.value = o.rate ?? 1;
    g.gain.value = o.v ?? 1;
    let q = g;
    if (o.pan && c.createStereoPanner) {
      q = c.createStereoPanner();
      q.pan.value = clamp(o.pan, -1, 1);
      g.connect(q);
    }
    n.connect(g);
    q.connect(o.music ? this.mus : this.sfx);
    n.start(o.when ?? c.currentTime + (o.at ?? 0), s.o);
  }
  note(voice, i, o = {}) {
    if (!o.music && this.seen) this.seen(voice, i, o.pan);
    this.play(voice + (i + 1), { ...o, rate: (o.rate ?? 1) * Math.pow(2, o.o ?? 0) });
  }
  // music
  start(def) {
    this.def = def;
    if (!def) {
      this.tr = [];
      return;
    }
    this.bpm = def.bpm;
    this.tr = def.layers.map(l => ({ v: l.v, g: l.g, gt: l.g, id: l.id, o: l.o ?? 0, p: l.p.replace(/[|\s]/g, '') }));
    this.step = 0;
    this.next = this.ctx ? this.ctx.currentTime + 0.15 : 0;
  }
  layer(id, g) {
    for (const t of this.tr) if (t.id === id) t.gt = g;
  }
  all(k) {
    for (const t of this.tr) t.gt = (this.def.layers.find(l => l.v === t.v && l.id === t.id && (l.o ?? 0) === t.o)?.g ?? 0) * k;
  }
  update(dt) {
    for (const t of this.tr) t.g += (t.gt - t.g) * Math.min(1, dt * 1.5);
    if (!this.ctx || !this.tr.length || this.ctx.state !== 'running') return;
    const c = this.ctx.currentTime,
      d = (60 / this.bpm / 4) * 2;
    if (this.next < c - 0.3) this.next = c + 0.05;
    while (this.next < c + 0.14) {
      for (const t of this.tr) {
        const h = t.p[this.step % t.p.length];
        if (h === '.' || t.g < 0.004) continue;
        let i = '12345'.indexOf(h),
          o = t.o;
        if (i < 0) {
          i = 'abcde'.indexOf(h);
          if (i >= 0) o++;
          else {
            i = 'ABCDE'.indexOf(h);
            if (i >= 0) o--;
          }
        }
        if (h === 'x') this.play(t.v, { v: t.g, when: this.next, music: 1 });
        else if (i >= 0) this.note(t.v, i, { v: t.g * (0.85 + (0.15 * ((this.step * 7) % 3)) / 2), o, when: this.next, music: 1 });
      }
      this.step++;
      this.next += d * (this.def.swing ? (this.step % 2 ? 1.12 : 0.88) : 1);
    }
  }
}
