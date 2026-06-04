using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


public class Users
{
    [Key]
    public int UserId { get; set; }


    [Display(Name = "ایمیل")]
    [Required(ErrorMessage = "لطفا{0} را وارد نمایید")]
    public string Email { get; set; }


    [Display(Name = "رمز عبور")]
    [Required(ErrorMessage = "لطفا{0} را وارد نمایید")]
    public string Password { get; set; }


    [Display(Name = "اکتیو کد")]
    public string ActiveCode { get; set; }


    [Display(Name = "اکتیو")]
    public bool IsActive { get; set; }
    [Display(Name = "زمان ایجاد")]
    public System.DateTime RegisterDate { get; set; }



    public virtual ICollection<Factor> Factors { get; set; }


    [Display(Name = "عنوان نقش")]
    public int RoleId { get; set; }
    public virtual Roles Roles { get; set; }


    public virtual ICollection<UserProfile> UserProfile { get; set; }
    public virtual ICollection<Comment> Comments { get; set; }
}
