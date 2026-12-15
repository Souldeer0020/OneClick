using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using OneClickBusiness.DTOS;
using OneClickData.Models;
using OneClickPOS.Extensions;
using System.Data.Entity;
using System.Collections.Generic;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainCodes
{
    public partial class FrmProductAdditionsAddEdit : XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        private static Random random = new Random();
        string CurrentId = null;

        public FrmProductAdditionsAddEdit(string _ObjId = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            
            dropDownBusiness = new DropDownBusiness(uow);

            txtPrice.KeyPress += Data.ImportantFunctions.textBox1_KeyPress;

            CurrentId = _ObjId;

            LoadAdditions();

            if (_ObjId == null)
            {
                btnAdd_Click(btnAdd, null);
            }
            else
            {
                btnEdit_Click(btnEdit, null);
            }

            txtNameA.Focus();
        }

        private async void FrmProductAdditionsAddEdit_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentId))
            {
                btnAdd_Click(btnAdd, null);
            }
            else
            {
                btnEdit_Click(btnEdit, null);
                await loadObject(CurrentId);
            }

            LoadAdditions();

            txtNameA.Focus();
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            groupControl1.enableContainerControls();

            pnlAction.Visible = true;
            pnlBefore.Visible = false;
            reset();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            groupControl1.enableContainerControls();

            pnlAction.Visible = true;
            pnlBefore.Visible = false;
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentId))
            {
                XtraMessageBox.Show(Messages.NoDataSelectedToDelete, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (XtraMessageBox.Show(Messages.ConfirmDeleteItem, Messages.ConfirmDelete, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                var additionsBusiness = new AdditionsBusiness(new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id));
                await additionsBusiness.DeleteAsync(CurrentId);

                XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnPrev_Click(btnLast, null);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Messages.ConfirmExit, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (CmbTypes.EditValue != null)
            {
                bool exist = false;
                foreach (DataGridViewRow row in dgAdditions.Rows)
                {
                    if (CmbTypes.Text.ToString() == row.Cells[2].Value.ToString())
                    {

                        exist = true;
                        break;
                    }
                }
                if (!exist)
                {
                    string Id = Guid.NewGuid().ToString();
                    string AdditionId = CmbTypes.EditValue.ToString();
                    string AdditionName = CmbTypes.Text.ToString();


                    dgAdditions.Rows.Add(Id, AdditionId, AdditionName);
                    dgAdditions.Refresh();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PleaseSelectAddition, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgAdditions.CurrentRow != null)
            {

                dgAdditions.Rows.Remove(dgAdditions.CurrentRow);
                dgAdditions.Refresh();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddPicture_Click(object sender, EventArgs e)
        {
            ImportantFunctions.UploadImage(pictureBox3);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNameA.Text))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.PleaseEnterData,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            //  تجهيز الـ DTO الأساسي
            AddtionDTO dTO = new AddtionDTO
            {
                Id = CurrentId,
                Name = txtNameA.Text,
                Price = decimal.TryParse(txtPrice.Text, out var price) ? price : 0,
                AddtionIds = new List<string>()
            };
            
            if (pictureBox3.Image != null && !string.IsNullOrEmpty(pictureBox3.ImageLocation))
            {
                dTO.ImagePath = Data.ImportantFunctions.SaveImage(pictureBox3.Image, pictureBox3.ImageLocation);
            }
            
            if (rdbMain.Checked == false)
            {
                foreach (DataGridViewRow row in dgAdditions.Rows)
                {
                    if (row.IsNewRow || row.Cells[1].Value == null) continue;

                    string val = row.Cells[1].Value.ToString();
                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        dTO.AddtionIds.Add(val);
                    }
                }
            }
            else
            {
                dTO.AddtionIds.Clear();
            }
            
            try
            {
                bool isEdit = !string.IsNullOrEmpty(CurrentId);

                var additionsBusiness = new AdditionsBusiness(new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id));
                await additionsBusiness.AddEditAsync(dTO);
                
                groupControl1.disableContainerControls();
                pnlAction.Visible = false;
                pnlBefore.Visible = true;

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    isEdit ? Messages.UpdatedSuccessfully : Messages.SavedSuccessfully,
                    Messages.Success,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                // التعامل مع الأخطاء وإظهارها للمستخدم
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private async void btnCancel_Click(object sender, EventArgs e)
        {
            groupControl1.disableContainerControls();
            if (CurrentId == null)
            {
                reset();
                btnPrev_Click(btnLast, null);
                if (CurrentId != null)
                {
                    pnlAction.Visible = false;
                    pnlBefore.Visible = true;
                }
                else
                {
                    pnlAction.Visible = true;
                    pnlBefore.Visible = false;
                }
            }
            else
            {
                await loadObject(CurrentId);
                pnlAction.Visible = false;
                pnlBefore.Visible = true;
            }
        }

        private async void btnPrev_Click(object sender, EventArgs e)
        {
            var additionsBusiness = CreateAdditionsBusiness();

            var Current = await uow.db.tbl_product.FirstOrDefaultAsync(p => p.Id == CurrentId);
            tbl_product b = null;
            if ((SimpleButton)sender == btnFirst)
            {
                b = await additionsBusiness.GetFirst();
            }
            else if ((SimpleButton)sender == btnLast)
            {
                b = await additionsBusiness.GetLast();
            }
            else if ((SimpleButton)sender == btnNext)
            {
                b = await additionsBusiness.GetNext(Current.No);
            }
            else if ((SimpleButton)sender == btnPrev)
            {
                b = await additionsBusiness.GetPrev(Current.No);
            }
            if (b != null)
            {
                await loadObject(b.Id);
                btnEdit.Enabled = true;
                CurrentId = b.Id;
                await showHideNavigation();
            }
            else
            {
                btnAdd_Click(null, null);
            }
        }

        #endregion

        #region Methods

        private void LoadAdditions()
        {
            Data.ImportantFunctions.setDefaultsS(CmbTypes, "Name", "Id");
            
            var allAdditions = dropDownBusiness.LoadAdditions();
            
            if (!string.IsNullOrEmpty(CurrentId) && allAdditions != null)
            {
                allAdditions = allAdditions.Where(x => x.Id != CurrentId).ToList();
            }

            CmbTypes.Properties.DataSource = allAdditions;
        }

        private async void reset()
        {
            CurrentId = null;
            groupControl1.resetContainerControls();
            GetMaxCode();
            await showHideNavigation();
            btnEdit.Enabled = false;

            LoadAdditions();

            pictureBox3.Image = null;
            dgAdditions.Rows.Clear();
            txtNameA.Focus();
            txtPrice.Text = "0";
            rdbMain.Checked = true;
        }

        private void GetMaxCode()
        {
            var additionsBusiness = CreateAdditionsBusiness();
            txtNo.Text = additionsBusiness.GetNextNo().ToString();
        }

        private async Task showHideNavigation()
        {

            var additionsBusiness = CreateAdditionsBusiness();

            if (uow.db.tbl_product.Any(p => p.Deleted != true && p.IsDeleted != true && p.IsAddition == true && p.SysK == Program.SysK))
            {
                if (CurrentId == null)
                {
                    btnNext.Enabled = false;
                    btnLast.Enabled = false;
                    btnPrev.Enabled = false;
                    btnFirst.Enabled = false;
                }
                else
                {
                    var Current = await additionsBusiness.GetByIdAsync(CurrentId);
                    var FirstNo = await additionsBusiness.GetFirst();
                    var lastNo = await additionsBusiness.GetLast();

                    if (FirstNo.No < Current.No && lastNo.No > Current.No)
                    {
                        btnNext.Enabled = true;
                        btnLast.Enabled = true;
                        btnPrev.Enabled = true;
                        btnFirst.Enabled = true;
                    }
                    else if (FirstNo.No == lastNo.No && (int)FirstNo.No == Current.No)
                    {
                        btnNext.Enabled = false;
                        btnLast.Enabled = false;
                        btnPrev.Enabled = false;
                        btnFirst.Enabled = false;
                    }
                    else if (FirstNo.No == Current.No)
                    {
                        btnNext.Enabled = true;
                        btnLast.Enabled = true;
                        btnPrev.Enabled = false;
                        btnFirst.Enabled = false;
                    }
                    else if (lastNo.No == Current.No)
                    {
                        btnNext.Enabled = false;
                        btnLast.Enabled = false;
                        btnPrev.Enabled = true;
                        btnFirst.Enabled = true;
                    }
                }
            }
            else
            {
                btnNext.Enabled = false;
                btnLast.Enabled = false;
                btnPrev.Enabled = false;
                btnFirst.Enabled = false;
            }
        }

        private async Task loadObject(string Id = null)
        {
            try
            {
                var additionsBusiness = CreateAdditionsBusiness();

                if (string.IsNullOrEmpty(Id))
                {
                    var last = await additionsBusiness.GetLast();
                    if (last == null)
                    {
                        reset();
                        return;
                    }

                    Id = last.Id;
                }

                // ===============================
                // 🔹 استخدام Business
                // ===============================
                var addition = await additionsBusiness.GetByIdAsync(Id);

                if (addition == null)
                {
                    reset();
                    return;
                }

                CurrentId = addition.Id;

                LoadAdditions();

                // ===============================
                // 🔹 Bind Basic Data
                // ===============================
                txtNameA.Text = addition.Name;
                txtPrice.Text = addition.Price.ToString();
                txtNo.Text = addition.No.ToString();

                // ===============================
                // 🔹 Image (من DB)
                // ===============================
                var product = await uow.db.tbl_product.FirstOrDefaultAsync(p => p.Id == Id);

                string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";

                if (!string.IsNullOrWhiteSpace(product?.ImagePath))
                    pictureBox3.ImageLocation = imagePath + product.ImagePath;
                else
                    pictureBox3.Image = null;

                // ===============================
                // 🔹 Relations (Parents)
                // ===============================
                dgAdditions.Rows.Clear();

                var parents = await uow.db.tbl_product
                    .Where(p => addition.ParentIds.Contains(p.Id))
                    .Select(p => new { p.Id, p.Name })
                    .ToListAsync();

                foreach (var parent in parents)
                {
                    dgAdditions.Rows.Add(
                        Guid.NewGuid().ToString(),
                        parent.Id,
                        parent.Name
                    );
                }

                // ===============================
                // 🔹 تحديد النوع
                // ===============================
                bool isSub = addition.ParentIds.Any();

                rdbSub.Checked = isSub;
                rdbMain.Checked = !isSub;

                dgAdditions.Refresh();
                dgAdditions.AllowUserToDeleteRows = false;

                await showHideNavigation();
                btnEdit.Enabled = true;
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

        private AdditionsBusiness CreateAdditionsBusiness()
        {
            return new AdditionsBusiness(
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

        private void rdbSub_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMain.Checked)
            {

                CmbTypes.Visible = false;
                btnAddRow.Visible = false;
                dgAdditions.Visible = false;
                btnDeleteRow.Visible = false;
            }
            else
            {

                CmbTypes.Visible = true;
                btnAddRow.Visible = true;
                dgAdditions.Visible = true;
                btnDeleteRow.Visible = true;
            }
        }

        #endregion
        
    }
}