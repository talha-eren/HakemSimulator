using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace RefereeSimulator.Events
{
    /// <summary>
    /// Tüm oyun eventlerini yöneten veritabanı sınıfı
    /// Resources klasöründen eventleri yükler ve yönetir
    /// </summary>
    public class EventDatabase : MonoBehaviour
    {
        public static EventDatabase Instance { get; private set; }

        [Header("Event Database")]
        [SerializeField] private List<BaseEvent> allEvents = new List<BaseEvent>();
        
        [Header("Current Match Events")]
        private List<BaseEvent> currentMatchEvents = new List<BaseEvent>();
        private int currentEventIndex = 0;

        [Header("Settings")]
        [Tooltip("Bir maçta kaç event olacak?")]
        [SerializeField] private int eventsPerMatch = 10;

        [Tooltip("Eventleri karıştır?")]
        [SerializeField] private bool shuffleEvents = true;

        private void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            LoadAllEvents();
        }

        /// <summary>
        /// Resources/Events klasöründen tüm eventleri yükler
        /// </summary>
        private void LoadAllEvents()
        {
            // Önce Resources'dan yüklemeyi dene
            BaseEvent[] loadedEvents = Resources.LoadAll<BaseEvent>("Events");

            if (loadedEvents != null && loadedEvents.Length > 0)
            {
                // Geçerli eventleri listeye ekle
                foreach (var evt in loadedEvents)
                {
                    if (evt != null && evt.IsValid())
                    {
                        allEvents.Add(evt);
                    }
                }
                Debug.Log($"Loaded {allEvents.Count} valid events from Resources");
                return;
            }

            // Asset dosyaları yüklenemedi - hardcoded event'leri kullan
            Debug.LogWarning("No events found in Resources/Events - Using hardcoded events for testing");
            CreateHardcodedEvents();
        }

        /// <summary>
        /// Test için hardcoded eventler oluşturur
        /// </summary>
        private void CreateHardcodedEvents()
        {
            // Event 1: Sert Müdahale
            var event1 = ScriptableObject.CreateInstance<BaseEvent>();
            event1.eventName = "Sert Müdahale";
            event1.eventDescription = "Bir oyuncu rakibe sert şekilde müdahale etti. Top oynanmadan önce bacağa geldi.";
            event1.options = new List<EventOption>
            {
                new EventOption { 
                    optionText = "Sarı kart göster ve faul çal", 
                    isCorrectDecision = true,
                    consequence = new Consequence { performanceChange = 10, fanSatisfactionChange = 5, stressChange = -5, yellowCardGiven = true, feedbackText = "Doğru karar! Sert müdahaleye sarı kart gerekiyordu." }
                },
                new EventOption { 
                    optionText = "Sadece faul çal", 
                    isCorrectDecision = false,
                    consequence = new Consequence { performanceChange = -15, fanSatisfactionChange = -10, stressChange = 10, feedbackText = "Yanlış! Bu çok sert bir müdahaleydi, sarı kart gerekiyordu." }
                },
                new EventOption { 
                    optionText = "Devam ettir", 
                    isCorrectDecision = false,
                    consequence = new Consequence { performanceChange = -25, fanSatisfactionChange = -20, stressChange = 20, feedbackText = "Çok yanlış! Açık bir faul ve sarı kart." }
                }
            };
            allEvents.Add(event1);

            // Event 2: Ofsayt
            var event2 = ScriptableObject.CreateInstance<BaseEvent>();
            event2.eventName = "Ofsayt Pozisyonu";
            event2.eventDescription = "Pas atıldığında oyuncu son savunmadan önde görünüyor ama topa dokunmuyor.";
            event2.options = new List<EventOption>
            {
                new EventOption { 
                    optionText = "Ofsayt çal", 
                    isCorrectDecision = false,
                    consequence = new Consequence { performanceChange = -10, fanSatisfactionChange = -5, stressChange = 15, feedbackText = "Hata! Oyuncu topa dokunmadı, ofsayt değil." }
                },
                new EventOption { 
                    optionText = "Oyun devam", 
                    isCorrectDecision = true,
                    consequence = new Consequence { performanceChange = 15, fanSatisfactionChange = 10, stressChange = -5, feedbackText = "Mükemmel! Pasif ofsayt, doğru karar." }
                }
            };
            allEvents.Add(event2);

            // Event 3: Penaltı Pozisyonu
            var event3 = ScriptableObject.CreateInstance<BaseEvent>();
            event3.eventName = "Ceza Sahası İçinde Düşme";
            event3.eventDescription = "Forvet oyuncusu ceza sahasında düştü. Hafif bir temas var gibi ama abartılı düştü.";
            event3.options = new List<EventOption>
            {
                new EventOption { 
                    optionText = "Penaltı ve sarı kart (simülasyon)", 
                    isCorrectDecision = false,
                    consequence = new Consequence { performanceChange = -20, fanSatisfactionChange = 15, stressChange = 25, yellowCardGiven = true, feedbackText = "Çelişkili karar! Penaltı VE simülasyona kart birlikte verilemez." }
                },
                new EventOption { 
                    optionText = "Simülasyon, sarı kart", 
                    isCorrectDecision = true,
                    consequence = new Consequence { performanceChange = 15, fanSatisfactionChange = -10, stressChange = 15, yellowCardGiven = true, feedbackText = "Cesur ve doğru karar! Açık simülasyon." }
                },
                new EventOption { 
                    optionText = "Oyun devam", 
                    isCorrectDecision = false,
                    consequence = new Consequence { performanceChange = -5, fanSatisfactionChange = 0, stressChange = 5, feedbackText = "Kaçırıldı! Simülasyona kart gerekiyordu." }
                }
            };
            allEvents.Add(event3);

            Debug.Log($"Created {allEvents.Count} hardcoded events for testing");
        }

        /// <summary>
        /// Yeni bir maç için event listesi hazırlar
        /// </summary>
        public void PrepareMatchEvents()
        {
            currentMatchEvents.Clear();
            currentEventIndex = 0;

            if (allEvents.Count == 0)
            {
                Debug.LogError("No events available! Please add events to Resources/Events folder.");
                return;
            }

            // Tüm eventlerden rastgele seç
            List<BaseEvent> availableEvents = new List<BaseEvent>(allEvents);

            // Karıştır
            if (shuffleEvents)
            {
                availableEvents = availableEvents.OrderBy(x => Random.value).ToList();
            }

            // Belirtilen sayıda event al
            int eventCount = Mathf.Min(eventsPerMatch, availableEvents.Count);
            currentMatchEvents = availableEvents.Take(eventCount).ToList();

            Debug.Log($"Prepared {currentMatchEvents.Count} events for this match");
        }

        /// <summary>
        /// Sıradaki eventi döndürür
        /// </summary>
        public BaseEvent GetNextEvent()
        {
            if (currentEventIndex >= currentMatchEvents.Count)
            {
                Debug.Log("No more events in this match");
                return null;
            }

            BaseEvent nextEvent = currentMatchEvents[currentEventIndex];
            currentEventIndex++;

            Debug.Log($"Returning event {currentEventIndex}/{currentMatchEvents.Count}: {nextEvent.Title}");
            return nextEvent;
        }

        /// <summary>
        /// Daha fazla event var mı kontrol eder
        /// </summary>
        public bool HasMoreEvents()
        {
            return currentEventIndex < currentMatchEvents.Count;
        }

        /// <summary>
        /// Mevcut event index'ini döndürür
        /// </summary>
        public int GetCurrentEventIndex()
        {
            return currentEventIndex;
        }

        /// <summary>
        /// Toplam event sayısını döndürür
        /// </summary>
        public int GetTotalEventsCount()
        {
            return currentMatchEvents.Count;
        }

        /// <summary>
        /// İlerleme yüzdesini hesaplar
        /// </summary>
        public float GetProgressPercentage()
        {
            if (currentMatchEvents.Count == 0) return 0f;
            return ((float)currentEventIndex / currentMatchEvents.Count) * 100f;
        }
    }
}


