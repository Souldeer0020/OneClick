using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickData.Extentions;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmReservationTableManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public FrmReservationTableManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ReservationNumber,
                Width = 100,
                Name = "No",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TableNumber,
                Width = 100,
                Name = "TableNumber",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ClientName,
                Width = 100,
                Name = "client_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ReservationDate,
                Width = 150,
                Name = "DateString",
                SortMode = DataGridViewColumnSortMode.Automatic,               
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ReservationTime,
                Width = 100,
                Name = "TimeString",
                SortMode = DataGridViewColumnSortMode.Automatic,               
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.BranchName,
                Width = 150,
                Name = "branch_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.AlertTime,
                Width = 100,
                Name = "TimeString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InsuranceAmount,
                Width = 150,
                Name = "MoneyPaid",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowALL();
            dataGridView1.ReadOnly = false;

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmReservationTableAddEdit().ShowDialog();
                ShowALL();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                frmReservationTableAddEdit f = new frmReservationTableAddEdit((s));
                f.ShowDialog();
                ShowALL();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteReservation, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string reservationId = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            try
            {
                TableBusiness bus = new TableBusiness(uow);
                bool deleted = await bus.DeleteReservationAsync(reservationId);

                if (deleted)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowALL();
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ReservationNotFoundOrDeleted, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorDuringDeleting, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ShowALL();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowALL();
            }
        }

        private void lbFaceBook_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
        private void ShowALL()
        {
            
            var lst = uow.db.tbl_TablesReservations.ToList().OrderBy(p => p.No).Select(x => new
            {
                x.Id,
                x.No,
                x.TableId,
                x.BranchId,
                TableNumber= x.tbl_Tables.No,
                x.FromDate,
                x.MoneyPaid,
                x.ClientId,
                x.tbl_branches.branch_name,
                x.tbl_clients.client_name,
                DateString = x.FromDate.Value.ToLongDateString(),
                //TimeString = Functions.FormatTimeSpan(x.FromTime),      
                


            }).ToList();
            if (textBox1.Text != "")
                lst = lst.Where(p =>p.No.ToString() == textBox1.Text).ToList();

            if (numNoFrom.Text.Trim() != "" && CBNoFrom.Checked)
            {
                int Number = int.Parse(numNoFrom.Text.Trim());
                lst = lst.Where(p => p.No >= Number).ToList();
            }
            if (numNoTo.Text.Trim() != "" && CBNoTo.Checked)
            {
                int Number = int.Parse(numNoTo.Text.Trim());
                lst = lst.Where(p => p.No <= Number).ToList();
            }

            if (dtpFrom.Value != null && CBDateFrom.Checked)
            {
                lst = lst.Where(p => p.FromDate.Value.Date >= dtpFrom.Value.Date).ToList();
            }
            if (dtpTo.Value != null && CBDateTo.Checked)
            {
                lst = lst.Where(p => p.FromDate.Value.Date <= dtpTo.Value.Date).ToList();
            }


            dataGridView1.Rows.Clear();

            foreach (var item in lst)
            {
                dataGridView1.Rows.Add(item.Id, item.No, item.TableNumber, item.client_name, item.DateString , item.branch_name , item.MoneyPaid.Value.removeZeros());
            }
            dataGridView1.Refresh();

            lblRowCount.Text = dataGridView1.Rows.Count.ToString();
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowALL();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmTableReservationsReport f = new FrmReports.frmTableReservationsReport();
            f.ShowDialog();
        }

        private void FrmReservationTableManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_TablesReservations", "شاشة حجز الطاولات", "فتح", "فتح شاشة حجز الطاولات", null, null, null);
        }
    }
}
