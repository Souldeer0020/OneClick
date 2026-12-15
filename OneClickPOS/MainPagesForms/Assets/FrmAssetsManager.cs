using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.SearchModel;
using OneClickBusiness.DTOS;
using OneClickPOS.Data;
using Extensions;
using OneClickBusiness.Resources;
using OneClickPOS.FrmReports;
using System.Collections.Generic;

namespace OneClickPOS.Assets
{
    public partial class FrmAssetsManager : Form
    {
        private UnitOfWork uow;
        private AssetsBusiness assetsBusiness;
        private ImportantFunctions d;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public FrmAssetsManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            assetsBusiness = new AssetsBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            // تم إزالة الاستدعاءات من هنا لمنع حدوث التداخل على الـ DbContext
        }

        private async void FrmAssetsManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("Assets", "الأصول الثابتة", "عرض", "فتح شاشة إدارة الأصول الثابتة", null, null, null);

            // تحميل القوائم أولاً والانتظار حتى تنتهي بالكامل
            await LoadDropDownsAsync();

            // ثم عرض البيانات بعد التأكد من اكتمال تحميل القوائم لعدم حدوث تداخل
            await ShowDataAsync(currentPageNumber);
        }

        private async Task LoadDropDownsAsync()
        {
            try
            {
                var categories = await assetsBusiness.GetAllCategoriesAsync(new PaginationDTO { Page = 1, PageSize = 1000 });
                cmbCategories.DataSource = categories.Data;
                cmbCategories.DisplayMember = "Name";
                cmbCategories.ValueMember = "Id";
                cmbCategories.SelectedIndex = -1;

                var branches = uow.db.tbl_branches.Where(p => p.SysK == Program.SysK).Select(p => new { p.Id, p.branch_name }).ToList();
                cmbBranches.DataSource = branches;
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.errorLoadingLists + ex.Message);
            }
        }

        public async Task ShowDataAsync(int pageNumber)
        {
            try
            {
                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount > 0 ? d.pageRowsCount : 25,
                    Search = txtSearch.Text.Trim()
                };

                var sm = new AssetSM
                {
                    CategoryId = (cbCategory.Checked && cmbCategories.SelectedValue != null) ? cmbCategories.SelectedValue.ToString() : null,
                    BranchId = (cbBranch.Checked && cmbBranches.SelectedValue != null) ? Convert.ToInt32(cmbBranches.SelectedValue) : (int?)null,
                    FromPurchaseDate = cbDateFrom.Checked ? dtpDateFrom.Value.Date : (DateTime?)null,
                    ToPurchaseDate = cbDateTo.Checked ? dtpDateTo.Value.Date : (DateTime?)null
                };

                var result = await assetsBusiness.GetAllAsync(dto, sm);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                btnFirst.Enabled = currentPageNumber > 1;
                btnPrevious.Enabled = currentPageNumber > 1;
                btnNext.Enabled = currentPageNumber < totalPagesNumber;
                btnLastPage.Enabled = currentPageNumber < totalPagesNumber;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorDisplayingData + ex.Message);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            using (var frm = new frmAddEditAsset())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    await ShowDataAsync(currentPageNumber);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            if (dataGridView1.CurrentRow != null)
            {
                string id = dataGridView1.CurrentRow.Cells["colId"].Value?.ToString();
                using (var frm = new frmAddEditAsset(id))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        await ShowDataAsync(currentPageNumber);
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.selectAssetToEdit, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.selectAssetToDelete, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.sureDeletingThisAsset, Messages.ConfirmDelete, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string id = dataGridView1.CurrentRow.Cells["colId"].Value?.ToString();

            try
            {
                await assetsBusiness.DeleteAssetAsync(id);
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.assetDeletedSuccessfully, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);
                await ShowDataAsync(currentPageNumber);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCategories_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmAssetCategoriesManager())
            {
                frm.ShowDialog();
                await LoadDropDownsAsync();
            }
        }

        private async void btnCalculateDep_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            using (var frm = new frmCalculateDepreciation())
            {
                frm.ShowDialog();
                await ShowDataAsync(currentPageNumber);
            }
        }

        private async void btnDisposeAsset_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            if (dataGridView1.CurrentRow != null)
            {
                string assetId = dataGridView1.CurrentRow.Cells["colId"].Value?.ToString();
                using (var frm = new frmAssetDisposal(assetId))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        await ShowDataAsync(currentPageNumber);
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.selectAssetToBeExcluded, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e) => await ShowDataAsync(1);
        private async void btnCustomSearch_Click(object sender, EventArgs e) => await ShowDataAsync(1);
        private async void txtSearch_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) await ShowDataAsync(1); }

        private async void btnFirst_Click(object sender, EventArgs e) => await ShowDataAsync(1);
        private async void btnPrevious_Click(object sender, EventArgs e) { if (currentPageNumber > 1) await ShowDataAsync(--currentPageNumber); }
        private async void btnNext_Click(object sender, EventArgs e) { if (currentPageNumber < totalPagesNumber) await ShowDataAsync(++currentPageNumber); }
        private async void btnLastPage_Click(object sender, EventArgs e) => await ShowDataAsync(totalPagesNumber);

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var dialog = new FolderBrowserDialog();
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string path = System.IO.Path.Combine(dialog.SelectedPath, $"FixedAssets_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                    DataTable dt = new DataTable();
                    dt.Columns.Add("كود الأصل");
                    dt.Columns.Add("اسم الأصل");
                    dt.Columns.Add("التصنيف");
                    dt.Columns.Add("الفرع");
                    dt.Columns.Add("تاريخ الشراء");
                    dt.Columns.Add("التكلفة", typeof(decimal));
                    dt.Columns.Add("إهلاك %", typeof(decimal));
                    dt.Columns.Add("مجمع الإهلاك", typeof(decimal));
                    dt.Columns.Add("القيمة الدفترية", typeof(decimal));
                    dt.Columns.Add("الحالة");

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        dt.Rows.Add(
                            row.Cells["colAssetCode"].Value,
                            row.Cells["colAssetName"].Value,
                            row.Cells["colCategoryName"].Value,
                            row.Cells["colBranchName"].Value,
                            row.Cells["colPurchaseDate"].Value,
                            Convert.ToDecimal(row.Cells["colTotalCost"].Value ?? 0),
                            Convert.ToDecimal(row.Cells["colDepRate"].Value ?? 0),
                            Convert.ToDecimal(row.Cells["colAccumulatedDep"].Value ?? 0),
                            Convert.ToDecimal(row.Cells["colNetBookValue"].Value ?? 0),
                            row.Cells["colStatus"].Value
                        );
                    }

                    dt.ExportToExcel(path);
                    System.Diagnostics.Process.Start(path);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.errorWhileExporting + ex.Message);
            }
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                var sm = new AssetSM
                {
                    CategoryId = (cbCategory.Checked && cmbCategories.SelectedValue != null)
                        ? cmbCategories.SelectedValue.ToString()
                        : null,
                    BranchId = (cbBranch.Checked && cmbBranches.SelectedValue != null)
                        ? (int?)Convert.ToInt32(cmbBranches.SelectedValue)
                        : null,
                    FromPurchaseDate = cbDateFrom.Checked ? dtpDateFrom.Value.Date : (DateTime?)null,
                    ToPurchaseDate = cbDateTo.Checked ? dtpDateTo.Value.Date : (DateTime?)null
                };

                string search = txtSearch?.Text?.Trim() ?? "";
                SortingDto sortingDto = null;
                bool isArabic = true;

                var data = await assetsBusiness.GetAssetsReportAsync(sm, search, sortingDto, isArabic);

                PrepareReport.ViewReport(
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