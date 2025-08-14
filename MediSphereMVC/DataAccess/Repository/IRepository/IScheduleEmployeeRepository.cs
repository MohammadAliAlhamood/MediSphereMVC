namespace MediSphereMVC.DataAccess.Repository.IRepository
{
    public interface IScheduleEmployeeRepository : IRepository<Schedule>
    {
        void Update(Schedule obj);
    }
}
