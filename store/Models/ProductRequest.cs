using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


public class ProductRequest
{
    [Key]
    public int ProductRequestId { get; set; }

    
    public int? ProductId { get; set; }
    public virtual Product Product { get; set; }

    public int? UserId { get; set; }
    public virtual Users Users { get; set; }

    [Display(Name ="تاریخ ثبت")]
    public DateTime RequestDate { get; set; } 
    
    [Display(Name ="وضعیت")]
    public bool SendMessage { get; set; }


}
