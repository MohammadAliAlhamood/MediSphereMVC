namespace MediSphere.Models.ShiftandScheduleManagement
{
    public class Shift
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public DateTime ShiftStart { get; set; }
        public DateTime ShiftEnd { get; set; }
        public string Description { get; set; }
    }
}
