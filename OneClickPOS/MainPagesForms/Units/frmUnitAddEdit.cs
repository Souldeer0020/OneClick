using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class frmUnitAddEdit : Form
    {
        private UnitOfWork uow;
        Data.ImportantFunctions d;
        DropDownBusiness dropDownBusiness;

        public frmUnitAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new Data.ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            txtQui.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            cmbUnit.DisplayMember = "Name";
            cmbUnit.ValueMember = "Id";
            cmbUnit.DataSource = dropDownBusiness.MainUnitsAsync();

            #endregion

            if (id != null)
            {
                lblId.Text = id.ToString();
            }
            if (lblId.Text != "")
            {
                lblState.Text = Messages.EditUnitData;
            }
            else
            {
                lblState.Text = Messages.AddUnitData;
                if (uow.db.tbl_units.Count() > 0)
                {
                   
                }
            }
            if (lblState.Text.Contains(Messages.EditKeyword))
            {
                GetData();
            }    
        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!Data.ImportantFunctions.CheckValid(panel2))
                return;

            // تجهيز DTO
            UnitDTO dto = new UnitDTO
            {
                Name = txtName.Text,
                ParentUnitId = rdbMain.Checked ? null : cmbUnit.SelectedValue.ToString(),
                QuantityFromParent = rdbMain.Checked ? 1 : decimal.Parse(txtQui.Text).removeZeros()
            };

            string id = lblState.Text.Contains(Messages.EditKeyword) ? lblId.Text : null;

            try
            {
                var unitBusiness = CreateUnitBusiness();
                var result = await unitBusiness.AddEditUnitAsync(dto, id);

                if (result != null)
                {
                    if (id == null)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.AddedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Reset();
                    }
                    else
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DataUpdatedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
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

        #region Methods

        private void Reset()
        {
            var unitBusiness = CreateUnitBusiness();
            cmbUnit.DataSource = dropDownBusiness.MainUnitsAsync();
            Data.ImportantFunctions.emptyTextBoxes(panel2);
            txtName.Focus();
        }

        private async void GetData()
        {
            try
            {
                string id = lblId.Text;

                var unitBusiness = CreateUnitBusiness();
                var unit = await unitBusiness.GetByIdAsync(id);

                if (unit == null)
                    return;

                cmbUnit.DataSource = dropDownBusiness.MainUnitsAsync()
                    .Where(x => x.Id != id)
                    .ToList();

                txtName.Text = unit.Name;

                if (unit.IsMainUnit == true)
                {
                    rdbMain.Checked = true;
                }
                else
                {
                    rdbSecondary.Checked = true;

                    txtQui.Text = unit.QuantityFromParent?
                        .removeZeros()
                        .ToString();

                    cmbUnit.SelectedValue = unit.ParentUnitId;
                }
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

        #region Events

        private void rdbSecondary_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMain.Checked)
            {
                lblParent.Visible = false;
                cmbUnit.Visible = false;
                label2.Visible = false;
                txtQui.Visible = false;
            }
            else
            {
                lblParent.Visible = true;
                cmbUnit.Visible = true;
                label2.Visible = true;
                txtQui.Visible = true;
            }
        }

        #endregion

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
