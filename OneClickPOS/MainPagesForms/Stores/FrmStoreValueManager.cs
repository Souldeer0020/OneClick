using OneClickBusiness.SearchModel;
using System.Collections.Generic;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickBusiness.VM;
using OneClickPOS.Data;
using System.Drawing;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Stores
{
    public partial class FrmStoreValueManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;
        private bool _isInitializing = true;

        private class StoreValueRowVM
        {
            public object Id { get; set; }
            public object No { get; set; }
            public string ItemType { get; set; }
            public string Name { get; set; }
            public object Balance { get; set; }
            public object PurchasePrice { get; set; }
            public object Total { get; set; }
            public string StoreName { get; set; }
            public string BranchName { get; set; }
        }

        public FrmStoreValueManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            
            cbStore.Checked = false;
            cmbStore.Enabled = false;

            LoadBranches();
            _isInitializing = false;
        }

        private async void FrmStoreValueManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog(null, " سجل قيمة المخزن ", "عرض", "عرض سجل قيمة المخزن", null, null, null);
            await ShowDataAsync();
        }

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            cmbBranches.Enabled = cbBranch.Checked;
            ConditionDropDownAndCheckBox();
        }

        private void cbStore_CheckedChanged(object sender, EventArgs e)
        {
            cmbStore.Enabled = cbStore.Checked;
        }

        private async void cbLastPurchasePrice_CheckedChanged(object sender, EventArgs e)
        {
            colPurchasePrice.HeaderText = cbLastPurchasePrice.Checked ? Messages.LastPurchasePrice : Messages.UnitCost;
            await ShowDataAsync();
        }

        private async void FilterRadio_CheckedChanged(object sender, EventArgs e)
        {
            if (_isInitializing) return;

            if (sender is RadioButton rb && rb.Checked)
            {
                await ShowDataAsync();
            }
        }

        private int? GetSelectedBranchId()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null &&
                int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
            {
                return branchId;
            }
            return null;
        }

        private StoreValueSM BuildSearchModel(int type)
        {
            int? branchId = GetSelectedBranchId();

            // لا يأخذ قيمة المخزن إلا إذا كان cbStore محدد
            string storeId = (cbStore.Checked && cmbStore.SelectedIndex != -1 && cmbStore.SelectedValue != null)
                ? cmbStore.SelectedValue.ToString()
                : null;

            return new StoreValueSM
            {
                StoreId = storeId,
                BranchId = branchId,
                BeforeDate = cbDate.Checked ? dtpFrom.Value : (DateTime?)null,
                UseLastPurchasePrice = cbLastPurchasePrice.Checked,
                Type = type
            };
        }

        private async Task ShowDataAsync(int page = 1)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var dto = new PaginationDTO
                {
                    Page = 1,
                    PageSize = int.MaxValue,
                    Search = txtSearch.Text?.Trim()
                };

                var business = CreateInventoryBusiness();
                var unifiedRows = new List<StoreValueRowVM>();
                decimal grandTotal = 0m;
                int totalCount = 0;

                // 1. جلب الأصناف (Type = 1)
                if (rbAll.Checked || rbProducts.Checked)
                {
                    var productSm = BuildSearchModel(1);
                    var productResult = await business.GetStoreValue(dto, productSm);

                    if (productResult?.Data != null)
                    {
                        unifiedRows.AddRange(productResult.Data.Select(p => new StoreValueRowVM
                        {
                            Id = null,
                            No = p.No,
                            ItemType = "صنف",
                            Name = p.Name,
                            Balance = p.Balance,
                            PurchasePrice = p.PurchasePrice,
                            Total = p.Total,
                            StoreName = p.StoreName,
                            BranchName = p.ProductBranchName
                        }));
                    }

                    grandTotal += ParseSummaryTotal(productResult?.Summary?.EndTotal);
                    totalCount += productResult?.Summary?.Count ?? 0;
                }

                // 2. جلب الخامات (Type = 2) إذا كان الاختيار "الكل" أو "الخامات فقط"
                if (rbAll.Checked || rbComponents.Checked)
                {
                    var componentSm = BuildSearchModel(2);
                    var componentResult = await business.GetStoreValue(dto, componentSm);

                    if (componentResult?.Data != null)
                    {
                        unifiedRows.AddRange(componentResult.Data.Select(c => new StoreValueRowVM
                        {
                            Id = null,
                            No = c.No,
                            ItemType = "خامة",
                            Name = c.Name,
                            Balance = c.Balance,
                            PurchasePrice = c.PurchasePrice,
                            Total = c.Total,
                            StoreName = c.StoreName,
                            BranchName = c.ComponentBranchName
                        }));
                    }

                    grandTotal += ParseSummaryTotal(componentResult?.Summary?.EndTotal);
                    totalCount += componentResult?.Summary?.Count ?? 0;
                }

                dgvStoreValue.AutoGenerateColumns = false;
                dgvStoreValue.DataSource = null;
                dgvStoreValue.DataSource = unifiedRows;

                UpdateSummaryLabels();
                txtItemsCount.Text = totalCount.ToString();
                txtEndTotal.Text = grandTotal.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void UpdateSummaryLabels()
        {
            if (rbProducts.Checked)
            {
                lblCountTitle.Text = Messages.ItemsCountInStore;
                lblTotalTitle.Text = Messages.TotalItemsValue;
            }
            else if (rbComponents.Checked)
            {
                lblCountTitle.Text = Messages.ComponentsCountInStore;
                lblTotalTitle.Text = Messages.TotalComponentsValue;
            }
            else
            {
                lblCountTitle.Text = Messages.TotalCountInStore;
                lblTotalTitle.Text = Messages.TotalStoreValue;
            }
        }

        private decimal ParseSummaryTotal(string endTotalText)
        {
            if (string.IsNullOrWhiteSpace(endTotalText))
                return 0m;

            string cleaned = endTotalText.Replace(",", "").Trim();
            return decimal.TryParse(cleaned, out decimal val) ? val : 0m;
        }

        private void dgvStoreValue_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvStoreValue.Columns[e.ColumnIndex].Name == "colType" && e.Value != null)
            {
                string rawType = e.Value.ToString();

                if (rawType == "خامة")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);

                    e.Value = Messages.Component;
                    e.FormattingApplied = true;
                }
                else if (rawType == "صنف")
                {
                    e.CellStyle.BackColor = Color.FromArgb(219, 234, 254);
                    e.CellStyle.ForeColor = Color.FromArgb(30, 64, 175);

                    e.Value = Messages.Item; 
                    e.FormattingApplied = true;
                }
            }
        }

        private void InitializeDropDowns()
        {
            var storesList = dropDownBusiness.LoadStores();
            if (storesList != null && storesList.Any())
            {
                cmbStore.DisplayMember = "Name";
                cmbStore.ValueMember = "Id";
                cmbStore.DataSource = storesList;
                cmbStore.SelectedIndex = 0;
            }
            else
            {
                cmbStore.DataSource = null;
                cmbStore.SelectedIndex = -1;
            }
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null)
            {
                LoadStoresForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";
                cmbBranches.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranches.Enabled = hasAccess;
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                {
                    var storesList = dropDownBusiness.LoadStores(branchId);

                    if (storesList != null && storesList.Any())
                    {
                        cmbStore.DisplayMember = "Name";
                        cmbStore.ValueMember = "Id";
                        cmbStore.DataSource = storesList;
                        cmbStore.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbStore.DataSource = null;
                        cmbStore.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbStore.DataSource = null;
                    cmbStore.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingStores, ex.Message));
            }
        }

        private InventoryBusiness CreateInventoryBusiness()
        {
            return new InventoryBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ShowDataAsync();
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await ShowDataAsync();
        }

        private async void btnCustomSearch_Click(object sender, EventArgs e)
        {
            await ShowDataAsync();
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                bool hasAllBranchesAccess =
                    userBusiness.IsAdmin(Program.Casher_Id) ||
                    Program.CurrentUserPermissions.Contains(286);

                int? branchId = hasAllBranchesAccess
                    ? GetSelectedBranchId()
                    : Program.currentBranch?.Id;

                string storeId = (cbStore.Checked && cmbStore.SelectedIndex != -1 && cmbStore.SelectedValue != null)
                    ? cmbStore.SelectedValue.ToString()
                    : null;

                var sm = new StoreValueSM
                {
                    BranchId = branchId,
                    StoreId = storeId,
                    BeforeDate = cbDate.Checked ? dtpFrom.Value : (DateTime?)null,
                    UseLastPurchasePrice = cbLastPurchasePrice.Checked,
                    Type = rbProducts.Checked ? 1 : (rbComponents.Checked ? 2 : 0)
                };

                var dto = new PaginationDTO
                {
                    Page = 1,
                    PageSize = int.MaxValue,
                    Search = txtSearch.Text?.Trim()
                };

                bool includeProducts = rbAll.Checked || rbProducts.Checked;
                bool includeComponents = rbAll.Checked || rbComponents.Checked;
                bool isArabic = true;

                var business = CreateInventoryBusiness();
                var data = await business.GetStoreValueReportAsync(
                    dto,
                    sm,
                    includeProducts,
                    includeComponents,
                    isArabic
                );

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
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}