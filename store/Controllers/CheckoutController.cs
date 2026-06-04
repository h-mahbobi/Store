using System;
using System.Web.Mvc;
using store.Configuration;
using store.Services;

namespace store.Controllers
{
    public class CheckoutController : StorefrontControllerBase
    {
        public CheckoutController(
            Ctx db,
            BasketService basketService,
            CategoryTreeService categoryTreeService,
            CheckoutService checkoutService)
            : base(db, basketService, categoryTreeService, checkoutService)
        {
        }

        public ActionResult Bank()
        {
            return View();
        }

        public ActionResult Payment(int? id)
        {
            Session["factorid"] = null;
            var factor = Db.Factor.Find(id);
            ViewBag.fid = id;
            int totalPrice = CheckoutService.GetOrderTotal(factor.FactorId);

            if (factor.PaymentType == "پرداخت در محل")
            {
                ViewBag.Status = "101";
                factor.Status = "در حال بررسی";
                CheckoutService.FinalizeOrder(factor);
            }
            else if (!string.IsNullOrEmpty(Request.QueryString["Status"]) &&
                     !string.IsNullOrEmpty(Request.QueryString["Authority"]))
            {
                if (Request.QueryString["Status"].Equals("OK"))
                {
                    System.Net.ServicePointManager.Expect100Continue = false;
                    var zp = new ServiceReference2.PaymentGatewayImplementationServicePortTypeClient();
                    long refId;
                    int status = zp.PaymentVerification(
                        StoreSettings.ZarinPalMerchantCode,
                        Request.QueryString["Authority"],
                        totalPrice,
                        out refId);

                    if (status == 100)
                    {
                        factor.RefId = refId.ToString();
                        factor.TrackingCode = Request.QueryString["Authority"];
                        factor.PaymentDate = DateTime.Now;
                        factor.Status = "درحال بررسی";
                        CheckoutService.FinalizeOrder(factor);
                    }

                    ViewBag.Status = status;
                }
                else
                {
                    ViewBag.error = "Status Not Ok";
                }
            }
            else
            {
                ViewBag.error = "invalid";
            }

            return View(factor);
        }
    }
}
