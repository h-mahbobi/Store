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
using store.Configuration;

namespace store.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    public class ProductsController : Controller
    {
       

        private Ctx db = new Ctx();



        [HttpPost]
        public string SendNewsLetter(int send = 0)
        {

            var pr = db.Products.Find(send);

            var lst = db.newsLeter.ToList();

            foreach (var item in lst)
            {
                string bodyEmail = PartialToStringClass.RenderPartialView("ManageEmails", "NewletterPacksun", pr);
                SendEmail.MailSender(item.Email, StoreSettings.SmtpFromAddress, StoreSettings.SmtpPassword, "خبرنامه پکسان", "خبرنامه پکسان", bodyEmail);

            }

            // SendEmail.MailSender(pr.Users.Email, "noreply@packsun.ir", "pack123@", "پکسان", "پکسان",  + "هم اکنون در پکسام تامین موجودی شد");


            return send.ToString();
        }



        // GET: Admin/Products
        public ActionResult Index(int? id,int pageId=1)
        {
            if (id == null)
            {
                id = 0;
            }
            ViewBag.preid = 0;
            ViewBag.id = id;
            Session["proid"] = id;
            var groupProduct = db.GroupProducts.Where(b => b.GroupProductId == id).FirstOrDefault();
            ViewBag.grouptitle = groupProduct.Title;

            if (groupProduct != null)
            {
                var ParentGroupProduct = db.GroupProducts.Where(a => a.GroupProductId == groupProduct.ParentId).FirstOrDefault();
                if (ParentGroupProduct != null)
                {
                    ViewBag.preid = ParentGroupProduct.GroupProductId;
                }
            }

            var products = db.Products.Where(p => p.GroupProductId==id&& p.DeleteFlag==false).ToList();


            //pagging
            ViewBag.pageCount = Math.Ceiling((float)products.Count / 5);
            ViewBag.pageid = pageId;
            var m = products.Skip(5 * (pageId - 1)).Take(5).ToList();



            return View(m);
        }

        // GET: Admin/Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // GET: Admin/Products/Create
        public ActionResult Create()
        {

            ViewBag.GroupProductId = new SelectList(db.GroupProducts, "GroupProductId", "Title");
            return View();
        }

        // POST: Admin/Products/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProductId,Title,Image,Desc,Price,Discount,Amount,GroupProductId,Incredible,Gold,Tax,DeleteFlag")] Product product, HttpPostedFileBase imgUp, int id,int? Incredible,bool? Gold)
        {
            if(Incredible==1)
            {
                product.Incredible = 1;
            }
            else
            {
                product.Incredible = 0;
            }

            if(Gold==true)
            {
                product.Gold = true;
            }
            else
            {
                product.Gold = false;
            }

            if (ModelState.IsValid)
            {
                product.GroupProductId = id;
                //if (ModelState.IsValid)
                {
                    if (imgUp != null)
                    {
                        if (imgUp.IsImage())
                        {
                            product.Image = Guid.NewGuid() + System.IO.Path.GetExtension(imgUp.FileName);
                            imgUp.SaveAs(Server.MapPath("/Image/product/" + product.Image));
                            ImageResizer img = new ImageResizer();
                            img.Resize(Server.MapPath("/Image/Product/" + product.Image), Server.MapPath("/Image/Product/Thumb/" + product.Image));
                        }
                        else
                        {
                            return Redirect("/Admin/Products/Index/" + product.GroupProductId + "?format=true");
                        }
                    }
                    else
                    {
                        return Redirect("/Admin/Products/Index/" + product.GroupProductId + "?empty=true");
                    }


                    db.Products.Add(product);
                    db.SaveChanges();
                    //return RedirectToAction("Index/" + product.GroupProductId);
                    return Redirect("/Admin/Products/Index/" + product.GroupProductId+ "?Create=true");
                }
            }

            ViewBag.GroupProductId = new SelectList(db.GroupProducts, "GroupProductId", "Title", product.GroupProductId);
            return Redirect("/Admin/Products/Index/" + product.GroupProductId + "?error=true");
        }

        // GET: Admin/Products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            //ViewBag.GroupProductId = new SelectList(db.GroupProducts, "GroupProductId", "Title", product.GroupProductId);
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductId,Title,Image,Desc,Price,Discount,Amount,GroupProductId,Incredible,Gold,Tax,DeleteFlag")] Product product, HttpPostedFileBase imgUp, int id, int? Incredible,bool? Gold)
        {
            if (Incredible > 0)
            {
                product.Incredible = 1;
            }
            else
            {
                product.Incredible = 0;
            }

            if (Gold == true)
            {
                product.Gold = true;
            }
            else
            {
                product.Gold = false;
            }
            if (ModelState.IsValid)
            {
                if (imgUp != null)
                {
                    if (imgUp.IsImage())
                    {
                        if (product.Image != null)
                        {
                            System.IO.File.Delete(Server.MapPath("/Image/product/" + product.Image));
                            System.IO.File.Delete(Server.MapPath("/Image/product/Thumb/" + product.Image));
                        }
                        product.Image = Guid.NewGuid() + Path.GetExtension(imgUp.FileName);
                        imgUp.SaveAs(Server.MapPath("/Image/product/" + product.Image));
                        ImageResizer img = new ImageResizer();
                        img.Resize(Server.MapPath("/Image/Product/" + product.Image), Server.MapPath("/Image/Product/Thumb/" + product.Image));
                    }
                    else
                    {
                        return Redirect("/Admin/Products/Index/" + product.GroupProductId + "?format=true");
                    }
                }
                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return Redirect("/Admin/Products/Index/" + product.GroupProductId + "?edit=true");
            }
            //ViewBag.GroupProductId = new SelectList(db.GroupProducts, "GroupProductId", "Title", product.GroupProductId);
            return Redirect("/Admin/Products/Index/" + product.GroupProductId + "?error=true");
        }

        // GET: Admin/Products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);
            if (product.Image != null)
            {
                System.IO.File.Delete(Server.MapPath("/Image/product/" + product.Image));
                System.IO.File.Delete(Server.MapPath("/Image/product/Thumb/" + product.Image));
            }

            //db.Products.Remove(product);
            product.DeleteFlag = true;
            db.SaveChanges();
            return Redirect("/Admin/Products/Index/" + product.GroupProductId + "?delete=true");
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
