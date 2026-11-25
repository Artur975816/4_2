using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

/// <summary>Persistent audio service: two music voices for a real crossfade and one SFX voice.</summary>
public sealed class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    public AudioMixer mixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerGroup sfxGroup;
    public AudioMixerSnapshot normalSnapshot;
    public AudioMixerSnapshot pausedSnapshot;

    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip levelMusic;
    [Min(.05f)] public float crossfadeSeconds = .75f;

    readonly AudioSource[] music = new AudioSource[2];
    readonly float[] musicWeights = new float[2];
    AudioSource sfxSource;
    int selectedMusic = -1;
    Coroutine fadeRoutine;
    float pauseMultiplier = 1f;
    bool started;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Install()
    {
        if (Instance == null) new GameObject("Audio Manager").AddComponent<AudioManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        mixer ??= Resources.Load<AudioMixer>("Audio/MoonGarden");
        if (mixer != null)
        {
            mixer.updateMode = AudioMixerUpdateMode.UnscaledTime;
            musicGroup ??= FindGroup("Master/Music/Music Volume");
            sfxGroup ??= FindGroup("Master/SFX");
            normalSnapshot ??= mixer.FindSnapshot("Normal");
            pausedSnapshot ??= mixer.FindSnapshot("Paused");
        }
        if (musicGroup == null || sfxGroup == null || normalSnapshot == null || pausedSnapshot == null)
            Debug.LogWarning("MoonGarden AudioMixer routing or snapshots are incomplete.");

        menuMusic ??= Resources.Load<AudioClip>("Audio/BGM_Menu");
        levelMusic ??= Resources.Load<AudioClip>("Audio/BGM_Platformer");
        if (menuMusic == null) menuMusic = levelMusic; // project remains playable until custom menu music is imported.

        for (var i = 0; i < music.Length; i++)
        {
            music[i] = gameObject.AddComponent<AudioSource>();
            music[i].playOnAwake = false;
            music[i].loop = true;
            music[i].spatialBlend = 0f;
            music[i].outputAudioMixerGroup = musicGroup;
            music[i].clip = i == 0 ? menuMusic : levelMusic;
            music[i].volume = 0f;
        }

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.outputAudioMixerGroup = sfxGroup;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    AudioMixerGroup FindGroup(string path)
    {
        var groups = mixer.FindMatchingGroups(path);
        return groups.Length == 0 ? null : groups[0];
    }

    void Start()
    {
        ApplySavedVolumes();
        started = true;
        PlayMusicForScene(SceneManager.GetActiveScene().name, true);
    }

    void OnDestroy()
    {
        if (Instance == this) { SceneManager.sceneLoaded -= OnSceneLoaded; Instance = null; }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (started) PlayMusicForScene(scene.name, false);
    }

    void PlayMusicForScene(string sceneName, bool immediate)
    {
        int next = sceneName == "MainMenu" || sceneName == "Settings" || sceneName == "LevelSelect" ? 0 : 1;
        if (music[next].clip == null || selectedMusic == next) return;
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        selectedMusic = next;
        if (!music[next].isPlaying) music[next].Play();

        if (immediate)
        {
            FinishCrossfade(next);
            return;
        }
        fadeRoutine = StartCoroutine(Crossfade(next));
    }

    IEnumerator Crossfade(int next)
    {
        int other = 1 - next;
        float incoming = musicWeights[next];
        float outgoing = musicWeights[other];
        float duration = Mathf.Max(.05f, crossfadeSeconds);
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float t = elapsed / duration;
            musicWeights[next] = Mathf.Lerp(incoming, 1f, t);
            musicWeights[other] = Mathf.Lerp(outgoing, 0f, t);
            RefreshMusicGains();
            yield return null;
        }
        FinishCrossfade(next);
    }

    void FinishCrossfade(int next)
    {
        music[1 - next].Stop();
        musicWeights[1 - next] = 0f;
        musicWeights[next] = 1f;
        fadeRoutine = null;
        RefreshMusicGains();
    }

    public void ApplySavedVolumes()
    {
        SetMixerVolume("MusicVolume", SaveSystem.MusicVolume);
        SetMixerVolume("SfxVolume", SaveSystem.SfxVolume);
        if (sfxGroup == null)
        {
            if (sfxSource != null) sfxSource.volume = SaveSystem.SfxVolume;
        }
        RefreshMusicGains();
    }

    public void SetMusicVolume(float linear)
    {
        SaveSystem.SetMusicVolume(linear);
        SetMixerVolume("MusicVolume", linear);
        RefreshMusicGains();
    }

    public void SetSfxVolume(float linear)
    {
        SaveSystem.SetSfxVolume(linear);
        SetMixerVolume("SfxVolume", linear);
        if (sfxGroup == null && sfxSource != null) sfxSource.volume = Mathf.Clamp01(linear);
    }

    void SetMixerVolume(string parameter, float linear)
    {
        if (mixer != null) mixer.SetFloat(parameter, Mathf.Log10(Mathf.Max(.0001f, linear)) * 20f);
    }

    public void SetPaused(bool paused)
    {
        if (pausedSnapshot != null && normalSnapshot != null)
            (paused ? pausedSnapshot : normalSnapshot).TransitionTo(.18f);
        else
        {
            pauseMultiplier = paused ? .35f : 1f;
            RefreshMusicGains();
        }
    }

    void RefreshMusicGains()
    {
        float volume = musicGroup != null ? 1f : SaveSystem.MusicVolume;
        for (var i = 0; i < music.Length; i++)
            music[i].volume = musicWeights[i] * volume * pauseMultiplier;
    }

    public void PlaySfx(AudioClip clip, float pitchMin = .96f, float pitchMax = 1.04f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.pitch = Random.Range(pitchMin, pitchMax);
        sfxSource.PlayOneShot(clip);
    }
}
