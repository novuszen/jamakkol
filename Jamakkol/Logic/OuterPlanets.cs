using System.Globalization;

namespace Jamakkol.Logic
{
    //Jama Graha calcuations
    public class OuterPlanets
    {

        public List<string> getJamaGraha(string day, string stime, bool isDayTime)
        {
            List<string> jamamList = new List<string>();
            string[,] NightJamaData = null;
            // Define the table
            string[,] MorningJamaData = new string[,]
            {
    {"Jamam", "1", "2", "3", "4", "5", "6", "7", "8"},
    {"DayTimings", "06:00 To 07:30", "07:30 To 09:00", "09:00 To 10:30", "10:30 To 12:00", "12:00 To 13:30", "13:30 To 15:00", "15:00 To 16:30", "16:30 To 18:00"},
    {"Day/Sign", "12", "10", "9", "7", "6", "4", "3", "1"},
    {"Sunday", "Sun", "Mars", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake"},
    {"Monday", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury", "Venus", "Saturn"},
    {"Tuesday", "Mars", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun"},
    {"Wednesday", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter"},
    {"Thursday", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars"},
    {"Friday", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury"},
    {"Saturday", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury", "Venus"}
            };

            //if(!isDayTime)
            //{
               NightJamaData = new string[,]
                            {
    {"Jamam", "1", "2", "3", "4", "5", "6", "7", "8"},
    {"NightTimings", "18:00 To 19:30", "19:30 To 21:00", "21:00 To 22:30", "22:30 To 00:00", "00:00 To 01:30", "01:30 To 03:00", "03:00 To 04:30", "04:30 To 06:00"},
    {"Day/Sign", "12", "10", "9", "7", "6", "4", "3", "1"},
    {"Sunday", "Sun", "Mars", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake"},
    {"Monday", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury", "Venus", "Saturn"},
    {"Tuesday", "Mars", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun"},
    {"Wednesday", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter"},
    {"Thursday", "Jupiter", "Mercury", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars"},
    {"Friday", "Venus", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury"},
    {"Saturday", "Saturn", "Moon", "Snake", "Sun", "Mars", "Jupiter", "Mercury", "Venus"}
                            };
            //}


            // Get the day and time
            string[,] finalJamaData = null;
            DateTime time = DateTime.Parse(stime);
            TimeSpan MorningTime = DateTime.ParseExact("06:00:00", "HH:mm:ss", CultureInfo.InvariantCulture).TimeOfDay;
            TimeSpan EveningTime = DateTime.ParseExact("18:00:00", "HH:mm:ss", CultureInfo.InvariantCulture).TimeOfDay;
            if (time.TimeOfDay >= MorningTime && time.TimeOfDay < EveningTime)
            {
                finalJamaData = MorningJamaData;
            }    
            else
            {
                finalJamaData = NightJamaData;
            }
            // Find the row that matches the day
            int row = -1;
            for (int i = 1; i < finalJamaData.GetLength(0); i++)
            {
                if (finalJamaData[i, 0] == day)
                {
                    row = i;
                    break;
                }
            }

            if (row == -1)
            {
                Console.WriteLine("Invalid day");
            }
            else
            {
                // Find the row that matches the time
                int timeRow = -1;
                for (int i = 1; i < finalJamaData.GetLength(1); i++)
                {
                    string[] timings = finalJamaData[1, i].Split(new string[] { " To ", " to " }, StringSplitOptions.RemoveEmptyEntries);
                    TimeSpan start = TimeSpan.Parse(timings[0]);
                    TimeSpan end = TimeSpan.Parse(timings[1]);
                    if(end == TimeSpan.Parse("00:00"))
                        end= TimeSpan.Parse("23:59:59");
                    if (time.TimeOfDay >= start && time.TimeOfDay < end)
                    {
                        timeRow = i;
                        break;
                    }
                }

                if (timeRow == -1)
                {
                    Console.WriteLine("Invalid time");
                }
                else
                {
                    bool start = false;
                    int count = 1;
                    // Get the 'Jamam' values from the row
                    //List<string> jamamList = new List<string>();
                    for (int i = 1; i < 11; i++)
                    {
                        if (count == 11)
                            break;
                        if (start)
                        {
                            i = row;
                            timeRow++;
                        }
                        if(i==3)
                        {
                            i = row;
                            timeRow = 1;
                            start = true;
                        }
                        if (finalJamaData[i, timeRow] != "")
                        {
                            jamamList.Add(finalJamaData[i, timeRow]);
                        }
                        count++;
                    }

                    // Print the 'Jamam' values
                   
                }
            }
            return jamamList;
        }

    }
}
