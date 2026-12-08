using TMPro;
using UnityEngine;

public static class EnemyStatusLabel
{
    public static TMP_Text Prepare(Transform owner, SpriteRenderer sprite, TMP_Text label = null)
    {
        if (label == null)
        {
            label = new GameObject("Enemy status", typeof(RectTransform), typeof(TextMeshPro)).GetComponent<TMP_Text>();
            label.transform.SetParent(owner, false);
        }

        var rect = label.rectTransform;
        rect.localRotation = Quaternion.identity;
        Vector3 parentScale = rect.parent != null ? rect.parent.lossyScale : Vector3.one;
        rect.localScale = new Vector3(
            1f / Mathf.Max(.001f, Mathf.Abs(parentScale.x)),
            1f / Mathf.Max(.001f, Mathf.Abs(parentScale.y)),
            1f / Mathf.Max(.001f, Mathf.Abs(parentScale.z)));
        rect.sizeDelta = new Vector2(5.5f, .8f);
        float top = sprite != null && sprite.sprite != null ? sprite.bounds.max.y : owner.position.y + .5f;
        rect.position = new Vector3(owner.position.x, top + .35f, owner.position.z);
        label.margin = Vector4.zero;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = false;
        label.fontSize = 3.25f;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.color = new Color(1f, .87f, .56f);
        label.raycastTarget = false;
        if (label.TryGetComponent<Renderer>(out var renderer))
            renderer.sortingOrder = sprite != null ? sprite.sortingOrder + 5 : 5;
        return label;
    }
}
