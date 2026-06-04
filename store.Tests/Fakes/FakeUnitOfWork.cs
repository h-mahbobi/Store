using store.Repositories;

namespace store.Tests.Fakes
{
    public class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveChangesCallCount { get; private set; }

        public void SaveChanges()
        {
            SaveChangesCallCount++;
        }
    }
}
