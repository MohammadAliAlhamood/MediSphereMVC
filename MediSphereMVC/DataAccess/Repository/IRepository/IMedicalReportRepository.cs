namespace MediSphereMVC.DataAccess.Repository.IRepository
{
    public interface IMedicalReportRepository : IRepository<MedicalReport>
    {
        void Update(MedicalReport obj);
    }
}
