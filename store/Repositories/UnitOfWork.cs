namespace store.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Ctx _db;

        public UnitOfWork(Ctx db)
        {
            _db = db;
        }

        public void SaveChanges()
        {
            _db.SaveChanges();
        }
    }
}
