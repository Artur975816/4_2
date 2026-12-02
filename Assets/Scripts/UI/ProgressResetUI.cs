using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ProgressResetUI : MonoBehaviour
{
    private GameObject confirmPanel;

    private void Start()
    {
        if (!gameObject.scene.name.StartsWith("Level")) CreateResetInterface();
    }

    private void CreateResetInterface()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        GameObject resetButton = MakeButton(canvas.transform, "RESET PROGRESS", new Vector2(0f, -220f));
        resetButton.name = "Reset Progress Button";
        resetButton.GetComponent<Button>().onClick.AddListener(ShowConfirm);

        confirmPanel = new GameObject("Reset Confirmation", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        confirmPanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = confirmPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(.5f, .5f);
        panelRect.anchorMax = new Vector2(.5f, .5f);
        panelRect.sizeDelta = new Vector2(600f, 300f);
        confirmPanel.GetComponent<Image>().color = new Color(.06f, .09f, .1f, .97f);

        Text label = MakeText(confirmPanel.transform, "RESET ALL PROGRESS?", new Vector2(0f, 75f), new Vector2(540f, 70f), 34);
        MakeButton(confirmPanel.transform, "CONFIRM", new Vector2(-135f, -65f)).GetComponent<Button>().onClick.AddListener(ConfirmReset);
        MakeButton(confirmPanel.transform, "CANCEL", new Vector2(135f, -65f)).GetComponent<Button>().onClick.AddListener(HideConfirm);
        confirmPanel.SetActive(false);
    }

    private void ShowConfirm() { if (confirmPanel != null) confirmPanel.SetActive(true); }
    private void HideConfirm() { if (confirmPanel != null) confirmPanel.SetActive(false); }

    private void ConfirmReset()
    {
        SaveSystem.ResetProgress();
        foreach (LevelSelector selector in FindObjectsByType<LevelSelector>(FindObjectsSortMode.None))
            selector.RefreshLockState();
        HideConfirm();
    }

    private GameObject MakeButton(Transform parent, string caption, Vector2 position)
    {
        GameObject go = new GameObject(caption, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.AddComponent<UiClickSound>();
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(270f, 78f);
        go.GetComponent<Image>().color = new Color(.78f, .31f, .13f);
        MakeText(go.transform, caption, Vector2.zero, rect.sizeDelta, 24);
        return go;
    }

    private Text MakeText(Transform parent, string value, Vector2 position, Vector2 size, int fontSize)
    {
        GameObject go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Text text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        return text;
    }
}
