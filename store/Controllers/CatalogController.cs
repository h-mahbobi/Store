using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using Dapper;
using store.Services;
using store.ViewModels;

namespace store.Controllers
{
    public class CatalogController : StorefrontControllerBase
    {
        public CatalogController(
            Ctx db,
            BasketService basketService,
            CategoryTreeService categoryTreeService,
            CheckoutService checkoutService)
            : base(db, basketService, categoryTreeService, checkoutService)
        {
        }

        [HttpPost]
        public ActionResult SearchList(string title, int? isamount, int? isoff, string price = "0;999999999", int pageId = 1)
        {
            int amount = isamount == 1 ? 1 : 0;
            int min = Convert.ToInt32(price.Split(';')[0]);
            int max = Convert.ToInt32(price.Split(';')[1]);

            var products = Db.Products.Where(a => !a.DeleteFlag &&
                (a.Title.Contains(title) || a.Desc.Contains(title)) &&
                a.Price <= max && a.Price >= min &&
                a.Amount >= amount &&
                a.Discount != isoff.ToString()).ToList();

            ViewBag.pageCount = Math.Ceiling((float)products.Count / 5);
            ViewBag.pageid = pageId;
            Session["max"] = Db.Products.Select(a => a.Price).Max();

            return PartialView(products.Skip(5 * (pageId - 1)).Take(5).ToList());
        }

        public ActionResult Search(string title)
        {
            if (!string.IsNullOrEmpty(title?.Trim()))
            {
                Db.SearchLogs.Add(new SearchLog { Title = title, InsertDateTime = DateTime.Now });
                Db.SaveChanges();
            }

            Session["title"] = title;
            Session["max"] = Db.Products.Select(a => a.Price).Max();

            var products = Db.Products.Where(a => !a.DeleteFlag &&
                (a.Title.Contains(title) || a.Desc.Contains(title)));

            return View(products);
        }

        public ActionResult AddFavorite(int id)
        {
            if (Session["userid"] == null)
                return Redirect("/Login");

            var userId = Convert.ToInt32(Session["userid"]);
            if (!Db.Favorites.Any(a => a.ProductId == id && a.UserId == userId))
            {
                Db.Favorites.Add(new Favorite { ProductId = id, UserId = userId });
                Db.SaveChanges();
                return RedirectToAction("ProductDetail", new { id, Create = true });
            }

            return RedirectToAction("ProductDetail", new { id, Edit = true });
        }

        public ActionResult TopIntrested()
        {
            const string sql = @"
select * from
(
select f.ProductId, p.Title, p.Image from Favorites f inner join Products p on f.ProductId = p.ProductId
group by f.ProductId, p.Title, p.Image
) a
union
select * from
(
select f.ProductId, p.Title, p.Image from FactorDetails f inner join Products p on f.ProductId = p.ProductId
group by f.ProductId, p.Title, p.Image
) b";

            List<Product> products;
            using (var connection = new SqlConnection(Ctx.cns))
                products = connection.Query<Product>(sql).ToList();

            return PartialView(products);
        }

        public ActionResult Favorite()
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("/Login");
                return new EmptyResult();
            }

            var userId = Convert.ToInt32(Session["userid"]);
            var favoriteProductIds = Db.Favorites.Where(f => f.UserId == userId).Select(f => f.ProductId).ToList();
            var products = Db.Products.Where(p => favoriteProductIds.Contains(p.ProductId)).ToList();

            return View(products);
        }

        public ActionResult Compare(int? id)
        {
            var list = Session["myproduct"] as List<Product> ?? new List<Product>();
            Session["myproduct"] = list;

            if (id != null)
            {
                var product = Db.Products.Find(id);
                ViewBag.grouptitle = product?.GroupProduct?.Title;
                ViewBag.groupId = product?.GroupProduct?.GroupProductId;

                if (list.All(item => item.ProductId != id))
                    list.Add(product);
            }

            return View(list);
        }

        public ActionResult CompareList(int id)
        {
            if (id != 0)
                Session["comparelist"] = id;
            else
                id = Convert.ToInt32(Session["comparelist"]);

            return PartialView(Db.Products.Where(a => a.GroupProductId == id).ToList());
        }

        public ActionResult DeleteCompare(int id)
        {
            var list = Session["myproduct"] as List<Product> ?? new List<Product>();
            var item = list.FirstOrDefault(p => p.ProductId == id);
            if (item != null)
                list.Remove(item);

            Session["myproduct"] = list;
            return RedirectToAction("Compare");
        }

        public ActionResult GroupList()
        {
            return PartialView(Db.GroupProducts.Where(a => a.ParentId == 0).ToList());
        }

        public ActionResult GroupImageIndex()
        {
            return PartialView(Db.GroupProducts.Where(a => a.GroupImageIndex && !a.DeleteFlag).ToList());
        }

        [HttpPost]
        public PartialViewResult ProductList(int? id, string title = "", string isamount = "", string isoff = "", string price = "0;999999999", string order = "", int pageid = 1)
        {
            if (!string.IsNullOrEmpty(title.Trim()))
            {
                Db.SearchLogs.Add(new SearchLog { Title = title, InsertDateTime = DateTime.Now });
                Db.SaveChanges();
            }

            if (price == "")
                price = "0;999999999;0;999999999";

            int amount = isamount == "checked" ? 1 : 0;
            string off = isoff == "checked" ? "0" : "";
            int min = Convert.ToInt32(price.Split(';')[0]);
            int max = Convert.ToInt32(price.Split(';')[1]);

            var vmProductsGroups = new VmProductsGroups
            {
                title = title,
                price = price,
                isoff = isoff,
                isamount = isamount,
                id = id,
                pageid = pageid,
                order = order
            };

            SetCategoryViewBag(id);
            var breadcrumb = CategoryTreeService.GetCategoryBreadcrumb(id);
            breadcrumb.Reverse();
            ViewBag.mylist = breadcrumb;

            vmProductsGroups.GroupProducts = Db.GroupProducts.Where(b => b.ParentId == id && !b.DeleteFlag).ToList();
            var products = CategoryTreeService.GetProductsInCategoryTree(id);
            vmProductsGroups.Products = FilterAndSortProducts(products, title, min, max, amount, off, order)
                .Skip(6 * (pageid - 1)).Take(6).ToList();

            ViewBag.pagecount = Math.Ceiling((float)FilterAndSortProducts(products, title, min, max, amount, off, order).Count() / 6);

            var prices = products.Select(a => a.Price).ToList();
            if (prices.Any())
                Session["productmaxprice"] = "0;" + prices.Max() + ";" + price;

            return PartialView(vmProductsGroups);
        }

        [HttpPost]
        public PartialViewResult ProductList2(int? id)
        {
            SetCategoryViewBag(id);
            var vmProductsGroups = new VmProductsGroups
            {
                GroupProducts = Db.GroupProducts.Where(b => b.ParentId == id && !b.DeleteFlag).ToList(),
                Products = CategoryTreeService.GetProductsInCategoryTree(id).OrderByDescending(a => a.ProductId).ToList()
            };

            var prices = vmProductsGroups.Products.Select(a => a.Price).ToList();
            if (prices.Any())
                Session["productmaxprice"] = prices.Max();

            return PartialView(vmProductsGroups);
        }

        public string GetMaxPrice()
        {
            try { return Session["productmaxprice"].ToString(); }
            catch { return "0;999999999;0;999999999"; }
        }

        public ActionResult Products(int? id)
        {
            Session["productmaxprice"] = "0;999999999;0;999999999";
            SetCategoryViewBag(id);

            var breadcrumb = CategoryTreeService.GetCategoryBreadcrumb(id);
            breadcrumb.Reverse();
            ViewBag.mylist = breadcrumb;

            var vmProductsGroups = new VmProductsGroups
            {
                GroupProducts = Db.GroupProducts.Where(b => b.ParentId == id).ToList()
            };

            var allProducts = CategoryTreeService.GetProductsInCategoryTree(id);
            ViewBag.pagecount = Math.Ceiling((float)allProducts.Count / 6);
            vmProductsGroups.Products = allProducts.Take(6).ToList();

            var prices = vmProductsGroups.Products.Select(a => a.Price).ToList();
            if (prices.Any())
                Session["productmaxprice"] = "0;" + prices.Max() + ";0;" + prices.Max();

            vmProductsGroups.title = "";
            vmProductsGroups.price = Session["productmaxprice"].ToString();
            vmProductsGroups.isoff = "";
            vmProductsGroups.isamount = "";
            vmProductsGroups.id = id;
            vmProductsGroups.pageid = 1;
            vmProductsGroups.order = "";

            return View(vmProductsGroups);
        }

        public ActionResult ProductDetail(int? id)
        {
            var currentGroupId = Db.Products.Where(a => a.ProductId == id).Select(b => b.GroupProductId).SingleOrDefault();
            var breadcrumb = CategoryTreeService.GetCategoryBreadcrumb(currentGroupId);
            breadcrumb.Reverse();
            ViewBag.mylist = breadcrumb;

            Session["productid"] = id;
            var product = Db.Products.Find(id);
            Session["RelatedProduct"] = product;

            return View(product);
        }

        [HttpPost]
        public ActionResult ProductDetail(int id, int? cnt)
        {
            BasketService.UpdateBasketItem(id, null, 0);
            return RedirectToAction("Basket", "Basket");
        }

        [HttpGet]
        public string ProductRequest(int id)
        {
            if (Session["userid"] == null)
                return "جهت ثبت درخواست ابتدا به سیستم <a href='/Login'> لاگین </a> نمایید";

            Db.ProductRequests.Add(new ProductRequest
            {
                ProductId = id,
                UserId = Convert.ToInt32(Session["userid"]),
                RequestDate = DateTime.Now,
                SendMessage = false
            });

            try
            {
                Db.SaveChanges();
                return "در خواست شما در سامانه ثبت گردید ، پس از تامین موجودی به شما اطلاعا داده خواهد شد";
            }
            catch
            {
                return "در خواست شما قبلا ثبت شده است";
            }
        }

        public ActionResult RelatedProduct()
        {
            var product = (Product)Session["RelatedProduct"];
            var related = Db.Products
                .Where(a => a.GroupProductId == product.GroupProductId && !a.DeleteFlag)
                .Take(4)
                .ToList();

            return PartialView(related);
        }

        public ActionResult Popular()
        {
            const string sql = @"
select * from Products where DeleteFlag=0 and ProductId in (
select productid from (select top 4 count(*) as cnt, f.productid from Favorites f group by f.productid order by cnt) a
)
union
select * from Products where DeleteFlag=0 And ProductId in (
select productid from (select top 4 count(*) as cnt, fd.productid from FactorDetails fd group by fd.productid order by cnt) a
)";

            List<Product> products;
            using (var connection = new SqlConnection(Ctx.cns))
                products = connection.Query<Product>(sql).ToList();

            return PartialView(products);
        }

        private void SetCategoryViewBag(int? id)
        {
            if (id == null || id == 0)
            {
                ViewBag.current = "همه محصولات";
                ViewBag.currentparent = "0";
                ViewBag.parenttitle = "همه محصولات";
                return;
            }

            var currentInfo = Db.GroupProducts.FirstOrDefault(b => b.GroupProductId == id && !b.DeleteFlag);
            if (currentInfo != null)
            {
                ViewBag.current = currentInfo.Title;
                ViewBag.currentparent = currentInfo.ParentId;
            }
        }

        private IEnumerable<Product> FilterAndSortProducts(IEnumerable<Product> products, string title, int min, int max, int amount, string off, string order)
        {
            var filtered = products.Where(a => !a.DeleteFlag &&
                (a.Title.ToLower().Contains(title.ToLower()) || a.Desc.Contains(title)) &&
                a.Price <= max && a.Price >= min &&
                a.Amount >= amount &&
                a.Discount != off);

            switch (order)
            {
                case "news": return filtered.OrderByDescending(a => a.ProductId);
                case "sale": return filtered.OrderByDescending(a => a.FactorDetails.Count);
                case "expensive": return filtered.OrderByDescending(a => a.Price);
                case "cheap": return filtered.OrderBy(a => a.Price);
                default: return filtered;
            }
        }
    }
}
