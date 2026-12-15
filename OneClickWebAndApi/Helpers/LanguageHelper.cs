using System;
using System.Web;

namespace OneClickWebAndApi.Helpers
{
    public static class LanguageHelper
    {
        public static bool IsArabic()
        {
            var lang = HttpContext.Current?.Request?.Headers["Accept-Language"];

            return string.IsNullOrWhiteSpace(lang) ||
                   !lang.StartsWith("en", StringComparison.OrdinalIgnoreCase);
        }
        public static bool IsEnglish
        {
            get
            {
                return !IsArabic();
            }
        }
    }
}
