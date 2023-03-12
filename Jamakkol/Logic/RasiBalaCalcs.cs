using System.Data;
using System.Text.RegularExpressions;

namespace Jamakkol.Logic
{
    public static class RasiBalaCalcs
    {
        public static DataTable ShiroPrustoUbhayodaya(int udayam, string udayamTextboxContent)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Aanalsis Point", typeof(string));
            dt.Columns.Add("Result", typeof(string));                      
            dt.Columns.Add("Comments", typeof(string));                      
            int risiginSymbol = RisingSymbol(udayam);
            if (udayamTextboxContent.Contains("Veedhi"))
                udayamTextboxContent = udayamTextboxContent.Replace("Veedhi\r\n", "");
          
                bool containsUdayam = Regex.IsMatch(udayamTextboxContent, @"\b(Udayam)\b");
                bool successPlanets = Regex.IsMatch(udayamTextboxContent, @"\b(Me|MeC|MeR|Ju|JuC|JuR|Ve|VeC|VeR|Ra)\b");
                bool failurePlanets = Regex.IsMatch(udayamTextboxContent, @"\b(Su|Ma|MaC|MaR|Sa|SaC|SaR)\b");
                bool successAfterDelay = Regex.IsMatch(udayamTextboxContent, @"\b(Mo|Ke)\b");
                bool kavippu = Regex.IsMatch(udayamTextboxContent, @"\b(Kavippu)\b");
           
            //Note: We don't check planet condition like planet is in own, exalted or enemey's sign etc
            //if there are no planets sitting in udayam Sirshodaya sign i.e. Gemini, Leo, Virgo, Libra, Scorpio and Aquarius then success
            //if there are no planets sitting in udayam Prushtodaya sign i.e. Aries, Taurus, Cancer, Sagittarius, and Capricorn, then failure
            //if there are no planets sitting in udayam Siroprusthodaya sign i.e. Pisces, then success after delay
            if (containsUdayam && !successPlanets && !failurePlanets && !successAfterDelay && risiginSymbol == 1)
                {
                    dt.Rows.Add(RisingSignCalled(risiginSymbol), "Success", "No planets exists with Udayam");
                }
                if (containsUdayam && !successPlanets && !failurePlanets && !successAfterDelay && risiginSymbol == 2)
                {
                    dt.Rows.Add(RisingSignCalled(risiginSymbol), "Failure", "No planets exists with Udayam");
                }
                if (containsUdayam && !successAfterDelay && !failurePlanets && !successPlanets && risiginSymbol == 3)
                {
                    dt.Rows.Add(RisingSignCalled(risiginSymbol), "Success after delay", "No planets exists with Udayam");
                }

            //if planets Me|MeC|MeR|Ju|JuC|JuR|Ve|VeC|VeR|Ra| posited with udayam then success in any of risign symbols siro, pristo or siraprusto
            if (containsUdayam && successPlanets && !failurePlanets && !successAfterDelay)
                {
                    dt.Rows.Add(RisingSignCalled(risiginSymbol), "Success", "Only Sirshodaya planets with Udayam");
                }

            //if planets Su|Ma|MaC|MaR|Sa|SaC|SaR posited with udayam then indicates failure in any of risign symbols siro, pristo or siraprusto
            if (containsUdayam && failurePlanets && !successPlanets && !successAfterDelay)
                {
                    dt.Rows.Add(RisingSignCalled(risiginSymbol), "Failure", "Only Prushtodaya planets with Udayam");
                }

            //if planets Mo|Ke posited with udayam then indicates success after delay in any of risign symbols siro, pristo or siraprusto
            if (containsUdayam && successAfterDelay && !failurePlanets && !successPlanets)
            {
                dt.Rows.Add(RisingSignCalled(risiginSymbol), "Success after dealy", "Only Srioprushtodaya planets with Udayam");
            }

            //In case if combination of planets then check the strength of the planets if more prushtodaya planets then failure, if more sishodaya then success
            //In case of more Siroprushtodaya then success after delay
            if (containsUdayam && failurePlanets && successPlanets && successAfterDelay)
                {
                    dt.Rows.Add(RisingSignCalled(risiginSymbol), "Check strength", "Siro, Prushto and Siroprushto planets exists with Udayam");
                }
            if (containsUdayam && failurePlanets && successPlanets && !successAfterDelay)
            {
                dt.Rows.Add(RisingSignCalled(risiginSymbol), "Check strength", "Siro, Prushto and Siroprushto planets exists with Udayam");
            }
            if (containsUdayam && failurePlanets && !successPlanets && successAfterDelay)
            {
                dt.Rows.Add(RisingSignCalled(risiginSymbol), "Check strength", "Siro, Prushto and Siroprushto planets exists with Udayam");
            }

            if (containsUdayam && !failurePlanets && successPlanets && successAfterDelay)
            {
                dt.Rows.Add(RisingSignCalled(risiginSymbol), "Check strength", "Siro, Prushto and Siroprushto planets exists with Udayam");
            }

            if(dt.Rows.Count == 0)
            {
                dt.Rows.Add(RisingSignCalled(risiginSymbol), "No result", "check and adjust the code logic");
            }

            if(dt.Rows.Count == 1 && kavippu)
            {
                DataRow row = dt.Rows[0];
                dt.Rows.Remove(row);
                dt.Rows.Add(RisingSignCalled(risiginSymbol), "Failure", "Kavippu with Udayam");
            }
           

            return dt;
        }

        private static string RisingSignCalled(int balaNumber)
        {
            switch(balaNumber)
            {
                case 1:
                    return "Sirshodaya Rasi";
                case 2:
                    return "Prushtodaya Rasi";
                case 3:
                    return "Srioprushtodaya Rasi";
            }
            return "Check manually.";
        }

        private static int RisingSymbol(int udayam)
        {
            switch (udayam)
            {
                case 1:
                    return 2;                    
                case 2:
                    return 2;                    
                case 3:
                    return 1;                    
                case 4:
                    return 2;                    
                case 5:
                    return 1;                    
                case 6:
                    return 1;                    
                case 7:
                    return 1;                    
                case 8:
                    return 1;                    
                case 9:
                    return 2;                    
                case 10:
                    return 2;                    
                case 11:
                    return 1;                    
                case 12:
                    return 3;                    
                default:
                    return 0;
                    
            }
        }
    }
}
