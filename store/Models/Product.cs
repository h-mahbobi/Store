using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using store.Services;


public class Product
{
    int priceAfterDiscount;
    int priceAfterTax;

    [Key]
    public int ProductId { get; set; }
    [Display(Name = "عنوان")]
    [Required(ErrorMessage = "لطفا{0} را وارد نمایید")]
    public string Title { get; set; }
    [Display(Name = "تصویر")]
    public string Image { get; set; }


    [Display(Name = "توضیحات")]
    [Required(ErrorMessage = "لطفا{0} را وارد نمایید")]
    [DataType(DataType.MultilineText)]
    public string Desc { get; set; }


    [Display(Name = "تعداد")]
    public int Amount { get; set; } = 1;
    [Display(Name = "تخفیف")]
    [Required(ErrorMessage = "لطفا{0} را وارد نمایید")]
    public string Discount { get; set; } = "0";
    [Display(Name = "قیمت (تومان)")]
    [Required(ErrorMessage = "لطفا{0} را وارد نمایید")]
    public int Price { get; set; }
    [Display(Name = "فروش ویژه")]
    public int Incredible { get; set; }

    [Display(Name = "پیشنهاد پکسان")]
    public bool Gold { get; set; }


    public bool DeleteFlag { get; set; }


    [Display(Name = "مالیات")]
    public int Tax { get; set; }

    [NotMapped]
    public int PriceAfterDiscount
    {
        get
        {
            priceAfterDiscount = ProductPricing.CalculatePriceAfterDiscount(Price, Discount);
            return priceAfterDiscount;
        }
        set
        {
            priceAfterDiscount = value;
        }
    }
    [NotMapped]
    public int PriceAfterTax
    {
        get
        {
            priceAfterTax = ProductPricing.CalculatePriceAfterTax(PriceAfterDiscount, Tax);
            return priceAfterTax;
        }
        set
        {
            priceAfterTax = value;
        }
    }
    public int? GroupProductId { get; set; }
    public virtual GroupProduct GroupProduct { get; set; }


    public virtual ICollection<Files> files { get; set; }
    public virtual ICollection<Feature> Features { get; set; }
    public virtual ICollection<Comment> Comments { get; set; }


    public virtual ICollection<FactorDetails> FactorDetails { get; set; }


}
