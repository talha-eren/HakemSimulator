using UnityEngine;
using RefereeSimulator.Core;

namespace RefereeSimulator.Match
{
    /// <summary>
    /// Hakem performansını izler ve değerlendirir
    /// Maç sonu için detaylı analiz sağlar
    /// </summary>
    public class PerformanceTracker : MonoBehaviour
    {
        [Header("Performance Grades")]
        [SerializeField] private PerformanceGrade[] grades = new PerformanceGrade[]
        {
            new PerformanceGrade { MinScore = 90, GradeName = "Mükemmel", Message = "Harika bir performans sergiledi!" },
            new PerformanceGrade { MinScore = 75, GradeName = "İyi", Message = "İyi bir performans gösterdiniz." },
            new PerformanceGrade { MinScore = 60, GradeName = "Orta", Message = "Kabul edilebilir bir performans." },
            new PerformanceGrade { MinScore = 40, GradeName = "Zayıf", Message = "Performansınızı geliştirmelisiniz." },
            new PerformanceGrade { MinScore = 0, GradeName = "Çok Zayıf", Message = "Çok fazla hata yaptınız!" }
        };

        /// <summary>
        /// Performans skoruna göre not döndürür
        /// </summary>
        public PerformanceGrade GetPerformanceGrade(int score)
        {
            foreach (var grade in grades)
            {
                if (score >= grade.MinScore)
                {
                    return grade;
                }
            }

            // Varsayılan olarak en düşük notu döndür
            return grades[grades.Length - 1];
        }

        /// <summary>
        /// Mevcut maç verilerine göre performans notunu döndürür
        /// </summary>
        public PerformanceGrade GetCurrentPerformanceGrade()
        {
            var matchData = GameManager.Instance.CurrentMatchData;
            return GetPerformanceGrade(matchData.PerformanceScore);
        }

        /// <summary>
        /// Detaylı performans raporunu döndürür
        /// </summary>
        public PerformanceReport GenerateReport()
        {
            var matchData = GameManager.Instance.CurrentMatchData;
            var grade = GetCurrentPerformanceGrade();

            PerformanceReport report = new PerformanceReport
            {
                FinalScore = matchData.PerformanceScore,
                Grade = grade,
                CorrectDecisions = matchData.CorrectDecisions,
                TotalDecisions = matchData.TotalDecisions,
                AccuracyPercentage = matchData.GetAccuracyPercentage(),
                FanSatisfaction = matchData.FanSatisfaction,
                StressLevel = matchData.StressLevel,
                YellowCards = matchData.YellowCardsGiven,
                RedCards = matchData.RedCardsGiven,
                Fouls = matchData.FoulsGiven
            };

            Debug.Log($"Performance Report Generated: {grade.GradeName} ({report.FinalScore}/100)");

            return report;
        }

        /// <summary>
        /// Performansı konsola yazdırır (debug için)
        /// </summary>
        public void PrintPerformanceSummary()
        {
            var report = GenerateReport();

            Debug.Log("=== PERFORMANCE SUMMARY ===");
            Debug.Log($"Final Score: {report.FinalScore}/100");
            Debug.Log($"Grade: {report.Grade.GradeName}");
            Debug.Log($"Correct Decisions: {report.CorrectDecisions}/{report.TotalDecisions}");
            Debug.Log($"Accuracy: {report.AccuracyPercentage:F1}%");
            Debug.Log($"Fan Satisfaction: {report.FanSatisfaction}/100");
            Debug.Log($"Stress Level: {report.StressLevel}/100");
            Debug.Log($"Cards: {report.YellowCards} Yellow, {report.RedCards} Red");
            Debug.Log($"Fouls Given: {report.Fouls}");
            Debug.Log("===========================");
        }
    }

    /// <summary>
    /// Performans notu
    /// </summary>
    [System.Serializable]
    public class PerformanceGrade
    {
        public int MinScore;
        public string GradeName;
        public string Message;
    }

    /// <summary>
    /// Detaylı performans raporu
    /// </summary>
    [System.Serializable]
    public class PerformanceReport
    {
        public int FinalScore;
        public PerformanceGrade Grade;
        public int CorrectDecisions;
        public int TotalDecisions;
        public float AccuracyPercentage;
        public int FanSatisfaction;
        public int StressLevel;
        public int YellowCards;
        public int RedCards;
        public int Fouls;
    }
}


