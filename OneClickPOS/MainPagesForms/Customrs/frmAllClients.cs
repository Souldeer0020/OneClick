using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Customrs
{
    public partial class frmAllClients : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        public string selectedId = null;
        bool isCustomer = false;

        public frmAllClients(bool iscustomer)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel2.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            isCustomer = iscustomer;

            if (isCustomer)
            {
                this.Text = Messages.SearchCustomer;
                lblState.Text = Messages.Customers;
                lblnote.Text = Messages.DoubleClickToSelectCustomer;
                dgvtClientName.HeaderText = Messages.CustomerName;
                dgvtClientPhone.HeaderText = Messages.CustomerNumber;
            }
            else
            {
                this.Text = Messages.SearchSupplier;
                lblState.Text = Messages.Suppliers;
                lblnote.Text = Messages.DoubleClickToSelectSupplier;
                dgvtClientName.HeaderText = Messages.SupplierName;
                dgvtClientPhone.HeaderText = Messages.SupplierNumber;
            }

            ShowData();
        }

        private void frmAllClients_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", " سجل البحث عن عميل", "عرض", "عرض سجل البحث عن عميل", null, null, null);
        }

        #region Methods

        private void ShowData()
        {
            try
            {
                var bus = CreateClientsBusiness();

                var data = bus.GetClientsForSearch(isCustomer, txtSearch.Text);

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

        private ClientsBusiness CreateClientsBusiness()
        {
            return new ClientsBusiness(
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
                Program.ClientId = selectedId;

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorSelectingCustomer, Environment.NewLine, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

    }
}
