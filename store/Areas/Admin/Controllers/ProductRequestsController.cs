using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using store;
using store.Configuration;

namespace store.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    public class ProductRequestsController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/ProductRequests
        public ActionResult Index()
        {
            var productRequests = db.ProductRequests.Include(p => p.Product).Include(p => p.Users);
            return View(productRequests.ToList());
        }

        [HttpPost]
        public ActionResult Index(int filter=0)
        {
            List<ProductRequest> productRequests= new List<ProductRequest>();

            if (filter == 0)
            {
                 productRequests = db.ProductRequests.Include(p => p.Product).Include(p => p.Users).ToList();
            }
            if (filter == 1)
            {
                 productRequests = db.ProductRequests.Where(a => a.Product.Amount == 0).Include(p => p.Product).Include(p => p.Users).ToList();

            }
            if (filter == 2)
            {
                 productRequests = db.ProductRequests.Where(a => a.Product.Amount > 0).Include(p => p.Product).Include(p => p.Users).ToList();

            }

            return View(productRequests);
        }

        [HttpPost]
        public string SendMessage(int send = 0)
        {

            var pr = db.ProductRequests.Find(send);
            SendEmail.MailSender(pr.Users.Email, StoreSettings.SmtpFromAddress, StoreSettings.SmtpPassword, "پکسان", "پکسان", pr.Product.Title + "هم اکنون در پکسان تامین موجودی شد");
            
            pr.SendMessage = true;
            db.SaveChanges();
            
            return send.ToString();
        }



        // GET: Admin/ProductRequests/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductRequest productRequest = db.ProductRequests.Find(id);
            if (productRequest == null)
            {
                return HttpNotFound();
            }
            return View(productRequest);
        }

        // GET: Admin/ProductRequests/Create
        public ActionResult Create()
        {
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title");
            ViewBag.UserId = new SelectList(db.Users, "UserId", "Email");
            return View();
        }

        // POST: Admin/ProductRequests/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProductRequestId,ProductId,UserId,RequestDate")] ProductRequest productRequest)
        {
            if (ModelState.IsValid)
            {
                db.ProductRequests.Add(productRequest);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title", productRequest.ProductId);
            ViewBag.UserId = new SelectList(db.Users, "UserId", "Email", productRequest.UserId);
            return View(productRequest);
        }

        // GET: Admin/ProductRequests/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductRequest productRequest = db.ProductRequests.Find(id);
            if (productRequest == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title", productRequest.ProductId);
            ViewBag.UserId = new SelectList(db.Users, "UserId", "Email", productRequest.UserId);
            return View(productRequest);
        }

        // POST: Admin/ProductRequests/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductRequestId,ProductId,UserId,RequestDate")] ProductRequest productRequest)
        {
            if (ModelState.IsValid)
            {
                db.Entry(productRequest).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title", productRequest.ProductId);
            ViewBag.UserId = new SelectList(db.Users, "UserId", "Email", productRequest.UserId);
            return View(productRequest);
        }

        // GET: Admin/ProductRequests/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductRequest productRequest = db.ProductRequests.Find(id);
            if (productRequest == null)
            {
                return HttpNotFound();
            }
            return View(productRequest);
        }

        // POST: Admin/ProductRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ProductRequest productRequest = db.ProductRequests.Find(id);
            db.ProductRequests.Remove(productRequest);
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
