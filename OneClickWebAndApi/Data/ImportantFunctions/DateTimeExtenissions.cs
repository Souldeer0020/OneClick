using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickWebAndApi.Data.ImportantFunctions
{
    public static class DateTimeExtenissions
    {
        public static DateTime GetLocalDateTime(this DateTime date)
        {
            DateTime dt = DateTime.UtcNow;
            dt = dt.AddHours(3);
            return dt;
        }
        public static DateTime? NormalizeSqlDate(DateTime? date)
        {
            if (!date.HasValue || date.Value <= DateTime.MinValue || date.Value < new DateTime(1753, 1, 1))
                return null;

            return date;
        }
    }
}
