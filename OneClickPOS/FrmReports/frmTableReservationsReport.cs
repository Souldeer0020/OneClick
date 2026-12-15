 
using One_Click.ReportMaker;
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
    public partial class frmTableReservationsReport : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmTableReservationsReport()
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            cmbClient.DisplayMember = "Name";
            cmbClient.ValueMember = "Id";
            cmbClient.DataSource = dropDownBusiness.LoadAllClients();

           
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string where = "";
           
            if (chfrom.Checked)
            {
                where = where + $" and  tbl_TablesReservations.No >= {numericUpDownfrom.Value} ";
            }
            if (chTo.Checked)
            {
                where = where + $" and  tbl_TablesReservations.No <= {numericUpDownto.Value} ";
            }


            if (chFromDate.Checked)
            {
                where = where + $" and  tbl_TablesReservations.FromDate >= '{dateTimePickerFrom.Value.ToString("yyyy/MM/dd")}' ";
            }
            if (chToDate.Checked)
            {
                where = where + $" and  tbl_TablesReservations.FromDate <= '{dateTimePickerTo.Value.ToString("yyyy/MM/dd")}'";
            }
            if (chNameClient.Checked)
            {
                where = where + $" and tbl_TablesReservations.ClientId  = '{cmbClient.SelectedValue}'";
            }



            string RecieptPrinter = ImportantFunctions.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();
            string Query = $@"SELECT        tbl_TablesReservations.No, tbl_TablesReservations.FromDate, tbl_TablesReservations.FromTime, tbl_TablesReservations.ClientId, tbl_clients.client_name, tbl_TablesReservations.BranchId, tbl_branches.branch_name, 
                         tbl_TablesReservations.TableId, tbl_Tables.No AS TableNo
                        FROM            tbl_TablesReservations INNER JOIN
                         tbl_clients ON tbl_TablesReservations.ClientId = tbl_clients.Id INNER JOIN
                         tbl_branches ON tbl_TablesReservations.BranchId = tbl_branches.Id INNER JOIN
                         tbl_Tables ON tbl_TablesReservations.TableId = tbl_Tables.Id
                              where  1=1 {where}  ORDER BY  tbl_Tables.No" ;

            string reportName = "TableReservation_AR.rpt";
            string reportTitle = "تقرير حجز طاوله";
            if (cmbLang.SelectedIndex == 1)
            {
                reportName = "TableReservation_EN.rpt";
                reportTitle = "Table Reservation Reports";
            }

            PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ reportName, reportTitle, new Dictionary<string, object>(), null);
        }

        private void cmbLang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }


    }
}
