using System.Data;
using System.Globalization;

namespace Jamakkol.Logic
{
    public static class UdayamCalcs
    {
        public static void GetUdayamZodiaAndDegrees(DataTable timeOfAnalysis, DataTable sunriseSunsetDetails, DataTable transitPlanets, bool isDayTime, out int zoidac, out double adjustedDegrees)
        {
          //  ConvertDataToIntValue(timeOfAnalysis, sunriseSunsetDetails, transitPlanets, isDaytime);

            DateTime currentDate = DateTime.ParseExact(timeOfAnalysis.Rows[0]["Date"].ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            TimeSpan currentTime = currentDate.TimeOfDay;

            string? sunset = sunriseSunsetDetails.Rows[0]["Sunset"].ToString();
            string? sunrise = sunriseSunsetDetails.Rows[0]["Sunrise"].ToString();

            DateTime sunsetDateFormat = DateTime.ParseExact(sunset, "h:mm tt", CultureInfo.InvariantCulture);
            DateTime sunriseDateFormat = DateTime.ParseExact(sunrise, "h:mm tt", CultureInfo.InvariantCulture);
            TimeSpan sunsetTimeSpan = sunsetDateFormat.TimeOfDay;
            TimeSpan sunriseTimeSpan = sunriseDateFormat.TimeOfDay;

            string? dayLength = sunriseSunsetDetails.Rows[0]["Day length"].ToString();
            string? nightLength = sunriseSunsetDetails.Rows[0]["Night length"].ToString();
            double dayLengthConvetedToDecimal = 0;
            double nightLengthConvetedToDecimal = 0;
            double sunTravelledDegreesInDecimal = 0;        

            if (isDayTime)
            {
                dayLengthConvetedToDecimal = ConvertHHMMSSToDecimalDegrees(dayLength);
                sunTravelledDegreesInDecimal = SunTravelledByTheTimeOfAnalysis(currentTime, sunriseTimeSpan, sunsetTimeSpan, isDayTime, dayLengthConvetedToDecimal);

            }
            else

            {
                nightLengthConvetedToDecimal = ConvertHHMMSSToDecimalDegrees(nightLength);
                sunTravelledDegreesInDecimal = SunTravelledByTheTimeOfAnalysis(currentTime, sunriseTimeSpan, sunsetTimeSpan, isDayTime, nightLengthConvetedToDecimal);
            }
            double FinalSunTravelledDegrees = sunTravelledDegreesInDecimal + GetAPlanetFullDegrees(transitPlanets, "Su");

            GetZodiacSign(FinalSunTravelledDegrees, out zoidac, out adjustedDegrees);

        }
        private static double SunTravelledByTheTimeOfAnalysis(TimeSpan timeOfAnalysis, TimeSpan sunrise, TimeSpan sunset, bool isDayTime, double decmialMin)
        {
            //A. for day time subtract Time of analysis with sunrise
            //B. for night time subtract Time of analysis with sunset
            //B1. if night time anaysis is upto 11:59:59pm i.e., 23:59:59 no need of correction but if time of analysis is 00:00:00 and less than sunrise 
            //then add 24 to it.
            //e.g. if Sunrise = 06:35:00 Sunset = 19:26:00 and Time of Aanlysis = 01:50:00 then from above steps these parameters falls in Night time 
            // but we get wrong time if we try to subtract 01:50:00 with 19:26:00 hence we will add 24 to Time of analysis to get the right sun travelled degress
            TimeSpan sunTravelledTime = TimeSpan.Zero;
            TimeSpan midNight = DateTime.ParseExact("00:00:00", "HH:mm:ss", CultureInfo.InvariantCulture).TimeOfDay;
            
            if (isDayTime)
            {
                sunTravelledTime = timeOfAnalysis - sunrise;
            } else
            {
                sunTravelledTime = timeOfAnalysis - sunset;

                if(timeOfAnalysis >= midNight && timeOfAnalysis < sunrise)
                {                    
                    TimeSpan morningTime = new TimeSpan(timeOfAnalysis.Hours, timeOfAnalysis.Minutes, timeOfAnalysis.Seconds); // 01:00:00
                    TimeSpan totalHours = TimeSpan.FromHours(24) + morningTime;
                    sunTravelledTime = totalHours - sunset;
                }
            }

            double secondsInmins = (double)sunTravelledTime.Seconds / 60;
            double convertToDecimalDegrees = ((sunTravelledTime.Hours * 60) + sunTravelledTime.Minutes + secondsInmins) / decmialMin;

            return convertToDecimalDegrees;
        }

        private static double ConvertHHMMSSToDecimalDegrees(string dayOrNightduration)
        {
            int[] dayLenghtTimeComponents = TimeComponents(dayOrNightduration);
            double secondsInmins = (double)dayLenghtTimeComponents[2] / 60;
            return ((dayLenghtTimeComponents[0] * 60) + dayLenghtTimeComponents[1] + secondsInmins)/360;
        }
        private static int[] TimeComponents(string timeString)
        {
            string[] timeComponents = timeString.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            // Parse the numerical values for hours, minutes, and seconds
            int hours = int.Parse(timeComponents[0]);
            int minutes = int.Parse(timeComponents[2]);
            int seconds = int.Parse(timeComponents[4]);
            return new int[] { hours, minutes, seconds };
        }

        private static double GetAPlanetFullDegrees(DataTable dt, string planetName)
        {
            DataRow[] resultRows = dt.Select($"Planet = '{planetName}'"); // select rows where "ColumnA" matches the search value
            if (resultRows.Length > 0)
            {
                return double.Parse(resultRows[0]["Full Degree"].ToString()); // get the value in "ColumnB" of the first row that matches the search value
            }
            return 0;
        }
        private static void GetZodiacSign(double degree, out int zoidac, out double adjustedDegree)
        {
            adjustedDegree = degree % 360;

            if (adjustedDegree < 0)
            {
                adjustedDegree += 360;
            }

            switch (Math.Floor(adjustedDegree / 30))
            {
                case 0:
                    zoidac = 1; break;
                case 1:
                    zoidac = 2;
                    break;
                case 2:
                    zoidac = 3;
                    break;
                case 3:
                    zoidac = 4;
                    break;
                case 4:
                    zoidac = 5;
                    break;
                case 5:
                    zoidac = 6;
                    break;
                case 6:
                    zoidac = 7;
                    break;
                case 7:
                    zoidac = 8;
                    break;
                case 8:
                    zoidac = 9;
                    break;
                case 9:
                    zoidac = 10;
                    break;
                case 10:
                    zoidac = 11;
                    break;
                case 11:
                    zoidac = 12;
                    break;
                default:
                    zoidac = 0;
                    break;
            }
        }       
    }
}
