namespace MediSphereMVC.DataAccess.Repository
{
    public class PrescriptionRepository : Repository<Prescription>, IPrescriptionRepository
    {
        private ApplicationDbContext _db;
        public PrescriptionRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(Prescription obj)
        {
            _db.Prescriptions.Update(obj);

        }
    }
}
