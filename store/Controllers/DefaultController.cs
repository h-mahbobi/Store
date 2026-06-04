using System;
using System.Web.Mvc;

namespace store.Controllers
{
    /// <summary>
    /// Legacy URL compatibility — delegates to split storefront controllers.
    /// Existing links like /Default/Basket continue to work.
    /// </summary>
    [Utilities.Loger]
    public class DefaultController : Controller
    {
        private ActionResult Delegate<TController>(Func<TController, ActionResult> action)
            where TController : Controller
        {
            var controller = (TController)DependencyResolver.Current.GetService(typeof(TController));
            if (controller == null)
                throw new InvalidOperationException("Controller not registered: " + typeof(TController).Name);

            controller.ControllerContext = ControllerContext;
            return action(controller);
        }

        private TController Resolve<TController>() where TController : Controller
        {
            var controller = (TController)DependencyResolver.Current.GetService(typeof(TController));
            controller.ControllerContext = ControllerContext;
            return controller;
        }

        public ActionResult Index(string title) => Delegate<HomeController>(c => c.Index(title));

        public ActionResult Search(string title) => Delegate<CatalogController>(c => c.Search(title));

        [HttpPost]
        public ActionResult SearchList(string title, int? isamount, int? isoff, string price = "0;999999999", int pageId = 1) =>
            Delegate<CatalogController>(c => c.SearchList(title, isamount, isoff, price, pageId));

        public ActionResult AddFavorite(int id) => Delegate<CatalogController>(c => c.AddFavorite(id));

        public ActionResult TopIntrested() => Delegate<CatalogController>(c => c.TopIntrested());

        public ActionResult Favorite() => Delegate<CatalogController>(c => c.Favorite());

        public ActionResult Compare(int? id) => Delegate<CatalogController>(c => c.Compare(id));

        public ActionResult CompareList(int id) => Delegate<CatalogController>(c => c.CompareList(id));

        public ActionResult DeleteCompare(int id) => Delegate<CatalogController>(c => c.DeleteCompare(id));

        public ActionResult GroupList() => Delegate<CatalogController>(c => c.GroupList());

        public ActionResult GroupImageIndex() => Delegate<CatalogController>(c => c.GroupImageIndex());

        [HttpPost]
        public ActionResult ProductList(int? id, string title = "", string isamount = "", string isoff = "", string price = "0;999999999", string order = "", int pageid = 1) =>
            Delegate<CatalogController>(c => c.ProductList(id, title, isamount, isoff, price, order, pageid));

        [HttpPost]
        public ActionResult ProductList2(int? id) => Delegate<CatalogController>(c => c.ProductList2(id));

        public string GetMaxPrice() => Resolve<CatalogController>().GetMaxPrice();

        public ActionResult Products(int? id) => Delegate<CatalogController>(c => c.Products(id));

        public ActionResult ProductDetail(int? id) => Delegate<CatalogController>(c => c.ProductDetail(id));

        [HttpPost]
        public ActionResult ProductDetail(int id, int? cnt) => Delegate<CatalogController>(c => c.ProductDetail(id, cnt));

        public string ProductRequest(int id) => Resolve<CatalogController>().ProductRequest(id);

        public ActionResult RelatedProduct() => Delegate<CatalogController>(c => c.RelatedProduct());

        public ActionResult Popular() => Delegate<CatalogController>(c => c.Popular());

        public ActionResult Basket() => Delegate<BasketController>(c => c.Basket());

        public string GetBasketCount() => Resolve<BasketController>().GetBasketCount();

        [HttpPost]
        public ActionResult BasketList(string addValue, string paymentType, int currentValue = 0, int id = 0) =>
            Delegate<BasketController>(c => c.BasketList(addValue, paymentType, currentValue, id));

        public ActionResult Bank() => Delegate<CheckoutController>(c => c.Bank());

        public ActionResult Payment(int? id) => Delegate<CheckoutController>(c => c.Payment(id));

        public ActionResult Law() => Delegate<CmsController>(c => c.Law());

        public ActionResult slider() => Delegate<CmsController>(c => c.slider());

        public ActionResult inFooter() => Delegate<CmsController>(c => c.inFooter());

        public ActionResult NewsLetter() => Delegate<CmsController>(c => c.NewsLetter());

        [HttpPost]
        public string NewsLetter(Models.NewsLeter nl) => Resolve<CmsController>().NewsLetter(nl);

        public ActionResult NewsLetterIndex() => Delegate<CmsController>(c => c.NewsLetterIndex());

        [HttpPost]
        public string NewsLetterIndex(Models.NewsLeter nl) => Resolve<CmsController>().NewsLetterIndex(nl);

        public ActionResult comment() => Delegate<CmsController>(c => c.comment());

        [HttpPost]
        public ActionResult comment(string title, int Rank = 0) => Delegate<CmsController>(c => c.comment(title, Rank));

        public ActionResult Contactus() => Delegate<CmsController>(c => c.Contactus());

        public ActionResult ContactFooter() => Delegate<CmsController>(c => c.ContactFooter());

        public ActionResult Aboutus() => Delegate<CmsController>(c => c.Aboutus());

        public ActionResult Regulation() => Delegate<CmsController>(c => c.Regulation());

        public ActionResult Laws() => Delegate<CmsController>(c => c.Laws());

        public ActionResult Howtowork() => Delegate<CmsController>(c => c.Howtowork());

        public ActionResult Business() => Delegate<CmsController>(c => c.Business());
    }
}
