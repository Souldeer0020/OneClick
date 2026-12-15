using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmAddExpanceSide : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        string id = null;

        public frmAddExpanceSide(string id = null)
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

            this.ActiveControl = txtName;

            this.id = id;
            bool isEdit = !string.IsNullOrEmpty(id);

            if (isEdit)
            {
                lblId.Text = id;
                lblState.Text = Messages.EditExpenseCategoryData;
                GetData();
            }
            else
            {
                lblState.Text = Messages.AddExpenseCategoryData;
            }
        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckValid(panel2))
                return;

            try
            {
                bool isEdit = !string.IsNullOrEmpty(id);

                var dto = new ExpenceSideDTO
                {
                    Id = id,
                    SideName = txtName.Text,
                    UserId = Program.Casher_Id,
                    Date = DateTime.Now
                };

                var expensesBusiness = CreateExpensesBusiness();

                try
                {
                    await expensesBusiness.AddEditExpenceSideAsync(dto);

                    if (isEdit)
                        d.InsertIntoLog("tbl_expences_sides", "تعديل جهة ", "تعديل", "تعديل جهة بإسم " + dto.SideName, null, null, dto.Id);
                    else
                        d.InsertIntoLog("tbl_expences_sides", "اضافة جهة ", "اضافة", "اضافة جهة جديدة بإسم " + dto.SideName, null, null, dto.Id);

                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        isEdit ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                        Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information
                    );

                    if (isEdit)
                        this.Close();
                    else
                        ImportantFunctions.emptyTextBoxes(panel2);
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.Handle(ex);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Methods

        private void GetData()
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    return;

                var expensesBusiness = CreateExpensesBusiness();

                var side = expensesBusiness.GetExpensesSideById(id);

                if (side != null)
                    txtName.Text = side.Name;
                else
                    txtName.Text = string.Empty;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingData, ex.Message));
            }
        }

        private ExpensesBusiness CreateExpensesBusiness()
        {
            return new ExpensesBusiness(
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
