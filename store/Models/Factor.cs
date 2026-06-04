using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


public class Factor
{
    [Key]
    public int FactorId { get; set; }
    [Display(Name = "تاریخ ثبت")]
    public System.DateTime InsertDate { get; set; }
    [Display(Name = "تاریخ پرداخت")]
    public System.DateTime? PaymentDate { get; set; }
   
    [Display(Name ="نوع پرداخت")]
    public string PaymentType { get; set; }
    [Display(Name = "آدرس")]
    public string Address { get; set; }
    [Display(Name = "کد رهگیری")]
    public string TrackingCode { get; set; }
    [Display(Name = "کد پرداخت")]
    public string RefId { get; set; }
    public int UserId { get; set; }
    public virtual Users Users { get; set; }
    [Display(Name = "وضعیت")]
    public string Status { get; set; }
  
    public virtual ICollection<FactorDetails> FactorDetails { get; set; }
}
