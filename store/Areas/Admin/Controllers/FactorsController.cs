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
    public class FactorsController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/Factors
        public ActionResult Index(int pageId=1)
        {
           
            var x = db.Factor.OrderByDescending(a => a.FactorId).Where(a => a.Status != null).ToList();
            //pagging
            ViewBag.pageCount = Math.Ceiling((float)x.Count / 5);
            ViewBag.pageid = pageId;
            var m = x.Skip(5 * (pageId - 1)).Take(5).ToList();


            return View(m);
        }

        public ActionResult FactorDetail(int id)
        {
            var x = db.Factor.Where(a =>a.FactorId == id).FirstOrDefault();
            return View(x);
        }




        // GET: Admin/Factors/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Factor factor = db.Factor.Find(id);
            if (factor == null)
            {
                return HttpNotFound();
            }
            return View(factor);
        }

        // GET: Admin/Factors/Create
        public ActionResult Create()
        {
            ViewBag.UserId = new SelectList(db.Users, "UserId", "Email");
            return View();
        }

        // POST: Admin/Factors/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "FactorId,InsertDate,PaymentDate,UserId")] Factor factor)
        {
            if (ModelState.IsValid)
            {
                db.Factor.Add(factor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.UserId = new SelectList(db.Users, "UserId", "Email", factor.UserId);
            return View(factor);
        }

        // GET: Admin/Factors/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Factor factor = db.Factor.Find(id);
            if (factor == null)
            {
                return HttpNotFound();
            }
            ViewBag.UserId = new SelectList(db.Users, "UserId", "Email", factor.UserId);
            return View(factor);
        }

        // POST: Admin/Factors/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "FactorId,InsertDate,PaymentDate,UserId,Status")] Factor factor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(factor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.UserId = new SelectList(db.Users, "UserId", "Email", factor.UserId);
            return View(factor);
        }

        // GET: Admin/Factors/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Factor factor = db.Factor.Find(id);
            if (factor == null)
            {
                return HttpNotFound();
            }
            return View(factor);
        }

        // POST: Admin/Factors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Factor factor = db.Factor.Find(id);
            db.Factor.Remove(factor);
            db.SaveChanges();
            return RedirectToAction("Index");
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
