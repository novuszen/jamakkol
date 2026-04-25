using SwissEphNet;
using System.Data;

namespace JamakkolWeb.Services
{
    public class PlanetaryService
    {
        private static readonly string[] SignAbbr = { "Ar", "Ta", "Ge", "Ca", "Le", "Vi", "Li", "Sc", "Sg", "Cp", "Aq", "Pi" };

        private static readonly string[] NakshatraNames = {
            "Aswini", "Bharani", "Krittika", "Rohini", "Mrigasira", "Ardra",
            "Punarvasu", "Pushya", "Aslesha", "Magha", "Poorva Phalguni", "Uttara Phalguni",
            "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha",
            "Moola", "Poorvashada", "Uttarashada", "Sravana", "Dhanishtha", "Shatabhisha",
            "Poorva Bhadrapada", "Uttara Bhadrapada", "Revati"
        };

        private static readonly string[] NakshatraLords = {
            "Ketu", "Venus", "Sun", "Moon", "Mars", "Rahu",
            "Jupiter", "Saturn", "Mercury", "Ketu", "Venus", "Sun",
            "Moon", "Mars", "Rahu", "Jupiter", "Saturn", "Mercury",
            "Ketu", "Venus", "Sun", "Moon", "Mars", "Rahu",
            "Jupiter", "Saturn", "Mercury"
        };

        // Sidereal longitudes of planets for given UT datetime + lat/lon
        public DataTable GetPlanetaryPositions(DateTime utcDateTime, double latitude, double longitude)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Planet", typeof(string));
            dt.Columns.Add("Sign", typeof(string));
            dt.Columns.Add("Nakshatra", typeof(string));
            dt.Columns.Add("Padam", typeof(string));
            dt.Columns.Add("Nakshatra Lord", typeof(string));
            dt.Columns.Add("Full Degree", typeof(string));

            using var swe = new SwissEph();
            swe.swe_set_ephe_path(null); // Moshier fallback (no files needed)
            swe.swe_set_sid_mode(SwissEph.SE_SIDM_LAHIRI, 0, 0);

            double julDay = swe.swe_julday(
                utcDateTime.Year, utcDateTime.Month, utcDateTime.Day,
                utcDateTime.Hour + utcDateTime.Minute / 60.0 + utcDateTime.Second / 3600.0,
                SwissEph.SE_GREG_CAL);

            var planets = new (int id, string abbr)[]
            {
                (SwissEph.SE_SUN, "Su"),
                (SwissEph.SE_MOON, "Mo"),
                (SwissEph.SE_MARS, "Ma"),
                (SwissEph.SE_MERCURY, "Me"),
                (SwissEph.SE_JUPITER, "Ju"),
                (SwissEph.SE_VENUS, "Ve"),
                (SwissEph.SE_SATURN, "Sa"),
                (SwissEph.SE_TRUE_NODE, "Ra"),
            };

            foreach (var (id, abbr) in planets)
            {
                double[] xx = new double[6];
                string serr = string.Empty;
                int flags = SwissEph.SEFLG_SIDEREAL | SwissEph.SEFLG_SPEED;
                int ret = swe.swe_calc_ut(julDay, id, flags, xx, ref serr);
                if (ret < 0) continue;

                bool isRetrograde = xx[3] < 0;
                bool isCombust = IsCombust(abbr, julDay, swe);
                string suffix = (isRetrograde && isCombust) ? "RC" : isRetrograde ? "R" : isCombust ? "C" : "";
                string planetLabel = abbr + suffix;

                AddPlanetRow(dt, julDay, swe, planetLabel, xx[0]);

                // Add Ketu opposite to Rahu
                if (abbr == "Ra")
                {
                    double ketuLong = (xx[0] + 180) % 360;
                    AddPlanetRow(dt, julDay, swe, "Ke", ketuLong);
                }
            }

            return dt;
        }

        private void AddPlanetRow(DataTable dt, double julDay, SwissEph swe, string planetLabel, double siderealLong)
        {
            int signIndex = (int)(siderealLong / 30);
            double degInSign = siderealLong % 30;
            int degInt = (int)degInSign;
            double fracMin = (degInSign - degInt) * 60;
            int minInt = (int)fracMin;
            int secInt = (int)((fracMin - minInt) * 60);

            int nakshatraIndex = (int)(siderealLong / (360.0 / 27));
            if (nakshatraIndex >= 27) nakshatraIndex = 26;
            int padam = (int)((siderealLong % (360.0 / 27)) / (360.0 / 108)) + 1;

            string signStr = $"{degInt}° {SignAbbr[signIndex % 12]} {minInt}′ {secInt}";
            string nakshatra = NakshatraNames[nakshatraIndex];
            string nakshatraLord = NakshatraLords[nakshatraIndex];

            DataRow row = dt.NewRow();
            row["Planet"] = planetLabel;
            row["Sign"] = signStr;
            row["Nakshatra"] = nakshatra;
            row["Padam"] = padam.ToString();
            row["Nakshatra Lord"] = nakshatraLord;
            row["Full Degree"] = siderealLong.ToString("F4", System.Globalization.CultureInfo.InvariantCulture);
            dt.Rows.Add(row);
        }

        private bool IsCombust(string abbr, double julDay, SwissEph swe)
        {
            if (abbr == "Su" || abbr == "Mo" || abbr == "Ra") return false;

            double[] sunXx = new double[6];
            string serr = string.Empty;
            swe.swe_calc_ut(julDay, SwissEph.SE_SUN, SwissEph.SEFLG_SIDEREAL, sunXx, ref serr);

            int planetId = abbr switch
            {
                "Ma" => SwissEph.SE_MARS,
                "Me" => SwissEph.SE_MERCURY,
                "Ju" => SwissEph.SE_JUPITER,
                "Ve" => SwissEph.SE_VENUS,
                "Sa" => SwissEph.SE_SATURN,
                _ => -1
            };
            if (planetId < 0) return false;

            double[] pXx = new double[6];
            swe.swe_calc_ut(julDay, planetId, SwissEph.SEFLG_SIDEREAL, pXx, ref serr);

            double diff = Math.Abs(pXx[0] - sunXx[0]);
            if (diff > 180) diff = 360 - diff;

            // Standard combust orbs
            return abbr switch
            {
                "Ma" => diff <= 17,
                "Me" => diff <= 14,
                "Ju" => diff <= 11,
                "Ve" => diff <= 10,
                "Sa" => diff <= 15,
                _ => false
            };
        }
    }
}
