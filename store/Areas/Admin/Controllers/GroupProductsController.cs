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
    public class GroupProductsController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/GroupProducts
        public ActionResult Index(int? id)
        {
            if (id == null)
            {
                id = 0;
            }
            var myid = db.GroupProducts.Where(b => b.GroupProductId == id).FirstOrDefault();
            ViewBag.PreId = 0;
            ViewBag.id = id;
            Session["groid"] = id;
            if (myid != null)
            {
                ViewBag.title2 = myid.Title;
                var uid = db.GroupProducts.Where(a => a.GroupProductId == myid.ParentId).FirstOrDefault();
                if (uid != null)
                {
                    ViewBag.PreId = uid.GroupProductId;
                    ViewBag.title3 = uid.Title;
                }
            }

            return View(db.GroupProducts.Where(a => a.ParentId == id && a.DeleteFlag == false).ToList());
        }

        // GET: Admin/GroupProducts/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GroupProduct groupProduct = db.GroupProducts.Find(id);
            if (groupProduct == null)
            {
                return HttpNotFound();
            }
            return View(groupProduct);
        }

        // GET: Admin/GroupProducts/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/GroupProducts/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "GroupProductId,Title,Image,ParentId,Desc,Icon,InFooter,DeleteFlag,GroupImageIndex")] GroupProduct groupProduct, HttpPostedFileBase imgUp, HttpPostedFileBase iconUp, int id)
        {
            //if (ModelState.IsValid)
            //{
            //    db.GroupProducts.Add(groupProduct);
            //    db.SaveChanges();
            //    return RedirectToAction("Index");
            //}

            //return View(groupProduct);

            groupProduct.ParentId = id;
            //if (ModelState.IsValid)
            {
                if (imgUp != null)
                {
                    if (imgUp.IsImage())
                    {
                        groupProduct.Image = Guid.NewGuid() + System.IO.Path.GetExtension(imgUp.FileName);
                        imgUp.SaveAs(Server.MapPath("/Image/GroupProduct/" + groupProduct.Image));
                    }
                    else
                    {
                        return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?format=true");
                    }
                }
                else
                {
                    return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?empty=true");
                }
                //icon
                if (iconUp != null)
                {
                    groupProduct.Icon = Guid.NewGuid() + System.IO.Path.GetExtension(iconUp.FileName);
                    iconUp.SaveAs(Server.MapPath("/Image/GroupProduct/icon/" + groupProduct.Icon));
                }



                db.GroupProducts.Add(groupProduct);
                db.SaveChanges();
                return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?Create=true");
            }



        }

        // GET: Admin/GroupProducts/Edit/5
        public ActionResult Edit(int? id, string btn)
        {
           

           
                if (id == null)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                } 
            GroupProduct groupProduct = db.GroupProducts.Find(id);
                if (groupProduct == null)
                {
                    return HttpNotFound();
                }

               
            
             return View(groupProduct);
        }

        // POST: Admin/GroupProducts/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "GroupProductId,Title,Image,ParentId,Desc,Icon,InFooter,DeleteFlag,GroupImageIndex")] GroupProduct groupProduct, HttpPostedFileBase imgUp, HttpPostedFileBase iconUp,string btn)
        {
            if (btn == "حذف ایکن")
            {
                groupProduct.Icon = "";
                db.Entry(groupProduct).State = EntityState.Modified;
                db.SaveChanges();
                return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?Edit=true");

            }
            if (btn == "حذف تصویر")
            {
                groupProduct.Image = "";
                db.Entry(groupProduct).State = EntityState.Modified;
                db.SaveChanges();
                return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?Edit=true");
            }
            if (btn == "ویرایش")
            {
                if (ModelState.IsValid)
                {
                    if (imgUp != null)
                    {
                        if (imgUp.IsImage())
                        {

                            if (groupProduct.Image != null)
                            {
                                System.IO.File.Delete(Server.MapPath("/Image/GroupProduct/" + groupProduct.Image));
                            }
                            groupProduct.Image = Guid.NewGuid() + Path.GetExtension(imgUp.FileName);
                            imgUp.SaveAs(Server.MapPath("/Image/GroupProduct/" + groupProduct.Image));
                        }
                        else
                        {
                            return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?format=true");
                        }


                    }

                    if (groupProduct.Icon != null)
                    {
                        System.IO.File.Delete(Server.MapPath("/Image/GroupProduct/icon/" + groupProduct.Icon));
                    }
                    if (iconUp != null)
                    {
                        groupProduct.Icon = Guid.NewGuid() + Path.GetExtension(iconUp.FileName);
                        iconUp.SaveAs(Server.MapPath("/Image/GroupProduct/icon/" + groupProduct.Icon));
                    }

                    db.Entry(groupProduct).State = EntityState.Modified;
                    db.SaveChanges();
                    return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?Edit=true");
                }
                return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?error=true");
            }

            return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?error=true");

        }

        // GET: Admin/GroupProducts/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GroupProduct groupProduct = db.GroupProducts.Find(id);

            var SubGroup = db.GroupProducts.Where(a => a.ParentId == id && a.DeleteFlag == false).FirstOrDefault();

            if (SubGroup != null)
            {

                ViewBag.SubGroup = true;
            }

            if (groupProduct == null)
            {
                return HttpNotFound();
            }
            return View(groupProduct);
        }



        // POST: Admin/GroupProducts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            GroupProduct groupProduct = db.GroupProducts.Find(id);

            var currentProductsInGroup = db.Products.Any(a => a.GroupProductId == id);
            if (currentProductsInGroup)
            {

                foreach (var item in db.Products.Where(a => a.GroupProductId == id).ToList())
                {
                    item.DeleteFlag = true;
                    //db.Entry(groupProduct).State = EntityState.Modified;
                }

            }


            if (groupProduct.Image != null)
            {
                System.IO.File.Delete(Server.MapPath("/Image/GroupProduct/" + groupProduct.Image));
            }

            if (groupProduct.Icon != null)
            {
                System.IO.File.Delete(Server.MapPath("/Image/GroupProduct/icon/" + groupProduct.Icon));
            }

            groupProduct.DeleteFlag = true;

            db.SaveChanges();
            return Redirect("/Admin/GroupProducts/Index/" + groupProduct.ParentId + "?delete=true");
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
