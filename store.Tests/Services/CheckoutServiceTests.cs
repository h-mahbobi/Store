using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using store.Services;
using store.Tests.Fakes;
using store.ViewModels;

namespace store.Tests.Services
{
    [TestClass]
    public class CheckoutServiceTests
    {
        [TestMethod]
        public void GetOrderTotal_SumsFactorDetails()
        {
            var factors = new FakeFactorRepository();
            factors.Add(new Factor { FactorId = 0 });
            factors.AddDetail(new FactorDetails { FactorId = 1, FinalPriceAfterTaxAndDiscount = 50000 });
            factors.AddDetail(new FactorDetails { FactorId = 1, FinalPriceAfterTaxAndDiscount = 30000 });

            var service = CreateService(factors, new FakeProductRepository(), new FakeUnitOfWork());

            Assert.AreEqual(80000, service.GetOrderTotal(1));
        }

        [TestMethod]
        public void CreateOrderFromBasket_PersistsFactorAndDetails()
        {
            var products = new FakeProductRepository();
            products.Add(new Product { ProductId = 10, Tax = 9, Discount = "0", Price = 20000 });

            var factors = new FakeFactorRepository();
            var unitOfWork = new FakeUnitOfWork();
            var sessionStore = new InMemoryBasketSessionStore();
            var basketService = new BasketService(products, sessionStore);
            var service = new CheckoutService(factors, products, unitOfWork, basketService);

            var basket = new VmBasket();
            basket.BasketItems.Add(VmBasketItem.FromProduct(products.Find(10), 2));

            var factor = service.CreateOrderFromBasket(basket, 7, "پرداخت در محل", "Tehran");

            Assert.AreEqual(7, factor.UserId);
            Assert.AreEqual(2, unitOfWork.SaveChangesCallCount);
            Assert.AreEqual(1, factors.GetDetails(factor.FactorId).Count());
            Assert.AreEqual(2, factors.GetDetails(factor.FactorId).First().Count);
        }

        private static CheckoutService CreateService(
            FakeFactorRepository factors,
            FakeProductRepository products,
            FakeUnitOfWork unitOfWork)
        {
            var sessionStore = new InMemoryBasketSessionStore();
            var basketService = new BasketService(products, sessionStore);
            return new CheckoutService(factors, products, unitOfWork, basketService);
        }
    }
}
