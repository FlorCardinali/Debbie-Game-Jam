using UnityEngine;
using GoogleMobileAds.Api;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class AdManager : MonoBehaviour
{
    public static AdManager Instance;

    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private string adUnitId = "ca-app-pub-3940256099942544/1033173712";
    private string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        //aca arranca el admob
        MobileAds.Initialize(initStatus =>
        {
            LoadInterstitial();
            LoadRewarded();
        });
    }

    //interstitial es el add que cubre toda la pantalla
    public void LoadInterstitial()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        var adRequest = new AdRequest();

        InterstitialAd.Load(adUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Error al cargar interstitial: " + error);
                return;
            }

            interstitialAd = ad;

            // Cuando se cierra el anuncio busco otro
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Anuncio cerrado");
                LoadInterstitial(); 
            };

            interstitialAd.OnAdFullScreenContentFailed += (AdError err) =>
            {
                Debug.LogError("Error al mostrar: " + err);
                LoadInterstitial();
            };
        });
    }

    public void ShowInterstitial()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
        }
        else
        {
            Debug.Log("Interstitial no está listo todavía");
            LoadInterstitial(); // intentamos cargar uno nuevo
        }
    }

    public void ShowInterstitialAndThen(System.Action onClosed)
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                onClosed?.Invoke();
                LoadInterstitial(); 
            };

            interstitialAd.Show();
        }
        else
        {
            Debug.Log("Anuncio no listo, reiniciando igual...");
            onClosed?.Invoke();
            LoadInterstitial();
        }
    }

    public void LoadRewarded()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        RewardedAd.Load(rewardedAdUnitId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Error cargando rewarded: " + error);
                return;
            }

            rewardedAd = ad;
        });
    }

    public void ShowRewardedForCoins()
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SumarMonedas(3);
                }
                LoadRewarded();
            });
        }
        else
        {
            Debug.Log("Rewarded no está listo todavía");
            LoadRewarded();
        }
    }


}