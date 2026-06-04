using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

public class UserProfile
{
    [Key]
    public int UserProfileId { get; set; }

    [Display(Name = "آدرس")]
    [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
    [DataType(DataType.MultilineText)]
    public string Address { get; set; }

    [Display(Name = "تلفن همراه")]
    [Required(ErrorMessage = "لطفا تلفن همراه خود را وارد نمایید")]
    [RegularExpression("09[0-9]{9}", ErrorMessage = "تلفن همراه شما صحیح نمی باشد..")]
    public string Phone { get; set; }

    [Display(Name = "نام")]
    [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
    public string Fname { get; set; }


    [Display(Name = "نام خانوادگی")]
    [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
    public string Lname { get; set; }

    [Display(Name = "کد پستی")]
    [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
    public string PostalCode { get; set; }


    [Display(Name = "استان")]
    [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
    public string Province { get; set; }

    [Display(Name = "شهر")]
    [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
    public string City { get; set; }


    [Display(Name = "نام کاربری")]
    public int UserId { get; set; }

    public virtual Users User { get; set; }


}
