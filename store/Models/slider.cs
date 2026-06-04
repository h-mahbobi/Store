using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


    public class slider
    {
        [Key]
        public int SliderId { get; set; }
        [Display(Name = "تصویر اسلاید")]
        public string Image { get; set; }

        //[Required(ErrorMessage ="لطفا توضیح عکس را وارد نمایید")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "توضیح عکس")]
        public string Caption { get; set; }


        //[Required(ErrorMessage = "لطفا توضیح مخفی عکس را وارد نمایید")]
        [Display(Name = "توضیح مخفی در عکس")]
        public string altImage { get; set; }
    }
