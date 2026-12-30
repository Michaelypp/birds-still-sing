using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>The phone is a small lit room with mum in it.</summary>
    public class Phone
    {
        public readonly Transform root, room, glass;
        public readonly Material walls;
        public readonly Canary mum;

        public Phone(Stage S, Transform parent, float x, float y, float z)
        {
            root = S.Node(parent, x, y, z, "Phone");
            S.Set(root, "phone_body");
            room = S.Node(root, 0, 0, 0, "room");
            S.Set(room, "phone_room", walls = S.SetMat(glow: 0), false);
            mum = new Canary(S, room, .98f, -1.75f, "#fff0dc");
            mum.root.localPosition = M.V(-.05f, 1.28f, -.72f);
            mum.fade = mum.fadeT = .20f;
            Glasses(S, mum);
            glass = S.Mesh(root, new Geo().Plane(2.15f, 4.0f, "#05070b", M.At(0, 2.06f, .02f)), S.Mat("#ffffff", 2, 90), true, "screen off");
        }

        /// <summary>Mum's glasses.</summary>
        public static void Glasses(Stage S, Canary b)
        {
            var g = new Geo();
            for (int s = 1; s >= -1; s -= 2)
                g.Ring(.092f, .010f, 24, 5, "#5a2c18", M.At(.262f, .200f, .168f * s, 0, -s * .72f, -M.PI / 2));
            g.Tube(new[] { M.V(.328f, .205f, .100f), M.V(.350f, .222f, 0), M.V(.328f, .205f, -.100f) }, .010f, 5, "#5a2c18", Matrix4x4.identity);
            S.Mesh(b.head, g, S.Mat(), true, "glasses");
        }
    }
}
