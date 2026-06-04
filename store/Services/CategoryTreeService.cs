using System.Collections.Generic;
using System.Linq;
using store.Repositories;

namespace store.Services
{
    public class CategoryTreeService
    {
        private readonly IGroupProductRepository _groups;
        private readonly IProductRepository _products;

        public CategoryTreeService(IGroupProductRepository groups, IProductRepository products)
        {
            _groups = groups;
            _products = products;
        }

        public List<string> GetCategoryBreadcrumb(int? categoryId)
        {
            var breadcrumb = new List<string>();
            if (categoryId == null || categoryId == 0)
                return breadcrumb;

            var currentId = categoryId;
            while (currentId.HasValue && currentId != 0)
            {
                breadcrumb.Add(currentId.Value.ToString());
                var parentId = _groups.GetParentId(currentId);

                if (parentId == 0)
                    break;

                currentId = parentId;
            }

            return breadcrumb;
        }

        public List<GroupProduct> GetDescendantCategories(int? parentId, bool excludeDeleted = true)
        {
            var descendants = new List<GroupProduct>();
            var query = _groups.Query().Where(g => g.ParentId == parentId);

            if (excludeDeleted)
                query = query.Where(g => !g.DeleteFlag);

            var directChildren = query.ToList();
            descendants.AddRange(directChildren);

            foreach (var child in directChildren)
                descendants.AddRange(GetDescendantCategories(child.GroupProductId, excludeDeleted));

            return descendants;
        }

        public List<Product> GetProductsInCategoryTree(int? categoryId, bool excludeDeleted = true)
        {
            var products = new List<Product>();
            var descendants = GetDescendantCategories(categoryId, excludeDeleted);

            foreach (var category in descendants)
            {
                var categoryProducts = _products.Query()
                    .Where(p => p.GroupProductId == category.GroupProductId);

                if (excludeDeleted)
                    categoryProducts = categoryProducts.Where(p => !p.DeleteFlag);

                products.AddRange(categoryProducts.ToList());
            }

            var directProducts = _products.Query().Where(p => p.GroupProductId == categoryId);
            if (excludeDeleted)
                directProducts = directProducts.Where(p => !p.DeleteFlag);

            products.AddRange(directProducts.ToList());
            return products;
        }
    }
}
