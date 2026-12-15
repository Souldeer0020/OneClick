
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using OneClickPOS.Inventory;
using OneClickPOS.MainPagesForms;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.Permissions
{
    public partial class FrmStockPermissions : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;


        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmStockPermissions()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "Id";
            cmbBranch.DataSource = dropDownBusiness.LoadBranches();




            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.VoucherNumber,
                Width = 100,
                Name = "No",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.VoucherDocument,
                Width = 100,
                Name = "Way",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.VoucherType,
                Width = 100,
                Name = "type",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TransferCode,
                Width = 100,
                Name = "ConstraintId",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.SalesInvoiceCode,
                Width = 100,
                Name = "sale_bill_id",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.PurchaseInvoiceCode,
                Width = 100,
                Name = "purchase_bill_id",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.VoucherDate,
                Width = 180,
                Name = "DateString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.StoreName,
                Width = 100,
                Name = "store_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.StoreKeeper,
                Width = 100,
                Name = "store_manager",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowData(currentPageNumber);
        }
      
        private void ShowData(int pageNumber)
        {
            try
            {
                dataGridView1.Rows.Clear();
                
                var lst = uow.db.tbl_stock_permissions.OrderBy(p => p.No).Where(p => p.IsDeleted != true);

                if (textBox1.Text != "")
                {
                    int No = 0;
                    int.TryParse(textBox1.Text, out No);
                    lst = lst.Where(p => p.tbl_stores.store_name.Contains(textBox1.Text) || No == 0 || p.No == No);
                }

                if (dtpFrom.Value != null && CBDateFrom.Checked)
                {
                    lst = lst.Where(p => p.date.Value.Date >= dtpFrom.Value.Date);
                }

                if (dtpTo.Value != null && CBDateTo.Checked)
                {
                    lst = lst.Where(p => p.date.Value.Date <= dtpTo.Value.Date);
                }

                if (cmbStore.SelectedValue != null && CBStore.Checked)
                {
                    string StoreId = cmbStore.SelectedValue.ToString();
                    lst = lst.Where(p => p.store_id == StoreId);
                }

                if (cmbType.SelectedValue != null && CBType.Checked)
                {
                    string TypeId = cmbType.SelectedValue.ToString();
                    lst = lst.Where(p => p.type == TypeId);
                }

                int totalNumber = lst.Count();
                if (totalNumber == 0)
                {
                    lblCurrentPage.Text = "0";
                    lblLastPage.Text = "0";
                }
                else
                {
                    totalPagesNumber = (totalNumber % d.pageRowsCount) == 0 ? (int)(totalNumber / d.pageRowsCount) : (int)(totalNumber / d.pageRowsCount) + 1;
                    lblCurrentPage.Text = currentPageNumber.ToString();
                    lblLastPage.Text = totalPagesNumber.ToString();
                }

                lst = lst.OrderByDescending(p => p.date).Skip((pageNumber - 1) * d.pageRowsCount).Take(d.pageRowsCount);
                var currentPage = lst.ToList().Select(x => new
                {
                    x.Id,
                    x.No,
                    x.type,
                    Way = (x.ConstraintTypeId == 7 || x.ConstraintTypeId == 8) ? Messages.StockTransfer : (x.ConstraintTypeId == 1 || x.ConstraintTypeId == 2) ?
                     Messages.Invoices : "",
                    x.ConstraintTypeId,
                    x.ConstraintRowId,
                    sale_bill_id = x.ConstraintTypeId == 2 || x.ConstraintTypeId == 8 ? x.ConstraintRowId : "",
                    purchase_bill_id = x.ConstraintTypeId == 1 || x.ConstraintTypeId == 7 ? x.ConstraintRowId : "",
                    x.date,
                    x.store_id,
                    x.tbl_stores.store_name,
                    x.store_manager,
                    x.tbl_branches.branch_name
                    
                }).ToList();

                foreach (var item in currentPage)
                {
                    dataGridView1.Rows.Add(item.Id, item.No, item.Way, item.type, item.ConstraintTypeId, item.sale_bill_id, item.purchase_bill_id,
                        item.date.Value.ToString("yyyy/MM/dd - HH:mm:tt"), item.store_manager, item.store_name, item.branch_name);
                }

                dataGridView1.Refresh();
                lblRowCount.Text = totalNumber.ToString();
            }
            catch (Exception ex) { }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData(currentPageNumber);
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            string Id = null;
            try
            {
                Id = (string)dataGridView1.CurrentRow.Cells[0].Value;
            }
            catch
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoVoucherSelectedToView);
            }
            if (Id != null)
            {
                frmPermissionDetails f = new  frmPermissionDetails(Id);
                f.ShowDialog();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void FrmStockPermissions_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_stock_permissions", "سجل اذونات الصرف والأستلام", "عرض", "عرض سجل اذونات الصرف والأستلام", null, null, null);
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            currentPageNumber = totalPagesNumber;
            ShowData(currentPageNumber);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentPageNumber < totalPagesNumber)
            {
                currentPageNumber++;
                ShowData(currentPageNumber);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPageNumber < totalPagesNumber)
            {
                currentPageNumber++;
                ShowData(currentPageNumber);
            }
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // تأكد إن في قيمة مختارة
                if (cmbBranch.SelectedValue == null)
                    return;

                // أحياناً SelectedValue بيكون DataRowView وقت الربط
                if (cmbBranch.SelectedValue is DataRowView)
                    return;

                // تحويل آمن
                if (!int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                    return;

                // تحميل البيانات
                var stores = dropDownBusiness.LoadStoreByBranch(branchId);

                // لو مفيش بيانات
                if (stores == null)
                {
                    cmbStore.DataSource = null;
                    return;
                }

                cmbStore.DisplayMember = "Name";
                cmbStore.ValueMember = "Id";
                cmbStore.DataSource = stores;
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingStoresWithNewline, ex.Message, Environment.NewLine),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
