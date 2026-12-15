using One_Click.Data.ImportantFunctions;
using One_Click.Model;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace One_Click.Customrs
{
    public partial class FrmCustomrsBankTrxs : Form
    {
        RestaurantEntities db = new RestaurantEntities();
        Functions d = new Functions();

        public FrmCustomrsBankTrxs()
        {
            InitializeComponent();

            lbFaceBook.Click += Functions.btnFaceBookClick;
            lbInstagram.Click += Functions.btnInstagramClick;
            lbTwitter.Click += Functions.btnTwitterClick;

            lblState.Text = "التحويلات البنكية للزبائن";

            txtPAid.KeyPress += Functions.textBox1_KeyPress;
            txtPaidBefore.KeyPress += Functions.textBox1_KeyPress;
            txtTotal.KeyPress += Functions.textBox1_KeyPress;
            txtRest.KeyPress += Functions.textBox1_KeyPress;

            foreach (var trx in db.BankTrxs.Where(p => p.Ended == true && p.Paid == null).ToList())
            {
                var Currenttrx = db.BankTrxs.FirstOrDefault(p => p.Id == trx.Id);
                Currenttrx.Paid = Currenttrx.Value;
                Currenttrx.Rest = 0;
                db.SaveChanges();
            }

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
                Width = 100,
                Name = "Ended",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = " رقم الحساب المحول منه واليه",
                Width = 150,
                Name = "AccountNumber",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "إسم الزبون ",
                Width = 150,
                Name = "ClientName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "رقم الشيك",
                Width = 150,
                Name = "OpNumber",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "إسم البنك او الفرع",
                Width = 100,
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
                HeaderText = "المبلغ المحصل",
                Width = 100,
                Name = "Paid",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "المتبقي ",
                Width = 100,
                Name = "Reset",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = " تاريخ اضافة الشيك",
                Width = 150,
                Name = "DateString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "وقت اضافة الشيك",
                Width = 150,
                Name = "TimeString",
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
                db = new RestaurantEntities();
                var lst = db.BankTrxs.Where(p => p.BranchId == Program.branch_Id && p.tbl_clients.Is_customer == true).OrderByDescending(p => p.No).ToList().Select(p => new
                {
                    p.Id,
                    p.No,
                    Ended = p.Ended == true ? "تم التحصيل" : (p.Paid > 0 ? "تحصيل جزئي" : "غير محصل"),
                    p.AccountNumber,
                    ClientName = p.tbl_clients.client_name,
                    p.OpNumber,
                    p.BankName,
                    p.Type,
                    Value = d.formatdecimals(p.Value.Value),
                    p.Paid,
                    p.Rest,
                    p.Session_Id,
                    p.Date,
                    DateString = p.Date.Value.ToLongDateString(),
                    TimeString = p.Date.Value.ToShortTimeString()
                }).ToList();

                if (textBox1.Text != "")
                    lst = lst.Where(p => p.BankName.Contains(textBox1.Text) || p.ClientName.Contains(textBox1.Text) || p.OpNumber.Contains(textBox1.Text) || p.Value.ToString() == (textBox1.Text)).ToList();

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
                    dataGridView1.Rows.Add(item.Id, item.No, item.Ended, item.AccountNumber, item.ClientName, item.OpNumber, item.BankName, item.Type, item.Value, item.Paid, item.Rest, item.DateString, item.TimeString);
                }

                dataGridView1.Refresh();
                lblRowCount.Text = dataGridView1.Rows.Count.ToString();

            }
            catch (Exception ex) { }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        private void btnCollected_Click(object sender, EventArgs e)
        {
            if (Program.Session_Id != null)
            {
                if (dataGridView1.CurrentRow != null)
                {
                    Functions d = new Functions();
                    Model.RestaurantEntities db = new Model.RestaurantEntities();

                    string Id = dataGridView1.CurrentRow.Cells[0].Value.ToString();                   
                    var s = db.BankTrxs.SingleOrDefault(p => p.Id == Id);
                    s.Ended = true;
                    if (db.SaveChanges() > 0)
                    {
                        tbl_box_inout tbl = new tbl_box_inout();
                        tbl.Id = Guid.NewGuid().ToString();
                        tbl.Date = DateTime.Now;
                        tbl.Is_In = true;
                        tbl.Session_Id = Program.Session_Id;
                        tbl.Side = "تحصيل عملية تحويل بنكي رقم :" + s.No + "   للعميل   :" + s.tbl_clients.client_name;
                        tbl.Value = (decimal)s.Value;
                        db.tbl_box_inout.Add(tbl);
                        db.SaveChanges();
                        MessageBox.Show("تمت العملية بنجاح");
                        d.InsertIntoLog("BankTrxs", "سجل التحويلات", "تحصيل", "تم تحصيل تحويل رقم " + s.No, null, null, s.Id);
                        ShowData();
                    }
                }
            }
        }
        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtRest.Text = (decimal.Parse(txtTotal.Text) - decimal.Parse(txtPaidBefore.Text) - decimal.Parse(txtPAid.Text)).ToString();
            }
            catch
            {
                txtRest.Text = (decimal.Parse(txtTotal.Text) - decimal.Parse(txtPaidBefore.Text) - 0).ToString();
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow!=null  )
            {
                if (dataGridView1.CurrentRow.Cells["Ended"].Value.ToString() == "تم التحصيل")
                {
                    btnCollected.Visible = false;
                    btnCollectPartOfMoney.Visible = false;
                }
                if (dataGridView1.CurrentRow.Cells["Ended"].Value.ToString() == "تحصيل جزئي")
                {
                    btnCollected.Visible = false;
                    btnCollectPartOfMoney.Visible = true;
                }
                if (dataGridView1.CurrentRow.Cells["Ended"].Value.ToString() == "غير محصل")
                {
                    btnCollected.Visible = true;
                    btnCollectPartOfMoney.Visible = true;
                }
            }
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnCollectPartOfMoney_Click(object sender, EventArgs e)
        {
            Model.RestaurantEntities db = new Model.RestaurantEntities();
            panel5.Visible = true;
            if (dataGridView1.CurrentRow !=null)
            {
                dataGridView1.Enabled = false;
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                BankTrx trx = db.BankTrxs.FirstOrDefault(p => p.Id == s);
                txtTotal.Text = trx.Value.ToString();
                txtPaidBefore.Text = trx.Paid == null ? "0" : trx.Paid.Value.ToString();
                txtPAid.Text = trx.Rest == null ? "0" : trx.Rest.Value.ToString();
                txtRest.Text = (decimal.Parse(txtTotal.Text) - decimal.Parse(txtPaidBefore.Text) - decimal.Parse(txtPAid.Text)).ToString();
              
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            panel5.Visible = false;
            dataGridView1.Enabled = true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Functions.CheckValid(panel7))
                {
                    if (dataGridView1.CurrentRow != null)
                    {
                        Model.RestaurantEntities db = new Model.RestaurantEntities();

                        string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

                        var Currenttrx = db.BankTrxs.FirstOrDefault(p => p.Id == s);
                        Currenttrx.Paid = decimal.Parse(txtPaidBefore.Text) + decimal.Parse(txtPAid.Text);
                        Currenttrx.Rest = decimal.Parse(txtRest.Text);
                        if (Currenttrx.Rest <= 0)
                        {
                            Currenttrx.Ended = true;
                        }
                        if (db.SaveChanges() > 0)
                        {
                            tbl_box_inout tbl = new tbl_box_inout();
                            tbl.Id = d.GenerateIDByBranch(7);
                            tbl.Date = DateTime.Now;
                            tbl.Is_In = true;
                            tbl.Session_Id = Program.Session_Id;
                            tbl.Side = "تحصيل جزئي عملية تحويل بنكي رقم :" + Currenttrx.No + "  للعميل : " + Currenttrx.tbl_clients.client_name;
                            tbl.Value = decimal.Parse(txtPAid.Text);
                            db.tbl_box_inout.Add(tbl);
                            db.SaveChanges();
                            MessageBox.Show("تمت العملية بنجاح");
                            d.InsertIntoLog("BankTrxs", "سجل التحويلات", "تحصيل", "تم تحصيل تحويل رقم " + Currenttrx.No, null, null, Currenttrx.Id);
                            panel1.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            ShowData();
        }

        private void FrmBankTrxs_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("BankTrxs", "سجل التحويلات", "عرض", "تم فتح سجل التحويلات", null, null, null);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            FrmReports.frmCustomerBankTrxs f = new FrmReports.frmCustomerBankTrxs();
            f.ShowDialog();
        }
    }
}
