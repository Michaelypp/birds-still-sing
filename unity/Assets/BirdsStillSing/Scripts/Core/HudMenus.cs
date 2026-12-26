using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BirdsStillSing
{
    /// <summary>The pages over the picture: title, pause, settings, keys, and the lines said so far.</summary>
    public partial class Hud
    {
        /// <summary>Draws the open page once more, and where Esc leads from it. Both empty when no page is open.</summary>
        public Action page, pageUp;
        static bool CanQuit => !Application.isEditor && Application.platform != RuntimePlatform.WebGLPlayer;

        /// <summary>A line of text that can be clicked; main is the big golden one. Gives back its width.</summary>
        public float Button(Transform parent, string s, float x, float y, float size, bool main, Action act, bool middle = false, bool enabled = true)
        {
            var t = Txt(parent, s, main ? song : kai, size, main ? Ink : M.Ui("#e9cf9d", enabled ? 1 : .3f), TextAnchor.MiddleCenter, false, !main && enabled);
            Vector2 f = Fit(t);
            float px = (main ? 1.5f : .3f) * size * u, w = f.x + px * 2, h = f.y + (main ? 26 : 14) * u;
            if (middle)
                x -= w / 2;
            var hit = Box(parent, "button");
            Put(hit, x, y, w, h);
            if (main)
            {
                var p = Plate(hit, Gold, h / 2 / u);
                Put(p.rectTransform, 0, 0, w, h);
            }

            t.transform.SetParent(hit, false);
            Put(t.rectTransform, 0, 0, w, h);
            if (enabled)
                OnClick(hit, act);
            return w;
        }

        public void CloseMenu()
        {
            page = pageUp = null;
            G.input.ask = null;
            asked = null;
            Empty(menuR);
            clicks.RemoveAll(c => !c.r || !c.r.gameObject.activeInHierarchy);
        }

        /// <summary>Starts a page: a dark veil and a heading. Gives back the height at which it goes on.</summary>
        float Page(Action again, Action up, string head, float height)
        {
            string a = asked;
            CloseMenu();
            asked = a;
            page = again;
            pageUp = up;
            float W = G.stage.w, H = G.stage.h, y = Mathf.Max(14 * u, (H - height * u) / 2);
            var veil = Img(menuR, null, Veil(.047f, .035f, .024f, .94f));
            Put(veil.rectTransform, 0, 0, W, H);
            if (head == null)
                return y;
            var t = Txt(menuR, head, song, 30, Gold, TextAnchor.MiddleCenter, false, false);
            Put(t.rectTransform, 0, y, W, 44 * u);
            return y + 56 * u;
        }

        // ------------------------------------------------------------ title
        /// <summary>The title on two lines, broken where it is best said.</summary>
        static string Two(string s)
        {
            int i = s.IndexOf(' ') < 0 ? Mathf.Max(1, s.Length - 3) : 0;
            if (i == 0)
            {
                string[] w = s.Split(' ');
                int n = (w.Length + 1) / 2;
                return string.Join(" ", w, 0, n) + "\n" + string.Join(" ", w, n, w.Length - n);
            }

            return s.Substring(0, i) + "\n" + s.Substring(i);
        }

        public void TitleMenu(bool chapters)
        {
            CloseMenu();
            float W = G.stage.w, H = G.stage.h;
            bool en = G.content.lang == 1, tall = W < H;
            int cols = en || tall ? 2 : 3, rows = (Game.Count + cols - 1) / cols;
            float x = W * (tall ? .07f : .085f), size = chapters ? 82 : en ? 104 : 118, two = size * 2.42f + (chapters ? 12 : 0), y = tall ? 44 * u : (H - (two + (chapters ? 170 + rows * 42 : 300)) * u) / 2;
            var t = Txt(menuR, Two(T("title")), song, size, M.Ui("#fff0cf"), TextAnchor.UpperLeft, false, false);
            t.lineSpacing = en ? .73f : .76f;
            Put(t.rectTransform, x, y, 600 * u, 200 * u);
            y += two * u;
            // a narrow window has no room for these above the list
            if (chapters && tall)
                y += 16 * u;
            else
            {
                var s = Txt(menuR, G.content.PairOf("title", en ? 0 : 1), song, 30, Gold, TextAnchor.UpperLeft, false, false);
                Put(s.rectTransform, x, y, 500 * u, 40 * u);
                y += 44 * u;
                var d = Txt(menuR, T("sub"), kai, 23, M.Ui("#d8c19a"), TextAnchor.UpperLeft, false, false);
                Put(d.rectTransform, x, y, 500 * u, 34 * u);
                y += 66 * u;
            }

            int max = Mathf.Max(1, G.save.chapter);
            if (chapters)
            {
                pageUp = () => TitleMenu(false);
                for (int i = 0; i < Game.Count; i++)
                {
                    int n = i + 1;
                    Button(menuR, n + " · " + G.content.Chapter(n, G.content.lang), x + i % cols * (en ? 235 : 165) * u - 6 * u, y + i / cols * 42 * u, 20, false, () => G.Goto(n), false, n <= max);
                }

                y += (rows * 42 + 14) * u;
                float w = Button(menuR, "← " + T("back"), x - 6 * u, y, 21, false, () => TitleMenu(false));   // 返回
                Button(menuR, T("log"), x + w + 18 * u, y, 21, false, () => LogPage(() => TitleMenu(true)));   // 台词回看
                return;
            }

            Button(menuR, T(max > 1 ? "continue" : "begin"), x, y, 30, true, () => G.Goto(Mathf.Min(Game.Count, max)));
            y += 80 * u;
            float q = x - 6 * u;
            if (max > 1)
                q += Button(menuR, T("chapters"), q, y, 21, false, () => TitleMenu(true)) + 18 * u;
            q += Button(menuR, T("settings"), q, y, 21, false, () => SettingsPage(() => TitleMenu(false))) + 18 * u;   // 设置
            if (CanQuit)
                Button(menuR, T("quit"), q, y, 21, false, Application.Quit);
            y += 48 * u;
            var e = Txt(menuR, Named(T("pluck")) + "\n" + T("ears"), kai, 18, M.Ui("#d8c19a", .7f), TextAnchor.UpperLeft, false, false);   // 按 1–5，或者拨一拨笼子 / 建议戴耳机 · 约 15 分钟
            Put(e.rectTransform, x, y, 500 * u, 60 * u);
        }

        // ------------------------------------------------------------ pause
        public void PausePage()
        {
            float W = G.stage.w, y = Page(PausePage, () => G.Pause(false), null, CanQuit ? 340 : 292);
            Button(menuR, T("resume"), W / 2, y, 30, true, () => G.Pause(false), true);
            y += 84 * u;
            Action<string, Action> line = (k, act) =>
            {
                Button(menuR, T(k), W / 2, y, 21, false, act, true);
                y += 48 * u;
            }

            ;
            line("log", () => LogPage(PausePage));
            line("settings", () => SettingsPage(PausePage));
            line("again", () =>
            {
                G.Pause(false);
                G.Goto(G.chapter.n);
            });
            line("home", () =>
            {
                G.Pause(false);
                G.Title();
            });
            if (CanQuit)
                line("quit", Application.Quit);
        }

        // ------------------------------------------------------------ settings
        RectTransform volFill;

        public void SettingsPage(Action back)
        {
            Save s = G.save;
            float W = G.stage.w, w = Mathf.Min(620 * u, W * .92f), x = (W - w) / 2, y = Page(() => SettingsPage(back), back, T("settings"), 470);   // 设置
            Action<string> label = k =>
            {
                var t = Txt(menuR, T(k), kai, 20, Paper, TextAnchor.MiddleLeft, false, false);
                Put(t.rectTransform, x, y, w, 40 * u);
                Put(Img(menuR, null, new Color(1, 1, 1, .08f)).rectTransform, x, y + 45 * u, w, 1.2f * u);
            }

            ;
            label("volume");
            {
                float v = 220 * u, x0 = x + w - v, y0 = y + 16 * u;
                Put(Plate(menuR, new Color(1, 1, 1, .2f), 4).rectTransform, x0, y0, v, 8 * u);
                volFill = Plate(menuR, Gold, 4).rectTransform;
                Put(volFill, x0, y0, v * s.volume, 8 * u);
                var hit = Box(menuR, "volume");
                Put(hit, x0 - 10 * u, y0 - 16 * u, v + 20 * u, 40 * u);
                OnClick(hit, () =>
                {
                    s.volume = M.Clamp((G.input.pointer.x - x0) / v);
                    G.sound.Volume(s.volume);
                    G.Store();
                    Put(volFill, x0, y0, v * s.volume, 8 * u);
                });
            }

            y += 50 * u;
            // one row with several answers, the chosen one in gold
            Action<string, string[], int, Action<int>> row = (k, list, now, set) =>
            {
                label(k);
                float r = x + w;
                for (int i = list.Length - 1; i >= 0; i--)
                {
                    int n = i;
                    var hit = Box(menuR, k + i);
                    bool on = i == now;
                    if (on)
                        Plate(hit, Gold, 16).name = "on";
                    var t = Txt(hit, list[i], kai, 18, on ? Ink : M.Ui("#d8c19a"), TextAnchor.MiddleCenter, false, false);
                    float q = Fit(t).x + 32 * u;
                    Put(hit, r - q, y + 4 * u, q, 33 * u);
                    foreach (Transform z in hit)
                        Put((RectTransform)z, 0, 0, q, 33 * u);
                    OnClick(hit, () =>
                    {
                        set(n);
                        G.Store();
                        Resize(G.stage.w, G.stage.h);
                        page();
                    });
                    r -= q + 3 * u;
                }

                y += 50 * u;
            }

            ;
            row("cap", new[] { T("cap0"), T("cap1"), T("cap2") }, s.cap, i => s.cap = i);   // 字幕大小 / 标准 / 大 / 特大
            row("stay", new[] { T("stay0"), T("stay1"), T("stay2").Replace("{k}", KeyName("act")) }, s.stay, i => s.stay = i);   // 字幕停留 / 标准 / 久一点 / 按{k}才走
            string[] yes = { T("off"), T("on") };   // 关 / 开
            row("tips", yes, s.tips ? 1 : 0, i => s.tips = i == 1);
            row("marks", yes, s.marks ? 1 : 0, i => s.marks = i == 1);
            label("keys");
            string keys = "";
            for (int i = 0; i < 5; i++)
                keys += KeyOf(i) + " ";
            var b = Txt(menuR, keys + KeyName("act") + " …", kai, 19, M.Ui("#e9cf9d"), TextAnchor.MiddleRight, false, false);
            float bw = Fit(b).x;
            Put(b.rectTransform, x + w - bw, y, bw, 40 * u);
            var open = Box(menuR, "keys");
            Put(open, x + w - bw - 8 * u, y, bw + 16 * u, 40 * u);
            OnClick(open, () => KeysPage(back));
            y += 52 * u;
            var demo = Txt(menuR, T("h2"), kai, 30 * cap, Paper, TextAnchor.MiddleCenter, false, false);   // 至少我妈是这么说的。
            Put(demo.rectTransform, 0, y, W, 62 * u);
            y += 66 * u;
            Button(menuR, T("back"), W / 2, y, 21, false, back, true);   // 返回
        }

        // ------------------------------------------------------------ keys
        string asked;

        /// <summary>Click on a key, then press another one. If that one did something else, the two change places.</summary>
        public void KeysPage(Action back)
        {
            Action up = () =>
            {
                asked = null;
                SettingsPage(back);
            }

            ;
            bool tall = G.stage.w < G.stage.h;
            string[] A = GameInput.Actions;
            int per = tall ? A.Length : (A.Length + 1) / 2;
            float W = G.stage.w, gap = 34 * u, w = Mathf.Min((tall ? 420 : 700) * u, W * .92f), c = tall ? w : (w - gap) / 2, x0 = (W - w) / 2, y0 = Page(() => KeysPage(back), up, T("keys"), per * 42 + 170);   // 按键
            for (int i = 0; i < A.Length; i++)
            {
                string a = A[i];
                float x = x0 + (tall ? 0 : i % 2 * (c + gap)), y = y0 + (tall ? i : i / 2) * 42 * u;
                var t = Txt(menuR, i < 5 ? T("k_n").Replace("{n}", (i + 1).ToString()) : T("k_" + a), kai, 18, Paper, TextAnchor.MiddleLeft, false, false);   // 音 {n}
                Put(t.rectTransform, x, y, c, 34 * u);
                Put(Img(menuR, null, new Color(1, 1, 1, .08f)).rectTransform, x, y + 37 * u, c, 1.2f * u);
                bool wait = asked == a;
                var hit = Box(menuR, "key " + a);
                var p = Plate(hit, wait ? Color.white : Gold, 7);
                var k = Txt(hit, wait ? T("press") : KeyName(a), hei, 16, Ink, TextAnchor.MiddleCenter, false, false);   // 按一个键…
                float q = Mathf.Max(66 * u, Fit(k).x + 24 * u);
                Put(hit, x + c - q, y + 1 * u, q, 31 * u);
                Put(p.rectTransform, 0, 0, q, 31 * u);
                Put(k.rectTransform, 0, 0, q, 30 * u);
                OnClick(hit, () =>
                {
                    asked = a;
                    KeysPage(back);
                    G.input.ask = key =>
                    {
                        asked = null;
                        if (key != Key.None)
                        {
                            G.input.Set(a, key);
                            G.save.keys = G.input.Keep();
                            G.Store();
                            Resize(G.stage.w, G.stage.h);
                        }

                        KeysPage(back);
                    }

                    ;
                });
            }

            float z = y0 + per * 42 * u + 4 * u;
            var n = Txt(menuR, T("arrows"), kai, 16, M.Ui("#a48f6d"), TextAnchor.MiddleCenter, false, false);   // 方向键一直都能用。
            Put(n.rectTransform, 0, z, W, 24 * u);
            z += 32 * u;
            Button(menuR, T("reset"), W / 2 - 80 * u, z, 21, false, () =>
            {
                G.input.Usually();
                G.save.keys = "";
                G.Store();
                Resize(G.stage.w, G.stage.h);
                KeysPage(back);
            }

            , true);
            Button(menuR, T("back"), W / 2 + 80 * u, z, 21, false, up, true);   // 返回
        }

        // ------------------------------------------------------------ lines so far
        int logFrom, logCount;
        bool logOpen;
        float turned;

        /// <summary>Everything that was said, chapter by chapter, also what somebody only thought. The wheel turns the pages.</summary>
        public void LogPage(Action back)
        {
            logFrom = -1;
            Log(back);
        }

        void Log(Action back)
        {
            var all = new List<KeyValuePair<char, string>>();
            for (int n = 1; n <= Game.Count; n++)
                if (G.save.said.TryGetValue(n, out var l) && l.Count > 0)
                {
                    all.Add(new KeyValuePair<char, string>('h', G.content.T("chapter", "n", G.content.lang == 0 ? Zh(n) : n.ToString()) + " " + G.content.Chapter(n, G.content.lang)));
                    foreach (string s in l)
                        if (s.Length > 1)
                            all.Add(new KeyValuePair<char, string>(s[0], s.Substring(1)));
                }

            float W = G.stage.w, H = G.stage.h, w = Mathf.Min(760 * u, W * .88f), x = (W - w) / 2, y = Page(() => Log(back), back, T("log"), 640), end = Mathf.Min(H - 74 * u, y + 520 * u);   // 台词回看
            logOpen = true;
            logCount = all.Count;
            if (all.Count == 0)
                all.Add(new KeyValuePair<char, string>('n', T("nolog")));   // 还没有台词。
            float size = 20 * cap;
            Func<int, float> high = i =>
            {
                bool h = all[i].Key == 'h';
                string s = Even(all[i].Value, h ? song : kai, h ? 22 : size, w - 22 * u);
                int lines = 1;
                foreach (char q in s)
                    if (q == '\n')
                        lines++;
                return h ? 52 * u : lines * size * 1.42f * u + 4 * u;
            }

            ;
            // the first time the end is shown, because that is what was missed
            int last = all.Count;
            float room = 0;
            while (last > 0 && room + high(last - 1) <= end - y)
                room += high(--last);
            if (logFrom < 0 || logFrom > last)
                logFrom = last;
            int j = logFrom;
            float z = y;
            for (; j < all.Count; j++)
            {
                float h = high(j);
                if (z + h > end + 1)
                    break;
                char k = all[j].Key;
                bool head = k == 'h';
                string c = head ? "#ffc65a" : k == 'b' ? "#fff4dc" : k == 'u' ? "#ffcf9a" : k == 'm' ? "#9ffbe6" : k == 't' ? "#a48f6d" : k == 'a' ? "#a9c8e2" : "#cdbb9b", bar = k == 'b' ? "#ffe0a0" : k == 'u' ? "#ff9f6a" : k == 'm' ? "#4fb9a5" : k == 't' ? "#6b5d46" : k == 'a' ? "#5d8db5" : null;
                if (bar != null)
                    Put(Img(menuR, null, M.Ui(bar)).rectTransform, x, z + 3 * u, 3 * u, h - 7 * u);
                var t = Txt(menuR, Even(all[j].Value, head ? song : kai, head ? 22 : size, w - 22 * u), head ? song : kai, head ? 22 : size, M.Ui(c), head ? TextAnchor.LowerLeft : TextAnchor.UpperLeft, false, false);
                Put(t.rectTransform, x + (head ? 0 : 18 * u), z, w, h - (head ? 6 * u : 0));
                z += h;
            }

            if (logFrom > 0)
                Button(menuR, "▲", x + w + 6 * u, y, 18, false, () => Wheel(1));
            if (j < all.Count)
                Button(menuR, "▼", x + w + 6 * u, end - 34 * u, 18, false, () => Wheel(-1));
            Button(menuR, T("back"), W / 2, end + 16 * u, 21, false, () =>
            {
                logOpen = false;
                back();
            }

            , true);
            Action leave = back;
            pageUp = () =>
            {
                logOpen = false;
                leave();
            }

            ;
        }

        /// <summary>The mouse wheel was turned. One notch is 1 or 120, depending on the project settings; a touch pad sends many small steps.</summary>
        public void Wheel(float d)
        {
            if (!logOpen || page == null || d == 0)
                return;
            if (Mathf.Abs(d) > 20)
                d /= 120;
            if (d * turned < 0)
                turned = 0;
            turned += d;
            int step = (int)turned;
            if (step == 0)
                return;
            turned -= step;
            int n = Mathf.Clamp(logFrom - step * 3, 0, logCount);
            if (n == logFrom)
                return;
            logFrom = n;
            page();
        }
    }
}
