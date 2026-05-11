using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedApplication.Times
{
    public static class DateTImeExtensions
    {
        public static DateTime ToDateTime(this string dateString, string format) {
            DateTime dateTime = DateTime.MinValue;
            try
            {
                dateTime = DateTime.ParseExact(dateString, format,
                                CultureInfo.InvariantCulture);
            }
            catch { 
                
            }

            return dateTime;
            
        }

        public static DateTime GetFirstDayOfWeek(this DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-1 * diff).Date;
        }

        public static int GetMonthRange(this DateTime endDate, DateTime startDate)
        {
            return (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;
        }
    }
}
