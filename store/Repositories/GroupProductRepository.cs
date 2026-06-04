using System.Linq;

namespace store.Repositories
{
    public class GroupProductRepository : IGroupProductRepository
    {
        private readonly Ctx _db;

        public GroupProductRepository(Ctx db)
        {
            _db = db;
        }

        public IQueryable<GroupProduct> Query()
        {
            return _db.GroupProducts;
        }

        public int? GetParentId(int? categoryId)
        {
            if (categoryId == null)
                return null;

            return _db.GroupProducts
                .Where(g => g.GroupProductId == categoryId)
                .Select(g => g.ParentId)
                .SingleOrDefault();
        }
    }
}
