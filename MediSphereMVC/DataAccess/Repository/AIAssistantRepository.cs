namespace MediSphereMVC.DataAccess.Repository
{
    public class AIAssistantRepository : Repository<AIAssistant>, IAIAssistantRepository
    {
        private ApplicationDbContext _db;
        public AIAssistantRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(AIAssistant obj)
        {
            _db.AIAssistants.Update(obj);
        }
    }
}
