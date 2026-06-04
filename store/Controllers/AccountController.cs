using reCAPTCHA.MVC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using CaptchaMvc.HtmlHelpers;
using store.Configuration;


namespace store.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account

        Ctx db = new Ctx();
        [Route("Register")]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Register")]
        //[CaptchaValidator]
        public ActionResult Register(ViewModels.RegisterViewModel register)
        {
            if (ModelState.IsValid)
            {
                if (this.IsCaptchaValid("Captcha is not valid"))
                {


                    if (!db.Users.Any(u => u.Email == register.Email.Trim().ToLower()))
                    {
                        Users user = new Users()
                        {

                            Email = register.Email.Trim().ToLower(),
                            Password = FormsAuthentication.HashPasswordForStoringInConfigFile(register.Password, "MD5"),
                            ActiveCode = Guid.NewGuid().ToString(),
                            IsActive = true,
                            RegisterDate = DateTime.Now,
                            RoleId = 2,
                            //UserName = register.Email,
                            // Name = register.Name

                        };
                        db.Users.Add(user);
                        db.SaveChanges();

                        UserProfile up = new UserProfile()
                        {

                            Fname=register.Fname,
                            Lname=register.Lname,
                            UserId=user.UserId,
                            Phone = register.Phone,

                            Address =".",
                            City=".",
                            PostalCode=".",
                            Province="."
                            
                        };

               

                        db.UserProfiles.Add(up);
                        db.SaveChanges();

                        return View("Success", user);
                    }
                    else
                    {
                        ModelState.AddModelError("Email", "ایمیل وارد شده تکراری است");
                    }

                }
                else
                {
                    ViewBag.Message2 = string.Format("امضای صفحه به درستی وارد نشده است");
                    ViewBag.icon = "warning";
                }

            }
            return View(register);
        }

        [Route("Login/{ReturnUrl}")]
        public ActionResult Login(string ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            return View();
        }
        [Route("Login")]
        public ActionResult Login()
        {

            return View();
        }
        [Route("Login")]
        [Route("Login/{id}")]
        [HttpPost]
        public ActionResult Login(ViewModels.LoginViewModel login)
        {

            if (ModelState.IsValid)
            {
                if (this.IsCaptchaValid("Captcha is not valid"))
                {


                    string hashPassword = FormsAuthentication.HashPasswordForStoringInConfigFile(login.Password, "MD5");


                    var user = db.Users.SingleOrDefault(u => u.Email == login.Email && u.Password == hashPassword);
                    if (user != null)
                    {
                        if (user.IsActive)
                        {
                            Session["userid"] = user.UserId;
                            if (user.RoleId == 1)
                            {
                                login.ReturnUrl = "~/Admin/Users/Index";
                            }
                            else
                            {
                                login.ReturnUrl = NormalizeReturnUrl(login.ReturnUrl);
                            }
                            FormsAuthentication.SetAuthCookie(user.Email, login.RememberMe);
                            Session["userid"] = user.UserId;
                            return Redirect(login.ReturnUrl);
                        }
                        else
                        {
                            ModelState.AddModelError("Email", "حساب کاربری شما فعال نشده است");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("Email", "نام کاربری یا رمز عبور صحیح نمی باشد");
                    }

                }

                else
                {
                    ViewBag.ErrMessage = string.Format("امضای صفحه به درستی وارد نشده است");
                    ViewBag.icon = "warning";
                }



            }

            return View(login);
        }

        public ActionResult ActiveUser(string id)
        {
            var user = db.Users.SingleOrDefault(u => u.ActiveCode == id);
            if (user == null)
            {
                return HttpNotFound();
            }
            user.IsActive = true;
            user.ActiveCode = Guid.NewGuid().ToString();
            db.SaveChanges();
            ViewBag.UserName = user.Email;
            return View();
        }

        [HttpGet]
        [Route("LogOff")]
        public ActionResult LogOff()
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }

        [Route("ForgotPassword")]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [Route("ForgotPassword")]
        [HttpPost]
        public ActionResult ForgotPassword(ViewModels.ForgotPasswordViewModel forgot)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.SingleOrDefault(u => u.Email == forgot.Email);
                if (user != null)
                {
                    if (user.IsActive)
                    {
                        string bodyEmail = PartialToStringClass.RenderPartialView("ManageEmails", "RecoveryPassword", user);
                        SendEmail.MailSender(user.Email, StoreSettings.SmtpReplyAddress, StoreSettings.SmtpPassword, "بازیابی کلمه عبور", "بازیابی کلمه عبور", bodyEmail);
                        return View("successForgotPassword", user);
                    }
                    else
                    {
                        ModelState.AddModelError("Email", "حساب کاربری شما فعال نیست ");
                    }
                }
                else
                {
                    ModelState.AddModelError("Email", "کاربری یافت نشد ");
                }
            }
            return View();
        }

        public ActionResult RecoveryPassword(string id)
        {

            return View();
        }
        [HttpPost]
        public ActionResult RecoveryPassword(string id, ViewModels.RecoveryPasswordViewModel recovery)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.SingleOrDefault(u => u.ActiveCode == id);
                if (user == null)
                {
                    return HttpNotFound();
                }

                user.Password = FormsAuthentication.HashPasswordForStoringInConfigFile(recovery.Password, "MD5");
                user.ActiveCode = Guid.NewGuid().ToString();
                db.SaveChanges();
                return Redirect("/Login?recovery=true");
            }

            return View();
        }

        private static string NormalizeReturnUrl(string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(returnUrl))
                return "~/User/UserProfiles/Index";

            if (returnUrl.StartsWith("~/") || returnUrl.StartsWith("/"))
                return returnUrl;

            switch (returnUrl.ToLowerInvariant())
            {
                case "basket":
                    return "~/Basket/Basket";
                default:
                    return "~/" + returnUrl.TrimStart('/');
            }
        }
    }
}