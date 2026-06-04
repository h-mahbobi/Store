using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


    public class Tax
    {
        [Key]
        public int TaxID { get; set; }
        [Display(Name = "میزان مالیات")]
        public string TaxPersent { get; set; }


    }
