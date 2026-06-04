using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


public class Feature
{
    [Key]
    public int FeatureId { get; set; }

    [Display(Name ="عنوان")]
    public string Title { get; set; }

    [Display(Name = "شرح")]
    public string Desc { get; set; }

    public int ProductId { get; set; }
    public virtual Product Product { get; set; }
}
