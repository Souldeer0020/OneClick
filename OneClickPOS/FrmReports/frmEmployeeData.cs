using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmEmployeeData : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmEmployeeData()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            cmbLang.SelectedIndex = 0;

            #region Load DropDowns

            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();

            #endregion

        }

        private void frmEmployeeData_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employees", "تقرير كارت موظف", "عرض", "عرض تقرير كارت موظف", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cmbEmployees.SelectedIndex == -1)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("برجاء اختيار موظف", "انتبه!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string empId = cmbEmployees.SelectedValue?.ToString();
            
            string imagePath = Program.Machine.ItemsImagesBath;

            var data = new EmployeesBusiness(uow).GetEmployeeReport(empId, cmbLang.SelectedIndex, imagePath);

            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                data.Pairs,
                null
            );
        }
    }
}
