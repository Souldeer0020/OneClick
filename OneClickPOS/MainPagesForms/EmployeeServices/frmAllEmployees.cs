using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class frmAllEmployees : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        public string selectedId = null;

        public frmAllEmployees()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel2.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
            
            ShowData();
        }

        private void frmAllEmployees_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employees", " سجل البحث عن موظف", "عرض", "عرض سجل البحث عن موظف", null, null, null);
        }

        #region Methods

        private void ShowData()
        {
            try
            {
                var bus = CreateEmployeesBusiness();

                var data = bus.GetEmployeesForSearch(txtSearch.Text);

                dgDetails.Rows.Clear();

                foreach (var item in data)
                {
                    dgDetails.Rows.Add(
                        item.Id,
                        item.No,
                        item.Name,
                        item.Phone,
                        item.Address,
                        item.BranchName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    string.Format(Messages.ErrorDisplayingData, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

            }
        }

        private EmployeesBusiness CreateEmployeesBusiness()
        {
            return new EmployeesBusiness(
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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ShowData();
        }

        private void dgDetails_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                var row = dgDetails.CurrentRow;
                if (row == null) return; 

                var cell = row.Cells[0];
                if (cell?.Value == null) return;

                selectedId = cell.Value.ToString();
                Program.EmployeeId = selectedId;

                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorSelectingEmployee, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
        
    }
}
