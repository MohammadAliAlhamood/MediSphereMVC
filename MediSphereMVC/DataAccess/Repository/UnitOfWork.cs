namespace MediSphere.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _db;
        public IAIAssistantRepository aIAssistant { get; set; }
        public IAppointmentRepository appointment { get; set; }
        public IAttendanceRepository attendance { get; set; }
        public IMedicalReportRepository medicalReport { get; set; }
        public IMedicationRepository medication { get; set; }
        public IPatientRepository patient { get; set; }
        public IPrescriptionItemRepository prescriptionItem { get; set; }
        public IPrescriptionRepository prescription { get; set; }
        public IScheduleEmployeeRepository scheduleEmployee { get; set; }
        public IShiftRepository shiftRepository { get; set; }
        public IEmployeeRepository employee { get; set; }
        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            aIAssistant = new AIAssistantRepository(_db);
            appointment = new AppointmentRepository(_db);
            attendance = new AttendanceRepository(_db);
            medicalReport = new MedicalReportRepository(_db);
            medication = new MedicationRepository(_db);
            patient = new PatientRepository(_db);
            prescriptionItem = new PrescriptionItemRepository(_db);
            prescription = new PrescriptionRepository(_db);
            scheduleEmployee = new ScheduleEmployeeRepository(_db);
            shiftRepository = new ShiftRepository(_db);
            employee = new EmployeeRepository(_db);
        }
        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
