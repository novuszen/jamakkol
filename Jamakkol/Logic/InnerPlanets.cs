using System.Data;
using System.Text.RegularExpressions;

namespace Jamakkol.Logic
{
    public static class InnerPlanets
    {
        public static DataTable SetInnerPlanets(DataGridView dgv)
        {
            // Get the column index of the desired column
            int columnIndex = dgv.Columns["Sign"].Index;
            int planetsIndex = dgv.Columns["Planet"].Index;
            // Create a string array to hold the column values
            string[] LogitudeValues = new string[dgv.Rows.Count];
            string[] planetValues = new string[dgv.Rows.Count];
            // Loop through the rows and get the cell value for the specified column
            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                DataGridViewCell cell = dgv.Rows[i].Cells[columnIndex];
                LogitudeValues[i] = cell.Value != null ? cell.Value.ToString() : "";
            }

            // Loop through the rows and get the cell value for the specified column
            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                DataGridViewCell cell = dgv.Rows[i].Cells[planetsIndex];
                planetValues[i] = cell.Value != null ? cell.Value.ToString() : "";
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("Planet", typeof(string));
            dt.Columns.Add("Sign", typeof(string));
            dt.Columns.Add("Degrees", typeof(string));

            string pattern = @"(\d+°)\s+(\w+)\s+(\d+′\s+\d+)";
            int planetCount = 0;
            foreach (string str in LogitudeValues)
            {
                Match match = Regex.Match(str, pattern);
                if (match.Success)
                {
                    string sign = match.Groups[2].Value;
                    string degrees = match.Groups[1].Value + " " + match.Groups[3].Value;
                    dt.Rows.Add(planetValues[planetCount], sign, degrees);
                    planetCount++;
                }
                else
                {
                    // handle case where pattern doesn't match
                }
            }
            return dt;
        }

        public static DataTable ChangeSankritNameToEnglish(DataTable dt)
        {
            // Iterate through each row in the datatable
            foreach (DataRow row in dt.Rows)
            {
                // Update the Sign column values
                string sign = row["Sign"].ToString();
                switch (sign)
                {
                    case string s when s.Contains("Mesh"):
                        row["Sign"] = s.Replace("Mesh", "Ar");
                        break;
                    case string s when s.Contains("Vibh"):
                        row["Sign"] = s.Replace("Vibh", "Ta");
                        break;
                    case string s when s.Contains("Mitu"):
                        row["Sign"] = s.Replace("Mitu", "Ge");
                        break;
                    case string s when s.Contains("Kark"):
                        row["Sign"] = s.Replace("Kark", "Ca");
                        break;
                    case string s when s.Contains("Simh"):
                        row["Sign"] = s.Replace("Simh", "Le");
                        break;
                    case string s when s.Contains("Kany"):
                        row["Sign"] = s.Replace("Kany", "Vi");                        
                        break;
                    case string s when s.Contains("Tula"):
                        row["Sign"] = s.Replace("Tula", "Li");
                        break;
                    case string s when s.Contains("Vish"):
                        row["Sign"] = s.Replace("Vish", "Sc");
                        break;
                    case string s when s.Contains("Dhan"):
                        row["Sign"] = s.Replace("Dhan", "Sg");
                        break;
                    case string s when s.Contains("Maka"):
                        row["Sign"] = s.Replace("Maka", "Cp");
                        break;
                    case string s when s.Contains("Kumb"):
                        row["Sign"] = s.Replace("Kumb", "Aq");
                        break;
                    case string s when s.Contains("Meen"):
                        row["Sign"] = s.Replace("Meen", "Pi");
                        break;
                    default:
                        break;
                }

                // Update the Planet column values
                string planet = row["Planet"].ToString();                
                switch (planet)
                {
                    case "Lagna":
                        row["Planet"] = "Asc";
                        break;
                    case "Surya":
                        row["Planet"] = "Su";
                        break;
                    case "Chandra":
                        row["Planet"] = "Mo";
                        break;
                    case "Mangal":
                        row["Planet"] = "Ma";
                        break;
                    case "MangalR":
                        row["Planet"] = "MaR";
                        break;
                    case "MangalC":
                        row["Planet"] = "MaC";
                        break;
                    case "MangalRC":
                        row["Planet"] = "MaRC";
                        break;
                    case "Budha":
                        row["Planet"] = "Me";
                        break;
                    case "BudhaC":
                        row["Planet"] = "MeC";
                        break;
                    case "BudhaR":
                        row["Planet"] = "MeR";
                        break;
                    case "BudhaRC":
                        row["Planet"] = "MeRC";
                        break;
                    case "Guru":
                        row["Planet"] = "Ju";
                        break;
                    case "GuruR":
                        row["Planet"] = "JuR";
                        break;
                    case "GuruRC":
                        row["Planet"] = "JuRC";
                        break;
                    case "GuruC":
                        row["Planet"] = "JuC";
                        break;
                    case "Shukra":
                        row["Planet"] = "Ve";
                        break;
                    case "ShukraR":
                        row["Planet"] = "VeR";
                        break;
                    case "ShukraC":
                        row["Planet"] = "VeC";
                        break;
                    case "ShukraRC":
                        row["Planet"] = "VeRC";
                        break;
                    case "Shani":
                        row["Planet"] = "Sa";
                        break;
                    case "ShaniR":
                        row["Planet"] = "SaR";
                        break;
                    case "ShaniC":
                        row["Planet"] = "SaC";
                        break;
                    case "ShaniRC":
                        row["Planet"] = "SaRC";
                        break;
                    case "Rahu":
                        row["Planet"] = "Ra";
                        break;
                    case "RahuR":
                        row["Planet"] = "Ra";
                        break;
                    case "Ketu":
                        row["Planet"] = "Ke";
                        break;
                    case "KetuR":
                        row["Planet"] = "Ke";
                        break;
                    default:
                        break;
                }
                string lord = row["Nakshatra Lord"].ToString();
                switch (lord)
                {
                    case "Surya":
                        row["Nakshatra Lord"] = "Sun";
                        break;
                    case "Chandra":
                        row["Nakshatra Lord"] = "Moon";
                        break;
                    case "Mangal":
                        row["Nakshatra Lord"] = "Mars";
                        break;
                    case "Budha":
                        row["Nakshatra Lord"] = "Mercury";
                        break;
                    case "Guru":
                        row["Nakshatra Lord"] = "Jupiter";
                        break;
                    case "Shukra":
                        row["Nakshatra Lord"] = "Venus";
                        break;
                    case "Shani":
                        row["Nakshatra Lord"] = "Saturn";
                        break;
                    case "Rahu":
                        row["Nakshatra Lord"] = "Rahu";
                        break;
                    case "Ketu":
                        row["Nakshatra Lord"] = "Ketu";
                        break;
                    default:
                        break;
                }
            }
            return dt;
        }

        public static int GetZodiacSignNumber(string sign)
        {
            switch (sign)
            {
                case "Ar":
                    return 1;
                case "Ta":
                    return 2;
                case "Ge":
                    return 3;
                case "Ca":
                    return 4;
                case "Le":
                    return 5;
                case "Vi":
                    return 6;
                case "Li":
                    return 7;
                case "Sc":
                    return 8;
                case "Sg":
                    return 9;
                case "Cp":
                    return 10;
                case "Aq":
                    return 11;
                case "Pi":
                    return 12;       
            }
            return 0;
        }
    }
}
