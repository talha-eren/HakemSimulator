using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RefereeSimulator.Core;
using RefereeSimulator.Match;

namespace RefereeSimulator.UI
{
    /// <summary>
    /// Sonuç sahnesi UI kontrolcüsü
    /// Maç sonu performans raporunu gösterir
    /// </summary>
    public class ResultUIController : MonoBehaviour
    {
        [Header("Performance Display")]
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private TextMeshProUGUI gradeText;
        [SerializeField] private TextMeshProUGUI gradeMessageText;

        [Header("Statistics Display")]
        [SerializeField] private TextMeshProUGUI correctDecisionsText;
        [SerializeField] private TextMeshProUGUI accuracyText;
        [SerializeField] private TextMeshProUGUI fanSatisfactionText;
        [SerializeField] private TextMeshProUGUI stressLevelText;

        [Header("Match Details")]
        [SerializeField] private TextMeshProUGUI yellowCardsText;
        [SerializeField] private TextMeshProUGUI redCardsText;
        [SerializeField] private TextMeshProUGUI foulsText;

        [Header("Buttons")]
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button mainMenuButton;

        [Header("Performance Tracker")]
        [SerializeField] private PerformanceTracker performanceTracker;

        private void Start()
        {
            // PerformanceTracker'ı bul
            if (performanceTracker == null)
            {
                performanceTracker = FindObjectOfType<PerformanceTracker>();
                
                // Yoksa oluştur
                if (performanceTracker == null)
                {
                    GameObject trackerObj = new GameObject("PerformanceTracker");
                    performanceTracker = trackerObj.AddComponent<PerformanceTracker>();
                }
            }

            // Butonlara event listener ekle
            if (playAgainButton != null)
                playAgainButton.onClick.AddListener(OnPlayAgainClicked);

            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);

            // Sonuçları göster
            DisplayResults();

            Debug.Log("Result UI initialized");
        }

        /// <summary>
        /// Maç sonuçlarını ekrana yazar
        /// </summary>
        private void DisplayResults()
        {
            // Performans raporunu al
            PerformanceReport report = performanceTracker.GenerateReport();

            // Final skoru
            if (finalScoreText != null)
                finalScoreText.text = $"{report.FinalScore}";

            // Not
            if (gradeText != null)
                gradeText.text = report.Grade.GradeName;

            // Not mesajı
            if (gradeMessageText != null)
                gradeMessageText.text = report.Grade.Message;

            // İstatistikler
            if (correctDecisionsText != null)
                correctDecisionsText.text = $"Doğru Kararlar: {report.CorrectDecisions}/{report.TotalDecisions}";

            if (accuracyText != null)
                accuracyText.text = $"Doğruluk Oranı: %{report.AccuracyPercentage:F1}";

            if (fanSatisfactionText != null)
                fanSatisfactionText.text = $"Taraftar Memnuniyeti: %{report.FanSatisfaction}";

            if (stressLevelText != null)
                stressLevelText.text = $"Stres Seviyesi: %{report.StressLevel}";

            // Maç detayları
            if (yellowCardsText != null)
                yellowCardsText.text = $"Sarı Kartlar: {report.YellowCards}";

            if (redCardsText != null)
                redCardsText.text = $"Kırmızı Kartlar: {report.RedCards}";

            if (foulsText != null)
                foulsText.text = $"Fauller: {report.Fouls}";

            Debug.Log("Results displayed");

            // Konsola da yazdır
            performanceTracker.PrintPerformanceSummary();
        }

        /// <summary>
        /// Tekrar oyna butonuna basıldığında
        /// </summary>
        private void OnPlayAgainClicked()
        {
            Debug.Log("Play Again clicked");

            // Yeni maç başlat
            GameManager.Instance.StartNewMatch();

            // Maç sahnesine geç
            SceneTransitionManager.Instance.GoToMatch();
        }

        /// <summary>
        /// Ana menü butonuna basıldığında
        /// </summary>
        private void OnMainMenuClicked()
        {
            Debug.Log("Main Menu clicked");

            // Ana menüye dön
            GameManager.Instance.ReturnToMainMenu();
        }
    }
}


