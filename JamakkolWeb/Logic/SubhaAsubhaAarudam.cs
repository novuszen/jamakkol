using System.Data;
using System.Text.RegularExpressions;

namespace JamakkolWeb.Logic
{
    public static class SubhaAsubhaAarudam
    {
//Rasi from Leo to Capricorn belongs to Sun, if Udayam falls in anyone of that it is know to be Subha udayam and rest are Asubha udayam
//Aquarius to Cancer if Aarudam then it is called Subha Aarudam rest are asubha arudam
//At the time of questioning if both Uadayam and Aarudam are subh then it give favourable results
//At the time of questioning if both Uadayam and Aarudam are asubh then it give bad results
//No planets in Aarudam sign and Udayam sign then only this logic applicable

        public static DataTable SubhaAshubhaAarudam(int udayam, int aarudam, string udayamTextboxContent, string arudamTextboxContent)
        {
            if (udayamTextboxContent.Contains("Veedhi"))
                udayamTextboxContent = udayamTextboxContent.Replace("Veedhi\r\n", "");
            if (arudamTextboxContent.Contains("Veedhi"))
                arudamTextboxContent = arudamTextboxContent.Replace("Veedhi\r\n", "");
            //bool containsUdayam = Regex.IsMatch(udayamTextboxContent, @"\b(Udayam)\b");
            //bool containsUdayamWithArudam = Regex.IsMatch(udayamTextboxContent, @"\b(Aarudam)\b");            
            //bool containsArudam = Regex.IsMatch(arudamTextboxContent, @"\b(Aarudam)\b");
            //bool containsArudamWithUdayam = Regex.IsMatch(arudamTextboxContent, @"\b(Udayam)\b");
            bool planetsInUdayam = Regex.IsMatch(udayamTextboxContent, @"\b(Me|MeC|MeR|Ju|JuC|JuR|Ve|VeC|VeR|Ra|Su|Ma|MaC|MaR|Sa|SaC|SaR|Mo|Ke)\b");
            bool planetsInAarudam = Regex.IsMatch(arudamTextboxContent, @"\b(Me|MeC|MeR|Ju|JuC|JuR|Ve|VeC|VeR|Ra|Su|Ma|MaC|MaR|Sa|SaC|SaR|Mo|Ke)\b");
            bool kavippuWithAarudam = Regex.IsMatch(arudamTextboxContent, @"\b(Kavippu)\b");
            bool kavippuWithUdayam = Regex.IsMatch(udayamTextboxContent, @"\b(Kavippu)\b");

            DataTable dt = new DataTable();
            dt.Columns.Add("Aanalsis Point", typeof(string));
            dt.Columns.Add("Result", typeof(string));
            dt.Columns.Add("Comments", typeof(string));
            bool subhaUdayam = false;
            bool subhaAarudam = false;
            switch (udayam)
            {
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                case 10:
                    subhaUdayam=true;
                    break;
                default : subhaUdayam=false;
                    break;
            }
            switch (aarudam)
            {
                case 11:
                case 12:
                case 1:
                case 2:
                case 3:
                case 4:
                    subhaAarudam = true;
                    break;
                default:
                    subhaAarudam = false;
                    break;
            }

            if(subhaAarudam && subhaUdayam && !planetsInUdayam && !planetsInAarudam && !kavippuWithUdayam && !kavippuWithAarudam)
            {
                dt.Rows.Add("Shub Udayam & Shub Aarudam", "Success", "Favourable results can be expected");
            } else if (!subhaAarudam && !subhaUdayam && !planetsInUdayam && !planetsInAarudam && !kavippuWithUdayam && !kavippuWithAarudam)
            {
                dt.Rows.Add("Ashuba Udayam & Ashuba Aarudam", "Failure", "Not a favourable result");
            } else
            {
                dt.Rows.Add("Shuba or Ashuba Udayam & Aarudam", "N/A", "Not applicable, planets exists with udayam or aarudam");
            }
            return dt;
        }
    }
}
