using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


public class Log
{
    [Key]
    public int LogID { get; set; }

    [Display(Name = "عملیات")]
    public string Action { get; set; }
    [Display(Name = "آدرس آی پی")]
    public string IpAddress { get; set; }
    [Display(Name = "تاریخ")]
    public DateTime InsertDateTime { get; set; }
    [Display(Name = "مرورگر")]
    public string Browser { get; set; }
    public string SessionGroup { get; set; }
    [Display(Name = "کاربر")]
    public string UserName { get; set; }
    [Display(Name = "توضیحات")]
    public string Descriptions { get; set; }

}
