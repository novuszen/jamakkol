using CoordinateSharp;
using System.Data;
using System.Globalization;

namespace JamakkolWeb.Services
{
    public class SunriseSunsetService
    {
        public DataTable GetPanchang(double latitude, double longitude, DateTime localDate, int selectedHour, int selectedMinutes)
        {
            DataTable result = ComputeForDate(latitude, longitude, localDate);

            if (result.Rows[0]["Sunrise"].ToString() != "N/A")
            {
                DateTime sunriseValue = DateTime.ParseExact(result.Rows[0]["Sunrise"].ToString()!, "h:mm tt", CultureInfo.InvariantCulture);
                TimeSpan selectedTime = new TimeSpan(selectedHour, selectedMinutes, 0);
                if (selectedTime < sunriseValue.TimeOfDay)
                    result = ComputeForDate(latitude, longitude, localDate.AddDays(-1));
            }

            return result;
        }

        private DataTable ComputeForDate(double latitude, double longitude, DateTime localDate)
        {
            // CoordinateSharp expects UTC DateTime; pass noon UTC of the target date
            DateTime utcNoon = DateTime.SpecifyKind(localDate.Date.AddHours(12), DateTimeKind.Utc);

            EagerLoad el = new EagerLoad(EagerLoadType.Celestial);
            Coordinate coord = new Coordinate(latitude, longitude, utcNoon, el);
            Celestial cel = coord.CelestialInfo;

            DateTime? srRaw = cel.SunRise;
            DateTime? ssRaw = cel.SunSet;
            DateTime? mrRaw = cel.MoonRise;
            DateTime? msRaw = cel.MoonSet;

            // CoordinateSharp returns UTC; convert to local for display
            string sunrise = srRaw.HasValue ? DateTime.SpecifyKind(srRaw.Value, DateTimeKind.Utc).ToLocalTime().ToString("h:mm tt") : "N/A";
            string sunset  = ssRaw.HasValue ? DateTime.SpecifyKind(ssRaw.Value, DateTimeKind.Utc).ToLocalTime().ToString("h:mm tt") : "N/A";
            string moonrise = mrRaw.HasValue ? DateTime.SpecifyKind(mrRaw.Value, DateTimeKind.Utc).ToLocalTime().ToString("h:mm tt") : "N/A";
            string moonset  = msRaw.HasValue ? DateTime.SpecifyKind(msRaw.Value, DateTimeKind.Utc).ToLocalTime().ToString("h:mm tt") : "N/A";

            string dayLength = "N/A";
            string nightLength = "N/A";
            if (srRaw.HasValue && ssRaw.HasValue)
            {
                TimeSpan day = ssRaw.Value - srRaw.Value;
                if (day < TimeSpan.Zero) day = TimeSpan.FromHours(24) + day;
                TimeSpan night = TimeSpan.FromHours(24) - day;
                dayLength = FormatLength(day);
                nightLength = FormatLength(night);
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("Sunrise", typeof(string));
            dt.Columns.Add("Sunset", typeof(string));
            dt.Columns.Add("Moonrise", typeof(string));
            dt.Columns.Add("Moonset", typeof(string));
            dt.Columns.Add("Day length", typeof(string));
            dt.Columns.Add("Night length", typeof(string));

            DataRow row = dt.NewRow();
            row["Sunrise"]    = sunrise;
            row["Sunset"]     = sunset;
            row["Moonrise"]   = moonrise;
            row["Moonset"]    = moonset;
            row["Day length"] = dayLength;
            row["Night length"] = nightLength;
            dt.Rows.Add(row);
            return dt;
        }

        // Format as "H Hrs M Mins S Secs" — matches OuterPlanets/UdayamCalcs split parsing
        private static string FormatLength(TimeSpan ts)
        {
            int h = (int)ts.TotalHours;
            int m = ts.Minutes;
            int s = ts.Seconds;
            return $"{h} Hrs {m} Mins {s} Secs";
        }
    }
}
