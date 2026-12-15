using OneClickBusiness.Business;
using OneClickPOS.Extensions;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmSizesAddEditDev : XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        string CurrentId = null;

        public FrmSizesAddEditDev(string _ObjId = null)
        {
            InitializeComponent();
            
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            
            CurrentId = _ObjId;

            if (_ObjId == null)
            {
                btnAdd_Click(btnAdd, null);
            }
            else
            {
                btnEdit_Click(btnEdit, null);
                loadObject(_ObjId);
            }
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            groupControl1.enableContainerControls();

            pnlAction.Visible = true;
            pnlBefore.Visible = false;
            Reset();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            groupControl1.enableContainerControls();

            pnlAction.Visible = true;
            pnlBefore.Visible = false;
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (CurrentId == null)
            {
                XtraMessageBox.Show(Messages.NoDataSelectedToDelete, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (XtraMessageBox.Show(Messages.ConfirmDeleteItem, Messages.ConfirmDelete,
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                // ✅ هات الاسم قبل الحذف
                var size = uow.db.tbl_sizes
                    .FirstOrDefault(x => x.Id == CurrentId && x.IsDeleted != true && x.SysK == uow.SysK);

                if (size == null)
                {
                    XtraMessageBox.Show(Messages.ItemNotFound, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string sizeName = size.SizeName;

                var bus = CreateSizeBusiness();
                bool success = await bus.DeleteSizeAsync(CurrentId);

                if (success)
                {
                    // ===== Insert Log بالاسم =====
                    d.InsertIntoLog(
                        "tbl_sizes",
                        "الأحجام/المقاسات",
                        "حذف",
                        $"حذف حجم/مقاس باسم {sizeName}",
                        null,
                        null,
                        CurrentId
                    );

                    XtraMessageBox.Show(
                        Messages.DeletedSuccessfully,
                        Messages.Delete,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    XtraMessageBox.Show(
                        Messages.ErrorDuringDeleting,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PleaseEnterData, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var dto = new SizesDTO
                {
                    Id = CurrentId, 
                    SizeName = txtName.Text
                };

                var bus = CreateSizeBusiness();
                var savedSize = await bus.AddEditSizeAsync(dto);

                groupControl1.disableContainerControls();
                pnlAction.Visible = false;
                pnlBefore.Visible = true;

                if (string.IsNullOrEmpty(CurrentId))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SavedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    d.InsertIntoLog("tbl_sizes", "الأحجام/المقاسات", "حفظ", "حفظ حجم/مقاس باسم " + savedSize.SizeName, null, null, savedSize.Id);
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.UpdatedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    d.InsertIntoLog("tbl_sizes", "الأحجام/المقاسات", "تعديل", "تعديل حجم/مقاس باسم " + savedSize.SizeName, null, null, savedSize.Id);
                }

                Reset();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorSavingData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            groupControl1.disableContainerControls();
            if (CurrentId == null)
            {
                Reset();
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
                loadObject(CurrentId);
                pnlAction.Visible = false;
                pnlBefore.Visible = true;

            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Messages.ConfirmExit, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) { this.Close(); }
        }

        #endregion

        #region Methods

        private void loadObject(string Id = null)
        {
            try
            {
                var last = uow.db.tbl_sizes.FirstOrDefault(p => (p.Id == Id || Id == null) && p.IsDeleted != true && p.SysK == uow.SysK);
                if (last != null)
                {
                    ImportantFunctions.MapObjToContainerControls(last, groupControl1);
                    CurrentId = last.Id;
                    txtName.Text = last.SizeName;

                    btnEdit.Enabled = true;
                }
                else
                {
                    Reset();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralErrorWithColon, ex.Message));
            }
        }

        private void Reset()
        {

            CurrentId = null;
            groupControl1.resetContainerControls();
            btnEdit.Enabled = false;

            this.ActiveControl = txtName;
        }

        private SizeBusiness CreateSizeBusiness()
        {
            return new SizeBusiness(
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