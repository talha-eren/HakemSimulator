using UnityEngine;
using UnityEngine.UI;
using RefereeSimulator.Core;

namespace RefereeSimulator.UI
{
    /// <summary>
    /// Ana menü UI kontrolcüsü
    /// Menü butonlarını ve geçişleri yönetir
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("UI Buttons")]
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button aboutButton;
        [SerializeField] private Button quitButton;

        [Header("Panels")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject aboutPanel;

        private void Start()
        {
            // Butonlara event listener ekle
            if (startButton != null)
                startButton.onClick.AddListener(OnStartButtonClicked);

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OnSettingsButtonClicked);

            if (aboutButton != null)
                aboutButton.onClick.AddListener(OnAboutButtonClicked);

            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitButtonClicked);

            // Panelleri kapat
            if (settingsPanel != null)
                settingsPanel.SetActive(false);

            if (aboutPanel != null)
                aboutPanel.SetActive(false);

            Debug.Log("MainMenu UI initialized");
        }

        /// <summary>
        /// Başla butonuna basıldığında
        /// </summary>
        private void OnStartButtonClicked()
        {
            Debug.Log("Start button clicked");
            
            // Yeni maç başlat
            GameManager.Instance.StartNewMatch();
            
            // Maç sahnesine geç
            SceneTransitionManager.Instance.GoToMatch();
        }

        /// <summary>
        /// Ayarlar butonuna basıldığında
        /// </summary>
        private void OnSettingsButtonClicked()
        {
            Debug.Log("Settings button clicked");
            
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
            }
        }

        /// <summary>
        /// Hakkında butonuna basıldığında
        /// </summary>
        private void OnAboutButtonClicked()
        {
            Debug.Log("About button clicked");
            
            if (aboutPanel != null)
            {
                aboutPanel.SetActive(true);
            }
        }

        /// <summary>
        /// Çıkış butonuna basıldığında
        /// </summary>
        private void OnQuitButtonClicked()
        {
            Debug.Log("Quit button clicked");
            
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        /// <summary>
        /// Panel kapatma fonksiyonu (Close butonlarından çağrılabilir)
        /// </summary>
        public void ClosePanel(GameObject panel)
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
    }
}


