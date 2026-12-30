using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BirdsStillSing
{
    /// <summary>
    /// Camera, light, sky and picture.
    /// Everything built by the game hangs under "World", which is mirrored in z: inside it, z points towards the viewer,
    /// exactly as in the browser version, so all numbers can be compared. Your own objects can stand anywhere in the scene.
    /// </summary>
    public class Stage
    {
        public class Lamp
        {
            public Vector3 p, c;
            public float r = 1;
            public void Set(float x, float y, float z, float reach, string col, float k)
            {
                p = new Vector3(x, y, z);
                r = reach;
                c = M.Rgb(col, k);
            }
        }

        public readonly Transform world;
        public readonly Camera cam, screen;
        public Vector3 pos = new Vector3(0, 2, 10), look = new Vector3(0, 1, 0);
        public float fov = 32, shake, drift = .06f, ease = 1.6f;
        /// <summary>How dizzy the picture is (0 to 1); swayT is where that goes to.</summary>
        public float sway, swayT;
        public readonly Lamp[] lamp = new Lamp[6];
        public float shSize = 7, bloom = .55f, expo = 1, vig = .45f, sat = 1, grain = .035f;
        public Vector3 shAt = new Vector3(0, 1, 0), warm = Vector3.one;
        public Vector3 sunDir = Vector3.up, sunCol, skyLight, groundLight, fogCol, fogRange, glowDir = new Vector3(0, 0, -1), glowCol;
        public float shadowK, stars, sharp = 1;
        public float w, h;
        const int ScreenLayer = 31;
        Vector3 p1, l1;
        float f1;
        bool placed;
        RenderTexture hdr, shadow;
        RenderTexture[] down, up;
        readonly Material post, picture, skyMat, depthMat;
        readonly Transform skyBall, quad;
        readonly CommandBuffer cmd;
        readonly List<MeshRenderer> casters = new List<MeshRenderer>();
        readonly List<CrowdMesh> crowds = new List<CrowdMesh>();
        readonly List<Object> made = new List<Object>();
        static Shader lit, rock, set, beam;
        Texture2D fibre;
        Vector4 cloudCol, cloudForm = new Vector4(1, .5f, .25f, .004f);

        public Stage(Transform owner)
        {
            for (int i = 0; i < 6; i++)
                lamp[i] = new Lamp();
            world = new GameObject("World").transform;
            world.SetParent(owner, false);
            world.localScale = new Vector3(1, 1, -1);
            lit = Load("BirdsStillSing/Lit");
            rock = Load("BirdsStillSing/Rock");
            set = Load("BirdsStillSing/Set");
            beam = Load("BirdsStillSing/Beam");
            fibre = Fibre();
            Shader.SetGlobalTexture("_SSTex", fibre);
            post = new Material(Load("Hidden/BirdsStillSing/Post"));
            picture = new Material(Load("BirdsStillSing/Screen"));
            depthMat = new Material(Load("Hidden/BirdsStillSing/ShadowDepth"));
            skyMat = new Material(Load("BirdsStillSing/Sky"));
            cam = NewCam("Scene camera", owner);
            cam.depth = -10;
            cam.nearClipPlane = .1f;
            cam.farClipPlane = 400;
            cam.cullingMask = ~(1 << ScreenLayer | 1 << 5);
            cam.allowHDR = true;
            cam.allowMSAA = true;
            screen = NewCam("Screen camera", owner);
            screen.depth = 10;
            screen.orthographic = true;
            screen.orthographicSize = 1;
            screen.cullingMask = 1 << ScreenLayer;
            screen.nearClipPlane = .1f;
            screen.farClipPlane = 5;
            screen.allowHDR = false;
            screen.allowMSAA = false;
            screen.transform.position = new Vector3(0, -500, 0);
            screen.tag = "MainCamera";
            var q = new Mesh { name = "screen" };
            q.vertices = new[] { new Vector3(-1, -1, 0), new Vector3(1, -1, 0), new Vector3(1, 1, 0), new Vector3(-1, 1, 0) };
            q.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
            q.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            q.bounds = new Bounds(Vector3.zero, Vector3.one * 1000);
            quad = Bare("Picture", screen.transform, q, picture);
            quad.localPosition = new Vector3(0, 0, 1);
            quad.gameObject.layer = ScreenLayer;
            var ball = new Geo().Ball(200, 200, 200, "#ffffff", Matrix4x4.identity, 0, 24, 16).Build("sky");
            skyBall = Bare("Sky", owner, ball, skyMat);
            shadow = new RenderTexture(2048, 2048, 24, SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RFloat) ? RenderTextureFormat.RFloat : RenderTextureFormat.ARGBHalf)
            { name = "sun shadow", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            shadow.Create();
            cmd = new CommandBuffer { name = "BirdsStillSing shadow" };
            Resize(Mathf.Max(16, Screen.width), Mathf.Max(16, Screen.height));
        }

        static Shader Load(string name)
        {
            return Files.Get<Shader>(name);
        }

        static Camera NewCam(string name, Transform owner)
        {
            var g = new GameObject(name);
            g.transform.SetParent(owner, false);
            var c = g.AddComponent<Camera>();
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = Color.black;
            Plain(c);
            return c;
        }

        // the game makes its own light, shadow and glow; what the project does for its other games is not needed here
        static void Plain(Camera c)
        {
            var d = c.GetUniversalAdditionalCameraData();
            d.renderPostProcessing = false;
            d.renderShadows = false;
            d.requiresColorOption = CameraOverrideOption.Off;
            d.requiresDepthOption = CameraOverrideOption.Off;
        }

        static Transform Bare(string name, Transform parent, Mesh m, Material mat)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.AddComponent<MeshFilter>().sharedMesh = m;
            var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return g.transform;
        }

        public void Resize(float width, float height)
        {
            w = width;
            h = height;
            int W = Mathf.Max(16, (int)w), H = Mathf.Max(16, (int)h);
            if (hdr != null && hdr.width == W && hdr.height == H)
                return;
            cam.targetTexture = null;
            Drop(hdr);
            if (down != null)
                foreach (var t in down)
                    Drop(t);
            if (up != null)
                foreach (var t in up)
                    Drop(t);
            var f = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
            hdr = new RenderTexture(W, H, 24, f, RenderTextureReadWrite.Linear)
            { name = "scene", antiAliasing = 4, filterMode = FilterMode.Bilinear };
            hdr.Create();
            cam.targetTexture = hdr;
            down = new RenderTexture[6];
            up = new RenderTexture[6];
            int a = W, b = H;
            for (int i = 0; i < 6; i++)
            {
                a = Mathf.Max(2, a >> 1);
                b = Mathf.Max(2, b >> 1);
                down[i] = new RenderTexture(a, b, 0, f, RenderTextureReadWrite.Linear)
                { filterMode = FilterMode.Bilinear };
                up[i] = new RenderTexture(a, b, 0, f, RenderTextureReadWrite.Linear)
                { filterMode = FilterMode.Bilinear };
            }

            quad.localScale = new Vector3(w / h, 1, 1);
            picture.SetTexture("_MainTex", hdr);
            picture.SetTexture("_BloomTex", up[0]);
        }

        /// <summary>Gives everything back when the game stops.</summary>
        public void Dispose()
        {
            Shader.SetGlobalTexture("_SSShadow", Texture2D.whiteTexture);
            Shader.SetGlobalTexture("_SSTex", Texture2D.whiteTexture);
            if (fibre)
                Object.Destroy(fibre);
            if (cam)
                cam.targetTexture = null;
            Drop(hdr);
            Drop(shadow);
            if (down != null)
                foreach (var t in down)
                    Drop(t);
            if (up != null)
                foreach (var t in up)
                    Drop(t);
            foreach (var o in made)
                if (o)
                    Object.Destroy(o);
            made.Clear();
            foreach (var m in new[] { post, picture, skyMat, depthMat })
                if (m)
                    Object.Destroy(m);
            cmd?.Release();
        }

        static void Drop(RenderTexture t)
        {
            if (t)
            {
                t.Release();
                Object.Destroy(t);
            }
        }

        // ---- the light of a scene, in one line each
        public void Sky(string top, string mid, string bot, float k = 1)
        {
            SkyV(M.Rgb(top, k), M.Rgb(mid, k), M.Rgb(bot, k));
        }

        public void SkyV(Vector3 top, Vector3 mid, Vector3 bot)
        {
            skyMat.SetVector("_Top", top);
            skyMat.SetVector("_Mid", mid);
            skyMat.SetVector("_Bot", bot);
            stars = 0;
            glowCol = Vector3.zero;
            sharp = 1;
            cloudCol = Vector4.zero;
        }

        /// <summary>Changes only the upper sky and the horizon; everything else in the sky stays.</summary>
        public void SkyTone(Vector3 top, Vector3 mid)
        {
            skyMat.SetVector("_Top", top);
            skyMat.SetVector("_Mid", mid);
        }

        /// <summary>Clouds in the sky: colour, how much of them (0 to 1), how small, how open the sky is, how soft their edges are, how fast they go. Sky() takes them away again.</summary>
        public void Clouds(string col, float k, float size = 1, float cover = .5f, float soft = .25f, float speed = .002f)
        {
            Clouds(M.Rgb(col), k, size, cover, soft, speed);
        }

        public void Clouds(Vector3 col, float k, float size = 1, float cover = .5f, float soft = .25f, float speed = .002f)
        {
            cloudCol = new Vector4(col.x, col.y, col.z, k);
            cloudForm = new Vector4(size, cover, soft, speed);
        }

        public void Sun(float x, float y, float z, string col, float k, float sh = 1)
        {
            SunV(x, y, z, M.Rgb(col, k), k > 0 ? sh : 0);
        }

        public void SunV(float x, float y, float z, Vector3 col, float sh)
        {
            sunDir = new Vector3(x, y, z).normalized;
            sunCol = col;
            shadowK = sh;
        }

        public void Amb(string sky, string ground, float k = 1)
        {
            skyLight = M.Rgb(sky, k);
            groundLight = M.Rgb(ground, k);
        }

        public void Fog(string c, float a, float b, float k = 1)
        {
            fogCol = M.Rgb(c);
            fogRange = new Vector3(a, b, k);
        }

        public void Reset()
        {
            for (int i = world.childCount - 1; i >= 0; i--)
            {
                var g = world.GetChild(i).gameObject;
                g.SetActive(false);
                Object.Destroy(g);
            }

            foreach (var o in made)
                if (o)
                    Object.Destroy(o);
            made.Clear();
            casters.Clear();
            crowds.Clear();
            foreach (var l in lamp)
            {
                l.r = 1;
                l.c = Vector3.zero;
            }

            Sun(0, 1, 0, "#000000", 0, 0);
            Amb("#404040", "#202020");
            Fog("#000000", 50, 200, 0);
            Sky("#000000", "#000000", "#000000");
            bloom = .55f;
            expo = 1;
            vig = .45f;
            sat = 1;
            warm = Vector3.one;
            shSize = 7;
            shAt = new Vector3(0, 1, 0);
            shake = sway = swayT = 0;
            drift = .06f;
            ease = 1.6f;
            placed = false;
        }

        /// <summary>Puts the camera somewhere at once.</summary>
        public void Cut(float px, float py, float pz, float lx, float ly, float lz, float f)
        {
            pos = p1 = new Vector3(px, py, pz);
            look = l1 = new Vector3(lx, ly, lz);
            fov = f1 = f;
            placed = true;
        }

        /// <summary>Lets the camera glide there.</summary>
        public void To(float px, float py, float pz, float lx, float ly, float lz, float f, float k = 1.6f)
        {
            pos = new Vector3(px, py, pz);
            look = new Vector3(lx, ly, lz);
            fov = f;
            ease = k;
        }

        public void Tick(float dt, float t, float mx, float my)
        {
            if (!placed)
                Cut(pos.x, pos.y, pos.z, look.x, look.y, look.z, fov);
            float e = 1 - Mathf.Exp(-ease * dt);
            p1 = Vector3.Lerp(p1, pos, e);
            l1 = Vector3.Lerp(l1, look, e);
            f1 = Mathf.Lerp(f1, fov, e);
            shake = Mathf.Max(0, shake - dt * 1.6f);
            float z = sway = M.Damp(sway, swayT, 1.8f, dt), s = shake * shake * .25f, d = drift, wide = M.Clamp(1.5f / (w / h), 1, 2.4f);
            var c = new Vector3(p1.x + M.Sin(t * .31f) * d + mx * d * 2.2f + (M.Noise2(t * 24, 1) - .5f) * s, p1.y + M.Sin(t * .43f) * d * .6f - my * d * 1.4f + (M.Noise2(t * 24, 5) - .5f) * s, p1.z);
            Vector3 at = l1 + new Vector3(M.Sin(t * .9f) * .25f * z, M.Sin(t * 1.24f) * .12f * z, 0);
            cam.transform.position = M.Flip(c);
            cam.transform.rotation = Quaternion.LookRotation(M.Flip(at - c), Vector3.up) * Quaternion.Euler(0, 0, M.Sin(t * 1.5f) * .085f * z * Mathf.Rad2Deg);
            cam.fieldOfView = 2 * Mathf.Atan(Mathf.Tan(M.Rad(f1) / 2) * wide * (1 + M.Sin(t * 2.1f) * .05f * z)) * Mathf.Rad2Deg;
            cam.aspect = w / h;
            skyBall.position = cam.transform.position;
        }

        public Vector3 CamPos => M.Flip(cam.transform.position);

        /// <summary>Called once per frame after everything has moved.</summary>
        public void Draw(float t)
        {
            Shader.SetGlobalFloat("_SSTime", t);
            Shader.SetGlobalVector("_SSCam", CamPos);
            Shader.SetGlobalVector("_SSSunDir", sunDir);
            Shader.SetGlobalVector("_SSSunCol", sunCol);
            Shader.SetGlobalVector("_SSSky", skyLight);
            Shader.SetGlobalVector("_SSGnd", groundLight);
            Shader.SetGlobalVector("_SSFogC", fogCol);
            Shader.SetGlobalVector("_SSFogR", fogRange);
            Shader.SetGlobalFloat("_SSShK", shadowK);
            skyMat.SetFloat("_Stars", stars);
            skyMat.SetFloat("_Sharp", sharp);
            skyMat.SetVector("_GlowD", glowDir.normalized);
            skyMat.SetVector("_GlowC", glowCol);
            skyMat.SetVector("_Cl", cloudCol);
            skyMat.SetVector("_Cq", cloudForm);
            var lp = new Vector4[6];
            var lc = new Vector4[6];
            for (int i = 0; i < 6; i++)
            {
                lp[i] = new Vector4(lamp[i].p.x, lamp[i].p.y, lamp[i].p.z, Mathf.Max(.001f, lamp[i].r));
                lc[i] = lamp[i].c;
            }

            Shader.SetGlobalVectorArray("_SSLP", lp);
            Shader.SetGlobalVectorArray("_SSLC", lc);
            if (shadowK > 0)
                Shadows();
            foreach (var c in crowds)
                c.Draw(cam);
            // the glow uses the last finished picture; one frame of delay cannot be seen
            RenderTexture s = hdr;
            for (int i = 0; i < 6; i++)
            {
                post.SetVector("_Px", new Vector4(.5f / s.width, .5f / s.height));
                post.SetFloat("_K", i == 0 ? .55f : 0);
                Graphics.Blit(s, down[i], post, 0);
                s = down[i];
            }

            RenderTexture a = down[5];
            for (int i = 4; i >= 0; i--)
            {
                post.SetTexture("_Base", down[i]);
                post.SetVector("_Px", new Vector4(1f / a.width, 1f / a.height));
                post.SetFloat("_K", .86f);
                Graphics.Blit(a, up[i], post, 1);
                a = up[i];
            }

            picture.SetFloat("_Bloom", bloom * .30f);
            picture.SetFloat("_Expo", expo);
            picture.SetFloat("_Vig", vig);
            picture.SetFloat("_Sat", sat);
            picture.SetFloat("_Grain", grain);
            picture.SetFloat("_T", t * 7.13f % 10f);
            picture.SetFloat("_Asp", w / h);
            picture.SetVector("_Warm", warm);
        }

        void Shadows()
        {
            Vector3 d = M.Flip(sunDir), at = M.Flip(shAt), p = at + d * 28, upv = Mathf.Abs(d.y) > .95f ? Vector3.forward : Vector3.up;
            float s = shSize;
            Matrix4x4 view = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(p, Quaternion.LookRotation(-d, upv), Vector3.one).inverse, proj = Matrix4x4.Ortho(-s, s, -s, s, .1f, 60);
            Shader.SetGlobalMatrix("_SSShadowM", proj * view);
            cmd.Clear();
            cmd.SetRenderTarget(shadow);
            cmd.ClearRenderTarget(true, true, Color.white);
            cmd.SetViewProjectionMatrices(view, proj);
            foreach (var r in casters)
                if (r && r.enabled && r.gameObject.activeInHierarchy)
                    cmd.DrawMesh(r.GetComponent<MeshFilter>().sharedMesh, r.transform.localToWorldMatrix, depthMat, 0, 0);
            Graphics.ExecuteCommandBuffer(cmd);
            Shader.SetGlobalTexture("_SSShadow", shadow);
        }

        /// <summary>Where a point of the game is on the screen, from the top left. z below zero is behind the camera.</summary>
        public Vector3 Project(Vector3 v)
        {
            Vector3 q = cam.WorldToViewportPoint(M.Flip(v));
            return new Vector3(q.x * w, (1 - q.y) * h, q.z);
        }

        /// <summary>A place on a part, in the numbers of the game.</summary>
        public static Vector3 W(Transform t, float x, float y, float z)
        {
            return M.Flip(t.TransformPoint(new Vector3(x, y, z)));
        }

        // ---- building
        public Transform Node(Transform parent, float x = 0, float y = 0, float z = 0, string name = "node")
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent ? parent : world, false);
            t.localPosition = new Vector3(x, y, z);
            return t;
        }

        public Transform Mesh(Transform parent, Geo g, Material m, bool shadow = true, string name = "shape")
        {
            var q = g.Build(name);
            made.Add(q);
            return Mesh(parent, q, m, shadow, name);
        }

        public Transform Mesh(Transform parent, Mesh g, Material m, bool shadow = true, string name = null)
        {
            Transform t = Node(parent, 0, 0, 0, name ?? g.name);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = g;
            var r = t.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off;
            r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            if (shadow)
                casters.Add(r);
            return t;
        }

        /// <summary>A material. rim: light round the edges; metal 1 looks like gold; glow multiplies the glow painted into the shape.</summary>
        public Material Mat(string tint = "#ffffff", float spec = 0, float gloss = 24, float metal = 0, string rim = null, float rimK = 1, float glow = 1, bool twoSided = false, float bob = 0)
        {
            var m = new Material(lit);
            made.Add(m);
            m.SetVector("_Tint", M.Rgb(tint));
            m.SetVector("_Rim", rim == null ? Vector3.zero : M.Rgb(rim, rimK));
            m.SetFloat("_Spec", spec);
            m.SetFloat("_Gloss", gloss);
            m.SetFloat("_Metal", metal);
            m.SetFloat("_Glow", glow);
            m.SetFloat("_Bob", bob);
            m.SetFloat("_Double", twoSided ? 1 : 0);
            m.SetFloat("_Cull", twoSided ? 0 : 2);
            m.SetVector("_ITint", Vector4.one);
            return m;
        }

        public Material Rock(float freq, float line = .9f, Texture mem = null, bool twoSided = false)
        {
            var m = new Material(rock);
            made.Add(m);
            m.SetFloat("_Freq", freq);
            m.SetFloat("_Line", line);
            m.SetVector("_Gold", M.Rgb("#ffb54a"));
            m.SetFloat("_Cull", twoSided ? 0 : 2);
            if (mem)
                m.SetTexture("_Mem", mem);
            return m;
        }

        /// <summary>What a set is seen in. Wood, cloth, metal and so on are painted into the shape itself (Tools~/kit.py); here is only what a scene adds. cave: what has been seen there stays faintly visible.</summary>
        public Material SetMat(string tint = "#ffffff", string rim = null, float rimK = 1, float glow = 1, Cave cave = null)
        {
            var m = new Material(set);
            made.Add(m);
            m.SetVector("_Tint", M.Rgb(tint));
            m.SetVector("_Rim", rim == null ? Vector3.zero : M.Rgb(rim, rimK));
            m.SetFloat("_Glow", glow);
            cave?.Share(m);
            return m;
        }

        /// <summary>One of the sets out of Data/sets.bytes (made by Tools~/sets.py).</summary>
        public Transform Set(Transform parent, string name, Material m = null, bool shadow = true)
        {
            return Mesh(parent, MeshLib.Get(name), m ? m : SetMat(), shadow);
        }

        /// <summary>Light that hangs in the air. "_K" of the material says how much.</summary>
        public Material Beam(Transform parent, string name, float k = 1)
        {
            var m = new Material(beam);
            made.Add(m);
            m.SetFloat("_K", k);
            Mesh(parent, MeshLib.Get(name), m, false);
            return m;
        }

        // The grain of things, in four layers that go on for ever: r blotches, g wood, b sand, a cloth
        static Texture2D Fibre()
        {
            const int N = 256;
            var d = new Color32[N * N];
            for (int y = 0, o = 0; y < N; y++)
                for (int x = 0; x < N; x++, o++)
                {
                    float u = x / (float)N, v = y / (float)N, w = v + (Tiled(u * 3, v * 4, 3, 4) - .5f) * .09f, s = u * 32, t = v * 32;
                    float r = Tiled(u * 5, v * 5, 5, 5) * .5f + Tiled(u * 11, v * 11, 11, 11) * .27f + Tiled(u * 23, v * 23, 23, 23) * .15f + Tiled(u * 47, v * 47, 47, 47) * .08f;
                    float g = Tiled(u * 2, w * 19, 2, 19) * .45f + Tiled(u * 4, w * 47, 4, 47) * .33f + Tiled(u * 9, w * 101, 9, 101) * .22f;
                    float b = Tiled(u * 61, v * 61, 61, 61) * .45f + Cell(x, y, N, N) * .55f;
                    int i = (int)s, j = (int)t;
                    float c = M.Sin(M.PI * ((i + j & 1) == 1 ? s - i : t - j)) * (.75f + .25f * Cell(i, j, 32, 32));
                    d[o] = new Color32((byte)(255 * M.Clamp((r - .5f) * 1.9f + .5f)), (byte)(255 * M.Clamp((g - .5f) * 1.8f + .5f)), (byte)(255 * b), (byte)(255 * c));
                }

            var q = new Texture2D(N, N, TextureFormat.RGBA32, true, true)
            { name = "grain", filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Repeat, anisoLevel = 4, hideFlags = HideFlags.DontSave };
            q.SetPixels32(d);
            q.Apply(true, true);
            return q;
        }

        static float Cell(int x, int y, int px, int py)
        {
            return M.Hash2((x % px + px) % px, (y % py + py) % py + px * 57);
        }

        static float Tiled(float x, float y, int px, int py)
        {
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
            float u = x - i, v = y - j, a = u * u * (3 - 2 * u), b = v * v * (3 - 2 * v);
            return M.Lerp(M.Lerp(Cell(i, j, px, py), Cell(i + 1, j, px, py), a), M.Lerp(Cell(i, j + 1, px, py), Cell(i + 1, j + 1, px, py), a), b);
        }

        public void Keep(Object o)
        {
            made.Add(o);
        }

        public CrowdMesh Crowd(Mesh g, Material m, int n)
        {
            var q = MeshLib.Mirror(g);
            made.Add(q);
            m.enableInstancing = true;
            var c = new CrowdMesh(q, m, n);
            crowds.Add(c);
            return c;
        }
    }

    /// <summary>Many copies of one shape, drawn together. Each has a placement and a tint.</summary>
    public class CrowdMesh
    {
        const int Batch = 400;
        public readonly int n;
        readonly Mesh mesh;
        readonly Material mat;
        readonly Matrix4x4[] m;
        readonly Vector4[] tint;
        readonly Vector4[] part = new Vector4[Batch];
        readonly Matrix4x4[] pm = new Matrix4x4[Batch];
        readonly MaterialPropertyBlock mpb = new MaterialPropertyBlock();

        public CrowdMesh(Mesh g, Material material, int count)
        {
            mesh = g;
            mat = material;
            n = count;
            m = new Matrix4x4[n];
            tint = new Vector4[n];
            for (int i = 0; i < n; i++)
            {
                m[i] = Matrix4x4.identity;
                tint[i] = Vector4.one;
            }
        }

        public void Set(int i, Matrix4x4 a)
        {
            a.m02 = -a.m02;
            a.m12 = -a.m12;
            a.m20 = -a.m20;
            a.m21 = -a.m21;
            a.m23 = -a.m23;
            m[i] = a;
        } // seen in a mirror

        public void Hide(int i)
        {
            m[i] = Matrix4x4.Scale(Vector3.zero);
        }

        public void Tint(int i, Vector3 c)
        {
            tint[i] = new Vector4(c.x, c.y, c.z, 1);
        }

        public void Draw(Camera cam)
        {
            for (int a = 0; a < n; a += Batch)
            {
                int k = Mathf.Min(Batch, n - a);
                System.Array.Copy(m, a, pm, 0, k);
                System.Array.Copy(tint, a, part, 0, k);
                mpb.SetVectorArray("_ITint", part);
                var rp = new RenderParams(mat)
                { camera = cam, matProps = mpb, worldBounds = new Bounds(Vector3.zero, Vector3.one * 2000), shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false };
                Graphics.RenderMeshInstanced(rp, mesh, 0, pm, k);
            }
        }
    }
}
