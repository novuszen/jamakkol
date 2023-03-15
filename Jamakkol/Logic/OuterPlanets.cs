using System.Data;
using System.Globalization;
using System.Windows.Forms;
using System.Xml;

namespace Jamakkol.Logic
{
    //Jama Graha calcuations
    public class OuterPlanets
    {

        public static List<string> EachSignDurationBasedOn(DateTime selectedDate, string dayOrNightLenght, DateTime sunrise, DateTime sunset, TimeSpan selectedTime, bool isDayTime)
        {
            TimeSpan sunriseTimeSpan = sunrise.TimeOfDay;
            TimeSpan sunsetTimeSpan = sunset.TimeOfDay;

            string[] splitDaylength = dayOrNightLenght.Split(' ');
            string hour = splitDaylength[0];
            string minute = splitDaylength[2];
            string seconds = splitDaylength[4];
            string timeString = $"{hour}:{minute}:{seconds}"; // Example time string in hh:mm:ss format
            TimeSpan timeSpan = TimeSpan.Parse(timeString);

            // Divide the TimeSpan by 90 and format the result as a time string
            TimeSpan newTimeSpan = TimeSpan.FromHours(timeSpan.TotalHours / 8);
            string formattedTimeSpan = newTimeSpan.ToString(@"hh\:mm\:ss");
            TimeSpan TimeSpanToAdd = TimeSpan.ParseExact(formattedTimeSpan, @"hh\:mm\:ss", CultureInfo.InvariantCulture);

            DataTable dt = new DataTable();
            dt.Columns.Add("Start", typeof(TimeSpan));
            dt.Columns.Add("End", typeof(TimeSpan));
            TimeSpan startTimeSpanToAdd;
            TimeSpan endTimeSpanToAdd;
            if (isDayTime)
            {
                startTimeSpanToAdd = sunriseTimeSpan;
            }
            else
            {
                startTimeSpanToAdd = sunsetTimeSpan;
            }
            for (int i = 1; i <= 8; i++)
            {
                endTimeSpanToAdd = TimeSpanToAdd.Add(startTimeSpanToAdd);
                dt.Rows.Add(startTimeSpanToAdd, endTimeSpanToAdd);
                startTimeSpanToAdd = endTimeSpanToAdd;
            }
            dt = JamaGrahaTableForWeekDay(selectedDate, dt);
            string finalJamaPlanets = string.Empty;
            bool dayAdded = false;

            foreach (DataRow row in dt.Rows)
            {
                TimeSpan start = (TimeSpan)row["Start"];
                TimeSpan end = (TimeSpan)row["End"];
                bool isStartTimeMoreThanOneDay = start.TotalDays > 1.0; // Returns true
                bool isEndTimeMoreThanOneDay = end.TotalDays > 1.0; // Returns true

                //Add a day if it is night time
                if ((isStartTimeMoreThanOneDay || isEndTimeMoreThanOneDay) && !dayAdded)
                {
                    selectedTime = selectedTime + TimeSpan.FromDays(1);
                    dayAdded = true;
                }

                if (selectedTime >= start && selectedTime <= end)
                {
                    // Current time falls between start and end, so return the row values
                    string[] values = new string[8];
                    for (int i = 0; i < 8; i++)
                    {
                        values[i] = (string)row[i + 2];
                    }
                    finalJamaPlanets = string.Join(",", values);
                }
            }

            return finalJamaPlanets.Split(',').ToList();
            //string dividedTime = string.Format("{0:D2}:{1:D2}:{2:D2}", TimeSpanToAdd.Hours, TimeSpanToAdd.Minutes, TimeSpanToAdd.Seconds);
            //return dividedTime;
        }

        public static DataTable JamaGrahaTableForWeekDay(DateTime SelectedDate, DataTable dt)
        {
            string weekday = SelectedDate.ToString("dddd");

            for (int i = 1; i <= dt.Rows.Count; i++)
            {
                if (!dt.Columns.Contains(i.ToString()))
                    dt.Columns.Add(i.ToString(), typeof(string));
            }
            switch (weekday)
            {
                case "Sunday":
                    //First Jamam
                    dt.Rows[0]["1"] = "Sun";
                    dt.Rows[0]["2"] = "Mars";
                    dt.Rows[0]["3"] = "Jupiter";
                    dt.Rows[0]["4"] = "Mercury";
                    dt.Rows[0]["5"] = "Venus";
                    dt.Rows[0]["6"] = "Saturn";
                    dt.Rows[0]["7"] = "Moon";
                    dt.Rows[0]["8"] = "Snake";
                    break;
                case "Monday":
                    //First Jamam
                    dt.Rows[0]["1"] = "Moon";
                    dt.Rows[0]["2"] = "Snake";
                    dt.Rows[0]["3"] = "Sun";
                    dt.Rows[0]["4"] = "Mars";
                    dt.Rows[0]["5"] = "Jupiter";
                    dt.Rows[0]["6"] = "Mercury";
                    dt.Rows[0]["7"] = "Venus";
                    dt.Rows[0]["8"] = "Saturn";
                    break;
                case "Tuesday":
                    //First Jamam
                    dt.Rows[0]["1"] = "Mars";
                    dt.Rows[0]["2"] = "Jupiter";
                    dt.Rows[0]["3"] = "Mercury";
                    dt.Rows[0]["4"] = "Venus";
                    dt.Rows[0]["5"] = "Saturn";
                    dt.Rows[0]["6"] = "Moon";
                    dt.Rows[0]["7"] = "Snake";
                    dt.Rows[0]["8"] = "Sun";
                    break;
                case "Wednesday":
                    //First Jamam
                    dt.Rows[0]["1"] = "Mercury";
                    dt.Rows[0]["2"] = "Venus";
                    dt.Rows[0]["3"] = "Saturn";
                    dt.Rows[0]["4"] = "Moon";
                    dt.Rows[0]["5"] = "Snake";
                    dt.Rows[0]["6"] = "Sun";
                    dt.Rows[0]["7"] = "Mars";
                    dt.Rows[0]["8"] = "Jupiter";
                    break;
                case "Thursday":
                    //First Jamam
                    dt.Rows[0]["1"] = "Jupiter";
                    dt.Rows[0]["2"] = "Mercury";
                    dt.Rows[0]["3"] = "Venus";
                    dt.Rows[0]["4"] = "Saturn";
                    dt.Rows[0]["5"] = "Moon";
                    dt.Rows[0]["6"] = "Snake";
                    dt.Rows[0]["7"] = "Sun";
                    dt.Rows[0]["8"] = "Mars";
                    break;
                case "Friday":
                    //First Jamam
                    dt.Rows[0]["1"] = "Venus";
                    dt.Rows[0]["2"] = "Saturn";
                    dt.Rows[0]["3"] = "Moon";
                    dt.Rows[0]["4"] = "Snake";
                    dt.Rows[0]["5"] = "Sun";
                    dt.Rows[0]["6"] = "Mars";
                    dt.Rows[0]["7"] = "Jupiter";
                    dt.Rows[0]["8"] = "Mercury";
                    break;
                case "Saturday":
                    //First Jamam
                    dt.Rows[0]["1"] = "Saturn";
                    dt.Rows[0]["2"] = "Moon";
                    dt.Rows[0]["3"] = "Snake";
                    dt.Rows[0]["4"] = "Sun";
                    dt.Rows[0]["5"] = "Mars";
                    dt.Rows[0]["6"] = "Jupiter";
                    dt.Rows[0]["7"] = "Mercury";
                    dt.Rows[0]["8"] = "Venus";
                    break;
            }
            int rowNumber = 0;
            // iterate through each timeslot of the table
            for (int k = 1; k <= 7; k++)
            {
                // iterate though each column in first row
                for (int i = 2; i < dt.Columns.Count; i++)
                {
                    // get the value of column "1" in the current row
                    string value = dt.Rows[rowNumber][i].ToString();

                    // insert the value into the "2" column of the next row
                    int nextIndex = (i + 1) % dt.Columns.Count;
                    if (nextIndex == 0)
                        nextIndex = 2;
                    dt.Rows[rowNumber + 1][nextIndex] = value;
                }
                rowNumber++;
            }
            return dt;
        }

        //    public List<string> getJamaGraha(string day, string stime, bool isDayTime)
        //    {
        //        List<string> jamamList = new List<string>();
        //        string[,] NightJamaData = null;
        //        // Define the table
        //        string[,] MorningJamaData = new string[,]
        //        {
        //{"Jamam", "1", "2", "3", "4", "5", "6", "7", "8"},
        //{"DayTimings", "06:00 To 07:30", "07:30 To 09:00", "09:00 To 10:30", "10:30 To 12:00", "12:00 To 13:30", "13:30 To 15:00", "15:00 To 16:30", "16:30 To 18:00"},
        //{"Day/Sign", "12", "10", "9", "7", "6", "4", "3", "1"},
        //{"Sunday", "Sun", "Mars", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake"},
        //{"Monday", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury", "Venus", "Saturn"},
        //{"Tuesday", "Mars", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun"},
        //{"Wednesday", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter"},
        //{"Thursday", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars"},
        //{"Friday", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury"},
        //{"Saturday", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury", "Venus"}
        //        };

        //        //if(!isDayTime)
        //        //{
        //           NightJamaData = new string[,]
        //                        {
        //{"Jamam", "1", "2", "3", "4", "5", "6", "7", "8"},
        //{"NightTimings", "18:00 To 19:30", "19:30 To 21:00", "21:00 To 22:30", "22:30 To 00:00", "00:00 To 01:30", "01:30 To 03:00", "03:00 To 04:30", "04:30 To 06:00"},
        //{"Day/Sign", "12", "10", "9", "7", "6", "4", "3", "1"},
        //{"Sunday", "Sun", "Mars", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake"},
        //{"Monday", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury", "Venus", "Saturn"},
        //{"Tuesday", "Mars", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun"},
        //{"Wednesday", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter"},
        //{"Thursday", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars"},
        //{"Friday", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury"},
        //{"Saturday", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury", "Venus"}
        //                        };
        //        //}


        //        // Get the day and time
        //        string[,] finalJamaData = null;
        //        DateTime time = DateTime.Parse(stime);
        //        TimeSpan MorningTime = DateTime.ParseExact("06:00:00", "HH:mm:ss", CultureInfo.InvariantCulture).TimeOfDay;
        //        TimeSpan EveningTime = DateTime.ParseExact("18:00:00", "HH:mm:ss", CultureInfo.InvariantCulture).TimeOfDay;
        //        if (time.TimeOfDay >= MorningTime && time.TimeOfDay < EveningTime)
        //        {
        //            finalJamaData = MorningJamaData;
        //        }    
        //        else
        //        {
        //            finalJamaData = NightJamaData;
        //        }
        //        // Find the row that matches the day
        //        int row = -1;
        //        for (int i = 1; i < finalJamaData.GetLength(0); i++)
        //        {
        //            if (finalJamaData[i, 0] == day)
        //            {
        //                row = i;
        //                break;
        //            }
        //        }

        //        if (row == -1)
        //        {
        //            Console.WriteLine("Invalid day");
        //        }
        //        else
        //        {
        //            // Find the row that matches the time
        //            int timeRow = -1;
        //            for (int i = 1; i < finalJamaData.GetLength(1); i++)
        //            {
        //                string[] timings = finalJamaData[1, i].Split(new string[] { " To ", " to " }, StringSplitOptions.RemoveEmptyEntries);
        //                TimeSpan start = TimeSpan.Parse(timings[0]);
        //                TimeSpan end = TimeSpan.Parse(timings[1]);
        //                if(end == TimeSpan.Parse("00:00"))
        //                    end= TimeSpan.Parse("23:59:59");
        //                if (time.TimeOfDay >= start && time.TimeOfDay < end)
        //                {
        //                    timeRow = i;
        //                    break;
        //                }
        //            }

        //            if (timeRow == -1)
        //            {
        //                Console.WriteLine("Invalid time");
        //            }
        //            else
        //            {
        //                bool start = false;
        //                int count = 1;
        //                // Get the 'Jamam' values from the row
        //                //List<string> jamamList = new List<string>();
        //                for (int i = 1; i < 11; i++)
        //                {
        //                    if (count == 11)
        //                        break;
        //                    if (start)
        //                    {
        //                        i = row;
        //                        timeRow++;
        //                    }
        //                    if(i==3)
        //                    {
        //                        i = row;
        //                        timeRow = 1;
        //                        start = true;
        //                    }
        //                    if (finalJamaData[i, timeRow] != "")
        //                    {
        //                        jamamList.Add(finalJamaData[i, timeRow]);
        //                    }
        //                    count++;
        //                }

        //                // Print the 'Jamam' values

        //            }
        //        }
        //        return jamamList;
        //    }

        //public double JamaGrahaDegrees(string sunrise, string sunset, int currentHour, int currentMinute, int[] daylength)
        //{
        //    //take sunrise and convert to timespan
        //    TimeSpan tSunrise = TimeSpan.Parse(sunrise);
        //    // convert sunrise to decimal value and this is equal to 360° starting degrees of JamaGraha of the day
        //    double tSunriseToDecimal = tSunrise.Hours + (tSunrise.Minutes / 60);
        //    double currentTimeToDecimal = currentHour + (currentMinute / 60);
        //    string daylength = "12 hours 34 mins 30 sec";
        //    Conver

        //    return 0;

        //}


    }
}
