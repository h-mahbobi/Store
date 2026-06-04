using System.Linq;

namespace store.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly Ctx _db;

        public ProductRepository(Ctx db)
        {
            _db = db;
        }

        public Product GetById(int productId)
        {
            return _db.Products.FirstOrDefault(p => p.ProductId == productId);
        }

        public Product Find(int productId)
        {
            return _db.Products.Find(productId);
        }

        public IQueryable<Product> Query()
        {
            return _db.Products;
        }
    }
}
