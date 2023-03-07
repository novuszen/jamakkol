using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jamakkol.Extensions
{
    public static class Conversions
    {
        public static DataTable DataGridViewToDataTable(DataGridView dgv)
        {
            // Create a new DataTable
            DataTable dt = new DataTable();

            // Add columns to the DataTable based on the DataGridView columns
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                dt.Columns.Add(column.Name);
            }

            // Add rows to the DataTable based on the DataGridView rows
            foreach (DataGridViewRow row in dgv.Rows)
            {
                DataRow dtRow = dt.NewRow();
                foreach (DataGridViewCell cell in row.Cells)
                {
                    dtRow[cell.ColumnIndex] = cell.Value;
                }
                dt.Rows.Add(dtRow);
            }

            return dt;
        }
    }
}
