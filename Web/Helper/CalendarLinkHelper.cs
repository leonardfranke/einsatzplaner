using System.Text.RegularExpressions;

namespace Web.Helper
{
    public static class CalendarLinkHelper
    {
        public static string ToWebcalUrl(string calendarUrl)
        {
            return Regex.Replace(calendarUrl, "^https?://", "webcal://", RegexOptions.IgnoreCase);
        }

        public static string ToGoogleCalendarUrl(string calendarUrl)
        {
            return "https://calendar.google.com/calendar/r?cid=" + Uri.EscapeDataString(ToWebcalUrl(calendarUrl));
        }
    }
}
