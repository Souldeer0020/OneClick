using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Safes
{
    public partial class frmSafesManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string currentId = null;
        private int hoveredRowIndex = -1;

        public frmSafesManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns
            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "Id";
            cmbBranch.DataSource = dropDownBusiness.LoadBranches();
            #endregion

            txtOpenBalance.KeyPress += ImportantFunctions.textBox1_KeyPress;

            // رسم بوردار للـ TextBoxes
            txtName.Paint += TextBox_Paint;
            txtOpenBalance.Paint += TextBox_Paint;
            txtName.Enter += (s, e) => ((TextBox)s).Invalidate();
            txtName.Leave += (s, e) => ((TextBox)s).Invalidate();
            txtOpenBalance.Enter += (s, e) => ((TextBox)s).Invalidate();
            txtOpenBalance.Leave += (s, e) => ((TextBox)s).Invalidate();

            // رسم بوردار للـ Panels
            pnlGridCard.Paint += Panel_Paint;
            pnlInputCard.Paint += Panel_Paint;
        }

        #region Paint Borders

        private void TextBox_Paint(object sender, PaintEventArgs e)
        {
            var txt = sender as TextBox;
            if (txt == null) return;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Color color = txt.Focused ? Color.FromArgb(59, 130, 246) : Color.FromArgb(209, 213, 219);
            using (Pen pen = new Pen(color, 1.5f))
            using (System.Drawing.Drawing2D.GraphicsPath path = GetRoundedRect(1, 1, txt.Width - 2, txt.Height - 2, 6))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            var pnl = sender as Panel;
            if (pnl == null) return;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(Color.FromArgb(229, 231, 235), 1f))
            using (System.Drawing.Drawing2D.GraphicsPath path = GetRoundedRect(0.5f, 0.5f, pnl.Width - 1.5f, pnl.Height - 1.5f, 12))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private System.Drawing.Drawing2D.GraphicsPath GetRoundedRect(float x, float y, float w, float h, float r)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            if (w <= 0 || h <= 0) return path;
            float d = Math.Min(r * 2, Math.Min(w, h));
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        #endregion

        private async void frmSafesManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_MoneySafes", "سجل الخزائن الرئيسية", "عرض", "عرض سجل الخزائن الرئيسية", null, null, null);
            await ShowDataAsync();
        }

        private void frmSafesManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        #region DGV Hover

        private void dataGridView1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex != hoveredRowIndex)
            {
                int prev = hoveredRowIndex;
                hoveredRowIndex = e.RowIndex;
                if (prev >= 0) dataGridView1.InvalidateRow(prev);
                dataGridView1.InvalidateRow(e.RowIndex);
            }
        }

        private void dataGridView1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && hoveredRowIndex == e.RowIndex)
            {
                hoveredRowIndex = -1;
                dataGridView1.InvalidateRow(e.RowIndex);
            }
        }

        #endregion

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            var id = dataGridView1.CurrentRow.Cells[dgvtId.Name].Value?.ToString();
            if (string.IsNullOrEmpty(id)) return;

            try
            {
                var moneySafeBusiness = CreateMoneySafesBusiness();
                var safe = await moneySafeBusiness.GetByIdAsync(id);

                txtName.Enabled = safe.Id != "11111111";

                currentId = safe.Id;
                txtName.Text = safe.Name;
                cmbBranch.SelectedValue = safe.BranchId;
                txtOpenBalance.Text = safe.OpenBalance?.ToString("G29");
                numericUpDown1.Value = safe.No ?? 0;
                checkBox1.Checked = safe.IsDefault;
                cbIsVisa.Checked = safe.IsVisa;
                cbVisible.Checked = safe.IsVisible;
            }
            catch (NotFoundException ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBranch.SelectedValue == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.MustSelectSafeBranch, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.MustSelectSafeName, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new MoneySafeDTO
                {
                    Id = currentId,
                    BranchId = Convert.ToInt32(cmbBranch.SelectedValue),
                    Name = txtName.Text.Trim(),
                    OpenBalance = decimal.TryParse(txtOpenBalance.Text, out decimal bal) ? bal : 0,
                    IsDefault = checkBox1.Checked,
                    IsVisa = cbIsVisa.Checked,
                    No = Convert.ToInt32(numericUpDown1.Value),
                    IsVisible = cbVisible.Checked
                };

                var moneySafeBusiness = CreateMoneySafesBusiness();
                bool result = await moneySafeBusiness.AddEditMoneySafeAsync(dto);

                if (result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        string.IsNullOrEmpty(currentId) ? Messages.AddedSuccessfully : Messages.UpdatedSuccessfully,
                        Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reset();
                    await ShowDataAsync();
                }
            }
            catch (BadRequestException ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ConflictException ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(this)) return;

            try
            {
                if (dataGridView1.CurrentRow == null) return;

                string id = dataGridView1.CurrentRow.Cells[dgvtId.Name].Value?.ToString();
                if (string.IsNullOrEmpty(id)) return;

                if (id == "11111111" || id == "22222222")
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CannotDeleteSafe, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteSafe, Messages.ConfirmDelete, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                var moneySafeBusiness = CreateMoneySafesBusiness();
                bool result = await moneySafeBusiness.DeleteMoneySafeAsync(id);

                if (result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reset();
                    await ShowDataAsync();
                }
            }
            catch (ConflictException ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.CannotDeleteTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (BadRequestException ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ServerException ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.ServerErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.UnexpectedErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Methods

        private async Task ShowDataAsync()
        {
            var moneySafeBusiness = CreateMoneySafesBusiness();

            var result = await moneySafeBusiness.GetAllAsync(
                new PaginationDTO { Page = 1, PageSize = 1000 }, null);

            dataGridView1.DataSource = result.Data.Select(x => new
            {
                x.Id,
                x.No,
                x.BranchName,
                x.Name,
                x.OpenBalance,
                x.IsDefault
            }).ToList();
        }

        private void Reset()
        {
            currentId = null;
            txtName.Text = "";
            txtOpenBalance.Text = "0";
            cmbBranch.SelectedIndex = -1;
            numericUpDown1.Value = 0;
            checkBox1.Checked = false;
            cbIsVisa.Checked = false;
            txtName.Enabled = true;
            cbVisible.Checked = false;
        }

        private MoneySafesBusiness CreateMoneySafesBusiness()
        {
            return new MoneySafesBusiness(
                new UnitOfWork(
                    Program.CS, Program.SysK, Program.Machine.Id,
                    Program.sync, Program.pos,
                    Program.CurrentUser.Id, Program.currentBranch.Id));
        }

        #endregion

        #region TextBoxes

        private void txtOpenBalance_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Convert.ToDecimal(txtOpenBalance.Text);
            }
            catch
            {
                txtOpenBalance.Text = "0";
            }
        }

        #endregion
    }
}