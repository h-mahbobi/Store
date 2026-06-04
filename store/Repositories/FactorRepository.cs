using System.Linq;

namespace store.Repositories
{
    public class FactorRepository : IFactorRepository
    {
        private readonly Ctx _db;

        public FactorRepository(Ctx db)
        {
            _db = db;
        }

        public Factor Find(int factorId)
        {
            return _db.Factor.Find(factorId);
        }

        public void Add(Factor factor)
        {
            _db.Factor.Add(factor);
        }

        public void AddDetail(FactorDetails detail)
        {
            _db.FactorDetails.Add(detail);
        }

        public IQueryable<FactorDetails> GetDetails(int factorId)
        {
            return _db.FactorDetails.Where(fd => fd.FactorId == factorId);
        }
    }
}
