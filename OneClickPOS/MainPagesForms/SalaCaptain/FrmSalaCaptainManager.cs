using OneClickPOS.MainPagesForms.SalaCaptain;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using System.Linq;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class FrmSalaCaptainManager : Form
    {
        private UnitOfWork uow;
        UserBusiness userBusiness;
        ImportantFunctions d;

        public FrmSalaCaptainManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;
            txtPhone.KeyPress += Data.ImportantFunctions.textBox1_KeyPress;

            #region LoadDropdowns

            LoadBranches();

            #endregion
            
            ShowData();
        }

        private void FrmSalaCaptainManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SalaCaptain", " سجل كابتن الصالة", "عرض", "عرض سجل كابتن الصالة", null, null, null);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmSalaCaptainAddEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                frmSalaCaptainAddEdit f = new frmSalaCaptainAddEdit((s));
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

            if (dataGridView1.CurrentRow != null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteCaptain, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                    try
                    {
                        var bus = CreateSalaCaptainBusiness();

                        await bus.DeleteAsync(s);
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            try
            {
                var bus = CreateSalaCaptainBusiness();

                for (int i = 0; i < dataGridView1.RowCount; i++)
                {
                    string id = dataGridView1.Rows[i].Cells["Id"].Value?.ToString();
                    var available = dataGridView1.Rows[i].Cells["colAvailable"].Value ?? false;
                    bus.SetAvailable(id, Convert.ToBoolean(available));
                }

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SavedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);


                ShowData();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private async void btnShowAll_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            try
            {
                var bus = CreateSalaCaptainBusiness();

                await bus.SetAllAvailable();

                ShowData();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private async void btnHideAll_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            try
            {
                var bus = CreateSalaCaptainBusiness();

                await bus.SetAllNonAvailable();

                ShowData();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        #endregion

        #region Methods

        private async void ShowData()
        {
            try
            {
                PaginationDTO dto = new PaginationDTO()
                {
                    Search = txtSearch.Text,
                    PageSize = 10000
                };

                SalaCaptainSM sm = new SalaCaptainSM();

                if (numNoFrom.Text.Trim() != "" && CBNoFrom.Checked)
                {
                    sm.NoFrom = int.Parse(numNoFrom.Text.Trim());
                }
                if (numNoTo.Text.Trim() != "" && CBNoTo.Checked)
                {
                    sm.NoTo = int.Parse(numNoTo.Text.Trim());
                }
                if (txtPhone.Text.Trim() != "" && CBPhone.Checked)
                {
                    sm.Phone = txtPhone.Text.Trim();
                }

                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    if (int.TryParse(cmbBranches.SelectedValue.ToString(), out int bId))
                    {
                        sm.BranchId = bId;
                    }
                }
                else
                {
                    sm.BranchId = null;
                }

                SalaCaptainBusiness bus = new SalaCaptainBusiness(uow);

                var lst = await bus.GetAllAsync(dto, sm);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = lst.Data;

                lblRowCount.Text = lst.Data.Count.ToString();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranches.Enabled = hasAccess;
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private SalaCaptainBusiness CreateSalaCaptainBusiness()
        {
            return new SalaCaptainBusiness(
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

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        #endregion
    }
}
