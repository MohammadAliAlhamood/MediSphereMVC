namespace MediSphereMVC.DataAccess.Repository.IRepository
{
    public interface IAttendanceRepository : IRepository<Attendance>
    {
        void Update(Attendance obj);
    }
}
