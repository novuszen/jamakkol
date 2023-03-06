using CsvHelper;
using System.Data;
using System.Globalization;

namespace Jamakkol.Extensions
{
    public class WorldCitiesCSVLoader
    {
        public static DataTable LoadCSVToDataTable()
        {
            // Set the name of the CSV file
            string csvFileName = "AstroSource\\world-cities.csv";

            // Get the path of the directory containing the executable file
            string exeDirectory = Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location);

            // Get the path of the CSV file in the executable directory
            string csvFilePath = Path.Combine(exeDirectory, csvFileName);


            string delimiter = ",";
            DataTable dataTable = new DataTable();

            try
            {
                using (StreamReader sr = new StreamReader(csvFilePath))
                {
                    string[] headers = sr.ReadLine().Split(delimiter);
                    foreach (string header in headers)
                    {
                        dataTable.Columns.Add(header);
                    }

                    while (!sr.EndOfStream)
                    {
                        string[] rows = sr.ReadLine().Split(delimiter);
                        DataRow dataRow = dataTable.NewRow();
                        for (int i = 0; i < headers.Length; i++)
                        {
                            dataRow[i] = rows[i];
                        }
                        dataTable.Rows.Add(dataRow);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return dataTable;
        }
    }
}
