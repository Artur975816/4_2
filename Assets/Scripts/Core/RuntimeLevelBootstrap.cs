using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Keeps only the services that genuinely need to outlive a scene change.
/// The player, level geometry, boss, HUD and mobile controls are all
/// scene-authored objects and are never manufactured by this class.
/// </summary>
[DefaultExecutionOrder(-1000)]
public sealed class RuntimeLevelBootstrap : MonoBehaviour
{
    static RuntimeLevelBootstrap instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Install()
    {
        if (instance != null) return;
        var host = new GameObject("Runtime Services");
        instance = host.AddComponent<RuntimeLevelBootstrap>();
        DontDestroyOnLoad(host);
        if (GameManager.Instance == null) new GameObject("Game Manager").AddComponent<GameManager>();
    }

    void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureInputSystemEventSystem();
        foreach (var root in scene.GetRootGameObjects())
        foreach (var button in root.GetComponentsInChildren<Button>(true))
            if (!button.TryGetComponent<UiClickSound>(out _))
                button.gameObject.AddComponent<UiClickSound>();

        if (scene.name != "Level1" && scene.name != "Level2" && scene.name != "Level3")
        {
            ReleaseLanguage.Apply(scene);
            ReleaseMenu.Attach(scene);
            return;
        }

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
            Debug.LogError($"{scene.name} has no scene-authored Player object.");

        RuntimeMobileHud.Ensure();
        var hud = GameObject.Find("GameHUD");
        JuicePass.Attach(Camera.main, hud != null ? hud.transform.Find("SafeArea") ?? hud.transform : null);
        ReleaseLanguage.Apply(scene);
        ReleaseMenu.Attach(scene);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (hud != null)
        {
            var anchor = hud.transform.Find("SafeArea") ?? hud.transform;
            var poolButton = ReleaseMenu.Make(anchor, "POOL ON", new Vector2(0, -45), new Vector2(180, 60),
                ReleaseMenu.TogglePool);
            var rect = (RectTransform)poolButton.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1);
            poolButton.onClick.AddListener(() => poolButton.GetComponentInChildren<Text>().text =
                Shooter1.PoolEnabled ? "POOL ON" : "POOL OFF");
        }
#endif
    }

    static void EnsureInputSystemEventSystem()
    {
        var eventSystem = EventSystem.current;
        if (eventSystem == null)
            eventSystem = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();

        var legacy = eventSystem.GetComponent<StandaloneInputModule>();
        if (legacy != null) Destroy(legacy);

        var input = eventSystem.GetComponent<InputSystemUIInputModule>();
        if (input == null) input = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        input.AssignDefaultActions();
    }
}
