using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>The sculpted birds (Data/meshes.bytes): body, head, wings, beak, eye, legs, crowd, heron, goose. And the places (Data/sets.bytes): one shape for every scene.</summary>
    public static class MeshLib
    {
        static Dictionary<string, Mesh> all;

        public static Mesh Get(string name)
        {
            if (all == null || all.Count == 0 || !all[name])
            {
                all = new Dictionary<string, Mesh>();
                for (int i = 0; i < 256; i++)
                    lin[i] = i <= 10 ? i / 255f / 12.92f : Mathf.Pow((i / 255f + .055f) / 1.055f, 2.4f);
                Load("meshes");
                Load("sets");
            }

            return all[name];
        }

        static readonly float[] lin = new float[256];

        static short Two(byte[] b, int o)
        {
            return (short)(b[o] | b[o + 1] << 8);
        }

        static void Load(string file)
        {
            byte[] b = Files.Get<TextAsset>(file).bytes;
            int o = 4, n = BitConverter.ToInt32(b, o);
            o += 4;
            for (int k = 0; k < n; k++)
            {
                int nl = b[o++];
                string name = Encoding.ASCII.GetString(b, o, nl);
                o += nl;
                float s = BitConverter.ToSingle(b, o);
                int nv = BitConverter.ToInt32(b, o + 4), ni = BitConverter.ToInt32(b, o + 8);
                o += 12;
                Pad(ref o);
                var p = new Vector3[nv];
                var q = new Vector3[nv];
                var c = new List<Vector4>(nv);
                var t = new int[ni];
                for (int i = 0; i < nv; i++, o += 6)
                    p[i] = new Vector3(Two(b, o), Two(b, o + 2), Two(b, o + 4)) * (s / 32767f);
                Pad(ref o);
                for (int i = 0; i < nv; i++, o += 3)
                    q[i] = new Vector3((sbyte)b[o], (sbyte)b[o + 1], (sbyte)b[o + 2]).normalized;
                Pad(ref o);
                for (int i = 0; i < nv; i++, o += 4)
                    c.Add(new Vector4(lin[b[o]], lin[b[o + 1]], lin[b[o + 2]], b[o + 3] / 255f));
                bool big = nv > 65535;
                for (int i = 0; i < ni; i++)
                {
                    t[i] = big ? BitConverter.ToInt32(b, o) : b[o] | b[o + 1] << 8;
                    o += big ? 4 : 2;
                }

                Pad(ref o);
                var m = new Mesh { name = name };
                if (big)
                    m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.vertices = p;
                m.normals = q;
                m.SetUVs(0, c);
                m.triangles = t;
                m.RecalculateBounds();
                m.hideFlags = HideFlags.DontSave;
                all[name] = m;
            }
        }

        static void Pad(ref int o)
        {
            while (o % 4 != 0)
                o++;
        }

        /// <summary>The same shape seen in a mirror, for drawing many copies at once.</summary>
        public static Mesh Mirror(Mesh a)
        {
            var p = a.vertices;
            var n = a.normals;
            var t = a.triangles;
            for (int i = 0; i < p.Length; i++)
            {
                p[i].z = -p[i].z;
                n[i].z = -n[i].z;
            }

            for (int i = 0; i < t.Length; i += 3)
            {
                int x = t[i + 1];
                t[i + 1] = t[i + 2];
                t[i + 2] = x;
            }

            var m = new Mesh { name = a.name + " mirrored", indexFormat = a.indexFormat };
            var c = new List<Vector4>();
            a.GetUVs(0, c);
            m.vertices = p;
            m.normals = n;
            m.SetUVs(0, c);
            m.triangles = t;
            m.RecalculateBounds();
            return m;
        }
    }
}
