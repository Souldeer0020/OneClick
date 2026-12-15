using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickData.Models;
using OneClickPOS.Data;
using System;
using System.Linq;
using System.Windows.Forms;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class FrmComponentManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public FrmComponentManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            
            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;
            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            cmbCategories.DisplayMember = "Name";
            cmbCategories.ValueMember = "Id";
            cmbCategories.DataSource = dropDownBusiness.LoadComponentCategories();

            #endregion
            
            ShowData();
        }

        private void FrmComponentManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_component", " سجل الخامات", "عرض", "عرض سجل الخامات", null, null, null);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmComponentAddEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                frmComponentAddEdit f = new frmComponentAddEdit((s));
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

            if (dgvDetails.CurrentRow != null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteRow, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                    tbl_component cl = uow.db.tbl_component.Single(p => p.Id == s && p.IsDeleted != true);
                    try
                    {
                        var ComponentBusiness = CreateComponentBusiness();
                        await ComponentBusiness.DeleteAsync(s);
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmComponentReport f = new FrmReports.frmComponentReport();
            f.ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        #endregion

        #region TextBoxes

        private void textSearch_KeyDown(object sender, KeyEventArgs e)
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
                    Search = textSearch.Text,
                    PageSize = 10000
                };
                ComponentSM sm = new ComponentSM();

                if (cmbCategories.SelectedValue != null && CBCategory.Checked)
                {
                    sm.CategoryId = cmbCategories.SelectedValue.ToString();
                }
                if (!string.IsNullOrWhiteSpace(numPriceFrom.Text) && CBPriceFrom.Checked)
                {
                    sm.PriceFrom = decimal.Parse(numPriceFrom.Text.Trim());
                }
                if (!string.IsNullOrWhiteSpace(numPriceTo.Text) && CBPriceTo.Checked)
                {
                    sm.PriceTo = decimal.Parse(numPriceTo.Text.Trim());
                }

                try
                {
                    var ComponentBusiness = CreateComponentBusiness();
                    var lst = await ComponentBusiness.GetAllAsync(dto, sm);
                    dgvDetails.AutoGenerateColumns = false;
                    dgvDetails.DataSource = null;
                    dgvDetails.DataSource = lst.Data;

                    lblRowCount.Text = lst.Data.Count.ToString();
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.Handle(ex);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private ComponentBusiness CreateComponentBusiness()
        {
            return new ComponentBusiness(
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
