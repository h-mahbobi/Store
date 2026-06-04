using System;
using System.Linq;
using System.Web.Mvc;
using CaptchaMvc.HtmlHelpers;
using store.Services;

namespace store.Controllers
{
    public class CmsController : StorefrontControllerBase
    {
        public CmsController(
            Ctx db,
            BasketService basketService,
            CategoryTreeService categoryTreeService,
            CheckoutService checkoutService)
            : base(db, basketService, categoryTreeService, checkoutService)
        {
        }

        public ActionResult Law() => View();

        public ActionResult slider() => PartialView(Db.Sliders.ToList());

        public ActionResult inFooter() =>
            PartialView(Db.GroupProducts.Where(a => a.InFooter && !a.DeleteFlag).ToList());

        public ActionResult NewsLetter() => PartialView();

        [HttpPost]
        public string NewsLetter(Models.NewsLeter nl) => SubscribeNewsletter(nl);

        public ActionResult NewsLetterIndex() => PartialView();

        [HttpPost]
        public string NewsLetterIndex(Models.NewsLeter nl) => SubscribeNewsletter(nl);

        public ActionResult comment() => PartialView();

        [HttpPost]
        public ActionResult comment(string title, int Rank = 0)
        {
            int productId = Convert.ToInt32(Session["productid"]);

            if (!this.IsCaptchaValid("Captcha is not valid"))
                return RedirectToAction("ProductDetail", "Catalog", new { id = productId, errorsign = true });

            if (Rank == 0 || string.IsNullOrEmpty(title))
                return RedirectToAction("ProductDetail", "Catalog", new { id = productId, errorComment = true });

            if (Session["userid"] == null)
                return Redirect("/Login");

            Db.Comments.Add(new Comment
            {
                UserId = Convert.ToInt32(Session["userid"]),
                ProductId = productId,
                Title = title,
                Rank = Rank
            });
            Db.SaveChanges();

            return RedirectToAction("ProductDetail", "Catalog", new { id = productId, CreateComment = true });
        }

        public ActionResult Contactus() => View(Db.Contacts.ToList());

        public ActionResult ContactFooter() => PartialView(Db.Contacts.ToList());

        public ActionResult Aboutus() => View(Db.abouts.FirstOrDefault());

        public ActionResult Regulation() => View(Db.regulations.FirstOrDefault());

        public ActionResult Laws() => PartialView(Db.Laws.FirstOrDefault());

        public ActionResult Howtowork() => View(Db.howtoworks.FirstOrDefault());

        public ActionResult Business() => View(Db.businesss.FirstOrDefault());

        private string SubscribeNewsletter(Models.NewsLeter nl)
        {
            nl.RegisterDate = DateTime.Now;
            if (!ModelState.IsValid)
                return "خطا";

            if (Db.newsLeter.Any(a => a.Email == nl.Email))
                return "تکراری";

            Db.newsLeter.Add(nl);
            Db.SaveChanges();
            return "موفق";
        }
    }
}
