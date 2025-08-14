namespace MediSphereMVC.DataAccess.Repository.IRepository
{
    public interface IMedicationRepository : IRepository<Medication>
    {
        void Update(Medication obj);
    }
}
