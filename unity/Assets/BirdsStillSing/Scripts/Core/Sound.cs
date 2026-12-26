using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>
    /// Plays the little sounds in Data/Sounds and the music, which is written as text in content.json:
    /// 1-5 notes, a-e an octave higher, A-E an octave lower, x a hit, . a rest. To change a sound, replace the file and keep its name.
    /// </summary>
    public class Sound
    {
        class Track
        {
            public string v, p, id;
            public float g, want, full;
            public int o;
        }

        class Voice
        {
            public AudioSource s;
            public AudioLowPassFilter f;
            public bool music;
        }

        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        readonly List<Voice> pool = new List<Voice>();
        int turn;
        List<Track> tracks = new List<Track>();
        int step;
        double next;
        public float bpm = 90;
        float muffled, hushed;
        /// <summary>Told about every note that somebody sings: voice, note, left or right.</summary>
        public System.Action<string, int, float> seen;
        /// <summary>The last sounds that were played, for tests.</summary>
        public readonly List<string> log = new List<string>();

        public Sound(Transform owner)
        {
            AudioListener.pause = false;
            foreach (var c in Files.All<AudioClip>())
                clips[c.name] = c;
            for (int i = 0; i < 44; i++)
            {
                var g = new GameObject("voice " + i);
                g.transform.SetParent(owner, false);
                var s = g.AddComponent<AudioSource>();
                s.playOnAwake = false;
                s.spatialBlend = 0;
                var f = g.AddComponent<AudioLowPassFilter>();
                f.enabled = false;
                pool.Add(new Voice { s = s, f = f });
            }
        }

        public void Volume(float v)
        {
            AudioListener.volume = Mathf.Clamp01(v);
        }

        public void Pause(bool on)
        {
            AudioListener.pause = on;
        }

        public void Play(string name, float v = 1, float rate = 1, float pan = 0, float at = 0)
        {
            Start(name, v, rate, pan, at > 0 ? AudioSettings.dspTime + at : -1, false);
        }

        /// <summary>A note 0-4 of an instrument: bird, reed, flock, bar, mum, perfect, toy, kal, mar, low. o moves it by octaves, at lets it come later.</summary>
        public void Note(string voice, int i, float v = 1, float pan = 0, int o = 0, float at = 0)
        {
            seen?.Invoke(voice, i, pan);
            Start(voice + (i + 1), v, Mathf.Pow(2, o), pan, at > 0 ? AudioSettings.dspTime + at : -1, false);
        }

        void Start(string name, float v, float rate, float pan, double when, bool music)
        {
            log.Add(name);
            if (log.Count > 400)
                log.RemoveAt(0);
            if (!clips.TryGetValue(name, out AudioClip c))
                return;
            Voice q = null;
            for (int k = 0; k < pool.Count; k++)
            {
                var x = pool[(turn + k) % pool.Count];
                if (!x.s.isPlaying)
                {
                    q = x;
                    turn = (turn + k + 1) % pool.Count;
                    break;
                }
            }

            if (q == null)
            {
                q = pool[turn];
                turn = (turn + 1) % pool.Count;
                q.s.Stop();
            }

            q.music = music;
            float cut = music ? hushed : muffled;
            q.f.enabled = cut > .02f;
            q.f.cutoffFrequency = Cutoff(cut, music);
            q.s.clip = c;
            q.s.volume = Mathf.Clamp01(v * (music ? (1 - .45f * hushed) * (1 - .7f * muffled) : 1));
            q.s.pitch = rate;
            q.s.panStereo = Mathf.Clamp(pan, -1, 1);
            if (when > 0)
                q.s.PlayScheduled(when);
            else
                q.s.Play();
        }

        static float Cutoff(float k, bool music)
        {
            return Mathf.Clamp(20000 * Mathf.Pow(music ? .022f : .035f, k), 200, 22000);
        }

        /// <summary>Under the paper: everything sounds dull.</summary>
        public void Muffle(float k)
        {
            if (Mathf.Abs(k - muffled) < .01f)
                return;
            muffled = k;
            foreach (var q in pool)
                if (!q.music)
                {
                    q.f.enabled = k > .02f;
                    q.f.cutoffFrequency = Cutoff(k, false);
                }
        }

        /// <summary>The music steps back so that somebody quiet can be heard.</summary>
        public void Hush(float k)
        {
            hushed = k;
            foreach (var q in pool)
                if (q.music)
                {
                    q.f.enabled = k > .02f;
                    q.f.cutoffFrequency = Cutoff(k, true);
                }
        }

        public void Music(Dictionary<string, object> def)
        {
            tracks = new List<Track>();
            if (def == null)
                return;
            bpm = (float)(double)def["bpm"];
            foreach (Dictionary<string, object> l in (List<object>)def["layers"])
            {
                float g = (float)(double)l["g"];
                tracks.Add(new Track { v = (string)l["v"], g = g, want = g, full = g, id = l.ContainsKey("id") ? (string)l["id"] : null, o = l.ContainsKey("o") ? (int)(double)l["o"] : 0, p = ((string)l["p"]).Replace("|", "").Replace(" ", "") });
            }

            step = 0;
            next = AudioSettings.dspTime + .15;
        }

        public void Layer(string id, float g)
        {
            foreach (var t in tracks)
                if (t.id == id)
                    t.want = g;
        }

        /// <summary>All layers louder or softer; 1 is as written.</summary>
        public void All(float k)
        {
            foreach (var t in tracks)
                t.want = t.full * k;
        }

        public void Tick(float dt)
        {
            foreach (var t in tracks)
                t.g += (t.want - t.g) * Mathf.Min(1, dt * 1.5f);
            if (tracks.Count == 0)
                return;
            double now = AudioSettings.dspTime, d = 60.0 / bpm / 2;
            if (next < now - .3)
                next = now + .05;
            while (next < now + .14)
            {
                foreach (var t in tracks)
                {
                    char h = t.p[step % t.p.Length];
                    if (h == '.' || t.g < .004f)
                        continue;
                    if (h == 'x')
                    {
                        Start(t.v, t.g, 1, 0, next, true);
                        continue;
                    }

                    int i = "12345".IndexOf(h), o = t.o;
                    if (i < 0)
                    {
                        i = "abcde".IndexOf(h);
                        if (i >= 0)
                            o++;
                        else
                        {
                            i = "ABCDE".IndexOf(h);
                            o--;
                        }
                    }

                    if (i >= 0)
                        Start(t.v + (i + 1), t.g * (.85f + .15f * (step * 7 % 3) / 2f), Mathf.Pow(2, o), 0, next, true);
                }

                step++;
                next += d;
            }
        }
    }
}
