using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jamakkol.Extensions
{
    public static class TimeExtensions
    {
        private const double Zenith = 90.83333333333333; // The angle of the sun at civil twilight

        public static DateTime CalculateSunsetTime(double longitude, double latitude, DateTime date)
        {
            double offset = -60; // We want to know when the sun is this far below the horizon

            double N1 = Math.Floor(275.00 * date.Month / 9);
            double N2 = Math.Floor((date.Month + 9) / 12.00);
            double N3 = (1 + Math.Floor((date.Year - 4 * Math.Floor(date.Year / 4.00) + 2) / 3));
            double N = N1 - (N2 * N3) + date.Day - 30;

            double lngHour = longitude / 15;
            double t = N + ((18 - lngHour) / 24);
            double M = (0.9856 * t) - 3.289;
            double L = M + (1.916 * Math.Sin(Math.PI / 180 * M)) + (0.020 * Math.Sin(Math.PI / 180 * 2 * M)) + 282.634;
            double RA = 180 / Math.PI * Math.Atan(0.91764 * Math.Tan(Math.PI / 180 * L));
            double Lquadrant = (Math.Floor(L / 90)) * 90;
            double RAquadrant = (Math.Floor(RA / 90)) * 90;
            RA = RA + (Lquadrant - RAquadrant);
            RA = RA / 15;
            double sinDec = 0.39782 * Math.Sin(Math.PI / 180 * L);
            double cosDec = Math.Cos(Math.Asin(sinDec));
            double cosH = (Math.Cos(Math.PI / 180 * Zenith) - (sinDec * Math.Sin(Math.PI / 180 * latitude))) / (cosDec * Math.Cos(Math.PI / 180 * latitude));

            if (cosH < -1)
            {
                return DateTime.MinValue; // The sun never sets on this day
            }

            double H = Math.Acos(cosH) * 180 / Math.PI;
            double T = H + RA - (0.06571 * t) - 6.622;
            double UT = T - (longitude / 15);
            double sunsetHour = Math.Floor(UT);
            double sunsetMinute = (UT - sunsetHour) * 60;
            DateTime sunset = new DateTime(date.Year, date.Month, date.Day, (int)sunsetHour, (int)sunsetMinute, 0, DateTimeKind.Utc);
            return sunset.ToLocalTime();
        }

        public static DateTime SunriseTime(double longitude, double latitude, DateTime date)
        {
            double offset = -60; // We want to know when the sun is this far below the horizon

            double N1 = Math.Floor(275 * date.Month / 9.00);
            double N2 = Math.Floor((date.Month + 9) / 12.00);
            double N3 = (1 + Math.Floor((date.Year - 4 * Math.Floor(date.Year / 4.00) + 2) / 3));
            double N = N1 - (N2 * N3) + date.Day - 30;

            double lngHour = longitude / 15;
            double t = N + ((6 - lngHour) / 24);
            double M = (0.9856 * t) - 3.289;
            double L = M + (1.916 * Math.Sin(Math.PI / 180 * M)) + (0.020 * Math.Sin(Math.PI / 180 * 2 * M)) + 282.634;
            double RA = 180 / Math.PI * Math.Atan(0.91764 * Math.Tan(Math.PI / 180 * L));
            double Lquadrant = (Math.Floor(L / 90)) * 90;
            double RAquadrant = (Math.Floor(RA / 90)) * 90;
            RA = RA + (Lquadrant - RAquadrant);
            RA = RA / 15;
            double sinDec = 0.39782 * Math.Sin(Math.PI / 180 * L);
            double cosDec = Math.Cos(Math.Asin(sinDec));
            double cosH = (Math.Cos(Math.PI / 180 * Zenith) - (sinDec * Math.Sin(Math.PI / 180 * latitude))) / (cosDec * Math.Cos(Math.PI / 180 * latitude));

            if (cosH > 1)
            {
                return DateTime.MinValue; // The sun never rises on this day
            }

            double H = 360 - (180 / Math.PI * Math.Acos(cosH));
            H = H / 15;
            double T = H + RA - (0.06571 * t) - 6.622;
            double UT = T - (longitude / 15);
            double sunriseHour = Math.Floor(UT);
            double sunriseMinute = (UT - sunriseHour) * 60;
            DateTime sunrise2 = new DateTime(date.Year, date.Month, date.Day, (int)sunriseHour, (int)sunriseMinute, 0, DateTimeKind.Utc);
            return sunrise2.ToLocalTime();
        }

        public static bool IsDaytime(DateTime currentTime, DateTime sunrise, DateTime sunset)
        {
            if (currentTime >= sunrise && currentTime < sunset)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static DateTime FormatDate(DateTime currentDate, string hour, string minute)
        {
            int h = int.Parse(hour);
            int m = int.Parse(minute);
            return new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, h, m, 0);

        }
        public static DateTime FormatDate(DateTime currentDate, int hour, int minute)
        {
            return new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, hour, minute, 0);

        }

        public static int HHTohh(string t)
        {
            int hour = int.Parse(t);
            if (hour > 12)
            {
                hour -= 12;
            }
            return int.Parse(hour.ToString("D2"));
        }
        public static double ConvertHHMMSSToDecimal(int hour, int minute, int second=0)
        {
            return hour + (minute / 60) + (second / 3600);
        }

        public static int[] GetDayLenghtNightLenthInHHMMSS(string lenght)
        {
            string[] splitDaylength = lenght.Split(' ');            
           return new int[] { int.Parse(splitDaylength[0]), int.Parse(splitDaylength[2]), int.Parse(splitDaylength[4]) };
        }

        public static double ConvertDayLenghtNightLenthInHHMMSSToDemcimal(string lenght)
        {
            string[] splitDaylength = lenght.Split(' ');
            string hour = splitDaylength[0];
            string minute = splitDaylength[2];
            string seconds = splitDaylength[4];             
            string timeString = $"{hour}:{minute}:{seconds}"; // Example time string in hh:mm:ss format
            TimeSpan time = TimeSpan.Parse(timeString);
            return time.TotalHours;
        }

        public static string EachSignDuration(string dayOrNightLenght)
        {
            //string dayLength = "12 hours 34 mins 30 sec"; // Example duration of time string
            TimeSpan timeSpan = TimeSpan.Parse(dayOrNightLenght);

            // Divide the TimeSpan by 12 and format the result as a time string
            TimeSpan dividedTimeSpan = TimeSpan.FromTicks(timeSpan.Ticks / 12);
            string dividedTime = string.Format("{0:D2}:{1:D2}:{2:D2}", dividedTimeSpan.Hours, dividedTimeSpan.Minutes, dividedTimeSpan.Seconds);
            return dividedTime;
        }

    }
}
