// The sound of the films: what the scenes wrote down while they were filmed, and music in the same notation as content.json, played by the game's own instruments.
// 1-5 notes, a-e an octave up, A-E an octave down, x a hit, . a rest. Eight signs are a bar, sixteen with r: 2.
import fs from 'fs';
import path from 'path';
import { execFileSync, spawnSync } from 'child_process';
const BAR = 2.5;
// [first bar, bars, voice, loudness, notes, more]. o: octaves up, r: 2 for sixteenths, to: loudness at the end, cut: beat in the last bar where it breaks off
const TRAILER = [
  // the cage
  [0, 5, 'kal', 0.24, '3.......|1.3.4.3.|1.3.5.3.|2.4.5.4.|1.3.4.2.'],
  [1, 4, 'low', 0.32, '1.......|A.......|2.......|1.......'],
  [2, 3, 'mar', 0.12, '....3...|....5...|........', { o: 1 }],
  // in the air
  [5, 2, 'mar', 0.33, '1.4.a.4.|2.4.b.4.'],
  [5, 2, 'low', 0.39, '1...2...|3...2...'],
  [5, 2, 'kal', 0.2, '....5...|4...3...', { o: 1 }],
  // the class
  [7, 4, 'low', 0.3, '1...4...|1...5...|1...4...|1.1.4.5.'],
  [7, 4, 'mar', 0.2, '..3...3.|..4...4.|..3...3.|..5...5.'],
  [9, 2, 'tick', 0.35, 'x.x.x.x.|xxxxxxxx'],
  [9.5, 1.5, 'perfect', 0.05, '1345a5431345a543|2345b5432345b543', { r: 2, to: 0.2 }],
  [10, 1, 'kick', 0.34, 'x.x.x.x.'],
  [11, 1, 'kal', 0.13, '....1...'],
  // the party, broken off, under water, and back
  [12, 2, 'kick', 0.61, 'x.x.x.x.|x.x.x.x.', { cut: 1.7 }],
  [12, 2, 'clap', 0.46, '..x...x.|..x...x.', { cut: 1.7 }],
  [12, 2, 'open', 0.9, '.x.x.x.x|.x.x.x.x', { cut: 1.7 }],
  [12, 2, 'hat', 0.55, 'x.xxx.xxx.xxx.xx', { r: 2, cut: 1.7 }],
  [12, 2, 'low', 0.6, 'E.5.E.5.E.5.E.55|1.a.1.a.1.a.1.2.', { r: 2, cut: 1.7 }],
  [12, 2, 'chk', 0.85, '..5.5..5..5.5.5.|..1.1..1..1.1.1.', { r: 2, cut: 1.7 }],
  [12, 2, 'mar', 0.5, 'e..d..b.a...b...|d..b..a.5.......', { r: 2, cut: 1.7 }],
  [14, 1, 'kick', 0.43, 'x.x.x.x.'],
  [14, 1, 'low', 0.45, '2.b.2.b.2.b.2.3.', { r: 2 }],
  [14, 1, 'chk', 0.4, '..2.2..2..2.2.2.', { r: 2 }],
  [15, 1, 'kick', 0.2, 'x.x...x.'],
  [15.72, 0.28, 'kick', 0.61, 'x.x.x.x.'],
  [15.72, 0.28, 'clap', 0.49, 'x.x.x.x.'],
  [15.72, 0.28, 'mar', 0.5, 'd.b.d.e.d.b.d.e.', { r: 2 }],
  // the call
  [16, 2, 'kal', 0.17, '3.......|5.......'],
  [18.75, 1, 'kal', 0.12, '1...'],
  // the applications
  [20, 4, 'tick', 0.63, 'x.x.x.x.|x.x.x.x.|xxxxxxxx|xxxxxxxx', { cut: 3.7 }],
  [20, 4, 'mar', 0.31, '1...2...|1...3...|1.2.1.3.|1.2.1.3.', { cut: 3.7 }],
  [21, 3, 'low', 0.42, '1...1...|1...1...|1.1.1.1.', { cut: 3.7 }],
  [21, 3, 'kick', 0.25, 'x...x...|x.x.x.x.|x.x.x.x.', { to: 0.56, cut: 3.7 }],
  [21, 3, 'mar', 0.06, '5432543254325432|5431543154315431|5432543254315431', { r: 2, o: 1, to: 0.34, cut: 3.7 }],
  // the lift
  [24, 2, 'bar', 0.2, '5...4...|2...1...'],
  [24, 2, 'low', 0.26, '1.......|A.......'],
  // sing first
  [28, 3, 'kal', 0.14, '1.3.4.3.|1.3.5.3.|2.4.5.4.', { to: 0.24 }],
  [29, 2, 'low', 0.26, '1...4...|2...5...'],
  [29.5, 1.5, 'mar', 0.12, '1.3.5.3.|2.4.5.4.', { o: 1 }],
  [30, 1, 'reed', 0.12, '3...5...'],
  // and somebody answers
  [31, 3, 'flock', 0.42, '3.5.4.2.|1..3.5.4|.5.4.2.1'],
  [31, 3, 'kal', 0.27, '1.3.4.3.|1.3.5.3.|2.4.5.4.'],
  [31, 3, 'low', 0.34, '1...4...|1...5...|2...5...'],
  [31, 3, 'mar', 0.16, '1.3.5.3.|1.4.5.4.|2.4.5.4.', { o: 1 }],
  [31, 3, 'bar', 0.16, '1...4...|1...5...|2...5...'],
  [31, 3, 'reed', 0.17, '5.......|3...5...|4...5...'],
  [31, 3, 'kick', 0.2, 'x.x.x.x.|x.x.x.x.|x.x.x.x.'],
  // the title
  [34, 1, 'low', 0.32, '1.......'],
  [34, 2, 'kal', 0.2, '1.......|......3.'],
  [35.625, 1, 'kal', 0.17, '135a.....', { r: 2 }],
  [35.625, 1, 'low', 0.26, '1.......'],
];
const UPRIGHT = [
  // the call: a few notes, then only what happens
  [0, 2, 'kal', 0.13, '3.......|5.......'],
  // the cage
  [4, 1.5, 'kal', 0.27, '1.3.4.3.|1.3.'],
  [4, 1.5, 'low', 0.34, '1.......|A...'],
  [4.5, 1, 'mar', 0.14, '3...5...', { o: 1 }],
  // the plane
  [5.5, 1.25, 'mar', 0.34, '1.4.a.4.|2.'],
  [5.5, 1.25, 'low', 0.36, '1...2...|3.'],
  [5.5, 1.25, 'tick', 0.3, 'x.x.x.x.|x.'],
  // the party, until you laugh
  [6.75, 1, 'kick', 0.6, 'x.x.x.x.', { cut: 3.7 }],
  [6.75, 1, 'clap', 0.46, '..x...x.', { cut: 3.7 }],
  [6.75, 1, 'open', 0.85, '.x.x.x.x', { cut: 3.7 }],
  [6.75, 1, 'hat', 0.55, 'x.xxx.xxx.xxx.xx', { r: 2, cut: 3.7 }],
  [6.75, 1, 'low', 0.6, 'E.5.E.5.E.5.E.55', { r: 2, cut: 3.7 }],
  [6.75, 1, 'chk', 0.85, '..5.5..5..5.5.5.', { r: 2, cut: 3.7 }],
  [6.75, 1, 'mar', 0.5, 'e..d..b.a...b...', { r: 2, cut: 3.7 }],
  // the class
  [8.25, 1, 'low', 0.32, '1...4...'],
  [8.25, 1, 'mar', 0.2, '..3...3.'],
  [9.25, 0.75, 'perfect', 0.08, '1345a5432345', { r: 2, to: 0.22 }],
  [9.25, 0.75, 'kick', 0.4, 'x.x.x.'],
  [9.25, 0.75, 'low', 0.32, '1.4.5.'],
  // the applications
  [10, 2.25, 'tick', 0.6, 'x.x.x.x.|xxxxxxxx|xx', { cut: 0.7 }],
  [10, 2.25, 'mar', 0.3, '1.2.1.3.|1.2.1.3.|1.', { cut: 0.7 }],
  [10, 2.25, 'low', 0.4, '1...1...|1.1.1.1.|1.', { cut: 0.7 }],
  [10, 2.25, 'kick', 0.3, 'x.x.x.x.|x.x.x.x.|x.', { to: 0.5, cut: 0.7 }],
  [10, 2.25, 'mar', 0.06, '5432543254325432|5431543154315431|5432', { r: 2, o: 1, to: 0.34, cut: 0.7 }],
  // the dark
  [13, 1.25, 'kal', 0.16, '1.3.4.3.|1.', { to: 0.24 }],
  [13.25, 1, 'low', 0.26, '1...4...'],
  // and the answer
  [14.25, 1.75, 'flock', 0.42, '3.5.4.2.|1.....'],
  [14.25, 1.75, 'kal', 0.27, '1.3.4.3.|1.3.5.'],
  [14.25, 1.75, 'low', 0.34, '1...4...|1...5.'],
  [14.25, 1.75, 'mar', 0.16, '1.3.5.3.|1.4.5.', { o: 1 }],
  [14.25, 1.75, 'bar', 0.16, '1...4...|1...5.'],
  [14.25, 1.75, 'reed', 0.17, '5.......|3...5.'],
  [14.25, 1.75, 'kick', 0.2, 'x.x.x.x.|x.x.x.'],
  // the title
  [16, 1, 'low', 0.32, '1.......'],
  [16, 2, 'kal', 0.2, '1.......|......3.'],
  [17.75, 0.75, 'kal', 0.17, '135a........', { r: 2 }],
  [17.75, 0.75, 'low', 0.26, '1.....'],
];
// a hand on the volume: how loud a scene is in the whole
const RIDE = {
  flight: 1.35,
  party: 1.15,
  sea: 1.15,
  dark: 0.74,
  chorus: 0.82,
  u_call: 1.25,
  u_cage: 1.2,
  u_flight: 1.3,
  u_dark: 0.85,
  u_chorus: 0.9,
};
export const MUSIC = { trailer: TRAILER, upright: UPRIGHT };
function notes(list) {
  const out = [];
  for (const [from, bars, v, g, p, o = {}] of list) {
    const s = p.replace(/[|\s]/g, ''),
      step = BAR / 8 / (o.r ?? 1),
      n = Math.round((bars * BAR) / step),
      stop = o.cut == null ? 1e9 : (from + bars - 1) * BAR + (o.cut * BAR) / 4;
    for (let k = 0; k < n; k++) {
      const h = s[k % s.length],
        t = from * BAR + k * step;
      if (h === '.' || t >= stop - 1e-6) continue;
      const loud = (g + ((o.to ?? g) - g) * (k / Math.max(1, n - 1))) * (0.88 + 0.12 * ((k * 7) % 3) * 0.5);
      if (h === 'x') out.push([t, v, loud, 1, 0]);
      else {
        const i = '12345abcdeABCDE'.indexOf(h);
        out.push([t, v + ((i % 5) + 1), loud, 2 ** ((o.o ?? 0) + (i > 9 ? -1 : i > 4 ? 1 : 0)), o.pan ?? 0]);
      }
    }
  }
  return out;
}
export async function soundtrack({ p, list, tmp, out, which, fps }) {
  const files = list.map((n, i) => path.join(tmp, `${String(i).padStart(2, '0')}-${n}.mp4`)),
    said = [],
    music = notes(MUSIC[which]);
  let t = 0;
  files.forEach((f, i) => {
    const { n, log } = JSON.parse(fs.readFileSync(f.replace('.mp4', '.json'))),
      k = RIDE[list[i]] ?? 1;
    for (const [at, name, v, ...e] of log) said.push([at + t, name, v * k, ...e]);
    for (const e of music) if (e[0] >= t - 1e-3 && e[0] < t + n / fps - 1e-3) e[2] *= k;
    t += n / fps;
  });
  const wav = path.join(tmp, which + '.wav'),
    b64 = await p.evaluate(
      async (said, music, dur) => {
        const sr = 48000,
          c = new OfflineAudioContext(2, Math.ceil(dur * sr), sr),
          buf = {},
          names = new Set([...said, ...music].map(e => e[1])),
          bus = g => {
            const n = c.createGain();
            n.gain.value = g;
            n.connect(comp);
            return n;
          },
          comp = c.createDynamicsCompressor();
        comp.threshold.value = -14;
        comp.ratio.value = 4;
        comp.connect(c.destination);
        const fx = bus(0.9),
          mus = bus(0.95);
        for (const n of names) {
          const r = await fetch(`/unity/Assets/BirdsStillSing/Data/Sounds/${n}.wav`);
          if (!r.ok) throw new Error('no sound called ' + n);
          buf[n] = await c.decodeAudioData(await r.arrayBuffer());
        }
        const put = ([t, n, v, rate, pan], to) => {
          const s = c.createBufferSource(),
            g = c.createGain(),
            q = c.createStereoPanner();
          s.buffer = buf[n];
          s.playbackRate.value = rate;
          g.gain.value = v;
          q.pan.value = Math.max(-1, Math.min(1, pan));
          s.connect(g).connect(q).connect(to);
          s.start(Math.max(0, t));
        };
        said.forEach(e => put(e, fx));
        music.forEach(e => put(e, mus));
        const r = await c.startRendering(),
          L = r.getChannelData(0),
          R = r.getChannelData(1),
          a = new Int16Array(L.length * 2);
        for (let i = 0; i < L.length; i++) {
          a[2 * i] = Math.max(-1, Math.min(1, L[i] * 0.8)) * 32767;
          a[2 * i + 1] = Math.max(-1, Math.min(1, R[i] * 0.8)) * 32767;
        }
        let s = '';
        const u = new Uint8Array(a.buffer);
        for (let i = 0; i < u.length; i += 32768) s += String.fromCharCode(...u.subarray(i, i + 32768));
        return btoa(s);
      },
      said,
      music,
      t,
    ),
    pcm = Buffer.from(b64, 'base64'),
    head = Buffer.alloc(44);
  head.write('RIFF', 0);
  head.writeUInt32LE(36 + pcm.length, 4);
  head.write('WAVEfmt ', 8);
  head.writeUInt32LE(16, 16);
  head.writeUInt16LE(1, 20);
  head.writeUInt16LE(2, 22);
  head.writeUInt32LE(48000, 24);
  head.writeUInt32LE(192000, 28);
  head.writeUInt16LE(4, 32);
  head.writeUInt16LE(16, 34);
  head.write('data', 36);
  head.writeUInt32LE(pcm.length, 40);
  fs.writeFileSync(wav, Buffer.concat([head, pcm]));
  if (!out) return console.log(wav, t.toFixed(1), 's,', said.length, 'sounds');
  const heard = spawnSync('ffmpeg', ['-hide_banner', '-i', wav, '-af', 'ebur128', '-f', 'null', '-']).stderr.toString(),
    gain = ((which === 'upright' ? -14 : -15.5) - +heard.slice(heard.lastIndexOf('Integrated')).match(/I:\s+(-[\d.]+)/)[1]).toFixed(
      1,
    ),
    txt = path.join(tmp, 'list.txt');
  fs.writeFileSync(txt, files.map(f => `file '${f}'`).join('\n'));
  execFileSync(
    'ffmpeg',
    [
      '-v',
      'error',
      '-y',
      '-f',
      'concat',
      '-safe',
      '0',
      '-i',
      txt,
      '-i',
      wav,
      '-map',
      '0:v',
      '-map',
      '1:a',
      '-c:v',
      'copy',
      '-af',
      `volume=${gain}dB,alimiter=limit=0.84:level=false:attack=3:release=80,afade=t=out:st=${(t - 0.8).toFixed(2)}:d=0.8`,
      '-c:a',
      'aac',
      '-b:a',
      '192k',
      '-movflags',
      '+faststart',
      '-shortest',
      out,
    ],
    { stdio: 'inherit' },
  );
  console.log(out, t.toFixed(1), 's,', said.length, 'sounds');
}
