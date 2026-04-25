using System.Data;
using System.Globalization;

namespace JamakkolWeb.Logic
{
    public class MandiCalcs
    {
        string sr = string.Empty;
        string ss = string.Empty;
        string[] selectedDate = null;
        string selectedTime = string.Empty;
        string transitSunDegrees;

        public void GetMandi(DataTable dgv1, DataTable dgv2, DataTable dgv3, out int zodiac, out double finalZodiacDegrees, out bool isDayTime)
        {
            sr = dgv2.Rows[0]["Sunrise"].ToString();
            ss = dgv2.Rows[0]["Sunset"].ToString();

            selectedDate = dgv1.Rows[0]["Date"].ToString().Split(" ");
            selectedTime = selectedDate[1];
            DateTime dateTime = DateTime.ParseExact(selectedDate[0], "dd/MM/yyyy", CultureInfo.InvariantCulture);
            int year = dateTime.Year;
            int month = dateTime.Month;
            int day = dateTime.Day;

            DateTime date = new DateTime(year, month, day);
            string weekday = date.ToString("dddd");

            DateTime srTime = DateTime.ParseExact(sr, "h:mm tt", CultureInfo.InvariantCulture);
            DateTime ssTime = DateTime.ParseExact(ss, "h:mm tt", CultureInfo.InvariantCulture);
            DateTime sunrise = new DateTime(year, month, day, srTime.Hour, srTime.Minute, srTime.Second);
            DateTime sunset = new DateTime(year, month, day, ssTime.Hour, ssTime.Minute, ssTime.Second);

            DateTime currentTime = DateTime.ParseExact(selectedDate[0] + " " + selectedTime, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            transitSunDegrees = SunFullDegrees(dgv3);

            isDayTime = currentTime >= sunrise && currentTime <= sunset;

            string mandiDegrees = MandiDegrees(weekday, isDayTime);
            GetZodiacSign(double.Parse(mandiDegrees, CultureInfo.InvariantCulture), out zodiac, out finalZodiacDegrees);
        }

        public string SunFullDegrees(DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (row[0]?.ToString() == "Su")
                {
                    string[] columnValue = row[5]?.ToString().Split(' ') ?? Array.Empty<string>();
                    return columnValue.Length > 0 ? columnValue[0] : "0";
                }
            }
            return "0";
        }

        public string MandiDegrees(string weekday, bool isDayTime)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Day", typeof(string));
            dt.Columns.Add("DayDegrees", typeof(int));
            dt.Columns.Add("NightDegrees", typeof(int));

            dt.Rows.Add("Saturday", 12, 264);
            dt.Rows.Add("Friday", 36, 288);
            dt.Rows.Add("Thursday", 60, 312);
            dt.Rows.Add("Wednesday", 84, 336);
            dt.Rows.Add("Tuesday", 108, 192);
            dt.Rows.Add("Monday", 132, 216);
            dt.Rows.Add("Sunday", 156, 240);

            string degreesColumnName = isDayTime ? "DayDegrees" : "NightDegrees";
            DataRow row = dt.Rows.Cast<DataRow>().FirstOrDefault(r => r["Day"].ToString() == weekday && r[degreesColumnName] != DBNull.Value);

            if (row != null)
            {
                int degrees = Convert.ToInt32(row[degreesColumnName]);
                return (degrees + double.Parse(transitSunDegrees, CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture);
            }
            return "0";
        }

        public void GetZodiacSign(double degree, out int zoidac, out double adjustedDegree)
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
