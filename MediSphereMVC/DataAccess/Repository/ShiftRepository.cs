namespace MediSphereMVC.DataAccess.Repository
{
    public class ShiftRepository : Repository<Shift>, IShiftRepository
    {
        private ApplicationDbContext _db;
        public ShiftRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(Shift obj)
        {
            _db.Shifts.Update(obj);
        }
    }
}
