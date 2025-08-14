namespace MediSphereMVC.Models.ViewModels
{
    public class EmployeeScheduleViewModel
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public List<ShiftViewModel> Shifts { get; set; }
        public List<ScheduleViewModel> Schedules { get; set; }
    }
}
