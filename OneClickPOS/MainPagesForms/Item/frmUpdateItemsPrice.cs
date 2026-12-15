using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmUpdateItemsPrice : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness; 

        public frmUpdateItemsPrice()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            
            txtbillNo.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtGainPercent.KeyPress += ImportantFunctions.textBox1_KeyPress;

            rbBill.Checked = true;

            #region Load DropDowns

            cmbCategories.DisplayMember = "Name";
            cmbCategories.ValueMember = "Id";
            cmbCategories.DataSource = dropDownBusiness.LoadCategories();

            #endregion

        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var bus = new ProductBusiness(uow);

                decimal? percent = null;
                decimal? value = null;

                if (rdbAddPercentToPrice.Checked)
                    percent = decimal.Parse(txtGainPercent.Text);
                else
                    value = decimal.Parse(txtSalePrice.Text);

                if (rbCategory.Checked)
                {
                    await bus.UpdatePricesByCategoryAsync(
                        cmbCategories.SelectedValue.ToString(),
                        percent,
                        value
                    );
                }
                else
                {
                    await bus.UpdatePricesByBillAsync(
                        int.Parse(txtbillNo.Text),
                        percent,
                        value
                    );
                }

                XtraMessageBox.Show(Messages.PricesUpdatedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Events

        private void rbCategory_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCategory.Checked)
            {
                gbBill.Enabled = false;
                gbCategory.Enabled = true;

                txtbillNo.Text = "0";
            }

            if (rbBill.Checked)
            {
                gbBill.Enabled = true;
                gbCategory.Enabled = false;

                cmbCategories.SelectedIndex = -1;
                txtCategoryItemsCount.Text = "0";
            }
        }

        private void cmbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            string categoryId = (string)cmbCategories.SelectedValue;
            txtCategoryItemsCount.Text = uow.db.tbl_product.Where(p => p.Category_Id == categoryId && p.IsDeleted != true && p.SysK == uow.SysK).Count().ToString();
        }

        #endregion
        
    }
}

