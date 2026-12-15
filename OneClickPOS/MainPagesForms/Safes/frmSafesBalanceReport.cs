using Extension;
using Smart_Cashier.Administration;
using Smart_Cashier.Data.ImportantFunctions;
using SmartCasherData.Model;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Smart_Cashier.Safes
{
    public partial class frmSafesBalanceReport : Form
    {
        Entities db = new Entities(Program.Con);
        Functions d = new Functions();
        SessionsBusiness f = new SessionsBusiness();
        Smart_Cashier_Business.Business.SessionBusiness B = new Smart_Cashier_Business.Business.SessionBusiness(Program.Con);
        string sessionId = null;
        DataTable data = null;

        public frmSafesBalanceReport(string sessionId = null)
        {
            InitializeComponent();
            Functions.changeThemeColor(this);
            Functions.changeThemeColor(panel2);

            dtpFrom.Value = DateTime.Now;
            dtpTo.Value = DateTime.Now;

            if (sessionId == null)
            {
                this.sessionId = Program.Session_Id;
               
            }
            else
            {
                this.sessionId = sessionId;
            }
            ShowData();
        }

        public class SessionBillSummaryDto
        {
            public decimal? PaidVisa { get; set; }
            public decimal? PaidCash { get; set; }
            public decimal? PaidBankTransfer { get; set; }
            public decimal? PaidVisaPurchases { get; set; }
            public decimal? RefundSales { get; set; }
            public decimal? RefundSalesVisa { get; set; }
            public decimal? Discounts { get; set; }
        }

        public class FixingDto
        {
            public decimal TotalFixing { get; set; }
        }

        public DataTable getSessionDetails(string SessionId)
        {
            
            string Query = $@"
DECLARE @SessionId NVARCHAR(50) = NULL; -- اختياري
DECLARE @FromDate DATE = '{dtpFrom.Value.Date.ToString("yyyy-MM-dd")}';
DECLARE @ToDate   DATE = '{dtpTo.Value.Date.AddDays(1).ToString("yyyy-MM-dd")}';

DECLARE @cols NVARCHAR(MAX), @sql NVARCHAR(MAX);

-- أسماء الخزن كأعمدة Pivot
SELECT @cols = STUFF(( 
    SELECT DISTINCT 
           ',' + 'ISNULL(CAST(' + QUOTENAME(s.Name) + ' AS FLOAT),0) AS ' + QUOTENAME(s.Name)
    FROM tbl_money_safe_trxs m
    INNER JOIN tbl_money_safes s ON s.Id = m.SafeId
    WHERE (@SessionId IS NULL OR m.SessionId = @SessionId)
      AND (@FromDate IS NULL OR CAST(m.Date AS DATE) >= @FromDate)
      AND (@ToDate IS NULL OR CAST(m.Date AS DATE) <= @ToDate)
    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '');

-- الاستعلام الرئيسي
SET @sql = N'
;WITH cte AS
(
    SELECT 
        ROW_NUMBER() OVER(ORDER BY Date ASC, Periority DESC, Type DESC, Paid) AS Row#,
        Date,
        Serial,
        Discription,
        Person AS Side,
        CAST(Final AS FLOAT) AS Final,
        CAST(CASE WHEN Type = 1 THEN Paid ELSE 0 END AS FLOAT) AS Depitor,
        CAST(CASE WHEN Type = 0 THEN Paid ELSE 0 END AS FLOAT) AS Creditor,
        IsVisa,
        IsVisaAndCash,
        IsBankTransfer,
        Periority,
        CASE WHEN Type = 0 THEN Paid ELSE -Paid END AS Paid
    FROM
    (
        SELECT      tbl_bills.Id,   tbl_bills.bill_date AS Date, 
                              CASE when 0 = 0 then tbl_bills.BillCount
                              when 0 = 1 then tbl_bills.BillYearCount
                              when 0 = 2 then tbl_bills.Bill_CountPerSession
                              ElSE tbl_bills.BillCount END
                              AS Serial, N''فاتورة بيع'' AS Discription, tbl_bills.bill_final AS Final,
                             tbl_bills.bill_paid AS Paid, 1 AS Type, tbl_clients.client_name AS Person, IsVisa, IsVisaAndCash ,IsBankTransfer, 1 AS Periority 
                              FROM            tbl_bills LEFT OUTER JOIN
                              tbl_clients ON tbl_bills.bill_ClientId = tbl_clients.Id
							  where  CAST(tbl_bills.bill_date AS DATE) >= @FromDate
                            AND CAST(tbl_bills.bill_date AS DATE) <= @ToDate
                            AND (@SessionId IS NULL OR tbl_bills.Session_Id = @SessionId) and(bill_type_Id=''2'') and (tbl_bills.IsDeleted = 0 or tbl_bills.IsDeleted is null)
                             
                             UNION
                             
                             SELECT      tbl_bills.Id,   tbl_bills.bill_date AS Date, 
                              CASE when 0 = 0 then tbl_bills.BillCount
                              when 0 = 1 then tbl_bills.BillYearCount
                              when 0 = 2 then tbl_bills.Bill_CountPerSession
                              ElSE tbl_bills.BillCount END
                              AS Serial, N''فاتورة مرتجع بيع'' AS Discription,
							  tbl_bills.bill_final AS Final, tbl_bills.bill_paid AS Paid, 0 AS Type, tbl_clients.client_name AS Person, IsVisa, IsVisaAndCash ,IsBankTransfer, 1 AS Periority 
                              FROM            tbl_bills LEFT OUTER JOIN
                              tbl_clients ON tbl_bills.bill_ClientId = tbl_clients.Id
							  where  CAST(tbl_bills.bill_date AS DATE) >= @FromDate
                            AND CAST(tbl_bills.bill_date AS DATE) <= @ToDate
                            AND (@SessionId IS NULL OR tbl_bills.Session_Id = @SessionId) and(bill_type_Id=''4'') and (tbl_bills.IsDeleted = 0 or tbl_bills.IsDeleted is null)
                             
                             Union
                              SELECT       tbl_bills.Id,  tbl_bills.bill_date AS Date,
                              CASE when 0 = 0 then tbl_bills.BillCount
                              when 0 = 1 then tbl_bills.BillYearCount
                              when 0 = 2 then tbl_bills.Bill_CountPerSession
                              ElSE tbl_bills.BillCount END
                              AS Serial, N''فاتورة شراء'' AS Discription,
							  tbl_bills.bill_final AS Final, tbl_bills.bill_paid AS Paid, 0 AS Type, tbl_clients.client_name AS Person, IsVisa, IsVisaAndCash ,IsBankTransfer, 1 AS Periority 
                              FROM            tbl_bills LEFT OUTER JOIN
                              tbl_clients ON tbl_bills.bill_ClientId = tbl_clients.Id
							  where  CAST(tbl_bills.bill_date AS DATE) >= @FromDate
                            AND CAST(tbl_bills.bill_date AS DATE) <= @ToDate
                            AND (@SessionId IS NULL OR tbl_bills.Session_Id = @SessionId) and(bill_type_Id=''1'')  and (tbl_bills.IsDeleted = 0 or tbl_bills.IsDeleted is null)
                             
                            Union
                             
                            SELECT        tbl_bills.Id, tbl_bills.bill_date AS Date, 
                              CASE when 0 = 0 then tbl_bills.BillCount
                              when 0 = 1 then tbl_bills.BillYearCount
                              when 0 = 2 then tbl_bills.Bill_CountPerSession
                              ElSE tbl_bills.BillCount END
                              AS Serial, N''مرتجع شراء'' AS Discription,
							  tbl_bills.bill_final AS Final, tbl_bills.bill_paid AS Paid, 1 AS Type, tbl_clients.client_name AS Person, IsVisa, IsVisaAndCash ,IsBankTransfer, 1 AS Periority 
                              FROM            tbl_bills LEFT OUTER JOIN
                              tbl_clients ON tbl_bills.bill_ClientId = tbl_clients.Id
							  where  CAST(tbl_bills.bill_date AS DATE) >= @FromDate
                            AND CAST(tbl_bills.bill_date AS DATE) <= @ToDate
                            AND (@SessionId IS NULL OR tbl_bills.Session_Id = @SessionId) and(bill_type_Id=''3'') and (tbl_bills.IsDeleted = 0 or tbl_bills.IsDeleted is null)
                             
                            Union
                         
                             
                             SELECT      Id , Date, No AS Serial, N''سحب من الخزينة'' AS Discription, Value, Value AS Paid, Is_In AS Type, Side AS Person, 0 as IsVisa, 0 as IsVisaAndCash , 0 as IsBankTransfer, 1 AS Periority 
                             FROM                         tbl_box_inout WHERE        (Is_In = 0) AND (IsDeleted IS NULL OR  IsDeleted = 0) 
							  AND  CAST(Date AS DATE) >= @FromDate
                            AND CAST(Date AS DATE) <= @ToDate
                            AND (@SessionId IS NULL OR Session_Id = @SessionId) AND (SafeTrxID is null)
                                                          
                             Union
                                                          
                             SELECT      Id , Date, No AS Serial, N''ايداع الي الخزينة'' AS Discription, Value, Value AS Paid, Is_In AS Type ,Side AS Person, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM            dbo.tbl_box_inout
                             WHERE (Is_In = 1) AND (IsDeleted IS NULL OR  IsDeleted = 0)  
							  AND  CAST(Date AS DATE) >= @FromDate
                              AND CAST(Date AS DATE) <= @ToDate
                              AND (@SessionId IS NULL OR Session_Id = @SessionId)  AND (SafeTrxID is null)                           
                             Union all  
                             							                          
                             SELECT     Id,   Date_Time AS Date, No AS Serial, N''المصروفات النثرية'' AS Discription, Value, Value AS Paid, 0 AS Type, Name AS Person, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM            tbl_expences
                             WHERE         (IsDeleted IS NULL OR   IsDeleted = 0) 
							  AND CAST(Date_Time AS DATE) >= @FromDate
                              AND CAST(Date_Time AS DATE) <= @ToDate
                              AND (@SessionId IS NULL OR Session_Id = @SessionId)

                             Union all 

                             select    tbl_client_payments.Id, tbl_client_payments.Date_Time AS Date, tbl_client_payments.No AS Serial, N''سداد عميل ('' + Notes + '')'' AS Discription,
							 (tbl_client_payments.RecievedFrom-tbl_client_payments.Paidto) as total, (tbl_client_payments.RecievedFrom-tbl_client_payments.Paidto) as Paid, 
                             1 AS Type , tbl_clients.client_name AS Person, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM            tbl_client_payments INNER JOIN
                             tbl_clients ON tbl_client_payments.Client_Id = tbl_clients.Id
                             WHERE  (tbl_clients.Is_customer = 1 and tbl_clients.Is_vendor = 0) and  (tbl_client_payments.RecievedFrom>0 or tbl_client_payments.Paidto>0 )  and    (tbl_client_payments.Is_Cash = 1) 
							 AND  CAST(tbl_client_payments.Date_Time AS DATE) >= @FromDate
                             AND CAST(tbl_client_payments.Date_Time AS DATE) <= @ToDate
                             AND (@SessionId IS NULL OR tbl_client_payments.Session_Id = @SessionId)
                             AND (tbl_client_payments.IsDeleted IS NULL OR tbl_client_payments.IsDeleted=0)
                             
                             union all
							 
                             select   InstallmentPayments.Id, CollectingDate AS Date, InstallmentPayments.No AS Serial, N''تحصيل قسط'' AS Discription,
							 (InstallmentPayments.Value) as total, (InstallmentPayments.CollectedValue
							 ) as Paid, 
                             1 AS Type , tbl_clients.client_name AS Person, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM            InstallmentPayments INNER JOIN
                             tbl_clients ON InstallmentPayments.ClientId = tbl_clients.Id
                             WHERE    (InstallmentPayments.SessionId is not null) 
							 AND CAST(CollectingDate AS DATE) >= @FromDate
                             AND CAST(CollectingDate AS DATE) <= @ToDate
                             AND (@SessionId IS NULL OR InstallmentPayments.SessionId = @SessionId)  
                             AND (InstallmentPayments.IsDeleted is NUll or InstallmentPayments.IsDeleted=0)

                             Union
                             
                             SELECT tbl_client_payments.Id,  dbo.tbl_client_payments.Date_Time AS Date, dbo.tbl_client_payments.No AS Serial, N''سداد مورد ('' + Notes + '')'' AS Discription,						   
                                     (tbl_client_payments.Paidto-tbl_client_payments.RecievedFrom) as total, (tbl_client_payments.Paidto-tbl_client_payments.RecievedFrom) as Paid,
									  0 AS Type,dbo.tbl_clients.client_name AS Person, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM     dbo.tbl_client_payments INNER JOIN
                                      dbo.tbl_clients ON dbo.tbl_client_payments.Client_Id = dbo.tbl_clients.Id
                             WHERE   (tbl_clients.Is_vendor = 1 and tbl_clients.Is_customer = 0) and (tbl_client_payments.Paidto>0 or tbl_client_payments.RecievedFrom>0) and (tbl_client_payments.Is_Cash = 1)
							          AND  CAST(tbl_client_payments.Date_Time AS DATE) >= @FromDate
                                      AND CAST(tbl_client_payments.Date_Time AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR tbl_client_payments.Session_Id = @SessionId)
                                      AND (tbl_client_payments.IsDeleted IS NULL OR tbl_client_payments.IsDeleted=0)

                            Union
                             
                             SELECT  tbl_client_payments.Id, dbo.tbl_client_payments.Date_Time AS Date, dbo.tbl_client_payments.No AS Serial, case when dbo.tbl_client_payments.RecievedFrom > 0 then N''سداد عميل ('' + Notes + '')'' else N''سداد مورد ('' + Notes + '')'' end AS Discription,						   
                                     ABS(tbl_client_payments.RecievedFrom-tbl_client_payments.Paidto) as total, ABS(tbl_client_payments.RecievedFrom-tbl_client_payments.Paidto) as Paid,
									  case when dbo.tbl_client_payments.RecievedFrom > 0 then 1 else 0 end AS Type,dbo.tbl_clients.client_name AS Person, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM     dbo.tbl_client_payments INNER JOIN
                                      dbo.tbl_clients ON dbo.tbl_client_payments.Client_Id = dbo.tbl_clients.Id
                             WHERE   (tbl_clients.Is_vendor = 1 and tbl_clients.Is_customer = 1) and (tbl_client_payments.Paidto>0 or tbl_client_payments.RecievedFrom>0) and (tbl_client_payments.Is_Cash = 1)
							          AND  CAST(tbl_client_payments.Date_Time AS DATE) >= @FromDate
                                      AND CAST(tbl_client_payments.Date_Time AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR tbl_client_payments.Session_Id = @SessionId)
                                      AND (tbl_client_payments.IsDeleted IS NULL OR tbl_client_payments.IsDeleted=0)
 
                             Union
                             
                             SELECT   tbl_employee_advences.ID, dbo.tbl_employee_advences.Date, dbo.tbl_employee_advences.No AS Serial, N''سلفة لموظف'' AS Discription, dbo.tbl_employee_advences.Value AS FinalValue,
                                       dbo.tbl_employee_advences.Value AS Paid, 0 AS Type, dbo.tbl_employees.EmpName AS Person, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM      dbo.tbl_employee_advences INNER JOIN
                                       dbo.tbl_employees ON dbo.tbl_employee_advences.EmployeeId = dbo.tbl_employees.ID
                             WHERE(dbo.tbl_employee_advences.IsDeleted = 0 OR  dbo.tbl_employee_advences.IsDeleted IS NULL)
							          AND  CAST(dbo.tbl_employee_advences.Date AS DATE) >= @FromDate
                                      AND CAST(dbo.tbl_employee_advences.Date AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR dbo.tbl_employee_advences.SessionId = @SessionId) 
                             
                             Union

                             SELECT       tbl_employees_payments.id,   dbo.tbl_employees_payments.Date, dbo.tbl_employees_payments.No AS Serial,case when tbl_employees_payments.IsCustodyReceive = 1 then N''سداد الموظف لعهدة'' else N''سداد الموظف لسلفة'' end AS Description,
                                             dbo.tbl_employees_payments.Value AS Final, dbo.tbl_employees_payments.Value AS Paid, 1 AS Type,dbo.tbl_employees.EmpName AS Person, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM            dbo.tbl_employees_payments INNER JOIN
                                             dbo.tbl_employees ON dbo.tbl_employees_payments.EmployeeId = dbo.tbl_employees.ID
                             WHERE (dbo.tbl_employees_payments.IsDeleted = 0 OR dbo.tbl_employees_payments.IsDeleted IS NULL) 
						           	 AND CAST(dbo.tbl_employees_payments.Date AS DATE) >= @FromDate
                                      AND CAST(dbo.tbl_employees_payments.Date AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR dbo.tbl_employees_payments.SessionId = @SessionId) 
                             
                             Union
                             
                             SELECT      tbl_given_salaries.Id,  dbo.tbl_given_salaries.Date AS Date, dbo.tbl_given_salaries.No AS Serial, N''تسليم راتب لموظف'' AS Description, dbo.tbl_given_salaries.Value AS FinalValue, dbo.tbl_given_salaries.Value AS Paid,
                             0 AS Type , dbo.tbl_employees.EmpName AS Person, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM            dbo.tbl_given_salaries INNER JOIN
                                                 dbo.tbl_employees ON dbo.tbl_given_salaries.EmployeeId = dbo.tbl_employees.ID
                             WHERE  CAST(dbo.tbl_given_salaries.Date AS DATE) >= @FromDate
                                      AND CAST(dbo.tbl_given_salaries.Date AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR dbo.tbl_given_salaries.SessionId = @SessionId)  and (dbo.tbl_given_salaries.IsDeleted = 0 OR dbo.tbl_given_salaries.IsDeleted IS NULL)
							 
							  Union

							 SELECT     tbl_Rentals.Id,   tbl_Rentals.StartDate AS Date , tbl_Rentals.No AS Serial, N''ايجار'' AS Discription, 
                             tbl_Rentals.Total AS Final, tbl_Rentals.PrePaid AS Paid , 1 AS Type ,tbl_clients.client_name, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM          tbl_Rentals INNER JOIN
                             tbl_clients ON tbl_Rentals.ClientId = tbl_clients.Id
							  where  CAST(tbl_Rentals.StartDate AS DATE) >= @FromDate
                                      AND CAST(tbl_Rentals.StartDate AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR tbl_Rentals.SessionId = @SessionId) and (dbo.tbl_Rentals.IsDeleted = 0 OR dbo.tbl_Rentals.IsDeleted IS NULL)
                                

							 Union

                            SELECT     tbl_Rentals.Id,   tbl_Rentals.StartDate AS Date , tbl_Rentals.No AS Serial, N''استلام تأمين من العميل'' AS Discription, 
                             tbl_Rentals.InsuranceAmount AS Final,  ISNULL(tbl_Rentals.InsuranceAmountPaid, 0) AS Paid , 1 AS Type ,tbl_clients.client_name, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM          tbl_Rentals INNER JOIN
                             tbl_clients ON tbl_Rentals.ClientId = tbl_clients.Id
							  where CAST(tbl_Rentals.StartDate AS DATE) >= @FromDate
                                      AND CAST(tbl_Rentals.StartDate AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR tbl_Rentals.SessionId = @SessionId) and (dbo.tbl_Rentals.IsDeleted = 0 OR dbo.tbl_Rentals.IsDeleted IS NULL)

                                

							 Union

                             SELECT     FixingRecieved.Id,   FixingRecieved.Date AS Date , FixingRecieved.No AS Serial, N''مقدم صيانة'' AS Discription, 
                             ISNULL(FixingRecieved.Paid,0) AS Final, ISNULL(FixingRecieved.Paid,0) AS Paid , 1 AS Type ,tbl_clients.client_name, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM          FixingRecieved  INNER JOIN
                             tbl_clients ON FixingRecieved.CustomerId = tbl_clients.Id
							  where CAST(FixingRecieved.Date AS DATE) >= @FromDate
                                      AND CAST(FixingRecieved.Date AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR  FixingRecieved.Session_Id = @SessionId)  and (dbo.FixingRecieved.IsDeleted = 0 OR dbo.FixingRecieved.IsDeleted IS NULL)

                             Union

							 SELECT     Fixing.Id,   Fixing.Date AS Date , Fixing.No AS Serial, N''تصليح'' AS Discription, 
                             Fixing.Cost AS Final, Fixing.Cost AS Paid , 1 AS Type ,tbl_clients.client_name, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 1 AS Periority 
                             FROM          Fixing INNER JOIN
                             FixingRecieved ON Fixing.FixingReceived_Id = FixingRecieved.Id INNER JOIN
                             tbl_clients ON FixingRecieved.CustomerId = tbl_clients.Id
							  where   CAST(Fixing.Date AS DATE) >= @FromDate
                                      AND CAST(Fixing.Date AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR  Fixing.Session_Id = @SessionId)  and (dbo.Fixing.IsDeleted = 0 OR dbo.Fixing.IsDeleted IS NULL) and IsDone = 1
                                

                             Union 

                            SELECT     tbl_money_safe_trxs.Id,   tbl_money_safe_trxs.Date AS Date , tbl_money_safe_trxs.No AS Serial, N''سحب من الوردية للخزينة'' AS Discription, 
                             tbl_money_safe_trxs.MoneyIn AS Final, tbl_money_safe_trxs.MoneyIn AS Paid , 0 AS Type , tbl_money_safes.Name as client_name, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 0 AS Periority 
                             FROM          tbl_money_safe_trxs INNER JOIN
                             tbl_safe_constraints ON tbl_money_safe_trxs.ConstraintId = tbl_safe_constraints.Id INNER JOIN
                             tbl_money_safes ON tbl_money_safe_trxs.SafeId = tbl_money_safes.Id
							  where (tbl_money_safe_trxs.IsDeleted = 0 OR tbl_money_safe_trxs.IsDeleted IS NULL) and ( ConstraintId = 1 or  ConstraintId = 3 or  ConstraintId = 4 ) 
							  and CAST(tbl_money_safe_trxs.Date AS DATE) >= @FromDate
                                      AND CAST(tbl_money_safe_trxs.Date AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR tbl_money_safe_trxs.SessionId = @SessionId) 

                             Union

                             SELECT       tbl_money_safe_trxs.Id, tbl_money_safe_trxs.Date AS Date , tbl_money_safe_trxs.No AS Serial, N''إيداع للوردية من للخزينة'' AS Discription, 
                             tbl_money_safe_trxs.MoneyOut AS Final, tbl_money_safe_trxs.MoneyOut AS Paid , 1 AS Type , tbl_money_safes.Name as client_name, 0 as IsVisa, 0 as IsVisaAndCash, 0 as IsBankTransfer, 0 AS Periority 
                             FROM          tbl_money_safe_trxs INNER JOIN
                             tbl_safe_constraints ON tbl_money_safe_trxs.ConstraintId = tbl_safe_constraints.Id INNER JOIN
                             tbl_money_safes ON tbl_money_safe_trxs.SafeId = tbl_money_safes.Id
							  where (tbl_money_safe_trxs.IsDeleted = 0 OR tbl_money_safe_trxs.IsDeleted IS NULL) and ConstraintId = 2 
							         and CAST(tbl_money_safe_trxs.Date AS DATE) >= @FromDate
                                      AND CAST(tbl_money_safe_trxs.Date AS DATE) <= @ToDate
                                      AND (@SessionId IS NULL OR tbl_money_safe_trxs.SessionId = @SessionId) 
    ) AS SourceTable
)
, pivoted AS
(
    SELECT 
        Row#, 
        Date, 
        Serial, 
        Discription,
        Final, 
        Depitor, 
        Creditor,  
        SUM(Depitor - Creditor) OVER (ORDER BY Row# ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS Balance,
        IsVisa, 
        IsVisaAndCash, 
        IsBankTransfer, 
        Periority, 
        ' + @cols + '
    FROM cte
    PIVOT (
        SUM(Paid) FOR Side IN (' + STUFF(( 
            SELECT DISTINCT ',' + QUOTENAME(s.Name)
            FROM tbl_money_safe_trxs m
            INNER JOIN tbl_money_safes s ON s.Id = m.SafeId
            WHERE (@SessionId IS NULL OR m.SessionId = @SessionId)
              AND (@FromDate IS NULL OR CAST(m.Date AS DATE) >= @FromDate)
              AND (@ToDate IS NULL OR CAST(m.Date AS DATE) <= @ToDate)
            FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') + ')
    ) AS pvta
)
SELECT 
    p.Row#, 
    p.Date, 
    p.Serial, 
    p.Discription,
    c.Side,
    p.Final, 
    p.Depitor, 
    p.Creditor, 
    p.Balance,
    p.IsVisa, 
    p.IsVisaAndCash, 
    p.IsBankTransfer, 
    p.Periority, 
    ' + @cols + '
FROM pivoted p
JOIN cte c ON p.Row# = c.Row#
ORDER BY p.Row#;';

EXEC sp_executesql @sql,  
    N'@SessionId NVARCHAR(50), @FromDate DATE, @ToDate DATE',  
    @SessionId, @FromDate, @ToDate;
";


            SqlDataAdapter sda = new SqlDataAdapter(Query, Functions.SqlCon);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            // =========================
            // إضافة صف الرصيد الافتتاحي لكل الخزائن
            // =========================
            DateTime date = dtpFrom.Value.Date;
            string dateString = date.ToString("yyyy-MM-dd HH:mm:ss");

            string queryOpening = $@"
DECLARE @DateTo DATETIME = '{dateString}';
SELECT 
    S.Name AS SafeName,
    ISNULL(S.OpenBalance,0) + ISNULL(SUM(T.MoneyIn),0) - ISNULL(SUM(T.MoneyOut),0) AS Balance
FROM tbl_money_safes S
LEFT JOIN tbl_money_safe_trxs T
    ON T.SafeId = S.Id
   AND(T.IsDeleted = 0 OR T.IsDeleted IS NULL)
   AND T.Date <= @DateTo
GROUP BY S.Name, S.OpenBalance
ORDER BY S.Name;";

            DataTable dtt = d.GetDataTable(queryOpening);

            DataRow openingRow = dt.NewRow();

            // ملئ القيم
            for (int col = 0; col < dt.Columns.Count; col++)
            {
                string colName = dt.Columns[col].ColumnName;
                DataRow found = dtt.AsEnumerable()
                                   .FirstOrDefault(r => r.Field<string>("SafeName") == colName);

                if (dt.Columns[col].DataType == typeof(DateTime))
                {
                    // ضع تاريخ البداية بدلاً من الرقم
                    openingRow[col] = dtpFrom.Value.Date;
                }
                else if (dt.Columns[col].DataType == typeof(decimal) || dt.Columns[col].DataType == typeof(double) || dt.Columns[col].DataType == typeof(float) || dt.Columns[col].DataType == typeof(int))
                {
                    openingRow[col] = found != null ? found["Balance"] : 0;
                }
                else
                {
                    // أعمدة أخرى، ضع القيمة المناسبة أو تركها فارغة
                    openingRow[col] = DBNull.Value;
                }
            }

            // ضيف الصف كأول صف في DataTable
            dt.Rows.InsertAt(openingRow, 0);

            // ربط الـ DataGridView
            dgDetails.DataSource = dt;

            // ترجع DataTable المعدلة
            return dt;
        
    }



        private void ShowData()
        {
            try
            {
                db = new Entities(Program.Con);
                dgDetails.AutoGenerateColumns = true;

                data = getSessionDetails(sessionId);
                dgDetails.DataSource = data;
                dgDetails.Refresh();

                // 👇 خلّي كل الأعمدة AutoSizeMode = DisplayedCells
                foreach (DataGridViewColumn col in dgDetails.Columns)
                {
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                }

                lblGain.Text = Math.Round(d.getTrxsProfits(SessionId: sessionId).Where(p => p.bill_type_Id == "2" || p.bill_type_Id == "4").Sum(p => p.Profit ?? 0), 2).ToString();

                

                var result = db.Database.SqlQuery<SessionBillSummaryDto>(@"SELECT 
    ISNULL(SUM(CASE WHEN b.bill_type_Id = '2' 
                 THEN (CASE WHEN b.bill_type_Id = '4' 
                            THEN (-1 * ISNULL(b.VisaPaid,0)) 
                            ELSE ISNULL(b.VisaPaid,0) END) 
                 ELSE 0 END),0) AS PaidVisa,

    ISNULL(SUM(CASE WHEN b.bill_type_Id = '2' 
                 THEN (CASE WHEN b.bill_type_Id = '4' 
                            THEN (-1 * ISNULL(b.CashPaid,0)) 
                            ELSE ISNULL(b.CashPaid,0) END) 
                 ELSE 0 END),0) AS PaidCash,

    ISNULL(SUM(CASE WHEN b.bill_type_Id = '2' 
                 THEN (CASE WHEN b.bill_type_Id = '4' 
                            THEN (-1 * ISNULL(b.BankTransferPaid,0)) 
                            ELSE ISNULL(b.BankTransferPaid,0) END) 
                 ELSE 0 END),0) AS PaidBankTransfer,

    ISNULL(SUM(CASE WHEN b.bill_type_Id = '1' 
                 THEN (CASE WHEN b.bill_type_Id = '3' 
                            THEN (-1 * ISNULL(b.VisaPaid,0)) 
                            ELSE ISNULL(b.VisaPaid,0) END) 
                 ELSE 0 END),0) AS PaidVisaPurchases,

    ISNULL(SUM(CASE WHEN b.bill_type_Id = '4' 
                 THEN (CASE WHEN b.bill_type_Id = '2' 
                            THEN (-1 * ISNULL(b.CashPaid,0)) 
                            ELSE ISNULL(b.CashPaid,0) END) 
                 ELSE 0 END),0) AS RefundSales,

    ISNULL(SUM(CASE WHEN b.bill_type_Id = '4' 
                 THEN (CASE WHEN b.bill_type_Id = '2' 
                            THEN (-1 * ISNULL(b.VisaPaid,0)) 
                            ELSE ISNULL(b.VisaPaid,0) END) 
                 ELSE 0 END),0) AS RefundSalesVisa,

    ISNULL(SUM(CASE WHEN b.bill_type_Id = '2' 
                 THEN ISNULL(b.Bill_DiscountValue,0) 
                 ELSE 0 END),0) AS Discounts
FROM tbl_bills b
WHERE b.IsDeleted != 1
  AND b.bill_type_Id IN ('1','2','4')
  AND b.Session_Id = @sessionId",
    new SqlParameter("@sessionId", sessionId)
).FirstOrDefault();


                lblDiscountBills.Text = (result?.Discounts ?? 0).removeZerosToStr();
                
                var totalExpences = db.Database.SqlQuery<decimal>(
                                                                   @"SELECT ISNULL(SUM(e.Value), 0) 
                                                                     FROM tbl_expences e
                                                                     WHERE e.IsDeleted != 1
                                                                       AND e.Session_Id = @sessionId",
                                                                   new SqlParameter("@sessionId", sessionId)
                                                               ).FirstOrDefault();

                lblTotalExpences.Text = totalExpences.removeZerosToStr();

              
                var totalBoxIn = db.Database.SqlQuery<decimal>(
                                                               @"SELECT ISNULL(SUM(bi.Value), 0) 
                                                                 FROM tbl_box_inout bi
                                                                 WHERE bi.IsDeleted != 1
                                                                   AND bi.Session_Id = @sessionId
                                                                   AND bi.Is_In = 1",
                                                               new SqlParameter("@sessionId", sessionId)
                                                           ).FirstOrDefault();

                lblBoxIn.Text = totalBoxIn.removeZerosToStr();

              
                var totalBoxOut = db.Database.SqlQuery<decimal>(
                                                                @"SELECT ISNULL(SUM(bi.Value), 0) 
                                                                  FROM tbl_box_inout bi
                                                                  WHERE bi.IsDeleted != 1
                                                                    AND bi.Session_Id = @sessionId
                                                                    AND bi.Is_In = 0",
                                                                new SqlParameter("@sessionId", sessionId)
                                                            ).FirstOrDefault();

                lblBoxOut.Text = totalBoxOut.removeZerosToStr();


               

                var fixing = db.Database.SqlQuery<FixingDto>(
                                                             @"SELECT 
                                                                 ISNULL((
                                                                     SELECT SUM(fr.Paid) 
                                                                     FROM FixingRecieved fr
                                                                     WHERE fr.IsDeleted != 1 
                                                                       AND fr.Session_Id = @sessionId
                                                                       AND fr.Paid >= 0
                                                                 ), 0)
                                                                 +
                                                                 ISNULL((
                                                                     SELECT SUM(f.Cost) 
                                                                     FROM Fixing f
                                                                     WHERE f.IsDeleted != 1 
                                                                       AND f.IsDone = 1
                                                                       AND f.Session_Id = @sessionId
                                                                       AND f.Cost >= 0
                                                                 ), 0) AS TotalFixing",
                                                             new SqlParameter("@sessionId", sessionId)
                                                         ).FirstOrDefault();

                lblMAintainsace.Text = (fixing?.TotalFixing ?? 0).removeZerosToStr();

               
                var totalPurchases = db.Database.SqlQuery<decimal>(
                                                                  @"SELECT ISNULL(SUM(b.bill_paid), 0) 
                                                                    FROM tbl_bills b
                                                                    WHERE b.IsDeleted != 1
                                                                      AND b.Session_Id = @sessionId
                                                                      AND b.bill_type_Id = '1'",
                                                                  new SqlParameter("@sessionId", sessionId)
                                                              ).FirstOrDefault();

                lblTotalPurchases.Text = totalPurchases.removeZerosToStr();


                
                var netClientPayments = db.Database.SqlQuery<decimal>(
                                                                      @"SELECT 
                                                                            ISNULL(SUM(p.RecievedFrom), 0) - ISNULL(SUM(p.Paidto), 0)
                                                                        FROM tbl_client_payments p
                                                                        INNER JOIN tbl_clients c ON p.Client_Id = c.Id
                                                                        WHERE p.IsDeleted != 1
                                                                          AND p.Session_Id = @sessionId
                                                                          AND c.Is_customer = 1",
                                                                      new SqlParameter("@sessionId", sessionId)
                                                                  ).FirstOrDefault();

                lblClientPayments.Text = netClientPayments.removeZerosToStr();

               
                var netVendorPayments = db.Database.SqlQuery<decimal>(
                                                                       @"SELECT 
                                                                             ISNULL(SUM(p.Paidto), 0) - ISNULL(SUM(p.RecievedFrom), 0)
                                                                         FROM tbl_client_payments p
                                                                         INNER JOIN tbl_clients c ON p.Client_Id = c.Id
                                                                         WHERE p.IsDeleted != 1
                                                                           AND p.Session_Id = @sessionId
                                                                           AND c.Is_vendor = 1",
                                                                       new SqlParameter("@sessionId", sessionId)
                                                                   ).FirstOrDefault();

                lblVenorPayments.Text = netVendorPayments.removeZerosToStr();



               
               

                decimal totalRefundPurchases = db.Database.SqlQuery<decimal>(@"
                                                                              SELECT ISNULL(SUM(CAST(bill_paid AS decimal(18,2))), 0)
                                                                              FROM tbl_bills
                                                                              WHERE IsDeleted != 1 
                                                                                AND Session_Id = @p0 
                                                                                AND bill_type_Id = '3'", sessionId).FirstOrDefault();

                lblTotalRefundPurchases.Text = totalRefundPurchases.removeZerosToStr();


                



                decimal totalInstallments = db.Database.SqlQuery<decimal>(@"
                                                                          SELECT 
                                                                              ISNULL((
                                                                                  SELECT SUM(CAST(CollectedValue AS decimal(18,2))) 
                                                                                  FROM InstallmentPayments 
                                                                                  WHERE SessionId = @p0 
                                                                                    AND CollectedValue > 0 
                                                                                    AND ClientPaymentId IS NULL 
                                                                                    AND IsCollected = 1
                                                                              ),0)
                                                                              +
                                                                              ISNULL((
                                                                                  SELECT SUM(CAST(PrePaid AS decimal(18,2))) 
                                                                                  FROM Installments i
                                                                                  INNER JOIN tbl_bills b ON i.BillId = b.Id
                                                                                  WHERE i.IsDeleted != 1 
                                                                                    AND b.Session_Id = @p0 
                                                                                    AND i.PrePaid > 0
                                                                              ),0) AS TotalValue", sessionId).FirstOrDefault();

                lblInstalments.Text = totalInstallments.removeZerosToStr();
                lblTotalPurchasesVISA.Text = (result?.PaidVisaPurchases ?? 0).removeZerosToStr();
                lblTotalRefundVisa.Text =(result?.RefundSalesVisa ?? 0).removeZerosToStr();
                lblPaidCAsh.Text = (result?.PaidCash ?? 0).removeZerosToStr();
                lblPaidVisa.Text =(result?.PaidVisa ?? 0).removeZerosToStr();
                lblPaidBank.Text = (result?.PaidBankTransfer ?? 0).removeZerosToStr();
                lblAllSales.Text =((result?.PaidCash + result?.PaidVisa + result?.PaidBankTransfer) ?? 0).removeZerosToStr();
                lblRefundSales.Text = (result?.RefundSales ?? 0).removeZerosToStr();
                var totals = B.getSessionValues(sessionId);
                label4.Text = (totals.InMoney - totals.OutMoney - totals.EmpCommision + totals.openBalance + totals.TakenAmount).removeZeros().ToString();
                label26.Text = totals.ActualBalance.removeZeros().ToString();
                label18.Text = totals.TakenAmount.removeZeros().ToString();
                lblSessionFinal.Text = (totals.ActualBalance - totals.TakenAmount).removeZeros().ToString(); 
                lblCommisions.Text = totals.EmpCommision.ToString("G29");
                if (d.IsAdmin() == false)
                {
                    lblGain.Visible = false;
                    label1.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //new frmAddEditAccounts().ShowDialog();
            //ShowData();
        }

       

        private void frmAccountsManager_Load(object sender, EventArgs e)
        {
            var sessionNo = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sessionId)?.No;
            d.InsertIntoLog(null, Messages.Session_Details, Messages.View_Session_Details, Messages.View_Session_Details_No + " : " + sessionNo, null, null, null);
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (sessionId != null)
            {
                
                ReportMaker.ReportFunctions.printmoneysafetrxs(sessionId);
            }
        }
        private void button5_Click_1(object sender, EventArgs e)
        {
            
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }
    }
}
