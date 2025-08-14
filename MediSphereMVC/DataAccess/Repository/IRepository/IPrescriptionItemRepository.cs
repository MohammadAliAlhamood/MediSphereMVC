namespace MediSphereMVC.DataAccess.Repository.IRepository
{
    public interface IPrescriptionItemRepository : IRepository<PrescriptionItem>
    {
        void Update(PrescriptionItem obj);
    }
}
