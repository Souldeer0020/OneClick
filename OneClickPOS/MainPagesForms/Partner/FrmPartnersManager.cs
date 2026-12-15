using System;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using OneClickPOS.FrmReports;
using System.Collections.Generic;
namespace OneClickPOS.Partners
{
    public partial class FrmPartnersManager : Form
    {
        private UnitOfWork uow;
        private PartnersBusiness partnersBusiness;
        private ImportantFunctions d;

        public FrmPartnersManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            partnersBusiness = new PartnersBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            LoadData();
        }

        private void FrmPartnersManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("Partners", "حسابات الشركاء", "عرض", "فتح شاشة إدارة حسابات الشركاء", null, null, null);
        }

        private async void LoadData()
        {
            try
            {
                var dto = new PaginationDTO { Page = 1, PageSize = 1000, Search = txtSearch.Text.Trim() };
                var result = await partnersBusiness.GetAllPartnersAsync(dto);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = result.Data;
                lblRowCount.Text = result.TotalCounts.ToString();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingData, ex.Message));
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            using (var frm = new frmAddEditPartner())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            if (dataGridView1.CurrentRow != null)
            {
                string id = dataGridView1.CurrentRow.Cells["colId"].Value?.ToString();
                using (var frm = new frmAddEditPartner(id))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        LoadData();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectPartnerToEdit, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectPartnerToDelete, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeletePartner, Messages.ConfirmDelete, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string partnerId = dataGridView1.CurrentRow.Cells["colId"].Value?.ToString();

            try
            {
                await partnersBusiness.DeletePartnerAsync(partnerId);
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PartnerDeletedSuccessfully, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorDuringDeleting, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            if (dataGridView1.CurrentRow != null)
            {
                string partnerId = dataGridView1.CurrentRow.Cells["colId"].Value?.ToString();
                string partnerName = dataGridView1.CurrentRow.Cells["colName"].Value?.ToString();

                using (var frm = new frmPartnerTransactions(partnerId, partnerName))
                {
                    frm.ShowDialog();
                    LoadData();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectPartnerToViewTransactions, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadData();
        private void txtSearch_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) LoadData(); }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch?.Text?.Trim() ?? "";
                SortingDto sortingDto = null;
                bool isArabic = true;

                var data = await partnersBusiness.GetPartnersReportAsync(search, sortingDto, isArabic);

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