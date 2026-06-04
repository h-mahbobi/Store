using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using store;

namespace store.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    public class FeaturesController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/Features
        public ActionResult Index(int id)
        {
            var productid = db.Products.Find(id);
            var groupid = db.GroupProducts.Where(a => a.GroupProductId == productid.GroupProductId).SingleOrDefault();
            ViewBag.groupid = groupid.GroupProductId;
            ViewBag.id = id;
           
            var feachers = db.Features.Include(f => f.Product);
            return View(feachers.Where(a => a.ProductId == id).ToList());
        }

        // GET: Admin/Features/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Feature feature = db.Features.Find(id);
            if (feature == null)
            {
                return HttpNotFound();
            }
            return View(feature);
        }

        // GET: Admin/Features/Create
        public ActionResult Create(int? id)
        {
            ViewBag.id = id;
            ViewBag.titleProduct = db.Products.Find(id).Title;
          
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title");
            return View();
        }

        // POST: Admin/Features/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "FeatureId,Title,Desc,ProductId")] Feature feature,int id)
        {
            feature.ProductId = id;
            if (ModelState.IsValid)
            {
                db.Features.Add(feature);
                db.SaveChanges();
                return Redirect("/Admin/Features/Index/" + feature.ProductId + "?create=true");
            }

            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title", feature.ProductId);
            return Redirect("/Admin/Features/Index/" + feature.ProductId + "?error=true");
        }

        // GET: Admin/Features/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Feature feature = db.Features.Find(id);
            if (feature == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title", feature.ProductId);
            return View(feature);
        }

        // POST: Admin/Features/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "FeatureId,Title,Desc,ProductId")] Feature feature)
        {
            if (ModelState.IsValid)
            {
                db.Entry(feature).State = EntityState.Modified;
                db.SaveChanges();
                return Redirect("/Admin/Features/Index/" + feature.ProductId + "?edit=true");
            }
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title", feature.ProductId);
            return Redirect("/Admin/Features/Index/" + feature.ProductId + "?error=true");
        }

        // GET: Admin/Features/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Feature feature = db.Features.Find(id);
            if (feature == null)
            {
                return HttpNotFound();
            }
            return View(feature);
        }

        // POST: Admin/Features/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Feature feature = db.Features.Find(id);
            db.Features.Remove(feature);
            db.SaveChanges();
            return Redirect("/Admin/Features/Index/" + feature.ProductId + "?delete=true");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
