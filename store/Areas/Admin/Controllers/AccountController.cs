using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace store.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    public class AccountController : Controller
    {
        store.Ctx db = new Ctx();
        // GET: UserPanel/Account
        public ActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ChangePassword(store.ViewModels.ChangePasswordViewModel change)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.Single(u => u.Email == User.Identity.Name);
                string OldPasswordHash = FormsAuthentication.HashPasswordForStoringInConfigFile(change.OldPassword, "MD5");
                if (user.Password == OldPasswordHash)
                {
                    string hashNewPassword = FormsAuthentication.HashPasswordForStoringInConfigFile(change.Password, "MD5");
                    user.Password = hashNewPassword;
                    db.SaveChanges();
                    return Redirect("/Admin/Account/ChangePassword?Edit=true");
                }
                else
                {
                    ModelState.AddModelError("OldPassword", "کلمه عبور فعلی درست نمی باشد");
                    return Redirect("/Admin/Account/ChangePassword?error=true");
                }
            }
            return View();
        }

    }
}