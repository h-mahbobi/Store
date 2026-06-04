using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


public class FactorDetails
{
    [Key]
    public int FactorDetailsId { get; set; }
    public int Price { get; set; }
    public int FinalPrice { get; set; }
    public int FinalPriceAfterDiscount { get; set; }
    public int FinalPriceAfterTaxAndDiscount { get; set; }
    public string Discount { get; set; }
    public int Count { get; set; }
    public int Tax { get; set; }
    public int FactorId { get; set; }
    public virtual Factor Factor { get; set; }

    public int ProductId { get; set; }
    public virtual Product Products { get; set; }
}
