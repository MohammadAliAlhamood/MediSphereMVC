namespace MediSphereMVC.DataAccess.Repository.IRepository
{
    public interface IShiftRepository : IRepository<Shift>
    {
        void Update(Shift obj);
    }
}
