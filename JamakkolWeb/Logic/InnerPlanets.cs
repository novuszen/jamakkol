using System.Data;
using System.Text.RegularExpressions;

namespace JamakkolWeb.Logic
{
    public static class InnerPlanets
    {
        public static DataTable SetInnerPlanets(DataTable dt)
        {
            DataTable result = new DataTable();
            result.Columns.Add("Planet", typeof(string));
            result.Columns.Add("Sign", typeof(string));
            result.Columns.Add("Degrees", typeof(string));

            string pattern = @"(\d+°)\s+(\w+)\s+(\d+′\s+\d+)";
            foreach (DataRow row in dt.Rows)
            {
                string signValue = row["Sign"]?.ToString() ?? "";
                string planetValue = row["Planet"]?.ToString() ?? "";
                Match match = Regex.Match(signValue, pattern);
                if (match.Success)
                {
                    string sign = match.Groups[2].Value;
                    string degrees = match.Groups[1].Value + " " + match.Groups[3].Value;
                    result.Rows.Add(planetValue, sign, degrees);
                }
            }
            return result;
        }

        public static DataTable ChangeSankritNameToEnglish(DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                string sign = row["Sign"].ToString();
                switch (sign)
                {
                    case string s when s.Contains("Mesh"): row["Sign"] = s.Replace("Mesh", "Ar"); break;
                    case string s when s.Contains("Vibh"): row["Sign"] = s.Replace("Vibh", "Ta"); break;
                    case string s when s.Contains("Mitu"): row["Sign"] = s.Replace("Mitu", "Ge"); break;
                    case string s when s.Contains("Kark"): row["Sign"] = s.Replace("Kark", "Ca"); break;
                    case string s when s.Contains("Simh"): row["Sign"] = s.Replace("Simh", "Le"); break;
                    case string s when s.Contains("Kany"): row["Sign"] = s.Replace("Kany", "Vi"); break;
                    case string s when s.Contains("Tula"): row["Sign"] = s.Replace("Tula", "Li"); break;
                    case string s when s.Contains("Vish"): row["Sign"] = s.Replace("Vish", "Sc"); break;
                    case string s when s.Contains("Dhan"): row["Sign"] = s.Replace("Dhan", "Sg"); break;
                    case string s when s.Contains("Maka"): row["Sign"] = s.Replace("Maka", "Cp"); break;
                    case string s when s.Contains("Kumb"): row["Sign"] = s.Replace("Kumb", "Aq"); break;
                    case string s when s.Contains("Meen"): row["Sign"] = s.Replace("Meen", "Pi"); break;
                    default: break;
                }

                string planet = row["Planet"].ToString();
                row["Planet"] = planet switch
                {
                    "Lagna" => "Asc",
                    "Surya" => "Su",
                    "Chandra" => "Mo",
                    "Mangal" => "Ma", "MangalR" => "MaR", "MangalC" => "MaC", "MangalRC" => "MaRC",
                    "Budha" => "Me", "BudhaC" => "MeC", "BudhaR" => "MeR", "BudhaRC" => "MeRC",
                    "Guru" => "Ju", "GuruR" => "JuR", "GuruRC" => "JuRC", "GuruC" => "JuC",
                    "Shukra" => "Ve", "ShukraR" => "VeR", "ShukraC" => "VeC", "ShukraRC" => "VeRC",
                    "Shani" => "Sa", "ShaniR" => "SaR", "ShaniC" => "SaC", "ShaniRC" => "SaRC",
                    "Rahu" => "Ra", "RahuR" => "Ra",
                    "Ketu" => "Ke", "KetuR" => "Ke",
                    _ => planet
                };

                if (dt.Columns.Contains("Nakshatra Lord"))
                {
                    string lord = row["Nakshatra Lord"].ToString();
                    row["Nakshatra Lord"] = lord switch
                    {
                        "Surya" => "Sun", "Chandra" => "Moon", "Mangal" => "Mars",
                        "Budha" => "Mercury", "Guru" => "Jupiter", "Shukra" => "Venus",
                        "Shani" => "Saturn", "Rahu" => "Rahu", "Ketu" => "Ketu",
                        _ => lord
                    };
                }
            }
            return dt;
        }

        public static int GetZodiacSignNumber(string sign)
        {
            return sign switch
            {
                "Ar" => 1, "Ta" => 2, "Ge" => 3, "Ca" => 4,
                "Le" => 5, "Vi" => 6, "Li" => 7, "Sc" => 8,
                "Sg" => 9, "Cp" => 10, "Aq" => 11, "Pi" => 12,
                _ => 0
            };
        }
    }
}
