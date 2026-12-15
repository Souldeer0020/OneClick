using System;
using System.Linq;
using OneClickPOS.Data;
using System.Windows.Forms;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using OneClickPOS.ReportMaker;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickPOS.FrmReports;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmDeletedOrdersManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmDeletedOrdersManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region LoadDropDowns

            LoadBranches();

            #endregion

            var locale = Program.currentBranch.Locale;

            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceNumber,
                Width = 100,
                Name = "bill_no",
                DataPropertyName = "No",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceDate,
                Width = 190,
                Name = "bill_date",
                DataPropertyName = "Date",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ClientPhone,
                Width = 150,
                Name = "client_phone",
                DataPropertyName = "ClientPhone",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ClientName,
                Width = 250,
                Name = "client_name",
                DataPropertyName = "ClientName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CashierName,
                Width = 250,
                Name = "Casher_Id",
                DataPropertyName = "CashierName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = locale == "مصري" ? " إسم الطيار " : Messages.DeliveryDriver,
                Width = 250,
                Name = "de_name",
                DataPropertyName = "DeliveryManName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = locale == "مصري" ? "كابتن الصالة " : Messages.LocalCaptain,
                Width = 250,
                Name = "sc_Name",
                DataPropertyName = "CaptainName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceType,
                Width = 150,
                Name = "billType",
                DataPropertyName = "BillType",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.OperationType,
                Width = 150,
                Name = "type",
                DataPropertyName = "Type",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Total,
                Width = 150,
                Name = "bill_total",
                DataPropertyName = "Total",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DiscountPercentage,
                Width = 120,
                Name = "DiscountPer",
                DataPropertyName = "DiscountPercent",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DiscountValue,
                Width = 120,
                Name = "DiscountVal",
                DataPropertyName = "DiscountValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalAfterDiscount,
                Width = 120,
                Name = "TotalAfterDiscount",
                DataPropertyName = "TotalAfterDiscount",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ServiceValue,
                Width = 120,
                Name = "Service",
                DataPropertyName = "Service",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalAfterService,
                Width = 120,
                Name = "TotalAfterService",
                DataPropertyName = "TotalAfterService",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TaxPercentage,
                Width = 120,
                Name = "VatPercent",
                DataPropertyName = "TaxPercent",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TaxValue,
                Width = 120,
                Name = "VatValue",
                DataPropertyName = "TaxValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalAfterTax,
                Width = 120,
                Name = "TotalAfterVat",
                DataPropertyName = "TotalAfterTax",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DeliveryService,
                Width = 120,
                Name = "ChargingCost",
                DataPropertyName = "ChargingCost",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.FinalValue,
                Width = 150,
                Name = "bill_final",
                DataPropertyName = "FinalValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Paid,
                Width = 150,
                Name = "bill_paid",
                DataPropertyName = "Paid",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Remaining,
                Width = 150,
                Name = "bill_rest",
                DataPropertyName = "Rest",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DeletionDate,
                Width = 150,
                Name = "DeletedDate",
                DataPropertyName = "DeletedDate",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.User,
                Width = 150,
                Name = "LastUserDeletedBill",
                DataPropertyName = "LastUserDeletedBill",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            //ShowData(currentPageNumber);
        }

        private void FrmDeletedOrdersManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "سجل الطلبات المحذوفة", "عرض", "عرض سجل الطلبات المحذوفة", null, null, null);
        }

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                DevExpress.XtraSplashScreen.SplashScreenManager.ShowDefaultWaitForm(Messages.Loading, Messages.PleaseWait);

                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                };

                int? selectedBranchId = null;

                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    if (int.TryParse(cmbBranches.SelectedValue.ToString(), out int bId))
                    {
                        selectedBranchId = bId;
                    }
                }

                var bus = CreateBillBusiness();
                var result = await bus.GetDeletedOrdersAsync(dto, selectedBranchId);

                dgvDetails.AutoGenerateColumns = false;
                dgvDetails.DataSource = null;
                dgvDetails.DataSource = result.Data;

                lblTotalFinal.Text = result.Summary.TotalFinal.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();

                btnFirst.Enabled = currentPageNumber > 1;
                btnPrevious.Enabled = currentPageNumber > 1;
                btnNext.Enabled = currentPageNumber < totalPagesNumber;
                btnLastPage.Enabled = currentPageNumber < totalPagesNumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (DevExpress.XtraSplashScreen.SplashScreenManager.Default != null)
                {
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();
                }
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";
                
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Select(p => new { p.Id, p.branch_name })
                    .ToList();

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cbBranch.Checked = true;
                cbBranch.Enabled = hasAccess;
                cmbBranches.Enabled = hasAccess;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private BillBusiness CreateBillBusiness()
        {
            return new BillBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        #endregion

        #region Buttons

        private async void btnRestoreOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ImportantFunctions.CheckPermission(sender))
                    return;

                if (dgvDetails.CurrentRow == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoice, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmRestoreInvoice, Messages.Confirm, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                string billId = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                
                var billBusiness = new BillBusiness(new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id));
                await billBusiness.RestoreDeletedBillAsync(billId);

                d.InsertIntoLog(
                    "tbl_SaleBills",
                    "سجل الطلبات المحذوفة",
                    "استعادة الطلب",
                    "استعادة الطلب",
                    null,
                    null,
                    billId);

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.RestoredSuccessfully, Messages.Restore, MessageBoxButtons.OK, MessageBoxIcon.Information);

                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoice, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

                FrmInvoiceDetail f = new FrmInvoiceDetail(s, true);
                f.ShowDialog();

                ShowData(currentPageNumber);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoice, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
            var bill = uow.db.tbl_SaleBills.FirstOrDefault(p =>
                         p.Id == id &&
                         p.SysK == uow.SysK &&
                         p.IsDeleted == true);

            if (bill == null)
                return;

            // استدعاء طباعة الفاتورة المحذوفة مع تمرير isDeleted = true
            ReportFunctions.printSaleBill2(
                bill: bill,
                userId: Program.Casher_Id,
                machineId: Program.Machine.Id,
                isDeleted: true
            );
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ImportantFunctions.CheckPermission(sender))
                    return;

                if (dgvDetails.CurrentRow == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoice, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmFinalDeleteInvoice, Messages.Confirm, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                string billId = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                
                var billBusiness = new BillBusiness(new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id));
                await billBusiness.PermanentlyDeleteBillAsync(billId);

                d.InsertIntoLog(
                    "tbl_SaleBills",
                    "سجل الطلبات المحذوفة",
                    "حذف",
                    "حذف نهائي للفاتورة",
                    null,
                    null,
                    billId);

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.FinalDeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);

                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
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

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPageNumber < totalPagesNumber)
            {
                currentPageNumber++;
                ShowData(currentPageNumber);
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentPageNumber > 1)
            {
                currentPageNumber--;
                ShowData(currentPageNumber);
            }
        }

        #endregion

        #region Events

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbBranch.Checked)
            {
                currentPageNumber = 1;
                ShowData(currentPageNumber);
            }
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);
            
            cmbBranches.Enabled = cbBranch.Checked && hasAccess;

            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        #endregion

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                bool hasAllBranchesAccess =
                    userBusiness.IsAdmin(Program.Casher_Id) ||
                    Program.CurrentUserPermissions.Contains(286);

                int? branchId = null;

                if (hasAllBranchesAccess)
                {
                    if (cbBranch.Checked && cmbBranches.SelectedValue != null &&
                        int.TryParse(cmbBranches.SelectedValue.ToString(), out int bId))
                    {
                        branchId = bId;
                    }
                }
                else
                {
                    branchId = Program.currentBranch?.Id;
                }

                string search = "";
                SortingDto sortingDto = null;
                bool isArabic = true;

                var bus = CreateBillBusiness();
                var data = await bus.GetDeletedOrdersReportAsync(branchId, search, sortingDto, isArabic);

                OneClickPOS.FrmReports.PrepareReport.ViewReport(
       null,
       data.ReportName,
       data.ReportTitle,
       data.Pairs ?? new Dictionary<string, object>(),
       data.DataTable
   );
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }
    }
}
