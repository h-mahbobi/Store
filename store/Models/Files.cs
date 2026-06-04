using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


    public class Files
    {
        [Key]
        public int FileId { get; set; }
    [Display(Name = "تصویر")]
    public string Image { get; set; }


        public int ProductId { get; set; }

        public virtual Product products { get; set; }
    }
