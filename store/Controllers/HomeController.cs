using System.Linq;
using System.Web.Mvc;
using store.Services;
using store.ViewModels;

namespace store.Controllers
{
    public class HomeController : StorefrontControllerBase
    {
        public HomeController(
            Ctx db,
            BasketService basketService,
            CategoryTreeService categoryTreeService,
            CheckoutService checkoutService)
            : base(db, basketService, categoryTreeService, checkoutService)
        {
        }

        public ActionResult Index(string title)
        {
            if (Session["newsletter"] == null)
                Session["newsletter"] = "1";
            else
                Session["newsletter"] = "2";

            var model = new Index
            {
                NewProducts = Db.Products.OrderByDescending(a => a.ProductId).Where(b => !b.DeleteFlag).Take(8).ToList(),
                Incredible = Db.Products.Where(a => a.Incredible > 0 && !a.DeleteFlag).Take(9).ToList()
            };

            ViewBag.gold = Db.Products
                .OrderByDescending(a => a.ProductId)
                .FirstOrDefault(a => a.Incredible > 0 && a.Gold && !a.DeleteFlag);

            return View(model);
        }
    }
}
