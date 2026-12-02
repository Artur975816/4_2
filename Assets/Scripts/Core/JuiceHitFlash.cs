using System.Collections;
using UnityEngine;

/// <summary>Shows a shared Shader Graph material briefly while keeping the sprite's alpha.</summary>
public sealed class JuiceHitFlash : MonoBehaviour
{
    SpriteRenderer sprite;
    Material originalMaterial;
    Coroutine activeFlash;

    public void Show(SpriteRenderer target, Material flashMaterial)
    {
        if (activeFlash == null)
        {
            sprite = target;
            originalMaterial = target.sharedMaterial;
        }
        else StopCoroutine(activeFlash);
        sprite.sharedMaterial = flashMaterial;
        activeFlash = StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        yield return new WaitForSecondsRealtime(.11f);
        activeFlash = null;
        RestoreMaterial();
    }

    public void Restore()
    {
        if (activeFlash == null) return;
        StopCoroutine(activeFlash);
        activeFlash = null;
        RestoreMaterial();
    }

    void RestoreMaterial()
    {
        if (sprite != null) sprite.sharedMaterial = originalMaterial;
        sprite = null;
    }

    void OnDisable() => Restore();
}
