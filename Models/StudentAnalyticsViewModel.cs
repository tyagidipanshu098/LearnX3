namespace LearnX.Models
{
    public class StudentAnalyticsViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public double CompletionRate { get; set; } // e.g., 85.5
        public double AverageGrade { get; set; }    // e.g., 92.0
        public int EngagementScore { get; set; }   // 0-100 scale

        // Data for the Radar Chart (Subject Mastery)
        public List<string> SubjectLabels { get; set; } = new();
        public List<int> SubjectScores { get; set; } = new();

        // Data for the Trend Line (Monthly Progress)
        public List<string> Months { get; set; } = new();
        public List<double> ProgressHistory { get; set; } = new();

        // Status for AI Insight Badge
        public string RiskStatus => AverageGrade < 60 ? "High Risk" : (AverageGrade < 80 ? "Medium" : "On Track");
    }
}
