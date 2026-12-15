using Point_of_sales.Data.ImportantFunctions;
using Point_of_sales.Model;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Point_of_sales.Casher
{
    public partial class FrmCaptainsAccount : Form
    {
        Model.RestaurantEntities db = new Model.RestaurantEntities();
        Functions d = new Functions();

        public FrmCaptainsAccount()
        {
            InitializeComponent();
            lbFaceBook.Click += Functions.btnFaceBookClick;
            lbInstagram.Click += Functions.btnInstagramClick;
            lbTwitter.Click += Functions.btnTwitterClick;

            Functions.FillCmb(ref cmbSalaCaptin, "sc_Name", "Id", "tbl_SalaCaptain");

            var s = db.tbl_casher_sessions.Where(p => p.Branch_Id == Program.branch_Id).OrderByDescending(p => p.DateFrom).ToList()
           .Select(x => new {
               x.Id,
               Text = x.DateFrom + " : من   " + x.tbl_users.user_name + " : الكاشير  "
           }).ToList();
            cmbSessions.DataSource = s;
            cmbSessions.ValueMember = "Id";
            cmbSessions.DisplayMember = "Text";


            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "رقم الفاتورة ",
                Width = 100,
                Name = "bill_no",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "تاريخ الفاتورة",
                Width = 150,
                Name = "DateString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "وقت الفاتورة",
                Width = 100,
                Name = "bill_time",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = " إسم العميل",
                Width = 150,
                Name = "client_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "اجمالي الخدمة",
                Width = 100,
                Name = "services",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "إجمالي الفاتورة",
                Width = 100,
                Name = "bill_final",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = " المدفوع",
                Width = 100,
                Name = "bill_paid",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = " المتبقي",
                Width = 100,
                Name = "bill_rest",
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
                if (cmbSalaCaptin.SelectedItem == null)
                {
                    MessageBox.Show("اختار الدليفري");
                }

                if (cmbSessions.SelectedItem == null)
                {
                    MessageBox.Show("اختار الوردية");
                }
                if (cmbSalaCaptin.SelectedItem != null && cmbSessions.SelectedItem != null)
                {
                    dataGridView1.Rows.Clear();
                    db = new RestaurantEntities();
                    string session_Id = cmbSessions.SelectedValue.ToString();
                    string Captin = cmbSalaCaptin.SelectedValue.ToString();

                    var lst = db.tbl_SaleBills.Where(p => p.SalaCaptinId == Captin).OrderByDescending(p => p.Date).Where(p => p.Session_Id == session_Id).ToList().Where(p => p.is_refund != true).ToList().Select(x => new

                    {
                        x.Id,
                        bill_no = x.Count,
                        bill_date = x.Date,
                        DateString = x.Date.ToString("dd MMM yyyy"),
                        bill_time = x.Date.ToShortTimeString(),
                        client_name = x.Client_Name,
                        bill_final = Math.Round((double)x.FinalValue, 2, MidpointRounding.AwayFromZero),
                        services = Math.Round((double)x.Service, 2, MidpointRounding.AwayFromZero),
                        bill_rest = Math.Round((double)x.Rest, 2, MidpointRounding.AwayFromZero),
                        bill_paid = Math.Round((double)x.Paid, 2, MidpointRounding.AwayFromZero),


                    }).ToList();
                    if (textBox1.Text != "")
                        lst = lst.Where(p => p.bill_no.ToString() == textBox1.Text || p.client_name.Contains(textBox1.Text)).ToList();

                    if (chFromDate.Checked)
                    {
                        lst = lst.Where(p => p.bill_date > dtpFrom.Value).ToList();
                    }

                    if (chToDate.Checked)
                    {
                        lst = lst.Where(p => p.bill_date < dtpTo.Value).ToList();
                    }

                    double sum = 0;
                    double servicesSum = 0;
                    foreach (var item in lst)
                    {
                        dataGridView1.Rows.Add(item.Id, item.bill_no, item.DateString, item.bill_time, item.client_name, item.services, item.bill_final, item.bill_paid, item.bill_rest);
                        double paid = item.bill_paid;
                        double serviceCost = item.services;
                        sum += paid;
                        servicesSum += serviceCost;
                    }
                    dataGridView1.Refresh();
                    txtPaid.Text = sum.ToString();
                    txtServicesTotals.Text = servicesSum.ToString();
                    txtRowCount.Text = dataGridView1.Rows.Count.ToString();
                }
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

        private void lbFaceBook_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowData();
            panel6.Visible = false;
        }

        private void btnShowReport1_Click(object sender, EventArgs e)
        {
            if (cmbSessions.SelectedValue != null)
            {
                panel6.Visible = true;
            }
            else
            {
                MessageBox.Show("اختار الوردية");
            }
        }

        private void btnShowReport2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                ReportMaker.ReportFunctions.printCaptainAccountReport(cmbSessions.SelectedValue.ToString(), cmbSalaCaptin.SelectedValue.ToString());
            }
            else
            {
                MessageBox.Show("لا توجد بيانات للطباعة");
            }
        }

        private void dataGridView1_DataSourceChanged(object sender, EventArgs e)
        {
            decimal sum = 0;

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                decimal paid = (decimal)dataGridView1.Rows[i].Cells[8].Value;
                sum += paid;

            }
            Total.Text = sum.ToString();
        }

        private void button43_Click(object sender, EventArgs e)
        {
            panel6.Visible = false;
        }
    }
}
