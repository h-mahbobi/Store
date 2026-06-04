using System.Linq;

namespace store.Repositories
{
    public interface IGroupProductRepository
    {
        IQueryable<GroupProduct> Query();
        int? GetParentId(int? categoryId);
    }
}
