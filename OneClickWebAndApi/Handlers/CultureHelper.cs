using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Threading;
using System.Runtime.CompilerServices;
namespace OneClickWebAndApi.Handlers
{


    public static class CultureHelper
    {
        public static void SetCulture(string langHeader)
        {
            string culture = "ar"; // default

            if (!string.IsNullOrWhiteSpace(langHeader) && langHeader.Length >= 2)
            {
                var lang = langHeader.Substring(0, 2).ToLower();

                if (lang == "en")
                    culture = "en";
                else
                    culture = "ar";
            }

            var cultureInfo = new CultureInfo(culture);

            if (culture == "ar")
                cultureInfo.DateTimeFormat.Calendar = new GregorianCalendar();

            Thread.CurrentThread.CurrentCulture = cultureInfo;
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
        }
    }
}
