using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using store;
using Dapper;
using System.Data.SqlClient;

namespace store.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    public class LogsController : Controller
    {
        private Ctx db = new Ctx();

        // GET: Admin/Logs
        public ActionResult Index()
        {
            var m = new ViewModels.VMLog();
            m.Log = db.Logs.ToList();

            string sqlDate = @"
select InsertDateTime as InsertDate,count(*) as Cnt from 
(
SELECT distinct convert(date,[InsertDateTime]) as [InsertDateTime],sessiongroup,count(*) as cnt FROM [Logs]
where convert(date,[InsertDateTime]) > getdate()-30
group by convert(date,[InsertDateTime]),sessiongroup  
) a
 group by InsertDateTime order by insertdate
";
            string sqltotal = @"
 select count(*) as Total, 100 as auth, 200 as anonymouse from 
(
SELECT distinct  sessiongroup cnt FROM [Logs]
) a
";


            using (var connection = new SqlConnection(Ctx.cns))
            {
                m.DateLogSummery = connection.Query<ViewModels.DateLogSummery>(sqlDate).ToList();  
            } 
            using (var connection = new SqlConnection(Ctx.cns))
            {
                m.TotalLogSummery = connection.QueryFirst<ViewModels.TotalLogSummery>(sqltotal);  
            }


            return View(m);
        }
        public ActionResult Index2()
        {
            var m = new ViewModels.VMLog();
            m.Log = db.Logs.ToList();

            string sqlDate = @"
select InsertDateTime as InsertDate,count(*) as Cnt from 
(
SELECT distinct convert(date,[InsertDateTime]) as [InsertDateTime],sessiongroup,count(*) as cnt FROM [Logs]
where convert(date,[InsertDateTime]) > getdate()-30
group by convert(date,[InsertDateTime]),sessiongroup  
) a
 group by InsertDateTime order by insertdate
";
            string sqltotal = @"
 select count(*) as Total, 100 as auth, 200 as anonymouse from 
(
SELECT distinct  sessiongroup cnt FROM [Logs]
) a
";


            using (var connection = new SqlConnection(Ctx.cns))
            {
                m.DateLogSummery = connection.Query<ViewModels.DateLogSummery>(sqlDate).ToList();
            }
            using (var connection = new SqlConnection(Ctx.cns))
            {
                m.TotalLogSummery = connection.QueryFirst<ViewModels.TotalLogSummery>(sqltotal);
            }


            return View(m);
        }
        // GET: Admin/Logs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Log log = db.Logs.Find(id);
            if (log == null)
            {
                return HttpNotFound();
            }
            return View(log);
        }

        // GET: Admin/Logs/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Logs/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "LogID,Action,IpAddress,InsertDateTime,Browser,SessionGroup,UserName,Descriptions")] Log log)
        {
            if (ModelState.IsValid)
            {
                db.Logs.Add(log);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(log);
        }

        // GET: Admin/Logs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Log log = db.Logs.Find(id);
            if (log == null)
            {
                return HttpNotFound();
            }
            return View(log);
        }

        // POST: Admin/Logs/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "LogID,Action,IpAddress,InsertDateTime,Browser,SessionGroup,UserName,Descriptions")] Log log)
        {
            if (ModelState.IsValid)
            {
                db.Entry(log).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(log);
        }

        // GET: Admin/Logs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Log log = db.Logs.Find(id);
            if (log == null)
            {
                return HttpNotFound();
            }
            return View(log);
        }

        // POST: Admin/Logs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Log log = db.Logs.Find(id);
            db.Logs.Remove(log);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult ProductView()
        {
            List<ViewModels.ProductView> p = new List<ViewModels.ProductView>();
            string qry = @"select Title as ProductTitle,isnull(cnt,0) as TotalView,ISNULL(fcnt,0) as TotalSale from 
 (SELECT REPLACE(Descriptions,',','') as ProductID,count(*) as cnt
  FROM [Logs] 
  where action = 'ProductDetail' and REPLACE(Descriptions,',','')!=''
  group by REPLACE(Descriptions,',','')
  ) l
  inner join Products p 
  on l.ProductID = Convert(varchar, p.ProductId)
  left join
   (SELECT  ProductID,SUM([COUNT]) as fcnt
  FROM FactorDetails 
  group by ProductId
   ) f
    on f.ProductId=p.ProductId
  order by isnull(cnt,0) desc";
            using (var connection = new SqlConnection(Ctx.cns))
            {
                p = connection.Query<ViewModels.ProductView>(qry).ToList();
            }
            return View(p);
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
