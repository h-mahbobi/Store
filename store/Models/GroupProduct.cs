using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

public class GroupProduct
{
    [Key]
    public int GroupProductId { get; set; }
    [Display(Name = "عنوان گروه")]
    [Required(ErrorMessage = "لطفا{0} را وارد نمایید")]
    public string Title { get; set; }
    [Display(Name = "تصویر")]
    public string Image { get; set; }

    [Display(Name = "آیکون")]
    public string Icon { get; set; }

    [Display(Name = "گروه محصول")]
    public int ParentId { get; set; }
    [Display(Name = "توضیحات")]
    public string Desc { get; set; }
    [Display(Name = "اضافه به فوتر")]
    public bool InFooter { get; set; }

    [Display(Name = "پکسان بر اساس دسته ها")]
    public bool GroupImageIndex { get; set; }

    public bool DeleteFlag { get; set; }

    public virtual ICollection<Product> Products { get; set; }
}


