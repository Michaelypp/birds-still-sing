using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>
    /// Reads Data/content.json: every word (Chinese, English), every melody and every number of the game.
    /// Change the file and press Play; nothing here has to be touched.
    /// </summary>
    public class Content
    {
        readonly Dictionary<string, object> d;
        /// <summary>0 Chinese, 1 English.</summary>
        public int lang;

        public Content(string json)
        {
            int i = 0;
            try
            {
                d = (Dictionary<string, object>)Parse(json, ref i);
            }
            catch (Exception e)
            {
                int line = 1;
                for (int k = 0; k < i && k < json.Length; k++)
                    if (json[k] == '\n')
                        line++;
                throw new FormatException("content.json 第 " + line + " 行附近写错了，看看是不是少了引号或逗号 / something is wrong near line " + line + ", look for a missing quotation mark or comma (" + e.Message + ")");
            }
        }

        public string T(string key)
        {
            var t = (Dictionary<string, object>)d["text"];
            return t.TryGetValue(key, out object v) ? Pick(v) : key;
        }

        /// <summary>The same for somebody who plays with a finger: a few lines are said in another way.</summary>
        public string Touch(string key)
        {
            return d.TryGetValue("touch", out object o) && ((Dictionary<string, object>)o).TryGetValue(key, out object v) ? Pick(v) : T(key);
        }

        public string T(string key, string name, object value)
        {
            return T(key).Replace("{" + name + "}", value.ToString());
        }

        public string Pick(object pair)
        {
            var l = (List<object>)pair;
            return (string)l[Mathf.Min(lang, l.Count - 1)];
        }

        public string PairOf(string key, int language)
        {
            return (string)((List<object>)((Dictionary<string, object>)d["text"])[key])[language];
        }

        public float Num(string key)
        {
            return (float)(double)((Dictionary<string, object>)d["num"])[key];
        }

        public int[] Song(string key)
        {
            return Ints(((Dictionary<string, object>)d["songs"])[key]);
        }

        static int[] Ints(object o)
        {
            var l = (List<object>)o;
            var r = new int[l.Count];
            for (int k = 0; k < r.Length; k++)
                r[k] = (int)(double)l[k];
            return r;
        }

        public List<object> List(string key)
        {
            return (List<object>)d[key];
        }

        public string Line(string list, int k)
        {
            var l = List(list);
            return Pick(l[k % l.Count]);
        }

        public string Fine => Pick(d["fine"]);
        public string Laugh => Pick(d["laughs"]);
        public string Cheer => Pick(d["cheer"]);
        public string MomTruth => Pick(d["momTruth"]);
        public string Credit => (string)d["credit"];

        public string Chapter(int n, int language)
        {
            return (string)((List<object>)List("chapters")[n - 1])[language];
        }

        public string Joke(int k)
        {
            var l = List("jokes");
            return (string)((List<object>)l[k % l.Count])[0];
        }

        public string Truth(int i, int k)
        {
            return Pick(((List<object>)List("truths")[i])[k]);
        }

        /// <summary>Chapter 10: what comes next. t is what you say, by who answers, r the answer.</summary>
        public Dictionary<string, object> Way(int k)
        {
            return (Dictionary<string, object>)List("ways")[k];
        }

        public Dictionary<string, object> Bar(int k)
        {
            return (Dictionary<string, object>)List("bars")[k];
        }

        public Dictionary<string, object> Music(string key)
        {
            return (Dictionary<string, object>)((Dictionary<string, object>)d["music"])[key];
        }

        /// <summary>Looks for things in the file that would break the game or look odd. Called by the menu and when you press Play in the editor.</summary>
        public List<string> Check()
        {
            var o = new List<string>();
            Func<object, bool> pair = v => v is List<object> l && l.Count == 2 && l[0] is string && l[1] is string;
            Action<bool, string> want = (ok, s) =>
            {
                if (!ok)
                    o.Add(s);
            }

            ;
            foreach (var k in (Dictionary<string, object>)d["text"])
                if (!k.Key.StartsWith("//"))
                    want(pair(k.Value), "text / " + k.Key + ": 要写成 [\"中文\", \"English\"]");
            if (d.TryGetValue("touch", out object fingers))
                foreach (var k in (Dictionary<string, object>)fingers)
                    if (!k.Key.StartsWith("//"))
                        want(pair(k.Value), "touch / " + k.Key + ": 要写成 [\"中文\", \"English\"]");
            foreach (var k in (Dictionary<string, object>)d["songs"])
                if (!k.Key.StartsWith("//"))
                {
                    bool ok = k.Value is List<object> l && l.Count > 0;
                    if (ok)
                        foreach (object n in (List<object>)k.Value)
                            ok &= n is double q && q >= 1 && q <= 5 && q == Math.Floor(q);
                    want(ok, "songs / " + k.Key + ": 只能用 1 到 5");
                }

            foreach (string k in new[] { "chapters", "slips", "jobs", "strata", "relics", "choir", "leave", "facts" })
            {
                int n = 0;
                foreach (object v in List(k))
                    want(pair(v), k + " 第 " + ++n + " 句: 要写成 [\"中文\", \"English\"]");
            }

            want(List("chapters").Count == Game.Count, "chapters: 要正好 " + Game.Count + " 个，和 Game.cs 里的一样多");
            want(List("relics").Count >= 6, "relics: 至少 6 个");
            want(List("choir").Count >= 7, "choir: 至少 7 句");
            want(List("facts").Count >= 4, "facts: 至少 4 句");
            want(List("strata").Count > 1 && List("slips").Count > 0 && List("jobs").Count > 0 && List("jokes").Count > 0 && List("leave").Count > 0, "strata, slips, jobs, jokes, leave: 不能是空的");
            want(Num("hintCall") <= Num("hintLight") && Num("hintLight") <= Num("hintLine"), "num: hintCall、hintLight、hintLine 要一个比一个大");
            want(Num("shaftGap") > .2f, "num / shaftGap: 要大于 0.2");
            var used = new HashSet<int>();
            foreach (object b in List("bars"))
            {
                var q = (Dictionary<string, object>)b;
                used.Add((int)(double)q["s"]);
                want(pair(q["t"]) && pair(q["q"]), "bars: t 和 q 要写成 [\"中文\", \"English\"]");
            }

            want(List("bars").Count == 5 && used.Count == 5 && used.IsSubsetOf(new[] { 1, 2, 3, 4, 5 }), "bars: 要正好 5 根，s 是 1 到 5，不能重复");
            var ways = List("ways");
            want(ways.Count >= 1 && ways.Count <= 5, "ways: 1 到 5 个");
            foreach (object a in ways)
            {
                var q = a as Dictionary<string, object>;
                want(q != null && q.ContainsKey("t") && q.ContainsKey("r") && pair(q["t"]) && pair(q["r"]), "ways: t 和 r 要写成 [\"中文\", \"English\"]");
                want(q != null && q.ContainsKey("by") && ("mum".Equals(q["by"]) || "dad".Equals(q["by"]) || "gran".Equals(q["by"])), "ways: by 只能是 mum、dad 或 gran");
            }

            want(pair(d["laughs"]) && pair(d["cheer"]) && pair(d["fine"]), "laughs, cheer, fine: 要写成 [\"中文\", \"English\"]");
            var truths = new List<object>();
            foreach (object a in List("truths"))
                truths.AddRange((List<object>)a);
            truths.Add(d["momTruth"]);
            for (int i = 0; i < truths.Count; i++)
                for (int g = 0; g < 2; g++)
                {
                    string t = (string)((List<object>)truths[i])[g], f = (string)((List<object>)d["fine"])[g];
                    want(Letters(Kept(t)) == Letters(f), "这句 [ ] 里的字合起来不是“" + f + "”: " + t);
                }

            foreach (var m in (Dictionary<string, object>)d["music"])
                foreach (object l in (List<object>)((Dictionary<string, object>)m.Value)["layers"])
                    foreach (char c in (string)((Dictionary<string, object>)l)["p"])
                        if ("12345abcdeABCDEx.| ".IndexOf(c) < 0)
                        {
                            want(false, "music / " + m.Key + ": 谱子里不认识 " + c);
                            break;
                        }

            return o;
        }

        static string Kept(string s)
        {
            var b = new StringBuilder();
            bool k = false;
            foreach (char c in s)
            {
                if (c == '[')
                    k = true;
                else if (c == ']')
                    k = false;
                else if (k)
                    b.Append(c);
            }

            return b.ToString();
        }

        static string Letters(string s)
        {
            var b = new StringBuilder();
            foreach (char c in s)
                if (char.IsLetter(c))
                    b.Append(char.ToLowerInvariant(c));
            return b.ToString();
        }

        // ---- a small JSON reader
        static void Ws(string s, ref int i)
        {
            while (i < s.Length && (char.IsWhiteSpace(s[i]) || s[i] == '\uFEFF'))
                i++;
        }

        static void Want(string s, int i, string any)
        {
            if (i >= s.Length)
                throw new Exception("the file ends too early");
            if (any.IndexOf(s[i]) < 0)
                throw new Exception("found " + s[i] + " instead of " + string.Join(" or ", any.ToCharArray()));
        }

        static object Parse(string s, ref int i)
        {
            Ws(s, ref i);
            char c = s[i];
            if (c == '{')
            {
                var o = new Dictionary<string, object>();
                i++;
                Ws(s, ref i);
                Want(s, i, "\"}");
                while (s[i] != '}')
                {
                    Want(s, i, "\"");
                    string k = Str(s, ref i);
                    Ws(s, ref i);
                    Want(s, i, ":");
                    i++;
                    o[k] = Parse(s, ref i);
                    Ws(s, ref i);
                    Want(s, i, ",}");
                    if (s[i] == ',')
                    {
                        i++;
                        Ws(s, ref i);
                    }
                }

                i++;
                return o;
            }

            if (c == '[')
            {
                var o = new List<object>();
                i++;
                Ws(s, ref i);
                while (s[i] != ']')
                {
                    int from = i;
                    o.Add(Parse(s, ref i));
                    if (o.Count > 1 && o[0] is string && !(o[o.Count - 1] is string))
                    {
                        i = from;
                        throw new Exception("a ] is missing before this");
                    }

                    Ws(s, ref i);
                    Want(s, i, ",]");
                    if (s[i] == ',')
                    {
                        i++;
                        Ws(s, ref i);
                    }
                }

                i++;
                return o;
            }

            if (c == '"')
                return Str(s, ref i);
            if (c == 't')
            {
                i += 4;
                return true;
            }

            if (c == 'f')
            {
                i += 5;
                return false;
            }

            if (c == 'n')
            {
                i += 4;
                return null;
            }

            Want(s, i, "-0123456789");
            int a = i;
            while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0)
                i++;
            return double.Parse(s.Substring(a, i - a), CultureInfo.InvariantCulture);
        }

        static string Str(string s, ref int i)
        {
            Ws(s, ref i);
            i++;
            var b = new StringBuilder();
            while (s[i] != '"')
            {
                if (s[i] == '\n')
                    throw new Exception("a line ends inside a sentence");
                if (s[i] == '\\')
                {
                    i++;
                    char e = s[i];
                    if (e == 'n')
                        b.Append('\n');
                    else if (e == 't')
                        b.Append('\t');
                    else if (e == 'u')
                    {
                        b.Append((char)System.Convert.ToInt32(s.Substring(i + 1, 4), 16));
                        i += 4;
                    }
                    else
                        b.Append(e);
                }
                else
                    b.Append(s[i]);
                i++;
            }

            i++;
            return b.ToString();
        }
    }
}
