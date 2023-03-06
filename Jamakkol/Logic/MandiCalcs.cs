using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace Jamakkol.Logic
{
    public class MandiCalcs
    {
        private DateTimePicker _datePicker;
        string sr = string.Empty;
        string ss = string.Empty;
        string[] selectedDate = null;
        string selectedTime = string.Empty;
        string transitSunDegrees;
        public void GetMandi(DataGridView dgv1, DataGridView dgv2, DataGridView dgv3, out int zodiac, out double finalZodiacDegrees, out bool isDayTime)
        {
             sr = dgv2.Rows[0].Cells["Sunrise"].Value.ToString();
             ss = dgv2.Rows[0].Cells["Sunset"].Value.ToString();

            selectedDate = dgv1.Rows[0].Cells["Date"].Value.ToString().Split(" ");
            selectedTime = selectedDate[1]; //+ ":" + selectedDate[2];
            DateTime dateTime = DateTime.ParseExact(selectedDate[0], "dd/MM/yyyy", CultureInfo.InvariantCulture);
            int year = dateTime.Year;
            int month = dateTime.Month;
            int day = dateTime.Day;

            DateTime date = new DateTime(year, month, day); // or DateTime.Now to use the current date
            string weekday = date.ToString("dddd");

            bool isDayTimeCheck = false;
            DateTime srTime = DateTime.ParseExact(sr, "hh:mm tt", CultureInfo.InvariantCulture);
            int srhour = srTime.Hour;
            int srminute = srTime.Minute;
            int srsecond = srTime.Second;
            DateTime ssTime = DateTime.ParseExact(ss, "hh:mm tt", CultureInfo.InvariantCulture);
            int sshour = ssTime.Hour;
            int ssminute = ssTime.Minute;
            int sssecond = ssTime.Second;
            // Set the sunrise and sunset times (example times for New York City)
            DateTime sunrise = new DateTime(year, month, day, srhour, srminute, sssecond); // 6:00 AM
            DateTime sunset = new DateTime(year, month, day, sshour, ssminute, sssecond); // 6:00 PM

            // Get the current time
            DateTime currentTime = DateTime.ParseExact(selectedDate[0] +" " + selectedTime, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            transitSunDegrees = SunFullDegrees(dgv3);
            // Check if the current time is between sunrise and sunset
            if (currentTime >= sunrise && currentTime <= sunset)
            {
                isDayTimeCheck = true;
            }
            else
            {
                isDayTimeCheck = false;
            }
            
            string mandiDegrees = MandiDegrees(weekday, isDayTimeCheck);
            GetZodiacSign(double.Parse(mandiDegrees), out zodiac, out finalZodiacDegrees);
            isDayTime = isDayTimeCheck;

        }

        public string SunFullDegrees(DataGridView sdgv)
        {
            string searchValue = "Surya";
            int desiredColumnIndex = 5; // index of the desired column (starting at 0)

            foreach (DataGridViewRow row in sdgv.Rows)
            {
                if (row.Cells[0].Value.ToString().Equals(searchValue))
                {
                    string[] columnValue = row.Cells[desiredColumnIndex].Value.ToString().Split(' ');

                    return columnValue[0];
                }
            }
            return null;
        }

        public string MandiDegrees(string weekday, bool isDayTime)
        {
            string finalDegrees = string.Empty;
            // Create DataTable and add columns
            DataTable dt = new DataTable();
            dt.Columns.Add("Day", typeof(string));
            dt.Columns.Add("DayDegrees", typeof(int));
            dt.Columns.Add("NightDegrees", typeof(int));

            // Add rows to DataTable
            dt.Rows.Add("Saturday", 12, 264);
            dt.Rows.Add("Friday", 36, 288);
            dt.Rows.Add("Thursday", 60, 312);
            dt.Rows.Add("Wednesday", 84, 336);
            dt.Rows.Add("Tuesday", 108, 192);
            dt.Rows.Add("Monday", 132, 216);
            dt.Rows.Add("Sunday", 156, 240);


            // Get the day or night degrees from the DataTable based on the weekday and time of day
            string degreesColumnName = isDayTime ? "DayDegrees" : "NightDegrees";
            DataRow row = dt.Rows.Cast<DataRow>().FirstOrDefault(r => r["Day"].ToString() == weekday && r[degreesColumnName] != DBNull.Value);

            // If there is a matching row, add the Sun degrees to the degrees value
            if (row != null)
            {
                int degrees = Convert.ToInt32(row[degreesColumnName]);
                finalDegrees = (degrees + double.Parse(transitSunDegrees)).ToString();
            }

            return finalDegrees;
        }

        public void GetZodiacSign(double degree, out int zoidac, out double adjustedDegree)
        {
            adjustedDegree = degree % 360;

            if (adjustedDegree < 0)
            {
                adjustedDegree += 360;
            }

            switch (Math.Floor(adjustedDegree / 30))
            {
                case 0: 
                    zoidac= 1; break;

                case 1: zoidac = 2;
                    break;
                case 2: zoidac = 3;
                    break;
                case 3: zoidac = 4;
                    break;
                case 4: zoidac = 5;
                    break;
                case 5: zoidac = 6;
                    break;
                case 6: zoidac = 7;
                    break;
                case 7: zoidac = 8;
                    break;
                case 8: zoidac = 9;
                    break;
                case 9: zoidac = 10;
                    break;
                case 10: zoidac = 11;
                    break;
                case 11: zoidac = 12;
                    break; 
                default: zoidac = 0;
                    break;
            }
        }
        public int SetMandi(string zoidac)
        {
            switch (zoidac)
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
    }
}
