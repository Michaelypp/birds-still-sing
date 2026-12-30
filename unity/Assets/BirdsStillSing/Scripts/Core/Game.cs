using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>What is remembered between two visits.</summary>
    public class Save
    {
        /// <summary>sung: how many voices joined in at dawn.</summary>
        public int chapter = 1, left = -1, runs, woke = 4, lang = -1, recall = -1, sung;
        public bool friend;
        public float volume = .9f;
        /// <summary>The song the player sang to mum, notes 1-5.</summary>
        public int[] song;
        /// <summary>The line for the next bird, if the player wrote it himself. Otherwise left is its number in the list "leave".</summary>
        public string own = "";
        /// <summary>Settings: size of the texts and how long they stay (0 to 2), hints, sounds shown as numbers, changed keys.</summary>
        public int cap, stay;
        public bool tips = true, marks;
        public string keys = "";
        /// <summary>Which chapters were finished once (they can be hurried), and what was said in every chapter: a letter for who, then the line.</summary>
        public int done;
        public readonly Dictionary<int, List<string>> said = new Dictionary<int, List<string>>();

        public bool Done(int n)
        {
            return (done >> n & 1) == 1;
        }

        const string K = "BirdsStillSing.";

        public void Load()
        {
            chapter = PlayerPrefs.GetInt(K + "chapter", 1);
            left = PlayerPrefs.GetInt(K + "left", -1);
            own = PlayerPrefs.GetString(K + "own", "");
            runs = PlayerPrefs.GetInt(K + "runs", 0);
            woke = PlayerPrefs.GetInt(K + "woke", 4);
            lang = PlayerPrefs.GetInt(K + "lang", -1);
            recall = PlayerPrefs.GetInt(K + "recall", -1);
            friend = PlayerPrefs.GetInt(K + "friend", 0) == 1;
            volume = PlayerPrefs.GetFloat(K + "volume", .9f);
            string s = PlayerPrefs.GetString(K + "song", "");
            if (s.Length > 0)
            {
                song = new int[s.Length];
                for (int i = 0; i < s.Length; i++)
                    song[i] = s[i] - '0';
            }

            cap = Mathf.Clamp(PlayerPrefs.GetInt(K + "size", 0), 0, 2);
            stay = Mathf.Clamp(PlayerPrefs.GetInt(K + "stay", 0), 0, 2);   // 字幕停留
            tips = PlayerPrefs.GetInt(K + "tips", 1) == 1;   // 提示
            marks = PlayerPrefs.GetInt(K + "marks", 0) == 1;   // 用数字显示声音
            keys = PlayerPrefs.GetString(K + "keys", "");
            done = PlayerPrefs.GetInt(K + "done", 0);
            sung = PlayerPrefs.GetInt(K + "sung", 0);
            // the story used to end with chapter nine: whoever got there may go on
            if (runs > 0 && chapter == 9)
                chapter = 10;
            for (int i = 1; i <= Game.Count; i++)
            {
                string q = PlayerPrefs.GetString(K + "said" + i, "");
                if (q.Length > 0)
                    said[i] = new List<string>(q.Split('\n'));
            }
        }

        /// <summary>Back to how it was before the first game.</summary>
        public static void Forget()
        {
            foreach (string k in new[] { "chapter", "left", "own", "runs", "woke", "lang", "recall", "friend", "volume", "song", "size", "stay", "tips", "marks", "keys", "done", "sung" })
                PlayerPrefs.DeleteKey(K + k);
            for (int i = 1; i <= Game.Count; i++)
                PlayerPrefs.DeleteKey(K + "said" + i);
            PlayerPrefs.Save();
        }

        public void Write()
        {
            PlayerPrefs.SetInt(K + "chapter", chapter);
            PlayerPrefs.SetInt(K + "left", left);
            PlayerPrefs.SetString(K + "own", own);
            PlayerPrefs.SetInt(K + "runs", runs);
            PlayerPrefs.SetInt(K + "woke", woke);
            PlayerPrefs.SetInt(K + "lang", lang);
            PlayerPrefs.SetInt(K + "recall", recall);
            PlayerPrefs.SetInt(K + "friend", friend ? 1 : 0);
            PlayerPrefs.SetFloat(K + "volume", volume);
            string s = "";
            if (song != null)
                foreach (int n in song)
                    s += n;
            PlayerPrefs.SetString(K + "song", s);
            PlayerPrefs.SetInt(K + "size", cap);
            PlayerPrefs.SetInt(K + "stay", stay);   // 字幕停留
            PlayerPrefs.SetInt(K + "tips", tips ? 1 : 0);   // 提示
            PlayerPrefs.SetInt(K + "marks", marks ? 1 : 0);   // 用数字显示声音
            PlayerPrefs.SetString(K + "keys", keys);
            PlayerPrefs.SetInt(K + "done", done);
            PlayerPrefs.SetInt(K + "sung", sung);
            foreach (var q in said)
                PlayerPrefs.SetString(K + "said" + q.Key, string.Join("\n", q.Value));
            PlayerPrefs.Save();
        }
    }

    /// <summary>
    /// The one component in the scene. It builds everything when you press Play: stage, sound, texts, and one chapter after the other.
    /// </summary>
    public class Game : MonoBehaviour
    {
        public enum Language
        {
            SavedOrSystem = -1,
            Chinese = 0,
            English = 1
        }

        [Tooltip("0 starts with the title, 1 to 10 goes straight into a chapter")]
        [Min(0)]
        public int startAt = 0;
        public Language language = Language.SavedOrSystem;
        [Tooltip("Forget chapters, song and friends when the game starts")]
        public bool forgetSave = false;
        /// <summary>The files of the folder Data, for a build. The editor fills this list by itself, see Files.</summary>
        [HideInInspector]
        public UnityEngine.Object[] files = new UnityEngine.Object[0];
        [NonSerialized]
        public Stage stage;
        [NonSerialized]
        public Fx fx;
        [NonSerialized]
        public Sound sound;
        [NonSerialized]
        public GameInput input;
        [NonSerialized]
        public Hud hud;
        [NonSerialized]
        public Content content;
        [NonSerialized]
        public Chapter chapter;
        [NonSerialized]
        public Save save;
        /// <summary>Length of this frame and time since the start, in seconds. Both stand still in a pause.</summary>
        [NonSerialized]
        public float dt, time;
        /// <summary>True while the player has something to do: then keys do not hurry the texts.</summary>
        [NonSerialized]
        public bool free;
        [NonSerialized]
        public bool paused;
        Co story;
        int lastString = -1, rate;
        float loud;
        bool booted;

        // a mistake in content.json is said once and clearly, and nothing else happens
        void Awake()
        {
            try
            {
                Boot();
            }
            catch (FormatException e)
            {
                Debug.LogError(e.Message, this);
                enabled = false;
            }
        }

        void Start()
        {
            int n = startAt;
#if UNITY_EDITOR
            // the menu "The Birds Still Sing" can ask for a chapter
            int asked = UnityEditor.SessionState.GetInt("BirdsStillSing.start", 0);
            UnityEditor.SessionState.EraseInt("BirdsStillSing.start");
            if (asked > 0)
                n = asked;
#endif
            if (n > 0)
                Goto(n, true);
            else
                Title();
        }

        // what belongs to the whole project is left as it was found
        void OnDestroy()
        {
            stage?.Dispose();
            AudioListener.pause = false;
            if (!booted)
                return;
            AudioListener.volume = loud;
            Application.targetFrameRate = rate;
        }

        public void Boot()
        {
#if UNITY_EDITOR
            UnityEngine.Object[] now = Files.Collect();
            if (now.Length > 0)
                files = now;
#endif
            Files.Open(files);
            var words = Files.Get<TextAsset>("content");
            if (!words)
                throw new FormatException("找不到 content.json：Data 文件夹不完整 / content.json is not there: the folder Data is not complete");
            rate = Application.targetFrameRate;
            loud = AudioListener.volume;
            booted = true;
            Application.targetFrameRate = 60;
            content = new Content(words.text);
            if (Application.isEditor)
                foreach (string s in content.Check())
                    Debug.LogWarning("content.json — " + s);
            save = new Save();
            if (forgetSave)
                Save.Forget();
            save.Load();
            content.lang = language != Language.SavedOrSystem ? (int)language : save.lang >= 0 ? save.lang : Application.systemLanguage == SystemLanguage.Chinese || Application.systemLanguage == SystemLanguage.ChineseSimplified || Application.systemLanguage == SystemLanguage.ChineseTraditional ? 0 : 1;
            foreach (var c in Camera.allCameras)
                if (c.cullingMask == 0)
                    c.enabled = false; // the one that keeps the Game view dark while you are not playing
            var ears = new GameObject("Ears");
            ears.transform.SetParent(transform, false);
            if (FindAnyObjectByType<AudioListener>() == null)
                ears.AddComponent<AudioListener>();
            var voices = new GameObject("Voices").transform;
            voices.SetParent(transform, false);
            stage = new Stage(transform);
            fx = new Fx(stage, transform);
            sound = new Sound(voices);
            sound.Volume(save.volume);
            input = new GameInput { touch = Application.isMobilePlatform };
            input.Restore(save.keys);
            hud = new Hud(this, transform);
            hud.Resize(stage.w, stage.h);
            hud.Top();
            sound.seen = hud.Mark;
        }

        public void Store()
        {
            save.Write();
        }

        public void SwitchLanguage()
        {
            content.lang = 1 - content.lang;
            save.lang = content.lang;
            Store();
            hud.Top();
            if (paused)
                hud.PausePage();
            if (chapter != null && chapter.isTitle)
                Title();
            else if (hud.lyreOn)
                hud.Lyre(true);
        }

        // ---- from scene to scene
        void Open(Chapter c, int n)
        {
            chapter?.End();
            fx.Clear();
            hud.Clear();
            stage.Reset();
            sound.Muffle(0);
            sound.Hush(0);
            free = false;
            chapter = c;
            c.Init(this, n);
            if (n > 0)
            {
                hud.CloseMenu();
                save.said[n] = new List<string>();
            }

            c.Build();
        }

        public void Title()
        {
            story = null;
            hud.carding = false;
            hud.CloseMenu();
            Open(new TitleScreen(), 0);
            hud.Wipe(false);
            story = new Co(chapter.Run());
        }

        public void Goto(int n, bool quick = false)
        {
            hud.carding = !quick;
            hud.CloseMenu();
            if (n > save.chapter)
                save.chapter = n;
            Store();
            story = new Co(Play(n, quick));
        }

        IEnumerator Play(int n, bool quick)
        {
            if (quick)
            {
                hud.Wipe(false);
                Open(Make(n), n);
            }
            else
                yield return hud.Card(n, () => Open(Make(n), n));
            yield return .3f;
            yield return chapter.Run();
            Finish(n);
            if (n < Count)
                Goto(n + 1);
        }

        /// <summary>The chapters in the order they are played. To add one, write its line where it should come and its name at the same place under "chapters" in content.json.</summary>
        static readonly Func<Chapter>[] Chapters = { () => new Ch1Home(), () => new Ch2Flight(), () => new Ch3Class(), () => new Ch4Party(), () => new Ch5Call(), () => new Ch6Sea(), () => new Ch7Shaft(), () => new Ch8Mine(), () => new Ch9Dawn(), () => new Ch10Back() };
        public static int Count => Chapters.Length;

        static Chapter Make(int n)
        {
            return Chapters[Mathf.Clamp(n, 1, Count) - 1]();
        }

        /// <summary>The line that was left for the next bird.</summary>
        public string Left => save.own.Length > 0 ? save.own : content.Line("leave", Mathf.Max(0, save.left));

        /// <summary>A chapter that was finished once can be hurried from now on.</summary>
        public void Finish(int n)
        {
            save.done |= 1 << n;
            Store();
        }

        /// <summary>A line that was said, for the page "lines so far". who: n narrator, b bird, m machine, u the family, a loudspeaker, t only thought.</summary>
        public void Heard(char who, string s)
        {
            if (chapter == null || !save.said.TryGetValue(chapter.n, out var l) || string.IsNullOrEmpty(s) || l.Count >= 160)
                return;
            l.Add(who + s.Replace('\n', ' '));
        }

        public void Pause(bool on)
        {
            if (chapter == null)
                return;
            if (chapter.isTitle)
            {
                if (on && !hud.carding)
                    hud.SettingsPage(() => hud.TitleMenu(false));
                return;
            }

            paused = on;
            if (input.typing != null)
                input.typing.rest = on;
            sound.Pause(on);
            if (on)
            {
                Store();
                hud.PausePage();
            }
            else
                hud.CloseMenu();
        }

        /// <summary>Esc: one page back, or into the pause.</summary>
        void Back()
        {
            if (hud.pageUp != null)
                hud.pageUp();
            else
                Pause(!paused);
        }

        // ---- every frame
        void Update()
        {
            if (Mathf.Abs(stage.w - Screen.width) > .5f || Mathf.Abs(stage.h - Screen.height) > .5f)
            {
                stage.Resize(Screen.width, Screen.height);
                hud.Resize(stage.w, stage.h);
                hud.Top();
                if (hud.page != null)
                    hud.page();
                else if (chapter != null && chapter.isTitle && !hud.carding)
                    hud.TitleMenu(false);
            }

            if (input.Read())
            {
                lastString = -1;
                if (!hud.Down(input.pointer) && !paused && hud.pageUp == null)
                    if (Strum(false))
                        input.Plucked(time, !(chapter.Plucks || chapter.isTitle));
                    else
                        input.Press("click");
            }
            else if (input.hold && !paused && hud.pageUp == null)
                Strum(true);
            hud.Wheel(input.wheel);
            Frame(Mathf.Min(.05f, Time.unscaledDeltaTime));
        }

        bool canFast;
        /// <summary>The player holds the key that hurries what he has already seen.</summary>
        public bool Fast => canFast && input.Fast;

        /// <summary>One step of the game. Tests call this with their own clock.</summary>
        public void Frame(float d)
        {
            input.Begin(time);
            if (input.Took("esc"))
                Back();
            if (paused)
                return;
            dt = d;
            var c = chapter;
            if (c != null && hud.choosing == 0)
                foreach (int n in input.notes)
                    if (c.canSing || c.isTitle)
                        c.OnNote(n);
                    else
                        c.Mute(n);
            for (int i = Fast ? 4 : 1; i > 0; i--)
            {
                time += d;
                float t = time;
                story?.Step(d);
                chapter?.Tick(d, t);
                sound.Tick(d);
                stage.Tick(d, t, (input.pointer.x / stage.w - .5f) * 2, (input.pointer.y / stage.h - .5f) * 2);
                fx.Tick(d, t);
                hud.Tick(d, t);
            }

            // whose turn it is, small in the corner. A key that does nothing right now makes the sign shake
            string sign = chapter == null || chapter.isTitle || hud.carding ? "" : chapter.State;
            canFast = (sign == "s_play" || sign == "s_hear") && save.Done(chapter.n);
            if (sign == "s_play" && chapter.Humming)
                sign = "s_hum";
            hud.State(save.tips && !(chapter != null && chapter.over) ? sign : "", canFast, chapter != null ? chapter.waited : 0, d);
            if (input.Has("act") && c != null && !c.isTitle && c == chapter)
                hud.Nudge();
            stage.Draw(time);
        }

        /// <summary>
        /// The five front bars of the cage can be plucked with the pointer, and so can the numbers under them while the bars are still missing.
        /// While the story goes on a finger makes the bird hum. A mouse hurries the words then; whoever has one has the keys as well.
        /// </summary>
        bool Strum(bool drag)
        {
            var c = chapter?.cage;
            if (c == null || !(chapter.Plucks || chapter.isTitle || input.touch && chapter.Murmurs && chapter.State == "s_play"))
                return false;
            int b = -1;
            float bd = 1e9f;
            Vector2 q = input.pointer;
            for (int i = 0; i < 5; i++)
            {
                if (!c.strings[i].n.gameObject.activeSelf && !chapter.Numbered)
                    continue;
                Vector3 lo = stage.Project(c.At(i, 0)), hi = stage.Project(c.At(i, 2.35f));
                if (q.y < hi.y - 40 || q.y > lo.y + 60)
                    continue;
                float k = M.Clamp((q.y - hi.y) / Mathf.Max(1, lo.y - hi.y)), d = Mathf.Abs(q.x - (hi.x + (lo.x - hi.x) * k));
                if (d < bd)
                {
                    bd = d;
                    b = i;
                }
            }

            if (b < 0 || bd > (drag ? 13 : 40) * hud.u)
                return false;
            if (drag && b == lastString)
                return true;
            lastString = b;
            input.Note(b);
            return true;
        }
    }
}
