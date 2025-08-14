namespace MediSphereMVC.DataAccess.Repository
{
    public class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
    {
        private ApplicationDbContext _db;
        public AttendanceRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(Attendance obj)
        {
            _db.Attendances.Update(obj);
        }
    }
}
