using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class frmCategoryMenuAddEdit : Form
    {
        private UnitOfWork uow;
        MenuBusiness menuBusiness;
        public frmCategoryMenuAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            menuBusiness = new MenuBusiness(uow);

            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;

            if (id != null)
            {
                lblId.Text = id.ToString();
            }
            if (lblId.Text != "")
            {
                lblState.Text = Messages.EditMenuData;
                GetData();
            }
            else 
            {
                lblState.Text = Messages.AddMenuData;
            }
        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // تحقق من صحة البيانات في الـ panel
            if (!Data.ImportantFunctions.CheckValid(panel2))
                return;

            // تحقق إضافي للحقول
            Data.ImportantFunctions.ValidateTexts(panel2);

            // تجهيز DTO
            var dto = new MenuDTO
            {
                Id = lblState.Text.Contains(Messages.EditKeyword) ? int.Parse(lblId.Text) : 0,
                Name = txtName.Text
            };

            bool isEdit = dto.Id > 0; // إذا كان Id > 0 → تعديل، وإلا إضافة

            try
            {
                // استدعاء الدالة الموحدة للإضافة والتعديل
                var menuBusiness = CreateMenuBusiness();
                await menuBusiness.AddEditMenuAsync(dto);

                // رسالة نجاح
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    isEdit ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // إعادة ضبط الحقول أو إغلاق الفورم
                if (isEdit)
                    this.Close();
                else
                    reset();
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

        #region Methods

        public void reset()
        {
            txtName.Text = "";
            txtName.Focus();
        }

        private async void GetData()
        {
            try
            {
                int id = int.Parse(lblId.Text);

                var menuBusiness = CreateMenuBusiness();
                var menu = await menuBusiness.GetByIdAsync(id);

                txtName.Text = menu.Name;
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
