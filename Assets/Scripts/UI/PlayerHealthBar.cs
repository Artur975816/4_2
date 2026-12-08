using UnityEngine;
using UnityEngine.UI;

public sealed class PlayerHealthBar : MonoBehaviour
{
    public RectTransform fill;
    public Text label;
    Assignment6.Health health;

    void Update()
    {
        if (health == null) health = Object.FindFirstObjectByType<Assignment6.Health>();
        if (health == null) return;
        var ratio = health.CurrentHP / (float)Mathf.Max(1, health.maxHP);
        if (fill != null) fill.localScale = new Vector3(Mathf.Clamp01(ratio), 1f, 1f);
        if (label != null) label.text = $"{ReleaseLanguage.Get("HP")} {health.CurrentHP} / {health.maxHP}";
    }
}
