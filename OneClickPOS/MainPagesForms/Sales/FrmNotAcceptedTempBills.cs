using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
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
    public partial class FrmNotAcceptedTempBills : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public FrmNotAcceptedTempBills()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            updateOrdersList();
        }

        public void updateOrdersList()
        {
            
            int? rowIndex = null;
            int? columnIndex = null;

            if (dataGridView1.RowCount > 0)
            {
                try
                {
                    rowIndex = dataGridView1.CurrentCell.RowIndex;
                    columnIndex = dataGridView1.CurrentCell.ColumnIndex;
                }
                catch { }
            }

            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);
     
             
            var currentOrders = uow.db.TempSaleBills.Where(p => p.IsDeleted != true && p.IsAccepted != true ).ToList()
                .OrderBy(p => p.Count).ToList().Select(x => new
                {
                    x.Id,
                    x.Count,
                    تاريخ = x.Date.ToString("yyyy-MM-dd"),
                    وقت = x.Date.ToShortTimeString(),
                    نوع = x.type,
                    قيمة = x.FinalValue,                            
                    زبون = x.Client_Name,
                    محمول = x.Client_Phone,
                    عنوان = x.Client_Address,            
                    اسم_المستخدم = x.tbl_users?.user_name ?? "",
                    timeduration = DateTime.Now.Subtract(x.Date),

                }).ToList();

         


            foreach (var item in currentOrders)
            {
                bool isExist = dataGridView1.Rows.Cast<DataGridViewRow>().Any(row => row.Cells[Id.Name].Value?.ToString() == item.Id);
                string newType = item.نوع;
                if (isExist)
                {
                    int index = dataGridView1.Rows.IndexOf(dataGridView1.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => row.Cells[Id.Name].Value?.ToString() == item.Id));
                    dataGridView1.Rows.RemoveAt(index);
                    dataGridView1.Rows.Insert(index, item.Id,  item.Count, newType,  item.قيمة, item.تاريخ, item.وقت, item.زبون, item.عنوان, item.اسم_المستخدم, $"{item.timeduration.Minutes} : {item.timeduration.Hours}");
                }
                else
                {
                    dataGridView1.Rows.Add(item.Id, item.Count, newType,  item.قيمة, item.تاريخ, item.وقت, item.زبون, item.عنوان, item.اسم_المستخدم, $"{item.timeduration.Minutes} : {item.timeduration.Hours}");
                }
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isExist = currentOrders.Any(p => p.Id == row.Cells[Id.Name].Value?.ToString());
                if (isExist == false)
                {
                    dataGridView1.Rows.Remove(row);
                }
            }

           

            if (dataGridView1.Rows.Cast<DataGridViewRow>().Any(row => string.IsNullOrEmpty(row.Cells[Customer.Index].Value?.ToString()) == false) == false)
            {
                Customer.Visible = false;
            }
            else
            {
                Customer.Visible = true;
            }

            if (dataGridView1.Rows.Cast<DataGridViewRow>().Any(row => string.IsNullOrEmpty(row.Cells[_Address.Index].Value?.ToString()) == false) == false)
            {
                _Address.Visible = false;
            }
            else
            {
                _Address.Visible = true;
            }

           
            if (dataGridView1.Rows.Count > 0)
            {
                if (rowIndex != null && columnIndex != null)
                {
                    try
                    {
                        dataGridView1.CurrentCell = dataGridView1.Rows[rowIndex.Value].Cells[columnIndex.Value];
                        dataGridView1.CurrentRow.Selected = true;
                    }
                    catch (Exception ex) { }
                }
               
            }

        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dataGridView1.CurrentRow != null && DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmEditSelectedOrder, "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                        
                FrmMakeTempOrders._BillId = s;
                frmMakeOrder1026._TempBillId = s;
                this.Close();
            }        
        }
    }
}
