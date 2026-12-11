using UnityEngine;
using GoogleMobileAds.Api;

// Rewarded ads with Google test ad units only.
// The oil is given ONLY inside the reward callback, not when the ad is just shown.
// Never put real ad unit ids in this repo.
public class AdManager : MonoBehaviour
{
    public static AdManager Instance;

    // Google's public test ids (they are safe to commit)
#if UNITY_ANDROID
    const string rewardedId = "ca-app-pub-3940256099942544/5224354917";
#else
    const string rewardedId = "unused";
#endif

    public float oilReward = 100f;

    RewardedAd rewarded;
    bool loading;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        MobileAds.Initialize(status => { LoadRewarded(); });
    }

    void LoadRewarded()
    {
        if (loading || rewarded != null) return;
        loading = true;

        RewardedAd.Load(rewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            loading = false;
            if (error != null || ad == null)
            {
                Debug.Log("Rewarded ad failed to load: " + error);
                return;
            }
            rewarded = ad;

            // when the ad is closed we load the next one
            rewarded.OnAdFullScreenContentClosed += () =>
            {
                rewarded = null;
                LoadRewarded();
            };
            rewarded.OnAdFullScreenContentFailed += (AdError err) =>
            {
                rewarded = null;
                LoadRewarded();
            };
        });
    }

    public void ShowRewarded()
    {
        if (rewarded == null || !rewarded.CanShowAd())
        {
            Debug.Log("Rewarded ad is not ready yet");
            LoadRewarded();
            return;
        }

        rewarded.Show((Reward reward) =>
        {
            // this is the reward callback: only here we give the oil
            Lantern lantern = FindFirstObjectByType<Lantern>();
            if (lantern != null) lantern.AddOil(oilReward);
            Debug.Log("Reward given: oil +" + oilReward);
        });
    }
}
