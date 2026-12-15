using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmTableCatgoriesAddEdit : Form
    {
        UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string locale = Program.currentBranch.Locale;
        bool isEdit = false;

        public frmTableCatgoriesAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            
            #region Load DropDowns

            cmbBranches.DisplayMember = "Name";
            cmbBranches.ValueMember = "Id";
            cmbBranches.DataSource = dropDownBusiness.LoadBranches();

            #endregion

            this.Text = locale == "مصري" ? "الصالة" :Messages.HallStandard;

            if (!string.IsNullOrEmpty(id))
            {
                lblId.Text = id;
                isEdit = true;
            }

            lblState.Text = isEdit
                ? (locale == "مصري" ? "تعديل بيانات صالة" : Messages.EditHallStandard)
                : (locale == "مصري" ? "اضافة بيانات صالة" : Messages.AddHallStandard);

            this.Load += async (s, e) =>
            {
                if (isEdit)
                    await GetData();
                else
                    await GetNewTableNo();
            };
        }

        #region Methods

        private async Task GetNewTableNo()
        {
            if (cmbBranches.SelectedValue == null)
                return;

            if (!int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                return;

            var TableCategoriesBusiness = CreateTableCategoriesBusiness();

            numNo.Value = await TableCategoriesBusiness.GetNextNoAsync(branchId);
        }
        
        private async Task GetData()
        {
            if (string.IsNullOrWhiteSpace(lblId.Text))
                return;

            try
            {
                var TableCategoriesBusiness = CreateTableCategoriesBusiness();

                var data = await TableCategoriesBusiness.GetByIdAsync(lblId.Text);

                if (data != null)
                {
                    numNo.Value = Convert.ToDecimal(data.No);
                    numNo.Enabled = false;
                    txtNAme.Text = data.Name;
                    cmbBranches.SelectedValue = data.BranchId;
                }
            }
            catch (NotFoundException)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.HallDataNotFound,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private async void ResetForm()
        {
            txtNAme.Clear();
            txtNAme.Focus();
            await GetNewTableNo();
        }

        private TableCategoriesBusiness CreateTableCategoriesBusiness()
        {
            return new TableCategoriesBusiness(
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

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckValid(panel2)) return;
            
            ImportantFunctions.ValidateTexts(this, errorProvider1);

            if (cmbBranches.SelectedValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.MustSelectBranchFirst);
                return;
            }

            var dto = new TablesCategoryDTO
            {
                Id = isEdit ? lblId.Text : null,
                Name = txtNAme.Text,
                BranchId = Convert.ToInt32(cmbBranches.SelectedValue)
            };

            try
            {
                var TableCategoriesBusiness = CreateTableCategoriesBusiness();

                bool success = await TableCategoriesBusiness.AddEditTablesCategoryAsync(dto, isEdit);

                if (success)
                {
                    string action = isEdit ? "تعديل" : "اضافة";
                    string msg = isEdit ? Messages.DataUpdatedSuccessfully : Messages.DataAddedSuccessfully;

                    int lastNo = uow.db.TablesCategories
                        .Where(x => x.BranchId == dto.BranchId && x.IsDeleted != true && x.SysK == uow.SysK)
                        .OrderByDescending(x => x.No)
                        .Select(x => x.No)
                        .FirstOrDefault();

                    d.InsertIntoLog(
                        "TablesCategories",
                        "بيانات الصالات",
                        action,
                        $"{action} بيان الصالة رقم {lastNo}",
                        null,
                        null,
                        dto.Id
                    );

                    DevExpress.XtraEditors.XtraMessageBox.Show(msg, Messages.Save,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (isEdit)
                        this.Close();
                    else
                        ResetForm();
                }
            }
            catch (BadRequestException ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
            catch (Exception)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorDuringSaving);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region DropDowns

        private async void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isEdit)
                await GetNewTableNo();
        }

        #endregion
    }
}
