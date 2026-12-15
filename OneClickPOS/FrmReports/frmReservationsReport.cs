using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmReservationsReport : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmReservationsReport()
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            cmbClient.DisplayMember = "Name";
            cmbClient.ValueMember = "Id";
            cmbClient.DataSource = dropDownBusiness.LoadAllClients();

          
            cmbLang.SelectedIndex = 0;


        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string where = "";
           
            if (chfrom.Checked)
            {
                where = where + $" and tbl_Reservations.No >= {numericUpDownfrom.Value} ";
            }
            if (chTo.Checked)
            {
                where = where + $" and tbl_Reservations.No <= {numericUpDownto.Value} ";
            }


            if (chFromDate.Checked)
            {
                where = where + $" and  tbl_Reservations.Date >= '{dateTimePickerFrom.Value.ToString("yyyy/MM/dd")}' ";
            }
            if (chToDate.Checked)
            {
                where = where + $" and  tbl_Reservations.Date <= '{dateTimePickerTo.Value.ToString("yyyy/MM/dd")}'";
            }
            if (chNameClient.Checked)
            {
                where = where + $" and Client_Id  = '{cmbClient.SelectedValue}'";
            }



            string RecieptPrinter = ImportantFunctions.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();
            string Query = $@"SELECT        tbl_Reservations.Date, tbl_Reservations.DueDate, tbl_Reservations.DueTime, tbl_Reservations.MoneyPaid, tbl_Reservations.AlarmTime, tbl_branches.branch_name, tbl_clients.client_name, tbl_Reservations.Discription 
                             FROM            tbl_Reservations INNER JOIN
                         tbl_branches ON tbl_Reservations.branchId = tbl_branches.Id INNER JOIN
                         tbl_clients ON tbl_Reservations.ClientId = tbl_clients.Id AND tbl_branches.Id = tbl_clients.branch_id
                              where  1=1 {where}  ";

            string reportName = "Reservation_AR.rpt";
            string reportTitle = "تقرير الحجز";
            if (cmbLang.SelectedIndex == 1)
            {
                reportName = "Reservation_EN.rpt";
                reportTitle = "Reservation Reports";
            }

            PrepareReport.PrintAutomatic(Query, RecieptPrinter, reportName, reportTitle, new Dictionary<string, object>(), null);
        }
    }
}
