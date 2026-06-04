using Microsoft.VisualStudio.TestTools.UnitTesting;
using store.Services;
using store.Tests.Fakes;

namespace store.Tests.Services
{
    [TestClass]
    public class BasketServiceTests
    {
        private FakeProductRepository _products;
        private InMemoryBasketSessionStore _sessionStore;
        private BasketService _service;

        [TestInitialize]
        public void Setup()
        {
            _products = new FakeProductRepository();
            _sessionStore = new InMemoryBasketSessionStore();
            _service = new BasketService(_products, _sessionStore);

            _products.Add(new Product
            {
                ProductId = 1,
                Price = 100000,
                Discount = "0",
                Tax = 0,
                Amount = 5
            });
        }

        [TestMethod]
        public void UpdateBasketItem_AddNewProduct_IncreasesBasketCount()
        {
            var result = _service.UpdateBasketItem(1, null, 0);

            Assert.AreEqual(0, result);
            Assert.AreEqual("1", _service.GetBasketCount());
            Assert.AreEqual(1, _service.GetBasket().BasketItems[0].Cnt);
            Assert.AreEqual(100000, _service.GetBasket().BasketItems[0].Price);
        }

        [TestMethod]
        public void UpdateBasketItem_ExceedsStock_ReturnsOne()
        {
            _service.UpdateBasketItem(1, null, 0);
            _service.UpdateBasketItem(1, null, 0);
            _service.UpdateBasketItem(1, null, 0);
            _service.UpdateBasketItem(1, null, 0);
            _service.UpdateBasketItem(1, null, 0);

            var result = _service.UpdateBasketItem(1, null, 0);

            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateBasketItem_RemoveItem_EmptiesBasket()
        {
            _service.UpdateBasketItem(1, null, 0);
            var result = _service.UpdateBasketItem(1, "remove", 0);

            Assert.AreEqual(0, result);
            Assert.AreEqual("0", _service.GetBasketCount());
        }

        [TestMethod]
        public void UpdateBasketItem_DecreaseBelowOne_ReturnsMinusOne()
        {
            _service.UpdateBasketItem(1, null, 0);
            var result = _service.UpdateBasketItem(1, "min", 1);

            Assert.AreEqual(-1, result);
        }
    }
}
