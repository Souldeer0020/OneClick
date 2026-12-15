using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using OneClickBusiness.Base;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;

namespace OneClickPOS.Data
{
   public  class ReportsEmails : BaseService
    {
        public ReportsEmails(UnitOfWork uow) : base(uow) { }

        public  List<SendReport> getEmailsSent()
        {
            var date = DateTime.Now.AddDays(-1);
           var SentReports= Db.SendReports.Where(p => p.LastSendDate > date).ToList();
            return SentReports;
        }

        public  void PrepareToSend()
        {
            var mails = Db.EmailLists.Where(p => p.Active == true).ToList();
            foreach (var Email in mails)
            {
                for (int i = 1; i < 4; i++)
                {
                    if (i == 1)
                    {
                        try
                        {
                            var Branches = Db.tbl_branches.Where(p => p.IsDeleted != true).Select(x => new { x.Id, x.branch_name }).ToList();
                            foreach (var Branch in Branches)
                            {
                                 
                                List<int?> SentSessions = Db.SendReports.Where(p => p.ReportId == 1 && p.EmailId == Email.Id && p.BranchID == Branch.Id).Select(x => x.SessionNo).ToList();
                                var sessions = Db.tbl_casher_sessions.Where(p => p.DateTo != null && p.Branch_Id == Branch.Id).ToList().Where(p => SentSessions.Contains(p.No) == false).ToList();
                                foreach (var session in sessions)
                                {
                                    string rptPAth = GetSalesRpt(session);
                                    if (rptPAth != null)
                                    {
                                        string Body = $"تقرير مبيعات وردية رقم {session.No} فرع {Branch.branch_name} للكاشير {session.tbl_users.user_name}  علي الماكينة {session.tbl_cashier_machines.Name}";
                                        SendReport(Email.Email, rptPAth, " تقرير مبيعات وردية" + session.No, Body, 1, Email.Id, session.Branch_Id, session.No);
                                    }
                                    else
                                    {
                                       
                                        Db.SendReports.Add(new SendReport() { Id = Guid.NewGuid().ToString(), BranchID = Branch.Id, EmailId = Email.Id, LastSendDate = DateTime.Now, ReportId = 1, SessionNo = session.No });
                                        Db.SaveChanges();
                                    }
                                }
                            }
                        }
                        catch (Exception ex) { }
                    }
                    else if (i == 2)
                    {
                        try
                        {
                            var Branches = Db.tbl_branches.Where(p => p.IsDeleted != true).Select(x => new { x.Id, x.branch_name }).ToList();
                            foreach (var Branch in Branches)
                            {
                                
                                List<int?> SentSessions = Db.SendReports.Where(p => p.ReportId == 2 && p.EmailId == Email.Id && p.BranchID == Branch.Id).Select(x => x.SessionNo).ToList();
                                var sessions = Db.tbl_casher_sessions.Where(p => p.DateTo != null && p.Branch_Id == Branch.Id).ToList().Where(p => SentSessions.Contains(p.No) == false).ToList();
                                foreach (var session in sessions)
                                {
                                    string rptPAth = GetDeletedSalesRpt(session);
                                    if (rptPAth != null)
                                    {
                                        string Body = $"تقرير مبيعات محذوفة وردية رقم {session.No} فرع {Branch.branch_name} للكاشير {session.tbl_users.user_name}  علي الماكينة {session.tbl_cashier_machines.Name}";
                                        SendReport(Email.Email, rptPAth, "تقرير مبيعات محذوفة وردية" + session.No, Body, 2, Email.Id, session.Branch_Id, session.No);
                                    }
                                    else
                                    {
                                       
                                        Db.SendReports.Add(new SendReport() { Id = Guid.NewGuid().ToString(), BranchID = Branch.Id, EmailId = Email.Id, LastSendDate = DateTime.Now, ReportId = 2, SessionNo = session.No });
                                        Db.SaveChanges();
                                    }
                                }
                            }
                        }
                        catch (Exception ex) { }
                    }
                    else if (i == 3)
                    {
                        try
                        {
                      
                            var Branches = Db.tbl_branches.Where(p => p.IsDeleted != true).Select(x => new { x.Id, x.branch_name }).ToList();
                            foreach (var Branch in Branches)
                            {
                               
                                List<int?> SentSessions = Db.SendReports.Where(p => p.ReportId == 3 && p.EmailId == Email.Id && p.BranchID == Branch.Id).Select(x => x.SessionNo).ToList();
                                var sessions = Db.tbl_casher_sessions.Where(p => p.DateTo != null && p.Branch_Id == Branch.Id).ToList().Where(p => SentSessions.Contains(p.No) == false).ToList();
                                foreach (var session in sessions)
                                {
                                    string rptPAth = getSessionReport(session.Id);
                                    if (rptPAth != null)
                                    {
                                        string Body = $"تقرير وردية رقم {session.No} فرع {Branch.branch_name} للكاشير {session.tbl_users.user_name}  علي الماكينة {session.tbl_cashier_machines.Name}";
                                        SendReport(Email.Email, rptPAth, "تقرير وردية فرع " + Branch.branch_name, Body, 3, Email.Id, Branch.Id, session.No);
                                    }
                                    else
                                    {
                                        
                                        Db.SendReports.Add(new SendReport() { Id = Guid.NewGuid().ToString(), BranchID = Branch.Id, EmailId = Email.Id, LastSendDate = DateTime.Now, ReportId = 3, SessionNo = session.No });
                                        Db.SaveChanges();
                                    }
                                }
                            }
                        }
                        catch (Exception ex) { }
                    }
                }
            }
        }

        public static string GetSalesRpt(tbl_casher_sessions Session)
        {
            string where = "";
            where = where + $" and Session_Id = '{Session.Id}' ";
            string Query = $@"SELECT  tbl_SaleBills.Date, tbl_SaleBills.Count, tbl_SaleBills.Client_Name, tbl_SaleBills.type, tbl_users.user_name, tbl_SaleBills.Total, tbl_SaleBills.DiscountValue, tbl_SaleBills.Service, tbl_SaleBills.VatValue, 
                         tbl_SaleBills.ChargingCost, tbl_SaleBills.FinalValue, tbl_SaleBills.Paid,
						 (CASE
                         WHEN tbl_SaleBills.is_refund=0 or tbl_SaleBills.is_refund is null  THEN N'بيع'  
                         ELSE N'مرتجع بيع' END) as billType,
						  tbl_SaleBills.is_refund, tbl_SaleBills.Rest, tbl_deliverymen.de_name, tbl_SaleBills.IsDeleted
                          FROM            tbl_SaleBills LEFT OUTER JOIN
                         tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id LEFT OUTER JOIN
                         tbl_deliverymen ON tbl_SaleBills.DeliveryManId = tbl_deliverymen.Id
                         WHERE        (tbl_SaleBills.IsDeleted <> 1 or tbl_SaleBills.IsDeleted is null ) {where}  ORDER BY Count ";
            //خلي التقرير ده يعرف المرتجع والغير ميبقاش سايح علي بعضه
            //    تمام ؟
            //واجمالياتهم
            string SumsaleBills = "0";
            var SumsaleBillsT = GetDataTable($@"SELECT        Sum(tbl_SaleBills.FinalValue) 
                                                 FROM            tbl_SaleBills LEFT OUTER JOIN
                                                                          tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id LEFT OUTER JOIN
                                                                          tbl_deliverymen ON tbl_SaleBills.DeliveryManId = tbl_deliverymen.Id
                                                 WHERE(tbl_SaleBills.IsDeleted <> 1 or tbl_SaleBills.IsDeleted is null) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 ");
            if (SumsaleBillsT.Rows.Count > 0)
            {
                if ( SumsaleBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumsaleBills = SumsaleBillsT.Rows[0][0].ToString();
                }
            }

            string SumRefundedBills = "0";
            var SumRefundedBillsT = GetDataTable($@"SELECT        Sum(tbl_SaleBills.FinalValue) 
                                                 FROM            tbl_SaleBills LEFT OUTER JOIN
                                                                          tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id LEFT OUTER JOIN
                                                                          tbl_deliverymen ON tbl_SaleBills.DeliveryManId = tbl_deliverymen.Id
                                                 WHERE(tbl_SaleBills.IsDeleted <> 1 or tbl_SaleBills.IsDeleted is null) and (tbl_SaleBills.is_refund=1 ) {where}  
                                                 "); ;

            if (SumRefundedBillsT.Rows.Count > 0)
            {
                if (SumRefundedBillsT.Rows[0][0].ToString().Trim() != "")
                {
                    SumRefundedBills = SumRefundedBillsT.Rows[0][0].ToString();
                }
            }

            string reportName = "SessionSalesbills_AR.rpt";
            string reportTitle = "تقرير فواتير البيع";
            Dictionary<string, object> pairs = new Dictionary<string, object>();
            pairs.Add("Casher", Session.tbl_users.user_name);
            pairs.Add("StartDate", Session.DateFrom.Value.ToString());
            pairs.Add("EndDate", Session.DateTo == null ?"": Session.DateTo.Value.ToString());
            pairs.Add("SumsaleBills", SumsaleBills);
            pairs.Add("SumRefundedBills", SumRefundedBills);
            pairs.Add("SalesBalance",decimal.Parse( SumsaleBills)-decimal.Parse( SumRefundedBills));
            pairs.Add("SessionNO", Session.No);
            pairs.Add("MachineId", Session.tbl_cashier_machines.Name);

            string reportPath = GetPdf(Query, reportName, reportTitle, pairs);
            return reportPath;
        }

        public static string GetDeletedSalesRpt(tbl_casher_sessions Session)
        {
            string where = "";
            where = where + $" and Session_Id = '{Session.Id}' ";
            string Query = $@"SELECT        tbl_SaleBills.Date, tbl_SaleBills.Count, tbl_SaleBills.Client_Name, tbl_SaleBills.type, tbl_users.user_name, tbl_SaleBills.Total, tbl_SaleBills.DiscountValue, tbl_SaleBills.Service, tbl_SaleBills.VatValue, 
                         tbl_SaleBills.ChargingCost, tbl_SaleBills.FinalValue, tbl_SaleBills.Paid,
						 (CASE
                         WHEN tbl_SaleBills.is_refund=0 or tbl_SaleBills.is_refund is null  THEN N'بيع'  
                         ELSE N'مرتجع بيع' END) as billType,
						  tbl_SaleBills.is_refund, tbl_SaleBills.Rest, tbl_deliverymen.de_name, tbl_SaleBills.IsDeleted
                          FROM            tbl_SaleBills LEFT OUTER JOIN
                         tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id LEFT OUTER JOIN
                         tbl_deliverymen ON tbl_SaleBills.DeliveryManId = tbl_deliverymen.Id
                         WHERE        (tbl_SaleBills.IsDeleted = 1 ) {where}  ORDER BY Count ";
            
           
            string SumsaleBills = "0";
            var SumsaleBillsT = GetDataTable($@"SELECT        Sum(tbl_SaleBills.FinalValue) 
                                                 FROM            tbl_SaleBills LEFT OUTER JOIN
                                                                          tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id LEFT OUTER JOIN
                                                                          tbl_deliverymen ON tbl_SaleBills.DeliveryManId = tbl_deliverymen.Id
                                                 WHERE(tbl_SaleBills.IsDeleted = 1 ) and (tbl_SaleBills.is_refund = 0 or tbl_SaleBills.is_refund is null) {where}  
                                                 ");
            if (SumsaleBillsT.Rows.Count > 0)
            {
                SumsaleBills = SumsaleBillsT.Rows[0][0].ToString();
            }

            string SumRefundedBills = "0";
            var SumRefundedBillsT = GetDataTable($@"SELECT        Sum(tbl_SaleBills.FinalValue) 
                                                 FROM            tbl_SaleBills LEFT OUTER JOIN
                                                                          tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id LEFT OUTER JOIN
                                                                          tbl_deliverymen ON tbl_SaleBills.DeliveryManId = tbl_deliverymen.Id
                                                 WHERE(tbl_SaleBills.IsDeleted = 1 ) and (tbl_SaleBills.is_refund=1 ) {where}  
                                                 "); ;

            if (SumRefundedBillsT.Rows.Count > 0)
            {
                SumRefundedBills = SumRefundedBillsT.Rows[0][0].ToString();
            }

            string reportName = "SessionDeletedSalesbills.rpt";
            string reportTitle = "تقرير فواتير البيع المحذوفة";
            Dictionary<string, object> pairs = new Dictionary<string, object>();
            pairs.Add("Casher", "");
            pairs.Add("StartDate", Session.DateFrom.Value.ToString());
            pairs.Add("EndDate", Session.DateTo == null ? "" : Session.DateTo.Value.ToString());
            //pairs.Add("StartDate", startDate.ToString());
            //pairs.Add("EndDate", DateTime.Now.ToString());
            pairs.Add("SumsaleBills", SumsaleBills);
            pairs.Add("SumRefundedBills", SumRefundedBills);
            pairs.Add("SalesBalance", decimal.Parse(SumsaleBills==""?"0": SumsaleBills) - decimal.Parse(SumRefundedBills == "" ? "0" : SumRefundedBills));
            pairs.Add("SessionNO", Session.No);
            pairs.Add("MachineId", Session.tbl_cashier_machines.Name);

            string reportPath = GetPdf(Query, reportName, reportTitle, pairs);
            return reportPath;
        }

        public   string getSessionReport(string SessionID)
        {
            string Query = $@"declare @SessionId nvarchar(50) = '{SessionID}'

                             select ROW_NUMBER() OVER(ORDER BY Date ASC) AS Row#,Date,Serial,Discription,Person as Side ,
                             CASE WHEN Type = 1 THEN Paid     ELSE 0 END as Creditor, CASE WHEN Type = 0 THEN Paid     ELSE 0 END as Depitor
                             from
                             (SELECT Date, count 'Serial', N'فاتورة بيع ' as Discription, Client_Name as Person, FinalValue, Paid, 1 as 'Type'
                             FROM  tbl_SaleBills where Session_Id = @SessionId and(is_refund is null or is_refund = 0) and(IsDeleted = 0 or IsDeleted is null)
                             
                             UNION
                             
                             SELECT Date, count 'Serial', N' مرتجع فاتورة بيع ' as Discription, Client_Name as Person, FinalValue, Paid, 0 as 'Type'
                             FROM  tbl_SaleBills where Session_Id = @SessionId and(is_refund = 1) and(IsDeleted = 0 or IsDeleted is null)
                             
                             Union
                             SELECT     dbo.tbl_purchase_bills.Date, dbo.tbl_purchase_bills.No as Serial, N'فاتورة شراء' AS Discription, dbo.tbl_clients.client_name as Person,
                             dbo.tbl_purchase_bills.FinalValue, dbo.tbl_purchase_bills.Paid,
                             0 AS Type
                             FROM            dbo.tbl_purchase_bills INNER JOIN
                                         dbo.tbl_clients ON dbo.tbl_purchase_bills.Client_Id = dbo.tbl_clients.Id
                             WHERE     Session_Id = @SessionId  and(dbo.tbl_purchase_bills.IsDeleted = 0 OR
                                         dbo.tbl_purchase_bills.IsDeleted IS NULL) AND(dbo.tbl_purchase_bills.Is_Refund = 0 OR
                                         dbo.tbl_purchase_bills.Is_Refund IS NULL)
                             
                             
                                         Union
                             
                             
                                         SELECT       dbo.tbl_purchase_bills.Date, dbo.tbl_purchase_bills.No as Serial, N'مرتجع فاتورة شراء' AS Discription, dbo.tbl_clients.client_name as Person,
                             dbo.tbl_purchase_bills.FinalValue, dbo.tbl_purchase_bills.Paid,
                             0 AS Type
                             FROM            dbo.tbl_purchase_bills INNER JOIN
                                         dbo.tbl_clients ON dbo.tbl_purchase_bills.Client_Id = dbo.tbl_clients.Id
                             WHERE      Session_Id = @SessionId and(dbo.tbl_purchase_bills.IsDeleted = 0 OR
                                         dbo.tbl_purchase_bills.IsDeleted IS NULL) AND(dbo.tbl_purchase_bills.Is_Refund = 1)
                             
                                         Union
                             
                                         SELECT        Date, No AS Serial, N'سحب من الخزينة' AS Discription, Side AS Person, Value, Value AS Paid, Is_In AS Type
                             FROM            dbo.tbl_box_inout
                             WHERE(Is_In = 0) AND(IsDeleted IS NULL OR
                                             IsDeleted = 0) AND(Session_Id = @SessionID)
                             
                                             Union
                             
                                             SELECT        Date, No AS Serial, N'ايداع الي الخزينة' AS Discription, Side AS Person, Value, Value AS Paid, Is_In AS Type
                             FROM            dbo.tbl_box_inout
                             WHERE(Is_In = 1) AND(IsDeleted IS NULL OR
                                             IsDeleted = 0) AND(Session_Id = @sessionID)
                             
                                             Union
                             
                                             SELECT        Date_Time AS Date, No AS Serial, N'مصروفات نثرية' AS Discription, Name AS Person, Value, Value AS Paid, 0 as Type
                             FROM            dbo.tbl_expences
                             WHERE(IsDeleted = 0 OR IsDeleted IS NULL) and(Session_Id = @SessionID)
                             Union
                             SELECT        dbo.tbl_client_payments.Date_Time AS Date, dbo.tbl_client_payments.No AS Serial, N'سداد عميل' AS Discription, dbo.tbl_clients.client_name AS Person, dbo.tbl_client_payments.RecievedFrom,
                                             dbo.tbl_client_payments.RecievedFrom AS Paid, 1 AS Type
                             FROM            dbo.tbl_client_payments INNER JOIN
                                             dbo.tbl_clients ON dbo.tbl_client_payments.Client_Id = dbo.tbl_clients.Id
                             WHERE(dbo.tbl_clients.Is_customer = 1) AND(dbo.tbl_client_payments.IsDeleted = 0 OR
                                             dbo.tbl_client_payments.IsDeleted IS NULL) And(dbo.tbl_client_payments.Session_Id = @SessionID)
                             
                             
                                             Union
                             
                                             SELECT        dbo.tbl_client_payments.Date_Time AS Date, dbo.tbl_client_payments.No AS Serial, N'سداد مورد' AS Discription, dbo.tbl_clients.client_name AS Person, dbo.tbl_client_payments.Paidto,
                                             dbo.tbl_client_payments.Paidto AS Paid, 0 AS Type
                             FROM            dbo.tbl_client_payments INNER JOIN
                                             dbo.tbl_clients ON dbo.tbl_client_payments.Client_Id = dbo.tbl_clients.Id
                             WHERE(dbo.tbl_clients.Is_vendor = 1) AND(dbo.tbl_client_payments.IsDeleted = 0 OR
                                             dbo.tbl_client_payments.IsDeleted IS NULL) And(dbo.tbl_client_payments.Session_Id = @SessionID)
                             
                                             Union
                             
                                             SELECT        dbo.tbl_employee_advences.Date, dbo.tbl_employee_advences.No AS Serial, N'سلفة لموظف' AS Discription, dbo.tbl_employees.EmpName AS Person, dbo.tbl_employee_advences.Value AS FinalValue,
                                             dbo.tbl_employee_advences.Value AS Paid, 0 AS Type
                             FROM            dbo.tbl_employee_advences INNER JOIN
                                             dbo.tbl_employees ON dbo.tbl_employee_advences.EmployeeId = dbo.tbl_employees.ID
                             WHERE(dbo.tbl_employee_advences.IsDeleted = 0 OR  dbo.tbl_employee_advences.IsDeleted IS NULL) AND(dbo.tbl_employee_advences.SessionId = @SessionID)
                             
                             Union
                             SELECT        dbo.tbl_employees_payments.Date, dbo.tbl_employees_payments.No AS Serial, N'سداد الموظف لسلفة' AS Description, dbo.tbl_employees.EmpName AS Person,
                                                 dbo.tbl_employees_payments.Value AS Final, dbo.tbl_employees_payments.Value AS Paid, 1 AS Type
                             FROM            dbo.tbl_employees_payments INNER JOIN
                                                 dbo.tbl_employees ON dbo.tbl_employees_payments.EmployeeId = dbo.tbl_employees.ID
                             WHERE(dbo.tbl_employees_payments.IsDeleted = 0 OR
                                                 dbo.tbl_employees_payments.IsDeleted IS NULL) AND(dbo.tbl_employees_payments.SessionId = @SessionID)
                             
                                                 Union
                             
                                                 SELECT        dbo.tbl_salary.ReceveDate AS Date, dbo.tbl_salary.No AS Serial, N'تسليم راتب لموظف' AS Description, dbo.tbl_employees.EmpName AS Person, dbo.tbl_salary.ReceveValue AS FinalValue, dbo.tbl_salary.ReceveValue AS Paid,
                                                 0 AS Type
                             FROM            dbo.tbl_salary INNER JOIN
                                                 dbo.tbl_employees ON dbo.tbl_salary.EmployeeId = dbo.tbl_employees.ID
                             WHERE(dbo.tbl_salary.SessionId = @SessionID))x";

            var Session = Db.tbl_casher_sessions.FirstOrDefault(p => p.Id == SessionID);
            string reportName = "SessionRPT.rpt";
            string reportTitle = "تقرير حركة يومية  ";
            Dictionary<string, object> pairs = new Dictionary<string, object>();
            pairs.Add("Casher",Session.tbl_users.user_name );
            pairs.Add("Machine", Session.tbl_cashier_machines.Name);
            pairs.Add("SessionNo", Session.No);
            pairs.Add("PreBalance", Session.PreBalance);
            pairs.Add("FinalBalance", Session.FinalBalance==null?0:Session.FinalBalance);
            pairs.Add("StartDate", Session.DateFrom.Value.ToString("yyyy-MM-dd hh:mm tt"));
            pairs.Add("EndDate", Session.DateTo==null?"لم تنته بعد":Session.DateTo.Value.ToString("yyyy-MM-dd hh:mm tt"));

            string reportPath = GetPdf(Query, reportName, reportTitle, pairs);
            return reportPath;
        }


        public  void  SendReport(string To,string PdfPath,string Title ,string Body,int ReportId,int EmailId,int?BranchID=null,int?SessionNo=null)
        {
           
            if (Db.SendReports.Any(p=>p.ReportId==ReportId &&p.EmailId==EmailId &&p.BranchID==BranchID&&p.SessionNo==SessionNo))
            {
                return;
            }
             
            string From = "zrestaurant.zahranit@gmail.com";
            string Password = "Mm.1478963";
      
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(From);
            mail.To.Add(To);
            mail.Subject = Title;
          
            mail.Body = Body;
            System.Net.Mail.Attachment attachment;
            attachment = new System.Net.Mail.Attachment(PdfPath);
            mail.Attachments.Add(attachment);
            ///-------------------------------------------------------------------------//
            SmtpClient smtpMail = new SmtpClient();
            smtpMail.EnableSsl = false;
            smtpMail.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpMail.Host = "smtp.gmail.com";
            smtpMail.Port = 587;

            smtpMail.EnableSsl = true;
            smtpMail.UseDefaultCredentials = false;
            smtpMail.Credentials = new NetworkCredential(From, Password);
            ///-------------------------------------------------------------------------//
            smtpMail.Send(mail);
            try
            {
                // Check if file exists with its full path    
                if (File.Exists(PdfPath))
                {
                    // If file found, delete it    
                    File.Delete(PdfPath);
                }
            }
            catch (IOException ioExp) {}
            
            Db.SendReports.Add(new SendReport
            {
                Id = Guid.NewGuid().ToString(),
                EmailId = EmailId,
                ReportId = ReportId,
                LastSendDate = DateTime.Now,
                BranchID= BranchID,
                SessionNo= SessionNo
            });
            Db.SaveChanges();
        }

       private static DataTable GetDataTable(string SQL)
        {

            DataTable dt = new DataTable();
            //using (SqlConnection Conn = new SqlConnection(@"Server=.\DCO;Database=Restaurant;Trusted_Connection=True;"))
            using (SqlConnection Conn = new SqlConnection(Program.CS))
            {
                if (Conn.State != ConnectionState.Open)
                    Conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(SQL, Conn))
                {
                    // Dim da As New SqlDataAdapter(New SqlCommand(SQL, Conn))
                    // da.SelectCommand = New SqlCommand(SQL, Conn)
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static string GetPdf( string query, string ReportName, string Title, Dictionary<string, object> Controls, DataTable[] DTSubReport = null)
        {
            string  path = Directory.GetCurrentDirectory() + "/rpt/";
            var dtCompany = GetDataTable("select top 1 * from tbl_company");
            string companyName = dtCompany.Rows[0]["branch_name"].ToString();
            string mobile = dtCompany.Rows[0]["branch_phone"].ToString() + " - " + dtCompany.Rows[0]["branch_mobile"].ToString();
            string LogoUrl = dtCompany.Rows[0]["LogoUrl"].ToString();
            string HeaderSlideUrl = dtCompany.Rows[0]["HeaderSlideUrl"].ToString();

            var dtBranch = GetDataTable($"select top 1 * from tbl_branches where Id={Program.currentBranch.Id }");
            string BranchMobile = dtBranch.Rows[0]["branch_phone"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile"].ToString();
            string branch_address = dtBranch.Rows[0]["branch_address"].ToString();
            string Date = DateTime.Now.ToLongDateString();
            var dtUser = GetDataTable($"select top 1 * from tbl_users where Id='{Program.Casher_Id }'");
            string UserName = dtUser.Rows[0]["user_username"].ToString();

            Calendar umAlQura = new UmAlQuraCalendar();

            try
            {
                DataTable DTReport = GetDataTable(query);
                if (DTReport.Rows.Count == 0)
                {
                    return null;
                }
                ReportDocument RepDoc = new ReportDocument();
                RepDoc.Load(path + ReportName);
           
                RepDoc.SetDataSource(DTReport);

                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile);
                RepDoc.SetParameterValue("CompanyAddress", branch_address);
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", Title);
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);

                var xx = RepDoc.ParameterFields[2].Name;
                if (Controls != null)
                {
                    foreach (var item in Controls)
                    {
                        try
                        {
                            RepDoc.SetParameterValue(item.Key, item.Value==null?"":item.Value);
                        }
                        catch(Exception ex)
                        {

                        }
                    }
                }

                string[] Drivers = Environment.GetLogicalDrives();
                string Path = Drivers[0] + "Z Restaurant PDF Reports";
                if (!File.Exists(Path))
                {
                    Directory.CreateDirectory(Path);

                }
                string rptpath = Path + "/" + DateTime.Now.ToString("yyyy-MM-dd") + "_"+Guid.NewGuid().ToString().Substring(0,6)+"_" + ReportName.Split('.')[0] + ".pdf";
                RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, rptpath);
              
                return rptpath;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
