using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using store;
using store.Models;

namespace store.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    public class NewsLetersController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/NewsLeters
        public ActionResult Index(int pageId = 1)
        {
            var nesletter = db.newsLeter.OrderByDescending(a => a.NewsLeterId).ToList();
            //pagging
            ViewBag.pageCount = Math.Ceiling((float)nesletter.Count / 5);
            ViewBag.pageid = pageId;
            var m = nesletter.Skip(5 * (pageId - 1)).Take(5).ToList();


            return View(m);
        }

        // GET: Admin/NewsLeters/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            NewsLeter newsLeter = db.newsLeter.Find(id);
            if (newsLeter == null)
            {
                return HttpNotFound();
            }
            return View(newsLeter);
        }

        // GET: Admin/NewsLeters/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/NewsLeters/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "NewsLeterId,Email,RegisterDate")] NewsLeter newsLeter)
        {
            if (ModelState.IsValid)
            {
                db.newsLeter.Add(newsLeter);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(newsLeter);
        }

        // GET: Admin/NewsLeters/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            NewsLeter newsLeter = db.newsLeter.Find(id);
            if (newsLeter == null)
            {
                return HttpNotFound();
            }
            return View(newsLeter);
        }

        // POST: Admin/NewsLeters/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "NewsLeterId,Email,RegisterDate")] NewsLeter newsLeter)
        {
            if (ModelState.IsValid)
            {
                db.Entry(newsLeter).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(newsLeter);
        }

        // GET: Admin/NewsLeters/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            NewsLeter newsLeter = db.newsLeter.Find(id);
            if (newsLeter == null)
            {
                return HttpNotFound();
            }
            return View(newsLeter);
        }

        // POST: Admin/NewsLeters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            NewsLeter newsLeter = db.newsLeter.Find(id);
            db.newsLeter.Remove(newsLeter);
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
