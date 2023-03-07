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
            string searchValue = "Su";
            int desiredColumnIndex = 1; // index of the desired column (starting at 0)

            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Cells[0].Value.ToString().Equals(searchValue))
                {
                    string[] columnValue = row.Cells[desiredColumnIndex].Value.ToString().Split(' ');
                    switch (columnValue[1])
                    {
                        case string s when s.Contains("Ta") || s.Contains("Ge") || s.Contains("Ca") || s.Contains("Le"):
                            return "Ar";
                        case string s when s.Contains("Sc") || s.Contains("Sg") || s.Contains("Aq") || s.Contains("Cp"):
                            return "Ge";
                        case string s when s.Contains("Ar") || s.Contains("Pi") || s.Contains("Vi") || s.Contains("Li"):
                            return "Ta";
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
