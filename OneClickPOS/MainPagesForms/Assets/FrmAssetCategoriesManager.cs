using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;

namespace OneClickPOS.Assets
{
    public partial class FrmAssetCategoriesManager : Form
    {
        private UnitOfWork uow;
        private AssetsBusiness assetsBusiness;
        private ImportantFunctions d;

        public FrmAssetCategoriesManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            assetsBusiness = new AssetsBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            LoadData();
        }

        private void FrmAssetCategoriesManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("AssetCategories", "تصنيفات الأصول", "عرض", "عرض شاشة تصنيفات الأصول", null, null, null);
        }

        private async void LoadData()
        {
            try
            {
                var dto = new PaginationDTO { Page = 1, PageSize = 1000, Search = txtSearch.Text };
                var result = await assetsBusiness.GetAllCategoriesAsync(dto);

                // استرجاع التفاصيل الكاملة للعرض في الجريد
                var list = uow.db.AssetCategories
                    .Where(x => x.SysK == Program.SysK && x.IsDeleted != true)
                    .OrderBy(x => x.CreatedDate)
                    .ToList();

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = list;
                lblRowCount.Text = list.Count.ToString();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.errorOccuredRetrievingData + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadData();
        private void txtSearch_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) LoadData(); }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            using (var frm = new frmAddEditCategory())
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
                using (var frm = new frmAddEditCategory(id))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        LoadData();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.selectRecordToEdit, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender)) return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.selectRowToDelete, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.sureDeletingThisClassification, Messages.ConfirmDelete   , MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string id = dataGridView1.CurrentRow.Cells["colId"].Value?.ToString();

            try
            {
                await assetsBusiness.DeleteCategoryAsync(id);
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}