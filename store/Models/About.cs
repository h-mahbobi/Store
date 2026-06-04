using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace store.Models
{
    public class About
    {
        [Key]
        public int AboutId { get; set; }

        [Display(Name = "تیتر")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
        public string Title { get; set; }

        [Display(Name = "تصویر")]
        public string Image { get; set; }
        [DataType(DataType.MultilineText)]
        [Display(Name = "متن")]
        [UIHint("Html")]
        public string Text { get; set; }
    }
}