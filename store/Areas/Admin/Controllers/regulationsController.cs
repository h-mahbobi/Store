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
using store.Models;

namespace store.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class regulationsController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/regulations
        public ActionResult Index()
        {
            return View(db.regulations.ToList());
        }

        // GET: Admin/regulations/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            regulation regulation = db.regulations.Find(id);
            if (regulation == null)
            {
                return HttpNotFound();
            }
            return View(regulation);
        }

        // GET: Admin/regulations/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/regulations/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create([Bind(Include = "regulationId,Title,Text")] regulation regulation)
        {
            if (ModelState.IsValid)
            {
                db.regulations.Add(regulation);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(regulation);
        }

        // GET: Admin/regulations/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            regulation regulation = db.regulations.Find(id);
            if (regulation == null)
            {
                return HttpNotFound();
            }
            return View(regulation);
        }

        // POST: Admin/regulations/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit([Bind(Include = "regulationId,Title,Text")] regulation regulation)
        {
            if (ModelState.IsValid)
            {
                db.Entry(regulation).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(regulation);
        }

        // GET: Admin/regulations/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            regulation regulation = db.regulations.Find(id);
            if (regulation == null)
            {
                return HttpNotFound();
            }
            return View(regulation);
        }

        // POST: Admin/regulations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            regulation regulation = db.regulations.Find(id);
            db.regulations.Remove(regulation);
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
                    var vFolderPath = Server.MapPath("/Image/regulation/");
                    if (!Directory.Exists(vFolderPath))
                    {
                        Directory.CreateDirectory(vFolderPath);
                    }
                    vFilePath = Path.Combine(vFolderPath, vFileName);
                    upload.SaveAs(vFilePath);
                    vImagePath = Url.Content("/Image/regulation/" + vFileName);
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
