using HtmlAgilityPack;
using Jamakkol.DrikPanchang;
using Jamakkol.Extensions;
using Jamakkol.Logic;
using Microsoft.VisualBasic.FileIO;
using Newtonsoft.Json;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using ComboBox = System.Windows.Forms.ComboBox;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;
using TextBox = System.Windows.Forms.TextBox;

namespace Jamakkol
{
    public partial class Form1 : Form
    {
        bool isDayTime;

        // Declare a public property to access the DatePicker value
        public DateTime SelectedDate
        {
            get { return dateTimePicker1.Value; }
            set { dateTimePicker1.Value = value; }
        }

        public DataGridView SunriseSunset
        {
            get { return dataGridView2; }
        }

        public DataTable WorldCities;

        public string SelectedHour
        {
            get
            {
                int currentHour = DateTime.Now.Hour;
                string defaultValue = currentHour.ToString("D2"); // Format as two-digit string

                if (comboBoxHours.SelectedItem == null)
                {
                    if (comboBoxHours.Items.Contains(defaultValue))
                    {
                        return defaultValue;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return comboBoxHours.SelectedItem.ToString();
                }
            }
        }

        public string SelectedMinutes
        {
            get
            {
                int currentHour = DateTime.Now.Minute;
                string defaultValue = currentHour.ToString("D2"); // Format as two-digit string

                if (comboBoxMinutes.SelectedItem == null)
                {
                    if (comboBoxMinutes.Items.Contains(defaultValue))
                    {
                        return defaultValue;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return comboBoxMinutes.SelectedItem.ToString();
                }
            }
        }

        public string GeoNameId { get; set; }
        public string TextBox1Value
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }

        public string geoNameId;
        public ComboBox ComboBoxHours()
        {
            return comboBoxHours;
        }
        public ComboBox ComboBoxMinutes()
        {
            return comboBoxMinutes;
        }
        public Form1()
        {
            InitializeComponent();
            label2.Visible = false;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd";
            panel1.Invalidate();
            dataGridView3.Visible = false;
            dataGridView2.Visible = false;
            button1.Enabled = false;
        }

        private void OnDateTimePickerValueChanged(object sender, EventArgs e)
        {
            SelectedDate = dateTimePicker1.Value;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            DateTime dateTime = DateTime.Now; // Example DateTime object
            string timeString = dateTime.ToString("HH:mm");
            panel2.Visible = false;

            // Add the hours and minutes to separate ComboBoxes
            comboBoxHours.Text = timeString.Split(':')[0];
            comboBoxMinutes.Text = timeString.Split(':')[1];

            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            // Auto scale the Form and its controls
            this.AutoScaleMode = AutoScaleMode.Dpi;

            // Set the Form's size and position
            this.Width = Screen.PrimaryScreen.WorkingArea.Width;
            this.Height = Screen.PrimaryScreen.WorkingArea.Height;
            this.Left = 0;
            this.Top = 0;

            // Scale the Form's controls to match the screen DPI
            float dpi = Graphics.FromHwnd(this.Handle).DpiX;
            this.Scale(new SizeF(dpi / 96, dpi / 96));

            WorldCities = WorldCitiesToComboBox();
            LoadLocations();

            btnGetGeoCodes.Click += new EventHandler(btnGetGeoCodes_Click_1);
            btnGetGeoCodes.Click += new EventHandler(btnGetGeoCodes_Click);
            dataGridView1.DefaultCellStyle.ForeColor = Color.Blue;
            dataGridView1.DefaultCellStyle.BackColor = Color.Beige;
            dataGridView2.DefaultCellStyle.ForeColor = Color.Blue;
            dataGridView2.DefaultCellStyle.BackColor = Color.Beige;
            dataGridView3.DefaultCellStyle.ForeColor = Color.Blue;
            dataGridView3.DefaultCellStyle.BackColor = Color.Beige;
            txtLocation.Text = "Canberra, Australian Capital Territory, Australia";

            dataGridView1.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridView2.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridView3.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridView4.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
        }
        private void btnGetGeoCodes_Click_1(object sender, EventArgs e)
        {

            foreach (Control control in panel1.Controls)
            {
                if (control is TextBox)
                {
                    TextBox textBox = (TextBox)control;
                    textBox.Text = string.Empty;
                }
            }
            foreach (Control control in panel2.Controls)
            {
                if (control is TextBox)
                {
                    TextBox textBox = (TextBox)control;
                    textBox.Text = string.Empty;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView4.DataSource = null;
            // Loop through all the controls inside the panel
            foreach (Control control in panel1.Controls)
            {
                // Check if the control is a TextBox
                if (control is TextBox textBox)
                {
                    // Set the background color of the textbox to white
                    textBox.BackColor = Color.White;
                    textBox.ForeColor = Color.Black;
                }
            }
            DateTime formatedCurrentDate = TimeExtensions.FormatDate(dateTimePicker1.Value.Date, SelectedHour, SelectedMinutes);
            string? sunset = dataGridView2.Rows[dataGridView1.CurrentRow.Index].Cells["Sunset"].Value.ToString();
            string? sunrise = dataGridView2.Rows[dataGridView1.CurrentRow.Index].Cells["Sunrise"].Value.ToString();

            DateTime sunriseTime = DateTime.ParseExact(sunrise, "hh:mm tt", CultureInfo.InvariantCulture);
            DateTime sunsetTime = DateTime.ParseExact(sunset, "hh:mm tt", CultureInfo.InvariantCulture);
            //string sunset24Hour = sunsetTime.ToString("HH:mm");
            //string sunrise24Hour = sunriseTime.ToString("HH:mm");
            int sunsetHour = sunsetTime.Hour;
            int sunsetMinute = sunsetTime.Minute;
            int sunriseHour = sunriseTime.Hour;
            int sunriseMinute = sunriseTime.Minute;
            sunriseTime = TimeExtensions.FormatDate(dateTimePicker1.Value.Date, sunriseHour, sunriseMinute);
            sunsetTime = TimeExtensions.FormatDate(dateTimePicker1.Value.Date, sunsetHour, sunsetMinute);
            isDayTime = TimeExtensions.IsDaytime(formatedCurrentDate, sunriseTime, sunsetTime);

            foreach (Control control in panel1.Controls)
            {
                if (control is TextBox)
                {
                    TextBox textbox = (TextBox)control;
                    textbox.Text = string.Empty;
                }
            }
            int veedhiSignNo = GetSunVeedhi(dataGridView3);
            int aarudamSignNo = SetAarudam();
            SetMandi();
            //  CalculateJamamGrah(); //Old way of calculating
            int udayamSignNo = CalculateUdayamLagna(isDayTime);
            CalculateKavippu(aarudamSignNo, veedhiSignNo, udayamSignNo);
            Thread.Sleep(500);
            DataTable convertedDataGridView = new DataTable();
            if (dataGridView3.RowCount > 0)
            {
                convertedDataGridView = Conversions.DataGridViewToDataTable(dataGridView3);
                convertedDataGridView = InnerPlanets.ChangeSankritNameToEnglish(convertedDataGridView);
            }
            DataTable innerPlanets = InnerPlanets.SetInnerPlanets(dataGridView3);
            foreach (DataRow row in innerPlanets.Rows)
            {

                int signNo = InnerPlanets.GetZodiacSignNumber(row[1].ToString());
                AppendTextBoxValue(signNo, $"{row[0].ToString()} {row[2].ToString()}");

            }
            string udayamSingTextBoxContains = string.Empty;
            string aarudamSingTextBoxContains = string.Empty;
            foreach (Control control in panel1.Controls)
            {
                if (control is TextBox && control.Name == "textBox" + udayamSignNo)
                {
                    udayamSingTextBoxContains = control.Text;
                    break;
                }
            }
            DataTable shubhashubaTable = new DataTable();
            DataTable watchTimePredictionTable = new DataTable();
            foreach (Control control in panel1.Controls)
            {
                if (control is TextBox && control.Name == "textBox" + aarudamSignNo)
                {
                    aarudamSingTextBoxContains = control.Text;
                    break;
                }
            }
            ChangeTextBoxColor();
            dataGridView4.DataSource = RasiBalaCalcs.ShiroPrustoUbhayodaya(udayamSignNo, udayamSingTextBoxContains);
            shubhashubaTable = SubhaAsubhaAarudam.SubhaAshubhaAarudam(udayamSignNo, aarudamSignNo, udayamSingTextBoxContains, aarudamSingTextBoxContains);
            watchTimePredictionTable = WatchTimePredictionCalcs.WatchTimePredication(TimeExtensions.HHTohh(comboBoxHours.Text), int.Parse(comboBoxMinutes.Text), udayamSignNo, aarudamSignNo);

            DataTable existingDataTable = (DataTable)dataGridView4.DataSource;
            existingDataTable.ImportRow(shubhashubaTable.Rows[0]);
            existingDataTable.ImportRow(watchTimePredictionTable.Rows[0]);
            dataGridView4.DataSource = existingDataTable;
            dataGridView4.ClearSelection();
            dataGridView4.DefaultCellStyle.ForeColor = Color.Blue;
            dataGridView4.DefaultCellStyle.BackColor = Color.Beige;
            dataGridView4.AutoResizeColumns();

            //JamaGrah duration
            string? dayLength = dataGridView2.CurrentRow.Cells["Day length"].Value.ToString();
            string? nightLength = dataGridView2.CurrentRow.Cells["Night length"].Value.ToString();
            List<string> finalJamaPlanets;
            DateTime currentDate = DateTime.ParseExact(dataGridView1.CurrentRow.Cells["Date"].Value.ToString(), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            TimeSpan currentTime = currentDate.TimeOfDay;

            if (isDayTime)
            {
                finalJamaPlanets = OuterPlanets.EachSignDurationBasedOn(currentDate, dayLength, sunriseTime, sunsetTime, currentTime, isDayTime);
            }
            else
            {
                finalJamaPlanets = OuterPlanets.EachSignDurationBasedOn(currentDate, nightLength, sunriseTime, sunsetTime, currentTime, isDayTime);

            }
            txtJamaGraha3.Text = finalJamaPlanets[0];
            txtJamaGraha4.Text = finalJamaPlanets[1];
            txtJamaGraha5.Text = finalJamaPlanets[2];
            txtJamaGraha6.Text = finalJamaPlanets[3];
            txtJamaGraha7.Text = finalJamaPlanets[4];
            txtJamaGraha8.Text = finalJamaPlanets[5];
            txtJamaGraha9.Text = finalJamaPlanets[6];
            txtJamaGraha10.Text = finalJamaPlanets[7];
            panel1.Visible = true;
            panel2.Visible = true;
            dataGridView4.Visible = true;
        }

        private void ChangeTextBoxColor()
        {
            foreach (Control control in panel1.Controls)
            {
                // Check if the control is a TextBox
                if (control is TextBox textBox)
                {
                    // Check if the textbox contains the search text
                    if (textBox.Text.Contains("Veedhi"))
                    {
                        // Set the background color of the matching textbox to yellow
                        textBox.BackColor = Color.Orange;
                    }
                    // Check if the textbox contains the search text
                    if (textBox.Text.Contains("Udayam"))
                    {
                        // Set the background color of the matching textbox to yellow
                        textBox.BackColor = Color.Yellow;
                    }
                    // Check if the textbox contains the search text
                    if (textBox.Text.Contains("Aarudam"))
                    {
                        // Set the background color of the matching textbox to yellow
                        textBox.BackColor = Color.PeachPuff;
                    }
                }
            }
            foreach (Control control in panel1.Controls)
            {
                // Check if the control is a TextBox
                if (control is TextBox textBox)
                {
                    // Check if the textbox contains the search text
                    if (textBox.Text.Contains("Kavippu"))
                    {
                        // Set the background color of the matching textbox to yellow
                        textBox.BackColor = Color.Red;
                        textBox.ForeColor = Color.White;
                    }
                }
            }
        }

        private void CalculateKavippu(int aarudam, int veedhi, int udayam)
        {
            string kvpDegrees = KavippuCalcs.KavippuDegrees(int.Parse(SelectedMinutes));

            int kavippuSign = KavippuCalcs.GetKavippuSign(aarudam, veedhi, udayam);
            AppendTextBoxValue(kavippuSign, $"Kavippu \n{kvpDegrees}");


        }
        private int CalculateUdayamLagna(bool isDaytime)
        {
            int zodiac;
            double degrees;
            int hour, min, sec;
            DataTable timeOfAnalysis = new DataTable();
            DataTable sunrisesunsetDetails = new DataTable();
            DataTable trasitPlanets = new DataTable();
            timeOfAnalysis = Conversions.DataGridViewToDataTable(dataGridView1); //Date and time of anyalsis - 'Date' columns
            sunrisesunsetDetails = Conversions.DataGridViewToDataTable(dataGridView2); // sunrise, sunset, day length, night length
            trasitPlanets = Conversions.DataGridViewToDataTable(dataGridView3); // tranist sun degrees

            UdayamCalcs.GetUdayamZodiaAndDegrees(timeOfAnalysis, sunrisesunsetDetails, trasitPlanets, isDayTime, out zodiac, out degrees);



            DegreesExtensions.ConvertDecimalToDMS(degrees, out hour, out min, out sec);

            AppendTextBoxValue(zodiac, $"Udayam \n{hour % 30}° {min}' {sec}''");
            return zodiac;

        }
        //Old method - calculates fixed time 6am-730 slot
        //private void CalculateJamamGrah()
        //{
        //    string weekday = SelectedDate.ToString("dddd");
        //    OuterPlanets jamaGraha = new OuterPlanets();
        //    List<string> order = jamaGraha.getJamaGraha(weekday, SelectedHour + ":" + SelectedMinutes, isDayTime);

        //    switch (order[1])
        //    {
        //        case "12":
        //            label3.Text = order[2];
        //            label4.Text = order[3];
        //            label5.Text = order[4];
        //            label6.Text = order[5];
        //            label7.Text = order[6];
        //            label8.Text = order[7];
        //            label9.Text = order[8];
        //            label10.Text = order[9];
        //            break;
        //        case "10":

        //            label4.Text = order[2];
        //            label5.Text = order[3];
        //            label6.Text = order[4];
        //            label7.Text = order[5];
        //            label8.Text = order[6];
        //            label9.Text = order[7];
        //            label10.Text = order[8];
        //            label3.Text = order[9];
        //            break;
        //        case "9":
        //            label5.Text = order[2];
        //            label6.Text = order[3];
        //            label7.Text = order[4];
        //            label8.Text = order[5];
        //            label9.Text = order[6];
        //            label10.Text = order[7];
        //            label3.Text = order[8];
        //            label4.Text = order[9];
        //            break;
        //        case "7":
        //            label6.Text = order[2];
        //            label7.Text = order[3];
        //            label8.Text = order[4];
        //            label9.Text = order[5];
        //            label10.Text = order[6];
        //            label3.Text = order[7];
        //            label4.Text = order[8];
        //            label5.Text = order[9];
        //            break;
        //        case "6":
        //            label7.Text = order[2];
        //            label8.Text = order[3];
        //            label9.Text = order[4];
        //            label10.Text = order[5];
        //            label3.Text = order[6];
        //            label4.Text = order[7];
        //            label5.Text = order[8];
        //            label6.Text = order[9];
        //            break;
        //        case "4":
        //            label8.Text = order[2];
        //            label9.Text = order[3];
        //            label10.Text = order[4];
        //            label3.Text = order[5];
        //            label4.Text = order[6];
        //            label5.Text = order[7];
        //            label6.Text = order[8];
        //            label7.Text = order[9];
        //            break;
        //        case "3":
        //            label9.Text = order[2];
        //            label10.Text = order[3];
        //            label3.Text = order[4];
        //            label4.Text = order[5];
        //            label5.Text = order[6];
        //            label6.Text = order[7];
        //            label7.Text = order[8];
        //            label8.Text = order[9];
        //            break;
        //        case "1":
        //            label10.Text = order[2];
        //            label3.Text = order[3];
        //            label4.Text = order[4];
        //            label5.Text = order[5];
        //            label6.Text = order[6];
        //            label7.Text = order[7];
        //            label8.Text = order[8];
        //            label9.Text = order[9];
        //            break;
        //    }
        //}


        private int GetSunVeedhi(DataGridView dataGridView)
        {
            VeedhiCalcs veedhiCalcs = new VeedhiCalcs();
            string veedhi = veedhiCalcs.SunVeedhi(dataGridView);
            switch (veedhi)
            {
                case "Ar":
                    AppendTextBoxValue(1, "Veedhi");
                    return 1;
                case "Ta":
                    AppendTextBoxValue(2, "Veedhi");
                    return 2;
                case "Ge":
                    AppendTextBoxValue(3, "Veedhi");
                    return 3;
                case "Ca":
                    AppendTextBoxValue(4, "Veedhi");
                    return 4;
                case "Le":
                    AppendTextBoxValue(5, "Veedhi");
                    return 5;
                case "Vi":
                    AppendTextBoxValue(6, "Veedhi");
                    return 6;
                case "Li":
                    AppendTextBoxValue(7, "Veedhi");
                    return 7;
                case "Sc":
                    AppendTextBoxValue(8, "Veedhi");
                    return 8;
                case "Sg":
                    AppendTextBoxValue(9, "Veedhi");
                    return 9;
                case "Cp":
                    AppendTextBoxValue(10, "Veedhi");
                    return 10;
                case "Aq":
                    AppendTextBoxValue(11, "Veedhi");
                    return 11;
                case "Pi":
                    AppendTextBoxValue(12, "Veedhi");
                    return 12;
                default:
                    return 0;
                    break;
            }
        }

        private async void btnGetGeoCodes_Click(object sender, EventArgs e)
        {
            DataTable PanchangData;
            dateTimePicker1.ValueChanged += new EventHandler(OnDateTimePickerValueChanged);
            string formattedDate = SelectedDate.ToString("dd/MM/yyyy");
            PanchangData = null;
            PanchangData = await GetSunriseSunSetV2(GeoNameId, formattedDate);
            dataGridView2.DataSource = PanchangData;
            dataGridView2.ClearSelection();
            dataGridView2.DefaultCellStyle.ForeColor = Color.Blue;
            dataGridView2.DefaultCellStyle.BackColor = Color.Beige;
            dataGridView2.AllowUserToAddRows = false;

            PanchangData = null;
            if (!string.IsNullOrEmpty(txtLocation.Text))
            {
                GetLatLan();
                Task t = GetPlanetaryPositions(GeoNameId);
                await t;
                while (!t.IsCompletedSuccessfully)
                {
                    Thread.Sleep(2000);
                }
            }
            else
            {
                label2.Visible = true;
            }
            dataGridView2.AutoResizeColumns();
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = true;
            button1.Enabled = true;

        }

        public int SetAarudam()
        {
            AarudamCalcs aarudamCalcs = new AarudamCalcs();
            string[] sign = aarudamCalcs.AarudaCalculate(int.Parse(SelectedMinutes)).Split(',');
            AppendTextBoxValue(int.Parse(sign[0]), $"Aarudam {sign[1]}");
            return int.Parse(sign[0]);
        }

        public void SetMandi()
        {
            int zoidac;
            double degrees;
            int hour, min, sec;
            MandiCalcs mandiCalcs = new MandiCalcs();
            mandiCalcs.GetMandi(dataGridView1, dataGridView2, dataGridView3, out zoidac, out degrees, out isDayTime);
            DegreesExtensions.ConvertDecimalToDMS(degrees, out hour, out min, out sec);

            AppendTextBoxValue(zoidac, $"Mandi \n{hour % 30}° {min}' {sec}''");
        }

        public void AppendTextBoxValue(int sign, string value)
        {
            switch (sign)
            {
                case 1:
                    textBox1.AppendText(value + Environment.NewLine);
                    break;
                case 2:
                    textBox2.AppendText(value + Environment.NewLine);
                    break;
                case 3:
                    textBox3.AppendText(value + Environment.NewLine);
                    break;
                case 4:
                    textBox4.AppendText(value + Environment.NewLine);
                    break;
                case 5:
                    textBox5.AppendText(value + Environment.NewLine);
                    break;
                case 6:
                    textBox6.AppendText(value + Environment.NewLine);
                    break;
                case 7:
                    textBox7.AppendText(value + Environment.NewLine);
                    break;
                case 8:
                    textBox8.AppendText(value + Environment.NewLine);
                    break;
                case 9:
                    textBox9.AppendText(value + Environment.NewLine);
                    break;
                case 10:
                    textBox10.AppendText(value + Environment.NewLine);
                    break;
                case 11:
                    textBox11.AppendText(value + Environment.NewLine);
                    break;
                case 12:
                    textBox12.AppendText(value + Environment.NewLine);
                    break;
            }

        }

        private async Task GetLatLan()
        {
            string latDirection = string.Empty;
            string lngDirection = string.Empty;
            string lat = string.Empty;
            string lng = string.Empty;
            DataTable dt = new DataTable();
            string locationName = txtLocation.Text;
            string date = dateTimePicker1.Value.Date.ToString("dd/MM/yyyy") + " " + comboBoxHours.SelectedItem + ":" + comboBoxMinutes.SelectedItem + ":" + "00";
            using var client = new HttpClient();
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "JamakkolApp/1.0 (personal astrology calculator)");
            var response = await Task.Run(() => client.GetAsync($"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(locationName)}&format=json&limit=1"));
            var responseBody = await Task.Run(() => response.Content.ReadAsStringAsync());
            var geoCodeModel = JsonConvert.DeserializeObject<List<GeoCode>>(responseBody);
            if (geoCodeModel.Count > 0)
            {

                foreach (var location in geoCodeModel)
                {
                    latDirection = location.lat.Contains("-") ? "SOUTH" : "NORTH";
                    lngDirection = location.lon.Contains("-") ? "WEST" : "EAST";
                    lat = location.lat;
                    lng = location.lon;
                    //dataGridView1.Rows.Add(location.lat, latDirection, location.lon, lngDirection, locationName, date);
                    break;

                }
                dt.Columns.Add("Latitude", typeof(string));
                dt.Columns.Add("Lat Direction", typeof(string));
                dt.Columns.Add("Longitude", typeof(string));
                dt.Columns.Add("Lng Direction", typeof(string));
                dt.Columns.Add("Place", typeof(string));
                dt.Columns.Add("Date", typeof(string));

                DataRow dataRow = dt.NewRow();
                object[] r = { lat, latDirection, lng, lngDirection, locationName, date };

                for (int i = 0; i < Math.Min(r.Length, 7); i++)
                {
                    dataRow[i] = r[i];
                }
                dt.Rows.Add(dataRow);
                dataGridView1.DataSource = dt;
                dataGridView1.ClearSelection();


            }
            else
            {
                label2.Visible = true;
            }
        }

        public DataTable WorldCitiesToComboBox()
        {
            return WorldCitiesCSVLoader.LoadCSVToDataTable();
        }

        public async Task GetPlanetaryPositions(string geoId)
        {
            DateTime selectedDate = dateTimePicker1.Value; // Get the selected date as a DateTime object.
            string formattedDate = selectedDate.ToString("dd/MM/yyyy"); // Format the date in the "yyyy-MM-dd" format.
            string formattedTime = $"{comboBoxHours.Text}:{comboBoxMinutes.Text}:00";
            string[] innerTextContent, innerTextContent1, innerTextContent2, innerTextContent3;
            string unicodeString;
            DataTable dt = new DataTable();
            // Set the URL of the web page to scrape
            string url = $"https://www.drikpanchang.com/planet/position/planetary-positions-sidereal.html?geoname-id={geoId}&date={formattedDate}&time={formattedTime}";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:150.0) Gecko/20100101 Firefox/150.0");

                using (HttpResponseMessage response = await client.GetAsync(url))
                {
                    using (HttpContent content = response.Content)
                    {
                        string html = await Task.Run(() => content.ReadAsStringAsync());

                        // Load the HTML string into an HtmlDocument object
                        HtmlDocument htmlDoc = new HtmlDocument();
                        htmlDoc.LoadHtml(html);

                        dt.Columns.Add("Planet", typeof(string));
                        dt.Columns.Add("Sign", typeof(string));
                        dt.Columns.Add("Nakshatra", typeof(string));
                        dt.Columns.Add("Padam", typeof(string));
                        dt.Columns.Add("Nakshatra Lord", typeof(string));
                        dt.Columns.Add("Full Degree", typeof(string));
                        // Find the HTML table and extract the data
                        HtmlNodeCollection table = htmlDoc.DocumentNode.SelectNodes("//div[@class='dpPlanetCardContent dpRow dpFlex']");
                        if (table != null)
                        {
                            foreach (HtmlNode row in table)
                            {
                                DataRow dataRow = dt.NewRow();

                                if (row == table[0] || row == table[9] || row == table[10] || row == table[11])
                                {
                                    continue;
                                }
                                unicodeString = System.Net.WebUtility.HtmlDecode(row.InnerText);
                                innerTextContent = StringExtensions.SplitString(unicodeString);
                                innerTextContent1 = StringExtensions.SplitString2(innerTextContent[0].Replace(" ↺ 🔥", "RC ").Replace(" 🔥", "C ").Replace(" ↺", "R "));
                                innerTextContent2 = StringExtensions.SplitString3(innerTextContent[1]);
                                innerTextContent3 = StringExtensions.SplitString4(innerTextContent2[2]);

                                object[] r = { innerTextContent1[0], innerTextContent1[1], innerTextContent2[0], innerTextContent2[1], innerTextContent3[0], innerTextContent3[1] };

                                for (int i = 0; i < Math.Min(r.Length, 7); i++)
                                {
                                    dataRow[i] = r[i];
                                }
                                dt.Rows.Add(dataRow);
                                dataGridView3.DataSource = dt;
                                DataTable convertedDataGridView = new DataTable();
                                if (dataGridView3.RowCount > 0)
                                {
                                    convertedDataGridView = Conversions.DataGridViewToDataTable(dataGridView3);
                                    convertedDataGridView = InnerPlanets.ChangeSankritNameToEnglish(convertedDataGridView);
                                }
                                dataGridView3.DataSource = convertedDataGridView;
                                dataGridView3.ClearSelection();
                                if (row == table[13])
                                    break;
                            }

                        }

                    }
                }


                // Resize the master DataGridView columns to fit the newly loaded data.
                dataGridView3.AutoResizeColumns();

                // Configure the details DataGridView so that its columns automatically
                // adjust their widths when the data changes.
                dataGridView3.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView3.AllowUserToAddRows = false;

            }
        }

        private async Task<DataTable> GetSunriseSunSetV2(string geoId, string formattedDate)
        {
            GetGeoNameId(txtLocation.Text);
            geoId = GeoNameId;
            DailyPanchang dailyPanchang = new DailyPanchang(this);
            return await dailyPanchang.GetPanchang(geoId, formattedDate);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            dataGridView4.Visible = false;
            button1.Enabled = false;

        }

        private void comboBoxHours_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            dataGridView4.Visible = false;
            button1.Enabled = false;
        }

        private void comboBoxMinutes_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            dataGridView4.Visible = false;
            button1.Enabled = false;
        }

        private void LoadLocations()
        {
            string csvFileName = "AstroSource\\world-cities.csv";

            // Get the path of the directory containing the executable file
            string exeDirectory = Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location);

            // Get the path of the CSV file in the executable directory
            string csvFilePath = Path.Combine(exeDirectory, csvFileName);
            // Read the data from the CSV file
            using (TextFieldParser parser = new TextFieldParser(csvFilePath))
            {
                parser.TextFieldType = FieldType.Delimited;
                parser.SetDelimiters(",");
                // Skip the first row
                //parser.ReadLine();
                AutoCompleteStringCollection MyCollection = new AutoCompleteStringCollection();

                while (!parser.EndOfData)
                {

                    string[] fields = parser.ReadFields();

                    // Extract the required columns
                    string city = fields[0];
                    string country = fields[1];
                    string subCountry = fields[2];

                    // Combine the columns into a single string
                    string comboItem = $"{city.Trim()}, {subCountry.Trim()}, {country.Trim()}";


                    MyCollection.Add($"{comboItem}");


                }
                txtLocation.AutoCompleteCustomSource = MyCollection;
            }
        }

        private void txtLocation_TextChanged(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            dataGridView4.Visible = false;
            button1.Enabled = false;
            // Access the default value using SelectedValue

            dataGridView2.DataSource = null;
            dataGridView2.Rows.Clear();
            label2.Visible = false;
        }


        private void GetGeoNameId(string location)
        {

            string[] selectedCity = txtLocation.Text.Split(','); // Get the selected value from the ValueMember column.
            DataRow[] rows = WorldCities.Select($"City = '{selectedCity[0].Trim()}' AND SubCountry = '{selectedCity[1].Trim()}' AND Country = '{selectedCity[2].Trim()}'"); // Filter the DataTable by the selected name.
            if (rows.Length > 0)
            {
                GeoNameId = rows[0]["GeoNameId"].ToString(); // Get the value of the "GeoNameId" column for the first row (assuming there's only one matching row).

            }
            //string? geoNameId;
            //string[] geolocation = location.Split(',');
            //string city = geolocation[0].Trim();
            //string subCountry = geolocation[1].Trim();
            //string country = geolocation[2].Trim();
            //string ConString = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;

            //using (SqlConnection con = new SqlConnection(ConString))
            //{
            //    SqlCommand cmd = new SqlCommand($"SELECT GeoNameId FROM [dbo].[WorldCities] Where City='{city}' " +
            //        $"AND SubCountry = '{subCountry}' " +
            //        $"AND Country = '{country}'", con);
            //    con.Open();
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection MyCollection = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        MyCollection.Add(reader.GetString(0).Trim());
            //    }
            //    geoNameId = MyCollection[0].ToString();
            //    con.Close();

            //}
            //return geoNameId;
        }

        //TODO code is not in use

        //private async Task GetSunriseSunSet()
        //{
        //    DataTable dt = new DataTable();
        //    int retry = 0;
        //    while (dataGridView1.RowCount == 0)
        //    {
        //        Thread.Sleep(1000);
        //        if (retry == 10)
        //            break;
        //        retry++;
        //    }
        //    string selectedDate = dateTimePicker1.Text;
        //    string? latitude = dataGridView1.Rows[0].Cells[0].Value.ToString();
        //    string? longitude = dataGridView1.Rows[0].Cells[2].Value.ToString();

        //    string url = $"https://api.sunrisesunset.io/json?lat={latitude}&lng={longitude}&date={selectedDate}";

        //    using var client = new HttpClient();
        //    var response = await client.GetAsync(url);
        //    var responseBody = await response.Content.ReadAsStringAsync();
        //    var sunDetails = JsonConvert.DeserializeObject<SunriseSunsetRoot>(responseBody);

        //    dt.Columns.Add("Sunrise", typeof(string));
        //    dt.Columns.Add("Sunset", typeof(string));
        //    dt.Columns.Add("Day Length", typeof(string));
        //    dt.Columns.Add("Night Length", typeof(string));

        //    DataRow dataRow = dt.NewRow();
        //    object[] r = { sunDetails.results.sunrise, sunDetails.results.sunset, sunDetails.results.day_length, "-" };

        //    for (int i = 0; i < Math.Min(r.Length, 7); i++)
        //    {
        //        dataRow[i] = r[i];
        //    }
        //    dt.Rows.Add(dataRow);
        //    // Resize the master DataGridView columns to fit the newly loaded data.
        //    dataGridView2.AutoResizeColumns();

        //    // Configure the details DataGridView so that its columns automatically
        //    // adjust their widths when the data changes.
        //    dataGridView2.AutoSizeColumnsMode =
        //        DataGridViewAutoSizeColumnsMode.AllCells;
        //    dataGridView2.AllowUserToAddRows = false;
        //    dataGridView2.DataSource = dt;


        //}


        //public void SetDataGridViewDataSource(DataTable dataTable)
        //{
        //    dataGridView2.DataSource = dataTable;
        //    // Resize the master DataGridView columns to fit the newly loaded data.
        //    dataGridView2.AutoResizeColumns();

        //    // Configure the details DataGridView so that its columns automatically
        //    // adjust their widths when the data changes.
        //    dataGridView2.AutoSizeColumnsMode =
        //        DataGridViewAutoSizeColumnsMode.AllCells;
        //    dataGridView2.AllowUserToAddRows = false;
        //}


        //private async Task<JObject> GetGocharaData()
        //{
        //    GocharaModel gocharaModel = GocharaRequestBuilder.GetGochara(dataGridView1);
        //    using var httpClient = new HttpClient();
        //    var endpoint = "http://stellarastrology.in/api/v2/transit";

        //    string json = JsonConvert.SerializeObject(gocharaModel);
        //    var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
        //    var w = httpContent.ReadAsStringAsync().Result;
        //    var httpResponse = await httpClient.PostAsync(endpoint, httpContent);
        //    var x = httpResponse.Content.ReadAsStringAsync();
        //    JObject response = JObject.Parse(x.Result);
        //    return response;
        //    Console.WriteLine(x.ToString());
        //}

        //private async Task GetPlanetaryPositionsAsync()
        //{
        //    double latDegreesDecimal;
        //    double lngDegreesDecimal;
        //    int latDegrees, lngDegress;
        //    int latMinutes, lngMinutes;
        //    int latSeconds, lngSeconds;
        //    int y, m, d;
        //    string latdir, lngdir;
        //    latDegreesDecimal = double.Parse(dataGridView1.Rows[0].Cells[0].Value.ToString());
        //    latdir = dataGridView1.Rows[0].Cells[1].Value.ToString();
        //    lngDegreesDecimal = double.Parse(dataGridView1.Rows[0].Cells[2].Value.ToString());
        //    lngdir = dataGridView1.Rows[0].Cells[3].Value.ToString();

        //    DegreesExtensions.ConvertDecimalToDMS(latDegreesDecimal, out latDegrees, out latMinutes, out latSeconds);
        //    DegreesExtensions.ConvertDecimalToDMS(lngDegreesDecimal, out lngDegress, out lngMinutes, out lngSeconds);

        //    dateTimePicker1.Text.ToYearMonthDayString(out y, out m, out d);
        //    Ayanamsa ay = new Ayanamsa()
        //    {
        //        degrees = "",
        //        minutes = "",
        //        seconds = ""
        //    };
        //    Rootobject rootobject = new Rootobject()
        //    {
        //        userId = "",
        //        birthDetails = new Birthdetails()
        //        {
        //            gender = "male",
        //            birthTime = new Birthtime()
        //            {
        //                year = y,
        //                month = m,
        //                day = d,
        //                hour = int.Parse(comboBoxHours.Text),
        //                minutes = int.Parse(comboBoxMinutes.Text),
        //                seconds = 0
        //            },
        //            settings = new Settings()
        //            {
        //                ayanamsaType = AyanamsaType.KPSTLA.ToString(),
        //                ayanamsa = ay

        //            },

        //            birthPlace = new Birthplace()
        //            {
        //                city = txtLocationName.Text,
        //                latitude = new Latitude()
        //                {
        //                    degrees = latDegrees,
        //                    minutes = latMinutes,
        //                    seconds = latSeconds,
        //                    direction = latdir
        //                },
        //                longitude = new Longitude()
        //                {
        //                    degrees = lngDegress,
        //                    minutes = lngMinutes,
        //                    seconds = lngSeconds,
        //                    direction = lngdir

        //                },
        //                timeZoneId = comboBoxTimezone.Text

        //            }

        //        }
        //    };
        //    using var httpClient = new HttpClient();
        //    var endpoint = "http://stellarastrology.in/api/v1/horoscope";

        //    string json = JsonConvert.SerializeObject(rootobject);
        //    var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
        //    var w = httpContent.ReadAsStringAsync().Result;
        //    var httpResponse = await httpClient.PostAsync(endpoint, httpContent);
        //    var x = httpResponse.Content.ReadAsStringAsync();
        //    Console.WriteLine(x.ToString());
        //}

    }
}