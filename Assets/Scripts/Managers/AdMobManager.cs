using UnityEngine;

namespace RefereeSimulator.Managers
{
    /// <summary>
    /// Google AdMob entegrasyonu için placeholder sınıf
    /// API key ve reklam ID'leri sonradan eklenecek
    /// </summary>
    public class AdMobManager : MonoBehaviour
    {
        public static AdMobManager Instance { get; private set; }

        [Header("Ad Settings (Placeholder)")]
        [SerializeField] private bool enableAds = true;
        [SerializeField] private bool testMode = true;

        [Header("Ad IDs - BOŞLUKLAR DOLDURULACAK")]
        [Tooltip("Android Interstitial Ad Unit ID")]
        [SerializeField] private string androidInterstitialAdID = "YOUR_ANDROID_INTERSTITIAL_AD_ID";
        
        [Tooltip("iOS Interstitial Ad Unit ID")]
        [SerializeField] private string iosInterstitialAdID = "YOUR_IOS_INTERSTITIAL_AD_ID";

        [Tooltip("Android Banner Ad Unit ID")]
        [SerializeField] private string androidBannerAdID = "YOUR_ANDROID_BANNER_AD_ID";
        
        [Tooltip("iOS Banner Ad Unit ID")]
        [SerializeField] private string iosBannerAdID = "YOUR_IOS_BANNER_AD_ID";

        [Header("Ad Frequency")]
        [SerializeField] private int matchesBeforeAd = 2; // Kaç maçta bir reklam göster
        private int matchCount = 0;

        private void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("AdMobManager initialized (PLACEHOLDER MODE)");
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            InitializeAdMob();
        }

        /// <summary>
        /// AdMob'u başlatır (PLACEHOLDER)
        /// Gerçek entegrasyon sonradan yapılacak
        /// </summary>
        private void InitializeAdMob()
        {
            if (!enableAds)
            {
                Debug.Log("Ads are disabled");
                return;
            }

            Debug.Log("=== AdMob Initialization (PLACEHOLDER) ===");
            Debug.Log($"Test Mode: {testMode}");
            Debug.Log($"Android Interstitial ID: {androidInterstitialAdID}");
            Debug.Log($"iOS Interstitial ID: {iosInterstitialAdID}");
            Debug.Log($"Android Banner ID: {androidBannerAdID}");
            Debug.Log($"iOS Banner ID: {iosBannerAdID}");
            Debug.Log("AdMob SDK needs to be imported and initialized here");
            Debug.Log("==========================================");

            // TODO: Gerçek AdMob SDK entegrasyonu
            // MobileAds.Initialize(initStatus => {
            //     Debug.Log("AdMob initialized");
            // });
        }

        /// <summary>
        /// Interstitial (Tam ekran) reklam gösterir
        /// Maç sonunda çağrılır
        /// </summary>
        public void ShowInterstitialAd()
        {
            if (!enableAds)
            {
                Debug.Log("Ads disabled - skipping");
                return;
            }

            matchCount++;

            // Belirli sayıda maçtan sonra reklam göster
            if (matchCount >= matchesBeforeAd)
            {
                Debug.Log("=== SHOWING INTERSTITIAL AD (PLACEHOLDER) ===");
                Debug.Log("In production, full-screen ad would show here");
                Debug.Log("=============================================");

                // TODO: Gerçek reklam gösterimi
                // if (interstitialAd != null && interstitialAd.IsLoaded())
                // {
                //     interstitialAd.Show();
                // }

                matchCount = 0; // Sayacı sıfırla
            }
            else
            {
                Debug.Log($"Match count: {matchCount}/{matchesBeforeAd} - No ad shown yet");
            }
        }

        /// <summary>
        /// Banner reklam gösterir (isteğe bağlı)
        /// </summary>
        public void ShowBannerAd()
        {
            if (!enableAds)
            {
                Debug.Log("Ads disabled - skipping banner");
                return;
            }

            Debug.Log("=== SHOWING BANNER AD (PLACEHOLDER) ===");
            Debug.Log("In production, banner ad would appear");
            Debug.Log("======================================");

            // TODO: Gerçek banner reklamı
            // BannerView bannerView = new BannerView(adUnitId, AdSize.Banner, AdPosition.Bottom);
            // bannerView.LoadAd(new AdRequest.Builder().Build());
        }

        /// <summary>
        /// Banner reklamı gizler
        /// </summary>
        public void HideBannerAd()
        {
            Debug.Log("=== HIDING BANNER AD (PLACEHOLDER) ===");
            
            // TODO: Banner'ı gizle
            // bannerView.Hide();
        }

        /// <summary>
        /// Ödüllü reklam gösterir (gelecekte eklenebilir)
        /// Oyuncuya bonus veya ipucu için kullanılabilir
        /// </summary>
        public void ShowRewardedAd()
        {
            Debug.Log("=== SHOWING REWARDED AD (PLACEHOLDER) ===");
            Debug.Log("Player could earn bonus points or hints");
            Debug.Log("========================================");

            // TODO: Ödüllü reklam
            // if (rewardedAd.IsLoaded())
            // {
            //     rewardedAd.Show();
            // }
        }

        /// <summary>
        /// Reklamların yüklenip yüklenmediğini kontrol eder
        /// </summary>
        public bool IsInterstitialReady()
        {
            // TODO: Gerçek kontrol
            // return interstitialAd != null && interstitialAd.IsLoaded();
            
            Debug.Log("Checking if interstitial is ready (always true in placeholder mode)");
            return true; // Placeholder - her zaman hazır
        }

        /// <summary>
        /// Test cihazı ekler (development için)
        /// </summary>
        private void AddTestDevice()
        {
            // TODO: Test cihazı ekleme
            // RequestConfiguration requestConfiguration = new RequestConfiguration
            // {
            //     TestDeviceIds = new List<string> { "YOUR_TEST_DEVICE_ID" }
            // };
            // MobileAds.SetRequestConfiguration(requestConfiguration);

            Debug.Log("Test device configuration (placeholder)");
        }
    }
}


