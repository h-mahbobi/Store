using System.Linq;

namespace store.Repositories
{
    public interface IProductRepository
    {
        Product GetById(int productId);
        Product Find(int productId);
        IQueryable<Product> Query();
    }
}
