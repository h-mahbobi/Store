using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace store.Utilities
{
    public class Loger: ActionFilterAttribute, IActionFilter
    {
        void IActionFilter.OnActionExecuting(ActionExecutingContext filterContext)
        {
            // TODO: Add your action filter's tasks here
            if(filterContext.ActionDescriptor.ActionName== "GetMaxPrice" || filterContext.ActionDescriptor.ActionName == "slider")
            {
                return;
            }
            if(filterContext.HttpContext.Session["enter"]==null)
            {
                filterContext.HttpContext.Session["enter"] = DateTime.Now.Ticks;
            }
            // Log Action Filter call
            string s = "";
            foreach (var item in filterContext.ActionParameters.Values)
            {
                s +=  item+",";
            }
            using (Ctx db = new Ctx())
            {
                Log log = new Log()
                {
                    Action = filterContext.ActionDescriptor.ActionName,
                    IpAddress = filterContext.HttpContext.Request.UserHostAddress,
                    InsertDateTime = DateTime.Now,
                    
                    Browser = filterContext.HttpContext.Request.UserAgent,
                    UserName = filterContext.HttpContext.Session["userid"] == null ? "" : filterContext.HttpContext.Session["userid"].ToString(),
                    SessionGroup = filterContext.HttpContext.Session["enter"] == null ? "" : filterContext.HttpContext.Session["enter"].ToString(),
                    Descriptions = s

                };
                db.Logs.Add(log);
                db.SaveChanges();
                OnActionExecuting(filterContext);
            }
        }
    }
}