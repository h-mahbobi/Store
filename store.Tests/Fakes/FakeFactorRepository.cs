using System.Collections.Generic;
using System.Linq;
using store.Repositories;

namespace store.Tests.Fakes
{
    public class FakeFactorRepository : IFactorRepository
    {
        private readonly List<Factor> _factors = new List<Factor>();
        private readonly List<FactorDetails> _details = new List<FactorDetails>();
        private int _nextFactorId = 1;

        public Factor Find(int factorId)
        {
            var factor = _factors.FirstOrDefault(f => f.FactorId == factorId);
            if (factor != null)
                factor.FactorDetails = _details.Where(d => d.FactorId == factorId).ToList();
            return factor;
        }

        public void Add(Factor factor)
        {
            factor.FactorId = _nextFactorId++;
            _factors.Add(factor);
        }

        public void AddDetail(FactorDetails detail)
        {
            _details.Add(detail);
        }

        public IQueryable<FactorDetails> GetDetails(int factorId)
        {
            return _details.Where(d => d.FactorId == factorId).AsQueryable();
        }
    }
}
