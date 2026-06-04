using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace store.ViewModels
{
    public class VMLog
    {
        public IEnumerable<DateLogSummery> DateLogSummery { get; set; }
        public IEnumerable<Log> Log { get; set; }
        public TotalLogSummery TotalLogSummery { get; set; }
    }
    public class DateLogSummery
    {
        public DateTime InsertDate { get; set; }
        public string Cnt { get; set; }

    }
    public class TotalLogSummery
    {
        public int Total { get; set; }
        public int auth { get; set; }
        public int anonymouse { get; set; }

    }

    public class ProductView
    {
        public int TotalView { get; set; }
        public int TotalSale{ get; set; }
        public string  ProductTitle{ get; set; }

    }
}