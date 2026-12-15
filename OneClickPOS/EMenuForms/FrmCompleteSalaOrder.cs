using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using static OneClickPOS.MainPagesForms.frmMakeOrder1026;

namespace OneClickPOS.EMenuForms
{
    public partial class FrmCompleteSalaOrder : Form
    {

        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public string TableId = null;
        public string CaptinId = null;
        public FrmCompleteSalaOrder()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            cmbCaptin.DisplayMember = "Name";
            cmbCaptin.ValueMember = "Id";
            cmbCaptin.DataSource = dropDownBusiness.LoadAllCaptains();

            cmbTableCategories.DisplayMember = "Name";
            cmbTableCategories.ValueMember = "Id";
            cmbTableCategories.DataSource = dropDownBusiness.LoadTableCategoryBranch(Program.currentBranch.Id);

             
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbCaptin.SelectedValue != null && cmbTable.SelectedValue != null)
            {
                // تحقق من وجود فاتورة غير منتهية للطاولة المحددة
                string sqlCheck = @"
            SELECT CASE WHEN EXISTS(
                SELECT 1 FROM tbl_SaleBills 
                WHERE IsDeleted <> 1 AND IsDone <> 1 AND is_refund <> 1 AND TableId = @TableId
            ) THEN 1 ELSE 0 END
        ";

                int hasActiveBillForTable = uow.db.Database.SqlQuery<int>(
                    sqlCheck,
                    new SqlParameter("@TableId", (object)cmbTable.SelectedValue?.ToString() ?? DBNull.Value)
                ).FirstOrDefault();

                if (hasActiveBillForTable == 1)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.TableIsBusySelectAnother);
                    return;
                }

                TableId = cmbTable.SelectedValue.ToString();
                CaptinId = cmbCaptin.SelectedValue.ToString();
                this.Close();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.VerifyDataCorrectness);
            }
        }

        private void cmbTableCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTableCategories.SelectedValue != null)
            {
                string categoryId = cmbTableCategories.SelectedValue.ToString();

                // استعلام جلب الطاولات
                string sqlTables = @"
            SELECT Id, No, Name
            FROM tbl_Tables
            WHERE TableCategoryId = @CategoryId
            ORDER BY No";

                var tables = uow.db.Database.SqlQuery<TablecaDto>(
                    sqlTables,
                    new SqlParameter("@CategoryId", categoryId)
                ).ToList();

                // تعديل اسم الطاولة بنفس الدالة القديمة
                var tableList = tables.Select(t => new { t.Id, t.No, Name = d.getTableName(t.No, t.Name) }).ToList();

                var bindingSource = new BindingSource();
                bindingSource.DataSource = tableList;

                cmbTable.DisplayMember = "Name";
                cmbTable.ValueMember = "Id";
                cmbTable.DataSource = bindingSource;

                // استعلام جلب الكابتن
                string sqlCaptain = @"SELECT TOP 1 Id
                                      FROM tbl_SalaCaptain
                                      WHERE RelatedSalaId = @CategoryId";

                string captineId = uow.db.Database.SqlQuery<string>(
                    sqlCaptain,
                    new SqlParameter("@CategoryId", categoryId)
                ).FirstOrDefault();

                if (!string.IsNullOrEmpty(captineId))
                    cmbCaptin.SelectedValue = captineId;
            }
            else
            {
                cmbTable.DataSource = null;
                cmbTable.SelectedIndex = -1;
            }
        }
    }
}
