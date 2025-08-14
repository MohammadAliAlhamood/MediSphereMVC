namespace MediSphereMVC.DataAccess.Repository.IRepository
{
    public interface IAIAssistantRepository : IRepository<AIAssistant>
    {
        void Update(AIAssistant obj);
    }
}


 