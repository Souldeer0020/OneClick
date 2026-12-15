using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class frmCategoryGroupItemAddEdit : Form
    {
        private UnitOfWork uow;
        Functions f = new Functions(Program.CS);
        DropDownBusiness dropDownBusiness;

        public frmCategoryGroupItemAddEdit(string id = null)
        {
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            
            InitializeComponent();

            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Number,
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "category_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CategoryName,
                Width = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "category_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            #region Load DropDowns

            cmbCategories.DisplayMember = "Name";
            cmbCategories.ValueMember = "Id";
            cmbCategories.DataSource = dropDownBusiness.LoadCategories();

            #endregion

            foreach (var printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                cmbPrinters.Items.Add(printer);
            }

            if (id != null)
            {
                lblId.Text = id.ToString();
            }
            if (lblId.Text != "")
            {
                lblState.Text = Messages.EditGroupData;
                GetData();
            }
            else 
            {
                lblState.Text = Messages.AddGroupData;
            }
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string catId = cmbCategories.SelectedValue.ToString();
            string catName = cmbCategories.Text.ToString();
            bool exist = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (catId == row.Cells[0].Value.ToString())
                {
                    exist = true;
                    break;
                }
            }
            if (exist == false)
                dataGridView1.Rows.Add(catId, dataGridView1.RowCount + 1, catName);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // تجهيز الـ DTO مرة واحدة
            CategoriesGroupDTO dto = new CategoriesGroupDTO()
            {
                Name = txtName.Text,
                PrinterName = cmbPrinters.Text,
                KitchenScreenIndex = Convert.ToInt32(numKitchenNo.Value),
            };

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null)
                    dto.CategoryIds.Add(row.Cells[0].Value.ToString());
            }

            try
            {
                string id = lblId.Text;
                bool isEdit = lblState.Text.Contains(Messages.EditKeyword);

                var categoryGroupBusiness = CreateCategoryGroupBusiness();
                var result = await categoryGroupBusiness.AddEditAsync(dto, id);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    isEdit ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                    Messages.Success,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                if (isEdit)
                    this.Close();
                else
                {
                    Reset();
                    Show();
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

        public void Reset()
        {
            txtName.Text = "";
            dataGridView1.Rows.Clear();
            txtName.Focus();
        }

        private async void GetData()
        {
            string id = lblId.Text;

            try
            {
                var categoryGroupBusiness = CreateCategoryGroupBusiness();
                var data = await categoryGroupBusiness.GetByIdAsync(id);

                txtName.Text = data.Name;
                cmbPrinters.Text = data.PrinterName ?? "";
                numKitchenNo.Value = data.KitchenScreenIndex ?? 0;

                dataGridView1.Rows.Clear();
                int index = 1;

                var categories = cmbCategories.DataSource as System.Collections.IEnumerable;

                foreach (var catId in data.CategoryIds)
                {
                    string catName = "";

                    foreach (var cat in categories)
                    {
                        var type = cat.GetType();

                        var idProp = type.GetProperty("Id");
                        var nameProp = type.GetProperty("Name");

                        if (idProp != null && nameProp != null)
                        {
                            var value = idProp.GetValue(cat)?.ToString();

                            if (value == catId)
                            {
                                catName = nameProp.GetValue(cat)?.ToString();
                                break;
                            }
                        }
                    }

                    dataGridView1.Rows.Add(catId, index++, catName);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private CategoryGroupBusiness CreateCategoryGroupBusiness()
        {
            return new CategoryGroupBusiness(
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