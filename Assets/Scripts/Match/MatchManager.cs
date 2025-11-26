using UnityEngine;
using RefereeSimulator.Events;
using RefereeSimulator.Core;
using RefereeSimulator.UI;

namespace RefereeSimulator.Match
{
    /// <summary>
    /// Maç akışını yöneten ana sınıf
    /// Event sistemini, UI'ı ve oyun mantığını koordine eder
    /// </summary>
    public class MatchManager : MonoBehaviour
    {
        public static MatchManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private EventDatabase eventDatabase;
        [SerializeField] private MatchUIController matchUI;

        [Header("Current State")]
        private BaseEvent currentEvent;
        private bool isProcessingEvent = false;

        [Header("Settings")]
        [SerializeField] private float delayBetweenEvents = 2f;

        private void Awake()
        {
            // Singleton pattern (sahne bazlı)
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            InitializeMatch();
        }

        /// <summary>
        /// Maçı başlatır ve ilk eventi yükler
        /// </summary>
        private void InitializeMatch()
        {
            Debug.Log("Initializing match...");

            // EventDatabase'i bul
            if (eventDatabase == null)
            {
                eventDatabase = FindObjectOfType<EventDatabase>();
            }

            // Match UI'ı bul
            if (matchUI == null)
            {
                matchUI = FindObjectOfType<MatchUIController>();
            }

            // Maç eventlerini hazırla
            eventDatabase.PrepareMatchEvents();

            // İlk eventi yükle
            LoadNextEvent();
        }

        /// <summary>
        /// Sıradaki eventi yükler ve gösterir
        /// </summary>
        private void LoadNextEvent()
        {
            if (isProcessingEvent)
            {
                Debug.LogWarning("Already processing an event!");
                return;
            }

            // Daha fazla event var mı kontrol et
            if (!eventDatabase.HasMoreEvents())
            {
                Debug.Log("No more events. Ending match...");
                EndMatch();
                return;
            }

            // Sıradaki eventi al
            currentEvent = eventDatabase.GetNextEvent();

            if (currentEvent == null)
            {
                Debug.LogError("Failed to load next event!");
                EndMatch();
                return;
            }

            // UI'ı güncelle
            matchUI.DisplayEvent(currentEvent);
            matchUI.UpdateProgressBar(eventDatabase.GetProgressPercentage());

            Debug.Log($"Loaded event: {currentEvent.Title}");
        }

        /// <summary>
        /// Oyuncu bir seçenek seçtiğinde çağrılır
        /// </summary>
        public void OnOptionSelected(int optionIndex)
        {
            if (currentEvent == null || isProcessingEvent)
            {
                Debug.LogWarning("No current event or already processing!");
                return;
            }

            if (optionIndex < 0 || optionIndex >= currentEvent.Options.Length)
            {
                Debug.LogError($"Invalid option index: {optionIndex}");
                return;
            }

            isProcessingEvent = true;

            // Seçilen seçeneği al
            EventOption selectedOption = currentEvent.Options[optionIndex];

            Debug.Log($"Option selected: {selectedOption.OptionText}");

            // Sonuçları uygula
            selectedOption.ApplyConsequences();

            // Feedback göster
            if (!string.IsNullOrEmpty(selectedOption.Consequence.FeedbackMessage))
            {
                matchUI.ShowFeedback(selectedOption.Consequence.FeedbackMessage, selectedOption.IsCorrectDecision);
            }

            // UI'ı güncelle
            matchUI.UpdatePerformanceDisplay();
            matchUI.UpdateFanSatisfactionDisplay();

            // Bir sonraki event için bekle
            Invoke(nameof(OnEventCompleted), delayBetweenEvents);
        }

        /// <summary>
        /// Event tamamlandığında çağrılır
        /// </summary>
        private void OnEventCompleted()
        {
            isProcessingEvent = false;
            LoadNextEvent();
        }

        /// <summary>
        /// Maçı sonlandırır
        /// </summary>
        private void EndMatch()
        {
            Debug.Log("Match ended!");

            // GameManager'a maç bittiğini bildir
            GameManager.Instance.EndMatch();

            // Sonuç sahnesine geç
            Invoke(nameof(GoToResultScene), 1.5f);
        }

        /// <summary>
        /// Sonuç sahnesine geçer
        /// </summary>
        private void GoToResultScene()
        {
            SceneTransitionManager.Instance.GoToResult();
        }

        /// <summary>
        /// Maçı pause eder (gelecekte eklenebilir)
        /// </summary>
        public void PauseMatch()
        {
            // TODO: Pause menüsü eklenebilir
            Debug.Log("Match paused");
        }

        /// <summary>
        /// Maçı devam ettirir
        /// </summary>
        public void ResumeMatch()
        {
            // TODO: Pause menüsünden devam
            Debug.Log("Match resumed");
        }
    }
}


