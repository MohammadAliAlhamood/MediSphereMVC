 
namespace MediSphere.DataAcess.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet properties for each model
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionItem> PrescriptionItems { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<MedicalReport> MedicalReports { get; set; }
        public DbSet<AIAssistant> AIAssistants { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints
            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Employee)
                .WithMany(e => e.Schedules)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Employee)
                .WithMany()
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.Patient)
                .WithMany()
                .HasForeignKey(p => p.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PrescriptionItem>()
                .HasOne(pi => pi.Prescription)
                .WithMany(p => p.PrescriptionItems)
                .HasForeignKey(pi => pi.PrescriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PrescriptionItem>()
                .HasOne(pi => pi.Medication)
                .WithMany()
                .HasForeignKey(pi => pi.MedicationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MedicalReport>()
                .HasOne(mr => mr.Patient)
                .WithMany(p => p.MedicalReports)
                .HasForeignKey(mr => mr.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AIAssistant>()
                .HasOne(ai => ai.Patient)
                .WithMany()
                .HasForeignKey(ai => ai.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Static seed data for consistent migrations
            var staticDate = new DateTime(2025, 1, 1);

            // Seed Employees
            var employees = new[]
            {
                new Employee { Id = 1, FullName = "Dr. John Doe", Position = "Doctor", Department = "Cardiology", PhoneNumber = "1234567890", Email = "johndoe@example.com", HireDate = staticDate.AddYears(-5) },
                new Employee { Id = 2, FullName = "Nurse Jane Smith", Position = "Nurse", Department = "Emergency", PhoneNumber = "1234567891", Email = "janesmith@example.com", HireDate = staticDate.AddYears(-3) },
                new Employee { Id = 3, FullName = "Admin Bob Johnson", Position = "Admin", Department = "HR", PhoneNumber = "1234567892", Email = "bobjohnson@example.com", HireDate = staticDate.AddYears(-2) },
                new Employee { Id = 4, FullName = "Dr. Emily White", Position = "Doctor", Department = "Pediatrics", PhoneNumber = "1234567893", Email = "emilywhite@example.com", HireDate = staticDate.AddYears(-4) },
                new Employee { Id = 5, FullName = "Nurse Alice Brown", Position = "Nurse", Department = "Surgery", PhoneNumber = "1234567894", Email = "alicebrown@example.com", HireDate = staticDate.AddYears(-1) }
            };
            modelBuilder.Entity<Employee>().HasData(employees);

            // Seed Patients
            var patients = new[]
            {
                new Patient { Id = 1, FullName = "Patient A", Gender = "Male", BirthDate = staticDate.AddYears(-30), PhoneNumber = "1111111111", Email = "patientA@example.com", MedicalHistory = "Diabetes" },
                new Patient { Id = 2, FullName = "Patient B", Gender = "Female", BirthDate = staticDate.AddYears(-25), PhoneNumber = "2222222222", Email = "patientB@example.com", MedicalHistory = "Hypertension" },
                new Patient { Id = 3, FullName = "Patient C", Gender = "Male", BirthDate = staticDate.AddYears(-40), PhoneNumber = "3333333333", Email = "patientC@example.com", MedicalHistory = "Asthma" },
                new Patient { Id = 4, FullName = "Patient D", Gender = "Female", BirthDate = staticDate.AddYears(-50), PhoneNumber = "4444444444", Email = "patientD@example.com", MedicalHistory = "Heart Disease" },
                new Patient { Id = 5, FullName = "Patient E", Gender = "Male", BirthDate = staticDate.AddYears(-35), PhoneNumber = "5555555555", Email = "patientE@example.com", MedicalHistory = "Cancer" }
            };
            modelBuilder.Entity<Patient>().HasData(patients);

            // Seed Medications
            var medications = new[]
            {
                new Medication { Id = 1, Name = "Paracetamol", Description = "Pain relief", StockQuantity = 100, ExpiryDate = staticDate.AddMonths(12) },
                new Medication { Id = 2, Name = "Aspirin", Description = "Blood thinner", StockQuantity = 200, ExpiryDate = staticDate.AddMonths(12) },
                new Medication { Id = 3, Name = "Amoxicillin", Description = "Antibiotic", StockQuantity = 150, ExpiryDate = staticDate.AddMonths(12) },
                new Medication { Id = 4, Name = "Ibuprofen", Description = "Anti-inflammatory", StockQuantity = 250, ExpiryDate = staticDate.AddMonths(12) },
                new Medication { Id = 5, Name = "Metformin", Description = "Diabetes management", StockQuantity = 300, ExpiryDate = staticDate.AddMonths(12) }
            };
            modelBuilder.Entity<Medication>().HasData(medications);

            // Seed Prescriptions
            var prescriptions = new[]
            {
                new Prescription { Id = 1, PatientId = 1, DateIssued = staticDate },
                new Prescription { Id = 2, PatientId = 2, DateIssued = staticDate },
                new Prescription { Id = 3, PatientId = 3, DateIssued = staticDate },
                new Prescription { Id = 4, PatientId = 4, DateIssued = staticDate },
                new Prescription { Id = 5, PatientId = 5, DateIssued = staticDate }
            };
            modelBuilder.Entity<Prescription>().HasData(prescriptions);

            // Seed Prescription Items
            var prescriptionItems = new[]
            {
                new PrescriptionItem { Id = 1, PrescriptionId = 1, MedicationId = 1, Dosage = 500, Frequency = "Twice a day" },
                new PrescriptionItem { Id = 2, PrescriptionId = 2, MedicationId = 2, Dosage = 250, Frequency = "Once a day" },
                new PrescriptionItem { Id = 3, PrescriptionId = 3, MedicationId = 3, Dosage = 500, Frequency = "Three times a day" },
                new PrescriptionItem { Id = 4, PrescriptionId = 4, MedicationId = 4, Dosage = 400, Frequency = "Twice a day" },
                new PrescriptionItem { Id = 5, PrescriptionId = 5, MedicationId = 5, Dosage = 850, Frequency = "Once a day" }
            };
            modelBuilder.Entity<PrescriptionItem>().HasData(prescriptionItems);

            // Seed Appointments
            var appointments = new[]
            {
                new Appointment { Id = 1, PatientId = 1, AppointmentDate = staticDate.AddDays(1), Status = "Scheduled", Notes = "General check-up" },
                new Appointment { Id = 2, PatientId = 2, AppointmentDate = staticDate.AddDays(2), Status = "Scheduled", Notes = "Follow-up" },
                new Appointment { Id = 3, PatientId = 3, AppointmentDate = staticDate.AddDays(3), Status = "Scheduled", Notes = "Specialist consultation" },
                new Appointment { Id = 4, PatientId = 4, AppointmentDate = staticDate.AddDays(4), Status = "Scheduled", Notes = "Routine visit" },
                new Appointment { Id = 5, PatientId = 5, AppointmentDate = staticDate.AddDays(5), Status = "Scheduled", Notes = "Lab results review" }
            };
            modelBuilder.Entity<Appointment>().HasData(appointments);

            // Seed Medical Reports
            var medicalReports = new[]
            {
                new MedicalReport { Id = 1, PatientId = 1, DateCreated = staticDate, Diagnosis = "Diabetes", Treatment = "Metformin", Notes = "Monitor blood sugar" },
                new MedicalReport { Id = 2, PatientId = 2, DateCreated = staticDate, Diagnosis = "Hypertension", Treatment = "Lifestyle changes", Notes = "Reduce sodium intake" },
                new MedicalReport { Id = 3, PatientId = 3, DateCreated = staticDate, Diagnosis = "Asthma", Treatment = "Inhaler", Notes = "Avoid triggers" },
                new MedicalReport { Id = 4, PatientId = 4, DateCreated = staticDate, Diagnosis = "Heart Disease", Treatment = "Medications", Notes = "Regular check-ups required" },
                new MedicalReport { Id = 5, PatientId = 5, DateCreated = staticDate, Diagnosis = "Cancer", Treatment = "Chemotherapy", Notes = "Monitor progress" }
            };
            modelBuilder.Entity<MedicalReport>().HasData(medicalReports);

            // Seed AI Assistant
            var aiAssistants = new[]
            {
                new AIAssistant { Id = 1, PatientId = 1, Recommendation = "Increase physical activity", DateSuggested = staticDate },
                new AIAssistant { Id = 2, PatientId = 2, Recommendation = "Reduce salt intake", DateSuggested = staticDate },
                new AIAssistant { Id = 3, PatientId = 3, Recommendation = "Use inhaler regularly", DateSuggested = staticDate },
                new AIAssistant { Id = 4, PatientId = 4, Recommendation = "Monitor heart health", DateSuggested = staticDate },
                new AIAssistant { Id = 5, PatientId = 5, Recommendation = "Regular chemotherapy sessions", DateSuggested = staticDate }
            };
            modelBuilder.Entity<AIAssistant>().HasData(aiAssistants);
        }
    }
}
