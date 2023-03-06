using Jamakkol.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jamakkol.RequestBuilder
{
    public class GocharaRequestBuilder
    {
        public static GocharaModel GetGochara(DataGridView dataGridView)
        {
            double latDegreesDecimal;
            double lngDegreesDecimal;
            int latDegrees, lngDegress;
            int latMinutes, lngMinutes;
            int latSeconds, lngSeconds;
            int y, m, d;
            string locationName;
                string[] date;
            string lat, lng;
            latDegreesDecimal = double.Parse(dataGridView.Rows[0].Cells[0].Value.ToString());
            lngDegreesDecimal = double.Parse(dataGridView.Rows[0].Cells[2].Value.ToString());
            date = dataGridView.Rows[0].Cells[5].Value.ToString().Split(" ");
            locationName = dataGridView.Rows[0].Cells[4].Value.ToString();
            DegreesExtensions.ConvertDecimalToDMS(latDegreesDecimal, out latDegrees, out latMinutes, out latSeconds);
            DegreesExtensions.ConvertDecimalToDMS(lngDegreesDecimal, out lngDegress, out lngMinutes, out lngSeconds);
            lat = latDegrees.ToString() + "." + latMinutes.ToString();
            lng = lngDegress.ToString() + "." + lngMinutes.ToString();
            date[0].ToYearMonthDayString(out y, out m, out d);
            Ayanamsa ay = new Ayanamsa()
            {
                degrees = "",
                minutes = "",
                seconds = ""
            };
            GocharaModel gocharaModel = new GocharaModel()
            {
                location = new Location()
                {
                    locationName = locationName,
                    latitude = lat,
                    longitude = lng,
                },
                time = new Time()
                {
                    year = y,
                    month = m, 
                    day = d,
                    hour = int.Parse(date[1]),
                    minutes = int.Parse(date[2]),
                    seconds = 0
                },
                ayanamsaSettings = new Ayanamsasettings()
                {
                    ayanamsa = ay,
                    ayanamsaType = AyanamsaType.KPSTLA.ToString()
                    
                }               

            };
            return gocharaModel;
        }
    }
}
