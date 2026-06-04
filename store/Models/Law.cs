using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


    public class Law
    {
        [Key]
        public int LawId { get; set; }

        [DataType(DataType.MultilineText)]
        [Display(Name = "متن")]
        [UIHint("Html")]
        public string Des { get; set; }
    }
