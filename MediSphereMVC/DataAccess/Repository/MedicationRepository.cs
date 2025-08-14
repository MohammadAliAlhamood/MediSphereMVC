
namespace MediSphereMVC.DataAccess.Repository
{
    public class MedicationRepository : Repository<Medication>, IMedicationRepository
    {
        private ApplicationDbContext _db;
        public MedicationRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(Medication obj)
        {
            _db.Medications.Update(obj);
        }
    }
}
