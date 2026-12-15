using OneClickBusiness.Business;
using DevExpress.XtraEditors;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using System.Data.Entity;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmTablesAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmTablesAddEdit(string id = null)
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

            if (id != null)
            {
                lblId.Text = id.ToString();
            }

            if (lblId.Text != "")
            {
                lblState.Text = Messages.EditTableData;
            }
            else
            {
                lblState.Text = Messages.AddTableData;
                _ = GetNewTableNo();
            }

            if (lblState.Text.Contains(Messages.EditKeyword))
            {
                _ = GetData();
            }

            this.ActiveControl = txtName;
        }

        #region Methods

        private async Task GetData()
        {
            var bus = CreateTableBusiness();

            var table = await bus.GetByIdAsync(lblId.Text);

            numericUpDown1.Value = table.No ?? 1;
            numericUpDown2.Value = table.ChairsCount ?? 0;
            numericUpDown1.Enabled = false;

            txtName.Text = table.Name;
            cmbBranches.SelectedValue = table.BranchId;
            cmbCategories.SelectedValue = table.TableCategoryId;
        }

        private async Task GetNewTableNo()
        {
            if (cmbBranches.SelectedValue == null || cmbCategories.SelectedValue == null)
                return;

            int branchId = Convert.ToInt32(cmbBranches.SelectedValue);
            string hallId = cmbCategories.SelectedValue.ToString();

            var bus = CreateTableBusiness();

            numericUpDown1.Value = await bus.GetMaxNo(branchId, hallId);
        }

        private bool NoExist()
        {
            if (string.IsNullOrEmpty(lblId.Text))
            {
                int no = (int)numericUpDown1.Value;
                int branchId = Convert.ToInt32(cmbBranches.SelectedValue);
                string hallId = cmbCategories.SelectedValue?.ToString();

                return uow.db.tbl_Tables.Any(p =>
                    p.No == no &&
                    p.BranchId == branchId &&
                    p.TableCategoryId == hallId &&
                    p.IsDeleted != true &&
                    p.SysK == Program.SysK);
            }

            return false;
        }

        private TableBusiness CreateTableBusiness()
        {
            return new TableBusiness(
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
            if (!ImportantFunctions.CheckValid(panel2))
                return;

            if (NoExist())
            {
                XtraMessageBox.Show(Messages.NumberAlreadyExists);
                return;
            }

            ImportantFunctions.ValidateTexts(this, errorProvider1);

            var dto = new TableDTO
            {
                Id = lblId.Text,
                No = (int)numericUpDown1.Value,
                ChairsCount = (int)numericUpDown2.Value,
                Name = txtName.Text,
                BranchId = int.Parse(cmbBranches.SelectedValue.ToString()),
                TableCategoryId = cmbCategories.SelectedValue.ToString()
            };

            bool isEdit = lblState.Text.Contains(Messages.EditKeyword);

            try
            {
                var bus = CreateTableBusiness();
                bool result = await bus.AddEditTableAsync(dto, isEdit);

                if (result)
                {
                    d.InsertIntoLog(
                        "tbl_Tables",
                        isEdit ? "تعديل بيانات طاولة" : "اضافة بيانات طاولة",
                        isEdit ? "تعديل" : "اضافة",
                        isEdit
                            ? $"تعديل بيان الطاولة رقم {dto.No}"
                            : $"اضافة طاولة جديدة برقم {dto.No}",
                        null, null, dto.Id
                    );

                    XtraMessageBox.Show(Messages.DataSavedSuccessfully, Messages.Save,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    numericUpDown1.Value = 0;
                    numericUpDown2.Value = 0;
                    txtName.Text = "";

                    if (!isEdit)
                        await GetNewTableNo();
                    else
                        this.Close();
                }
                else
                {
                    XtraMessageBox.Show(Messages.UnexpectedErrorDuringSaving, Messages.Error,
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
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
            if (cmbBranches.SelectedValue == null)
            {
                cmbCategories.DataSource = null;
                cmbCategories.SelectedIndex = -1;
                return;
            }

            int branchId = Convert.ToInt32(cmbBranches.SelectedValue);

            var categories = uow.db.TablesCategories
                .Where(p => p.BranchId == branchId && p.IsDeleted != true)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .ToList();

            cmbCategories.DisplayMember = "Name";
            cmbCategories.ValueMember = "Id";
            cmbCategories.DataSource = categories;

            if (categories.Count == 0)
            {
                cmbCategories.DataSource = null;
                cmbCategories.Items.Clear();
                cmbCategories.Text = "";
                cmbCategories.SelectedItem = null;
                cmbCategories.SelectedIndex = -1;
                cmbCategories.SelectedValue = null;

                numericUpDown1.Value = 1;
                return;
            }

            if (string.IsNullOrEmpty(lblId.Text))
                await GetNewTableNo();
        }

        private async void cmbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lblId.Text))
                return;

            if (cmbBranches.SelectedValue == null || cmbCategories.SelectedValue == null)
                return;

            await GetNewTableNo();
        }

        #endregion

    }
}
