using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OneClickPOS.Data
{
    public static class POSLanguageHelper
    {
        public static bool IsEnglish
        {
            get
            {
                return string.Equals(
                    Properties.Settings.Default.culture,
                    "en-US",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        public static bool IsArabic
        {
            get
            {
                return !IsEnglish;
            }
        }
        public static string GetLocalized(this string ar, string en)
        {
            return IsEnglish && !string.IsNullOrEmpty(en)
                ? en
                : ar;
        }

        public static void ApplyLanguage(string cultureCode)
        {
            string targetCulture = (cultureCode == "English" || cultureCode == "en-US")
                ? "en-US"
                : "ar-EG";

            if (!string.Equals(Properties.Settings.Default.culture, targetCulture, StringComparison.OrdinalIgnoreCase))
            {
                Properties.Settings.Default.culture = targetCulture;
                Properties.Settings.Default.Save();
            }

            var cultureInfo = new CultureInfo(targetCulture);
            cultureInfo.DateTimeFormat.Calendar = new GregorianCalendar();

            Thread.CurrentThread.CurrentCulture = cultureInfo;
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
        }
        public static string GetOrderTypeByLocale(string orderType, string locale)
        {
            if (locale == "سعودي")
            {
                if (orderType == "تيك اواي") return "سفري";
                if (orderType == "دليفري") return "توصيل";
                if (orderType == "صالة") return "محلي";
            }

            if (locale == "English")
            {
                if (orderType == "تيك اواي") return "Takeaway";
                if (orderType == "دليفري") return "Delivery";
                if (orderType == "صالة") return "Hall";
            }
            // مصري (افتراضي)
            return orderType;
        }
    }

}
