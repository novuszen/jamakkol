using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jamakkol.Extensions
{
    public static class DegreesExtensions
    {
        public static void ConvertDecimalToDMS(double decimalDegrees, out int degrees, out int minutes, out int seconds)
        {
            // Extract the integer degrees
            degrees = (int)decimalDegrees;

            // Extract the decimal part of the degrees
            double decimalMinutes = Math.Abs(decimalDegrees - degrees) * 60;

            // Extract the integer minutes
            minutes = (int)decimalMinutes;

            // Extract the decimal part of the minutes
            double decimalSeconds = (decimalMinutes - minutes) * 60;
            seconds = (int)decimalSeconds;
        }


        public static void ConvertDMSToDecimal(int degree, int minute, int second, out double decimalDegree)
        {
            decimalDegree = degree + (minute / 60) + (second / 3600);
        }

        public static void ConvertStrDMSToDDMMSS(string degrees, out int degree, out int minutes, out int seconds)
        {
            string[] parts = degrees.Split('°', '\'', '\'');
            degree = int.Parse(parts[0]);
            minutes = int.Parse(parts[1]);
            seconds = int.Parse(parts[2]);

        }
    }
}
