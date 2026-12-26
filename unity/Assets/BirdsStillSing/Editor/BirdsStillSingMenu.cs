using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace BirdsStillSing
{
    /// <summary>
    /// The menu "鸟儿还在唱": open the scene, start at any chapter, change the words, check them, build.
    /// When the project is opened for the first time it also makes the render pipeline asset. In other projects it touches nothing by itself.
    /// </summary>
    public static class BirdsStillSingMenu
    {
        const string Menu = "鸟儿还在唱/", SceneId = "5c1a5e0f3b7d4c1e9a6f2d8b4e7c9a10", WordsId = "5c1a5e0f3b7d4c1e9a6f2d8b4e7c9a11";
        static string ScenePath => AssetDatabase.GUIDToAssetPath(SceneId);
        static string WordsPath => AssetDatabase.GUIDToAssetPath(WordsId);
        // ------------------------------------------------------------ once, when the project is opened
        [InitializeOnLoadMethod]
        static void Hello()
        {
            EditorApplication.delayCall += Once;
        }

        static void Once()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += Once;
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode || PlayerSettings.productName != "The Birds Still Sing")
                return;
            if (GraphicsSettings.defaultRenderPipeline == null && QualitySettings.renderPipeline == null)
                MakePipeline();
            if (SessionState.GetBool("BirdsStillSing.opened", false))
                return;
            SessionState.SetBool("BirdsStillSing.opened", true);
            Scene s = SceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(s.path) && !s.isDirty && File.Exists(ScenePath))
                EditorSceneManager.OpenScene(ScenePath);
        }

        // The game's own shaders work in every pipeline; this one is for the things you add yourself
        static void MakePipeline()
        {
            try
            {
                string root = Path.GetDirectoryName(ScenePath).Replace('\\', '/'), dir = root + "/Settings", file = dir + "/Pipeline.asset";
                if (!AssetDatabase.IsValidFolder(dir))
                    AssetDatabase.CreateFolder(root, "Settings");
                var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(file);
                if (asset == null)
                {
                    ScriptableRendererData data = null;
                    MethodInfo make = typeof(UniversalRenderPipelineAsset).GetMethod("CreateRendererAsset", BindingFlags.NonPublic | BindingFlags.Static);
                    try
                    {
                        if (make != null)
                            data = make.Invoke(null, new object[] { file, RendererType.UniversalRenderer, true, "Renderer"}) as ScriptableRendererData;
                    }
                    catch (Exception)
                    {
                        data = null;
                    }

                    if (data == null)
                    {
                        data = ScriptableObject.CreateInstance<UniversalRendererData>();
                        AssetDatabase.CreateAsset(data, dir + "/Renderer.asset");
                        ResourceReloader.ReloadAllNullIn(data, UniversalRenderPipelineAsset.packagePath);
                    }

                    asset = UniversalRenderPipelineAsset.Create(data);
                    asset.msaaSampleCount = 4;
                    asset.supportsHDR = true;
                    AssetDatabase.CreateAsset(asset, file);
                }

                GraphicsSettings.defaultRenderPipeline = asset;
                AssetDatabase.SaveAssets();
                Debug.Log("鸟儿还在唱：渲染管线（URP）已经设好 / the render pipeline is ready: " + file);
            }
            catch (Exception e)
            {
                Debug.LogWarning("鸟儿还在唱：没能自动建好 URP 资源，游戏照样能玩 / could not make the URP asset, the game runs without it. " + e.Message);
            }
        }

        // ------------------------------------------------------------ playing
        static bool OpenScene()
        {
            if (SceneManager.GetActiveScene().path == ScenePath)
                return true;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return false;
            EditorSceneManager.OpenScene(ScenePath);
            return true;
        }

        static void From(int n)
        {
            if (EditorApplication.isPlaying)
            {
                var g = UnityEngine.Object.FindAnyObjectByType<Game>();
                if (g != null)
                {
                    g.Goto(n, true);
                    return;
                }
            }

            if (!OpenScene())
                return;
            SessionState.SetInt("BirdsStillSing.start", n);
            EditorApplication.EnterPlaymode();
        }

        [MenuItem(Menu + "打开场景 Open the scene", false, 0)]
        static void Open()
        {
            if (!EditorApplication.isPlaying)
                OpenScene();
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/1 望子成笼", false, 1)]
        static void C1()
        {
            From(1);
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/2 远走高飞", false, 2)]
        static void C2()
        {
            From(2);
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/3 鹦鹉学舌", false, 3)]
        static void C3()
        {
            From(3);
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/4 人云亦云", false, 4)]
        static void C4()
        {
            From(4);
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/5 报喜不报忧", false, 5)]
        static void C5()
        {
            From(5);
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/6 石沉大海", false, 6)]
        static void C6()
        {
            From(6);
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/7 鹏程万里", false, 7)]
        static void C7()
        {
            From(7);
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/8 坐井观天", false, 8)]
        static void C8()
        {
            From(8);
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/9 不平则鸣", false, 9)]
        static void C9()
        {
            From(9);
        }

        [MenuItem(Menu + "从这一章开始玩 Play from/10 倦鸟知还", false, 10)]
        static void C10()
        {
            From(10);
        }

        [MenuItem(Menu + "清除存档 Forget progress", false, 11)]
        static void Forget()
        {
            Save.Forget();
            Debug.Log("鸟儿还在唱：存档和设置已清除 / progress and settings forgotten");
        }

        // ------------------------------------------------------------ words, songs, numbers
        [MenuItem(Menu + "改文字、旋律、难度 Edit words, songs, numbers", false, 30)]
        static void Words()
        {
            var t = AssetDatabase.LoadAssetAtPath<TextAsset>(WordsPath);
            Selection.activeObject = t;
            EditorGUIUtility.PingObject(t);
            AssetDatabase.OpenAsset(t);
        }

        [MenuItem(Menu + "检查文字 Check the words", false, 31)]
        static void Check()
        {
            AssetDatabase.ImportAsset(WordsPath, ImportAssetOptions.ForceUpdate);
            try
            {
                var l = new Content(AssetDatabase.LoadAssetAtPath<TextAsset>(WordsPath).text).Check();
                if (l.Count == 0)
                    Debug.Log("鸟儿还在唱：content.json 没有问题 / content.json is fine");
                foreach (string s in l)
                    Debug.LogWarning("content.json — " + s);
            }
            catch (FormatException e)
            {
                Debug.LogError(e.Message);
            }
        }

        // ------------------------------------------------------------ building
        [MenuItem(Menu + "打包 Windows 版 Build for Windows", false, 50)]
        static void Windows()
        {
            Build(BuildTarget.StandaloneWindows64, "Build/Windows/TheBirdsStillSing.exe");
        }

        [MenuItem(Menu + "打包网页版 Build for the web", false, 51)]
        static void Web()
        {
            Build(BuildTarget.WebGL, "Build/Web");
        }

        static void Build(BuildTarget t, string path)
        {
            BuildTargetGroup g = BuildPipeline.GetBuildTargetGroup(t);
            if (!BuildPipeline.IsBuildTargetSupported(g, t))
            {
                EditorUtility.DisplayDialog("鸟儿还在唱", "这个平台的打包模块还没装。\n打开 Unity Hub → 安装 → 6000.6.9f1 右边的齿轮 → 添加模块。\n\nThe build module for this platform is missing. Add it in the Unity Hub.", "OK");
                return;
            }

            // the platform has to be the active one, or shaders for the other pipeline settings are left out. Afterwards it is as before
            BuildTarget old = EditorUserBuildSettings.activeBuildTarget;
            if (old != t && !EditorUserBuildSettings.SwitchActiveBuildTarget(g, t))
                return;
            BuildReport r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = path, target = t, targetGroup = g });
            if (old != t)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(old), old);
            if (r.summary.result == BuildResult.Succeeded)
                EditorUtility.RevealInFinder(path);
        }
    }

    /// <summary>Just before a scene goes into a build, its Game object gets the list of the files in the folder Data. Scenes of other games are left alone.</summary>
    class TakeFilesAlong : IProcessSceneWithReport
    {
        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            foreach (GameObject o in scene.GetRootGameObjects())
            {
                var g = o.GetComponentInChildren<Game>(true);
                if (g != null)
                    g.files = Files.Collect();
            }
        }
    }
}
