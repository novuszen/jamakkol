using System.Globalization;

namespace JamakkolWeb.Extensions
{
    public static class StringExtensions
    {
        public static void ToYearMonthDayString(this string dateString, out int year, out int month, out int day)
        {
            DateTime date = DateTime.ParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            year = date.Year;
            month = date.Month;
            day = date.Day;
        }
    }
}
