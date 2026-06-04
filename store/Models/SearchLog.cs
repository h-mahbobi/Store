using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;


public class SearchLog
{
    

    [Key]
    public int SearchId { get; set; }


    [Display(Name = "عنوان")]
    public string Title { get; set; }


    [Display(Name = "زمان")]
    public DateTime InsertDateTime { get; set; }



    public int? UserId { get; set; }
    public virtual Users users { get; set; }



}
