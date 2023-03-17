using HtmlAgilityPack;
using System.Data;
using System.Globalization;

namespace Jamakkol.DrikPanchang
{

    public class DailyPanchang
    {
  //      private DateTimePicker _datePicker;
        private int _selectedHr;
        private int _selectedMins;
        private Form1 _form1;
        private DataTable PanchangData;
        public DailyPanchang(Form1 form)
        {
            _form1 = form;
        }
        public async Task<DataTable> GetPanchang(string GeoNameId, string formattedDate)
        {

            _selectedHr = int.Parse(_form1.ComboBoxHours().SelectedItem.ToString());
            _selectedMins = int.Parse(_form1.ComboBoxMinutes().SelectedItem.ToString());

            string formattedTime = $"{_form1.ComboBoxHours().SelectedItem}:{_form1.ComboBoxMinutes().SelectedItem}:00";
            TimeSpan selectedTime = new TimeSpan(_selectedHr, _selectedMins, 0);

            //Get panchang data to a datatable
            PanchangData = await getData(GeoNameId, formattedDate);

           
            // get the value from row 0, column 'columnName' of the DataTable
            DateTime sunriseValue = DateTime.ParseExact(PanchangData.Rows[0]["Sunrise"].ToString(), "hh:mm tt", CultureInfo.InvariantCulture);

           //In case if the Time of analya is less than sunrise time then take the previous day sunrise and sunset times 
                // compare the TimeSpan value with the currentTime value
                if (selectedTime < sunriseValue.TimeOfDay)
                {
                    PanchangData = null;
                    DateTime currentDate = DateTime.ParseExact(formattedDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddDays(-1);
                    PanchangData = await getData(GeoNameId, currentDate.ToString("dd/MM/yyyy"));

                    // the value is less than the currentTime value
                    // do something here
                }     

            return PanchangData;            
            
        }

        public async Task<DataTable> getData(string GeoNameId, string formattedDate)
        {
            // Set the URL of the web page to scrape
            string url = $"https://www.drikpanchang.com/panchang/day-panchang.html?geoname-id={GeoNameId}&date={formattedDate}";
            HtmlNodeCollection dpSunriseMoonriseCardWrapper;
            HtmlNodeCollection dpAyanaRituCardWrapper;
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
                        // Find the HTML table to extract the data
                        dpSunriseMoonriseCardWrapper = htmlDoc.DocumentNode.SelectNodes("//div[@class='dpSunriseMoonriseCardWrapper']//div[@class='dpTableCell dpTableValue']");                        
                        dpAyanaRituCardWrapper = htmlDoc.DocumentNode.SelectNodes("//div[@class='dpAyanaRituCardWrapper']//div[@class='dpTableCell dpTableValue']");
                        
                    }
                }
            }
            return WriteToDataTable(dpSunriseMoonriseCardWrapper, dpAyanaRituCardWrapper);
        }

        public DataTable WriteToDataTable(HtmlNodeCollection dpSunriseMoonriseCardWrapper, HtmlNodeCollection dpAyanaRituCardWrapper)
        {
            if(PanchangData == null)
                PanchangData = new DataTable();

            if (PanchangData.Columns.Count == 0)
            {
                PanchangData.Columns.Add("Sunrise", typeof(string));
                PanchangData.Columns.Add("Sunset", typeof(string));
                PanchangData.Columns.Add("Moonrise", typeof(string));
                PanchangData.Columns.Add("Moonset", typeof(string));
                PanchangData.Columns.Add("Day length", typeof(string));
                PanchangData.Columns.Add("Night length", typeof(string));
            }
            DataRow dataRow = PanchangData.NewRow();
            // Find and extract the data
            if (dpSunriseMoonriseCardWrapper != null)
            {
                dataRow["Sunrise"] = dpSunriseMoonriseCardWrapper[0].InnerText;
                dataRow["Sunset"] = dpSunriseMoonriseCardWrapper[1].InnerText;
                dataRow["Moonrise"] = dpSunriseMoonriseCardWrapper[2].InnerText;
                dataRow["Moonset"] = dpSunriseMoonriseCardWrapper[3].InnerText;
            }
            if (dpAyanaRituCardWrapper != null)
            {
                dataRow["Day length"] = dpAyanaRituCardWrapper[1].InnerText;
                dataRow["Night length"] = dpAyanaRituCardWrapper[3].InnerText;
            }
            PanchangData.Rows.Add(dataRow);

            return PanchangData;
        }
    }
}
