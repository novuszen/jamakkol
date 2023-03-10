using System.Numerics;

namespace Jamakkol.Logic
{
    public static class KavippuCalcs
    {
        //Count from Aarudam to Veedhi  - note the number
        //Count from Udayam upto above calculation there it called Kavippu      
        public static int GetKavippuSign(int aarudam, int veedhi, int udayam)
        {
            //Count from Aarudam to Veedhi  - note the number
            int distance =0;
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

            if(targetNumber != 1)
            {             
                targetNumber = targetNumber - 1;
            }


            return targetNumber;
        }
    }
}
