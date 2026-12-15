using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class FrmCategoryMenuManager : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;

        public FrmCategoryMenuManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);

            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;

            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Serial,
                Width = 60,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "Id",
                DataPropertyName = "Id",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.MenuName,
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "category_name",
                DataPropertyName = "Name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowData();
        }

        private void FrmCategoryMenuManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("ItemsMenus", " سجل المنيوهات", "عرض", "عرض سجل المنيوهات", null, null, null);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmCategoryMenuAddEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;
            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

                frmCategoryMenuAddEdit f = new frmCategoryMenuAddEdit((s));
                f.ShowDialog();
                ShowData();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            try
            {
                if (dgvDetails.CurrentRow != null)
                {
                    if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteRow, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        int s = (int)dgvDetails.CurrentRow.Cells["Id"].Value;
                        try
                        {
                            var menuBusiness = CreateMenuBusiness();
                            var result = await menuBusiness.DeleteAsync(s);

                            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.Deleted, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ShowData();
                        }
                        catch (Exception ex)
                        {
                            GlobalExceptionHandler.Handle(ex);
                        }
                    }
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectMenuToDelete, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        #endregion

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        #endregion

        #region Methods

        private async void ShowData()
        {
            string filter = txtSearch.Text?.Trim();

            PaginationDTO dto = new PaginationDTO()
            {
                PageSize = 1000,
                Search = filter
            };
            try
            {
                var menuBusiness = CreateMenuBusiness();
                var result = await menuBusiness.GetAllAsync(dto);

                dgvDetails.AutoGenerateColumns = false;
                dgvDetails.DataSource = null;
                dgvDetails.DataSource = result.Data;
                lblRowCount.Text = result.Data.Count.ToString();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private MenuBusiness CreateMenuBusiness()
        {
            return new MenuBusiness(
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

    }
}
