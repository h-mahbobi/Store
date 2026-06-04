using System.Collections.Generic;
using System.Linq;
using store.Repositories;

namespace store.Tests.Fakes
{
    public class FakeProductRepository : IProductRepository
    {
        private readonly Dictionary<int, Product> _products = new Dictionary<int, Product>();

        public void Add(Product product)
        {
            _products[product.ProductId] = product;
        }

        public Product GetById(int productId)
        {
            Product product;
            _products.TryGetValue(productId, out product);
            return product;
        }

        public Product Find(int productId)
        {
            return GetById(productId);
        }

        public IQueryable<Product> Query()
        {
            return _products.Values.AsQueryable();
        }
    }
}
