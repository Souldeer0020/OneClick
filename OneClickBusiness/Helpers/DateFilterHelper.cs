using System;

namespace OneClickBusiness.Helpers
{
    public static class DateFilterHelper
    {
        public static DateTime? NormalizeFrom(DateTime? date)
        {
            if (!date.HasValue)
                return null;

            return date.Value.TimeOfDay == TimeSpan.Zero
                ? date.Value.Date
                : new DateTime(
                    date.Value.Year,
                    date.Value.Month,
                    date.Value.Day,
                    date.Value.Hour,
                    date.Value.Minute,
                    0);
        }

        public static DateTime? NormalizeTo(DateTime? date)
        {
            if (!date.HasValue)
                return null;

            return date.Value.TimeOfDay == TimeSpan.Zero
                ? date.Value.Date.AddDays(1).AddTicks(-1)
                : new DateTime(
                    date.Value.Year,
                    date.Value.Month,
                    date.Value.Day,
                    date.Value.Hour,
                    date.Value.Minute,
                    59);
        }

    }
}
