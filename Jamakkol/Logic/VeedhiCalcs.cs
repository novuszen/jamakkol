using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jamakkol.Logic
{

    public class VeedhiCalcs
    {
        public string SunVeedhi(DataGridView dataGridView)
        {
            string searchValue = "Surya";
            int desiredColumnIndex = 1; // index of the desired column (starting at 0)

            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Cells[0].Value.ToString().Equals(searchValue))
                {
                    string[] columnValue = row.Cells[desiredColumnIndex].Value.ToString().Split(' ');
                    switch (columnValue[1])
                    {
                        case string s when s.Contains("Vibh") || s.Contains("Mith") || s.Contains("Kark") || s.Contains("Simh"):
                            return "Mesh";
                        case string s when s.Contains("Vris") || s.Contains("Dhan") || s.Contains("Kumb") || s.Contains("Maka"):
                            return "Mitu";
                        case string s when s.Contains("Mesh") || s.Contains("Meen") || s.Contains("Kany") || s.Contains("Tula"):
                            return "Vibh";
                        default:
                            Console.WriteLine("Input string does not contain any two target words");
                            break;
                    }                    
                }                 
            }
            return string.Empty;
        }
        
    }
}
