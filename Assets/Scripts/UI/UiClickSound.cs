using UnityEngine;
using UnityEngine.UI;

/// <summary>Plays feedback when a menu button is activated by pointer or submit.</summary>
[RequireComponent(typeof(Button))]
public sealed class UiClickSound : MonoBehaviour
{
    [SerializeField] AudioClip click;
    Button button;

    void Awake()
    {
        if (click == null) click = Resources.Load<AudioClip>("Audio/SFX_UIClick");
        button = GetComponent<Button>();
        button.onClick.AddListener(Play);
    }

    void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(Play);
    }

    void Play()
    {
        if (GetComponent<MobileControlButton>() != null) return;
        AudioManager.Instance?.PlaySfx(click, .98f, 1.03f);
    }
}
