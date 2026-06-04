using store.ViewModels;

namespace store.Services
{
    public interface IBasketSessionStore
    {
        VmBasket GetBasket();
        void SaveBasket(VmBasket basket);
        void ClearBasket();
        string GetBasketCount();
    }
}
