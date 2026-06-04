using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace store.Models
{
    public class NewsLeter
    {
        [Key]
        public int NewsLeterId { get; set; }
        [Display(Name = "ایمیل")]
        [DataType(DataType.EmailAddress,ErrorMessage ="ایمیل وارد شده مناسب نیست")]
        [Required(ErrorMessage = "لطفا{0} را وارد نمایید")]
        public string Email { get; set; }

        [Display(Name = "زمان ایجاد")]
        public System.DateTime RegisterDate { get; set; }
    }
}