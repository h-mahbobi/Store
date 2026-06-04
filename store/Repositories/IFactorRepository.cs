using System.Linq;

namespace store.Repositories
{
    public interface IFactorRepository
    {
        Factor Find(int factorId);
        void Add(Factor factor);
        void AddDetail(FactorDetails detail);
        IQueryable<FactorDetails> GetDetails(int factorId);
    }
}
