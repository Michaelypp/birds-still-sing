using System;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>The machine. Every version needs less of a body: 1 toy, 2 capsule, 3 egg, 4 ball, 5 a dot of light.</summary>
    public class Parrot : IActor
    {
        public const string Mint = "#7dffe0";
        public readonly Transform root, tilt;
        readonly Transform[] body = new Transform[5], eye = new Transform[5];
        readonly Material em;
        public int v;
        public float yaw = -.9f, yawT = -.9f, pow = 1, powT = 1, tiltT, tl, flick;
        float k, age = 3, hopT = -1;

        public static Geo Body(int i)
        {
            var g = new Geo();
            Matrix4x4 I = Matrix4x4.identity;
            Func<float[], float[]> soft = q => Geo.Soft(q);
            switch (i)
            {
                case 0:
                    g.Lathe(soft(new[] { .01f, -.50f, .22f, -.50f, .36f, -.42f, .44f, -.22f, .455f, .02f, .43f, .26f, .36f, .46f, .24f, .60f, .10f, .665f, .01f, .67f }), 40, "#f4efe2", I).Ring(.452f, .020f, 32, 6, "#67c9b4", M.At(0, -.03f, 0));
                    g.Ball(.13f, .29f, .055f, "#e4ddcc", M.At(-.02f, -.04f, .435f, .1f, 0, .2f)).Ball(.13f, .29f, .055f, "#e4ddcc", M.At(-.02f, -.04f, -.435f, -.1f, 0, .2f)).Lathe(new[] { .075f, 0, .055f, .09f, .005f, .16f }, 14, "#ffb23e", M.At(.40f, .16f, 0, 0, 0, -M.PI / 2 - .12f)).Ball(.055f, .20f, .20f, "#12181b", M.At(.375f, .335f, 0, 0, 0, .20f));
                    g.Tube(new[] { M.V(0, .66f, 0), M.V(-.02f, .80f, 0), M.V(.03f, .90f, 0) }, .013f, 6, "#b9b3a4", I).Ball(.042f, .042f, .042f, "#ff7a55", M.At(.03f, .92f, 0), .5f).Tube(new[] { M.V(-.42f, .05f, 0), M.V(-.60f, .05f, 0) }, .025f, 8, "#c9a24a", I).Ring(.085f, .028f, 16, 6, "#c9a24a", M.At(-.66f, .05f, .10f, M.PI / 2)).Ring(.085f, .028f, 16, 6, "#c9a24a", M.At(-.66f, .05f, -.10f, M.PI / 2)).Cyl(.045f, .06f, .06f, 10, "#c9a24a", M.At(.06f, -.55f, .15f)).Cyl(.045f, .06f, .06f, 10, "#c9a24a", M.At(.06f, -.55f, -.15f));
                    break;
                case 1:
                    g.Lathe(soft(new[] { .01f, -.52f, .20f, -.52f, .32f, -.44f, .385f, -.25f, .395f, .10f, .38f, .40f, .31f, .60f, .17f, .70f, .01f, .72f }), 40, "#f7f9fb", I).Ball(.045f, .15f, .25f, "#0f1417", M.At(.352f, .40f, 0, 0, 0, .10f)).Lathe(new[] { .05f, 0, .035f, .05f, .004f, .085f }, 12, "#c8d2d8", M.At(.375f, .20f, 0, 0, 0, -M.PI / 2 - .1f)).Ring(.396f, .008f, 40, 5, "#aeb9c0", M.At(0, .10f, 0));
                    break;
                case 2:
                    g.Lathe(soft(new[] { .01f, -.50f, .17f, -.485f, .31f, -.38f, .39f, -.18f, .40f, .06f, .35f, .32f, .24f, .54f, .11f, .655f, .01f, .675f }), 44, "#fcfdff", I).Ball(.03f, .028f, .20f, "#0f1417", M.At(.365f, .22f, 0, 0, 0, .2f));
                    break;
                case 3:
                    g.Ball(.36f, .36f, .36f, "#ffffff", M.At(0, .05f, 0), 0, 40, 28);
                    break;
                default:
                    g.Ball(.07f, .07f, .07f, "#ffffff", M.At(0, .10f, 0), 5);
                    break;
            }

            return g;
        }

        static Geo Eye(int i)
        {
            var g = new Geo();
            switch (i)
            {
                case 0:
                    return g.Ring(.115f, .026f, 24, 6, "#ffffff", M.At(.425f, .345f, 0, 0, 0, M.PI / 2 + .20f), 2.4f).Ball(.02f, .040f, .040f, "#ffffff", M.At(.430f, .35f, 0), 3.2f);
                case 1:
                    return g.Ball(.012f, .050f, .050f, "#ffffff", M.At(.396f, .41f, 0), 3.4f).Ball(.010f, .018f, .10f, "#ffffff", M.At(.394f, .33f, 0), 1.8f);
                case 2:
                    return g.Ball(.012f, .013f, .16f, "#ffffff", M.At(.392f, .22f, 0), 4.5f);
                case 3:
                    return g.Ring(.52f, .007f, 48, 5, "#ffffff", M.At(0, .05f, 0, .35f, 0, .2f), 2.5f);
                default:
                    return g.Ring(.22f, .004f, 40, 5, "#ffffff", M.At(0, .10f, 0, .3f, 0, .2f), 2.2f);
            }
        }

        public Parrot(Stage S, Transform parent, int version = 1, float s = 1)
        {
            root = S.Node(parent, 0, 0, 0, "Parrot");
            root.localScale = Vector3.one * s;
            tilt = S.Node(root, 0, 0, 0, "tilt");
            var m = S.Mat("#ffffff", .9f, 70, 0, "#bfeee4", .5f);
            em = S.Mat(Mint);
            for (int i = 0; i < 5; i++)
            {
                body[i] = S.Mesh(tilt, Body(i), m, true, "version " + (i + 1));
                eye[i] = S.Mesh(tilt, Eye(i), em, false, "eye");
            }

            Set(version);
        }

        public void Set(int version)
        {
            v = version;
            for (int i = 0; i < 5; i++)
            {
                body[i].gameObject.SetActive(i == v - 1);
                eye[i].gameObject.SetActive(i == v - 1);
            }
        }

        public void Sing(int i = 0)
        {
            k = 1;
        }

        public void Talk()
        {
            k = Mathf.Max(k, .55f);
        }

        public void Hop()
        {
            hopT = 0;
        }

        public void Tick(float dt, float t)
        {
            age += dt;
            k = M.Damp(k, 0, 7, dt);
            pow = M.Damp(pow, powT, 3, dt);
            yaw = M.Damp(yaw, yawT, 6, dt);
            tl = M.Damp(tl, tiltT, 6, dt);
            float h = 0;
            if (hopT >= 0)
            {
                hopT += dt / .3f;
                h = M.Sin(Mathf.Min(1, hopT) * M.PI) * .13f;
                if (hopT >= 1)
                    hopT = -1;
            }

            float fl = v >= 4 ? M.Sin(age * 1.6f) * .06f + .1f : 0;
            root.localRotation = M.XYZ(0, yaw, 0);
            tilt.localRotation = M.XYZ(tl, 0, k * .07f);
            tilt.localPosition = new Vector3(0, h + fl, 0);
            float f = flick > 0 ? (M.Sin(age * 31) * M.Sin(age * 7.3f) > flick ? .15f : 1) : 1, g = (.55f + k * 1.3f) * pow * f;
            em.SetVector("_Tint", M.Rgb(Mint, g + .02f));
        }
    }

    /// <summary>Many birds in many cages. Any bird can turn into a machine.</summary>
    public class Hall : IActor
    {
        public struct Seat
        {
            public Matrix4x4 m;
            public bool turned;
            public float yaw;
        }

        readonly CrowdMesh birds, machines;
        readonly Material bm;
        readonly Matrix4x4[] at;
        readonly byte[] state;
        public float jump;

        public Hall(Stage S, Seat[] seats, float bob = .05f, string cage = "#c08a3c", int seed = 5)
        {
            string[] pal = { "#cfd6da", "#b8a99a", "#a9b7c4", "#d9cbb2", "#9fb0a6", "#c9b8c6" };
            int n = seats.Length;
            bm = S.Mat(rim: "#ffffff", rimK: .12f, bob: bob);
            var c = Cage.Shape(10, .020f, 3, null, true, true, 4, 20).Build("small cage");
            S.Keep(c);
            var mm = new Geo().Lathe(new[] { .01f, -.50f, .20f, -.47f, .34f, -.32f, .39f, -.05f, .35f, .28f, .22f, .52f, .01f, .62f }, 14, "#eef4f6", Matrix4x4.identity).Ball(.03f, .07f, .07f, Parrot.Mint, M.At(.36f, .22f, 0), 5, 8, 6).Build("small machine");
            S.Keep(mm);
            birds = S.Crowd(MeshLib.Get("crowd"), bm, n);
            var cages = S.Crowd(c, S.Mat(cage, .5f, 30, 1), n);
            machines = S.Crowd(mm, S.Mat("#ffffff", .6f, 40), n);
            at = new Matrix4x4[n];
            state = new byte[n];
            var r = new Rng(seed);
            for (int i = 0; i < n; i++)
            {
                cages.Set(i, seats[i].m);
                at[i] = seats[i].m * M.At(0, Cage.Perch + .53f, 0, 0, (seats[i].turned ? seats[i].yaw : -M.PI / 2) + r.R(-.5f, .5f), 0);
                birds.Set(i, at[i]);
                machines.Hide(i);
                int k = r.I(pal.Length);
                birds.Tint(i, M.Rgb(pal[k], r.R(.75f, 1.1f)));
            }
        }

        public void Turn(int i)
        {
            if (state[i] != 0)
                return;
            state[i] = 1;
            birds.Hide(i);
            machines.Set(i, at[i]);
        }

        public void HopAll(float k)
        {
            jump = k;
        }

        public void Tick(float dt, float t)
        {
            jump *= Mathf.Exp(-1.2f * dt);
            bm.SetFloat("_Bob", .03f + jump * .35f);
        }
    }

    /// <summary>The professor.</summary>
    public class Heron : IActor
    {
        public readonly Transform root, head;
        float k, age;

        public Heron(Stage S, Transform parent)
        {
            root = S.Node(parent, 0, 0, 0, "Professor");
            var m = S.Mat(rim: "#dfeaf0", rimK: .3f);
            S.Mesh(root, MeshLib.Get("heron"), m);
            S.Mesh(root, MeshLib.Get("heronLegs"), m);
            head = S.Node(root, .31f, 2.12f, 0, "head");
            S.Mesh(head, MeshLib.Get("heronHead"), m);
            S.Mesh(head, new Geo().Ring(.058f, .008f, 20, 5, "#2a2320", M.At(.10f, .035f, .10f, M.PI / 2, 0, .1f)).Ring(.058f, .008f, 20, 5, "#2a2320", M.At(.10f, .035f, -.10f, M.PI / 2, 0, .1f)).Tube(new[] { M.V(.15f, .045f, .07f), M.V(.17f, .055f, 0), M.V(.15f, .045f, -.07f) }, .007f, 5, "#2a2320", Matrix4x4.identity), m, true, "glasses");
            var tie = M.At(.46f, 1.42f, 0, 0, M.PI / 2, 0);
            S.Mesh(root, new Geo().Slab(new[] { 0, 0, .13f, .07f, .13f, -.07f }, .03f, "#a8453a", tie).Slab(new[] { 0, 0, -.13f, .07f, -.13f, -.07f }, .03f, "#a8453a", tie), m, true, "bow tie");
        }

        public void Talk()
        {
            k = 1;
        }

        public void Tick(float dt, float t)
        {
            age += dt;
            k = M.Damp(k, 0, 5, dt);
            head.localRotation = M.XYZ(0, M.Sin(age * .37f) * .18f, M.Sin(age * .8f) * .04f - k * .14f);
        }
    }

    /// <summary>A wild goose in the air.</summary>
    public class Goose : IActor
    {
        public readonly Transform root;
        readonly Transform b, l, r;
        float p;

        public Goose(Stage S, Transform parent, Material m, float phase)
        {
            root = S.Node(parent, 0, 0, 0, "Goose");
            b = S.Mesh(root, MeshLib.Get("goose"), m);
            l = S.Node(root, .12f, .08f, .12f, "wing left");
            r = S.Node(root, .12f, .08f, -.12f, "wing right");
            S.Mesh(l, MeshLib.Get("gwingL"), m);
            S.Mesh(r, MeshLib.Get("gwingR"), m);
            p = phase;
        }

        public void Tick(float dt, float t)
        {
            p += dt * 5.2f;
            float f = M.Sin(p);
            l.localRotation = M.XYZ(-f * .62f - .12f, 0, 0);
            r.localRotation = M.XYZ(f * .62f + .12f, 0, 0);
            b.localPosition = new Vector3(0, -f * .05f, 0);
        }
    }
}
