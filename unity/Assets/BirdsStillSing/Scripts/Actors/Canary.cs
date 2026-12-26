using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>Anything that moves by itself every frame.</summary>
    public interface IActor
    {
        void Tick(float dt, float t);
    }

    /// <summary>The canary, and every other small bird: same body, another tint. Faces +x.</summary>
    public class Canary : IActor
    {
        /// <summary>Colours of the five notes.</summary>
        public static readonly string[] Note = { "#ff842a", "#ff982c", "#ffac38", "#ffbe58", "#ffd084" };
        public readonly Transform root, tilt, head, beakUp, beakLow;
        public readonly Material m;
        readonly Transform body, headMesh, wingL, wingR, legs;
        readonly Transform[] eyes = new Transform[2];
        /// <summary>yawT: where it wants to face. fade: colour lost, 0 to 1. sleep, shy: 0 to 1. fly: 1 in the air.</summary>
        public float yaw, yawT, fade, fadeT, sleep, shy, fly, pitch, roll, flapA, flapP, nod;
        /// <summary>A wing round the one who sits next to it, 0 to 1: left and right.</summary>
        public float armL, armR;
        float al, ar, lookX, lookY, lx, ly, blink = 1.5f, singing, singP, hopT = -1, hopH = .16f, spread, age, squash, open, cock, eyeShut;

        public Canary(Stage S, Transform parent, float s = 1, float yaw = -.65f, string tint = "#ffffff", string rim = "#ffe2a0")
        {
            root = S.Node(parent, 0, 0, 0, "Canary");
            root.localScale = Vector3.one * s;
            tilt = S.Node(root, 0, 0, 0, "tilt");
            m = S.Mat(tint, .10f, 10, 0, rim, .55f);
            Material e = S.Mat("#ffffff", 1.4f, 60, 0, null, 1, 1.4f);
            body = S.Mesh(tilt, MeshLib.Get("body"), m);
            head = S.Node(tilt, .19f, .27f, 0, "head");
            headMesh = S.Mesh(head, MeshLib.Get("head"), m);
            beakUp = S.Node(head, .285f, .135f, 0, "beak up");
            beakLow = S.Node(head, .285f, .125f, 0, "beak low");
            S.Mesh(beakUp, MeshLib.Get("beakU"), m);
            S.Mesh(beakLow, MeshLib.Get("beakL"), m);
            for (int i = 0; i < 2; i++)
            {
                int k = i == 0 ? 1 : -1;
                eyes[i] = S.Node(head, .218f, .20f, .176f * k, "eye");
                eyes[i].localRotation = M.XYZ(0, -k * .95f, 0);
                S.Mesh(eyes[i], MeshLib.Get("eye"), e).localScale = new Vector3(1, 1, k);
            }

            wingL = S.Node(tilt, .13f, .13f, .315f, "wing left");
            wingR = S.Node(tilt, .13f, .13f, -.315f, "wing right");
            wingL.localScale = wingR.localScale = Vector3.one * 1.18f;
            S.Mesh(wingL, MeshLib.Get("wingL"), m);
            S.Mesh(wingR, MeshLib.Get("wingR"), m);
            legs = S.Node(tilt, .03f, -.32f, 0, "legs");
            S.Mesh(legs, MeshLib.Get("legs"), m).localPosition = new Vector3(-.03f, .32f, 0);
            this.yaw = yawT = yaw;
            age = M.Rnd() * 9;
        }

        public void Sing(int i = 2, float d = .3f)
        {
            singing = d;
            singP = i / 4f;
            squash = .5f;
        }

        public void Hop(float h = .16f)
        {
            if (hopT < 0)
            {
                hopT = 0;
                hopH = h;
            }
        }

        public void Flap(float p = 1)
        {
            flapA = Mathf.Min(1.4f, flapA + p);
        }

        public void LookAt(float x, float y)
        {
            lookX = x;
            lookY = y;
        }

        public Vector3 Mouth()
        {
            return Stage.W(beakUp, .1f, 0, 0);
        }

        public void Tint(float r, float g, float b)
        {
            m.SetVector("_Tint", new Vector4(r, g, b, 1));
        }

        public void Tick(float dt, float t)
        {
            age += dt;
            float T = age;
            yaw = M.Damp(yaw, yawT, 7, dt);
            fade = M.Damp(fade, fadeT, 1.4f, dt);
            m.SetFloat("_Fade", fade);
            squash = M.Damp(squash, 0, 9, dt);
            float hy = 0, sq = 0;
            if (hopT >= 0)
            {
                hopT += dt / .34f;
                if (hopT >= 1)
                {
                    hopT = -1;
                    squash = .8f;
                }
                else
                {
                    hy = M.Sin(hopT * M.PI) * hopH;
                    sq = -M.Sin(hopT * M.PI) * .05f;
                }
            }

            flapA = M.Damp(flapA, 0, fly > 0 ? 2.5f : 4.5f, dt);
            float fa = Mathf.Max(flapA, fly * .35f);
            flapP += dt * (12 + 16 * Mathf.Min(1, fa));
            spread = M.Damp(spread, M.Clamp(fa * 2.2f + fly * .9f), 10, dt);
            root.localRotation = M.XYZ(0, yaw, 0);
            tilt.localRotation = M.XYZ(roll, 0, pitch - sleep * .05f);
            tilt.localPosition = new Vector3(0, hy + (fly > 0 ? M.Sin(flapP) * -.035f * spread : 0), 0);
            float br = M.Sin(T * (sleep > .5f ? 1.5f : 3.1f)) * .012f, s = squash * .10f + sq;
            body.localScale = new Vector3(1 + s * .6f, 1 - s + br, 1 + s * .6f + br);
            singing = Mathf.Max(0, singing - dt);
            open = M.Damp(open, (singing > 0 ? 1 : 0) * (.75f + .25f * M.Sin(T * 42)), 26, dt);
            beakUp.localRotation = M.XYZ(0, 0, open * .30f);
            beakLow.localRotation = M.XYZ(0, 0, -open * .52f);
            lx = M.Damp(lx, lookX, 6, dt);
            ly = M.Damp(ly, lookY, 6, dt);
            cock = M.Damp(cock, M.Sin(T * .53f) > .86f ? .28f : 0, 7, dt);
            nod = M.Damp(nod, 0, 5, dt);
            head.localRotation = M.YXZ(cock, -lx * .75f, ly * .5f + open * (.22f + .28f * singP) - sleep * .55f - nod * .5f - shy * .35f);
            head.localPosition = new Vector3(.19f - sleep * .05f, .27f - sleep * .10f + open * .02f, 0);
            headMesh.localScale = new Vector3(1, 1, 1 + open * .03f);
            blink -= dt;
            if (blink < -.12f)
                blink = 1.2f + M.Rnd() * 3.6f;
            eyeShut = M.Damp(eyeShut, Mathf.Max(sleep, blink < 0 ? 1 : 0), 30, dt);
            foreach (var e in eyes)
                e.localScale = new Vector3(1, 1 - .9f * eyeShut, 1);
            al = M.Damp(al, armL, 3, dt);
            ar = M.Damp(ar, armR, 3, dt);
            float f = M.Sin(flapP) * spread, u = spread, jig = open * .08f * M.Sin(T * 30);
            wingL.localRotation = M.XYZ(.10f - u * (.35f + f * 1.05f) - jig - al * .1f, M.Lerp(u * 1.12f, .80f, al), .10f - u * .1f - al * .65f);
            wingR.localRotation = M.XYZ(-.10f + u * (.35f + f * 1.05f) + jig + ar * .1f, -M.Lerp(u * 1.12f, .80f, ar), .10f - u * .1f - ar * .65f);
            legs.localRotation = M.XYZ(0, 0, -fly * 1.25f);
            legs.localPosition = new Vector3(.03f - fly * .10f, -.32f + fly * .06f, 0);
            legs.localScale = Vector3.one * (1 - fly * .25f);
        }
    }
}
