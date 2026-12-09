using System;
using System.Collections;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Coursework build. These constants are Google's sample ad unit IDs.</summary>
public sealed class ReleaseAds : MonoBehaviour
{
    public const string PrivacyUrl = "https://github.com/Artur975816/4_2/blob/36/release/PRIVACY.md";
    const string BannerId = "ca-app-pub-3940256099942544/6300978111";
    const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId = "ca-app-pub-3940256099942544/5224354917";
    const float MinimumInterstitialInterval = 180f;
    public static ReleaseAds Instance { get; private set; }
    public bool RewardReady => !showing && rewarded != null && rewarded.CanShowAd();
    BannerView banner;
    RewardedAd rewarded;
    InterstitialAd interstitial;
    bool sdkReady;
    bool showing;
    readonly ConcurrentQueue<Action> pendingCallbacks = new();
    string sdkStatus = "Starting";
    string bannerStatus = "Waiting";
    string rewardStatus = "Waiting";
    string interstitialStatus = "Waiting";
    public string Diagnostics => $"SDK: {sdkStatus}\nBanner: {bannerStatus}\nRewarded: {rewardStatus}\nInterstitial: {interstitialStatus}";

    static string Describe(LoadAdError error) =>
        error == null ? "No response" : $"{error.GetDomain()} ({error.GetCode()}) — {error.GetMessage()}";
    float lastInterstitial = float.NegativeInfinity;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
#if UNITY_ANDROID || UNITY_EDITOR
        if (Instance == null) new GameObject("AdMob (test only)").AddComponent<ReleaseAds>();
#endif
    }

    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += SceneChanged;
        try
        {
            sdkStatus = "Applying ad settings";
            MobileAds.SetRequestConfiguration(new RequestConfiguration
            {
                AgeRestrictedTreatment = AgeRestrictedTreatment.Child,
                MaxAdContentRating = MaxAdContentRating.G
            });
            sdkStatus = "Waiting for Android callback";
            MobileAds.Initialize(status => pendingCallbacks.Enqueue(() =>
            {
                sdkStatus = status == null ? "SDK returned no status" : "Ready";
                StartAdRequests();
            }));
            StartCoroutine(CheckInitialization());
        }
        catch (Exception error)
        {
            sdkStatus = $"{sdkStatus}: {error.Message}";
            Debug.LogException(error);
        }
    }

    void Update()
    {
        while (pendingCallbacks.TryDequeue(out var callback)) callback();
    }

    IEnumerator CheckInitialization()
    {
        yield return new WaitForSecondsRealtime(35f);
        if (sdkReady) yield break;
        sdkStatus = "No SDK callback after 35 s. Checking ad requests.";
        StartAdRequests();
    }

    void StartAdRequests()
    {
        if (sdkReady) return;
        try
        {
            MobileAds.SetRequestConfiguration(new RequestConfiguration
            {
                AgeRestrictedTreatment = AgeRestrictedTreatment.Child,
                PublisherFirstPartyIdEnabled = false,
                MaxAdContentRating = MaxAdContentRating.G
            });
            sdkReady = true;
            LoadReward();
            LoadInterstitial();
            UpdateBanner();
        }
        catch (Exception error)
        {
            sdkStatus = $"Ad request error: {error.Message}";
            Debug.LogException(error);
        }
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= SceneChanged;
        banner?.Destroy();
        rewarded?.Destroy();
        interstitial?.Destroy();
        Instance = null;
    }

    static AdRequest NewRequest()
    {
        var request = new AdRequest();
        request.Extras.Add("npa", "1");
        return request;
    }

    void SceneChanged(Scene scene, LoadSceneMode mode)
    {
#if UNITY_EDITOR
        // The Android view survives a scene change, while the editor banner is a scene object.
        banner?.Destroy();
        banner = null;
#endif
        UpdateBanner();
    }

    void UpdateBanner()
    {
        var name = SceneManager.GetActiveScene().name;
        bool menu = name is "MainMenu" or "LevelSelect" or "Settings";
        if (!sdkReady || !menu)
        {
            banner?.Destroy();
            banner = null;
            return;
        }
        if (banner != null) return;
        var view = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        if (bannerStatus == "Waiting") bannerStatus = "Loading";
        banner = view;
        view.OnBannerAdLoaded += () => pendingCallbacks.Enqueue(() =>
        {
            if (banner != view) return;
            bannerStatus = "Loaded";
            view.Show();
            Debug.Log("AdMob test banner loaded.");
        });
        view.OnBannerAdLoadFailed += error => pendingCallbacks.Enqueue(() =>
        {
            if (banner != view) return;
            bannerStatus = Describe(error);
            Debug.LogWarning($"AdMob test banner failed: {error.GetMessage()}");
            banner = null;
            view.Destroy();
            StartCoroutine(Retry(UpdateBanner));
        });
        view.LoadAd(NewRequest());
    }

    void LoadReward()
    {
        if (rewardStatus == "Waiting") rewardStatus = "Loading";
        RewardedAd.Load(RewardedId, NewRequest(), (ad, error) => pendingCallbacks.Enqueue(() =>
        {
            if (error == null && ad != null)
            {
                rewarded = ad;
                rewardStatus = "Loaded";
                Debug.Log("AdMob test rewarded ad loaded.");
                return;
            }
            rewardStatus = Describe(error);
            Debug.LogWarning($"AdMob test rewarded ad failed: {rewardStatus}");
            StartCoroutine(Retry(LoadReward));
        }));
    }

    void LoadInterstitial()
    {
        if (interstitialStatus == "Waiting") interstitialStatus = "Loading";
        InterstitialAd.Load(InterstitialId, NewRequest(), (ad, error) => pendingCallbacks.Enqueue(() =>
        {
            if (error == null && ad != null)
            {
                interstitial = ad;
                interstitialStatus = "Loaded";
                Debug.Log("AdMob test interstitial loaded.");
                return;
            }
            interstitialStatus = Describe(error);
            Debug.LogWarning($"AdMob test interstitial failed: {interstitialStatus}");
            StartCoroutine(Retry(LoadInterstitial));
        }));
    }

    static IEnumerator Retry(Action load)
    {
        yield return new WaitForSecondsRealtime(20f);
        load();
    }

    public void WatchForLife(Action onEarned)
    {
        if (!RewardReady) return;
        showing = true;
        var ad = rewarded;
        rewarded = null;
        bool earned = false;
        bool closed = false;
        void Finish()
        {
            if (closed) return;
            closed = true;
            showing = false;
            ad.Destroy();
            LoadReward();
        }
        ad.OnAdFullScreenContentClosed += () => pendingCallbacks.Enqueue(Finish);
        ad.OnAdFullScreenContentFailed += _ => pendingCallbacks.Enqueue(Finish);
        ad.Show(_ => pendingCallbacks.Enqueue(() =>
        {
            if (earned) return;
            earned = true;
            onEarned();
        }));
    }

    public void BetweenLevels(Action continueToNext)
    {
        if (showing || interstitial == null || !interstitial.CanShowAd() ||
            Time.realtimeSinceStartup - lastInterstitial < MinimumInterstitialInterval)
        {
            continueToNext();
            return;
        }
        showing = true;
        lastInterstitial = Time.realtimeSinceStartup;
        var ad = interstitial;
        interstitial = null;
        bool closed = false;
        void Finish()
        {
            if (closed) return;
            closed = true;
            showing = false;
            ad.Destroy();
            LoadInterstitial();
            continueToNext();
        }
        ad.OnAdFullScreenContentClosed += () => pendingCallbacks.Enqueue(Finish);
        ad.OnAdFullScreenContentFailed += _ => pendingCallbacks.Enqueue(Finish);
        ad.Show();
    }
}
