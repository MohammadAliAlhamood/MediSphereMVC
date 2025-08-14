namespace MediSphere.Models.AIAssistant
{
    public class AIAssistant
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public string Recommendation { get; set; }
        public DateTime DateSuggested { get; set; }
    }

}
