using System.Data;

namespace JamakkolWeb.Logic
{
    public class VeedhiCalcs
    {
        public string SunVeedhi(DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (row["Planet"]?.ToString() == "Su")
                {
                    string[] columnValue = row["Sign"]?.ToString().Split(' ') ?? Array.Empty<string>();
                    if (columnValue.Length > 1)
                    {
                        string sign = columnValue[1];
                        if (sign.Contains("Ta") || sign.Contains("Ge") || sign.Contains("Ca") || sign.Contains("Le"))
                            return "Ar";
                        if (sign.Contains("Sc") || sign.Contains("Sg") || sign.Contains("Aq") || sign.Contains("Cp"))
                            return "Ge";
                        if (sign.Contains("Ar") || sign.Contains("Pi") || sign.Contains("Vi") || sign.Contains("Li"))
                            return "Ta";
                    }
                }
            }
            return string.Empty;
        }
    }
}
