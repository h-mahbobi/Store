using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;


namespace store.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    public class FilesController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/Files
        public ActionResult Index(int? id)
        {
            var productid = db.Products.Find(id);

            var groupid = db.GroupProducts.Where(a => a.GroupProductId == productid.GroupProductId).SingleOrDefault();
            ViewBag.groupid =groupid.GroupProductId;


            ViewBag.id = id;
            var files = db.Files.Include(f => f.products);
            return View(files.Where(a=>a.ProductId==id).ToList());
        }

        // GET: Admin/Files/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Files files = db.Files.Find(id);
            if (files == null)
            {
                return HttpNotFound();
            }
            return View(files);
        }

        // GET: Admin/Files/Create
        public ActionResult Create(int? id)
        {
            ViewBag.id = id;
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title");
            return View();
        }

        // POST: Admin/Files/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "FileId,Image,ProductId")] Files files,HttpPostedFileBase imgUp,int id)
        {
            files.ProductId = id;
            if (ModelState.IsValid)
            {
                if (imgUp != null)
                {
                    if (imgUp.IsImage())
                    {
                        files.Image = Guid.NewGuid() + System.IO.Path.GetExtension(imgUp.FileName);
                        imgUp.SaveAs(Server.MapPath("/Image/Files/" + files.Image));
                        ImageResizer img = new ImageResizer();
                        img.Resize(Server.MapPath("/Image/Files/" + files.Image), Server.MapPath("/Image/Files/Thumb/" + files.Image));
                    }
                    else
                    {
                        return Redirect("/Admin/Files/Index/" + files.ProductId + "?format=true");
                    }
                }
                else
                {
                    return Redirect("/Admin/Files/Index/" + files.ProductId + "?empty=true");
                }
                db.Files.Add(files);
                db.SaveChanges();
                return Redirect("/Admin/Files/Index/" + files.ProductId + "?create=true");
            }

            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title", files.ProductId);
            return Redirect("/Admin/Files/Index/" + files.ProductId + "?error=true");
        }

        // GET: Admin/Files/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Files files = db.Files.Find(id);
            if (files == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title", files.ProductId);
            return View(files);
        }

        // POST: Admin/Files/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "FileId,Image,ProductId")] Files files,HttpPostedFileBase imgUp)
        {
            if (ModelState.IsValid)
            {
                if (imgUp != null)
                {
                    if (imgUp.IsImage())
                    {

                        if (files.Image != null)
                        {
                            System.IO.File.Delete(Server.MapPath("/Image/files/" + files.Image));
                            System.IO.File.Delete(Server.MapPath("/Image/files/Thumb/" + files.Image));
                        }
                        files.Image = Guid.NewGuid() + Path.GetExtension(imgUp.FileName);
                        imgUp.SaveAs(Server.MapPath("/Image/files/" + files.Image));
                        ImageResizer img = new ImageResizer();
                        img.Resize(Server.MapPath("/Image/Files/" + files.Image), Server.MapPath("/Image/Files/Thumb/" + files.Image));
                    }
                    else
                    {
                        return Redirect("/Admin/Files/Index/" + files.ProductId + "?format=true");
                    }
                }
                db.Entry(files).State = EntityState.Modified;
                db.SaveChanges();
                return Redirect("/Admin/Files/Index/" + files.ProductId + "?edit=true");
            }
            ViewBag.ProductId = new SelectList(db.Products, "ProductId", "Title", files.ProductId);
            return Redirect("/Admin/Files/Index/" + files.ProductId + "?error=true");
        }

        // GET: Admin/Files/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Files files = db.Files.Find(id);
            if (files == null)
            {
                return HttpNotFound();
            }
            return View(files);
        }

        // POST: Admin/Files/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Files files = db.Files.Find(id);
            if (files.Image != null)
            {
                System.IO.File.Delete(Server.MapPath("/Image/files/" + files.Image));
                System.IO.File.Delete(Server.MapPath("/Image/files/Thumb/" + files.Image));
            }
            db.Files.Remove(files);
            db.SaveChanges();
            return Redirect("/Admin/Files/Index/" + files.ProductId + "?delete=true");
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
