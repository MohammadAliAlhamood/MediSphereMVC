namespace MediSphere.Models.PatientManagement
{
    public class Patient
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string MedicalHistory { get; set; }
        public ICollection<Appointment> Appointments { get; set; }
        public ICollection<MedicalReport> MedicalReports { get; set; }
    }

}
