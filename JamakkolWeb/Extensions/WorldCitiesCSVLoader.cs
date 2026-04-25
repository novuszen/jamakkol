using System.Data;

namespace JamakkolWeb.Extensions
{
    public class WorldCitiesCSVLoader
    {
        public static DataTable LoadCSVToDataTable(string? basePath = null)
        {
            string exeDirectory = basePath ?? Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly()!.Location)!;
            string csvFilePath = Path.Combine(exeDirectory, "AstroSource", "world-cities.csv");

            DataTable dataTable = new DataTable();
            try
            {
                using StreamReader sr = new StreamReader(csvFilePath);
                string[] headers = sr.ReadLine()!.Split(",");
                foreach (string header in headers)
                    dataTable.Columns.Add(header);

                while (!sr.EndOfStream)
                {
                    string[] rows = sr.ReadLine()!.Split(",");
                    DataRow dataRow = dataTable.NewRow();
                    for (int i = 0; i < headers.Length && i < rows.Length; i++)
                        dataRow[i] = rows[i];
                    dataTable.Rows.Add(dataRow);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading world-cities.csv: " + ex.Message);
            }
            return dataTable;
        }
    }
}
