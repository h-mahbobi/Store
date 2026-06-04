using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace store.Areas.User.Controllers
{
    [Authorize(Roles = "user")]
    public class DefaultController : Controller
    {
        private Ctx db = new Ctx();
        public ActionResult Factors()
        {
            if(Session["userid"]==null)
            {
                Response.Redirect("/Login");
            }
            int userid = Convert.ToInt32(Session["userid"]);
            var x =db.Factor.OrderByDescending(a=>a.FactorId).Where(a => a.UserId == userid && a.Status!=null).ToList();
            return View(x);
        }
        public ActionResult Factor(int id)
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("/Login");
            }
            int userid = Convert.ToInt32(Session["userid"]);
            var x = db.Factor.Where(a => a.UserId == userid && a.FactorId==id).FirstOrDefault();
            return View(x);
        }
    }
}