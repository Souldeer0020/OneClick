using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickPOS.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.Stores
{
    public partial class FrmProductSalesQuantities : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public FrmProductSalesQuantities()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            
            var s = uow.db.tbl_casher_sessions.Where(p => p.Branch_Id == Program.currentBranch.Id).OrderByDescending(p => p.DateFrom).ToList()
               .Select(x => new
               {
                   x.Id,
                   Text = x.DateFrom + " : من   " + x.tbl_users.user_name + " : الكاشير  "
               }).ToList();
            comboBox1.DataSource = s;
            comboBox1.ValueMember = "Id";
            comboBox1.DisplayMember = "Text";
            
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "إسم الصنف ",
                Width = 100,
                Name = "Name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "الكمية المباعة",
                Width = 150,
                Name = "stockIn",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "الكمية المرتجعة",
                Width = 100,
                Name = "stockOut",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = " صافي المبيع",
                Width = 150,
                Name = "stock",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = " سعر الوحدة",
                Width = 100,
                Name = "price",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = " الأجمالي للصنف",
                Width = 100,
                Name = "Total",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            ShowData();
        }
   
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        private void ShowData()
        {
            try
            {
                dataGridView1.Rows.Clear();
               
                string session_Id = comboBox1.SelectedValue.ToString();

                var lst = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.tbl_SaleBills.Session_Id == session_Id).Where(p => p.tbl_SaleBills.Date < dtpTo.Value && p.tbl_SaleBills.Date >= dtpFrom.Value).ToList();
                var res = lst.GroupBy(l => l.Product_Id).Select(x => new

                {
                    Name = x.FirstOrDefault().tbl_product.Name,
                    price = x.FirstOrDefault().UnitPrice,
                    stockIn = x.Where(p => p.tbl_SaleBills.is_refund != true).Sum(p => p.Quantity),
                    stockOut = x.Where(p => p.tbl_SaleBills.is_refund == true).Sum(p => p.Quantity),
                    stock = x.Where(p => p.tbl_SaleBills.is_refund != true).Sum(p => p.Quantity) - x.Where(p => p.tbl_SaleBills.is_refund == true).Sum(p => p.Quantity)

                }).Select(x => new
                {
                    x.Name,                      
                    x.price,
                    x.stock,
                    x.stockIn,
                    x.stockOut,
                    Total = x.stock * x.price
                }).ToList();

                if (textBox1.Text != "")
                    lst = lst.Where(p => p.Name.ToString() == textBox1.Text).ToList();
                
                foreach (var item in res)
                {
                    
                    dataGridView1.Rows.Add( item.Name, item.stockIn, item.stockOut.Value.removeZeros() , item.stock.Value.removeZeros(), item.price.Value.removeZeros(), item.Total.Value.removeZeros());
                }

                dataGridView1.Refresh();

                lblRowCount.Text = dataGridView1.Rows.Count.ToString();
            }

            catch (Exception ex) { }
        }

        private void btnShowReport1_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (comboBox1.SelectedValue != null)
            {
                string session_Id = comboBox1.SelectedValue.ToString();
                
                var s = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.tbl_SaleBills.Session_Id == session_Id).ToList();
                var res = s.GroupBy(l => l.Product_Id).Select(x => new
                {

                    Name = x.FirstOrDefault().tbl_product.Name,
                    price = x.FirstOrDefault().UnitPrice,
                    stockIn = x.Where(p => p.tbl_SaleBills.is_refund != true).Sum(p => p.Quantity),
                    stockOut = x.Where(p => p.tbl_SaleBills.is_refund == true).Sum(p => p.Quantity),
                    stock = x.Where(p => p.tbl_SaleBills.is_refund != true).Sum(p => p.Quantity) - x.Where(p => p.tbl_SaleBills.is_refund == true).Sum(p => p.Quantity)
                }).Select(x => new
                {
                    x.Name,
                    x.price,
                    x.stock,
                    x.stockIn,
                    x.stockOut,
                    Total = x.stock * x.price
                }).ToList();

                dataGridView1.DataSource = res;
                lblTotal.Text = res.Sum(p => p.Total).ToString();
                dataGridView1.Refresh();
            }
        }

        private void btnShowReport2_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (comboBox1.SelectedValue != null)
            {
                string session_Id = comboBox1.SelectedValue.ToString();
                
                var s = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.tbl_SaleBills.Date < dtpTo.Value && p.tbl_SaleBills.Date >= dtpFrom.Value).ToList();
                var res = s.GroupBy(l => l.Product_Id).Select(x => new
                {

                    Name = x.FirstOrDefault().tbl_product.Name,
                    price = x.FirstOrDefault().UnitPrice,
                    stockIn = x.Where(p => p.tbl_SaleBills.is_refund != true).Sum(p => p.Quantity),
                    stockOut = x.Where(p => p.tbl_SaleBills.is_refund == true).Sum(p => p.Quantity),
                    stock = x.Where(p => p.tbl_SaleBills.is_refund != true).Sum(p => p.Quantity) - x.Where(p => p.tbl_SaleBills.is_refund == true).Sum(p => p.Quantity)
                }).Select(x => new
                {
                    x.Name
                        ,
                    x.price
                        ,
                    x.stock,
                    x.stockIn,
                    x.stockOut,
                    Total = x.stock * x.price
                }).ToList();
                lblTotal.Text = res.Sum(p => p.Total).ToString();

                dataGridView1.DataSource = res;
                dataGridView1.Refresh();

            }
        }

        private void FrmProductSalesQuantities_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_sale_bill_transactions", "سجل كميات الأصناف المباعة", "عرض", "عرض سجل كميات الأصناف المباعة", null, null, null);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ShowData();
        }
    }
}
