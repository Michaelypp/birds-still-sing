using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BirdsStillSing
{
    /// <summary>Keys, mouse and touch of one frame. Tests can press things too (Press, Note).</summary>
    public class GameInput
    {
        /// <summary>What the keys can do, in the order of the settings page: five notes, sing or flap, complete, hear it again, speed up, close the hint, fly.</summary>
        public static readonly string[] Actions = { "n1", "n2", "n3", "n4", "n5", "act", "tab", "hear", "fast", "shut", "up", "down", "left", "right" };
        static readonly Key[] Usual = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Space, Key.Tab, Key.R, Key.F, Key.X, Key.W, Key.S, Key.A, Key.D };
        // these always work as well
        static readonly Key[] Also = { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.None, Key.None, Key.None, Key.None, Key.None, Key.UpArrow, Key.DownArrow, Key.LeftArrow, Key.RightArrow };
        readonly Key[] keys = (Key[])Usual.Clone();
        /// <summary>Notes 0-4 that were sung in this frame.</summary>
        public List<int> notes = new List<int>();
        HashSet<string> hits = new HashSet<string>();
        List<int> nextNotes = new List<int>();
        HashSet<string> nextHits = new HashSet<string>();
        /// <summary>Pointer, from the top left of the screen, and how far the wheel was turned in this frame.</summary>
        public Vector2 pointer;
        public float wheel;
        public bool hold, fastHeld;
        /// <summary>Played with a finger: some hints use other words then ("touch" in content.json).</summary>
        public bool touch;
        public Vector2 testAxis;
        Vector2 axis;
        bool actHeld, fastKey;
        /// <summary>While this is set, the next key is not played but handed over: the settings page asks for one. None means Esc.</summary>
        public Action<Key> ask;
        /// <summary>While this is set, the player writes a line: keys are letters.</summary>
        public Typing typing;

        public void Note(int i)
        {
            nextNotes.Add(i);
        }

        public void Press(string what)
        {
            nextHits.Add(what);
        }

        /// <summary>True once if it was pressed: act (space), enter, click, tab, hear, shut, esc.</summary>
        public bool Took(string what)
        {
            return hits.Remove(what);
        }

        public bool Has(string what)
        {
            return hits.Contains(what);
        }

        // presses that follow one another quickly belong together: when the last ones came, and which of them are meant for the bird
        readonly Dictionary<string, float> last = new Dictionary<string, float>();
        readonly HashSet<string> playing = new HashSet<string>();

        /// <summary>The same, for something that the bird does. As long as the presses go on they don't hurry the words (Hud.Skip).</summary>
        public bool Used(string what)
        {
            if (!Took(what))
                return false;
            playing.Add(what);
            return true;
        }

        public bool Playing(string what)
        {
            return playing.Contains(what);
        }

        /// <summary>The space bar, or a click on the picture.</summary>
        public bool Acted()
        {
            return Used("act") || Used("click");
        }

        /// <summary>A click that plucked a bar of the cage. It is for the bird and not for the words. A hum (soft) only keeps going what has begun.</summary>
        public void Plucked(float time, bool soft)
        {
            if (soft && (!last.TryGetValue("click", out float t) || time - t >= 1))
                return;
            last["click"] = time;
            if (!soft)
                playing.Add("click");
        }

        public void Forget(string what)
        {
            hits.Remove(what);
        }

        public Vector2 Axis => testAxis != Vector2.zero ? testAxis : axis;
        /// <summary>The key for singing and flapping is held down; so is the one for speeding up.</summary>
        public bool ActHeld => actHeld;
        public bool Fast => fastKey || fastHeld;

        // ---- which key does what
        static int Index(string action)
        {
            return Array.IndexOf(Actions, action);
        }

        public bool Changed(string from, string to)
        {
            for (int i = Index(from); i <= Index(to); i++)
                if (keys[i] != Usual[i])
                    return true;
            return false;
        }

        /// <summary>What stands on the key of an action.</summary>
        public string Name(string action, string space)
        {
            return Name(keys[Index(action)], space);
        }

        static string Name(Key k, string space)
        {
            string s = k.ToString();
            if (k == Key.Space)
                return space;
            if (s.StartsWith("Digit"))
                return s.Substring(5);
            if (s.EndsWith("Arrow"))
                return s[0] == 'U' ? "↑" : s[0] == 'D' ? "↓" : s[0] == 'L' ? "←" : "→";
            if (s.StartsWith("Left"))
                return s.Substring(4) + " ←";
            if (s.StartsWith("Right"))
                return s.Substring(5) + " →";
            return s.StartsWith("Numpad") ? "Num " + s.Substring(6) : s;
        }

        /// <summary>Gives an action another key. If that key did something else, the two change places.</summary>
        public void Set(string action, Key k)
        {
            int i = Index(action);
            for (int j = 0; j < keys.Length; j++)
                if (j != i && keys[j] == k)
                    keys[j] = keys[i];
            keys[i] = k;
        }

        public void Usually()
        {
            Array.Copy(Usual, keys, keys.Length);
        }

        public string Keep()
        {
            return Changed("n1", "right") ? string.Join(",", Array.ConvertAll(keys, k => ((int)k).ToString())) : "";
        }

        public void Restore(string s)
        {
            Usually();
            string[] p = s.Split(',');
            if (p.Length == keys.Length)
                for (int i = 0; i < p.Length; i++)
                    if (int.TryParse(p[i], out int v) && v > 0 && Enum.IsDefined(typeof(Key), v))
                        keys[i] = (Key)v;
        }

        static bool Now(Keyboard b, Key k)
        {
            return k != Key.None && b[k].wasPressedThisFrame;
        }

        static bool Down(Keyboard b, Key k)
        {
            return k != Key.None && b[k].isPressed;
        }

        bool Held(Keyboard b, int i)
        {
            return Down(b, keys[i]) || Down(b, Also[i]);
        }

        /// <summary>Reads the devices. True when the pointer went down in this frame.</summary>
        public bool Read()
        {
            bool down = false;
            var b = Keyboard.current;
            if (typing != null)
            {
                typing.Read();
                actHeld = fastKey = false;
                axis = Vector2.zero;
            }
            else if (b != null && ask != null)
            {
                foreach (var c in b.allKeys)
                    if (c != null && c.wasPressedThisFrame)
                    {
                        var f = ask;
                        ask = null;
                        f(c.keyCode == Key.Escape ? Key.None : c.keyCode);
                        break;
                    }
            }
            else if (b != null)
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    bool other = Array.IndexOf(keys, Also[i]) >= 0;
                    if (!Now(b, keys[i]) && (other || !Now(b, Also[i])))
                        continue;
                    if (i < 5)
                        Note(i);
                    else if (i < 10)
                        Press(Actions[i]);
                }

                if (Now(b, Key.Enter) || Now(b, Key.NumpadEnter))
                    Press("enter");
                if (Now(b, Key.Escape))
                    Press("esc");
                actHeld = Held(b, 5);
                fastKey = Held(b, 8);
                axis = new Vector2((Held(b, 13) ? 1 : 0) - (Held(b, 12) ? 1 : 0), (Held(b, 10) ? 1 : 0) - (Held(b, 11) ? 1 : 0));
            }

            var p = Pointer.current;
            if (p != null)
            {
                Vector2 q = p.position.ReadValue();
                pointer = new Vector2(q.x, Screen.height - q.y);
                down = p.press.wasPressedThisFrame;
                if (down)
                    touch = p is Touchscreen;
                hold = p.press.isPressed;
                if (!hold)
                    fastHeld = false;
            }

            wheel = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0;
            return down;
        }

        public void Begin(float time)
        {
            notes = nextNotes;
            nextNotes = new List<int>();
            hits = nextHits;
            nextHits = new HashSet<string>();
            foreach (string k in hits)
            {
                if (!last.TryGetValue(k, out float t) || time - t >= 1)
                    playing.Remove(k);
                last[k] = time;
            }
        }
    }
}
