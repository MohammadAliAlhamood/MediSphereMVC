namespace MediSphere.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        IAIAssistantRepository aIAssistant { get; set; }
        IAppointmentRepository appointment { get; set; }
        IAttendanceRepository attendance { get; set; }
        IMedicalReportRepository medicalReport { get; set; }
        IMedicationRepository medication { get; set; }
        IPatientRepository patient { get; set; }
        IPrescriptionItemRepository prescriptionItem { get; set; }
        IPrescriptionRepository prescription { get; set; }
        IScheduleEmployeeRepository scheduleEmployee { get; set; }
        IShiftRepository shiftRepository { get; set; }
        IEmployeeRepository employee { get; set; }
        void Save();
    }
}
