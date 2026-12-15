using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Extension
{
    public static class DataGridViewExtensions
    {
        public static DataTable ToDataTable(this DataGridView dgv)
        {
            DataTable dt = new DataTable();
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.Visible == true)
                    dt.Columns.Add(col.Name);
            }

            foreach (DataGridViewRow row in dgv.Rows)
            {
                DataRow dRow = dt.NewRow();
                int i = 0;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (dgv.Columns[cell.ColumnIndex].Visible == true)
                    {
                        dRow[i] = cell.Value;
                        i++;
                    }
                }
                dt.Rows.Add(dRow);
            }

            return dt;
        }
    }
}
