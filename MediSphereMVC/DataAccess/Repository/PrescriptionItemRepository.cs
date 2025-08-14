namespace MediSphereMVC.DataAccess.Repository
{
    public class PrescriptionItemRepository : Repository<PrescriptionItem>, IPrescriptionItemRepository
    {
        private ApplicationDbContext _db;
        public PrescriptionItemRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;

        }
        public void Update(PrescriptionItem obj)
        {
            _db.PrescriptionItems.Update(obj);
        }
    }
}
