namespace MediSphereMVC.DataAccess.Repository
{
    public class MedicalReportRepository : Repository<MedicalReport>, IMedicalReportRepository
    {
        private ApplicationDbContext _db;
        public MedicalReportRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(MedicalReport obj)
        {
            _db.MedicalReports.Update(obj);
        }
    }
}
