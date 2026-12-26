using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using System.IO;
using UnityEditor;

#endif
namespace BirdsStillSing
{
    /// <summary>
    /// The folder Data: words, fonts, sounds, shapes, shaders. In the editor they are read straight from the folder, so a new or changed file
    /// is simply there. A build takes along what the Game object in the scene has in its list; the editor fills that list by itself.
    /// The folder is not called Resources on purpose: Unity packs everything under that name into every build of a project, also into those of other games.
    /// </summary>
    public static class Files
    {
        static Object[] all = new Object[0];

        public static void Open(Object[] list)
        {
            all = list ?? new Object[0];
        }

        /// <summary>One file by its name, without the ending. Shaders have the name that stands in their first line.</summary>
        public static T Get<T>(string name)
            where T : Object
        {
            foreach (Object o in all)
                if (o is T t && t && t.name == name)
                    return t;
            Debug.LogError("鸟儿还在唱：Data 文件夹里少了 " + name + " / missing in the folder Data: " + name);
            return null;
        }

        public static List<T> All<T>()
            where T : Object
        {
            var l = new List<T>();
            foreach (Object o in all)
                if (o is T t && t)
                    l.Add(t);
            return l;
        }

#if UNITY_EDITOR
        const string WordsId = "5c1a5e0f3b7d4c1e9a6f2d8b4e7c9a11";

        /// <summary>Everything in the folder in which content.json lies.</summary>
        public static Object[] Collect()
        {
            var l = new List<Object>();
            string words = AssetDatabase.GUIDToAssetPath(WordsId);
            if (string.IsNullOrEmpty(words))
                return l.ToArray();
            string dir = words.Substring(0, words.LastIndexOf('/')), full = Path.Combine(Path.GetDirectoryName(Application.dataPath), dir);
            if (!Directory.Exists(full))
                return l.ToArray();
            string[] list = Directory.GetFiles(full, "*", SearchOption.AllDirectories);
            System.Array.Sort(list, System.StringComparer.Ordinal);
            foreach (string f in list)
            {
                if (f.EndsWith(".meta"))
                    continue;
                Object o = AssetDatabase.LoadMainAssetAtPath(dir + f.Substring(full.Length).Replace('\\', '/'));
                if (o is TextAsset || o is Font || o is AudioClip || o is Shader || o is Material)
                    l.Add(o);
            }

            return l.ToArray();
        }
#endif
    }
}
