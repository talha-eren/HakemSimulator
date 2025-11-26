using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RefereeSimulator.Events;
using RefereeSimulator.Core;
using System.Collections;

namespace RefereeSimulator.UI
{
    /// <summary>
    /// Maç sahnesi UI kontrolcüsü
    /// Event görünümlerini, performans barlarını ve feedback'leri yönetir
    /// </summary>
    public class MatchUIController : MonoBehaviour
    {
        [Header("Event Display")]
        [SerializeField] private TextMeshProUGUI eventTitleText;
        [SerializeField] private TextMeshProUGUI eventDescriptionText;
        [SerializeField] private GameObject optionsContainer;
        [SerializeField] private Button[] optionButtons; // Inspector'da atanacak

        [Header("Performance Display")]
        [SerializeField] private TextMeshProUGUI performanceText;
        [SerializeField] private Slider performanceSlider;

        [Header("Fan Satisfaction Display")]
        [SerializeField] private TextMeshProUGUI fanSatisfactionText;
        [SerializeField] private Slider fanSatisfactionSlider;

        [Header("Progress Display")]
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private Slider progressSlider;

        [Header("Feedback Display")]
        [SerializeField] private GameObject feedbackPanel;
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private Image feedbackIcon;
        [SerializeField] private Color correctColor = Color.green;
        [SerializeField] private Color incorrectColor = Color.red;

        [Header("Settings")]
        [SerializeField] private float feedbackDisplayTime = 2f;

        private BaseEvent currentEvent;

        private void Start()
        {
            // Feedback panelini gizle
            if (feedbackPanel != null)
                feedbackPanel.SetActive(false);

            // İlk UI güncellemesi
            UpdatePerformanceDisplay();
            UpdateFanSatisfactionDisplay();

            Debug.Log("Match UI initialized");
        }

        /// <summary>
        /// Event'i UI'da gösterir
        /// </summary>
        public void DisplayEvent(BaseEvent gameEvent)
        {
            if (gameEvent == null)
            {
                Debug.LogError("Cannot display null event!");
                return;
            }

            currentEvent = gameEvent;

            // Başlık ve açıklamayı göster
            if (eventTitleText != null)
                eventTitleText.text = gameEvent.Title;

            if (eventDescriptionText != null)
                eventDescriptionText.text = gameEvent.Description;

            // Seçenekleri göster
            DisplayOptions(gameEvent.Options);

            Debug.Log($"Displaying event: {gameEvent.Title}");
        }

        /// <summary>
        /// Seçenekleri butonlara atar
        /// </summary>
        private void DisplayOptions(EventOption[] options)
        {
            if (optionButtons == null || optionButtons.Length == 0)
            {
                Debug.LogWarning("No option buttons assigned!");
                return;
            }

            // Tüm butonları önce gizle
            foreach (var button in optionButtons)
            {
                if (button != null)
                    button.gameObject.SetActive(false);
            }

            // Seçenekleri butonlara ata
            for (int i = 0; i < options.Length && i < optionButtons.Length; i++)
            {
                if (optionButtons[i] != null)
                {
                    optionButtons[i].gameObject.SetActive(true);

                    // Buton metnini güncelle
                    TextMeshProUGUI buttonText = optionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                    if (buttonText != null)
                    {
                        buttonText.text = options[i].OptionText;
                    }

                    // Butona tıklama eventi ekle
                    int optionIndex = i; // Lambda için local copy
                    optionButtons[i].onClick.RemoveAllListeners();
                    optionButtons[i].onClick.AddListener(() => OnOptionButtonClicked(optionIndex));
                }
            }
        }

        /// <summary>
        /// Seçenek butonuna basıldığında
        /// </summary>
        private void OnOptionButtonClicked(int optionIndex)
        {
            Debug.Log($"Option button {optionIndex} clicked");

            // Tüm butonları deaktif et (çift tıklamayı önle)
            SetButtonsInteractable(false);

            // MatchManager'a seçimi bildir
            RefereeSimulator.Match.MatchManager.Instance.OnOptionSelected(optionIndex);
        }

        /// <summary>
        /// Butonların tıklanabilirliğini ayarlar
        /// </summary>
        private void SetButtonsInteractable(bool interactable)
        {
            if (optionButtons == null) return;

            foreach (var button in optionButtons)
            {
                if (button != null)
                    button.interactable = interactable;
            }

            // Yeni event geldiğinde tekrar aktif olacaklar
            if (interactable)
            {
                Debug.Log("Option buttons enabled");
            }
        }

        /// <summary>
        /// Performans göstergesini günceller
        /// </summary>
        public void UpdatePerformanceDisplay()
        {
            var matchData = GameManager.Instance.CurrentMatchData;

            if (performanceText != null)
                performanceText.text = $"Performans: %{matchData.PerformanceScore}";

            if (performanceSlider != null)
            {
                performanceSlider.maxValue = 100;
                performanceSlider.value = matchData.PerformanceScore;
            }
        }

        /// <summary>
        /// Taraftar memnuniyeti göstergesini günceller
        /// </summary>
        public void UpdateFanSatisfactionDisplay()
        {
            var matchData = GameManager.Instance.CurrentMatchData;

            if (fanSatisfactionText != null)
                fanSatisfactionText.text = $"Taraftar: %{matchData.FanSatisfaction}";

            if (fanSatisfactionSlider != null)
            {
                fanSatisfactionSlider.maxValue = 100;
                fanSatisfactionSlider.value = matchData.FanSatisfaction;
            }
        }

        /// <summary>
        /// İlerleme barını günceller
        /// </summary>
        public void UpdateProgressBar(float percentage)
        {
            if (progressText != null)
                progressText.text = $"İlerleme: %{Mathf.RoundToInt(percentage)}";

            if (progressSlider != null)
            {
                progressSlider.maxValue = 100;
                progressSlider.value = percentage;
            }
        }

        /// <summary>
        /// Feedback mesajı gösterir
        /// </summary>
        public void ShowFeedback(string message, bool isCorrect)
        {
            if (feedbackPanel == null) return;

            StartCoroutine(ShowFeedbackCoroutine(message, isCorrect));
        }

        /// <summary>
        /// Feedback gösterme coroutine'i
        /// </summary>
        private IEnumerator ShowFeedbackCoroutine(string message, bool isCorrect)
        {
            // Paneli aç
            feedbackPanel.SetActive(true);

            // Mesajı göster
            if (feedbackText != null)
                feedbackText.text = message;

            // Rengi ayarla
            if (feedbackIcon != null)
                feedbackIcon.color = isCorrect ? correctColor : incorrectColor;

            // Belirtilen süre bekle
            yield return new WaitForSeconds(feedbackDisplayTime);

            // Paneli kapat
            feedbackPanel.SetActive(false);

            // Butonları tekrar aktif et
            SetButtonsInteractable(true);
        }
    }
}


