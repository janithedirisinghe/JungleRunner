using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Ad system with a SIMULATED mode so the whole game works before you install
/// the Google Mobile Ads SDK. In the editor / without the SDK, a rewarded ad
/// "succeeds" after 1 second so you can test the revive flow.
///
/// TO GO LIVE WITH ADMOB:
/// 1. Install the Google Mobile Ads Unity plugin (github.com/googleads/googleads-mobile-unity/releases)
/// 2. Set your AdMob App ID in Assets > Google Mobile Ads > Settings
/// 3. Add GOOGLE_MOBILE_ADS to Project Settings > Player > Scripting Define Symbols
/// 4. Replace the test ad unit IDs below with your real ones
/// </summary>
public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    [Header("AdMob Ad Unit IDs (these are Google's TEST ids)")]
    public string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
    public string bannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
    public string interstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";

    [Header("Interstitial pacing")]
    public int interstitialEveryNRuns = 3;
    private int runCounter;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

#if GOOGLE_MOBILE_ADS
        GoogleMobileAds.Api.MobileAds.Initialize(initStatus => { });
        LoadRewarded();
        LoadInterstitial();
#endif
    }

    // ── Rewarded ──────────────────────────────────────────────────
    public void ShowRewarded(Action onReward, Action onFail = null)
    {
#if GOOGLE_MOBILE_ADS
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show(reward => onReward?.Invoke());
            LoadRewarded();
        }
        else { onFail?.Invoke(); LoadRewarded(); }
#else
        StartCoroutine(SimulateRewarded(onReward));
#endif
    }

    IEnumerator SimulateRewarded(Action onReward)
    {
        Debug.Log("[Ads] Simulated rewarded ad (install AdMob SDK for real ads)");
        yield return new WaitForSecondsRealtime(1f);
        onReward?.Invoke();
    }

    // ── Banner ────────────────────────────────────────────────────
    public void ShowBanner()
    {
#if GOOGLE_MOBILE_ADS
        if (banner == null)
        {
            banner = new GoogleMobileAds.Api.BannerView(
                bannerAdUnitId,
                GoogleMobileAds.Api.AdSize.Banner,
                GoogleMobileAds.Api.AdPosition.Bottom);
            banner.LoadAd(new GoogleMobileAds.Api.AdRequest());
        }
        banner.Show();
#else
        Debug.Log("[Ads] Banner would show here");
#endif
    }

    public void HideBanner()
    {
#if GOOGLE_MOBILE_ADS
        banner?.Hide();
#endif
    }

    // ── Interstitial ──────────────────────────────────────────────
    public void MaybeShowInterstitial()
    {
        runCounter++;
        if (runCounter < interstitialEveryNRuns) return;
        runCounter = 0;
#if GOOGLE_MOBILE_ADS
        if (interstitial != null && interstitial.CanShowAd())
        {
            interstitial.Show();
            LoadInterstitial();
        }
#else
        Debug.Log("[Ads] Interstitial would show here");
#endif
    }

#if GOOGLE_MOBILE_ADS
    private GoogleMobileAds.Api.RewardedAd rewardedAd;
    private GoogleMobileAds.Api.InterstitialAd interstitial;
    private GoogleMobileAds.Api.BannerView banner;

    void LoadRewarded()
    {
        GoogleMobileAds.Api.RewardedAd.Load(rewardedAdUnitId,
            new GoogleMobileAds.Api.AdRequest(),
            (ad, error) => { if (error == null) rewardedAd = ad; });
    }

    void LoadInterstitial()
    {
        GoogleMobileAds.Api.InterstitialAd.Load(interstitialAdUnitId,
            new GoogleMobileAds.Api.AdRequest(),
            (ad, error) => { if (error == null) interstitial = ad; });
    }
#endif
}
