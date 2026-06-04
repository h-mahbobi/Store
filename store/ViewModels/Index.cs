using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace store.ViewModels
{
    public class Index
    {
        public IEnumerable<Product> NewProducts { get; set; }
        public IEnumerable<Product> MostSale { get; set; }
        public IEnumerable<Product> Incredible { get; set; }
        public IEnumerable<Product> TopIntrested { get; set; }
    }
    //public class TopIntrested
    //{
    //    public int ProductId { get; set; }
    //    public string Title { get; set; }
    //    public string Image { get; set; }
    //    public int Price { get; set; }
    //    public int Price { get; set; }
        
    //}
}