using System.Linq;
using store.Repositories;
using store.ViewModels;

namespace store.Services
{
    public class BasketService
    {
        private readonly IProductRepository _products;
        private readonly IBasketSessionStore _sessionStore;

        public BasketService(IProductRepository products, IBasketSessionStore sessionStore)
        {
            _products = products;
            _sessionStore = sessionStore;
        }

        public VmBasket GetBasket()
        {
            return _sessionStore.GetBasket();
        }

        public string GetBasketCount()
        {
            return _sessionStore.GetBasketCount();
        }

        /// <summary>
        /// Returns: 0 = success, 1 = exceeds stock, -1 = cannot decrease below 1
        /// </summary>
        public int UpdateBasketItem(int productId, string addValue, int currentValue)
        {
            var product = _products.GetById(productId);
            if (product == null)
                return 0;

            var basket = GetBasket() ?? new VmBasket();

            if (addValue != null && addValue.Contains("remove"))
            {
                var item = basket.BasketItems.FirstOrDefault(i => i.ProductId == productId);
                if (item != null)
                    basket.BasketItems.Remove(item);

                _sessionStore.SaveBasket(basket);
                return 0;
            }

            var quantityChange = 1;
            if (addValue != null && addValue.Contains("min"))
            {
                if (currentValue <= 1)
                    return -1;

                quantityChange = -1;
            }

            var existingItem = basket.BasketItems.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                if (existingItem.Cnt + quantityChange > product.Amount)
                    return 1;

                existingItem.Cnt += quantityChange;
            }
            else
            {
                basket.BasketItems.Add(VmBasketItem.FromProduct(product, quantityChange));
            }

            _sessionStore.SaveBasket(basket);
            return 0;
        }

        public void ClearBasket()
        {
            _sessionStore.ClearBasket();
        }
    }
}
