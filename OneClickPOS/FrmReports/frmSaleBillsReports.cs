using OneClickBusiness.SearchModel;
using OneClickPOS.MainPagesForms;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.FrmReports
{
    public partial class frmSaleBillsReports : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        
        public frmSaleBillsReports()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbClient.DisplayMember = "Name";
            cmbClient.ValueMember = "Id";
            cmbClient.DataSource = dropDownBusiness.LoadAllClients();

            cmbDelivers.DisplayMember = "Name";
            cmbDelivers.ValueMember = "Id";
            cmbDelivers.DataSource = dropDownBusiness.LoadDeliveryMen();

            #endregion

            cmbLang.SelectedIndex = 0;

            // أول اليوم 00:00:00
            dateTimePickerFrom.Value = DateTime.Today;

            // آخر اليوم 23:59:59
            dateTimePickerTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);

            cmpTypes.DisplayMember = "Display";
            cmpTypes.ValueMember = "Value";

            if (Program.currentBranch.Locale == "مصري")
            {
                cmpTypes.Items.Clear();
                cmpTypes.Items.Add(new BillTypeItem { Value = "تيك اواي", Display = "تيك اواي" });
                cmpTypes.Items.Add(new BillTypeItem { Value = "دليفري", Display = "دليفري" });
                cmpTypes.Items.Add(new BillTypeItem { Value = "صالة", Display = "صالة" });

                CBDeliverName.Text = "اسم الطيار";
            }
            else
            {
                cmpTypes.Items.Clear();
                cmpTypes.Items.Add(new BillTypeItem { Value = "تيك اواي", Display = Messages.Safary });
                cmpTypes.Items.Add(new BillTypeItem { Value = "دليفري", Display = Messages.DeliveryStandard });
                cmpTypes.Items.Add(new BillTypeItem { Value = "صالة", Display = Messages.HallStandard });

                CBDeliverName.Text = Messages.DeliveryDriver;
            }
        }

        private void frmSaleBillsReports_Load(object sender, EventArgs e)
        {
            var Data = ImportantFunctions.GetDataTable($@"SELECT   tbl_casher_sessions.Id, tbl_casher_sessions.No as [#], tbl_users.user_name as [{Messages.Cashier}], tbl_casher_sessions.DateFrom as [{Messages.Start}], tbl_casher_sessions.DateTo as [{Messages.End}]
                                 FROM   tbl_casher_sessions INNER JOIN
                                 tbl_users ON tbl_casher_sessions.Casher_Id = tbl_users.Id
                                 ORDER BY tbl_casher_sessions.No DESC");

            dgvSessions.DataSource = Data;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvSessions.CurrentRow != null)
            {
                SaleBillReport model = new SaleBillReport
                {
                  

                    FromDate = chFromDate.Checked
                        ? dateTimePickerFrom.Value
                        : (DateTime?)null,

                    ToDate = chToDate.Checked
                        ? dateTimePickerTo.Value
                        : (DateTime?)null,

                    FromNo = chfrom.Checked
                        ? (int?)numericUpDownfrom.Value
                        : null,

                    ToNo = chTo.Checked
                        ? (int?)numericUpDownto.Value
                        : null,

                    ClientId = chNameClient.Checked
                        ? cmbClient.SelectedValue?.ToString()
                        : null,

                    DeliveryId = CBDeliverName.Checked
                        ? cmbDelivers.SelectedValue?.ToString()
                        : null,

                    TypeIndex = chTypes.Checked
                        ? (int?)cmpTypes.SelectedIndex
                        : null,

                    IsCash = cbpaymenttype.Checked
                        ? cmbpaymenttype.SelectedIndex == 0
                        : (bool?)null,

                    SessionId = chSession.Checked
                        ? dgvSessions.CurrentRow.Cells["Id"].Value?.ToString()
                        : null,

                    LangIndex = cmbLang.SelectedIndex
                };

                var data = new BillBusiness(uow)
                    .GetSaleBillReport(model);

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
}
