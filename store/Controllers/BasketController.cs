using System;
using System.Linq;
using System.Web.Mvc;
using store.Configuration;
using store.Services;

namespace store.Controllers
{
    public class BasketController : StorefrontControllerBase
    {
        public BasketController(
            Ctx db,
            BasketService basketService,
            CategoryTreeService categoryTreeService,
            CheckoutService checkoutService)
            : base(db, basketService, categoryTreeService, checkoutService)
        {
        }

        public ActionResult Basket()
        {
            var basket = BasketService.GetBasket();
            if (basket != null)
                return View(basket);

            ViewBag.empty = true;
            return View();
        }

        public string GetBasketCount()
        {
            return BasketService.GetBasketCount();
        }

        [HttpPost]
        public ActionResult BasketList(string addValue, string paymentType, int currentValue = 0, int id = 0)
        {
            if (addValue != null)
            {
                int calcResult = BasketService.UpdateBasketItem(id, addValue, currentValue);
                ViewBag.calcresult = id + "," + calcResult;
                return PartialView(BasketService.GetBasket());
            }

            var basket = BasketService.GetBasket();
            if (basket == null || basket.BasketItems.Count == 0)
            {
                BasketService.ClearBasket();
                return RedirectPermanent("~/Basket/Basket");
            }

            if (Session["userid"] == null)
                return RedirectPermanent("~/Login/Basket");

            var userId = Convert.ToInt32(Session["userid"]);
            var profile = Db.UserProfiles.FirstOrDefault(a => a.UserId == userId);
            if (profile == null || profile.Address.Replace(".", "").Trim() == "")
                return RedirectPermanent("~/user/UserProfiles/index?erroradd=true");

            if (Session["factorid"] == null)
            {
                var factor = CheckoutService.CreateOrderFromBasket(basket, userId, paymentType, profile.Address);
                Session["factorid"] = factor.FactorId;
            }

            if (paymentType == "پرداخت اینترنتی")
            {
                var factorId = Convert.ToInt32(Session["factorid"]);
                RedirectToPaymentGateway(CheckoutService.GetOrderTotal(factorId), factorId);
                return PartialView(BasketService.GetBasket());
            }

            return RedirectToAction("Payment", "Checkout", new { id = Session["factorid"] });
        }

        private void RedirectToPaymentGateway(int price, int factorId)
        {
            System.Net.ServicePointManager.Expect100Continue = false;
            var zp = new ServiceReference2.PaymentGatewayImplementationServicePortTypeClient();
            string authority;

            int status = zp.PaymentRequest(
                StoreSettings.ZarinPalMerchantCode,
                price,
                "تست درگاه زرین پال در تاپ لرن",
                "Iman@Madaeny.com",
                "09124140939",
                StoreSettings.PaymentCallbackUrl(factorId),
                out authority);

            if (status == 100)
                Response.Redirect(StoreSettings.ZarinPalSandboxPayUrl + authority);
            else
                ViewBag.Error = "Error : " + status;
        }
    }
}
