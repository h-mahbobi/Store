using Microsoft.VisualStudio.TestTools.UnitTesting;
using store.Services;

namespace store.Tests.Services
{
    [TestClass]
    public class ProductPricingTests
    {
        [TestMethod]
        public void CalculatePriceAfterDiscount_WithZeroDiscount_ReturnsOriginalPrice()
        {
            var result = ProductPricing.CalculatePriceAfterDiscount(100000, "0");
            Assert.AreEqual(100000, result);
        }

        [TestMethod]
        public void CalculatePriceAfterDiscount_WithPercentDiscount_AppliesCorrectly()
        {
            var result = ProductPricing.CalculatePriceAfterDiscount(100000, "10%");
            Assert.AreEqual(90000, result);
        }

        [TestMethod]
        public void CalculatePriceAfterDiscount_WithFixedDiscount_SubtractsAmount()
        {
            var result = ProductPricing.CalculatePriceAfterDiscount(100000, "5000");
            Assert.AreEqual(95000, result);
        }

        [TestMethod]
        public void CalculatePriceAfterTax_AppliesTaxOnDiscountedPrice()
        {
            var result = ProductPricing.CalculatePriceAfterTax(90000, 10);
            Assert.AreEqual(99000, result);
        }
    }
}
