using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public sealed class ReleaseMenu : MonoBehaviour
{
    Button reward;
    Text adStatus;
    bool usedReward;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    Text poolLabel;
#endif

    public static ReleaseMenu Attach(Scene scene)
    {
        var canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) return null;
        var menu = canvas.gameObject.AddComponent<ReleaseMenu>();
        if (scene.name == "Settings")
        {
            var row = canvas.transform.Find("SafeArea") ?? canvas.transform;
            string[] names = { "ENGLISH", "РУССКИЙ", "ҚАЗАҚША" };
            for (int i = 0; i < names.Length; i++)
            {
                int choice = i;
                Make(row, names[i], new Vector2((i - 1) * 275f, -265), new Vector2(255, 80),
                    () => ReleaseLanguage.Select(choice));
            }
            Make(row, "Privacy policy", new Vector2(-175, -360), new Vector2(330, 72),
                () => Application.OpenURL(ReleaseAds.PrivacyUrl));
            Make(row, "Ad status", new Vector2(175, -360), new Vector2(330, 72),
                () => menu.adStatus.gameObject.SetActive(!menu.adStatus.gameObject.activeSelf));
            menu.adStatus = new GameObject("Ad status details", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            menu.adStatus.rectTransform.SetParent(row, false);
            menu.adStatus.rectTransform.anchoredPosition = new Vector2(650, 30);
            menu.adStatus.rectTransform.sizeDelta = new Vector2(520, 520);
            menu.adStatus.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            menu.adStatus.fontSize = 23;
            menu.adStatus.color = Color.white;
            menu.adStatus.alignment = TextAnchor.MiddleLeft;
            menu.adStatus.raycastTarget = false;
            menu.adStatus.gameObject.SetActive(false);
        }
        else if (UIManager.Instance != null && UIManager.Instance.gameOverPanel != null)
        {
            var panel = UIManager.Instance.gameOverPanel.transform;
            var row = panel.Find("SafeArea") ?? panel;
            menu.reward = Make(row, "+1 LIFE (TEST AD)", new Vector2(0, -275), new Vector2(590, 100),
                () => ReleaseAds.Instance?.WatchForLife(() =>
                {
                    if (menu != null && !menu.usedReward && GameManager.Instance != null &&
                        GameManager.Instance.ReviveFromReward())
                        menu.usedReward = true;
                }));
        }
        return menu;
    }

    void Update()
    {
        if (adStatus != null && adStatus.isActiveAndEnabled && ReleaseAds.Instance != null)
            adStatus.text = ReleaseAds.Instance.Diagnostics;
        if (reward != null)
        {
            bool visible = !usedReward && ReleaseAds.Instance != null && ReleaseAds.Instance.RewardReady;
            if (reward.gameObject.activeSelf != visible) reward.gameObject.SetActive(visible);
        }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (poolLabel != null && Keyboard.current?.f7Key.wasPressedThisFrame == true) TogglePool();
#endif
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public void AddPoolSwitch(Transform anchor)
    {
        var button = Make(anchor, PoolKey, new Vector2(0, -45), new Vector2(235, 60), TogglePool);
        button.gameObject.name = "Projectile pool";
        var rect = (RectTransform)button.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1f);
        poolLabel = button.GetComponentInChildren<Text>();
    }

    static string PoolKey => Shooter1.PoolEnabled ? "POOL ON" : "POOL OFF";

    void TogglePool()
    {
        Shooter1.PoolEnabled = !Shooter1.PoolEnabled;
        ReleaseLanguage.Bind(poolLabel, PoolKey);
        Debug.Log(Shooter1.PoolEnabled ? "Projectile pool: ON" : "Projectile pool: OFF (baseline)");
    }
#endif

    public static Button Make(Transform parent, string name, Vector2 position, Vector2 size, System.Action action)
    {
        var item = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        var rect = (RectTransform)item.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        item.GetComponent<Image>().color = new Color(.06f, .18f, .20f, .96f);
        var label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        label.transform.SetParent(rect, false);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = new Vector2(12, 4);
        label.rectTransform.offsetMax = new Vector2(-12, -4);
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 18;
        label.resizeTextMaxSize = 37;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        label.text = name;
        ReleaseLanguage.Bind(label, name);
        var button = item.GetComponent<Button>();
        button.onClick.AddListener(() => action());
        item.AddComponent<UiClickSound>();
        return button;
    }
}
