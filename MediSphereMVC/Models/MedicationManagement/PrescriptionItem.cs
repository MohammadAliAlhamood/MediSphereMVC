namespace MediSphere.Models.MedicationManagement
{
    public class PrescriptionItem
    {
        public int Id { get; set; }
        public int PrescriptionId { get; set; }
        public Prescription Prescription { get; set; }
        public int MedicationId { get; set; }
        public Medication Medication { get; set; }
        public int Dosage { get; set; }
        public string Frequency { get; set; }
    }
}
