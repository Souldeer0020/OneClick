using OneClickPOS.Data.EMenuData.Models;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using OneClickBusiness.Exceptions;
using OneClickPOS.Data.EMenuData;
using OneClickBusiness.Business;
using System.Runtime.Remoting;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickBusiness.VM;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class frmCategoryAddEdit : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;

        public frmCategoryAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);

            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;

            txtDiscountPer.KeyPress += Data.ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            cmbMenu.DisplayMember = "Name";
            cmbMenu.ValueMember = "Id";
            cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();

            #endregion

            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                cmbKitchenPrinter.Items.Add(printer);
            }

            if (id != null)
            {
                lblId.Text = id.ToString();
            }
            if (lblId.Text != "")
            {
                lblState.Text = Messages.EditCategoryData;
                GetData();
            }
            else
            {
                lblState.Text = Messages.AddCategoryData;
                if (uow.db.tbl_categories.Where(p => p.IsDeleted != true).Count() > 0)
                {
                    var categoryBusiness = CreateCategoryBusiness();
                    numNo.Value = categoryBusiness.GetNextNo();
                    cbUseMainPrinter.Checked = true;
                }
            }
        }

        #region Buttons

        private void btnAddPicture_Click(object sender, EventArgs e)
        {
            ImportantFunctions.UploadImage(pictureBox3);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            Data.ImportantFunctions.ValidateTexts(this, errorProvider1);

            // تجهيز DTO
            CategoryDTO dto = new CategoryDTO
            {
                CategoryName = txtName?.Text?.Trim() ?? string.Empty,
                CategoryDescription = txtDiscription?.Text?.Trim(),
                IsVisable = rbVisable?.Checked ?? false,
                MenuId = int.TryParse(cmbMenu?.SelectedValue?.ToString(), out var menuId) ? menuId : 0,
                DiscountPer = decimal.TryParse(txtDiscountPer?.Text, out var discount) ? discount : 0m,

                KitchenPrinterName = cmbKitchenPrinter?.Text,
                UseMainPrinter = cbUseMainPrinter.Checked
            };

            // حفظ الصورة إذا موجودة
            if (pictureBox3.Image != null && !string.IsNullOrEmpty(pictureBox3.ImageLocation))
            {
                dto.ImagePath = ImportantFunctions.SaveImage(pictureBox3.Image, pictureBox3.ImageLocation);
            }

            // تحديد id: موجود = تعديل، null = إضافة
            string id = lblState.Text.Contains(Messages.EditKeyword) ? lblId.Text : null;

            CategoryVM result = null;

            try
            {
                // استدعاء AddEditCategoryAsync
                var categoryBusiness = CreateCategoryBusiness();
                result = await categoryBusiness.AddEditAsync(dto, id);

                if (result != null)
                {
                    if (id == null)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.AddedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        reset(); // إعادة تهيئة الحقول بعد إضافة
                    }
                    else
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DataUpdatedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }
            }
            catch (DbEntityValidationException ex)
            {
                var errors = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => $"{x.PropertyName} : {x.ErrorMessage}");

                string errorMessage = string.Join(Environment.NewLine, errors);
                throw new BadRequestException(errorMessage);
            }
            catch (DbUpdateException ex)
            {
                string message = ex.InnerException?.InnerException?.Message ?? ex.Message;
                throw new ServerException(message);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }

            // معالجة المنيو الإلكتروني كما في كودك
            try
            {
                if (Data.EMenuData.Business.MainBusiness.checkEmenuExistingData())
                {
                    SubCategoryServices catSer = new SubCategoryServices();
                    int mainCatId = uow.db.ItemsMenus.Find(result.MenuId).EMenuMainCategoryId ?? 0;

                    if (result.EMenuSubCategoryId == null)
                    {
                        MenuSubCategory temp = await catSer.AddSubCategory(null, result.CategoryName, result.CategoryDescription, mainCatId, Program.EMenuSerial);
                        result.EMenuSubCategoryId = temp.id;
                        uow.db.SaveChanges();
                    }
                    else
                    {
                        await catSer.EditSubCategory(result.EMenuSubCategoryId ?? 0, result.CategoryName, result.CategoryDescription, mainCatId, Program.EMenuSerial);
                    }
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorEditingElectronicMenu, Environment.NewLine), Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            var categoryBusiness = CreateCategoryBusiness();

            numNo.Value = categoryBusiness.GetNextNo();

            ImportantFunctions.emptyTextBoxes(panel2);
            pictureBox3.Image = null;
            txtName.Text = "";
            txtName.Focus();
            txtDiscription.Text = "";
            cbUseMainPrinter.Checked = true;
            txtDiscountPer.Text = "0";
        }

        private async void GetData()
        {
            try
            {
                string id = lblId.Text;

                var categoryBusiness = CreateCategoryBusiness();

                var cl = await categoryBusiness.GetById(id);

                if (cl == null)
                    return;

                var itemImagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";

                numNo.Value = cl.No ?? 0;
                txtName.Text = cl.CategoryName;
                txtDiscription.Text = cl.CategoryDescription;
                pictureBox3.ImageLocation = itemImagePath + cl.ImagePath;
                rbVisable.Checked = cl.IsVisable ?? false;
                rbNotVisable.Checked = !(cl.IsVisable ?? false);
                cmbMenu.SelectedValue = cl.MenuId;
                txtDiscountPer.Text = cl.DiscountPercent.ToString();

                if (cl.IsVisable == null)
                    rbVisable.Checked = true;

                var printer = uow.db.tbl_CategoryPrinter.FirstOrDefault(p => p.CategoryId == id);
                if (printer != null && printer.KitchenPrinterName != null)
                {
                    cmbKitchenPrinter.Text = printer.KitchenPrinterName;
                    cbUseMainPrinter.Checked = false;
                }
                else
                {
                    cmbKitchenPrinter.SelectedIndex = -1;
                    cmbKitchenPrinter.Enabled = false;
                    cbUseMainPrinter.Checked = true;
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private CategoryBusiness CreateCategoryBusiness()
        {
            return new CategoryBusiness(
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

        #region CheckBoxes

        private void cbUseMainPrinter_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseMainPrinter.Checked)
            {
                cmbKitchenPrinter.SelectedIndex = -1;
                cmbKitchenPrinter.Enabled = false;
            }
            else
            {
                cmbKitchenPrinter.Enabled = true;
            }
        }

        #endregion

    }
}
