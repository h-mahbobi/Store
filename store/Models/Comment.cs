using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


public class Comment
{
    [Key]
    public int CommentId { get; set; }

    [Display(Name ="شرح")]
    [DataType(DataType.MultilineText)]
    public string Title { get; set; }

    [Display(Name = "امتیاز")]
    public int Rank { get; set; }


    [Display(Name = "تایید")]
    public bool Verify { get; set; }




    [Display(Name = "کاربر")]
    public int UserId { get; set; }
    public virtual Users Users { get; set; }
    [Display(Name = "محصول")]
    public int ProductId { get; set; }
    public virtual Product Product { get; set; }
}
