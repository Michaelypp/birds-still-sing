using System.Collections.Generic;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>Halos, sparks, dust, and the rings of light that run outwards when somebody sings.</summary>
    public class Fx
    {
        public class Halo
        {
            public Vector3 p, c;
            public float s, k = 1, shape;
        }

        struct Spark
        {
            public Vector3 p, v, c;
            public float s, t, life, g, drag, sway, ph, floor, grow, shape;
        }

        class Ring
        {
            public Vector3 p, c;
            public float r, max, speed, w, r0;
        }

        readonly Stage stage;
        readonly Mesh mesh;
        readonly List<Halo> halos = new List<Halo>();
        readonly List<Spark> sparks = new List<Spark>();
        readonly List<Ring> rings = new List<Ring>();
        readonly List<Vector3> vp = new List<Vector3>(), vq = new List<Vector3>();
        readonly List<Vector4> vc = new List<Vector4>();
        readonly List<int> ix = new List<int>();
        readonly Vector4[] pp = new Vector4[8], pc = new Vector4[8];

        public Fx(Stage s, Transform owner)
        {
            stage = s;
            mesh = new Mesh { name = "glows", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.MarkDynamic();
            var g = new GameObject("Glows");
            g.transform.SetParent(owner, false);
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = new Material(Files.Get<Shader>("BirdsStillSing/Glow"));
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        public void Clear()
        {
            halos.Clear();
            sparks.Clear();
            rings.Clear();
        }

        /// <summary>A light that stays. Change p, s (size) and k (strength) of what comes back. shape 1 is an out-of-focus disc; from 3 up to 4 it is smoke, and the part behind the point makes every cloud a different one.</summary>
        public Halo AddHalo(float x, float y, float z, float size, string col, float k = 1, float shape = 0)
        {
            var h = new Halo { p = new Vector3(x, y, z), s = size, c = M.Rgb(col, k), shape = shape };
            halos.Add(h);
            return h;
        }

        /// <summary>Something small that flies off and goes out after life seconds. g pulls it down, drag slows it, grow makes it larger on the way.</summary>
        public void AddSpark(float x, float y, float z, float vx, float vy, float vz, float size, string col, float k, float life, float g = 0, float drag = 1, float sway = 0, float floor = -1e9f, float grow = 0, float shape = 0)
        {
            if (sparks.Count > 1500)
                sparks.RemoveAt(0);
            sparks.Add(new Spark { p = new Vector3(x, y, z), v = new Vector3(vx, vy, vz), s = size, c = M.Rgb(col, k), life = life, g = g, drag = drag, sway = sway, floor = floor, grow = grow, shape = shape, ph = M.Rnd() * 9 });
        }

        public void Burst(Vector3 p, int n, string col, float k = 1, float speed = 1.6f, float size = .07f, float life = 1.1f)
        {
            for (int i = 0; i < n; i++)
            {
                float a = M.Rnd() * M.TAU, e = M.Rnd() * 1.6f - .4f, s = speed * (.35f + M.Rnd() * .9f);
                AddSpark(p.x, p.y, p.z, M.Cos(a) * s, e * s, M.Sin(a) * s * .6f, size * (.6f + M.Rnd() * .8f), col, k, life * (.6f + M.Rnd() * .8f), .5f, 2.2f);
            }
        }

        /// <summary>What a note does to the world: a ring of light that grows until max.</summary>
        public void Pulse(Vector3 p, string col, float k = 1, float max = 9, float speed = 7, float w = .35f, float r0 = .2f)
        {
            if (rings.Count >= 8)
                rings.RemoveAt(0);
            rings.Add(new Ring { p = p, c = M.Rgb(col, k), r = r0, max = max, speed = speed, w = w, r0 = r0 });
        }

        public void Tick(float dt, float t)
        {
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                rings[i].r += rings[i].speed * dt;
                if (rings[i].r >= rings[i].max * 1.6f)
                    rings.RemoveAt(i);
            }

            for (int i = 0; i < 8; i++)
            {
                if (i >= rings.Count)
                {
                    pp[i] = Vector4.zero;
                    pc[i] = new Vector4(0, 0, 0, 1);
                    continue;
                }

                Ring q = rings[i];
                float f = Mathf.Pow(M.Clamp(1 - (q.r - q.r0) / (q.max * 1.6f)), 1.6f);
                pp[i] = new Vector4(q.p.x, q.p.y, q.p.z, q.r);
                pc[i] = new Vector4(q.c.x * f, q.c.y * f, q.c.z * f, q.w * (1 + q.r * .06f));
            }

            Shader.SetGlobalVectorArray("_SSPP", pp);
            Shader.SetGlobalVectorArray("_SSPC", pc);
            vp.Clear();
            vq.Clear();
            vc.Clear();
            ix.Clear();
            Transform ct = stage.cam.transform;
            Vector3 R = ct.right, U = ct.up, F = ct.forward;
            foreach (var h in halos)
                if (h.k > 0)
                    Quad(h.p, h.s, h.c * h.k, h.shape, R, U, F);
            int w = 0;
            for (int i = 0; i < sparks.Count; i++)
            {
                Spark q = sparks[i];
                q.t += dt;
                if (q.t >= q.life)
                    continue;
                float d = Mathf.Exp(-q.drag * dt);
                q.v.x *= d;
                q.v.z *= d;
                q.v.y = q.v.y * d - q.g * dt;
                q.p.x += (q.v.x + M.Sin(t * 1.7f + q.ph) * q.sway) * dt;
                q.p.y += q.v.y * dt;
                q.p.z += q.v.z * dt;
                if (q.p.y < q.floor)
                {
                    q.p.y = q.floor;
                    q.v.y = 0;
                    q.v.x *= .8f;
                }

                sparks[w++] = q;
                float a = q.t / q.life, f = Mathf.Min(1, a * 8) * (1 - a) * (1 - a * .3f);
                Quad(q.p, q.s * (1 + q.grow * a), q.c * f, q.shape, R, U, F);
            }

            sparks.RemoveRange(w, sparks.Count - w);
            mesh.Clear();
            mesh.SetVertices(vp);
            mesh.SetUVs(0, vc);
            mesh.SetUVs(1, vq);
            mesh.SetTriangles(ix, 0, false);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2000);
        }

        void Quad(Vector3 p, float s, Vector3 c, float shape, Vector3 R, Vector3 U, Vector3 F)
        {
            Vector3 q = M.Flip(p) - F * (shape > 1.5f ? 0 : Mathf.Min(s * .35f, .4f));
            int a = vp.Count;
            var col = new Vector4(c.x, c.y, c.z, 1);
            for (int k = 0; k < 4; k++)
            {
                float x = k == 0 || k == 3 ? -1 : 1, y = k < 2 ? -1 : 1;
                vp.Add(q + (R * x + U * y) * s);
                vq.Add(new Vector3(x, y, shape));
                vc.Add(col);
            }

            ix.Add(a);
            ix.Add(a + 1);
            ix.Add(a + 2);
            ix.Add(a);
            ix.Add(a + 2);
            ix.Add(a + 3);
        }
    }
}
