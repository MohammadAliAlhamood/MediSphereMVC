namespace MediSphereMVC.Models.ViewModels
{
    public class ScheduleViewModel
    {
        public int Id { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ShiftType { get; set; }
    }
}
