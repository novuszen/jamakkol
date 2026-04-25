using JamakkolWeb.Extensions;
using System.Numerics;

namespace JamakkolWeb.Logic
{
    public static class KavippuCalcs
    {
        //Count from Aarudam to Veedhi  - note the number
        //Count from Udayam upto above calculation there it called Kavippu      
        public static int GetKavippuSign(int aarudam, int veedhi, int udayam)
        {
            //Count from Aarudam to Veedhi  - note the number
            int distance = 0;
            string[] zodiacSigns = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };

            int aarudamSign = Array.IndexOf(zodiacSigns, aarudam.ToString()) + 1;
            int veedhiSign = Array.IndexOf(zodiacSigns, veedhi.ToString()) + 1;

            int signsApart = (veedhi >= aarudam) ? (veedhi - aarudam + 1) : (12 - aarudam + veedhi + 1);
            //int targetNumber = (udayam + signsApart - 1) % 12 + 1;
            //string targetSign = zodiacSigns[targetNumber - 1];


            int targetNumber = (udayam + signsApart) % 12;

            if (targetNumber == 0)
            {
                targetNumber = 12;
            }

            if (targetNumber != 1)
            {
                targetNumber = targetNumber - 1;
            }


            return targetNumber;
        }

        public static string KavippuDegrees(int TimeOfAnalysis)
        {
            int degrees, minutes, seconds;
            double decimalDegrees=0;
            TimeSpan prasnaMinutesInTimespan = new TimeSpan(0, TimeOfAnalysis, 0);
            string kavippuDegrees = AarudamCalcs.AarudamDegrees(prasnaMinutesInTimespan);
            DegreesExtensions.ConvertStrDMSToDDMMSS(kavippuDegrees, out degrees, out minutes, out seconds); ;
            DegreesExtensions.ConvertDMSToDecimal(degrees, minutes, seconds, out decimalDegrees);
            decimalDegrees = 30 - decimalDegrees;
            DegreesExtensions.ConvertDecimalToDMS(decimalDegrees,out degrees, out minutes, out seconds);
            string finalDegrees = $"{degrees}° {minutes}' {seconds}''";
            return finalDegrees;

        }
    }
}

