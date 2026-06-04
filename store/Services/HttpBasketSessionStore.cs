using System.Web;
using store.ViewModels;

namespace store.Services
{
    public class HttpBasketSessionStore : IBasketSessionStore
    {
        private const string BasketSessionKey = "basket";
        private const string BasketCountSessionKey = "basketcnt";

        public VmBasket GetBasket()
        {
            if (HttpContext.Current?.Session == null)
                return null;

            return HttpContext.Current.Session[BasketSessionKey] as VmBasket;
        }

        public void SaveBasket(VmBasket basket)
        {
            if (HttpContext.Current?.Session == null)
                return;

            HttpContext.Current.Session[BasketSessionKey] = basket;
            HttpContext.Current.Session[BasketCountSessionKey] = basket.BasketItems.Count;
        }

        public void ClearBasket()
        {
            if (HttpContext.Current?.Session == null)
                return;

            HttpContext.Current.Session[BasketSessionKey] = null;
            HttpContext.Current.Session[BasketCountSessionKey] = null;
        }

        public string GetBasketCount()
        {
            if (HttpContext.Current?.Session == null)
                return "0";

            return HttpContext.Current.Session[BasketCountSessionKey]?.ToString() ?? "0";
        }
    }
}
