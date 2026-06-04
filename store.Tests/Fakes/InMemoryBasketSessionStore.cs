using System.Collections.Generic;
using System.Linq;
using store.Repositories;
using store.ViewModels;

namespace store.Tests.Fakes
{
    public class InMemoryBasketSessionStore : store.Services.IBasketSessionStore
    {
        private VmBasket _basket;
        private string _count = "0";

        public VmBasket GetBasket() => _basket;

        public void SaveBasket(VmBasket basket)
        {
            _basket = basket;
            _count = basket.BasketItems.Count.ToString();
        }

        public void ClearBasket()
        {
            _basket = null;
            _count = "0";
        }

        public string GetBasketCount() => _count;
    }
}
