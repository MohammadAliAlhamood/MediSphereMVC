namespace MediSphereMVC.Models.ViewModels
{
    public class PatientDetailsViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string MedicalHistory { get; set; }
        public List<AppointmentViewModel> Appointments { get; set; }
        public List<MedicalReportViewModel> MedicalReports { get; set; }
    }

}
