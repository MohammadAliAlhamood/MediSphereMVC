namespace MediSphere.Models.HRManagement
{
    public class Schedule
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ShiftType { get; set; } // Morning, Evening, etc.
    }

}
