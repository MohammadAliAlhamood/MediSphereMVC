namespace MediSphereMVC.DataAccess.Repository
{
    public class ScheduleEmployeeRepository : Repository<Schedule>, IScheduleEmployeeRepository
    {
        private ApplicationDbContext _db;
        public ScheduleEmployeeRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(Schedule obj)
        {
            _db.Schedules.Update(obj);
        }
    }
}
