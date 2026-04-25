using CoordinateSharp;
using System.Data;

namespace JamakkolWeb.Services
{
    public class SunriseSunsetService
    {
        /// <summary>
        /// Computes sunrise, sunset, moonrise, moonset, day length, night length
        /// from lat/lon and date. Returns DataTable matching original DrikPanchang format.
        /// </summary>
        public DataTable GetPanchang(double latitude, double longitude, DateTime date, int selectedHour, int selectedMinutes)
        {
            DataTable result = ComputeForDate(latitude, longitude, date);

            // If analysis time is before sunrise, use previous day
            DateTime sunriseValue = DateTime.ParseExact(result.Rows[0]["Sunrise"].ToString()!, "h:mm tt", System.Globalization.CultureInfo.InvariantCulture);
            TimeSpan selectedTime = new TimeSpan(selectedHour, selectedMinutes, 0);
            if (selectedTime < sunriseValue.TimeOfDay)
                result = ComputeForDate(latitude, longitude, date.AddDays(-1));

            return result;
        }

        private DataTable ComputeForDate(double latitude, double longitude, DateTime date)
        {
            EagerLoad el = new EagerLoad(EagerLoadType.Celestial);
            Coordinate coord = new Coordinate(latitude, longitude, date, el);
            Celestial cel = coord.CelestialInfo;

            DateTime? srRaw = cel.SunRise;
            DateTime? ssRaw = cel.SunSet;
            DateTime? mrRaw = cel.MoonRise;
            DateTime? msRaw = cel.MoonSet;

            string sunrise = srRaw.HasValue ? srRaw.Value.ToLocalTime().ToString("h:mm tt") : "N/A";
            string sunset = ssRaw.HasValue ? ssRaw.Value.ToLocalTime().ToString("h:mm tt") : "N/A";
            string moonrise = mrRaw.HasValue ? mrRaw.Value.ToLocalTime().ToString("h:mm tt") : "N/A";
            string moonset = msRaw.HasValue ? msRaw.Value.ToLocalTime().ToString("h:mm tt") : "N/A";

            string dayLength = "N/A";
            string nightLength = "N/A";
            if (srRaw.HasValue && ssRaw.HasValue)
            {
                TimeSpan day = ssRaw.Value - srRaw.Value;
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
            row["Sunrise"] = sunrise;
            row["Sunset"] = sunset;
            row["Moonrise"] = moonrise;
            row["Moonset"] = moonset;
            row["Day length"] = dayLength;
            row["Night length"] = nightLength;
            dt.Rows.Add(row);
            return dt;
        }

        // Format as "H Hrs M Mins S Secs" matching OuterPlanets/UdayamCalcs parsing
        private static string FormatLength(TimeSpan ts)
        {
            int h = (int)ts.TotalHours;
            int m = ts.Minutes;
            int s = ts.Seconds;
            return $"{h} Hrs {m} Mins {s} Secs";
        }
    }
}
