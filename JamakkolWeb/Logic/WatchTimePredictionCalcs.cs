using JamakkolWeb.Extensions;
using System.Data;

namespace JamakkolWeb.Logic
{
    public static class WatchTimePredictionCalcs
    {
        //Hour is Udayam – hour is crossed 10 then Udayam is Capricorn
        //Minute hand is Arudam

        //        Rules:
        //If hour hand and minute hand are at same place whatever the question then 100% success
        //If hour hand and minute form 5 and 9 house then it is also success
        //If hour hand and minute are 3 and 11 also success
        //If hour hand and minute hand in 2 12 relation then failure
        //If hour hand and minute hand in 6 8  relation then failure
        //If hour hand and minute hand in 4 10  relation then failure
        //If hour hand and minute hand in 1 7  relation then delayed failure
        public static DataTable WatchTimePredication(int hour, int minutes, int udayam, int aarudam)
        {
            int hourHand = HourTimeSlot(hour);
            int minuteHand = MinuteTimeSlot(minutes);
            int countFormHourToMinute = ZoidacExtensions.CircularCount(hourHand, minuteHand);
            int countFormMinuteToHour = ZoidacExtensions.CircularCount(minuteHand, hourHand);
            DataTable dt = new DataTable();
            dt.Columns.Add("Aanalsis Point", typeof(string));
            dt.Columns.Add("Result", typeof(string));
            dt.Columns.Add("Comments", typeof(string));


             if ((countFormHourToMinute == 1 && countFormMinuteToHour == 5) ||
                (countFormHourToMinute == 1 && countFormMinuteToHour == 9) ||
                (countFormHourToMinute == 5 && countFormMinuteToHour == 1) ||
                (countFormHourToMinute == 5 && countFormMinuteToHour == 9) ||
                (countFormHourToMinute == 9 && countFormMinuteToHour == 1) ||
                (countFormHourToMinute == 9 && countFormMinuteToHour == 5) ||
                (countFormHourToMinute == 1 && countFormMinuteToHour == 1))
                {               
                    dt.Rows.Add("Watch Time Predication", "Success", $"Udayam (hour-{hour}), Arudam(minutes-{minutes}) are in 1, 5, 9 houses");               
                }
            else if ((countFormHourToMinute == 3 && countFormMinuteToHour == 11) ||
                (countFormHourToMinute == 11 && countFormMinuteToHour == 3))
                {                
                    dt.Rows.Add("Watch Time Predication", "Success", $"Udayam (hour-{hour}), Arudam(minutes-{minutes})  are in 3, 11 houses");
                }
            else if ((countFormHourToMinute == 2 && countFormMinuteToHour == 12) ||
                (countFormHourToMinute == 12 && countFormMinuteToHour == 2))
                {                
                    dt.Rows.Add("Watch Time Predication", "Failure", $"Udayam (hour-{hour}), Arudam(minutes-{minutes}) are in 2, 12 houses");
                }
            else if ((countFormHourToMinute == 6 && countFormMinuteToHour == 8) ||
                (countFormHourToMinute == 8 && countFormMinuteToHour == 6))
                {               
                    dt.Rows.Add("Watch Time Predication", "Failure", $"Udayam (hour-{hour}), Arudam(minutes-{minutes}) are in 6, 8 houses");             
                }
            else if ((countFormHourToMinute == 4 && countFormMinuteToHour == 10) ||
              (countFormHourToMinute == 10 && countFormMinuteToHour == 4))
                {
                    dt.Rows.Add("Watch Time Predication", "Failure", $"Udayam (hour-{hour}), Arudam(minutes-{minutes}) are in 4, 10 houses");             
                }
            else if ((countFormHourToMinute == 1 && countFormMinuteToHour == 7) ||
              (countFormHourToMinute == 7 && countFormMinuteToHour == 1))
                {
                    dt.Rows.Add("Watch Time Predication", "Delayed failure", $"Udayam (hour-{hour}), Arudam(minutes-{minutes}) are in 1, 7 houses");                
                }
            else
            {
                dt.Rows.Add("Watch Time Predication", "Check Manually", "Check the code logic");
            }

            return dt;
        }

        private static int HourTimeSlot(int hour)
        {
            switch (hour)
            {
                case int n when (n == 1):
                    return 1;

                case int n when (n == 2):
                    return 2;

                case int n when (n == 3):
                    return 3;

                case int n when (n == 4):
                    return 4;

                case int n when (n == 5):
                    return 5;

                case int n when (n == 6):
                    return 6;

                case int n when (n == 7):
                    return 7;

                case int n when (n == 8):
                    return 8;

                case int n when (n == 9):
                    return 9;

                case int n when (n == 10):
                    return 10;

                case int n when (n == 11):
                    return 11;

                case int n when (n == 12 || n == 0):
                    return 12;
            }
            return 0;
        }
        private static int MinuteTimeSlot(int minute)
        {
            switch (minute)
            {
                case int n when (n >= 0 && n <= 4):
                    return 1;
                    break;
                case int n when (n >= 5 && n <= 9):
                    return 2;
                    break;
                case int n when (n >= 10 && n <= 14):
                    return 3;
                    break;
                case int n when (n >= 15 && n <= 19):
                    return 4;
                    break;
                case int n when (n >= 20 && n <= 24):
                    return 5;
                    break;
                case int n when (n >= 25 && n <= 29):
                    return 6;
                    break;
                case int n when (n >= 30 && n <= 34):
                    return 7;
                    break;
                case int n when (n >= 35 && n <= 39):
                    return 8;
                    break;
                case int n when (n >= 40 && n <= 44):
                    return 9;
                    break;
                case int n when (n >= 45 && n <= 49):
                    return 10;
                    break;
                case int n when (n >= 50 && n <= 54):
                    return 11;
                    break;
                case int n when (n >= 55 && n <= 59):
                    return 12;
                    break;
            }
            return 0;
        }
    }
}

