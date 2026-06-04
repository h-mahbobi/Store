using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace store.Models
{
    public class Contact
    {
        [Key]
        public int ContactId { get; set; }

        [Display(Name = "تیتر")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید")]
        public string Title { get; set; }
        [Display(Name = "آیکون")]
        public string IconImage { get; set; }
        [Display(Name = "متن")]

        [DataType(DataType.MultilineText)]
        public string Text { get; set; }
        [Display(Name = "URL")]
        public string url { get; set; }
    }
}