using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using OneClickData.Models;
using OneClickPOS.Extensions;
using OneClickBusiness.DTOS;
using OneClickBusiness.VM;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmDeliveryAreaCostsAddEdit : XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        string CurrentId = null;

        public frmDeliveryAreaCostsAddEdit(string _ObjId = null)
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            txtCost.KeyPress += ImportantFunctions.textBox1_KeyPress;

            CurrentId = _ObjId;
            if (_ObjId == null)
            {
                btnAdd_Click(btnAdd, null);
                GetMaxCode();
            }
            else
            {
                btnEdit_Click(btnEdit, null);
                loadObject(_ObjId);
            }

            txtName.Focus();
        }

        #region Methods

        private void showHideNavigation()
        {
            var list = uow.db.DeliveryAreaCosts
                       .Where(p => p.IsDeleted != true && p.SysK == uow.SysK)
                       .OrderBy(p => p.No)
                       .ToList();

            // لو مفيش بيانات، نوقف كل الأزرار
            if (!list.Any())
            {
                btnNext.Enabled = false;
                btnLast.Enabled = false;
                btnPrev.Enabled = false;
                btnFirst.Enabled = false;
                return;
            }

            // لو CurrentId مش موجود، كمان نوقف كل الأزرار
            if (CurrentId == null)
            {
                btnNext.Enabled = false;
                btnLast.Enabled = false;
                btnPrev.Enabled = false;
                btnFirst.Enabled = false;
                return;
            }

            var current = list.FirstOrDefault(p => p.Id == CurrentId && p.SysK == uow.SysK);
            if (current == null)
            {
                btnNext.Enabled = false;
                btnLast.Enabled = false;
                btnPrev.Enabled = false;
                btnFirst.Enabled = false;
                return;
            }

            int? firstNo = list.First().No;
            int? lastNo = list.Last().No;

            // الحالة: سجل واحد فقط
            if (firstNo == lastNo)
            {
                btnNext.Enabled = false;
                btnLast.Enabled = false;
                btnPrev.Enabled = false;
                btnFirst.Enabled = false;
                return;
            }

            // تمكين أو تعطيل الأزرار حسب موقع السجل الحالي
            btnFirst.Enabled = current.No != firstNo;
            btnPrev.Enabled = current.No != firstNo;
            btnNext.Enabled = current.No != lastNo;
            btnLast.Enabled = current.No != lastNo;
        }

        private async void loadObject(string id = null)
        {
            try
            {
                var Bus = CreateDeliveryAreaCostsBusiness();

                DeliveryAreaCostVM obj = null;

                if (!string.IsNullOrEmpty(id))
                {
                    obj = await Bus.GetByIdAsync(id);
                }

                if (obj == null)
                {
                    // fallback (ممكن تعمل Method في Business تجيب آخر عنصر)
                    var result = await Bus.GetAllAsync(new PaginationDTO { Page = 1, PageSize = 1 });
                    obj = result.Data.FirstOrDefault();
                }

                if (obj != null)
                {
                    CurrentId = obj.Id;

                    txtNo.Text = obj.No?.ToString() ?? "";
                    txtName.Text = obj.Name;
                    txtCost.Text = obj.Cost?.ToString() ?? "";

                    showHideNavigation();
                    btnEdit.Enabled = true;
                }
                else
                {
                    reset();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message));
            }
        }

        private void GetMaxCode()
        {
            var Bus = CreateDeliveryAreaCostsBusiness();
            txtNo.Text = Bus.GetNextDeliveryAreaNo().ToString();
        }

        private void reset()
        {

            CurrentId = null;

            // إعادة ضبط الحقول في الـ UI
            groupControl1.resetContainerControls();

            // تحديث الرقم الجديد
            GetMaxCode();

            // تحديث أزرار التنقل
            showHideNavigation();

            // تعطيل زر التعديل لأنه لا يوجد سجل محدد
            btnEdit.Enabled = false;

            // تهيئة الحقول الافتراضية
            txtName.Clear();
            txtCost.Text = "0";

            // وضع الفوكس على اسم المنطقة
            txtName.Focus();
        }

        private DeliveryAreaCostsBusiness CreateDeliveryAreaCostsBusiness()
        {
            return new DeliveryAreaCostsBusiness(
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
            if (CurrentId == null)
            {
                XtraMessageBox.Show(Messages.NoDataSelectedToDelete, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (XtraMessageBox.Show(Messages.ConfirmDeleteItem, Messages.ConfirmDelete, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    var Bus = CreateDeliveryAreaCostsBusiness();
                    bool success = await Bus.DeleteDeliveryAreaAsync(CurrentId);

                    if (success)
                    {
                        var objName = uow.db.DeliveryAreaCosts.FirstOrDefault(p => p.Id == CurrentId && p.SysK == uow.SysK)?.AreaName ?? "";
                        d.InsertIntoLog("DeliveryAreaCosts", Messages.DeliveryAreas, Messages.Delete, string.Format(Messages.DeleteDeliveryAreaLog, objName), null, null, CurrentId);

                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);

                        btnPrev_Click(btnLast, null);
                    }
                    else
                    {
                        XtraMessageBox.Show(Messages.ItemNotFoundOrDeleted, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                XtraMessageBox.Show(Messages.PleaseEnterData, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dto = new DeliveryAreaCostDTO
            {
                Id = CurrentId,
                AreaName = txtName.Text,
                DeliveryCost = Convert.ToDecimal(txtCost.Text)
            };

            try
            {
                var Bus = CreateDeliveryAreaCostsBusiness();
                bool success = await Bus.AddEditDeliveryAreaAsync(dto);
                if (success)
                {
                    string action = string.IsNullOrEmpty(CurrentId) ? "حفظ" : "تعديل";
                    d.InsertIntoLog(
                        "DeliveryAreaCosts",
                        "مناطق التوصيل",
                        action,
                        $"{action} منطقة توصيل باسم {dto.AreaName}",
                        null,
                        null,
                        dto.Id
                    );

                    XtraMessageBox.Show(Messages.OperationSuccess, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    groupControl1.disableContainerControls();
                    pnlAction.Visible = false;
                    pnlBefore.Visible = true;

                    if (CurrentId == null)
                        btnPrev_Click(btnLast, null); // عرض آخر سجل جديد
                }
                else
                {
                    XtraMessageBox.Show(Messages.ErrorDuringOperation, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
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
                loadObject(CurrentId);
                pnlAction.Visible = false;
                pnlBefore.Visible = true;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Messages.ConfirmExit, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) { this.Close(); }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            try
            {
                if (!uow.db.DeliveryAreaCosts.Any(p => p.IsDeleted != true && p.SysK == uow.SysK))
                {
                    // لو ما فيش بيانات، افتح إضافة جديدة
                    btnAdd_Click(null, null);
                    return;
                }

                DeliveryAreaCost target = null;
                var current = CurrentId != null ? uow.db.DeliveryAreaCosts.FirstOrDefault(p => p.Id == CurrentId && p.SysK == uow.SysK) : null;

                if ((SimpleButton)sender == btnFirst)
                {
                    target = uow.db.DeliveryAreaCosts
                                   .Where(p => p.IsDeleted != true && p.SysK == uow.SysK)
                                   .OrderBy(p => p.No)
                                   .FirstOrDefault();
                }
                else if ((SimpleButton)sender == btnLast)
                {
                    target = uow.db.DeliveryAreaCosts
                                   .Where(p => p.IsDeleted != true && p.SysK == uow.SysK)
                                   .OrderByDescending(p => p.No)
                                   .FirstOrDefault();
                }
                else if ((SimpleButton)sender == btnNext)
                {
                    if (current != null)
                    {
                        target = uow.db.DeliveryAreaCosts
                                       .Where(p => p.IsDeleted != true && p.No > current.No && p.SysK == uow.SysK)
                                       .OrderBy(p => p.No)
                                       .FirstOrDefault();
                    }
                }
                else if ((SimpleButton)sender == btnPrev)
                {
                    if (current != null)
                    {
                        target = uow.db.DeliveryAreaCosts
                                       .Where(p => p.IsDeleted != true && p.No < current.No && p.SysK == uow.SysK)
                                       .OrderByDescending(p => p.No)
                                       .FirstOrDefault();
                    }
                }

                if (target != null)
                {
                    loadObject(target.Id);
                    CurrentId = target.Id;
                    btnEdit.Enabled = true;
                }
                else
                {
                    // لو ما فيش سجل بعدي/قبلي، ممكن تفتح إضافة جديدة
                    btnAdd_Click(null, null);
                }

                showHideNavigation();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message));
            }
        }

        #endregion
        
    }
}