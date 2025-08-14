namespace MediSphere.Models.MedicationManagement
{
    public class Prescription
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public DateTime DateIssued { get; set; }
        public ICollection<PrescriptionItem> PrescriptionItems { get; set; }
    }
}
