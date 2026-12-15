using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;

namespace OneClickPOS.Safes
{
    public partial class frmAllSafesBalance : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmAllSafesBalance()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            if (uow.db.tbl_MoneySafes.Count() == 0)
            {
                return;
            }
        }

        private void frmAllSafesBalance_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_MoneySafeTrxs", "تقرير اجمالي الخزن", "عرض", "عرض تقرير اجمالي الخزن", null, null, null);
        }

        #region Buttons

        private async void btnLoadAllSafes_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        #endregion

        #region Methods

        private async Task LoadDataAsync()
        {
            try
            {
                DateTime? date = cbToDate.Checked
                    ? dtpTo.Value.Date.AddDays(1)
                    : (DateTime?)null;

                var moneySafesBusiness = CreateMoneySafesBusiness();
                var data = await moneySafesBusiness.GetAllSafesBalanceAsync(date);

                dataGridView1.Rows.Clear();

                int counter = 1;

                foreach (var item in data)
                {
                    dataGridView1.Rows.Add(
                        item.SafeId,
                        counter++,
                        item.SafeName,
                        item.Balance,
                        0, 0, 0
                    );
                }

                lblTotalCurrentAmount.Text = moneySafesBusiness.GetTotalSafesBalance(data).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

        #region CheckBoxes

        private void cbToDate_CheckedChanged(object sender, EventArgs e)
        {
            if (cbToDate.Checked)
            {
                button1.Enabled = false;
            }
            else
            {
                button1.Enabled = true;
            }

            dtpTo_ValueChanged(null, null);
        }

        #endregion

        #region DateTimePicker

        private async void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        #endregion
        
    }
}
