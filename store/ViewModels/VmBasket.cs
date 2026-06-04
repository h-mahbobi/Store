using System.Collections.Generic;

namespace store.ViewModels
{
    public class VmBasketItem
    {
        public int ProductId { get; set; }
        public int Price { get; set; }
        public int PriceAfterDiscount { get; set; }
        public int PriceAfterTax { get; set; }
        public int Cnt { get; set; }

        public static VmBasketItem FromProduct(Product product, int count)
        {
            return new VmBasketItem
            {
                ProductId = product.ProductId,
                Price = product.Price,
                PriceAfterDiscount = product.PriceAfterDiscount,
                PriceAfterTax = product.PriceAfterTax,
                Cnt = count
            };
        }
    }

    public class VmBasket
    {
        public List<VmBasketItem> BasketItems { get; set; } = new List<VmBasketItem>();

        public int FactorId { get; set; }
        public int FactorDate { get; set; }
        public int UserId { get; set; }

        public int FactorPrice
        {
            get
            {
                int total = 0;
                foreach (var item in BasketItems)
                    total += item.Price * item.Cnt;
                return total;
            }
        }

        public int FactorPriceAfterDiscount
        {
            get
            {
                int total = 0;
                foreach (var item in BasketItems)
                    total += item.PriceAfterDiscount * item.Cnt;
                return total;
            }
        }

        public int FactorPriceAfterDiscountAndTax
        {
            get
            {
                int total = 0;
                foreach (var item in BasketItems)
                    total += item.PriceAfterTax * item.Cnt;
                return total;
            }
        }
    }
}
