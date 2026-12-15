using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickPOS.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.MainCodes
{
    public partial class FrmDeliveryManager : Form
    {
        private UnitOfWork uow;
        UserBusiness userBusiness;
        ImportantFunctions d;

        public FrmDeliveryManager()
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
        }

        private void FrmDeliveryManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_deliverymen", " سجل الطيارين", "عرض", "عرض سجل الطيارين", null, null, null);
            ShowData();
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmDeliverAddEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
            if (dataGridView1.CurrentRow != null)
            {
                frmDeliverAddEdit f = new frmDeliverAddEdit((s));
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
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeleteDeliveryDriverConfirmation, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                    try
                    {
                        var deliveryBusiness = CreateDeliveryBusiness();
                        await deliveryBusiness.DeleteAsync(s);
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
        
        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var deliveryBusiness = CreateDeliveryBusiness();

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                string ID = dataGridView1.Rows[i].Cells["Id"].Value.ToString();
                var available = dataGridView1.Rows[i].Cells["colAvailable"].Value ?? false;
                await deliveryBusiness.SetAvailable(ID, Convert.ToBoolean(available));
            }

            DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.SavedSuccessfully,
                Messages.Save,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ShowData();
        }

        private async void btnShowAll_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var deliveryBusiness = CreateDeliveryBusiness();
            await deliveryBusiness.SetAllAvailable();

            ShowData();
        }

        private async void btnHideAll_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var deliveryBusiness = CreateDeliveryBusiness();
            await deliveryBusiness.SetAllNonAvailable();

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
            try
            {
                PaginationDTO dto = new PaginationDTO()
                {
                    Search = txtSearch.Text,
                    PageSize = 10000
                };

                DeliverSM sm = new DeliverSM();

                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text))
                {
                    int noFrom = int.Parse(numNoFrom.Text.Trim());
                    sm.NoFrom = noFrom;
                }

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text))
                {
                    int noTo = int.Parse(numNoTo.Text.Trim());
                    sm.NoTo = noTo;
                }

                if (CBPhone.Checked && !string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    string phone = txtPhone.Text.Trim();
                    sm.Phone = phone;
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

                var deliveryBusiness = CreateDeliveryBusiness();
                var lst = await deliveryBusiness.GetAllAsync(dto, sm);
                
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

        private DeliveryBusiness CreateDeliveryBusiness()
        {
            return new DeliveryBusiness(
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
