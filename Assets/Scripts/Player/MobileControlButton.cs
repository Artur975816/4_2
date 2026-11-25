using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Connects mobile UI pointer presses directly to jump and fire gameplay actions.</summary>
public sealed class MobileControlButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool jumpButton;
    PlayerMovement player;
    Shooter1 shooter;
    int? jumpPointer;

    void Awake()
    {
        player = FindFirstObjectByType<PlayerMovement>();
        shooter = FindFirstObjectByType<Shooter1>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (jumpButton)
        {
            if (jumpPointer.HasValue) return;
            jumpPointer = eventData.pointerId;
            if (player == null) player = FindFirstObjectByType<PlayerMovement>();
            if (player != null) player.QueueJump();
        }
        else
        {
            if (shooter == null) shooter = FindFirstObjectByType<Shooter1>();
            if (shooter != null) shooter.Fire();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (jumpPointer != eventData.pointerId) return;
        jumpPointer = null;
        CutJump();
    }

    void OnDisable() => jumpPointer = null;

    void CutJump()
    {
        if (jumpButton && player != null) player.CutJump();
    }
}
