using UnityEngine;

namespace RefereeSimulator.Events
{
    /// <summary>
    /// Bir olayın seçenek sonuçlarını temsil eder
    /// Her seçeneğin farklı sonuçları olabilir
    /// </summary>
    [System.Serializable]
    public class EventConsequence
    {
        [Header("Score Changes")]
        [Tooltip("Hakem performans puanına etkisi")]
        [Range(-30, 30)]
        public int PerformanceChange = 0;

        [Tooltip("Taraftar memnuniyetine etkisi")]
        [Range(-30, 30)]
        public int FanSatisfactionChange = 0;

        [Tooltip("Stres seviyesine etkisi")]
        [Range(-20, 20)]
        public int StressLevelChange = 0;

        [Header("Match Statistics")]
        [Tooltip("Bu seçenek faul vermeyi içeriyor mu?")]
        public bool GivesFoul = false;

        [Tooltip("Bu seçenek sarı kart vermeyi içeriyor mu?")]
        public bool GivesYellowCard = false;

        [Tooltip("Bu seçenek kırmızı kart vermeyi içeriyor mu?")]
        public bool GivesRedCard = false;

        [Header("Feedback")]
        [Tooltip("Seçim sonrası gösterilecek kısa mesaj")]
        [TextArea(2, 4)]
        public string FeedbackMessage = "";
    }

    /// <summary>
    /// Bir olayın tek bir seçeneğini temsil eder
    /// </summary>
    [System.Serializable]
    public class EventOption
    {
        [Header("Option Details")]
        [Tooltip("Seçenek metni (buton üzerinde gösterilir)")]
        public string OptionText;

        [Tooltip("Bu seçenek doğru karar mı?")]
        public bool IsCorrectDecision = false;

        [Header("Consequences")]
        [Tooltip("Bu seçeneğin sonuçları")]
        public EventConsequence Consequence;

        /// <summary>
        /// Seçeneğin sonuçlarını uygular
        /// </summary>
        public void ApplyConsequences()
        {
            var matchData = RefereeSimulator.Core.GameManager.Instance.CurrentMatchData;

            // Performans puanını güncelle
            matchData.UpdatePerformanceScore(Consequence.PerformanceChange);

            // Taraftar memnuniyetini güncelle
            matchData.UpdateFanSatisfaction(Consequence.FanSatisfactionChange);

            // Stres seviyesini güncelle
            matchData.UpdateStressLevel(Consequence.StressLevelChange);

            // İstatistikleri güncelle
            if (Consequence.GivesFoul) matchData.FoulsGiven++;
            if (Consequence.GivesYellowCard) matchData.YellowCardsGiven++;
            if (Consequence.GivesRedCard) matchData.RedCardsGiven++;

            // Toplam karar sayısını artır
            matchData.TotalDecisions++;

            // Doğru karar ise sayacı artır
            if (IsCorrectDecision)
            {
                matchData.CorrectDecisions++;
            }

            Debug.Log($"Consequences applied: Performance {Consequence.PerformanceChange}, " +
                     $"Fan {Consequence.FanSatisfactionChange}, Stress {Consequence.StressLevelChange}");
        }
    }
}


