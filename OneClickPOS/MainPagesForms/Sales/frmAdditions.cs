using Extension;
using OneClickData.Extentions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmAdditions : Form
    {
        List<trxAdditions> AdditionsList = new List<trxAdditions>();
        List<trxAdditions> RemovedList = new   List<trxAdditions>();
        public frmAdditions(List<trxAdditions> _trxAdditions=null)
        {
            InitializeComponent();
            AdditionsList = _trxAdditions;
        }

        private void frmAdditions_Load(object sender, EventArgs e)
        {
            foreach (trxAdditions add in AdditionsList)
            {

                dataGridView1.Rows.Add(add.Id, add.transactionProductId, add.transactionProductName, add.transactionLineNo+1, add.AdditionProductId, add.AdditionProductName, (add.quantity ??0).removeZeros(), add.unitPrice, add.totalPrice);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                DataGridViewRow drow = dataGridView1.CurrentRow;
                //RemovedList.Add(AdditionsList[drow.Index]);
                frmMakeOrder1026.AdditionsList.Remove(AdditionsList[drow.Index]);

                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                dataGridView1.Refresh();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                
                    frmMakeOrder1026.AdditionsList.RemoveRange(0, AdditionsList.Count());

            
                dataGridView1.Rows.Clear();
                dataGridView1.Refresh();
            }
        }

        private void frmAdditions_FormClosed(object sender, FormClosedEventArgs e)
        {
            //foreach (var item in RemovedList)
            //{
            //    frmMakeOrder1026.AdditionsList.Remove(item);

            //}
            //RemovedList.Clear();
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == Quantity.Index)
            {
                string addId = dataGridView1.Rows[e.RowIndex].Cells[Id.Name].Value.ToString();

                if (addId != null)
                {
                    AdditionsList.Where(p => p.Id == addId).ToList().ForEach(x =>
                    {
                        x.quantity = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells[Quantity.Name].Value);
                        x.totalPrice = x.quantity * x.unitPrice;
                    });
                }
               
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
