using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>Scene-local feedback. Gameplay calls events; this component owns their presentation.</summary>
[DefaultExecutionOrder(500)]
public sealed class JuicePass : MonoBehaviour
{
    public static JuicePass Current { get; private set; }
    public bool IsHitStopped => Time.unscaledTime < hitStopEnds;

    const int PoolSize = 8;
    static bool effectsOn = true;
    readonly ParticleSystem[] bursts = new ParticleSystem[PoolSize];
    int nextBurst;
    float hitStopEnds;
    float shakeEnds;
    float shakeStrength;
    bool wasStopped;
    Camera gameplayCamera;
    Volume volume;
    VolumeProfile profile;
    Material particleMaterial;
    Material flashMaterial;
    Text fpsLabel;
    Text switchLabel;
    float fpsElapsed;
    int frames;

    public static void Attach(Camera camera, Transform hud)
    {
        var feedback = new GameObject("Juice Pass").AddComponent<JuicePass>();
        feedback.Configure(camera, hud);
    }

    void Awake() => Current = this;

    void Configure(Camera camera, Transform hud)
    {
        gameplayCamera = camera;
        if (gameplayCamera != null)
        {
            gameplayCamera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 1.2f;
            bloom.intensity.value = .38f;
            bloom.scatter.value = .4f;
            bloom.maxIterations.value = 3;
            var color = profile.Add<ColorAdjustments>(true);
            color.contrast.value = 4f;
            color.saturation.value = 3f;
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.value = .13f;
            vignette.smoothness.value = .42f;
            volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 5f;
            volume.sharedProfile = profile;
            volume.weight = effectsOn ? 1f : 0f;
        }

        var spriteShader = Shader.Find("Sprites/Default");
        if (spriteShader != null) particleMaterial = new Material(spriteShader);
        var graph = Resources.Load<Shader>("JuiceHitFlash");
        if (graph != null && graph.isSupported) flashMaterial = new Material(graph);
        else Debug.LogWarning("JuiceHitFlash Shader Graph could not be loaded.");
        if (hud != null) BuildHud(hud);
    }

    public void Land(Vector3 feet) =>
        Burst(feet, new Color(.72f, .55f, .35f), 7, .26f, 1.35f, .085f, Vector2.up * .38f);

    public void Pickup(Vector3 position) =>
        Burst(position, new Color(1.65f, 1.15f, .26f), 9, .34f, 1.65f, .073f, Vector2.up * .5f);

    public void Death(Vector3 position) =>
        Burst(position, new Color(1.25f, .28f, .24f), 15, .43f, 2.2f, .11f, Vector2.up * .5f);

    public void Win(Vector3 position) =>
        Burst(position + Vector3.up * .45f, new Color(1.7f, 1.2f, .46f), 20, .55f, 2.2f, .095f, Vector2.up);

    public void Hit(Vector3 position, SpriteRenderer sprite, bool strong)
    {
        if (!effectsOn) return;
        Burst(position, new Color(1.6f, .65f, .34f), strong ? 12 : 7, .25f, 2f, .09f, Vector2.up * .3f);
        if (sprite != null && flashMaterial != null)
        {
            var flash = sprite.GetComponent<JuiceHitFlash>();
            if (flash == null) flash = sprite.gameObject.AddComponent<JuiceHitFlash>();
            flash.Show(sprite, flashMaterial);
        }
        if (!strong || GameManager.Instance == null || Time.timeScale <= 0f) return;
        hitStopEnds = Time.unscaledTime + .05f;
        shakeEnds = Time.unscaledTime + .17f;
        shakeStrength = .08f;
        wasStopped = true;
        GameManager.Instance.ApplyGameplayTime();
    }

    void Burst(Vector3 position, Color color, int count, float lifetime, float speed, float size, Vector2 bias)
    {
        if (!effectsOn || particleMaterial == null) return;
        int index = nextBurst;
        nextBurst = (nextBurst + 1) % PoolSize;
        var burst = bursts[index];
        if (burst == null) burst = bursts[index] = CreateBurst();
        burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        burst.transform.position = position;
        burst.Play();
        for (int i = 0; i < count; i++)
        {
            var randomDirection = Random.insideUnitCircle * speed;
            burst.Emit(new ParticleSystem.EmitParams
            {
                position = position,
                velocity = randomDirection + bias,
                startColor = color,
                startSize = size * Random.Range(.7f, 1.3f),
                startLifetime = lifetime * Random.Range(.8f, 1.1f)
            }, 1);
        }
    }

    ParticleSystem CreateBurst()
    {
        var host = new GameObject("Particle Burst", typeof(ParticleSystem));
        host.transform.SetParent(transform, false);
        var burst = host.GetComponent<ParticleSystem>();
        burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = burst.main;
        main.playOnAwake = false;
        main.loop = false;
        main.maxParticles = 20;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.useUnscaledTime = true;
        main.gravityModifier = .18f;
        var emission = burst.emission;
        emission.enabled = false;
        var shape = burst.shape;
        shape.enabled = false;
        var fade = burst.colorOverLifetime;
        fade.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.8f, .45f), new GradientAlphaKey(0, 1) });
        fade.color = gradient;
        var renderer = host.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = particleMaterial;
        renderer.sortingOrder = 4;
        return burst;
    }

    void BuildHud(Transform hud)
    {
        var container = new GameObject("Juice proof controls", typeof(RectTransform));
        var rect = (RectTransform)container.transform;
        rect.SetParent(hud, false);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 0);
        rect.pivot = new Vector2(.5f, 0);
        rect.anchoredPosition = new Vector2(0, 22);
        rect.sizeDelta = new Vector2(300, 78);
        fpsLabel = MakeLabel("FPS", rect, new Vector2(-75, 0), "FPS --");

        var buttonRoot = new GameObject("Effects switch", typeof(RectTransform), typeof(Image), typeof(Button));
        var buttonRect = (RectTransform)buttonRoot.transform;
        buttonRect.SetParent(rect, false);
        buttonRect.sizeDelta = new Vector2(145, 68);
        buttonRect.anchoredPosition = new Vector2(75, 0);
        buttonRoot.GetComponent<Image>().color = new Color(.07f, .12f, .17f, .89f);
        switchLabel = MakeLabel("Effects state", buttonRect, Vector2.zero, effectsOn ? "FX ON" : "FX OFF");
        buttonRoot.GetComponent<Button>().onClick.AddListener(ToggleEffects);
        buttonRoot.AddComponent<UiClickSound>();
    }

    static Text MakeLabel(string name, RectTransform parent, Vector2 position, string value)
    {
        var label = new GameObject(name, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        label.transform.SetParent(parent, false);
        label.rectTransform.sizeDelta = new Vector2(145, 68);
        label.rectTransform.anchoredPosition = position;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 30;
        label.fontStyle = FontStyle.Bold;
        label.color = Color.white;
        label.alignment = TextAnchor.MiddleCenter;
        label.raycastTarget = false;
        label.text = value;
        return label;
    }

    void ToggleEffects()
    {
        effectsOn = !effectsOn;
        if (switchLabel != null) ReleaseLanguage.Bind(switchLabel, effectsOn ? "FX ON" : "FX OFF");
        if (volume != null) volume.weight = effectsOn ? 1f : 0f;
        if (effectsOn) return;
        CancelImpact();
        foreach (var burst in bursts)
            if (burst != null) burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        foreach (var flash in FindObjectsByType<JuiceHitFlash>(FindObjectsSortMode.None))
            flash.Restore();
    }

    public void CancelImpact()
    {
        hitStopEnds = shakeEnds = 0f;
        wasStopped = false;
        if (gameplayCamera != null) gameplayCamera.ResetWorldToCameraMatrix();
        GameManager.Instance?.ApplyGameplayTime();
    }

    void Update()
    {
        if (wasStopped && !IsHitStopped)
        {
            wasStopped = false;
            GameManager.Instance?.ApplyGameplayTime();
        }
        if (Keyboard.current?.f8Key.wasPressedThisFrame == true) ToggleEffects();
        if (fpsLabel == null) return;
        fpsElapsed += Time.unscaledDeltaTime;
        frames++;
        if (fpsElapsed < .5f) return;
        fpsLabel.text = $"FPS {Mathf.RoundToInt(frames / fpsElapsed)}";
        fpsElapsed = 0f;
        frames = 0;
    }

    void LateUpdate()
    {
        if (gameplayCamera == null) return;
        gameplayCamera.ResetWorldToCameraMatrix();
        float amount = Mathf.Clamp01((shakeEnds - Time.unscaledTime) / .17f) * shakeStrength;
        if (amount <= 0f) return;
        Vector2 offset = Random.insideUnitCircle * amount;
        gameplayCamera.worldToCameraMatrix = Matrix4x4.Translate(new Vector3(offset.x, offset.y)) *
                                              gameplayCamera.worldToCameraMatrix;
    }

    void OnDestroy()
    {
        if (Current == this)
        {
            CancelImpact();
            Current = null;
        }
        if (profile != null)
        {
            foreach (var component in profile.components) Destroy(component);
            Destroy(profile);
        }
        if (particleMaterial != null) Destroy(particleMaterial);
        if (flashMaterial != null) Destroy(flashMaterial);
    }
}
