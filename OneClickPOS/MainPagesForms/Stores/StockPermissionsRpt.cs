
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Stores
{
    public partial class frmStockPermissionsRpt : Form
    {
        //List<RecieveStock> _RS;
        tbl_stock_permissions _per;
        //Entities db = new Entities(Functions.Con);

        public frmStockPermissionsRpt(tbl_stock_permissions Per /*List<RecieveStock> RS*/)
        {
            InitializeComponent();
            //_RS = RS;
            _per = Per;

        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            //RecievePermission2.SetDataSource(_RS);
            //RecievePermission2.SetParameterValue("CompanyName", db.tbl_branches.FirstOrDefault(p => p.Id == _per.branch_id).tbl_Company.branch_name);
            //RecievePermission2.SetParameterValue("CompanyPhone", db.tbl_branches.FirstOrDefault(p => p.Id == _per.branch_id).branch_phone + " - " + db.tbl_branches.FirstOrDefault(p => p.Id == _per.branch_id).branch_mobile);
            //RecievePermission2.SetParameterValue("CompanyAddress", db.tbl_branches.FirstOrDefault(p => p.Id == _per.branch_id).tbl_Company.branch_address);
            //RecievePermission2.SetParameterValue("Type", _per.type);
            //if (_per.bill_id != null)
            //{
            //    if (_per.tbl_bills.bill_no.Contains("pur#"))
            //    {
            //        string[] ar = _per.tbl_bills.bill_no.Split('#');
            //        RecievePermission2.SetParameterValue("Details", ar[1].ToString() + "فاتورة شراء رقم ");
            //    }
            //    else if (_per.tbl_bills.bill_no.Contains("impRefund#"))
            //    {
            //        string[] ar = _per.tbl_bills.bill_no.Split('#');
            //        RecievePermission2.SetParameterValue("Details", ar[2].ToString() + "مرتجع فاتورة شراء رقم");
            //    }
            //    else if (_per.tbl_bills.bill_no.Contains("inv#"))
            //    {
            //        string[] ar = _per.tbl_bills.bill_no.Split('#');
            //        RecievePermission2.SetParameterValue("Details", ar[1].ToString() + " فاتورة بيع رقم");
            //    }
            //    else if(_per.tbl_bills.bill_no.Contains("invRefund#"))
            //    {
            //        string[] ar = _per.tbl_bills.bill_no.Split('#');
            //        RecievePermission2.SetParameterValue("Details", ar[2].ToString() + "مرتجع فاتورة بيع رقم");
            //    }

            //}
            //else
            //{
            //    RecievePermission2.SetParameterValue("Details", _per.tble_stock_transfers.count+"تحويل مخزني رقم ");
            //}
            //RecievePermission2.SetParameterValue("Date", _per.date);
            //RecievePermission2.SetParameterValue("StoreManager", _per.store_manager);
            //RecievePermission2.SetParameterValue("StoreName", _per.tbl_stores.store_name);
            
          
            //RecievePermission2.SetParameterValue("ImageUrl", db.tbl_branches.
            //    FirstOrDefault(p => p.Id == _per.branch_id).tbl_Company.LogoUrl);

            //crystalReportViewer1.ReportSource = RecievePermission2;
            //crystalReportViewer1.Refresh();
         
            //crystalReportViewer1.PrintReport();
            //this.Close();
        }
    }
}
