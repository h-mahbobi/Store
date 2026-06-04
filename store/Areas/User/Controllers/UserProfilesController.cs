using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using store;

namespace store.Areas.User.Controllers
{
    [Authorize(Roles = "user")]
    public class UserProfilesController : Controller
    {
        private readonly Ctx db = new Ctx();

        public ActionResult Index()
        {
            int userId = Convert.ToInt32(Session["userid"]);
            var userProfile = db.UserProfiles.FirstOrDefault(a => a.UserId == userId);

            if (userProfile == null)
            {
                ViewBag.mode = "create";
                return View(new UserProfile());
            }

            userProfile.Address = CleanPlaceholder(userProfile.Address);
            userProfile.Province = CleanPlaceholder(userProfile.Province);
            userProfile.City = CleanPlaceholder(userProfile.City);
            userProfile.PostalCode = CleanPlaceholder(userProfile.PostalCode);

            return View(userProfile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(
            [Bind(Include = "UserProfileId,Address,Phone,Fname,Lname,Province,City,PostalCode")] UserProfile userProfile,
            string mode)
        {
            int userId = Convert.ToInt32(Session["userid"]);
            string req = Request.QueryString["erroradd"];

            if (!ModelState.IsValid)
                return Redirect("/User/UserProfiles/Index?error=true&erroradd=" + req);

            userProfile.UserId = userId;

            if (mode == "create")
            {
                if (db.UserProfiles.Any(p => p.UserId == userId))
                {
                    var existing = db.UserProfiles.First(p => p.UserId == userId);
                    userProfile.UserProfileId = existing.UserProfileId;
                    db.Entry(existing).CurrentValues.SetValues(userProfile);
                }
                else
                {
                    db.UserProfiles.Add(userProfile);
                }
            }
            else
            {
                var existing = db.UserProfiles.FirstOrDefault(p => p.UserId == userId);
                if (existing == null)
                {
                    db.UserProfiles.Add(userProfile);
                }
                else
                {
                    userProfile.UserProfileId = existing.UserProfileId;
                    db.Entry(existing).CurrentValues.SetValues(userProfile);
                }
            }

            db.SaveChanges();
            return Redirect("/User/UserProfiles/Index?Edit=true&erroradd=" + req);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }

        private static string CleanPlaceholder(string value)
        {
            return (value ?? "").Replace(".", "");
        }
    }
}
