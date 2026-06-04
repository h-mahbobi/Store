using System;
using System.Linq;
using store.Repositories;
using store.ViewModels;

namespace store.Services
{
    public class CheckoutService
    {
        private readonly IFactorRepository _factors;
        private readonly IProductRepository _products;
        private readonly IUnitOfWork _unitOfWork;
        private readonly BasketService _basketService;

        public CheckoutService(
            IFactorRepository factors,
            IProductRepository products,
            IUnitOfWork unitOfWork,
            BasketService basketService)
        {
            _factors = factors;
            _products = products;
            _unitOfWork = unitOfWork;
            _basketService = basketService;
        }

        public int GetOrderTotal(int factorId)
        {
            return _factors.GetDetails(factorId)
                .Select(fd => fd.FinalPriceAfterTaxAndDiscount)
                .DefaultIfEmpty(0)
                .Sum();
        }

        public Factor CreateOrderFromBasket(VmBasket basket, int userId, string paymentType, string address)
        {
            var factor = new Factor
            {
                Address = address,
                InsertDate = DateTime.Now,
                UserId = userId,
                PaymentType = paymentType
            };

            _factors.Add(factor);
            _unitOfWork.SaveChanges();

            foreach (var item in basket.BasketItems)
            {
                var product = _products.Find(item.ProductId);
                _factors.AddDetail(new FactorDetails
                {
                    Count = item.Cnt,
                    FactorId = factor.FactorId,
                    ProductId = item.ProductId,
                    Price = item.Price,
                    FinalPrice = item.Price * item.Cnt,
                    FinalPriceAfterDiscount = item.PriceAfterDiscount * item.Cnt,
                    FinalPriceAfterTaxAndDiscount = item.PriceAfterTax * item.Cnt,
                    Tax = product.Tax,
                    Discount = product.Discount
                });
            }

            _unitOfWork.SaveChanges();
            return factor;
        }

        public void DecreaseInventory(Factor factor)
        {
            foreach (var item in factor.FactorDetails)
                item.Products.Amount -= item.Count;
        }

        public void FinalizeOrder(Factor factor)
        {
            DecreaseInventory(factor);
            if (_basketService.GetBasket() != null)
            {
                _unitOfWork.SaveChanges();
                _basketService.ClearBasket();
            }
        }
    }
}
