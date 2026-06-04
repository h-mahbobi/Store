using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using store;

namespace store.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    public class LawsController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/Laws
        public ActionResult Index()
        {
            return View(db.Laws.ToList());
        }

        // GET: Admin/Laws/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Law law = db.Laws.Find(id);
            if (law == null)
            {
                return HttpNotFound();
            }
            return View(law);
        }

        // GET: Admin/Laws/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Laws/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create([Bind(Include = "LawId,Des")] Law law)
        {
            if (ModelState.IsValid)
            {
                db.Laws.Add(law);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(law);
        }

        // GET: Admin/Laws/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Law law = db.Laws.Find(id);
            if (law == null)
            {
                return HttpNotFound();
            }
            return View(law);
        }

        // POST: Admin/Laws/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit([Bind(Include = "LawId,Des")] Law law)
        {
            if (ModelState.IsValid)
            {
                db.Entry(law).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(law);
        }

        // GET: Admin/Laws/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Law law = db.Laws.Find(id);
            if (law == null)
            {
                return HttpNotFound();
            }
            return View(law);
        }

        // POST: Admin/Laws/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Law law = db.Laws.Find(id);
            db.Laws.Remove(law);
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


        [HttpPost]
        public ActionResult UploadImage(HttpPostedFileBase upload, string CKEditorFuncNum, string CKEditor, string langCode)
        {
            string vImagePath = String.Empty;
            string vMessage = String.Empty;
            string vFilePath = String.Empty;
            string vOutput = String.Empty;
            try
            {
                if (upload != null && upload.ContentLength > 0)
                {
                    var vFileName = DateTime.Now.ToString("yyyyMMdd-HHMMssff") + Path.GetExtension(upload.FileName).ToLower();
                    var vFolderPath = Server.MapPath("/Image/Law/");
                    if (!Directory.Exists(vFolderPath))
                    {
                        Directory.CreateDirectory(vFolderPath);
                    }
                    vFilePath = Path.Combine(vFolderPath, vFileName);
                    upload.SaveAs(vFilePath);
                    vImagePath = Url.Content("/Image/Law/" + vFileName);
                    vMessage = "تصویر با موفقیت ذخیره شد";
                }
            }
            catch
            {
                vMessage = "There was an issue uploading";
            }
            vOutput = @"<html><body><script>window.parent.CKEDITOR.tools.callFunction(" + CKEditorFuncNum + ", \"" + vImagePath + "\", \"" + vMessage + "\");</script></body></html>";
            return Content(vOutput);
        }


    }
}
