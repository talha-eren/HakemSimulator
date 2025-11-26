using UnityEngine;

namespace RefereeSimulator.Events
{
    /// <summary>
    /// Maç içi olayların temel sınıfı
    /// ScriptableObject olarak oluşturulur ve Resources klasöründen yüklenir
    /// </summary>
    [CreateAssetMenu(fileName = "NewEvent", menuName = "Referee Simulator/Match Event", order = 1)]
    public class BaseEvent : ScriptableObject
    {
        [Header("Event Identity")]
        [Tooltip("Olayın benzersiz ID'si")]
        public string EventID;

        [Header("Event Content")]
        [Tooltip("Olayın başlığı (ör: 'Sert Müdahale!')")]
        public string Title;

        [Tooltip("Olayın detaylı açıklaması")]
        [TextArea(3, 6)]
        public string Description;

        [Header("Event Options")]
        [Tooltip("Bu olay için mevcut seçenekler (2-3 adet olmalı)")]
        public EventOption[] Options;

        [Header("Event Settings")]
        [Tooltip("Bu olay ne kadar kritik? (Yüksek = daha fazla etki)")]
        [Range(1, 5)]
        public int CriticalityLevel = 3;

        [Tooltip("Bu olay maçın hangi dakikasında gerçekleşiyor? (İsteğe bağlı)")]
        [Range(0, 90)]
        public int MatchMinute = 45;

        /// <summary>
        /// Olayın geçerli olup olmadığını kontrol eder
        /// </summary>
        public bool IsValid()
        {
            if (string.IsNullOrEmpty(EventID))
            {
                Debug.LogError($"Event {name} has no ID!");
                return false;
            }

            if (string.IsNullOrEmpty(Title))
            {
                Debug.LogError($"Event {EventID} has no title!");
                return false;
            }

            if (Options == null || Options.Length < 2)
            {
                Debug.LogError($"Event {EventID} must have at least 2 options!");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Doğru seçeneğin index'ini döndürür
        /// </summary>
        public int GetCorrectOptionIndex()
        {
            for (int i = 0; i < Options.Length; i++)
            {
                if (Options[i].IsCorrectDecision)
                {
                    return i;
                }
            }
            return -1; // Doğru seçenek yok (bazı olaylar için normal)
        }

        /// <summary>
        /// Olayın özet bilgilerini döndürür
        /// </summary>
        public override string ToString()
        {
            return $"Event: {Title} (ID: {EventID}, Options: {Options.Length})";
        }

        /// <summary>
        /// Unity Editor'da oluşturulduğunda çağrılır
        /// </summary>
        private void OnValidate()
        {
            // EventID boşsa, otomatik olarak asset adını kullan
            if (string.IsNullOrEmpty(EventID))
            {
                EventID = name;
            }
        }
    }
}


