using System.Web.Mvc;
using store.Repositories;
using store.Services;

namespace store.Infrastructure
{
    public static class DependencyConfig
    {
        public static void Register()
        {
            var resolver = new StoreDependencyResolver();

            resolver.RegisterPerRequest<Ctx>(() => new Ctx());
            resolver.RegisterPerRequest<IUnitOfWork>(() => new UnitOfWork((Ctx)DependencyResolver.Current.GetService(typeof(Ctx))));
            resolver.RegisterPerRequest<IProductRepository>(() => new ProductRepository((Ctx)DependencyResolver.Current.GetService(typeof(Ctx))));
            resolver.RegisterPerRequest<IFactorRepository>(() => new FactorRepository((Ctx)DependencyResolver.Current.GetService(typeof(Ctx))));
            resolver.RegisterPerRequest<IGroupProductRepository>(() => new GroupProductRepository((Ctx)DependencyResolver.Current.GetService(typeof(Ctx))));

            resolver.RegisterSingleton<IBasketSessionStore>(() => new HttpBasketSessionStore());

            resolver.RegisterPerRequest<BasketService>(() => new BasketService(
                (IProductRepository)DependencyResolver.Current.GetService(typeof(IProductRepository)),
                (IBasketSessionStore)DependencyResolver.Current.GetService(typeof(IBasketSessionStore))));

            resolver.RegisterPerRequest<CategoryTreeService>(() => new CategoryTreeService(
                (IGroupProductRepository)DependencyResolver.Current.GetService(typeof(IGroupProductRepository)),
                (IProductRepository)DependencyResolver.Current.GetService(typeof(IProductRepository))));

            resolver.RegisterPerRequest<CheckoutService>(() => new CheckoutService(
                (IFactorRepository)DependencyResolver.Current.GetService(typeof(IFactorRepository)),
                (IProductRepository)DependencyResolver.Current.GetService(typeof(IProductRepository)),
                (IUnitOfWork)DependencyResolver.Current.GetService(typeof(IUnitOfWork)),
                (BasketService)DependencyResolver.Current.GetService(typeof(BasketService))));

            DependencyResolver.SetResolver(resolver);
        }
    }
}
