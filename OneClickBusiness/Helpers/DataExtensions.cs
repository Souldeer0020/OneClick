using System;

namespace OneClickBusiness.Helpers
{
    public static class DataExtensions
    {
        public static decimal ToDecimal(this object val)
        {
            if (val == null || val == DBNull.Value)
                return 0;

            if (val is decimal d) return d;
            if (val is double db) return (decimal)db;
            if (val is float f) return (decimal)f;

            return decimal.TryParse(val.ToString(), out var result) ? result : 0;
        }
        public static string ToNullableString(this object val)
        {
            if (val == null || val == DBNull.Value)
                return null;

            var str = val.ToString()?.Trim();
            return string.IsNullOrEmpty(str) ? null : str;
        }
        public static int? ToNullableInt(this object val)
        {
            if (val == null || val == DBNull.Value)
                return null;

            if (val is int i) return i;
            if (val is long l) return (int)l;
            if (val is decimal d) return (int)d;
            if (val is double db) return (int)db;

            if (int.TryParse(val.ToString(), out var result))
                return result;

            return null;
        }
        public static string FormatDecimals(this decimal num)
        {
            return String.Format("{0:0.00}", num);
        }
        public static bool? ToNullableBool(this object val)
        {
            if (val == null || val == DBNull.Value)
                return null;

            if (val is bool b)
                return b;

            if (val is byte bt)
                return bt != 0;

            if (val is short s)
                return s != 0;

            if (val is int i)
                return i != 0;

            if (val is long l)
                return l != 0;

            var str = val.ToString()?.Trim();

            if (string.IsNullOrEmpty(str))
                return null;

            if (bool.TryParse(str, out var boolResult))
                return boolResult;

            if (int.TryParse(str, out var intResult))
                return intResult != 0;

            return null;
        }
    }
}
