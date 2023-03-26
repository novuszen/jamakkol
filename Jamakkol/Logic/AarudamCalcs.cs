using Jamakkol.Extensions;
using System.Data;

namespace Jamakkol.Logic
{
    public class AarudamCalcs
    {
        private DataGridView? dataGridView;
        private Form1 _formData;
       // private int prasnaMinutes;
        private int slotStart, slotEnd;
        private string finalAaruda = string.Empty;
        public AarudamCalcs()
        {
            _formData = new Form1();
        }
        public string AarudaCalculate(int prasnaMinutes)
        {
            //prasnaMinutes = int.Parse(_formData.SelectedMinutes);
            //getTimeSlot(prasnaMinutes, out slotStart, out slotEnd);

            switch (prasnaMinutes)
            {
                case int n when (n >= 0 && n <=4):
                    finalAaruda = "Aries";
                    break;
                case int n when (n >= 5 && n <= 9):
                    finalAaruda = "Taurus";
                    break;
                case int n when (n >= 10 && n <= 14):
                    finalAaruda = "Gemini";
                    break;
                case int n when (n >= 15 && n <= 19):
                    finalAaruda = "Cancer";
                    break;
                case int n when (n >= 20 && n <= 24):
                    finalAaruda = "Leo";
                    break;
                case int n when (n >= 25 && n <= 29):
                    finalAaruda = "Virgo";
                    break;
                case int n when (n >= 30 && n <= 34):
                    finalAaruda = "Libra";
                    break;
                case int n when (n >= 35 && n <= 39):
                    finalAaruda = "Scorpio";
                    break;
                case int n when (n >= 40 && n <= 44):
                    finalAaruda = "Sagittarius";
                    break;
                case int n when (n >= 45 && n <= 49):
                    finalAaruda = "Capricorn";
                    break;
                case int n when (n >= 50 && n <= 54):
                    finalAaruda = "Aquarius";
                    break;
                case int n when (n >= 55 && n <= 59):
                    finalAaruda = "Pisces";
                    break;
            }
            TimeSpan prasnaMinutesInTimespan = new TimeSpan(0, prasnaMinutes, 0);
            string aarudamDegrees = AarudamDegrees(prasnaMinutesInTimespan);
            return setAarudam(finalAaruda).ToString() + "," + aarudamDegrees;
        }

        public int setAarudam(string aarudam)
        {
            switch(aarudam)
            {
                case "Aries":
                    //_formData.TextBox1Value = "Aaarudam\n";
                    return 1;
                case "Taurus":
                    //_formData.TextBox2Value = "Aaarudam\n";
                    return 2;
                case "Gemini":
                    //_formData.TextBox3Value = "Aaarudam\n";
                    return 3;
                    break;
                case "Cancer":
                    //_formData.TextBox4Value = "Aaarudam\n";
                    return 4;
                case "Leo":
                    //_formData.TextBox5Value = "Aaarudam\n";
                    return 5;
                case "Virgo":
                    //_formData.TextBox6Value = "Aaarudam\n";
                    return 6;                    
                case "Libra":
                    //_formData.TextBox7Value = "Aaarudam\n";
                    return 7;
                case "Scorpio":
                    //_formData.TextBox8Value = "Aaarudam\n";
                    return 8;
                case "Sagittarius":
                    //_formData.TextBox9Value = "Aaarudam\n";
                    return 9;                    
                case "Capricorn":
                    //_formData.TextBox10Value = "Aaarudam\n";
                    return 10;
                case "Aquarius":
                    //_formData.TextBox11Value = "Aaarudam\n";
                    return 11;
                case "Pisces":
                    //_formData.TextBox12Value = "Aaarudam\n";
                    return 12;
                default: return 0;
            }
        }
        public static string AarudamDegrees(TimeSpan timeOfAnalysis)
        {
            TimeSpan arudaDuration = new TimeSpan(0, 4, 60);
            int degree = 0, minutes = 0, seconds = 0;
            double degreesPerMinute = 30.0 / arudaDuration.TotalMinutes;
            DataTable dt = AarudamTimeSlots();// calculate the proportion
            foreach (DataRow row in dt.Rows)
            {
                TimeSpan aarudamStartingTimeSlot = (TimeSpan)row["Start"];
                TimeSpan aarudamEndingTimeSlot = (TimeSpan)row["End"];
                if (timeOfAnalysis >= aarudamStartingTimeSlot && timeOfAnalysis <= aarudamEndingTimeSlot)
                {
                    TimeSpan elapsedTime = timeOfAnalysis - aarudamStartingTimeSlot;
                    double planetTravelled = degreesPerMinute * elapsedTime.TotalMinutes;
                    DegreesExtensions.ConvertDecimalToDMS(planetTravelled, out degree, out minutes, out seconds);
                }
            }
             string finalDegrees= $"{degree}° { minutes}' {seconds}''";
            return finalDegrees;
        }

        private static DataTable AarudamTimeSlots()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Slot", typeof(int));
            dt.Columns.Add("Start", typeof(TimeSpan));
            dt.Columns.Add("End", typeof(TimeSpan));
            dt.Rows.Add(1, new TimeSpan(0, 0, 0), new TimeSpan(0, 4, 59));
            dt.Rows.Add(2, new TimeSpan(0, 5, 0), new TimeSpan(0, 9, 59));
            dt.Rows.Add(3, new TimeSpan(0, 10, 0), new TimeSpan(0, 14, 59));
            dt.Rows.Add(4, new TimeSpan(0, 15, 0), new TimeSpan(0, 19, 59));
            dt.Rows.Add(5, new TimeSpan(0, 20, 0), new TimeSpan(0, 24, 59));
            dt.Rows.Add(6, new TimeSpan(0, 25, 0), new TimeSpan(0, 29, 59));
            dt.Rows.Add(7, new TimeSpan(0, 30, 0), new TimeSpan(0, 34, 59));
            dt.Rows.Add(8, new TimeSpan(0, 35, 0), new TimeSpan(0, 39, 59));
            dt.Rows.Add(9, new TimeSpan(0, 40, 0), new TimeSpan(0, 44, 59));
            dt.Rows.Add(10, new TimeSpan(0, 45, 0), new TimeSpan(0, 49, 59));
            dt.Rows.Add(11, new TimeSpan(0, 50, 0), new TimeSpan(0, 54, 59));
            dt.Rows.Add(11, new TimeSpan(0, 55, 0), new TimeSpan(0, 59, 59));
            return dt;
        }
    }
}
