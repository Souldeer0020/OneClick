using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Linq;
using System.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmMoveOrderFromTableToOther : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        tbl_SaleBills FromBill = null;
        tbl_SaleBills ToBill = null;
        string FromIdString = null;

        public frmMoveOrderFromTableToOther(string Id=null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            FromIdString = Id;
        }
        
        private void frmMoveOrderFromTableToOther_Load(object sender, EventArgs e)
        {
            if (Program.Session_Id == null)
            {
                    this.Close();
            }

            p:
            cmbTableFrom.ValueMember = "Id";
            cmbTableFrom.DisplayMember = "No";

            List<string> BusyTableList = uow.db.tbl_SaleBills
                                        .Where(p => p.SysK == Program.SysK &&
                                                    p.IsDeleted != true &&
                                                    p.IsDone != true &&
                                                    p.TableId != null)
                                        .Select(p => p.TableId)
                                        .ToList();

            cmbTableFrom.DataSource = uow.db.tbl_Tables.Where(p => p.BranchId == Program.currentBranch.Id && p.SysK == Program.SysK && p.IsDeleted !=true).
                Select(x => new { x.Id, x.No }).ToList().Where(x => BusyTableList.Contains(x.Id)).ToList();

            cmbTableTo.ValueMember = "Id";
            cmbTableTo.DisplayMember = "No";
            cmbTableTo.DataSource = uow.db.tbl_Tables.Where(p => p.BranchId == Program.currentBranch.Id && p.SysK == Program.SysK && p.IsDeleted != true).
              Select(x => new { x.Id, x.No }).ToList().Where(x => BusyTableList.Contains(x.Id) && x.Id != FromIdString).ToList();
            
            if (FromIdString!=null)
            {
                cmbTableFrom.SelectedValue = FromIdString;
                cmbTableFrom.Enabled = false;
            }
        }

        #region Methods

        private MergeTablesBusiness CreateMergeTablesBusiness()
        {
            return new MergeTablesBusiness(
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

        #region DropDowns

        private void cmbTableFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTableFrom.SelectedValue != null)
            {
                FromBill = null;
                lblFromOrderNo.Text = "";
                lblFromOrderValue.Text = "";
                lblFromOrderDate.Text = "";

                string TableId = cmbTableFrom.SelectedValue.ToString();

                var CurrentFromOrder = uow.db.tbl_SaleBills
                                      .FirstOrDefault(p =>
                                          p.SysK == Program.SysK &&
                                          p.TableId == TableId &&
                                          p.IsDeleted != true &&
                                          p.IsDone != true);

                if (CurrentFromOrder == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.TableNotBusyWithOrder);
                    if (FromBill == null || ToBill == null)
                    {
                        btnSave.Enabled = false;
                    }
                    else
                        btnSave.Enabled = true;
                }
                else
                {
                    FromBill = CurrentFromOrder;
                    lblFromOrderNo.Text = FromBill.Count.ToString();
                    lblFromOrderValue.Text = FromBill.FinalValue.ToString();
                    lblFromOrderDate.Text = FromBill.Date.ToString();
                }
            }
        }

        private void cmbTableTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTableTo.SelectedValue != null)
            {
                ToBill = null;
                lblToOrderNo.Text = "";
                lblToOrderDate.Text = "";
                lblToOrderValue.Text = "";

                string TableId = cmbTableTo.SelectedValue.ToString();

                var CurrentToOrder = uow.db.tbl_SaleBills
                                    .FirstOrDefault(p =>
                                        p.SysK == Program.SysK &&
                                        p.TableId == TableId &&
                                        p.IsDeleted != true &&
                                        p.IsDone != true);

                if (CurrentToOrder == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.TableNotBusyWithOrder);
                    if (FromBill == null || ToBill == null)
                    {
                        btnSave.Enabled = false;
                    }
                }
                else
                {
                    if (cmbTableFrom.SelectedValue.ToString() == cmbTableTo.SelectedValue.ToString())
                    {
                        btnSave.Enabled = false;
                    }
                    else
                    {
                        ToBill = CurrentToOrder;
                        lblToOrderNo.Text = ToBill.Count.ToString();
                        lblToOrderValue.Text = ToBill.FinalValue.ToString();
                        lblToOrderDate.Text = ToBill.Date.ToString();
                        btnSave.Enabled = true;
                    }
                }

            }
        }
        
        #endregion

        #region Buttons

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من الطاولات
                if (FromBill == null || ToBill == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.TablesNotSelectedCorrectly,
                        Messages.Warning,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // إنشاء Business Object
                var bus = CreateMergeTablesBusiness();

                // دمج الطاولات
                var newBill = bus.MergeTablesWithServerChanges(FromBill.Id, ToBill.Id);

                if (newBill == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.FailedToTransferTableAccount,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // تسجيل العملية في اللوج
                d.InsertIntoLog(
                    "tbl_SaleBills",
                    "نقل حساب الطاولة",
                    "نقل حساب الطاولة",
                    $"تم نقل حساب الطاولة رقم {newBill.Count}",
                    null,
                    null,
                    newBill.Id
                );

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.CheckTransferredSuccessfully,
                    Messages.Done,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ في اللوج
                d.InsertIntoLog(
                    "tbl_SaleBills",
                    "خطأ نقل حساب الطاولة",
                    ex.Message,
                    ex.StackTrace,
                    null,
                    null,
                    null
                );

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorTransferringTableAccount, Environment.NewLine, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        #endregion
        
    }
}
