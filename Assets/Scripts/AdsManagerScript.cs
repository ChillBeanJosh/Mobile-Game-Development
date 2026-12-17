using Unity.Services.LevelPlay;
using UnityEngine;

public class AdsManagerScript : MonoBehaviour
{
    public static AdsManagerScript Instance { get; private set; }

    [Header("LevelPlay Keys:")]
    [SerializeField] private string appKey;
    [SerializeField] private string interstitialAdKey;
    [Space]

    [Header("Main Menu Ad Settings:")]
    [SerializeField, Range(0f, 1f)] private float mainMenuAdChance = 0.25f;
    [SerializeField] private bool showMainMenuAdOnStart = true;
    [Space]

    [Header("Game Over Ad Settings:")]
    [SerializeField, Range(0f, 1f)] private float nearClearThresholdRatio = 0.50f;
    [SerializeField, Range(0f, 1f)] private float nearClearAdChance = 1.0f;

    private LevelPlayInterstitialAd interstitialAd;
    private bool isInitialized;
    private bool pendingShowOnLoad;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;

        if (!isInitialized) LevelPlay.Init(appKey);
    }

    private void Start()
    {
        if (showMainMenuAdOnStart) TryShowMainMenuAd();     
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            LevelPlay.OnInitSuccess -= OnInitSuccess;
            LevelPlay.OnInitFailed -= OnInitFailed;
        }

        if (interstitialAd != null) interstitialAd.DestroyAd();
    }
    
    private void OnInitSuccess(LevelPlayConfiguration config)
    {
        //
        Debug.LogWarning($"LevelPlay init success");
        isInitialized = true;
        interstitialAd = new LevelPlayInterstitialAd(interstitialAdKey);
        
        //
        interstitialAd.OnAdLoaded += (info) =>
        {
            Debug.Log("Interstitial Loaded");
            if (pendingShowOnLoad)
            {
                pendingShowOnLoad = false;
                ShowInterstitial();
            }
        };

        //
        interstitialAd.OnAdLoadFailed += (error) =>
        {
            Debug.LogError($"Interstitial Load Failed: {error.ErrorMessage}");
            pendingShowOnLoad = false;
        };

        //
        interstitialAd.OnAdDisplayed += (info) =>
        {
            Debug.Log("Interstitial Displayed");

        };

        //
        interstitialAd.OnAdClosed += (info) => 
        {
            Debug.Log("Interstitial Closed. Prefetching next ad...");
            LoadInterstitial();
        };
        
        LoadInterstitial();        
    }

    private void OnInitFailed(LevelPlayInitError error)
    {
        Debug.LogWarning($"LevelPlay init error: {error.ErrorMessage}");
        isInitialized = false;
    }

    public void LoadInterstitial()
    {
        if (interstitialAd != null) interstitialAd.LoadAd();    
    }

    public bool IsAdReady()
    {
        return interstitialAd != null && interstitialAd.IsAdReady();
    }

    public void ShowInterstitial()
    {
        if (IsAdReady())
        {
            interstitialAd.ShowAd();
        }
        else
        {
            Debug.LogWarning("Interstitial ad is not ready yet. Triggering load.");
            LoadInterstitial();
        }
    }

    public bool TryShowMainMenuAd()
    {
        if (UnityEngine.Random.value > mainMenuAdChance)
        {
            Debug.Log("Main Menu Ad not shown due to chance.");
            return false;
        }

        if (IsAdReady())
        {
            ShowInterstitial();
            return true;
        }

        // Optional: queue once if still filling on entry
        pendingShowOnLoad = true;
        LoadInterstitial();
        return false;
    }

    public bool TryShowNearClearGameOverAd(float maxSpeed, float speedLevelClearThreshold)
    {
        if (speedLevelClearThreshold <= 0f) return false;

        float progressRatio = maxSpeed / speedLevelClearThreshold;
        if (progressRatio < nearClearThresholdRatio) return false;

        if (UnityEngine.Random.value > nearClearAdChance)
        {
            Debug.Log("Near Clear Game Over Ad not shown due to chance.");
            return false;
        }

        if (IsAdReady())
        {
            ShowInterstitial();
            return true;
        }

        //Ensure next run has a fresh ad queued if it wasn't ready in time
        LoadInterstitial();
        return false;
    }
}