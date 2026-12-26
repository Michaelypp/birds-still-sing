using System.Collections;
using UnityEngine;

namespace BirdsStillSing
{
    /// <summary>The title: the cage in the dark. It can be played.</summary>
    public class TitleScreen : Chapter
    {
        float idle;

        public override void Build()
        {
            isTitle = true;
            S.Sky("#120c08", "#1d120a", "#0a0705");
            S.Amb("#3a2c22", "#1c120b");
            S.Sun(-.5f, .8f, .45f, "#ffb765", 1.5f, 1);
            S.Fog("#120b07", 11, 26, 1);
            S.lamp[0].Set(1.9f, .55f, .9f, 4.6f, "#ffb84a", .85f);
            S.lamp[1].Set(5, 4, -3, 9, "#ff9340", .9f);
            S.bloom = 1.0f;
            S.shSize = 6;
            S.shAt = M.V(1.9f, 1.5f, 0);
            Transform root = S.Node(R, 1.9f, 0, 0);
            S.Mesh(R, new Geo().Plane(60, 40, "#4a3222", M.At(0, -.1f, 0, -M.PI / 2)), S.Mat("#ffffff", .2f, 12));
            CageAndBird(root, -1.05f);
            bird.sleep = 1;
            if (S.w < S.h)
                S.Cut(1.9f, 4.1f, 11.2f, 1.9f, 3.75f, 0, 28);
            else
                S.Cut(0, 2.0f, 11.2f, 0, 1.75f, 0, 29);
            S.drift = .1f;
            fx.AddHalo(1.9f, 1.5f, .3f, 2.6f, "#ffb040", .10f);
            canSing = true;
            ring = 14;
            for (int i = 0; i < 26; i++)
                fx.AddHalo(-7 + M.Rnd() * 14, -.05f + M.Rnd() * 5, -5 + M.Rnd() * 6, .015f + M.Rnd() * .03f, "#ffcf80", .4f);
            au.Music(G.content.Music("title"));
            ui.TitleMenu(false);
        }

        public override void OnNote(int i)
        {
            bird.sleep = 0;
            idle = 0;
            Sing(i);
        }

        protected override void Each(float dt, float t)
        {
            idle += dt;
            if (idle > 12)
                bird.sleep = Mathf.Min(1, bird.sleep + dt * .7f);
            bird.LookAt(M.Clamp((inp.pointer.x / S.w - .66f) * -1.6f, -1, 1), M.Clamp((.5f - inp.pointer.y / S.h) * 1.2f, -.6f, .6f));
            if (ui.page == null && !ui.carding && (inp.Has("enter") || inp.Has("act") && age > .5f))
            {
                inp.Forget("enter");
                inp.Forget("act");
                G.Goto(Mathf.Clamp(G.save.chapter, 1, Game.Count));
            }
        }

        public override IEnumerator Run()
        {
            yield break;
        }
    }
}
