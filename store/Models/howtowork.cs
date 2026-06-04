using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace store.Models
{
    public class howtowork
    {
        [Key]
        public int howtoworkId { get; set; }

        [Display(Name = "تیتر")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
        public string Title { get; set; }
        [Display(Name = "متن")]
        [DataType(DataType.MultilineText)]
        [UIHint("Html")]
        public string Text { get; set; }
    }
}