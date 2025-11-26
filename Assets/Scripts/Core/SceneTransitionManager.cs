using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace RefereeSimulator.Core
{
    /// <summary>
    /// Sahne geçişlerini yöneten sınıf
    /// Singleton pattern ile kullanılır
    /// </summary>
    public class SceneTransitionManager : MonoBehaviour
    {
        public static SceneTransitionManager Instance { get; private set; }

        [Header("Transition Settings")]
        [SerializeField] private float transitionDelay = 0.5f;

        private void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("SceneTransitionManager initialized");
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Belirtilen sahneyi yükler
        /// </summary>
        public void LoadScene(string sceneName)
        {
            StartCoroutine(LoadSceneAsync(sceneName));
        }

        /// <summary>
        /// Sahneyi asenkron olarak yükler
        /// </summary>
        private IEnumerator LoadSceneAsync(string sceneName)
        {
            Debug.Log($"Loading scene: {sceneName}");
            
            // Kısa bir gecikme (isteğe bağlı animasyon için)
            yield return new WaitForSeconds(transitionDelay);

            // Sahneyi yükle
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

            // Yükleme tamamlanana kadar bekle
            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            Debug.Log($"Scene loaded: {sceneName}");
        }

        /// <summary>
        /// Ana menüye gider
        /// </summary>
        public void GoToMainMenu()
        {
            LoadScene("MainMenu");
        }

        /// <summary>
        /// Maç sahnesine gider
        /// </summary>
        public void GoToMatch()
        {
            LoadScene("Match");
        }

        /// <summary>
        /// Sonuç sahnesine gider
        /// </summary>
        public void GoToResult()
        {
            LoadScene("Result");
        }

        /// <summary>
        /// Oyunu yeniden başlatır
        /// </summary>
        public void RestartMatch()
        {
            GameManager.Instance.StartNewMatch();
            LoadScene("Match");
        }
    }
}


