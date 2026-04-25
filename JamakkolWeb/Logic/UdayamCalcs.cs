using System.Data;
using System.Globalization;

namespace JamakkolWeb.Logic
{
    public static class UdayamCalcs
    {
        public static void GetUdayamZodiaAndDegrees(DataTable timeOfAnalysis, DataTable sunriseSunsetDetails, DataTable transitPlanets, bool isDayTime, out int zoidac, out double adjustedDegrees)
        {
            DateTime currentDate = DateTime.ParseExact(timeOfAnalysis.Rows[0]["Date"].ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            TimeSpan currentTime = currentDate.TimeOfDay;

            string sunset = sunriseSunsetDetails.Rows[0]["Sunset"].ToString();
            string sunrise = sunriseSunsetDetails.Rows[0]["Sunrise"].ToString();

            DateTime sunsetDateFormat = DateTime.ParseExact(sunset, "h:mm tt", CultureInfo.InvariantCulture);
            DateTime sunriseDateFormat = DateTime.ParseExact(sunrise, "h:mm tt", CultureInfo.InvariantCulture);
            TimeSpan sunsetTimeSpan = sunsetDateFormat.TimeOfDay;
            TimeSpan sunriseTimeSpan = sunriseDateFormat.TimeOfDay;

            string dayLength = sunriseSunsetDetails.Rows[0]["Day length"].ToString();
            string nightLength = sunriseSunsetDetails.Rows[0]["Night length"].ToString();
            double dayLengthDecimal = 0;
            double nightLengthDecimal = 0;
            double sunTravelledDegrees = 0;

            if (isDayTime)
            {
                dayLengthDecimal = ConvertHHMMSSToDecimalDegrees(dayLength);
                sunTravelledDegrees = SunTravelledByTheTimeOfAnalysis(currentTime, sunriseTimeSpan, sunsetTimeSpan, isDayTime, dayLengthDecimal);
            }
            else
            {
                nightLengthDecimal = ConvertHHMMSSToDecimalDegrees(nightLength);
                sunTravelledDegrees = SunTravelledByTheTimeOfAnalysis(currentTime, sunriseTimeSpan, sunsetTimeSpan, isDayTime, nightLengthDecimal);
            }

            double finalSunDegrees = sunTravelledDegrees + GetAPlanetFullDegrees(transitPlanets, "Su");
            GetZodiacSign(finalSunDegrees, out zoidac, out adjustedDegrees);
        }

        private static double SunTravelledByTheTimeOfAnalysis(TimeSpan timeOfAnalysis, TimeSpan sunrise, TimeSpan sunset, bool isDayTime, double decimalMin)
        {
            TimeSpan sunTravelledTime;
            TimeSpan midNight = DateTime.ParseExact("00:00:00", "HH:mm:ss", CultureInfo.InvariantCulture).TimeOfDay;

            if (isDayTime)
            {
                sunTravelledTime = timeOfAnalysis - sunrise;
            }
            else
            {
                sunTravelledTime = timeOfAnalysis - sunset;
                if (timeOfAnalysis >= midNight && timeOfAnalysis < sunrise)
                {
                    TimeSpan totalHours = TimeSpan.FromHours(24) + timeOfAnalysis;
                    sunTravelledTime = totalHours - sunset;
                }
            }

            double secondsInMins = (double)sunTravelledTime.Seconds / 60;
            return ((sunTravelledTime.Hours * 60) + sunTravelledTime.Minutes + secondsInMins) / decimalMin;
        }

        private static double ConvertHHMMSSToDecimalDegrees(string dayOrNightDuration)
        {
            int[] components = TimeComponents(dayOrNightDuration);
            double secondsInMins = (double)components[2] / 60;
            return ((components[0] * 60) + components[1] + secondsInMins) / 360;
        }

        private static int[] TimeComponents(string timeString)
        {
            string[] parts = timeString.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return new int[] { int.Parse(parts[0]), int.Parse(parts[2]), int.Parse(parts[4]) };
        }

        private static double GetAPlanetFullDegrees(DataTable dt, string planetName)
        {
            DataRow[] rows = dt.Select($"Planet = '{planetName}'");
            if (rows.Length > 0 && double.TryParse(rows[0]["Full Degree"]?.ToString(),
                System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double val))
                return val;
            return 0;
        }

        private static void GetZodiacSign(double degree, out int zoidac, out double adjustedDegree)
        {
            adjustedDegree = degree % 360;
            if (adjustedDegree < 0) adjustedDegree += 360;

            zoidac = (int)Math.Floor(adjustedDegree / 30) switch
            {
                0 => 1, 1 => 2, 2 => 3, 3 => 4, 4 => 5, 5 => 6,
                6 => 7, 7 => 8, 8 => 9, 9 => 10, 10 => 11, 11 => 12,
                _ => 0
            };
        }
    }
}
