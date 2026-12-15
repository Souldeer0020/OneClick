using OneClickBusiness.Business;
using OneClickData.Extentions;
using System.Threading.Tasks;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class frmComponentAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        private static Random random = new Random();

        public frmComponentAddEdit(string id = null)
        {
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);

            InitializeComponent();

            panel1.BackColor = Data.ImportantFunctions.color;
            panel6.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;
            label15.ForeColor = Data.ImportantFunctions.foreColor;
            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;
            txtPrice.KeyPress += Data.ImportantFunctions.textBox1_KeyPress;
            txtBarcode.KeyPress += Data.ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            cmbUnit.DisplayMember = "Name";
            cmbUnit.ValueMember = "Id";
            cmbUnit.DataSource = dropDownBusiness.LoadAllUnitsAsync();

            cmbStores.DisplayMember = "Name";
            cmbStores.ValueMember = "Id";
            cmbStores.DataSource = dropDownBusiness.LoadStores();

            cmbCategories.DisplayMember = "Name";
            cmbCategories.ValueMember = "Id";
            cmbCategories.DataSource = dropDownBusiness.LoadComponentCategories();

            #endregion

            GetMaxBarcode();

            if (id != null)
            {
                lblId.Text = id.ToString();
            }
            if (lblId.Text != "")
            {
                lblState.Text = Messages.EditComponentData;
            }
            else
            {
                lblState.Text = Messages.AddComponentData;

                GetMaxNo();
            }
            if (lblState.Text.Contains(Messages.EditKeyword))
            {
                LoadFormData();
            }
        }

        #region Buttons

        private void btnNewBarcode_Click(object sender, EventArgs e)
        {
            txtBarcode.Text = RandomString(10);
        }

        private void btnAddPicture_Click(object sender, EventArgs e)
        {
            ImportantFunctions.UploadImage(pictureBox3);
        }

        private void btnAddPreBalance_Click(object sender, EventArgs e)
        {
            if (numOpenBalance.Value <= 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.CheckEnteredQuantity,
                    Messages.Warning,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                numOpenBalance.Focus();
                return;
            }

            if (cmbStores.SelectedValue != null)
            {
                bool exist = false;
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (cmbStores.SelectedValue.ToString() == row.Cells[0].Value.ToString())
                    {
                        row.Cells[2].Value = numOpenBalance.Value;
                        exist = true;
                        break;
                    }
                }

                if (!exist)
                {
                    string StoreName = cmbStores.Text;
                    decimal Qu = numOpenBalance.Value;

                    dataGridView2.Rows.Add(cmbStores.SelectedValue.ToString(), StoreName, Qu);
                    dataGridView2.Refresh();
                    numOpenBalance.Value = 0;
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.PleaseSelectBranch,
                    Messages.Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnDeletePreBalance_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                dataGridView2.Rows.Remove(dataGridView2.CurrentRow);
                dataGridView2.Refresh();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!Data.ImportantFunctions.CheckValid(panel2))
                return;

            // تجهيز DTO مرة واحدة
            ComponentDTO dto = new ComponentDTO()
            {
                Name = txtName.Text,
                Price = decimal.Parse(txtPrice.Text).removeZeros(),
                PurchasePrice = decimal.Parse(txtPurchasePrice.Text).removeZeros(),
                UnitId = cmbUnit.SelectedValue?.ToString(),
                CategoryId = cmbCategories.SelectedValue?.ToString(),
                Barcode = txtBarcode.Text,
                MinQuantity = decimal.Parse(txtMinQ.Text)
            };

            if (pictureBox3.Image != null && !string.IsNullOrEmpty(pictureBox3.ImageLocation))
                dto.ImagePath = Data.ImportantFunctions.SaveImage(pictureBox3.Image, pictureBox3.ImageLocation);

            // تجهيز OpenBalances
            if (dataGridView2.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[2].Value != null)
                    {
                        dto.OpenBalances.Add(new OpenBalances()
                        {
                            StoreId = row.Cells[0].Value.ToString(),
                            OpenBalance = decimal.Parse(row.Cells[2].Value.ToString())
                        });
                    }
                }
            }

            try
            {
                string id = lblId.Text;
                bool isEdit = lblState.Text.Contains(Messages.EditKeyword);

                var ComponentBusiness = CreateComponentBusiness();
                await ComponentBusiness.AddEditComponentAsync(dto, id);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    isEdit ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ImportantFunctions.emptyTextBoxes(panel2);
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

        private void reset()
        {
            var ComponentBusiness = CreateComponentBusiness();
            numNo.Value = ComponentBusiness.GetNextNo();

            dataGridView2.Rows.Clear();
            pictureBox3.Image = null;
            pictureBox3.ImageLocation = null;

            ImportantFunctions.emptyTextBoxes(panel2);

            txtName.Focus();

            txtMinQ.Text = "0";
            txtPurchasePrice.Text = "0";
            txtPrice.Text = "0";

            txtBarcode.Text = numNo.Value.ToString();
        }

        private async Task GetData()
        {
            try
            {
                var itemImagePath = System.IO.Path.Combine(
                    System.IO.Directory.GetCurrentDirectory(),
                    "Images");

                var ComponentBusiness = CreateComponentBusiness();
                var item = await ComponentBusiness.GetByIdAsync(lblId.Text);

                numNo.Value = item.No ?? 1;

                txtName.Text = item.ComponentName;
                txtBarcode.Text = item.Barcode;
                txtPrice.Text = (item.Price ?? 0).removeZeros().ToString();
                txtPurchasePrice.Text = (item.PurchasePrice ?? 0).removeZeros().ToString();
                txtMinQ.Text = (item.MinQuantity ?? 0).removeZeros().ToString();

                cmbUnit.SelectedValue = item.UnitId;

                if (!string.IsNullOrEmpty(item.CategoryId))
                    cmbCategories.SelectedValue = item.CategoryId;

                if (!string.IsNullOrEmpty(item.ImagePath))
                {
                    pictureBox3.ImageLocation = System.IO.Path.Combine(
                        itemImagePath,
                        item.ImagePath);
                }

                dataGridView2.Rows.Clear();

                foreach (var bal in item.addOpenBalances)
                {
                    dataGridView2.Rows.Add(
                        bal.StoreId,
                        bal.StoreName,
                        bal.OpenBalance ?? 0);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        public static string RandomString(int length)
        {
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private async void LoadFormData()
        {
            await GetData();
        }

        private void GetMaxNo()
        {
            var ComponentBusiness = CreateComponentBusiness();
            numNo.Value = ComponentBusiness.GetNextNo();
        }

        private void GetMaxBarcode()
        {
            var ComponentBusiness = CreateComponentBusiness();
            txtBarcode.Text = ComponentBusiness.GetNextNo().ToString();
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

