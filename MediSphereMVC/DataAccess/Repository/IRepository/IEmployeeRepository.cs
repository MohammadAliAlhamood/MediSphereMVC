namespace MediSphereMVC.DataAccess.Repository.IRepository
{
    public interface IEmployeeRepository : IRepository <Employee>
    {
        void Update(Employee obj);

    }
}
