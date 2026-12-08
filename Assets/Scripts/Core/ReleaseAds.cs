using System;
using System.Collections;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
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
    public bool HasPrivacyOptions => ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
    BannerView banner;
    RewardedAd rewarded;
    InterstitialAd interstitial;
    bool initialized;
    bool sdkReady;
    bool showing;
    float lastInterstitial = float.NegativeInfinity;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (Instance == null) new GameObject("AdMob (test only)").AddComponent<ReleaseAds>();
#endif
    }

    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += SceneChanged;
        MobileAds.SetRequestConfiguration(new RequestConfiguration
        {
            AgeRestrictedTreatment = AgeRestrictedTreatment.Child,
            PublisherFirstPartyIdEnabled = false,
            MaxAdContentRating = MaxAdContentRating.G
        });
        ConsentInformation.Update(new ConsentRequestParameters { TagForUnderAgeOfConsent = true },
            _ => MobileAdsEventExecutor.ExecuteInUpdate(() =>
                ConsentForm.LoadAndShowConsentFormIfRequired(error => MobileAdsEventExecutor.ExecuteInUpdate(StartSdk))));
    }

    void StartSdk()
    {
        if (initialized || !ConsentInformation.CanRequestAds()) return;
        initialized = true;
        MobileAds.Initialize(_ => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            sdkReady = true;
            LoadReward();
            LoadInterstitial();
            UpdateBanner();
        }));
    }

    public void PrivacyOptions()
    {
        if (HasPrivacyOptions)
            ConsentForm.ShowPrivacyOptionsForm(_ => MobileAdsEventExecutor.ExecuteInUpdate(UpdateBanner));
    }

    static AdRequest NewRequest()
    {
        var request = new AdRequest();
        request.Extras.Add("npa", "1");
        return request;
    }

    void SceneChanged(Scene scene, LoadSceneMode mode) => UpdateBanner();

    void UpdateBanner()
    {
        var name = SceneManager.GetActiveScene().name;
        bool menu = name is "MainMenu" or "LevelSelect" or "Settings";
        if (!sdkReady || !menu || !ConsentInformation.CanRequestAds())
        {
            banner?.Destroy();
            banner = null;
            return;
        }
        if (banner != null) return;
        banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        banner.LoadAd(NewRequest());
    }

    void LoadReward()
    {
        if (!ConsentInformation.CanRequestAds()) return;
        RewardedAd.Load(RewardedId, NewRequest(), (ad, error) => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            if (error == null) rewarded = ad;
            else StartCoroutine(Retry(LoadReward));
        }));
    }

    void LoadInterstitial()
    {
        if (!ConsentInformation.CanRequestAds()) return;
        InterstitialAd.Load(InterstitialId, NewRequest(), (ad, error) => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            if (error == null) interstitial = ad;
            else StartCoroutine(Retry(LoadInterstitial));
        }));
    }

    static IEnumerator Retry(Action load)
    {
        yield return new WaitForSecondsRealtime(20f);
        load();
    }

    public void WatchForLife(Action onEarned)
    {
        if (!RewardReady || !ConsentInformation.CanRequestAds()) return;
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
        ad.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(Finish);
        ad.OnAdFullScreenContentFailed += _ => MobileAdsEventExecutor.ExecuteInUpdate(Finish);
        ad.Show(_ => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            if (earned) return;
            earned = true;
            onEarned();
        }));
    }

    public void BetweenLevels(Action continueToNext)
    {
        if (showing || interstitial == null || !interstitial.CanShowAd() ||
            !ConsentInformation.CanRequestAds() ||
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
        ad.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(Finish);
        ad.OnAdFullScreenContentFailed += _ => MobileAdsEventExecutor.ExecuteInUpdate(Finish);
        ad.Show();
    }
}
