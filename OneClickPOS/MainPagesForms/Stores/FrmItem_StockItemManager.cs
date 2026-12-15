using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.Stores
{
    public partial class FrmItem_StockItemManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public FrmItem_StockItemManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;


            cmbStores.DisplayMember = "Name";
            cmbStores.ValueMember = "Id";
            cmbStores.DataSource = dropDownBusiness.LoadStores();

           

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "الباركود",
                Width = 100,
                Name = "Barcode",
                DataPropertyName = "Barcode",
                SortMode = DataGridViewColumnSortMode.Automatic,               
                CellTemplate = new DataGridViewTextBoxCell() { }
            }); dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "إسم الصنف",
                Width = 120,
                Name = "ItemName",
                DataPropertyName = "ItemName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "الوحدة ",
                Width = 160,
                Name = "unitName",
                DataPropertyName = "UnitName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            }); dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "الرصيد الافتتاحي",
                Width = 150,
                Name = "openBalance",
                DataPropertyName = "OpenBalance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "الكمية الواردة",
                Width = 150,
                Name = "stock_in",
                DataPropertyName = "StockIn",
                SortMode = DataGridViewColumnSortMode.Automatic,               
                CellTemplate = new DataGridViewTextBoxCell() { }
            });            
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "الكمية المنصرفة",
                Width = 150,
                Name = "stock_out",
                DataPropertyName = "StockOut",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "الرصيد الحالي",
                Width = 120,
                Name = "Stock",
                DataPropertyName = "Balance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "اسم المخزن",
                Width = 120,
                Name = "StoreName",
                DataPropertyName = "StoreName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowData();
        }

        private void ShowData()
        {
            try
            {
                string storeId = (CBStores.Checked && cmbStores.SelectedValue != null)
                    ? cmbStores.SelectedValue.ToString()
                    : null;

                string storeName = (CBStores.Checked && cmbStores.SelectedValue != null)
                    ? cmbStores.Text.ToString()
                    : "كل المخازن";

                string searchText = textBox1.Text.Trim();

                string sql = @"SELECT 
    p.Id,
    p.Barcode,
    p.Name AS ItemName,
    u.Name AS UnitName,

    ROUND(ISNULL((
        SELECT SUM(ob.Quantity)
        FROM tbl_stock_open_balance AS ob
        WHERE ob.ProductId = p.Id AND (ISNULL(ob.IsDeleted, 0) <> 1)
        " + (storeId != null ? "AND ob.StoreId = @StoreId" : "") + @"
    ), 0), 3) AS OpenBalance,

    ROUND(ISNULL(SUM(spi.stock_in), 0) / ISNULL(u.QuantityFromParent, 1), 3) AS StockIn,
    ROUND(ISNULL(SUM(spi.stock_out), 0) / ISNULL(u.QuantityFromParent, 1), 3) AS StockOut,

    ROUND(
        ISNULL((
            SELECT SUM(ob.Quantity)
            FROM tbl_stock_open_balance AS ob
            WHERE ob.ProductId = p.Id AND (ISNULL(ob.IsDeleted, 0) <> 1)
            " + (storeId != null ? "AND ob.StoreId = @StoreId" : "") + @"
        ), 0) + 
        ((ISNULL(SUM(spi.stock_in), 0) - ISNULL(SUM(spi.stock_out), 0)) / ISNULL(u.QuantityFromParent, 1)), 3
    ) AS Balance

FROM tbl_product AS p
LEFT JOIN tbl_units AS u ON p.UnitId = u.Id
LEFT JOIN tbl_stock_permissions_info AS spi 
    ON spi.ItemId = p.Id AND spi.IsDeleted <> 1
LEFT JOIN tbl_stock_permissions AS sp 
    ON sp.Id = spi.stock_permission_id " + (storeId != null ? "AND sp.store_id = @StoreId" : "") + @"
LEFT JOIN tbl_stores AS s 
    ON s.Id = sp.store_id
WHERE ISNULL(p.Deleted,0) <> 1 AND p.StockTypeIndex = 0
";

                List<string> filters = new List<string>();
                if (!string.IsNullOrEmpty(searchText))
                    filters.Add("(p.Barcode LIKE '%' + @SearchText + '%' OR p.Name LIKE '%' + @SearchText + '%')");

                if (filters.Count > 0)
                    sql += " AND " + string.Join(" AND ", filters);

                sql += @" GROUP BY p.Id, p.Barcode, p.Name, u.Name, u.QuantityFromParent, s.store_name
                  ORDER BY u.QuantityFromParent";

                using (SqlConnection con = new SqlConnection(uow.CS))
                {
                    SqlCommand cmd = new SqlCommand(sql, con);

                    if (!string.IsNullOrEmpty(searchText))
                        cmd.Parameters.AddWithValue("@SearchText", searchText);

                    if (storeId != null)
                        cmd.Parameters.AddWithValue("@StoreId", storeId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dt.Columns.Add("StoreName", typeof(string));
                    foreach (DataRow row in dt.Rows)
                        row["StoreName"] = storeName;

                    dataGridView1.AutoGenerateColumns = false;
                    dataGridView1.DataSource = dt;

                    decimal totalBalance = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["Balance"] == DBNull.Value ? 0 : r["Balance"]));
                    lblTotalFinal.Text = totalBalance.ToString("N2");
                    lblRowCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل البيانات: " + ex.Message);
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }      

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void FrmItem_StockItemManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_product", " سجل رصيد الصنف", "عرض", "عرض سجل رصيد الصنف", null, null, null);
        }
    }
}
