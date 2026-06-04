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
    public class SearchLogsController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/SearchLogs
        public ActionResult Index()
        {
           
            var x = db.SearchLogs.OrderByDescending(a=>a.SearchId).ToList();
            return View(x);
        }

        // GET: Admin/SearchLogs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SearchLog searchLog = db.SearchLogs.Find(id);
            if (searchLog == null)
            {
                return HttpNotFound();
            }
            return View(searchLog);
        }

        // GET: Admin/SearchLogs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/SearchLogs/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "SearchId,Title,InsertDateTime")] SearchLog searchLog)
        {
            if (ModelState.IsValid)
            {
                db.SearchLogs.Add(searchLog);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(searchLog);
        }

        // GET: Admin/SearchLogs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SearchLog searchLog = db.SearchLogs.Find(id);
            if (searchLog == null)
            {
                return HttpNotFound();
            }
            return View(searchLog);
        }

        // POST: Admin/SearchLogs/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "SearchId,Title,InsertDateTime")] SearchLog searchLog)
        {
            if (ModelState.IsValid)
            {
                db.Entry(searchLog).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(searchLog);
        }

        // GET: Admin/SearchLogs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SearchLog searchLog = db.SearchLogs.Find(id);
            if (searchLog == null)
            {
                return HttpNotFound();
            }
            return View(searchLog);
        }

        // POST: Admin/SearchLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SearchLog searchLog = db.SearchLogs.Find(id);
            db.SearchLogs.Remove(searchLog);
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
