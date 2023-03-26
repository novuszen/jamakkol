using Jamakkol.Extensions;
using System.Data;
using System.Globalization;

namespace Jamakkol.Logic
{
    //Jama Graha calcuations
    public class OuterPlanets
    {

        public static List<string> EachSignDurationBasedOn(DateTime selectedDate, string dayOrNightLenght, DateTime sunrise, DateTime sunset, TimeSpan timeOfAnalysis, bool isDayTime)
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
            TimeSpan jamaGrahaDurationInADay = TimeSpan.FromHours(timeSpan.TotalHours / 8);
            string formattedTimeSpan = jamaGrahaDurationInADay.ToString(@"hh\:mm\:ss");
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
                TimeSpan jamaGrahaStartingTimeSlot = (TimeSpan)row["Start"];
                TimeSpan jamaGrahaEndingTimeSlot = (TimeSpan)row["End"];
                bool isStartingTimeSlotIsMoreThanOneDay = jamaGrahaStartingTimeSlot.TotalDays > 1.0; // Returns true
                bool isEndingTimeSlotIsMoreThanOneDay = jamaGrahaEndingTimeSlot.TotalDays > 1.0; // Returns true

                //Add a day if it is night time
                if ((isStartingTimeSlotIsMoreThanOneDay || isEndingTimeSlotIsMoreThanOneDay) && !dayAdded)
                {
                    timeOfAnalysis = timeOfAnalysis + TimeSpan.FromDays(1);
                    dayAdded = true;
                }

                if (timeOfAnalysis >= jamaGrahaStartingTimeSlot && timeOfAnalysis <= jamaGrahaEndingTimeSlot)
                {
                    // Current time falls between start and end, so return the row values
                    string[] values = new string[8];
                    for (int i = 0; i < 8; i++)
                    {
                        values[i] = row[i + 2].ToString().Substring(0,2);
                    }
                    finalJamaPlanets = string.Join(",", values);
                    finalJamaPlanets = JamaGrahaDegrees(timeOfAnalysis, jamaGrahaStartingTimeSlot, jamaGrahaEndingTimeSlot, jamaGrahaDurationInADay, finalJamaPlanets);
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
        
        private static string JamaGrahaDegrees(TimeSpan timeOfAnalysis, TimeSpan jamaGrahaStartingTimeSlot, TimeSpan jamaGrahaEndingTimeSlot, TimeSpan jamaGrahaDurationInADay, string listOfJamaGrahaForTheDay)
        {
            int degree, minutes, seconds;
            double degreesPerMinute = 30.0 / jamaGrahaDurationInADay.TotalMinutes;  // calculate the proportion
            //double result = Math.Round(degreesPerMinute, 2);  // round to 2 decimal places
            TimeSpan elapsedTime = timeOfAnalysis - jamaGrahaStartingTimeSlot;
            double planetTravelled = degreesPerMinute * elapsedTime.TotalMinutes;

            double totalzodiacDegrees = 360.0;

            //string finalJamaPlanets;
            string[] jamaGrahas = listOfJamaGrahaForTheDay.Split(",");
            for (int i = 0; i < jamaGrahas.Length; i++)
            {
                if (i == 1)
                {
                    totalzodiacDegrees = 315;
                }
                if (i == 2)
                {
                    totalzodiacDegrees = 270;
                }
                if (i == 3)
                {
                    totalzodiacDegrees = 225;
                }
                if (i == 4)
                {
                    totalzodiacDegrees = 180;
                }
                if (i == 5)
                {
                    totalzodiacDegrees = 135;
                }
                if (i == 6)
                {
                    totalzodiacDegrees = 90;
                }
                if (i == 7)
                {
                    totalzodiacDegrees = planetTravelled * 2;
                }
                double planetTravelledInSign = totalzodiacDegrees - planetTravelled;
                DegreesExtensions.ConvertDecimalToDMS(planetTravelledInSign, out degree, out minutes, out seconds);
                //jamaGrahas[i] += $"\n {degree}° {minutes}' {seconds}''";
                //removed seconds
                jamaGrahas[i] += $"\n {degree}° {minutes}'";                
               
            }
            return string.Join(", ", jamaGrahas);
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

    }
}
