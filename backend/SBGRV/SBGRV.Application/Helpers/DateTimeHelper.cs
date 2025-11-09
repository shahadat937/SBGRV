using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Helpers
{

    public static class DateTimeHelper
    {
        public static DateTime GetLocalizedTime(string timeZoneId = "Asia/Dhaka")
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        }

        public static string GetLocalizedFormattedTime(string timeZoneId = "Asia/Dhaka", string culture = "bn-BD")
        {
            var localizedTime = GetLocalizedTime(timeZoneId);
            return localizedTime.ToString("f", new System.Globalization.CultureInfo(culture));
        }
    }

}
