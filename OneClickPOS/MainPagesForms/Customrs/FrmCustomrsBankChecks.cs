using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickData;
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

namespace OneClickPOS.Customrs
{
    public partial class FrmCustomrsBankChecks : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Functions f;

        public FrmCustomrsBankChecks()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(uow.CS);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            lblState.Text = "شيكات الزبائن";
            

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "مسلسل",
                Width = 100,
                Name = "No",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "الحالة",
                Width =100,
                Name = "Ended",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "إسم الزبون ",
                Width =150,
                Name = "ClientName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });           
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "رقم الشيك ",
                Width = 150,
                Name = "Number",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "إسم البنك او الفرع",
                Width = 200,
                Name = "BankName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "النوع",
                Width = 100,
                Name = "Type",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "المبلغ ",
                Width = 100,
                Name = "Value",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "تاريخ إضافة الشيك",
                Width = 150,
                Name = "DateString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "وقت إضافة الشيك",
                Width = 100,
                Name = "TimeString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "تاريخ التنبيه ",
                Width = 150,
                Name = "AlarmDateString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "وقت التنبيه",
                Width = 100,
                Name = "AlarmTimeString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowData();

        }
       

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ShowData();
        }

        private void ShowData()
        {
            try
            {
                dataGridView1.Rows.Clear();
              
                var lst = uow.db.BankChecks.OrderBy(p => p.No).Where(p => p.BranchId == Program.currentBranch.Id && p.tbl_clients.Is_customer == true).ToList().Select(p => new
                {
                    p.Id,
                    p.No,
                    Ended = p.Ended == true ? "تم التحصيل" : "غير محصل",
                    ClientName = p.tbl_clients.client_name,
                    p.Number,
                    p.BankName,
                    p.Type,
                    Value = d.formatdecimals(p.Value.Value),
                    p.Date,
                    DateString = p.Date.Value.ToLongDateString(),
                    TimeString = p.Date.Value.ToShortTimeString(),
                    AlarmDateString = p.AlarmDate.Value.ToLongDateString(),
                    AlarmTimeString = p.AlarmDate.Value.ToShortTimeString(),
                    p.AlarmDate
                }).ToList();
                    
           
                if (textBox1.Text != "")
                    lst = lst.Where(p => p.BankName.Contains(textBox1.Text)|| p.ClientName.Contains(textBox1.Text)|| p.Number.Contains(textBox1.Text)).ToList();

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

                if (CBDateFrom.Checked)
                {
                    lst = lst.Where(p => p.Date >= dtpFrom.Value.Date).ToList();
                }
                if (CBDateTo.Checked)
                {
                    lst = lst.Where(p => p.Date <= dtpTo.Value.Date).ToList();
                }

                foreach (var item in lst)
                {
                    dataGridView1.Rows.Add(item.Id, item.No, item.Ended, item.ClientName, item.Number, item.BankName, item.Type, item.Value, item.DateString ,item.TimeString, item.AlarmDateString, item.AlarmTimeString);
                }
                
                dataGridView1.Refresh();

                lblRowCount.Text = dataGridView1.Rows.Count.ToString();
        }
            catch(Exception ex) { }
}

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }
        private void lbFaceBook_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private async void btnCollected_Click(object sender, EventArgs e)
        {
            if (Program.Session_Id == null)
            {
                MessageBox.Show("لا يوجد جلسة مفتوحة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد صف!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string Id = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            try
            {
                ClientsBusiness bus = new ClientsBusiness(uow);
                await bus.CollectCheckAsync(Id);
                MessageBox.Show("تمت العملية بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmBankChecks_Load(object sender, EventArgs e)
        {
            ImportantFunctions.InsertIntoLog("BankChecks", "عرض سجل الشيكات", "عرض", "تم فتح سجل الشيكات   ", null, null, null);
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            FrmReports.frmCustomerBankChecks f = new FrmReports.frmCustomerBankChecks();
            f.ShowDialog();
        }
    }
}
