using System;
using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>Builds simple shapes out of numbers: boxes with soft edges, turned profiles, tubes, balls, flat outlines.</summary>
    public class Geo
    {
        public readonly List<Vector3> p = new List<Vector3>(), n = new List<Vector3>();
        public readonly List<Color> c = new List<Color>(); // linear colour, a = how much it glows (or, for rock, the height for the contour lines)
        public readonly List<int> i = new List<int>();
        static readonly Matrix4x4 I4 = Matrix4x4.identity;

        public int Vert(float x, float y, float z, float nx, float ny, float nz, Vector3 col, float g, Matrix4x4 m)
        {
            p.Add(m.MultiplyPoint3x4(new Vector3(x, y, z)));
            n.Add(m.MultiplyVector(new Vector3(nx, ny, nz)).normalized);
            c.Add(new Color(col.x, col.y, col.z, g));
            return p.Count - 1;
        }

        public void Quad(int a, int b, int d, int e)
        {
            i.Add(a);
            i.Add(b);
            i.Add(d);
            i.Add(a);
            i.Add(d);
            i.Add(e);
        }

        public void Tri(int a, int b, int d)
        {
            i.Add(a);
            i.Add(b);
            i.Add(d);
        }

        public Geo Box(float w, float h, float d, string col, Matrix4x4 m, float b = .04f, float g = 0)
        {
            return Box(w, h, d, M.Rgb(col), m, b, g);
        }

        public Geo Box(float w, float h, float d, Vector3 cc, Matrix4x4 m, float b = .04f, float g = 0)
        {
            float[] S = { w / 2, h / 2, d / 2 };
            b = Mathf.Min(b, Mathf.Min(S[0], Mathf.Min(S[1], S[2])) * .9f);
            int[, ] F = {{0, 1, 2, 1 }, {0, 1, 2, -1 }, {1, 2, 0, 1 }, {1, 2, 0, -1 }, {2, 0, 1, 1 }, {2, 0, 1, -1 } };
            int[] id = new int[32];
            int[] q = new int[4];
            float[] pos = new float[3], nor = new float[3];
            int[] sg = new int[3];
            int[, ] corner = {{-1, -1 }, {1, -1 }, {1, 1 }, {-1, 1 } };
            for (int f = 0; f < 6; f++)
            {
                int u = F[f, 0], v = F[f, 1], a = F[f, 2], s = F[f, 3];
                nor[0] = nor[1] = nor[2] = 0;
                nor[a] = s;
                for (int k = 0; k < 4; k++)
                {
                    pos[u] = corner[k, 0] * (S[u] - b);
                    pos[v] = corner[k, 1] * (S[v] - b);
                    pos[a] = s * S[a];
                    q[k] = Vert(pos[0], pos[1], pos[2], nor[0], nor[1], nor[2], cc, g, m);
                    sg[u] = corner[k, 0];
                    sg[v] = corner[k, 1];
                    sg[a] = s;
                    id[Key(sg[0], sg[1], sg[2], a)] = q[k];
                }

                if (s > 0)
                    Quad(q[0], q[1], q[2], q[3]);
                else
                    Quad(q[0], q[3], q[2], q[1]);
            }

            if (b <= .0001f)
                return this;
            int[, ] E = {{0, 1, 2 }, {1, 2, 0 }, {2, 0, 1 } };
            for (int k = 0; k < 3; k++)
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2)
                    {
                        int a = E[k, 0], o = E[k, 1], e = E[k, 2];
                        Func<int, int, int> P = (x, f) =>
                        {
                            int[] g3 = new int[3];
                            g3[a] = s;
                            g3[o] = t;
                            g3[e] = x;
                            return id[Key(g3[0], g3[1], g3[2], f)];
                        }

                        ;
                        int q0 = P(-1, a), q1 = P(1, a), q2 = P(1, o), q3 = P(-1, o);
                        if (s * t > 0)
                            Quad(q0, q3, q2, q1);
                        else
                            Quad(q0, q1, q2, q3);
                    }

            for (int x = -1; x <= 1; x += 2)
                for (int y = -1; y <= 1; y += 2)
                    for (int z = -1; z <= 1; z += 2)
                    {
                        int a = id[Key(x, y, z, 0)], bb = id[Key(x, y, z, 1)], cx = id[Key(x, y, z, 2)];
                        if (x * y * z > 0)
                            Tri(a, bb, cx);
                        else
                            Tri(a, cx, bb);
                    }

            return this;
        }

        static int Key(int x, int y, int z, int f)
        {
            return (x > 0 ? 1 : 0) | (y > 0 ? 2 : 0) | (z > 0 ? 4 : 0) | f << 3;
        }

        /// <summary>A profile turned round the y axis: radius, height, radius, height ... from bottom to top.</summary>
        public Geo Lathe(float[] rh, int seg, string col, Matrix4x4 m, float g = 0)
        {
            return Lathe(rh, seg, M.Rgb(col), m, g, null);
        }

        public Geo Lathe(float[] rh, int seg, Vector3 cc, Matrix4x4 m, float g, Func<int, Vector3> colOf)
        {
            int N = rh.Length / 2, st = p.Count;
            for (int k = 0; k < N; k++)
            {
                int a = Mathf.Max(0, k - 1), b = Mathf.Min(N - 1, k + 1);
                float dx = rh[b * 2] - rh[a * 2], dy = rh[b * 2 + 1] - rh[a * 2 + 1], l = M.Hypot(dx, dy);
                if (l == 0)
                    l = 1;
                Vector3 col = colOf != null ? colOf(k) : cc;
                for (int s = 0; s <= seg; s++)
                {
                    float t = s / (float)seg * M.TAU, C = Mathf.Cos(t), S = Mathf.Sin(t);
                    Vert(rh[k * 2] * C, rh[k * 2 + 1], rh[k * 2] * S, dy / l * C, -dx / l, dy / l * S, col, g, m);
                }
            }

            for (int k = 0; k < N - 1; k++)
                for (int s = 0; s < seg; s++)
                {
                    int a = st + k * (seg + 1) + s, b = a + 1, d = a + seg + 1, e = d + 1;
                    Tri(a, d, b);
                    Tri(b, d, e);
                }

            return this;
        }

        /// <summary>A rounder outline from a few points.</summary>
        public static float[] Soft(float[] q, int k = 5)
        {
            int N = q.Length / 2;
            var o = new List<float>();
            for (int i = 0; i < N - 1; i++)
            {
                int a = Mathf.Max(0, i - 1), b = i, c = i + 1, d = Mathf.Min(N - 1, i + 2);
                for (int j = 0; j < k; j++)
                {
                    float t = j / (float)k;
                    for (int n = 0; n < 2; n++)
                    {
                        float A = q[a * 2 + n], B = q[b * 2 + n], C = q[c * 2 + n], D = q[d * 2 + n];
                        float v = .5f * (2 * B + (C - A) * t + (2 * A - 5 * B + 4 * C - D) * t * t + (3 * B - A - 3 * C + D) * t * t * t);
                        o.Add(n == 0 ? Mathf.Max(.002f, v) : v);
                    }
                }
            }

            o.Add(q[N * 2 - 2]);
            o.Add(q[N * 2 - 1]);
            return o.ToArray();
        }

        public Geo Cyl(float r0, float r1, float h, int seg, string col, Matrix4x4 m, float g = 0)
        {
            const float e = 1e-4f;
            Lathe(new[] { e, 0, r0, 0 }, seg, col, m, g);
            Lathe(new[] { r0, 0, r1, h }, seg, col, m, g);
            return Lathe(new[] { r1, h, e, h }, seg, col, m, g);
        }

        public Geo Ball(float rx, float ry, float rz, string col, Matrix4x4 m, float g = 0, int su = 18, int sv = 12)
        {
            Vector3 cc = M.Rgb(col);
            int st = p.Count;
            for (int j = 0; j <= sv; j++)
                for (int k = 0; k <= su; k++)
                {
                    float a = k / (float)su * M.TAU, b = j / (float)sv * Mathf.PI - Mathf.PI / 2, x = Mathf.Cos(b) * Mathf.Cos(a), y = Mathf.Sin(b), z = Mathf.Cos(b) * Mathf.Sin(a), l = M.Hypot(x / rx, y / ry, z / rz);
                    Vert(x * rx, y * ry, z * rz, x / rx / l, y / ry / l, z / rz / l, cc, g, m);
                }

            for (int j = 0; j < sv; j++)
                for (int k = 0; k < su; k++)
                {
                    int a = st + j * (su + 1) + k, b = a + 1, d = a + su + 1, e = d + 1;
                    Tri(a, d, b);
                    Tri(b, d, e);
                }

            return this;
        }

        public Geo Tube(Vector3[] pts, float r, int seg, string col, Matrix4x4 m, bool closed = false, float g = 0)
        {
            return Tube(pts, t => r, seg, col, m, closed, g);
        }

        public Geo Tube(Vector3[] pts, Func<float, float> r, int seg, string col, Matrix4x4 m, bool closed = false, float g = 0)
        {
            Vector3 cc = M.Rgb(col), prev = Vector3.zero;
            int st = p.Count, N = pts.Length;
            bool first = true;
            for (int k = 0; k < N; k++)
            {
                Vector3 a = pts[closed ? (k + N - 1) % N : Mathf.Max(0, k - 1)], b = pts[closed ? (k + 1) % N : Mathf.Min(N - 1, k + 1)], T = (b - a).normalized, A;
                if (first)
                {
                    A = Cross(T, Mathf.Abs(T.z) > .9f ? new Vector3(0, 1, 0) : new Vector3(0, 0, 1)).normalized;
                    first = false;
                }
                else
                    A = (prev - T * Vector3.Dot(prev, T)).normalized;
                prev = A;
                Vector3 B = Cross(T, A);
                float rr = r(k / (float)(N - 1));
                for (int s = 0; s <= seg; s++)
                {
                    float t = s / (float)seg * M.TAU;
                    Vector3 d = A * Mathf.Cos(t) + B * Mathf.Sin(t);
                    Vert(pts[k].x + d.x * rr, pts[k].y + d.y * rr, pts[k].z + d.z * rr, d.x, d.y, d.z, cc, g, m);
                }
            }

            int Q = closed ? N : N - 1;
            for (int k = 0; k < Q; k++)
                for (int s = 0; s < seg; s++)
                {
                    int a = st + k * (seg + 1) + s, b = a + 1, d = st + (k + 1) % N * (seg + 1) + s, e = d + 1;
                    Tri(a, b, d);
                    Tri(b, e, d);
                }

            return this;
        }

        static Vector3 Cross(Vector3 a, Vector3 b)
        {
            return new Vector3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
        }

        public Geo Ring(float R, float r, int seg, int sr, string col, Matrix4x4 m, float g = 0)
        {
            var q = new Vector3[seg];
            for (int k = 0; k < seg; k++)
            {
                float a = k / (float)seg * M.TAU;
                q[k] = new Vector3(Mathf.Cos(a) * R, 0, Mathf.Sin(a) * R);
            }

            return Tube(q, r, sr, col, m, true, g);
        }

        /// <summary>A flat sheet. zOf may bend it.</summary>
        public Geo Plane(float w, float h, string col, Matrix4x4 m, float g = 0, int nx = 1, int ny = 1, Func<float, float, float> zOf = null)
        {
            Vector3 cc = M.Rgb(col);
            int st = p.Count;
            for (int j = 0; j <= ny; j++)
                for (int k = 0; k <= nx; k++)
                {
                    float x = (k / (float)nx - .5f) * w, y = (j / (float)ny - .5f) * h;
                    Vert(x, y, zOf != null ? zOf(x, y) : 0, 0, 0, 1, cc, g, m);
                }

            for (int j = 0; j < ny; j++)
                for (int k = 0; k < nx; k++)
                {
                    int a = st + j * (nx + 1) + k;
                    Quad(a, a + 1, a + nx + 2, a + nx + 1);
                }

            return this;
        }

        /// <summary>A flat outline (x, y, x, y ... counter clockwise) pushed out in z.</summary>
        public Geo Slab(float[] xy, float d, string col, Matrix4x4 m, float g = 0)
        {
            Vector3 cc = M.Rgb(col);
            int N = xy.Length / 2;
            xy = Round(xy);
            List<int> f = Ears(xy);
            for (int s = 1; s >= -1; s -= 2)
            {
                int st = p.Count;
                for (int k = 0; k < N; k++)
                    Vert(xy[k * 2], xy[k * 2 + 1], s * d / 2, 0, 0, s, cc, g, m);
                for (int k = 0; k < f.Count; k += 3)
                    if (s > 0)
                        Tri(st + f[k], st + f[k + 1], st + f[k + 2]);
                    else
                        Tri(st + f[k], st + f[k + 2], st + f[k + 1]);
            }

            for (int k = 0; k < N; k++)
            {
                int e = (k + 1) % N;
                float ax = xy[k * 2], ay = xy[k * 2 + 1], bx = xy[e * 2], by = xy[e * 2 + 1], dx = bx - ax, dy = by - ay, l = M.Hypot(dx, dy);
                if (l == 0)
                    l = 1;
                Quad(Vert(ax, ay, -d / 2, dy / l, -dx / l, 0, cc, g, m), Vert(bx, by, -d / 2, dy / l, -dx / l, 0, cc, g, m), Vert(bx, by, d / 2, dy / l, -dx / l, 0, cc, g, m), Vert(ax, ay, d / 2, dy / l, -dx / l, 0, cc, g, m));
            }

            return this;
        }

        // an outline that goes the wrong way round is turned round
        static float[] Round(float[] q)
        {
            int N = q.Length / 2;
            float a = 0;
            for (int k = 0; k < N; k++)
            {
                int e = (k + 1) % N;
                a += q[k * 2] * q[e * 2 + 1] - q[e * 2] * q[k * 2 + 1];
            }

            if (a >= 0)
                return q;
            var o = new float[q.Length];
            for (int k = 0; k < N; k++)
            {
                o[k * 2] = q[(N - 1 - k) * 2];
                o[k * 2 + 1] = q[(N - 1 - k) * 2 + 1];
            }

            return o;
        }

        // cuts a polygon into triangles, one ear after the other
        static List<int> Ears(float[] xy)
        {
            int N = xy.Length / 2;
            var idx = new List<int>();
            float area = 0;
            for (int k = 0; k < N; k++)
            {
                int e = (k + 1) % N;
                area += xy[k * 2] * xy[e * 2 + 1] - xy[e * 2] * xy[k * 2 + 1];
            }

            for (int k = 0; k < N; k++)
                idx.Add(area >= 0 ? k : N - 1 - k);
            var o = new List<int>();
            int guard = 0;
            while (idx.Count > 3 && guard++ < 2000)
            {
                bool cut = false;
                for (int k = 0; k < idx.Count; k++)
                {
                    int a = idx[(k + idx.Count - 1) % idx.Count], b = idx[k], c = idx[(k + 1) % idx.Count];
                    if (Side(xy, a, b, c) <= 1e-9f)
                        continue;
                    bool ok = true;
                    foreach (int q in idx)
                    {
                        if (q == a || q == b || q == c)
                            continue;
                        if (Side(xy, a, b, q) >= 0 && Side(xy, b, c, q) >= 0 && Side(xy, c, a, q) >= 0)
                        {
                            ok = false;
                            break;
                        }
                    }

                    if (!ok)
                        continue;
                    o.Add(a);
                    o.Add(b);
                    o.Add(c);
                    idx.RemoveAt(k);
                    cut = true;
                    break;
                }

                if (!cut)
                {
                    int a = idx[idx.Count - 1], b = idx[0], c = idx[1];
                    o.Add(a);
                    o.Add(b);
                    o.Add(c);
                    idx.RemoveAt(0);
                }
            }

            if (idx.Count == 3)
                o.AddRange(idx);
            return o;
        }

        static float Side(float[] q, int a, int b, int c)
        {
            return (q[b * 2] - q[a * 2]) * (q[c * 2 + 1] - q[a * 2 + 1]) - (q[b * 2 + 1] - q[a * 2 + 1]) * (q[c * 2] - q[a * 2]);
        }

        /// <summary>A panel with an oval window in it, and a rim that goes back by d.</summary>
        public Geo Hole(float w, float h, float rx, float ry, string col, Matrix4x4 m, float d, string rim)
        {
            Vector3 cc = M.Rgb(col), c2 = M.Rgb(rim);
            float k0 = Mathf.Atan2(h, w);
            var A = new List<float> { k0, Mathf.PI - k0, Mathf.PI + k0, M.TAU - k0 };
            for (int k = 0; k <= 48; k++)
                A.Add(k / 48f * M.TAU);
            A.Sort();
            int N = A.Count - 1;
            int[] a = new int[N + 1], b = new int[N + 1], e = new int[N + 1], f = new int[N + 1];
            for (int k = 0; k <= N; k++)
            {
                float t = A[k], C = Mathf.Cos(t), S = Mathf.Sin(t), q = 1f / Mathf.Pow(Mathf.Pow(Mathf.Abs(C), 3) + Mathf.Pow(Mathf.Abs(S), 3), 1f / 3f), x = C * q * rx, y = S * q * ry, r = Mathf.Min(w / 2 / Mathf.Max(Mathf.Abs(C), 1e-6f), h / 2 / Mathf.Max(Mathf.Abs(S), 1e-6f));
                a[k] = Vert(x, y, 0, 0, 0, 1, cc, 0, m);
                b[k] = Vert(C * r, S * r, 0, 0, 0, 1, cc, 0, m);
                e[k] = Vert(x, y, 0, -C, -S, .35f, c2, 0, m);
                f[k] = Vert(x * .90f, y * .93f, -d, -C, -S, .35f, c2, 0, m);
            }

            for (int k = 0; k < N; k++)
            {
                Quad(a[k], b[k], b[k + 1], a[k + 1]);
                Quad(f[k], e[k], e[k + 1], f[k + 1]);
            }

            return this;
        }

        public Mesh Build(string name = "geo")
        {
            var g = new Mesh { name = name };
            if (p.Count > 65535)
                g.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            var q = new List<Vector4>(c.Count);
            foreach (var k in c)
                q.Add(new Vector4(k.r, k.g, k.b, k.a));
            g.SetVertices(p);
            g.SetNormals(n);
            g.SetUVs(0, q);
            g.SetTriangles(i, 0);
            g.RecalculateBounds();
            return g;
        }
    }
}
