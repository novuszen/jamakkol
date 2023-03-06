using HtmlAgilityPack;
using System.Data;

namespace Jamakkol.DrikPanchang
{

    public class DailyPanchang
    {
  //      private DateTimePicker _datePicker;
        private ComboBox _hrsComboBox;
        private ComboBox _minsComboBox;
        public async Task<DataTable> GetPanchang(string GeoNameId, string formattedDate)
        {
            Form1 form1 = new Form1();
           // DateTime selectedDate = form1.SelectedDate; // Get the selected date as a DateTime object.
            //string formattedDate = selectedDate.ToString("dd/MM/yyyy"); // Format the date in the "yyyy-MM-dd" format.
            string formattedTime = $"{form1.SelectedHour}:{form1.SelectedMinutes}:00";
            //string GeoNameId = form1.GeoNameId.ToString();
            string[] innerTextContent, innerTextContent1, innerTextContent2, innerTextContent3;
            string unicodeString;
            form1.PanchangData = new DataTable();
            // Set the URL of the web page to scrape
            string url = $"https://www.drikpanchang.com/panchang/day-panchang.html?geoname-id={GeoNameId}&date={formattedDate}";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:150.0) Gecko/20100101 Firefox/150.0");

                using (HttpResponseMessage response = await client.GetAsync(url))
                {
                    using (HttpContent content = response.Content)
                    {
                        string html = await Task.Run(() => content.ReadAsStringAsync());

                        // Load the HTML string into an HtmlDocument object
                        HtmlAgilityPack.HtmlDocument htmlDoc = new HtmlAgilityPack.HtmlDocument();
                        htmlDoc.LoadHtml(html);

                        form1.PanchangData.Columns.Add("Sunrise", typeof(string));
                        form1.PanchangData.Columns.Add("Sunset", typeof(string));
                        form1.PanchangData.Columns.Add("Moonrise", typeof(string));
                        form1.PanchangData.Columns.Add("Moonset", typeof(string));
                        form1.PanchangData.Columns.Add("Day length", typeof(string));
                        form1.PanchangData.Columns.Add("Night length", typeof(string));
                        DataRow dataRow = form1.PanchangData.NewRow();
                        // Find the HTML table and extract the data
                        HtmlNodeCollection dpSunriseMoonriseCardWrapper = htmlDoc.DocumentNode.SelectNodes("//div[@class='dpSunriseMoonriseCardWrapper']//div[@class='dpTableCell dpTableValue']");
                        if (dpSunriseMoonriseCardWrapper != null)
                        {

                            //foreach (HtmlNode row in dpSunriseMoonriseCardWrapper)
                            //{
                            //if (row == table[0] || row == table[9] || row == table[10] || row == table[11])
                            //{
                            //    continue;
                            //}
                            //unicodeString = System.Net.WebUtility.HtmlDecode(row.InnerText);
                            //innerTextContent = StringExtensions.SplitString(unicodeString);
                            //innerTextContent1 = StringExtensions.SplitString2(innerTextContent[0].Replace(" 🔥", "C ").Replace(" ↺", "R "));
                            //innerTextContent2 = StringExtensions.SplitString3(innerTextContent[1]);
                            //innerTextContent3 = StringExtensions.SplitString4(innerTextContent2[2]);
                            dataRow["Sunrise"] = dpSunriseMoonriseCardWrapper[0].InnerText;
                            dataRow["Sunset"] = dpSunriseMoonriseCardWrapper[1].InnerText;
                            dataRow["Moonrise"] = dpSunriseMoonriseCardWrapper[2].InnerText;
                            dataRow["Moonset"] = dpSunriseMoonriseCardWrapper[3].InnerText;
                                //object[] r = { row.InnerText };

                                //for (int i = 0; i < Math.Min(r.Length, 7); i++)
                                //{
                                //    dataRow[i] = r[i];
                                //}
                                
                                //if (row == table[13])
                                //    break;
                            //}
                        }

                        HtmlNodeCollection dpAyanaRituCardWrapper = htmlDoc.DocumentNode.SelectNodes("//div[@class='dpAyanaRituCardWrapper']//div[@class='dpTableCell dpTableValue']");
                        if (dpAyanaRituCardWrapper != null)
                        {
                            dataRow["Day length"] = dpAyanaRituCardWrapper[1].InnerText;
                            dataRow["Night length"] = dpAyanaRituCardWrapper[3].InnerText;
                        }
                        form1.PanchangData.Rows.Add(dataRow);
                    }
                }
            }
            return form1.PanchangData;            
            
        }
    }
}
