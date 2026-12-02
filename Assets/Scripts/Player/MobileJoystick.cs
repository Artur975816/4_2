using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Reads the on-screen movement stick directly from pointer and touch events.</summary>
public sealed class MobileJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [Min(1f)] public float maxDragDistance = 68f;
    public RectTransform knob;
    public static MobileJoystick Current { get; private set; }
    public float Horizontal { get; private set; }

    RectTransform rectTransform;
    int? activePointer;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (knob == null)
        {
            var child = transform.Find("Stick knob");
            if (child != null) knob = child.GetComponent<RectTransform>();
        }
        ResetKnob();
    }

    void OnEnable() => Current = this;

    void OnDisable()
    {
        if (Current == this) Current = null;
        activePointer = null;
        Horizontal = 0f;
        ResetKnob();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointer.HasValue || eventData.button != PointerEventData.InputButton.Left) return;
        activePointer = eventData.pointerId;
        eventData.useDragThreshold = false;
        UpdateStick(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (activePointer == eventData.pointerId) UpdateStick(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (activePointer != eventData.pointerId) return;
        activePointer = null;
        Horizontal = 0f;
        ResetKnob();
    }

    void UpdateStick(PointerEventData eventData)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out var localPoint)) return;
        Vector2 offset = Vector2.ClampMagnitude(localPoint - rectTransform.rect.center, maxDragDistance);
        float axis = Mathf.Clamp((localPoint.x - rectTransform.rect.center.x) / maxDragDistance, -1f, 1f);
        const float deadZone = 0.12f;
        Horizontal = Mathf.Sign(axis) * Mathf.InverseLerp(deadZone, 1f, Mathf.Abs(axis));
        if (knob != null) knob.anchoredPosition = offset;
    }

    void ResetKnob()
    {
        if (knob != null) knob.anchoredPosition = Vector2.zero;
    }
}
