using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Utilities
{
    public static class Utils
    {
        public static string UniqueValue()
        {
            DateTime d = DateTime.Now;
            string y = d.Year.ToString().Substring(3, 1);
            string doy = d.DayOfYear.ToString("000");
            string tod = ((d.Hour * 60 * 60) + (d.Minute * 60) + d.Second).ToString("00000") + d.Millisecond.ToString().Substring(0,1);
            return y + doy + tod;
        }
        public static string ToPersianDate(this DateTime date)
        {
             
                DateTime d = new DateTime(date.Year, date.Month, date.Day);
                System.Globalization.PersianCalendar p = new System.Globalization.PersianCalendar();
                string y = p.GetYear(d).ToString("0000");
                string m = p.GetMonth(d).ToString("00");
                string day = p.GetDayOfMonth(d).ToString("00");
                return y + "/" + m + "/" + day;
            
        }
    }
}