using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.Helpers
{
    public static class LocalizationHelper
    {
        public static string CurrentLanguage =>
            CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

        public static bool IsArabic =>
            CurrentLanguage == "ar";

        public static bool IsEnglish =>
            CurrentLanguage == "en";

        public static string GetLocalized(this string ar, string en)
        {
            return IsArabic ? ar : en;
        }
    }
}
