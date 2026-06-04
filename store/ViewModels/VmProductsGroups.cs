using store.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class VmProductsGroups
{
    public List<GroupProduct> GroupProducts { get; set; } = new List<GroupProduct>();
    public List<Product> Products { get; set; } = new List<Product>();

    public int? id { get; set; }
    public int pageid { get; set; }
    public string title { get; set; }
    public string price { get; set; }
    public string isoff { get; set; }
    public string isamount { get; set; }
    public string order { get; set; }
    
    //public int MaxPrice { get { return Products.Select(a => a.Price).Max(); } }
    //public int MinPrice { get { return 0; } }
}

