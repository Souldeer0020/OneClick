using System;
using System.Linq;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using OneClickBusiness.DTOS;

namespace OneClickPOS.Safes
{
    public partial class frmSafeReport : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmSafeReport()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            if (uow.db.tbl_MoneySafes.Count() == 0)
            {
                return;
            }

            #region Load DropDowns

            cmbMainSafe.DisplayMember = "Name";
            cmbMainSafe.ValueMember = "Id";
            cmbMainSafe.DataSource = dropDownBusiness.LoadMoneySafes();
            
            if (cmbMainSafe.Items.Count > 0)
            {
                cmbMainSafe.SelectedIndex = 0;
            }

            #endregion

            dtpFrom.Value = DateTime.Now;
            dtpTo.Value = DateTime.Now;

            this.ActiveControl = txtSearch;
            txtSearch.Focus();
        }
        
        private void frmSafeReport_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_MoneySafeTrxs", "سجل تقرير الخزينة الرئيسية", "عرض", "عرض سجل تقرير الخزينة الرئيسية", null, null, null);

            if (uow.db.tbl_MoneySafes.Count() == 0)
            {
                this.Close();
            }
        }

        private void frmSafeReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();   
            }
        }

        #region Buttons

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSafesTotal_Click(object sender, EventArgs e)
        {
            var f = new frmAllSafesBalance().ShowDialog();
        }

        #endregion

        #region Methods

        private void LoadData()
        {
            if (cmbMainSafe.SelectedValue == null)
                return;

            var dto = new SafeStatementFilterDTO
            {
                SafeId = cmbMainSafe.SelectedValue.ToString(),
                FromDate = CBDateFrom.Checked ? (DateTime?)dtpFrom.Value : null,
                ToDate = CBDateTo.Checked ? (DateTime?)dtpTo.Value : null,
                Search = txtSearch.Text
            };

            var moneySafeBusiness = CreateMoneySafesBusiness();
            var result = moneySafeBusiness.GetSafeStatementWithSummary(dto);

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = result.Data;

            txtMoneyIn.Text = result.Summary.TotalIn.ToString();
            txtMoneyOut.Text = result.Summary.TotalOut.ToString();
            txtFinal.Text = result.Summary.FinalBalance.ToString();
        }

        private MoneySafesBusiness CreateMoneySafesBusiness()
        {
            return new MoneySafesBusiness(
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

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadData();
            }
        }

        #endregion
        
    }
}
