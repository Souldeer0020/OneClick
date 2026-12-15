using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class FrmUnitManager : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;

        public FrmUnitManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            
            ShowData();
        }

        private void FrmUnitManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_units", " سجل الوحدات", "عرض", "عرض سجل الوحدات", null, null, null);
        }
        
        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmUnitAddEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

                frmUnitAddEdit f = new frmUnitAddEdit((s));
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
            if ((ImportantFunctions.CheckPermission(sender) == false))
                return;

            if (dataGridView1.CurrentRow != null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteUnit, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string id = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                    try
                    {
                        var unitBusiness = CreateUnitBusiness();

                        await unitBusiness.DeleteUnitAsync(id);
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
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
            string filter = txtSearch.Text?.Trim() ?? "";

            PaginationDTO dto = new PaginationDTO()
            {
                Search = filter,
                PageSize = 1000
            };
            try
            {
                var unitBusiness = CreateUnitBusiness();

                var result = await unitBusiness.GetAllAsync(dto); 

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                lblRowCount.Text = result.Data.Count.ToString();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private UnitBusiness CreateUnitBusiness()
        {
            return new UnitBusiness(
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
