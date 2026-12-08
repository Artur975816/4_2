using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Profiling;

[InitializeOnLoad]
public static class ReleaseEvidence
{
    const string Capture = "MossAndMoon.CaptureRelease";
    static readonly string[] Scenes = { "MainMenu", "Level1", "Level2", "Level3", "Settings", "Settings", "Settings" };
    static readonly string[] ShotNames = { "01-menu", "02-forest", "03-ruins", "04-warden", "05-settings-en", "06-settings-ru", "07-settings-kk" };
    static int step;
    static double next;
    static bool exitOnFinish;
    static Shooter1 shooter;
    static int shots;

    static ReleaseEvidence() => EditorApplication.playModeStateChanged += StateChanged;

    [MenuItem("Tools/Moon Garden/Capture release evidence")]
    public static void Begin()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Directory.CreateDirectory("Builds/ReleaseEvidence");
        SessionState.SetBool(Capture, true);
        Scene previous = EditorSceneManager.GetActiveScene();
        SessionState.SetString(Capture + ".Scene", previous.path);
        SessionState.SetBool(Capture + ".Exit", Array.IndexOf(Environment.GetCommandLineArgs(), "-releaseEvidenceExit") >= 0);
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        ConfigureLandscapeGameView();
        EditorApplication.EnterPlaymode();
    }

    static void ConfigureLandscapeGameView()
    {
        var assembly = typeof(EditorWindow).Assembly;
        const BindingFlags instance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        var view = EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
        var size = assembly.GetType("UnityEditor.GameViewSize");
        var sizeType = assembly.GetType("UnityEditor.GameViewSizeType");
        var sizes = assembly.GetType("UnityEditor.GameViewSizes");
        var singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizes);
        var groups = singleton.GetProperty("instance", BindingFlags.Public | BindingFlags.Static).GetValue(null);
        var group = sizes.GetProperty("currentGroup", instance).GetValue(groups);
        int count = (int)group.GetType().GetMethod("GetTotalCount", instance).Invoke(group, null);
        var labels = (string[])group.GetType().GetMethod("GetDisplayTexts", instance).Invoke(group, null);
        int index = Array.FindIndex(labels, label => label.Contains("Release landscape"));
        if (index < 0)
        {
            object preset = Activator.CreateInstance(size, instance, null,
                new[] { Enum.ToObject(sizeType, 1), (object)960, 540, "Release landscape" }, null);
            group.GetType().GetMethod("AddCustomSize", instance).Invoke(group, new[] { preset });
            index = count;
        }
        view.GetType().GetProperty("selectedSizeIndex", instance).SetValue(view, index);
        view.maximized = true;
        view.Focus();
    }

    static void StateChanged(PlayModeStateChange state)
    {
        if (!SessionState.GetBool(Capture, false)) return;
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            exitOnFinish = SessionState.GetBool(Capture + ".Exit", false);
            step = 0;
            shots = 0;
            shooter = null;
            next = EditorApplication.timeSinceStartup + 2;
            EditorApplication.update += Tick;
        }
        else if (state == PlayModeStateChange.EnteredEditMode)
        {
            SessionState.SetBool(Capture, false);
            EditorApplication.update -= Tick;
            string scene = SessionState.GetString(Capture + ".Scene", "");
            if (File.Exists(scene)) EditorSceneManager.OpenScene(scene);
            if (SessionState.GetBool(Capture + ".Exit", false))
                EditorApplication.delayCall += () => EditorApplication.Exit(0);
        }
    }

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup < next) return;
        if (step < Scenes.Length * 2)
        {
            int index = step / 2;
            if (step % 2 == 0)
            {
                if (SceneManager.GetActiveScene().name != Scenes[index]) SceneManager.LoadScene(Scenes[index]);
            }
            else
            {
                GameObject.Find("Projectile pool")?.SetActive(false);
                GameObject.Find("Juice proof controls")?.SetActive(false);
                if (index >= 4) ReleaseLanguage.Preview(index - 4);
                if (index == 3) FrameBoss();
                string path = Path.GetFullPath($"Builds/ReleaseEvidence/{ShotNames[index]}.png");
                ScreenCapture.CaptureScreenshot(path, 2);
            }
            step++;
            next = EditorApplication.timeSinceStartup + 1.45;
            return;
        }

        if (step == Scenes.Length * 2)
        {
            ReleaseLanguage.Preview(null);
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-releaseEvidenceShotsOnly") >= 0)
            {
                Finish();
                return;
            }
            SceneManager.LoadScene("Level1");
            step++;
            next = EditorApplication.timeSinceStartup + 2;
            return;
        }

        if (shooter == null)
        {
            shooter = UnityEngine.Object.FindFirstObjectByType<Shooter1>();
            if (shooter == null) { Finish(); return; }
            shooter.fireCooldown = 0.01f;
            Profiler.logFile = Path.GetFullPath("Builds/ReleaseEvidence/projectiles.raw");
            Profiler.enableBinaryLog = true;
            Profiler.enabled = true;
            Shooter1.PoolEnabled = false;
            shooter.Fire();
            next = EditorApplication.timeSinceStartup + .2;
            return;
        }

        shooter.Fire();
        next = EditorApplication.timeSinceStartup + .2;
        if (++shots < 25) return;
        if (Shooter1.PoolEnabled) { Finish(); return; }
        Shooter1.PoolEnabled = true;
        shots = 0;
    }

    static void FrameBoss()
    {
        var camera = Camera.main;
        var player = GameObject.FindWithTag("Player");
        var boss = UnityEngine.Object.FindFirstObjectByType<BossController>();
        if (camera == null || player == null || boss == null) return;
        if (camera.TryGetComponent<CameraFollow>(out var follow)) follow.enabled = false;
        Vector3 center = (player.transform.position + boss.transform.position) * .5f;
        camera.transform.position = new Vector3(center.x, center.y + 1, camera.transform.position.z);
        float span = Mathf.Abs(player.transform.position.x - boss.transform.position.x);
        camera.orthographicSize = Mathf.Max(camera.orthographicSize, (span * .5f + 3f) / camera.aspect);
    }

    static void Finish()
    {
        Profiler.enabled = false;
        Profiler.enableBinaryLog = false;
        Shooter1.PoolEnabled = true;
        EditorApplication.update -= Tick;
        if (exitOnFinish && !File.Exists("Builds/ReleaseEvidence/01-menu.png"))
            Debug.LogWarning("No Game view screenshot was captured. Run in a graphical editor session.");
        EditorApplication.ExitPlaymode();
    }
}
