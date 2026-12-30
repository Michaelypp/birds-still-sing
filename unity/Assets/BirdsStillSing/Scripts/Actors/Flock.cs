using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>Pigeons that go round over the roofs. Others are free to fly, that is all they are here for.</summary>
    public class Flock : IActor
    {
        struct One
        {
            public float a, x, y, z, w, p;
        }

        /// <summary>0: nobody is out.</summary>
        public float k = 1;
        /// <summary>Moves all of them.</summary>
        public Vector3 at;
        readonly Vector3 c, r;
        readonly float size, speed;
        readonly One[] b;
        readonly CrowdMesh m;

        /// <summary>middle, and how far they go out in x, y and z.</summary>
        public Flock(Stage S, int n, Vector3 middle, Vector3 reach, float scale = .62f, float pace = .3f, int seed = 6, string tint = "#ffffff")
        {
            c = middle;
            r = reach;
            size = scale;
            speed = pace;
            var g = new Rng(seed);
            b = new One[n];
            for (int i = 0; i < n; i++)
                b[i] = new One { a = g.R(-.42f, .42f), x = g.R(-1.1f, 1.1f), y = g.R(-.8f, .8f), z = g.R(-1.2f, 1.2f), w = g.R(7.5f, 10), p = g.R(0, 6) };
            m = S.Crowd(MeshLib.Get("pigeon"), S.Mat(tint), n);
        }

        public void Tick(float dt, float t)
        {
            Vector3 c = this.c + at;
            for (int i = 0; i < b.Length; i++)
            {
                One q = b[i];
                float a = t * speed + q.a, s = k * size, flap = M.Sin(t * .7f + q.p) > .55f ? .5f : M.Sin(t * q.w + q.p);
                m.Set(i, M.At(c.x + M.Cos(a) * r.x + q.x, c.y + M.Sin(a * 2 + .6f) * r.y + q.y, c.z + M.Sin(a) * r.z + q.z, 0, Mathf.Atan2(-M.Cos(a) * r.z, -M.Sin(a) * r.x), 0, s, s * flap, s));
            }
        }
    }
}
