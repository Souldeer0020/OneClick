using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Drawing;
using OneClickData;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class FrmCategoryManager : Form
    {
        private UnitOfWork uow;
        Functions f;
        ImportantFunctions d;

        public FrmCategoryManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(
                          Program.CS,
                          Program.SysK,
                          Program.Machine.Id,
                          Program.sync,
                          Program.pos,
                          Program.CurrentUser.Id,
                          Program.currentBranch.Id);

            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            panel1.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Number,
                Width = 100,
                Name = "No",
                DataPropertyName = "No",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CategoryName,
                Width = 150,
                Name = "CategoryName",
                DataPropertyName = "CategoryName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Description,
                Width = 200,
                Name = "CategoryDescription",
                DataPropertyName = "CategoryDescription",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.AdditionCategory,
                Width = 200,
                Name = "IsAddition",
                DataPropertyName = "IsAddition",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { Style = new DataGridViewCellStyle() { BackColor = Color.Yellow } }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Menu,
                Width = 200,
                Name = "MenuName",
                DataPropertyName = "MenuName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowData();
        }

        private void FrmCategoryManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_categories", "سجل الأقسام", "عرض", "عرض سجل الأقسام", null, null, null);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmCategoryAddEdit().ShowDialog();
            ShowData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;
            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

                frmCategoryAddEdit f = new frmCategoryAddEdit((s));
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

            if (dataGridView1.CurrentRow != null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteRow, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                    {
                        string s = row.Cells["Id"].Value.ToString();
                        try
                        {
                            var categoryBusiness = CreateCategoryBusiness();
                            await categoryBusiness.DeleteAsync(s);
                            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ShowData();
                        }
                        catch (Exception ex)
                        {
                            GlobalExceptionHandler.Handle(ex);
                        }
                    }
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmCategoriesREPORT f = new FrmReports.frmCategoriesREPORT();
            f.ShowDialog();
        }

        private async void btnSet_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                try
                {
                    string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

                    var categoryBusiness = CreateCategoryBusiness();
                    await categoryBusiness.AssignAdditionCategory(s);

                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CategoryAssignedAsAddition);
                    ShowData();
                }
                catch (OneClickBusiness.Exceptions.BadRequestException ex)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.UnexpectedError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnUndo_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                var categoryBusiness = CreateCategoryBusiness();
                await categoryBusiness.UnassignAllAdditionCategories();
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CategoryUnassignedFromAdditions);
                ShowData();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        #endregion

        #region DataGridView

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].DataPropertyName == "IsAddition")
            {
                if (e.Value != null)
                {
                    bool value = (bool?)e.Value ?? false;

                    if (value)
                    {
                        e.Value = Messages.Yes;
                        e.CellStyle.BackColor = Color.Green;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                    else
                    {
                        e.Value = Messages.No;
                        e.CellStyle.BackColor = Color.Yellow;
                        e.CellStyle.ForeColor = Color.Black;
                    }

                    e.FormattingApplied = true;
                }
            }
        }

        #endregion

        #region Methods

        private async void ShowData()
        {
            string filter = txtSearch.Text?.Trim();

            PaginationDTO dto = new PaginationDTO()
            {
                Search = filter,
                PageSize = 10000
            };

            try
            {
                var categoryBusiness = CreateCategoryBusiness();
                var result = await categoryBusiness.GetAllAsync(dto);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                lblRowCount.Text = result.Data.Count.ToString();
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

    }
}
