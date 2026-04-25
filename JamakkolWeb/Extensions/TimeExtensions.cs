using System.Globalization;

namespace JamakkolWeb.Extensions
{
    public static class TimeExtensions
    {
        public static bool IsDaytime(DateTime currentTime, DateTime sunrise, DateTime sunset)
            => currentTime >= sunrise && currentTime < sunset;

        public static DateTime FormatDate(DateTime currentDate, string hour, string minute)
        {
            int h = int.Parse(hour);
            int m = int.Parse(minute);
            return new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, h, m, 0);
        }

        public static DateTime FormatDate(DateTime currentDate, int hour, int minute)
            => new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, hour, minute, 0);

        public static int HHTohh(string t)
        {
            int hour = int.Parse(t);
            if (hour > 12) hour -= 12;
            return int.Parse(hour.ToString("D2"));
        }

        public static int[] GetDayLenghtNightLenthInHHMMSS(string length)
        {
            string[] parts = length.Split(' ');
            return new int[] { int.Parse(parts[0]), int.Parse(parts[2]), int.Parse(parts[4]) };
        }
    }
}
