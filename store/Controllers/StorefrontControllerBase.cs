using System;

using System.Web.Mvc;

using store.Services;



namespace store.Controllers

{

    [Utilities.Loger]

    public abstract class StorefrontControllerBase : Controller

    {

        protected readonly Ctx Db;

        protected readonly BasketService BasketService;

        protected readonly CategoryTreeService CategoryTreeService;

        protected readonly CheckoutService CheckoutService;



        protected StorefrontControllerBase(

            Ctx db,

            BasketService basketService,

            CategoryTreeService categoryTreeService,

            CheckoutService checkoutService)

        {

            Db = db;

            BasketService = basketService;

            CategoryTreeService = categoryTreeService;

            CheckoutService = checkoutService;

        }



        protected int? GetCurrentUserId()

        {

            if (Session["userid"] == null)

                return null;



            return Convert.ToInt32(Session["userid"]);

        }

    }

}


