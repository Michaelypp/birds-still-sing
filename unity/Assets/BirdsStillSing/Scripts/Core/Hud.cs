using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace BirdsStillSing
{
    /// <summary>
    /// Everything that is written on the screen: narrator, speech bubbles, hints, the phrase to sing, the five strings. The menus are in HudMenus.cs.
    /// Positions are counted from the top left; u is the size of one point (1 at 720 lines).
    /// </summary>
    public partial class Hud
    {
        public class Bubble
        {
            public RectTransform box;
            public Text text, under;
            public Func<Vector3> who;
            public CanvasGroup g;
            public Color back;
            public float dead, a;
            /// <summary>below: it hangs under the one who speaks.</summary>
            public bool gone, below;
            public void Off()
            {
                if (dead <= 0)
                    dead = .25f;
            }
        }

        public class Tag
        {
            public RectTransform box;
            public Text text;
            public Func<Vector3> pos;
            public CanvasGroup g;
            public float a = 1, ax = .5f, ay = .5f, turn;
            public bool keepIn, dead, soft;
            public Image img, edge;
            public Image[] dots;
            /// <summary>Fills the first n of three circles.</summary>
            public Sprite full, empty;
            public void Count(int n)
            {
                for (int i = 0; dots != null && i < dots.Length; i++)
                    if (dots[i])
                        dots[i].sprite = i < n ? full : empty;
            }

            public void Off()
            {
                dead = true;
                if (box)
                    UnityEngine.Object.Destroy(box.gameObject);
            }
        }

        class Click
        {
            public RectTransform r;
            public Action act;
        }

        readonly Game G;
        public readonly RectTransform root;
        RectTransform tagsR, extraR, marksR, staffR, lyreR, stateR, menuR, topR, wipeR, cardR;
        Text sub;
        CanvasGroup subBack;
        Image subCloud;
        RectTransform hintR;
        string hintNow = "";
        float subA, hintA, staffA;
        bool subOn, hintOn, hintBeat, staffOn;
        public bool lyreOn;
        public Font kai, song, hei;
        public float u = 1;
        /// <summary>Size of the texts to read, from the settings: 1 to 1.5.</summary>
        public float cap = 1;
        readonly List<Tag> tags = new List<Tag>();
        readonly List<Bubble> talks = new List<Bubble>();
        readonly List<Click> clicks = new List<Click>();
        Sprite round, disc, ringS, ringO, softS, cloudS, puffS, glowS, fallS;
        readonly Image[] bars = new Image[9];
        float wipeT = 0;
        bool wipeOn;
        /// <summary>How many choices are open, 0 for none.</summary>
        public int choosing;
        public Rect last;
        public int chosen;
        public Bubble kept;
        public int bubbles => talks.Count;
        public bool HintShown => hintOn;

        /// <summary>The name of the hint that is on the screen.</summary>
        public string HintKey
        {
            get;
            private set;
        }

        /// <summary>True while a chapter's name is shown.</summary>
        public bool carding;
        public static readonly Color Paper = M.Ui("#fff4dc"), Gold = M.Ui("#ffc65a"), Ink = M.Ui("#17110d"), Mint = M.Ui("#9ffbe6"), Dark = M.Ui("#1a0f08");

        public Hud(Game game, Transform owner)
        {
            G = game;
            var g = new GameObject("Hud");
            g.transform.SetParent(owner, false);
            g.layer = 5;
            var c = g.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 10;
            root = (RectTransform)g.transform;
            // without this Unity rounds dark colours in linear light, and dark brown turns red or grey
            c.vertexColorAlwaysGammaSpace = true;
            kai = Files.Get<Font>("kai");
            song = Files.Get<Font>("song");
            hei = Files.Get<Font>("hei");
            MakeSprites();
            tagsR = Full("tags");
            extraR = Full("extra");
            marksR = Full("marks");
            staffR = Box(root, "staff");
            lyreR = Full("strings");
            subCloud = Img(root, cloudS, Veil(.090f, .051f, .027f, .52f), 46);
            subCloud.name = "behind the narrator";
            subBack = subCloud.gameObject.AddComponent<CanvasGroup>();
            subBack.alpha = 0;
            sub = Txt(root, "", kai, 30, Paper, TextAnchor.LowerCenter, true);
            sub.name = "narrator";
            hintR = Box(root, "hint");
            stateR = Box(root, "state");
            menuR = Full("menu");
            topR = Full("top");
            wipeR = Full("wipe");
            cardR = Full("card");
            for (int i = 0; i < 9; i++)
            {
                bars[i] = Img(wipeR, null, M.Ui("#0f0a07"));
            }

            wipeR.gameObject.SetActive(false);
            staffR.gameObject.SetActive(false);
            lyreR.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------ pieces
        /// <summary>A dark veil. Unity mixes in linear light, where half black looks too pale, so its strength is corrected.</summary>
        static Color Veil(float r, float g, float b, float a)
        {
            return new Color(r, g, b, QualitySettings.activeColorSpace == ColorSpace.Linear ? 1 - Mathf.Pow(1 - a, 2.2f) : a);
        }

        public static Color Veil(float a)
        {
            return Veil(Dark.r, Dark.g, Dark.b, a);
        }

        void MakeSprites()
        {
            const int N = 64;
            var a = new Texture2D(N, N, TextureFormat.RGBA32, false);
            var b = new Texture2D(N, N, TextureFormat.RGBA32, false);
            a.wrapMode = b.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float r = M.Hypot(x - 31.5f, y - 31.5f), k = M.Clamp(32 - r);
                    a.SetPixel(x, y, new Color(1, 1, 1, k));
                    b.SetPixel(x, y, new Color(1, 1, 1, k * M.Clamp(r - 24) * (Mathf.Atan2(y - 31.5f, x - 31.5f) > .8f ? .25f : 1)));
                }

            var c = new Texture2D(N, N, TextureFormat.RGBA32, false);
            c.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float r = M.Hypot(x - 31.5f, y - 31.5f) / 44.5f;
                    c.SetPixel(x, y, Veil(1, 1, 1, r < .62f ? M.Lerp(.74f, .25f, r / .62f) : M.Lerp(.25f, 0, (r - .62f) / .38f)));
                }

            var d = new Texture2D(N, N, TextureFormat.RGBA32, false);
            var e = new Texture2D(N, N, TextureFormat.RGBA32, false);
            d.wrapMode = e.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float r = M.Hypot(x - 31.5f, y - 31.5f) / 31.5f, k = M.Clamp(1 - r);
                    d.SetPixel(x, y, new Color(1, 1, 1, M.SS(0, .72f, k)));
                    e.SetPixel(x, y, new Color(1, 1, 1, k * k));
                }

            var o = new Texture2D(N, N, TextureFormat.RGBA32, false);
            o.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float r = M.Hypot(x - 31.5f, y - 31.5f);
                    o.SetPixel(x, y, new Color(1, 1, 1, M.Clamp(32 - r) * M.Clamp(r - 22)));
                }

            var f = new Texture2D(4, N, TextureFormat.RGBA32, false);
            f.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < 4; x++)
                {
                    float q = 1 - y / (N - 1f);
                    f.SetPixel(x, y, Veil(1, 1, 1, q < .3f ? M.Lerp(.66f, .44f, q / .3f) : M.Lerp(.44f, 0, M.Clamp((q - .3f) / .3f))));
                }

            a.Apply();
            b.Apply();
            c.Apply();
            d.Apply();
            e.Apply();
            o.Apply();
            f.Apply();
            fallS = Sprite.Create(f, new Rect(0, 0, 4, N), new Vector2(.5f, .5f), 100);
            ringO = Sprite.Create(o, new Rect(0, 0, N, N), new Vector2(.5f, .5f), 100);
            cloudS = Sprite.Create(d, new Rect(0, 0, N, N), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, new Vector4(31, 31, 31, 31));
            puffS = Sprite.Create(d, new Rect(0, 0, N, N), new Vector2(.5f, .5f), 100);
            glowS = Sprite.Create(e, new Rect(0, 0, N, N), new Vector2(.5f, .5f), 100);
            softS = Sprite.Create(c, new Rect(0, 0, N, N), new Vector2(.5f, .5f), 100);
            round = Sprite.Create(a, new Rect(0, 0, N, N), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, new Vector4(31, 31, 31, 31));
            disc = Sprite.Create(a, new Rect(0, 0, N, N), new Vector2(.5f, .5f), 100);
            ringS = Sprite.Create(b, new Rect(0, 0, N, N), new Vector2(.5f, .5f), 100);
        }

        public RectTransform Box(Transform parent, string name)
        {
            var g = new GameObject(name, typeof(RectTransform))
            { layer = 5 };
            var r = (RectTransform)g.transform;
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = new Vector2(0, 1);
            r.pivot = new Vector2(0, 1);
            r.sizeDelta = Vector2.zero;
            return r;
        }

        RectTransform Full(string name)
        {
            var r = Box(root, name);
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        public static void Put(RectTransform r, float x, float y, float w, float h)
        {
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
        }

        public Image Img(Transform parent, Sprite s, Color c, float radius = 0)
        {
            var r = Box(parent, "image");
            var i = r.gameObject.AddComponent<Image>();
            i.sprite = s;
            i.color = c;
            i.raycastTarget = false;
            if (s && (s == round || s == cloudS))
            {
                i.type = Image.Type.Sliced;
                i.pixelsPerUnitMultiplier = 31f / Mathf.Max(1, radius);
            }

            return i;
        }

        /// <summary>A plate with round corners.</summary>
        public Image Plate(Transform parent, Color c, float radius)
        {
            return Img(parent, round, c, radius * u);
        }

        public Text Txt(Transform parent, string s, Font f, float size, Color c, TextAnchor a = TextAnchor.UpperLeft, bool wrap = false, bool outline = true)
        {
            var r = Box(parent, "text");
            var t = r.gameObject.AddComponent<Text>();
            t.font = f;
            t.fontSize = Mathf.Max(6, Mathf.RoundToInt(size * u));
            t.color = c;
            t.alignment = a;
            t.text = s;
            t.raycastTarget = false;
            t.supportRichText = true;
            t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.lineSpacing = 1.0f;
            if (outline)
            {
                var o = r.gameObject.AddComponent<Outline>();
                o.effectColor = Veil(.62f);
                o.effectDistance = Vector2.one * M.Clamp(size * .05f, .8f, 2.2f) * u;
            }

            return t;
        }

        /// <summary>Size of a text, wrapped at max if it is longer.</summary>
        static Vector2 Fit(Text t, float max = 1e5f)
        {
            t.rectTransform.sizeDelta = new Vector2(max, 0);
            float w = Mathf.Min(max, t.preferredWidth + 1);
            t.horizontalOverflow = t.preferredWidth > max ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            t.rectTransform.sizeDelta = new Vector2(w, 0);
            return new Vector2(w, t.preferredHeight);
        }

        /// <summary>Breaks a text into lines of about the same length, so that no single letter stands alone at the end.</summary>
        public string Even(string s, Font f, float size, float max)
        {
            Func<string, float> wide = q => Wide(q, f, size);
            float all = wide(s);
            if (all <= max || s.IndexOf('\n') >= 0)
                return s;
            float space = wide("n n") - wide("nn");
            var w = new float[s.Length];
            for (int i = 0; i < s.Length; i++)
                w[i] = s[i] == ' ' ? space : wide(s[i].ToString());
            int n = Mathf.CeilToInt(all / max);
            for (float goal = all / n;; goal *= 1.05f)
            {
                var b = new StringBuilder();
                int from = 0, cut = -1, lines = 1;
                float x = 0;
                if (goal > max)
                {
                    goal = max;
                    n = 99;
                }

                for (int i = 0; i < s.Length; i++)
                {
                    if (i > from && Breaks(s, i))
                        cut = i;
                    x += w[i];
                    if (x <= goal || cut <= from || s[i] == ' ')
                        continue;
                    int end = s[cut - 1] == ' ' ? cut - 1 : cut;
                    b.Append(s, from, end - from).Append('\n');
                    lines++;
                    from = cut;
                    x = 0;
                    for (int k = from; k <= i; k++)
                        x += w[k];
                }

                if (lines <= n)
                    return b.Append(s, from, s.Length - from).ToString();
            }
        }

        Text ruler;

        float Wide(string s, Font f, float size)
        {
            if (!ruler)
            {
                ruler = Txt(root, "", f, size, Color.clear, TextAnchor.UpperLeft, false, false);
                ruler.name = "ruler";
                ruler.supportRichText = false;
            }

            ruler.font = f;
            ruler.fontSize = Mathf.Max(6, Mathf.RoundToInt(size * u));
            ruler.text = s;
            float r = ruler.preferredWidth;
            ruler.text = "";
            return r;
        }

        /// <summary>Breaks a long sentence between its parts, behind a comma or a full stop, and inside of a part only if that part alone is too long.</summary>
        string Clauses(string s, Font f, float size, float max)
        {
            if (Wide(s, f, size) <= max)
                return s;
            var b = new StringBuilder();
            string line = "";
            int from = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (i + 1 < s.Length && "，。,.".IndexOf(s[i]) < 0)
                    continue;
                string p = s.Substring(from, i + 1 - from).Trim();
                from = i + 1;
                string gap = line.Length > 0 && p.Length > 0 && p[0] < '\u2E7F' ? " " : "";
                if (line.Length > 0 && Wide(line + gap + p, f, size) > max)
                {
                    b.Append(line).Append('\n');
                    line = gap = "";
                }

                string even = Even(p, f, size, max);
                line += gap + even;
                if (even.IndexOf('\n') >= 0 && i + 1 < s.Length)
                {
                    b.Append(line).Append('\n');
                    line = "";
                }
            }

            return b.Append(line).ToString();
        }

        // a line may end behind a space, and between two Chinese characters unless there is punctuation in the way
        static bool Breaks(string s, int i)
        {
            char a = s[i - 1], b = s[i];
            if (a == ' ')
                return b != ' ';
            return (a > '\u2E7F' || b > '\u2E7F') && b != ' ' && "，。！？：；、）”’》」…,.!?:;)".IndexOf(b) < 0 && "（“‘《「(".IndexOf(a) < 0;
        }

        static string Part(string s, int n)
        {
            if (n >= s.Length)
                return s;
            return s.Substring(0, n) + "<color=#00000000>" + s.Substring(n) + "</color>";
        }

        void OnClick(RectTransform r, Action act)
        {
            clicks.Add(new Click { r = r, act = act });
        }

        /// <summary>The pointer went down here. True if something on the screen wanted it.</summary>
        public bool Down(Vector2 p)
        {
            for (int i = clicks.Count - 1; i >= 0; i--)
            {
                var c = clicks[i];
                if (!c.r)
                {
                    clicks.RemoveAt(i);
                    continue;
                }

                if (page != null && !c.r.IsChildOf(menuR) && !c.r.IsChildOf(topR))
                    continue;
                if (c.r.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(c.r, new Vector2(p.x, Screen.height - p.y), null))
                {
                    c.act();
                    return true;
                }
            }

            return false;
        }

        public static void Empty(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var g = t.GetChild(i).gameObject;
                g.SetActive(false);
                UnityEngine.Object.Destroy(g);
            }
        }

        public void Resize(float w, float h)
        {
            u = w < h ? M.Clamp(Mathf.Min(w / 640, h / 1000), .5f, 3f) : M.Clamp(Mathf.Min(w / 1280, h / 720), .64f, 4f);
            cap = 1 + .25f * G.save.cap;
            sub.fontSize = Mathf.RoundToInt(30 * u * cap);
            subCloud.pixelsPerUnitMultiplier = 31f / (46 * u);
            hintNow = stateNow = "";
            if (lyreOn)
                Lyre(true);
        }

        public string T(string k)
        {
            return G.input.touch ? G.content.Touch(k) : G.content.T(k);
        }

        /// <summary>What stands on the key of an action, and of a note 0-4.</summary>
        public string KeyName(string action)
        {
            return G.input.Name(action, T("space"));   // 空格
        }

        public string KeyOf(int i)
        {
            return KeyName("n" + (i + 1));
        }

        /// <summary>How long a line stays, as the settings say. While the player is busy it cannot wait for a key.</summary>
        public float Stay(float h, bool busy = false)
        {
            return G.save.stay == 1 ? h * 1.7f : G.save.stay == 2 ? (busy ? h * 2 : 1e6f) : h;
        }

        const string More = " <color=#ffc65a>▼</color>";

        // ------------------------------------------------------------ the narrator
        /// <summary>One line at the bottom. Goes on by itself; a key or a click hurries it.</summary>
        public IEnumerator Say(string key, float hold = -1, bool raw = false)
        {
            while (saying)
                yield return null;
            saying = true;
            string s = raw ? key : T(key);
            bool zh = G.content.lang == 0;
            float sp = zh ? 13 : 32, t = 0;
            if (hold < 0)
                hold = zh ? .95f + s.Length * .105f : 1.05f + s.Length * .042f;
            float full = hold;
            hold = Stay(hold, G.free);
            G.Heard('n', s);
            s = Even(s, kai, 30 * cap, G.stage.w * .84f);
            subOn = true;
            while (t * sp < s.Length)
            {
                t += G.dt;
                if (Skip())
                    t = 1e3f;
                sub.text = Part(s, Mathf.FloorToInt(Mathf.Min(t * sp, s.Length)));
                yield return null;
            }

            sub.text = hold > 1e5f ? s + More : s;
            float w = 0;
            while (w < hold)
            {
                w += G.dt;
                if (Skip(w > full))
                    break;
                yield return null;
            }

            subOn = false;
            yield return .28f;
            saying = false;
        }

        /// <summary>Somebody is being narrated right now; the next line waits.</summary>
        public bool saying;

        /// <summary>
        /// A key or a click hurries the words. Somebody who is still flapping or singing with it doesn't mean them, only a press after a short rest does.
        /// late: the words have stood there long enough.
        /// </summary>
        public bool Skip(bool late = false)
        {
            if (G.free)
                return false;
            if (G.chapter != null && G.chapter.Waiting)
                return G.input.Acted() || G.input.Took("enter");
            return Asked("act", late) || Asked("click", late) || G.input.Took("enter");
        }

        bool Asked(string key, bool late)
        {
            return (late || !G.input.Playing(key)) && G.input.Took(key);
        }

        // ------------------------------------------------------------ hints with keycaps
        static readonly string[] Keys = { "空格", "Space", "Tab", "WASD", "1–5", "Arrows", "方向键" };

        /// <summary>Keys are called what they are set to.</summary>
        string Cap(string k)
        {
            if (k == "空格" || k == "Space")
                return KeyName("act");
            if (k == "Tab")
                return KeyName("tab");
            if (k == "1–5" && G.input.Changed("n1", "n5"))
                return KeyOf(0) + " " + KeyOf(1) + " " + KeyOf(2) + " " + KeyOf(3) + " " + KeyOf(4);
            if (k == "WASD" && G.input.Changed("up", "right"))
                return KeyName("up") + " " + KeyName("left") + " " + KeyName("down") + " " + KeyName("right");
            return k;
        }

        string Named(string s)
        {
            foreach (string k in Keys)
                if (s.Contains(k))
                    s = s.Replace(k, Cap(k));
            return s.Replace("[", "").Replace("]", "");
        }

        bool hintTouch, hintShut;
        string hintD;

        /// <summary>beat: the key moves. shut: the hint can be closed. d: a text for {d}.</summary>
        public void Hint(string key, bool beat = false, bool shut = false, string d = null)
        {
            hintTouch = G.input.touch;
            hintShut = shut;
            hintD = d;
            string s = key == null ? null : T(key);
            if (d != null)
                s = s.Replace("{d}", T(d));
            HintRaw(s, beat, shut);
            HintKey = key;
        }

        public void HintRaw(string s, bool beat = false, bool shut = false)
        {
            HintKey = null;
            hintOn = !string.IsNullOrEmpty(s);
            hintBeat = beat;
            string id = s + (shut ? "|x" : "");
            if (!hintOn || id == hintNow)
                return;
            hintNow = id;
            Empty(hintR);
            float v = u * cap, x = 22 * v, H = 44 * v;
            var plate = Plate(hintR, Veil(.72f), 21 * cap);
            int i = 0;
            var run = new StringBuilder();
            Action flush = () =>
            {
                if (run.Length == 0)
                    return;
                var t = Txt(hintR, run.ToString(), kai, 21 * cap, Paper, TextAnchor.MiddleLeft, false, false);
                Vector2 f = Fit(t);
                Put(t.rectTransform, x, 0, f.x, H);
                x += f.x;
                run.Clear();
            }

            ;
            while (i < s.Length)
            {
                string k = null, face = null;
                int close = s[i] == '[' ? s.IndexOf(']', i) : -1;
                // what stands in [ ] looks like a key as well
                if (close > 0)
                {
                    k = s.Substring(i, close + 1 - i);
                    face = k.Substring(1, k.Length - 2);
                }
                else
                    foreach (var q in Keys)
                        if (string.CompareOrdinal(s, i, q, 0, q.Length) == 0)
                        {
                            k = q;
                            face = Cap(q);
                            break;
                        }

                if (k == null)
                {
                    run.Append(s[i++]);
                    continue;
                }

                flush();
                var cap1 = Plate(hintR, Gold, 7 * cap);
                cap1.name = "key";
                var t = Txt(cap1.transform, face, hei, 17 * cap, Ink, TextAnchor.MiddleCenter, false, false);
                Vector2 f = Fit(t);
                Put(cap1.rectTransform, x + 5 * v, 7 * v, f.x + 20 * v, 30 * v);
                Put(t.rectTransform, 0, 0, f.x + 20 * v, 29 * v);
                x += f.x + 30 * v;
                i += k.Length;
            }

            flush();
            if (shut)
            {
                var t = Txt(hintR, KeyName("shut") + "  ×", hei, 15 * cap, new Color(Paper.r, Paper.g, Paper.b, .8f), TextAnchor.MiddleCenter, false, false);
                Vector2 f = Fit(t);
                var p = Plate(hintR, new Color(1, 1, 1, .12f), 7 * cap);
                Put(p.rectTransform, x + 12 * v, 9 * v, f.x + 18 * v, 26 * v);
                t.transform.SetParent(p.transform, false);
                Put(t.rectTransform, 0, 0, f.x + 18 * v, 25 * v);
                OnClick(p.rectTransform, () =>
                {
                    if (hintOn)
                        G.input.Press("shut");
                });
                x += f.x + 22 * v;
            }

            hintR.sizeDelta = new Vector2(x + 22 * v, H);
            Put(plate.rectTransform, 0, 0, x + 22 * v, H);
        }

        // ------------------------------------------------------------ whose turn it is, small in the corner
        Text stateT;
        Image stateDot, statePlate, stateBar;
        string stateKey = "", stateNow = "";
        float stateAge, stateA, stateFill, nudgeT;
        bool stateGo;

        /// <summary>key is the name of a text s_... in content.json. fast: the player may speed up. fill: how much of a pause has passed.</summary>
        public void State(string key, bool fast, float fill, float dt)
        {
            if (key != stateKey)
            {
                stateKey = key;
                stateAge = 0;
            }
            else
                stateAge += dt;
            stateFill = fill;
            if (key == "s_play" && stateAge < .4f)
                return;
            string s = string.IsNullOrEmpty(key) ? "" : Named(T(key));
            if (s.Length > 0 && fast)
                s += " · " + (G.input.touch ? T("s_hold") : T("s_fast").Replace("{k}", KeyName("fast")));   // 按住这里快进 / 按住 {k} 快进
            stateGo = key != "s_play" && key != "s_hum" && key != "s_send" && key != "s_hear";
            stateOn = s.Length > 0;
            if (!stateOn || s == stateNow)
                return;
            stateNow = s;
            float v = u * cap, H = 29 * v;
            if (!stateT)
            {
                statePlate = Plate(stateR, Veil(.40f), 14);
                stateBar = Plate(stateR, Gold, 2);
                stateDot = Img(stateR, disc, Gold);
                stateT = Txt(stateR, "", hei, 14.5f, M.Ui("#f3e2c0"), TextAnchor.MiddleLeft, false, false);
                OnClick(stateR, () => G.input.fastHeld = true);
            }

            stateT.fontSize = Mathf.RoundToInt(14.5f * v);
            stateT.text = s;
            float w = Fit(stateT).x;
            Put(stateT.rectTransform, 30 * v, 0, w, H);
            Put(stateDot.rectTransform, 11 * v, 9.5f * v, 10 * v, 10 * v);
            statePlate.pixelsPerUnitMultiplier = 31f / (14 * v);
            stateR.sizeDelta = new Vector2(w + 44 * v, H);
            Put(statePlate.rectTransform, 0, 0, w + 44 * v, H);
        }

        bool stateOn;

        /// <summary>A key that does nothing right now: the sign shakes.</summary>
        public void Nudge()
        {
            nudgeT = .4f;
        }

        void TickState(float dt, float t)
        {
            stateA = Mathf.MoveTowards(stateA, stateOn ? (stateGo ? .92f : .62f) : 0, dt * 2.6f);
            nudgeT = Mathf.Max(0, nudgeT - dt);
            var g = stateR.GetComponent<CanvasGroup>();
            if (!g)
                g = stateR.gameObject.AddComponent<CanvasGroup>();
            g.alpha = nudgeT > 0 && stateOn ? 1 : stateA;
            if (!stateT)
                return;
            float v = u * cap;
            stateR.anchoredPosition = new Vector2(18 * u + M.Sin(nudgeT * 40) * nudgeT * 16 * u, -(G.stage.h - 14 * u - stateR.sizeDelta.y));
            stateDot.sprite = stateGo ? disc : ringO;
            stateDot.color = stateGo ? new Color(Gold.r, Gold.g, Gold.b, .75f + .25f * M.Sin(t * 5)) : M.Ui("#f3e2c0", .7f);
            stateBar.color = new Color(Gold.r, Gold.g, Gold.b, stateFill > .02f ? 1 : 0);
            Put(stateBar.rectTransform, 30 * v, 24.5f * v, Mathf.Max(4 * v, (stateR.sizeDelta.x - 44 * v) * stateFill), 3 * v);
        }

        // ------------------------------------------------------------ for people who play without sound
        class Mark1
        {
            public RectTransform r;
            public CanvasGroup g;
            public float age, x, y;
            public bool glow;
        }

        readonly List<Mark1> marks = new List<Mark1>();

        /// <summary>Every note as the number of its key: high notes higher up, left and right as they are heard.</summary>
        public void Mark(string voice, int i, float pan)
        {
            if (!G.save.marks)
                return;
            string c = voice == "bird" ? "#ffc65a" : voice == "mum" ? "#ff9f6a" : voice == "toy" || voice == "perfect" ? "#9ffbe6" : voice == "reed" || voice == "flock" ? "#f4e6cf" : null;
            if (c == null)
                return;
            if (marks.Count > 24)
            {
                UnityEngine.Object.Destroy(marks[0].r.gameObject);
                marks.RemoveAt(0);
            }

            var t = Txt(marksR, KeyOf(i), hei, 30 * cap, M.Ui(c), TextAnchor.MiddleCenter);
            var r = t.rectTransform;
            r.pivot = new Vector2(.5f, .5f);
            r.sizeDelta = new Vector2(60, 60) * u;
            marks.Add(new Mark1 { r = r, g = r.gameObject.AddComponent<CanvasGroup>(), x = G.stage.w * (.5f + M.Clamp(pan, -1, 1) * .40f + (M.Rnd() - .5f) * .04f), y = G.stage.h * (.36f - i * .03f) });
        }

        /// <summary>A glow at the edge of the screen: something is over there. p is a place on the screen, also outside of it.</summary>
        public void Edge(Vector3 p, string col)
        {
            float W = G.stage.w, H = G.stage.h;
            if (p.x > 0 && p.x < W && p.y > 0 && p.y < H)
                return;
            var i = Img(marksR, glowS, M.Ui(col, .55f));
            i.rectTransform.pivot = new Vector2(.5f, .5f);
            i.rectTransform.sizeDelta = Vector2.one * 560 * u;
            marks.Add(new Mark1 { r = i.rectTransform, g = i.gameObject.AddComponent<CanvasGroup>(), x = Mathf.Clamp(p.x, 0, W), y = Mathf.Clamp(p.y, 0, H), glow = true });
        }

        void TickMarks(float dt)
        {
            for (int i = marks.Count - 1; i >= 0; i--)
            {
                var m = marks[i];
                m.age += dt;
                float life = m.glow ? 1.7f : 1.1f, k = m.age / life;
                if (k >= 1 || !m.r)
                {
                    if (m.r)
                        UnityEngine.Object.Destroy(m.r.gameObject);
                    marks.RemoveAt(i);
                    continue;
                }

                m.g.alpha = m.glow ? M.SS(0, .25f, k) * (1 - M.SS(.25f, 1, k)) : M.SS(0, .12f, k) * (1 - M.SS(.7f, 1, k));
                m.r.anchoredPosition = new Vector2(m.x, -(m.y - (m.glow ? 0 : 24 * k * u)));
            }
        }

        // ------------------------------------------------------------ somebody speaks
        /// <summary>
        /// The words hang over somebody's head. c: b bird, m machine, mum, mask (half understood). rate: how high the voice is.
        /// A text of two lines is what was said, and small below it what that means.
        /// </summary>
        public IEnumerator Talk(Func<Vector3> who, string key, string c = "b", Action on = null, float hold = -1, bool raw = false, bool keep = false, bool noskip = false, float rate = 1, bool below = false)
        {
            string s = raw ? key : T(key), z = null;
            G.Heard(c == "mum" ? 'u' : c[0], s);
            int cut = s.IndexOf('\n'), n = -1;
            bool zh = G.content.lang == 0 && cut < 0;
            float sp = zh ? 12 : 27, t = 0;
            Bubble b = NewBubble(who, c);
            b.below = below;
            if (hold < 0)
                hold = zh ? .9f + s.Length * .10f : 1f + s.Length * .040f;
            float full = hold;
            if (!keep)
                hold = Stay(hold, noskip || G.free);
            float size = b.text.fontSize / u;
            if (cut >= 0)
            {
                z = Even(s.Substring(cut + 1), b.text.font, size * .78f, BubbleMax);
                s = s.Substring(0, cut);
            }

            s = Even(s, b.text.font, size, BubbleMax);
            string all = z == null ? s : s + "\n" + z;
            SetBubble(b, s, 0, z);
            while (t * sp < all.Length)
            {
                t += G.dt;
                if (!noskip && Skip())
                    t = 1e3f;
                int m = Mathf.Min(all.Length, Mathf.FloorToInt(Mathf.Min(1e5f, t * sp)));
                if (m != n)
                {
                    if (m > 0 && m % (zh ? 1 : 3) == 0 && " \n，。！？….,!?".IndexOf(all[m - 1]) < 0)
                    {
                        G.sound.Play(c == "m" ? "beep" : c == "mum" ? "muh" : "peep", .55f, rate * (.92f + m * 7 % 5 * .05f));
                        on?.Invoke();
                    }

                    n = m;
                    Show(b, s, m, z);
                }

                yield return null;
            }

            Show(b, s, all.Length, z);
            if (hold > 1e5f)
                (z == null ? b.text : b.under).text += More.Replace("#ffc65a", c == "m" ? "#9ffbe6" : "#b07a3a");
            float w = 0;
            while (w < hold)
            {
                w += G.dt;
                if (!noskip && Skip(w > full))
                    break;
                yield return null;
            }

            if (keep)
            {
                kept = b;
                yield break;
            }

            b.Off();
            yield return .2f;
        }

        public Bubble NewBubble(Func<Vector3> who, string c)
        {
            Color back = c == "m" ? M.Ui("#0e1b1d", .93f) : c == "mum" ? M.Ui("#ffe6bd") : c == "mask" ? M.Ui("#f4f1ff") : M.Ui("#fff6e2"), ink = c == "m" ? Mint : c == "mum" ? M.Ui("#4a2912") : c == "mask" ? M.Ui("#241a3a") : M.Ui("#2b1f16");
            var r = Box(tagsR, "bubble");
            var g = r.gameObject.AddComponent<CanvasGroup>();
            g.alpha = 0;
            var tail = Img(r, null, back);
            tail.name = "tail";
            tail.rectTransform.pivot = new Vector2(.5f, .5f);
            tail.rectTransform.localEulerAngles = new Vector3(0, 0, 45);
            if (c == "m")
            {
                var e = Plate(r, M.Ui("#3f7a70"), 9);
                e.name = "edge";
            }

            var p = Plate(r, back, c == "m" ? 8 : 20);
            p.name = "plate";
            bool sans = c == "m" || c == "mask";
            var t = Txt(r, "", sans ? hei : kai, (sans ? 20 : 23) * cap, ink, TextAnchor.UpperLeft, true, false);
            var b = new Bubble { box = r, text = t, who = who, g = g, back = back };
            talks.Add(b);
            return b;
        }

        public float BubbleMax => Mathf.Min(430 * u * cap, G.stage.w * .72f);

        /// <summary>Writes into a bubble. shown: how many letters can be seen already. under: a second line, smaller.</summary>
        public void SetBubble(Bubble b, string s, int shown, string under = null)
        {
            b.text.text = s;
            Vector2 a = Fit(b.text, BubbleMax + 2), e = Vector2.zero;
            if (under != null)
            {
                if (!b.under)
                    b.under = Txt(b.box, "", b.text.font, b.text.fontSize / u * .78f, Color.Lerp(b.text.color, b.back, .28f), TextAnchor.UpperLeft, true, false);
                b.under.text = under;
                e = Fit(b.under, BubbleMax + 2);
            }

            var f = new Vector2(Mathf.Max(a.x, e.x), a.y + e.y);
            float px = 21 * u, py = 11 * u;
            b.box.sizeDelta = new Vector2(f.x + px * 2, f.y + py * 2);
            foreach (Transform q in b.box)
            {
                var r = (RectTransform)q;
                if (q.name == "plate")
                    Put(r, 0, 0, f.x + px * 2, f.y + py * 2);
                else if (q.name == "edge")
                    Put(r, -1.2f * u, -1.2f * u, f.x + px * 2 + 2.4f * u, f.y + py * 2 + 2.4f * u);
                else if (q.name == "tail")
                {
                    r.sizeDelta = new Vector2(19, 19) * u;
                    r.anchoredPosition = new Vector2(f.x / 2 + px, b.below ? -2 * u : -(f.y + py * 2 - 2 * u));
                }
            }

            Put(b.text.rectTransform, px, py, a.x, a.y);
            if (under != null)
                Put(b.under.rectTransform, px, py + a.y, e.x, e.y);
            Show(b, s, shown, under);
        }

        static void Show(Bubble b, string s, int n, string under)
        {
            b.text.text = Part(s, n);
            if (under != null)
                b.under.text = Part(under, Mathf.Max(0, n - s.Length - 1));
        }

        // ------------------------------------------------------------ the loudspeaker of a plane
        class Speaker
        {
            public RectTransform box;
            public CanvasGroup g;
            public Image edge, plate, dot, ring;
            public Text head, en, zh;
            public float a, line;
            public bool say, lamp;
        }

        Speaker pa, paOut, sign;
        /// <summary>The loudspeaker panel is on the screen.</summary>
        public bool Announcing => pa != null;

        /// <summary>An announcement. The English line is spoken, the Chinese one stands below it. The panel stays for the next one until PaOff.</summary>
        public IEnumerator Pa(string key, float hold = -1)
        {
            if (pa == null)
            {
                if (paOut != null && paOut.box)
                    UnityEngine.Object.Destroy(paOut.box.gameObject);
                paOut = null;
                pa = NewSpeaker();
                LayPa(pa, "", "");
                G.sound.Play("chime", .95f);
                yield return 1f;
                if (pa == null)
                    yield break;
            }

            float max = Mathf.Min(990 * u, G.stage.w * .92f) - 52 * u, t = 0;
            string en = Even(G.content.PairOf(key, 1), hei, 21 * cap, max), zh = Even(G.content.PairOf(key, 0), hei, 17.5f * cap, max);
            int n = -1;
            G.Heard('a', T(key));
            LayPa(pa, en, zh);
            pa.say = true;
            while (t < 1)
            {
                t = Mathf.Min(1, t + G.dt * 27 / en.Length);
                if (Skip())
                    t = 1;
                int m = Mathf.FloorToInt(t * en.Length);
                if (m != n)
                {
                    if (m > 0 && m % 3 == 0 && char.IsLetterOrDigit(en[m - 1]))
                        G.sound.Play("pa", .6f, .9f + m * 7 % 5 * .05f);
                    n = m;
                    pa.en.text = Part(en, m);
                    pa.zh.text = Part(zh, Mathf.CeilToInt(t * zh.Length));
                }

                yield return null;
            }

            pa.say = false;
            float full = hold < 0 ? .9f + en.Length * .021f : hold;
            hold = Stay(full, G.free);
            if (hold > 1e5f)
                pa.zh.text = zh + More;
            float w = 0;
            while (w < hold)
            {
                w += G.dt;
                if (Skip(w > full))
                    break;
                yield return null;
            }
        }

        public void PaOff()
        {
            if (pa == null)
                return;
            if (paOut != null && paOut.box)
                UnityEngine.Object.Destroy(paOut.box.gameObject);
            paOut = pa;
            pa = null;
        }

        Speaker NewSpeaker()
        {
            var r = Extra("announcement");
            Color blue = M.Ui("#86bfe9"), back = M.Ui("#0c1a2b");
            var p = new Speaker { box = r, g = r.gameObject.AddComponent<CanvasGroup>(), edge = Plate(r, M.Ui("#5f93bd", .45f), 15), plate = Plate(r, Veil(back.r, back.g, back.b, .92f), 14), ring = Img(r, disc, blue), dot = Img(r, disc, blue) };
            p.g.alpha = 0;
            p.head = Txt(r, T("fa0"), hei, 13.5f, blue, TextAnchor.MiddleLeft, false, false);   // 候鸟航空 · 16 次航班
            p.line = Fit(p.head).y;
            p.en = Txt(r, "", hei, 21 * cap, M.Ui("#eef6ff"), TextAnchor.UpperCenter, true, false);
            p.zh = Txt(r, "", hei, 17.5f * cap, M.Ui("#a9c8e2"), TextAnchor.UpperCenter, true, false);
            return p;
        }

        /// <summary>The loudspeaker lights up a sign for a moment: in the head of its panel, or alone in the same place.</summary>
        public IEnumerator Notice(string key)
        {
            bool own = pa == null;
            var p = pa;
            if (own)
            {
                if (sign != null && sign.box)
                    UnityEngine.Object.Destroy(sign.box.gameObject);
                p = sign = NewSpeaker();
            }

            Lamp(p, T(key));
            if (own)
                LayPa(p, "", "");
            float t = 0;
            while (t < 2.4f && p.box && !(own && pa != null))
            {
                t += G.dt;
                yield return null;
            }

            if (own)
                p.lamp = false;
            else if (p.box)
                Lamp(p, null);
        }

        // s: what it says; without it, back to the name of the flight
        void Lamp(Speaker p, string s)
        {
            p.lamp = s != null;
            Color c = M.Ui(p.lamp ? "#ffcf6a" : "#86bfe9");
            p.head.text = s ?? T("fa0");   // 候鸟航空 · 16 次航班
            p.head.fontSize = Mathf.RoundToInt((p.lamp ? 20 : 13.5f) * u);
            p.head.color = p.dot.color = p.ring.color = c;
            LayHead(p, p.box.sizeDelta.x);
        }

        void LayHead(Speaker p, float w)
        {
            Vector2 h = Fit(p.head);
            float x = (w - h.x - 18 * u) / 2, y = 10 * u + p.line / 2;
            Put(p.dot.rectTransform, x, y - 4 * u, 8 * u, 8 * u);
            Put(p.ring.rectTransform, x - 5 * u, y - 9 * u, 18 * u, 18 * u);
            Put(p.head.rectTransform, x + 18 * u, y - h.y / 2, h.x, h.y);
        }

        void LayPa(Speaker p, string en, string zh)
        {
            float max = Mathf.Min(990 * u, G.stage.w * .92f) - 48 * u, y = 10 * u;
            p.en.text = en;
            p.zh.text = zh;
            Vector2 h = Fit(p.head), a = en == "" ? Vector2.zero : Fit(p.en, max), b = zh == "" ? Vector2.zero : Fit(p.zh, max);
            float w = Mathf.Max(h.x + 18 * u, Mathf.Max(a.x, b.x)) + 52 * u;
            LayHead(p, w);
            y += p.line + 4 * u;
            Put(p.en.rectTransform, (w - a.x) / 2, y, a.x, a.y);
            y += a.y + 3 * u;
            Put(p.zh.rectTransform, (w - b.x) / 2, y, b.x, b.y);
            y += b.y + 10 * u;
            p.box.sizeDelta = new Vector2(w, y);
            Put(p.plate.rectTransform, 0, 0, w, y);
            Put(p.edge.rectTransform, -1.2f * u, -1.2f * u, w + 2.4f * u, y + 2.4f * u);
        }

        void TickPa(Speaker p, bool on, float dt, float t)
        {
            if (!p.box)
                return;
            p.a = Mathf.MoveTowards(p.a, on ? 1 : 0, dt * 3);
            float k = M.SS(0, 1, p.a);
            p.g.alpha = k;
            p.box.anchoredPosition = new Vector2((G.stage.w - p.box.sizeDelta.x) / 2, -(G.stage.h * .065f - (1 - k) * 14 * u));
            Color c = p.dot.color;
            p.dot.color = new Color(c.r, c.g, c.b, p.say || p.lamp ? 1 : .5f);
            p.ring.color = new Color(c.r, c.g, c.b, p.say || p.lamp ? .16f + .10f * M.Sin(t * 9) : 0);
            if (!on && p.a <= 0)
                UnityEngine.Object.Destroy(p.box.gameObject);
        }

        // ------------------------------------------------------------ labels that follow a place in the world
        /// <summary>c: num (a key), price (title and a second line), sign, device (the same on a small dark plate), lt, lay, note, job (flies along, under the notes), pop, awake (a note over a bird), dots (three circles, see Count). size changes the letters of lay.</summary>
        public Tag AddTag(string s, Func<Vector3> pos, string c, float a = 1, float ax = .5f, float ay = .5f, float size = 36)
        {
            var r = Box(tagsR, c);
            var t = new Tag { box = r, pos = pos, a = a, ax = ax, ay = ay, g = r.gameObject.AddComponent<CanvasGroup>(), keepIn = c == "note" || c == "job" || c == "price" || c == "lay" || c == "lt", soft = c == "lt", full = disc, empty = ringO };
            float W, H;
            Vector2 f;
            if (c == "num")
            {
                W = H = 33 * u;
                var e = Img(r, disc, M.Ui("#7a4a12"));
                e.name = "edge";
                Put(e.rectTransform, -2.5f * u, -2.5f * u, W + 5 * u, H + 5 * u);
                t.img = Img(r, disc, M.Ui("#ffd37a"));
                Put(t.img.rectTransform, 0, 0, W, H);
                t.text = Txt(r, s, hei, 17, M.Ui("#4a2b08"), TextAnchor.MiddleCenter, false, false);
                f = Fit(t.text);
                if (f.x > W - 8 * u)
                {
                    W = f.x + 34 * u;
                    e.gameObject.SetActive(false);
                    t.img.sprite = round;
                    t.img.type = Image.Type.Sliced;
                    t.img.pixelsPerUnitMultiplier = 31f / (9 * u);
                    Put(t.img.rectTransform, 0, 0, W, H);
                }

                Put(t.text.rectTransform, 0, 0, W, H);
            }
            else if (c == "price")
            {
                int n = s.IndexOf('\n');
                string s1 = n < 0 ? s : s.Substring(0, n), s2 = n < 0 ? null : s.Substring(n + 1);
                var p = Plate(r, M.Ui("#fff3d6"), 7);
                t.text = Txt(r, s1, kai, 21, M.Ui("#3a2413"), TextAnchor.UpperCenter, false, false);
                f = Fit(t.text);
                W = f.x;
                H = f.y;
                if (s2 != null)
                {
                    var q = Txt(r, s2, kai, 17.5f, M.Ui("#8a6242"), TextAnchor.UpperCenter, false, false);
                    Vector2 g = Fit(q);
                    W = Mathf.Max(W, g.x);
                    Put(q.rectTransform, 0, H + 9 * u, W + 32 * u, g.y);
                    H += g.y + 2 * u;
                }

                Put(t.text.rectTransform, 0, 7 * u, W + 32 * u, f.y);
                W += 32 * u;
                H += 16 * u;
                Put(p.rectTransform, 0, 0, W, H);
            }
            else if (c == "job")
            {
                r.SetAsFirstSibling();
                var p = Plate(r, M.Ui("#1c2731", .8f), 15 * cap);
                t.text = Txt(r, s, hei, 17 * cap, M.Ui("#ffe9c2"), TextAnchor.MiddleCenter, false, false);
                f = Fit(t.text);
                W = f.x + 26 * u * cap;
                H = 32 * u * cap;
                Put(p.rectTransform, 0, 0, W, H);
                Put(t.text.rectTransform, 0, 0, W, H);
            }
            else if (c == "note")
            {
                float big = .5f + .5f * cap;
                var p = Plate(r, new Color(1, 1, 1, .93f), 19 * big);
                t.text = Txt(r, s, hei, 18 * big, M.Ui("#1d1a2a"), TextAnchor.MiddleCenter, false, false);
                f = Fit(t.text);
                W = f.x + 34 * u * big;
                H = 40 * u * big;
                Put(p.rectTransform, 0, 0, W, H);
                Put(t.text.rectTransform, 0, 0, W, H);
            }
            else if (c == "dots")
            {
                W = 57 * u;
                H = 15 * u;
                t.dots = new Image[3];
                for (int i = 0; i < 3; i++)
                {
                    t.dots[i] = Img(r, ringO, M.Ui(s));
                    Put(t.dots[i].rectTransform, i * 21 * u, 0, 15 * u, 15 * u);
                }
            }
            else if (c == "awake")
            {
                t.text = Txt(r, "♪", hei, 27, M.Ui(s), TextAnchor.UpperLeft);
                f = Fit(t.text);
                W = f.x;
                H = f.y;
                Put(t.text.rectTransform, 0, 0, W, H);
            }
            else if (c == "device")
            {
                t.edge = Plate(r, M.Ui("#7dffe0", .33f), 8.5f);
                t.img = Plate(r, Veil(.027f, .125f, .122f, .85f), 7.5f);
                t.text = Txt(r, s, hei, 19, M.Ui("#d9fff6"), TextAnchor.MiddleLeft, false, false);
                f = Fit(t.text);
                W = f.x + 27 * u;
                H = f.y + 9 * u;
                Put(t.text.rectTransform, 13.5f * u, 4.5f * u, f.x, f.y);
                Put(t.img.rectTransform, 0, 0, W, H);
                Put(t.edge.rectTransform, -1.1f * u, -1.1f * u, W + 2.2f * u, H + 2.2f * u);
            }
            else
            {
                bool lay = c == "lay", pop = c == "pop", sign = c == "sign";
                t.text = Txt(r, s, lay || pop ? song : sign ? hei : kai, lay ? size : pop ? 30 : sign ? 19 : 22, sign ? M.Ui("#d9fff6") : pop ? M.Ui("#e5482d") : lay ? M.Ui("#ffd48a") : M.Ui("#ffe2ad"), TextAnchor.UpperLeft, false, !pop);
                f = Fit(t.text);
                W = f.x;
                H = f.y;
                if (c == "lt")
                {
                    var back = Img(r, cloudS, Veil(.070f, .040f, .016f, .74f), 22 * u);
                    back.transform.SetAsFirstSibling();
                    Put(back.rectTransform, -20 * u, -12 * u, W + 40 * u, H + 24 * u);
                }

                Put(t.text.rectTransform, 0, 0, W, H);
            }

            r.sizeDelta = new Vector2(W, H);
            tags.Add(t);
            t.g.alpha = 0;
            return t;
        }

        public Tag AddTag(string s, Vector3 pos, string c, float a = 1)
        {
            return AddTag(s, () => pos, c, a);
        }

        public void Tick(float dt, float t)
        {
            float W = G.stage.w, H = G.stage.h;
            subA = Mathf.MoveTowards(subA, subOn ? 1 : 0, dt * 3.2f);
            sub.color = new Color(Paper.r, Paper.g, Paper.b, subA);
            var o = sub.GetComponent<Outline>();
            o.effectColor = Veil(.62f * subA);
            Put(sub.rectTransform, W * .08f, H * (lyreOn ? .55f : .725f), W * .84f, H * .21f);
            // a soft dark cloud as large as the words: they can be read on paper and on white bowls as well
            subBack.alpha = subA;
            if (subA > 0)
            {
                float sw = Mathf.Min(W * .84f, sub.preferredWidth), sh = sub.preferredHeight, m = 40 * u;
                Put(subCloud.rectTransform, (W - sw) / 2 - m, H * (lyreOn ? .76f : .935f) - sh - m * .62f, sw + m * 2, sh + m * 1.24f);
            }

            if (HintKey != null && hintTouch != G.input.touch)
                Hint(HintKey, hintBeat, hintShut, hintD);
            hintA = Mathf.MoveTowards(hintA, hintOn ? 1 : 0, dt * 3.5f);
            var hg = hintR.GetComponent<CanvasGroup>();
            if (!hg)
                hg = hintR.gameObject.AddComponent<CanvasGroup>();
            hg.alpha = hintA;
            float hy = H * (lyreOn ? .79f : .94f) - hintR.sizeDelta.y + (cap - 1) * 42 * u;
            if (subA > .05f)
                hy = H * (lyreOn ? .67f : .835f) - hintR.sizeDelta.y;
            float corner = H - 14 * u - stateR.sizeDelta.y;
            if (stateA > .02f && hy + hintR.sizeDelta.y > corner && (W - hintR.sizeDelta.x) / 2 < 26 * u + stateR.sizeDelta.x)
                hy = corner - 8 * u - hintR.sizeDelta.y;
            hintR.anchoredPosition = new Vector2((W - hintR.sizeDelta.x) / 2, -hy);
            float bt = hintBeat ? Mathf.Abs(M.Sin(t * 3.5f)) * 2.4f * u : 0;
            foreach (Transform q in hintR)
                if (q.name == "key")
                    ((RectTransform)q).anchoredPosition = new Vector2(((RectTransform)q).anchoredPosition.x, -7 * u * cap - bt);
            TickState(dt, t);
            TickMarks(dt);
            staffA = Mathf.MoveTowards(staffA, staffOn ? 1 : 0, dt * 4);
            staffR.gameObject.SetActive(staffA > .01f);
            if (staffA > 0)
            {
                var sg = staffR.GetComponent<CanvasGroup>();
                if (!sg)
                    sg = staffR.gameObject.AddComponent<CanvasGroup>();
                sg.alpha = staffA;
                badT = Mathf.Max(0, badT - dt);
                yesT = Mathf.Max(0, yesT - dt);
                float up = yesT > 0 ? .045f * M.Sin(M.Clamp(1 - yesT / .7f) * M.PI) : 0;
                staffR.localScale = Vector3.one * (1 + up);
                staffR.anchoredPosition = new Vector2((W - staffR.sizeDelta.x * (1 + up)) / 2 + M.Sin(badT * 40) * badT * 24 * u, -H * .07f + staffR.sizeDelta.y * up / 2);
                if (staffGlow)
                    staffGlow.color = new Color(Gold.r, Gold.g, Gold.b, up / .045f * .75f);
                if (missG)
                {
                    missT -= dt;
                    missG.alpha = M.Clamp(missT / .35f) * M.Clamp((.9f - missT) / .1f);
                    if (missT <= 0)
                    {
                        UnityEngine.Object.Destroy(missG.gameObject);
                        missG = null;
                    }
                }

                foreach (var d in dots)
                    if (d.flash > 0)
                    {
                        d.flash -= dt;
                        if (d.flash <= 0)
                            d.img.color = d.col;
                    }
            }

            for (int i = tags.Count - 1; i >= 0; i--)
            {
                var q = tags[i];
                if (q.dead || !q.box)
                {
                    tags.RemoveAt(i);
                    continue;
                }

                bool on = Place(q.box, q.pos(), q.ax, q.ay, q.keepIn, false);
                q.g.alpha = on ? q.a * (q.soft ? 1 - .88f * Covered(q.box) : 1) : 0;
                q.box.localEulerAngles = new Vector3(0, 0, q.turn);
            }

            for (int i = talks.Count - 1; i >= 0; i--)
            {
                var b = talks[i];
                if (!b.box)
                {
                    talks.RemoveAt(i);
                    continue;
                }

                Place(b.box, b.who(), .5f, b.below ? -.3f : 1.12f, true, true);
                b.a = Mathf.MoveTowards(b.a, b.dead > 0 ? 0 : 1, dt * 5);
                b.g.alpha = b.a;
                if (b.dead > 0)
                {
                    b.dead -= dt;
                    if (b.dead <= 0)
                    {
                        b.gone = true;
                        UnityEngine.Object.Destroy(b.box.gameObject);
                        talks.RemoveAt(i);
                    }
                }
            }

            for (int i = 0; i < 5; i++)
                if (strings[i] != null)
                {
                    twang[i] = Mathf.Max(0, twang[i] - dt);
                    strings[i].anchoredPosition = new Vector2(sx[i] + M.Sin(twang[i] * 70) * twang[i] * 14 * u, strings[i].anchoredPosition.y);
                    caps[i].color = i == nextNote && Mathf.Sin(t * 8) > 0 ? Color.white : M.Ui("#ffd37a");
                }

            if (pa != null)
                TickPa(pa, true, dt, t);
            if (paOut != null)
            {
                TickPa(paOut, false, dt, t);
                if (paOut.a <= 0)
                    paOut = null;
            }

            if (sign != null)
            {
                TickPa(sign, sign.lamp, dt, t);
                if (!sign.lamp && sign.a <= 0)
                    sign = null;
            }

            if (spinners.Count > 0)
                foreach (var s in spinners)
                    if (s)
                        s.localEulerAngles = new Vector3(0, 0, -t * 500);
            if (wipeR.gameObject.activeSelf)
            {
                wipeT = Mathf.MoveTowards(wipeT, wipeOn ? 1 : 0, dt / .75f);
                for (int i = 0; i < 9; i++)
                {
                    float d = (4 - Mathf.Abs(i - 4)) * .06f, k = M.SS(0, 1, M.Clamp((wipeT - d) / .74f)), y = (i % 2 == 0 ? -1 : 1) * (1 - k) * (H + 4);
                    Put(bars[i].rectTransform, W / 9 * i - 1, y, W / 9 + 2, H);
                }

                if (wipeT <= 0 && !wipeOn)
                    wipeR.gameObject.SetActive(false);
            }

            cardA = Mathf.MoveTowards(cardA, cardOn ? 1 : 0, dt * 2.6f);
            var cg = cardR.GetComponent<CanvasGroup>();
            if (!cg)
                cg = cardR.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = cardA;
        }

        /// <summary>A label that stands where somebody's words are steps back. 0 to 1: how much.</summary>
        float Covered(RectTransform r)
        {
            float k = subA > 0 && UnderLine(r) ? subA : 0;
            foreach (var b in talks)
            {
                if (!b.box)
                    continue;
                Vector2 p = r.anchoredPosition, q = b.box.anchoredPosition;
                if (p.x < q.x + b.box.sizeDelta.x + 12 * u && p.x + r.sizeDelta.x > q.x - 12 * u && -p.y < -q.y + b.box.sizeDelta.y + 6 * u && -p.y + r.sizeDelta.y > -q.y - 6 * u)
                    k = Mathf.Max(k, b.a);
            }

            return k;
        }

        bool UnderLine(RectTransform r)
        {
            var z = sub.rectTransform;
            float bottom = -z.anchoredPosition.y + z.sizeDelta.y, h = sub.preferredHeight, w = Mathf.Min(z.sizeDelta.x, sub.preferredWidth), x = r.anchoredPosition.x, y = -r.anchoredPosition.y;
            return y < bottom + 6 * u && y + r.sizeDelta.y > bottom - h - 6 * u && x < G.stage.w / 2 + w / 2 + 12 * u && x + r.sizeDelta.x > G.stage.w / 2 - w / 2 - 12 * u;
        }

        bool Place(RectTransform r, Vector3 v, float ax, float ay, bool keepX, bool keepY)
        {
            Vector3 q = G.stage.Project(v);
            Vector2 s = r.sizeDelta;
            float x = q.x - s.x * ax, y = q.y - s.y * ay;
            if (keepX)
                x = Mathf.Clamp(x, 10, Mathf.Max(10, G.stage.w - s.x - 10));
            if (keepY)
                y = Mathf.Clamp(y, 8, Mathf.Max(8, G.stage.h - s.y - 60 * u));
            r.anchoredPosition = new Vector2(x, -y);
            return q.z > 0;
        }

        readonly List<RectTransform> spinners = new List<RectTransform>();

        public void Spinner(Tag t)
        {
            float x = -14 * u, W = t.box.sizeDelta.x + 25 * u, H = t.box.sizeDelta.y;
            // on a plate it gets a place of its own
            if (t.img)
            {
                x = 23 * u;
                t.box.sizeDelta = t.img.rectTransform.sizeDelta = new Vector2(W, H);
                t.text.rectTransform.anchoredPosition += new Vector2(25 * u, 0);
                Put(t.edge.rectTransform, -1.1f * u, -1.1f * u, W + 2.2f * u, H + 2.2f * u);
            }

            var i = Img(t.box, ringS, Color.white);
            i.rectTransform.pivot = new Vector2(.5f, .5f);
            i.rectTransform.sizeDelta = new Vector2(18, 18) * u;
            i.rectTransform.anchoredPosition = new Vector2(x, -H / 2);
            spinners.Add(i.rectTransform);
        }

        // ------------------------------------------------------------ the phrase to sing: five lines, a dot for every note with the key on it
        class Dot
        {
            public Image img;
            public Text n;
            public Color col;
            public float flash;
        }

        readonly List<Dot> dots = new List<Dot>();
        float badT, yesT, missT;
        Image staffGlow;
        CanvasGroup missG;
        int[] phrase;
        Func<int, float> noteX, noteY;
        bool blindStaff;
        static readonly Color DotOff = M.Ui("#2a1a0e"), DotText = M.Ui("#ffdf9e");

        /// <summary>blind: no numbers. again: there is a button to hear it once more.</summary>
        public void Staff(int[] a, bool blind = false, bool again = false)
        {
            Empty(staffR);
            dots.Clear();
            missG = null;
            yesT = 0;
            phrase = a;
            blindStaff = blind;
            int n = a.Length;
            float d = Mathf.Min(62, Mathf.Min(760f / n, (G.stage.w / u * .96f - 40) / n)), W = (n * d + 40) * u, H = 146 * u;
            Func<int, float> X = i => (20 + d * (i + .5f)) * u, Y = v => H - 26 * u - (v - 1) * 23.5f * u;
            noteX = X;
            noteY = Y;
            staffR.sizeDelta = new Vector2(W, H);
            staffGlow = Plate(staffR, new Color(1, 1, 1, 0), 20);
            Put(staffGlow.rectTransform, -3 * u, -3 * u, W + 6 * u, H + 6 * u);
            Put(Plate(staffR, Veil(.50f), 18).rectTransform, 0, 0, W, H);
            for (int k = 1; k <= 5; k++)
                Put(Img(staffR, null, new Color(1, .83f, .54f, .22f)).rectTransform, 10 * u, Y(k) - .5f * u, W - 20 * u, 1.2f * u);
            if (!blind)
                for (int i = 0; i + 1 < n; i++)
                {
                    Vector2 p = new Vector2(X(i), Y(a[i])), q = new Vector2(X(i + 1), Y(a[i + 1])), e = q - p;
                    var l = Img(staffR, null, new Color(1, .83f, .54f, .35f)).rectTransform;
                    l.pivot = new Vector2(0, .5f);
                    l.anchoredPosition = new Vector2(p.x, -p.y);
                    l.sizeDelta = new Vector2(e.magnitude, 2 * u);
                    l.localEulerAngles = new Vector3(0, 0, -Mathf.Atan2(e.y, e.x) * Mathf.Rad2Deg);
                }

            for (int i = 0; i < n; i++)
            {
                float r = 15 * u, x = X(i), y = blind ? H / 2 : Y(a[i]);
                Put(Img(staffR, disc, Gold).rectTransform, x - r - 2 * u, y - r - 2 * u, r * 2 + 4 * u, r * 2 + 4 * u);
                var m = Img(staffR, disc, DotOff);
                Put(m.rectTransform, x - r, y - r, r * 2, r * 2);
                var t = Txt(staffR, blind ? "" : KeyOf(a[i] - 1), hei, 16, DotText, TextAnchor.MiddleCenter, false, false);
                Put(t.rectTransform, x - r, y - r, r * 2, r * 2);
                dots.Add(new Dot { img = m, n = t, col = DotOff });
                // the numbers of the phrase can be clicked as well
                int sung = a[i] - 1;
                if (!blind)
                    OnClick(m.rectTransform, () => G.input.Note(sung));
            }

            if (again)
            {
                var t = Txt(staffR, "<color=#ffc65a>" + KeyName("hear") + "</color>  " + T("k_hear"), kai, 16 * cap, M.Ui("#f3e2c0"), TextAnchor.MiddleCenter, false, false);   // 再听一遍
                float w = Fit(t).x + 24 * u, h = 27 * u * cap;
                var p = Plate(staffR, Veil(.50f), 13);
                p.name = "hear";
                Put(p.rectTransform, (W - w) / 2, H + 8 * u, w, h);
                t.transform.SetParent(p.transform, false);
                Put(t.rectTransform, 0, 0, w, h);
                OnClick(p.rectTransform, () => G.input.Press("hear"));
            }

            staffOn = true;
        }

        public void Lit(int i, bool machine = false)
        {
            if (i >= dots.Count)
                return;
            var d = dots[i];
            d.col = machine ? M.Ui("#7dffe0") : Gold;
            d.img.color = d.col;
            d.flash = 0;
            d.n.color = machine ? M.Ui("#06322a") : M.Ui("#3a2008");
        }

        public void Unlit()
        {
            foreach (var d in dots)
            {
                d.col = DotOff;
                d.img.color = DotOff;
                d.n.color = DotText;
            }
        }

        public void Flash(int i)
        {
            if (i >= dots.Count)
                return;
            dots[i].img.color = Color.white;
            dots[i].flash = .24f;
        }

        public void Bad()
        {
            badT = .35f;
        }

        /// <summary>The note (1-5) that was sung instead of number i: heard, but not this one. It stands higher or lower than the one that is wanted.</summary>
        public void Miss(int i, int v)
        {
            if (blindStaff || phrase == null || i >= phrase.Length)
                return;
            if (missG)
                UnityEngine.Object.Destroy(missG.gameObject);
            var r = Box(staffR, "not this one");
            missG = r.gameObject.AddComponent<CanvasGroup>();
            missG.alpha = 0;
            missT = .9f;
            float q = 14 * u, x = noteX(i), y = noteY(v);
            Put(Img(r, disc, M.Ui("#a9c3d2")).rectTransform, x - q - 2 * u, y - q - 2 * u, q * 2 + 4 * u, q * 2 + 4 * u);
            Put(Img(r, disc, M.Ui("#26323a")).rectTransform, x - q, y - q, q * 2, q * 2);
            Put(Txt(r, KeyOf(v - 1), hei, 16, M.Ui("#d5e6ef"), TextAnchor.MiddleCenter, false, false).rectTransform, x - q, y - q, q * 2, q * 2);
        }

        /// <summary>That was it.</summary>
        public void Yes()
        {
            yesT = .7f;
            G.sound.Play("yes", .8f);
        }

        public void StaffOff()
        {
            staffOn = false;
        }

        // ------------------------------------------------------------ the five strings that came along
        readonly RectTransform[] strings = new RectTransform[5];
        readonly Image[] caps = new Image[5];
        readonly float[] twang = new float[5], sx = new float[5];
        int nextNote = -1;

        float lyreAt = .5f;

        /// <summary>at: where on the screen, 0 to 1. In chapter nine somebody sits at the left.</summary>
        public void Lyre(bool on, float at = -1)
        {
            lyreOn = on;
            if (at > 0)
                lyreAt = at;
            else if (!on)
                lyreAt = .5f;
            lyreR.gameObject.SetActive(on);
            if (!on)
                return;
            Empty(lyreR);
            float W = G.stage.w, H = G.stage.h, w5 = 5 * 52 * u, x0 = W * lyreAt - (w5 + 120 * u) / 2, bottom = H * .958f;
            var own = Plate(lyreR, Gold, 23);
            Put(own.rectTransform, x0, bottom - 46 * u, 104 * u, 46 * u);
            var t = Txt(own.transform, T("sing"), kai, 20, Ink, TextAnchor.MiddleCenter, false, false);
            Put(t.rectTransform, 0, 0, 104 * u, 44 * u);
            OnClick(own.rectTransform, () => G.input.Press("act"));
            for (int i = 0; i < 5; i++)
            {
                int k = i;
                float x = x0 + 120 * u + i * 52 * u;
                var hit = Box(lyreR, "string");
                Put(hit, x, bottom - 92 * u, 46 * u, 92 * u);
                OnClick(hit, () => G.input.Note(k));
                var s = Img(lyreR, null, M.Ui("#f3b65a")).rectTransform;
                sx[i] = x + 21.5f * u;
                Put(s, sx[i], bottom - 92 * u, 3 * u, 62 * u);
                strings[i] = s;
                caps[i] = Img(lyreR, disc, M.Ui("#ffd37a"));
                Put(caps[i].rectTransform, x + 9 * u, bottom - 28 * u, 28 * u, 28 * u);
                var n = Txt(lyreR, KeyOf(i), hei, 15, M.Ui("#4a2b08"), TextAnchor.MiddleCenter, false, false);
                Put(n.rectTransform, x + 9 * u, bottom - 28 * u, 28 * u, 28 * u);
            }
        }

        public void Twang(int i)
        {
            twang[i] = .4f;
        }

        public void Next(int i)
        {
            nextNote = i;
        }

        // ------------------------------------------------------------ chapter card
        float cardA;
        bool cardOn;

        public IEnumerator Card(int n, Action mid)
        {
            carding = true;
            Wipe(true);
            yield return .85f;
            mid?.Invoke();
            bool zh = G.content.lang == 0;
            string z = G.content.Chapter(n, 0), e = G.content.Chapter(n, 1);
            Empty(cardR);
            float W = G.stage.w, H = G.stage.h;
            var a = Txt(cardR, G.content.T("chapter", "n", zh ? Zh(n) : n.ToString()), kai, 20, M.Ui("#c79a55"), TextAnchor.MiddleCenter, false, false);
            Put(a.rectTransform, 0, H * .345f, W, 40 * u);
            string big = zh ? string.Join(" ", z.ToCharArray()) : e;
            var b = Txt(cardR, big, song, zh ? 88 : 76, Gold, TextAnchor.MiddleCenter, false, false);
            if (b.preferredWidth > W * .92f)
                b.fontSize = Mathf.FloorToInt(b.fontSize * W * .92f / b.preferredWidth);
            Put(b.rectTransform, 0, H * .40f, W, 120 * u);
            var c = Txt(cardR, zh ? e : z, song, 24, M.Ui("#e8d3ab"), TextAnchor.MiddleCenter, false, false);
            Put(c.rectTransform, 0, H * .40f + 124 * u, W, 40 * u);
            cardOn = true;
            float t = 0;
            while (t < 2.3f)
            {
                t += G.dt;
                if (t > .5f && Skip())
                    break;
                yield return null;
            }

            cardOn = false;
            yield return .4f;
            Wipe(false);
            yield return .35f;
            carding = false;
        }

        static string Zh(int n)
        {
            const string d = "一二三四五六七八九";
            string s = n > 19 ? d[n / 10 - 1] + "十" : n > 9 ? "十" : "";
            return n % 10 == 0 ? s : s + d[n % 10 - 1];
        }

        public void Wipe(bool on)
        {
            wipeOn = on;
            if (on)
            {
                wipeR.gameObject.SetActive(true);
                G.sound.Play("swish", .5f);
            }
        }

        // ------------------------------------------------------------ choices
        /// <summary>Pick one of several sentences; the number is in "chosen". at gives the middle of each in percent of the screen.</summary>
        public IEnumerator Choose(IList<string> list, Func<int, Vector2> at)
        {
            var boxes = new List<RectTransform>();
            chosen = -1;
            float W = G.stage.w, H = G.stage.h, low = -1e9f, max = Mathf.Min(620 * u * cap, W - 100 * u), v = u * cap, g = 10 * u;
            for (int i = 0; i < list.Count; i++)
            {
                int k = i;
                float size = 24 * cap;
                string s = Even(list[i], kai, size, max);
                if (s.IndexOf('\n') >= 0)
                {
                    size = 21.5f * cap;
                    s = Even(list[i], kai, size, max);
                }

                var e = Plate(extraR, M.Ui("#8a6a38"), 11 * cap);
                e.name = "choice";
                var p = Plate(e.transform, M.Ui("#1c1510", .97f), 10 * cap);
                var key = Plate(e.transform, Gold, 7 * cap);
                var n = Txt(key.transform, KeyOf(i), hei, 17 * cap, Ink, TextAnchor.MiddleCenter, false, false);
                var t = Txt(e.transform, s, kai, size, Paper, TextAnchor.UpperLeft, true, false);
                Vector2 f = Fit(t, max + 4), q = at(i);
                float w = f.x + 76 * v, h = f.y + 24 * v, x = Mathf.Clamp(q.x / 100 * W - w / 2, 8, Mathf.Max(8, W - w - 8)), y = q.y / 100 * H - h / 2;
                if (q.x == at(0).x)
                {
                    y = Mathf.Max(y, low);
                    low = y + h + g;
                }

                Put(e.rectTransform, x, y, w, h);
                Put(p.rectTransform, 1.3f * u, 1.3f * u, w - 2.6f * u, h - 2.6f * u);
                Put(key.rectTransform, 16 * v, 13 * v, 28 * v, 28 * v);
                Put(n.rectTransform, 0, 0, 28 * v, 28 * v);
                Put(t.rectTransform, 58 * v, 12 * v, f.x, f.y);
                OnClick(e.rectTransform, () => chosen = k);
                boxes.Add(e.rectTransform);
            }

            float over = low - g - (H - 14 * u);
            if (over > 0)
                foreach (var b in boxes)
                    b.anchoredPosition += new Vector2(0, over);
            choosing = list.Count;
            while (chosen < 0)
            {
                foreach (int n in G.input.notes)
                    if (n < list.Count)
                        chosen = n;
                if (list.Count == 1 && (G.input.Used("act") || G.input.Took("enter")))
                    chosen = 0;
                yield return null;
            }

            choosing = 0;
            var r = boxes[chosen];
            last = new Rect(r.anchoredPosition.x, -r.anchoredPosition.y, r.sizeDelta.x, r.sizeDelta.y);
            foreach (var b in boxes)
                UnityEngine.Object.Destroy(b.gameObject);
        }

        // ------------------------------------------------------------ numbers in the corner, big words in the middle
        public class Stat
        {
            public RectTransform box;
            public Text small, big;
            public void Set(string a, string b)
            {
                small.text = a;
                big.text = b;
            }
        }

        public Stat AddStat(float x, float y, TextAnchor a = TextAnchor.UpperLeft)
        {
            float W = 420 * u;
            var r = Box(extraR, "stat");
            Put(r, a == TextAnchor.UpperRight ? x - W : a == TextAnchor.UpperCenter ? x - W / 2 : x, y, W, 80 * u);
            var s = new Stat { box = r, small = Txt(r, "", hei, 19, M.Ui("#dfe5ea"), a), big = Txt(r, "", song, 44, Color.white, a) };
            Put(s.small.rectTransform, 0, 0, W, 26 * u);
            Put(s.big.rectTransform, 0, 20 * u, W, 60 * u);
            return s;
        }

        /// <summary>One sentence with a big number where {n} stands, in the middle of the screen at height y.</summary>
        public RectTransform Sentence(string s, string number, float y)
        {
            int i = s.IndexOf("{n}");
            if (i < 0)
            {
                s += " {n}";
                i = s.IndexOf("{n}");
            }

            var r = Box(extraR, "sentence");
            Color c = M.Ui("#dfe5ea");
            var a = Txt(r, s.Substring(0, i).Trim(), hei, 24, c, TextAnchor.MiddleLeft);
            var n = Txt(r, number, song, 44, Color.white, TextAnchor.MiddleLeft);
            var b = Txt(r, s.Substring(i + 3).Trim(), hei, 24, c, TextAnchor.MiddleLeft);
            float wa = Fit(a).x, wn = Fit(n).x, wb = Fit(b).x, g = 12 * u, w = wa + g + wn + (wb > 2 ? g + wb : 0), h = 60 * u;
            Put(r, (G.stage.w - w) / 2, y, w, h);
            Put(a.rectTransform, 0, 0, wa, h);
            Put(n.rectTransform, wa + g, -2 * u, wn, h);
            Put(b.rectTransform, wa + g + wn + g, 0, wb, h);
            return r;
        }

        public Text Pop(string s, float x, float y, float turn, float size, Color c)
        {
            var t = Txt(extraR, s, song, 44 * size, c, TextAnchor.MiddleCenter, false, false);
            t.rectTransform.pivot = new Vector2(.5f, .5f);
            t.rectTransform.sizeDelta = new Vector2(10, 10);
            t.rectTransform.anchoredPosition = new Vector2(x, -y);
            t.rectTransform.localEulerAngles = new Vector3(0, 0, turn);
            return t;
        }

        public RectTransform Extra(string name)
        {
            return Box(extraR, name);
        }

        /// <summary>One or two lines in the middle of the screen that come and go.</summary>
        public IEnumerator Big(string a, string b, float size, float sec)
        {
            float W = G.stage.w, H = G.stage.h;
            var r = Extra("finale");
            Put(r, 0, 0, W, H);
            var shade = Img(r, softS, new Color(.008f, .008f, .02f, 1));
            Put(shade.rectTransform, 0, 0, W, H);
            size *= cap;
            a = Even(a, kai, size, W * .84f);
            if (b != null)
                b = Even(b, kai, size, W * .84f);
            var t = Txt(r, a, kai, size, Paper, TextAnchor.LowerCenter, true);
            Put(t.rectTransform, W * .08f, H * .1f, W * .84f, H * (b == null ? .44f : .39f));
            if (b != null)
            {
                var q = Txt(r, b, kai, size, M.Ui("#ffd48a"), TextAnchor.UpperCenter, true);
                Put(q.rectTransform, W * .08f, H * .52f, W * .84f, H * .4f);
            }

            yield return ComeAndGo(r, sec);
        }

        /// <summary>The last words, high up over the morning. They break between the parts of a sentence. title: in the letters of the title.</summary>
        public IEnumerator Last(string a, string b, float size, float sec, bool title = false)
        {
            float W = G.stage.w, H = G.stage.h, w = W * .84f, y = H * .15f;
            var r = Extra("last words");
            Put(r, 0, 0, W, H);
            Put(Img(r, fallS, M.Ui("#5a260c")).rectTransform, 0, 0, W, H);
            if (!title)
                size *= cap;
            else
            {
                if (W < H)
                    size = Mathf.Min(size, W * .155f / u);
                float k = w / Wide(a, song, size);
                if (k > .8f)
                    size *= Mathf.Min(1, k);
                else
                    a = Two(a);
            }

            Color dark = M.Ui("#5a2408");
            foreach (string s in new[] { a, b })
            {
                if (s == null)
                    continue;
                Font f = title ? song : kai;
                var t = Txt(r, title ? s : Clauses(s, f, size, w), f, size, M.Ui(title ? "#fff6dc" : "#fff8e6"), TextAnchor.UpperCenter, true);
                if (title)
                    t.lineSpacing = .9f;
                else
                    t.lineSpacing = 1.15f;
                var o = t.GetComponent<Outline>();
                o.effectColor = Veil(dark.r, dark.g, dark.b, .80f);
                o.effectDistance = Vector2.one * (title ? 3 : 2.2f) * u;
                Put(t.rectTransform, W * .08f, y, w, 10);
                float h = t.preferredHeight;
                Put(t.rectTransform, W * .08f, y, w, h);
                y += h + 10 * u;
            }

            yield return ComeAndGo(r, sec);
        }

        IEnumerator ComeAndGo(RectTransform r, float sec)
        {
            var g = r.gameObject.AddComponent<CanvasGroup>();
            g.alpha = 0;
            float x = 0;
            while (x < sec + 1.6f)
            {
                x += G.dt;
                g.alpha = Mathf.Min(1, x / 1.6f);
                if (x > 1.2f && Skip())
                    break;
                yield return null;
            }

            while (g.alpha > .01f)
            {
                g.alpha -= G.dt / 1.3f;
                yield return null;
            }

            UnityEngine.Object.Destroy(r.gameObject);
        }

        // ------------------------------------------------------------ the two panels at the end
        /// <summary>A question with several answers in the middle of the screen; the number of the answer is in "chosen". own: what one more answer is called with which the player writes a line himself. The line is then in "written".</summary>
        public IEnumerator Ask(string head, IList<string> list, string own = null)
        {
            float W = G.stage.w, H = G.stage.h;
            int n = list.Count + (own != null ? 1 : 0);
            string draft = "";
            for (written = "";;)
            {
                chosen = -1;
                var r = Shade("question");
                choosing = list.Count;
                // all of them have to fit, with large letters as well
                float v = Mathf.Min(u * cap, (H - 80 * u) / (n * 59)), y = H / 2 - (62 * u + n * 59 * v) / 2;
                Head(r, head, y);
                y += 62 * u;
                for (int i = 0; i < n; i++)
                {
                    int k = i;
                    bool mine = i == list.Count;
                    var e = Plate(r, M.Ui("#ffc65a", mine ? .8f : .4f), 23);
                    var p = Plate(e.transform, M.Ui("#130e0a"), 22);
                    var t = Txt(e.transform, mine ? own : list[i], kai, 24 * v / u, mine ? Gold : Paper, TextAnchor.MiddleCenter, false, false);
                    Vector2 f = Fit(t);
                    float w = f.x + 62 * v, hh = 46 * v;
                    Put(e.rectTransform, W / 2 - w / 2, y, w, hh);
                    Put(p.rectTransform, 1.2f * u, 1.2f * u, w - 2.4f * u, hh - 2.4f * u);
                    Put(t.rectTransform, 0, 0, w, hh);
                    OnClick(e.rectTransform, () => chosen = k);
                    y += 59 * v;
                }

                G.input.notes.Clear();
                while (chosen < 0)
                {
                    foreach (int q in G.input.notes)
                        if (q < list.Count)
                            chosen = q;
                    yield return null;
                }

                UnityEngine.Object.Destroy(r.gameObject);
                if (chosen < list.Count)
                    break;
                yield return Write(head, draft);
                if (written.Length > 0)
                    break;
                draft = given;
            }

            choosing = 0;
        }

        /// <summary>The line that was written in Ask, or nothing.</summary>
        public string written = "";
        string given = "";

        RectTransform Shade(string name)
        {
            float W = G.stage.w, H = G.stage.h;
            var r = Extra(name);
            Put(r, 0, 0, W, H);
            Put(Img(r, null, Veil(.047f, .035f, .024f, .72f)).rectTransform, 0, 0, W, H);
            return r;
        }

        void Head(RectTransform r, string s, float y)
        {
            Put(Txt(r, s, song, 32, Gold, TextAnchor.MiddleCenter, false, false).rectTransform, 0, y, G.stage.w, 44 * u);
        }

        // a page with one line to write on. Afterwards the line is in written, or, if it was put away, in given
        IEnumerator Write(string head, string draft)
        {
            float W = G.stage.w, H = G.stage.h, w = Mathf.Min(860 * u, W * .9f), hh = 54 * u * Mathf.Min(cap, 1.25f), y = H * (Application.isMobilePlatform ? .16f : .5f) - 90 * u;
            float most = G.content.Num("leaveLong"), size = Mathf.Min(27 * cap, (w / u - 64) / most);
            var typing = G.input.typing = new Typing(draft, Mathf.RoundToInt(most * 2));
            var r = Shade("write");
            Head(r, head, y);
            y += 66 * u;
            var e = Plate(r, Gold, hh / u / 2);
            var p = Plate(e.transform, M.Ui("#130e0a"), hh / u / 2 - 1.4f);
            Put(e.rectTransform, W / 2 - w / 2, y, w, hh);
            Put(p.rectTransform, 1.4f * u, 1.4f * u, w - 2.8f * u, hh - 2.8f * u);
            var t = Txt(e.transform, "", kai, size, Paper, TextAnchor.MiddleCenter, false, false);
            Put(t.rectTransform, 0, 0, w, hh);
            t.supportRichText = false;
            var caret = Img(e.transform, null, Gold);
            y += hh + 24 * u;
            float a = Button(r, T("e19"), 0, y, 25, true, () => typing.ready = true), b = Button(r, T("e20"), 0, y, 21, false, () => typing.gone = true);   // 留下 / 还是选现成的
            var ok = (RectTransform)r.GetChild(r.childCount - 2);
            var no = (RectTransform)r.GetChild(r.childCount - 1);
            var dim = ok.gameObject.AddComponent<CanvasGroup>();
            float x = W / 2 - (a + 22 * u + b) / 2;
            ok.anchoredPosition += new Vector2(x, 0);
            no.anchoredPosition += new Vector2(x + a + 22 * u, (no.sizeDelta.y - ok.sizeDelta.y) / 2);
            while (!typing.gone)
            {
                string s = typing.text + typing.under;
                if (typing.ready && typing.text.Trim().Length > 0)
                    break;
                typing.ready = false;
                t.fontSize = Mathf.RoundToInt(size * u);
                t.text = s;
                float wide = t.preferredWidth;
                if (wide > w - 50 * u)
                {
                    t.fontSize = Mathf.FloorToInt(t.fontSize * (w - 50 * u) / wide);
                    wide = t.preferredWidth;
                }

                dim.alpha = typing.text.Trim().Length > 0 ? 1 : .35f;
                caret.gameObject.SetActive(Time.unscaledTime % 1 < .55f);
                float end = w / 2 + (s.Length == 0 ? 0 : wide / 2) + 2 * u;
                Put(caret.rectTransform, end, hh * .22f, 2 * u, hh * .56f);
                typing.At(W / 2 - w / 2 + end, y - 20 * u);
                yield return null;
            }

            given = typing.text;
            // Unity takes what stands in < > for a command
            written = typing.gone ? "" : given.Trim().Replace('<', '\uFF1C').Replace('>', '\uFF1E');
            typing.Close();
            G.input.typing = null;
            UnityEngine.Object.Destroy(r.gameObject);
        }

        /// <summary>The last picture: title, the song of the player, and the way back. "chosen" is 1 for once more, 2 for the title.</summary>
        public IEnumerator Finale(int[] tune, int birds)
        {
            float W = G.stage.w, H = G.stage.h, y = H / 2 - 232 * u;
            chosen = 0;
            var r = Extra("the end");
            Put(r, 0, 0, W, H);
            Put(Img(r, null, Veil(.047f, .035f, .024f, .22f)).rectTransform, 0, 0, W, H);
            var shade = Img(r, softS, new Color(.047f, .035f, .024f, .9f));
            Put(shade.rectTransform, 0, 0, W, H);
            Action<string, Font, float, Color, float> line = (s, f, size, c, h) =>
            {
                var t = Txt(r, s, f, size, c, TextAnchor.MiddleCenter, false, false);
                if (t.preferredWidth > W * .92f)
                    t.fontSize = Mathf.FloorToInt(t.fontSize * W * .92f / t.preferredWidth);
                Put(t.rectTransform, 0, y, W, h * u);
                y += (h + 13) * u;
            }

            ;
            line(T("title"), song, 84, Gold, 96);
            line(T("e17"), kai, 21, Paper, 28);   // 你唱的歌
            float x = W / 2 - (tune.Length * 20 - 7) * u / 2;
            foreach (int n in tune)
            {
                float h = 46 * u * (.18f + n * .16f);
                Put(Plate(r, M.Ui("#f0b04a"), 6.5f).rectTransform, x, y + 46 * u - h, 13 * u, h);
                x += 20 * u;
            }

            y += 62 * u;
            line(G.content.T("e15", "n", birds), kai, 26, Paper, 34);   // 和你一起唱的：{n}
            line(G.content.Credit, kai, 24, new Color(Paper.r, Paper.g, Paper.b, .7f), 32);
            y += 6 * u;
            Button(r, T("e16"), W / 2, y, 30, true, () => chosen = 1, true);   // 再飞一次
            y += 84 * u;
            Button(r, T("home"), W / 2, y, 21, false, () => chosen = 2, true);
            while (chosen == 0)
                yield return null;
        }

        public void Top()
        {
            Empty(topR);
            float x = G.stage.w - 16 * u;
            x -= Corner("≡", x, 24, () => G.Pause(!G.paused)) + 8 * u;
            Corner(T("lang"), x, 17, G.SwitchLanguage);
        }

        // on a small dark plate, so that it can be read on anything. Gives back its width
        float Corner(string s, float right, float size, Action act)
        {
            var hit = Box(topR, "button");
            var p = Plate(hit, Veil(.30f), 17);
            var t = Txt(hit, s, kai, size, M.Ui("#f3e2c0"), TextAnchor.MiddleCenter, false, false);
            float w = Fit(t).x + 24 * u, h = 34 * u;
            Put(hit, right - w, 12 * u, w, h);
            Put(p.rectTransform, 0, 0, w, h);
            Put(t.rectTransform, 0, 0, w, h);
            OnClick(hit, act);
            return w;
        }

        public void Clear()
        {
            foreach (var t in tags)
                if (t.box)
                    UnityEngine.Object.Destroy(t.box.gameObject);
            tags.Clear();
            foreach (var b in talks)
                if (b.box)
                    UnityEngine.Object.Destroy(b.box.gameObject);
            talks.Clear();
            Empty(extraR);
            spinners.Clear();
            clicks.RemoveAll(c => !c.r || c.r.IsChildOf(extraR));
            pa = paOut = sign = null;
            StaffOff();
            cardOn = false;
            Lyre(false);
            subOn = saying = false;
            Hint(null);
            foreach (var m in marks)
                if (m.r)
                    UnityEngine.Object.Destroy(m.r.gameObject);
            marks.Clear();
            choosing = 0;
            nextNote = -1;
            G.input.typing?.Close();
            G.input.typing = null;
        }

        // ------------------------------------------------------------ a sentence, letter by letter: at the call home they fall, at the end they stay
        /// <summary>One letter. keep: it stood in [ ]. x, y: its upper left corner, a: turned by.</summary>
        public class Letter
        {
            public Text t;
            public char c;
            public bool keep, on;
            public float x, y, w, vx, vy, a, va, x0, y0, x1, y1;
        }

        /// <summary>The whole sentence on its dark cloud. plain: without the [ ].</summary>
        public class Loose
        {
            public RectTransform box;
            public CanvasGroup cloud;
            public readonly List<Letter> all = new List<Letter>();
            public string plain;
            public float fs;
            public Rect area;
            /// <summary>Shows a letter where its numbers say, or a bit beside that.</summary>
            public void Put(Letter q, float dx = 0, float dy = 0, float turn = 0)
            {
                if (!q.t)
                    return;
                var r = q.t.rectTransform;
                r.anchoredPosition = new Vector2(q.x + q.w / 2 + dx, -(q.y + fs * .75f + dy));
                r.localEulerAngles = new Vector3(0, 0, -(q.a + turn) * Mathf.Rad2Deg);
            }

            public void See(Letter q, float a)
            {
                if (!q.t)
                    return;
                var c = q.t.color;
                c.a = Mathf.Max(0, a);
                q.t.color = c;
                var o = q.t.GetComponent<Outline>();
                if (o)
                {
                    var e = o.effectColor;
                    o.effectColor = new Color(e.r, e.g, e.b, Veil(.62f).a * c.a);
                }
            }
        }

        /// <summary>Writes a sentence that way. x0, y0, width: where it may stand. What is in [ ] is marked with keep. head: whose thought it is; then the cloud hangs over that head.</summary>
        public Loose Loosen(string src, float x0, float y0, float width, Color color, Vector2? head = null)
        {
            var o = new Loose();
            bool k = false;
            var plain = new StringBuilder();
            var keep = new List<bool>();
            foreach (char c in src)
            {
                if (c == '[')
                    k = true;
                else if (c == ']')
                    k = false;
                else
                {
                    plain.Append(c);
                    keep.Add(k);
                }
            }

            float size = (G.content.lang == 0 ? 34 : 31) * (1 + (cap - 1) * .6f), fs = o.fs = size * u;
            string all = o.plain = plain.ToString(), s = Even(all, kai, size, width);
            Vector3[] at = Letters(s, kai, size, width, u);
            o.box = Extra("letters");
            int lines = 1, from = 0;
            foreach (char c in s)
                if (c == '\n')
                    lines++;
            float high = lines * fs * 1.5f;
            if (head is Vector2 h)
                y0 = Mathf.Max(16 * u, h.y - 66 * u - high);
            for (int i = 0; i < s.Length; i++)
            {
                bool space = from < all.Length && all[from] == ' ';
                if (s[i] == '\n' && !space)
                    continue;
                int n = from++;
                if (space)
                    continue;
                var q = new Letter { c = s[i], keep = keep[n], x = x0 + at[i].x, y = y0 + at[i].y, w = at[i].z };
                q.t = Txt(o.box, s[i].ToString(), kai, size, color, TextAnchor.UpperLeft);
                q.t.rectTransform.pivot = new Vector2(.5f, .5f);
                q.t.rectTransform.sizeDelta = new Vector2(q.w, fs * 1.5f);
                o.Put(q);
                o.all.Add(q);
            }

            float xa = 1e9f, xb = 0;
            foreach (var q in o.all)
            {
                xa = Mathf.Min(xa, q.x);
                xb = Mathf.Max(xb, q.x + q.w);
            }

            o.area = new Rect(xa, y0, xb - xa, high);
            o.cloud = Cloud(o.box, xa, y0, xb - xa, high, head);
            return o;
        }

        /// <summary>The sentence begins to shine.</summary>
        public void Shine(Loose o)
        {
            if (!o.box)
                return;
            Rect a = o.area;
            float m = 30 * u;
            Put(Img(o.cloud.transform, cloudS, M.Ui("#ffb84a", .30f), 40 * u).rectTransform, a.x - m, a.y - m * .5f, a.width + m * 2, a.height + m);
            foreach (var q in o.all)
                if (q.t)
                    q.t.color = Color.white;
        }

        /// <summary>A dark cloud with soft edges, so that a thought can be read in front of anything. head: over whose head it hangs, in points from the top left; two small drops lead there.</summary>
        CanvasGroup Cloud(Transform parent, float x, float y, float w, float h, Vector2? head = null)
        {
            var r = Box(parent, "cloud");
            r.SetAsFirstSibling();
            var g = r.gameObject.AddComponent<CanvasGroup>();
            g.alpha = 0;
            float m = 34 * u;
            Color c = Veil(.090f, .051f, .027f, .86f);
            Put(Img(r, cloudS, c, 46 * u).rectTransform, x - m, y - m * .7f, w + m * 2, h + m * 1.4f);
            if (head is Vector2 q)
            {
                float a = M.Clamp(q.x, x + 20 * u, x + w - 20 * u);
                Put(Img(r, puffS, c).rectTransform, a - 34 * u, y + h + 9 * u, 58 * u, 40 * u);
                Put(Img(r, puffS, c).rectTransform, a - 6 * u, y + h + 44 * u, 28 * u, 24 * u);
            }

            return g;
        }

        /// <summary>Where every letter of a centred text stands: x, y, width.</summary>
        static Vector3[] Letters(string s, Font f, float size, float width, float u)
        {
            var set = new TextGenerationSettings { font = f, fontSize = Mathf.RoundToInt(size * u), scaleFactor = 1, color = Color.white, generationExtents = new Vector2(width, 2000), horizontalOverflow = HorizontalWrapMode.Wrap, verticalOverflow = VerticalWrapMode.Overflow, lineSpacing = 1.25f, pivot = new Vector2(0, 1), textAnchor = TextAnchor.UpperCenter, richText = false, generateOutOfBounds = true };
            var g = new TextGenerator();
            g.Populate(s, set);
            var c = g.GetCharactersArray();
            var l = g.GetLinesArray();
            var o = new Vector3[s.Length];
            int k = 0;
            for (int i = 0; i < s.Length && i < c.Length; i++)
            {
                while (k + 1 < l.Length && l[k + 1].startCharIdx <= i)
                    k++;
                o[i] = new Vector3(c[i].cursorPos.x, l.Length > 0 ? -l[k].topY : 0, c[i].charWidth);
            }

            return o;
        }
    }
}
