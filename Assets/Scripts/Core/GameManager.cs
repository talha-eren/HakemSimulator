using UnityEngine;
using UnityEngine.SceneManagement;

namespace RefereeSimulator.Core
{
    /// <summary>
    /// Oyunun ana yönetici sınıfı
    /// Singleton pattern ile tüm oyun boyunca erişilebilir
    /// Oyun durumunu, global verileri ve sahne geçişlerini yönetir
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game State")]
        [SerializeField] private GameState currentState = GameState.MainMenu;

        [Header("Match Data")]
        public MatchData CurrentMatchData;

        private void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("GameManager initialized");
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Yeni bir maç başlatır ve gerekli verileri hazırlar
        /// </summary>
        public void StartNewMatch()
        {
            CurrentMatchData = new MatchData();
            CurrentMatchData.Reset();
            ChangeState(GameState.InMatch);
            Debug.Log("New match started");
        }

        /// <summary>
        /// Maçı sonlandırır ve sonuç ekranına geçer
        /// </summary>
        public void EndMatch()
        {
            ChangeState(GameState.Result);
            Debug.Log($"Match ended. Final Score: {CurrentMatchData.PerformanceScore}%");
        }

        /// <summary>
        /// Oyun durumunu değiştirir
        /// </summary>
        public void ChangeState(GameState newState)
        {
            currentState = newState;
            Debug.Log($"Game state changed to: {newState}");
        }

        /// <summary>
        /// Ana menüye döner
        /// </summary>
        public void ReturnToMainMenu()
        {
            ChangeState(GameState.MainMenu);
            SceneTransitionManager.Instance.LoadScene("MainMenu");
        }
    }

    /// <summary>
    /// Oyunun mevcut durumunu temsil eden enum
    /// </summary>
    public enum GameState
    {
        MainMenu,
        InMatch,
        Result,
        Paused
    }

    /// <summary>
    /// Bir maçın tüm verilerini tutan sınıf
    /// </summary>
    [System.Serializable]
    public class MatchData
    {
        // Performans metrikleri
        public int PerformanceScore = 100;
        public int CorrectDecisions = 0;
        public int TotalDecisions = 0;
        public int FanSatisfaction = 50; // 0-100 arası
        public int StressLevel = 0; // 0-100 arası

        // Maç içi veriler
        public int CurrentEventIndex = 0;
        public int YellowCardsGiven = 0;
        public int RedCardsGiven = 0;
        public int FoulsGiven = 0;

        /// <summary>
        /// Maç verilerini sıfırlar
        /// </summary>
        public void Reset()
        {
            PerformanceScore = 100;
            CorrectDecisions = 0;
            TotalDecisions = 0;
            FanSatisfaction = 50;
            StressLevel = 0;
            CurrentEventIndex = 0;
            YellowCardsGiven = 0;
            RedCardsGiven = 0;
            FoulsGiven = 0;
        }

        /// <summary>
        /// Karar sonrası performans skorunu günceller
        /// </summary>
        public void UpdatePerformanceScore(int change)
        {
            PerformanceScore = Mathf.Clamp(PerformanceScore + change, 0, 100);
        }

        /// <summary>
        /// Taraftar memnuniyetini günceller
        /// </summary>
        public void UpdateFanSatisfaction(int change)
        {
            FanSatisfaction = Mathf.Clamp(FanSatisfaction + change, 0, 100);
        }

        /// <summary>
        /// Stres seviyesini günceller
        /// </summary>
        public void UpdateStressLevel(int change)
        {
            StressLevel = Mathf.Clamp(StressLevel + change, 0, 100);
        }

        /// <summary>
        /// Doğruluk yüzdesini hesaplar
        /// </summary>
        public float GetAccuracyPercentage()
        {
            if (TotalDecisions == 0) return 100f;
            return ((float)CorrectDecisions / TotalDecisions) * 100f;
        }
    }
}


