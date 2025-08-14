namespace MediSphereMVC.Models.ViewModels
{
    public class AIAssistantRecommendationViewModel
    {
        public int RecommendationId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public string Recommendation { get; set; }
        public DateTime DateSuggested { get; set; }
    }
}
