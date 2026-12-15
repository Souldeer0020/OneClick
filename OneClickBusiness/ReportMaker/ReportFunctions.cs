using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Sync;
using OneClickData;
using OneClickData.Extentions;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.ReportMaker
{
    public class ReportFunctions : BaseService
    {
        private Functions d;
        public ReportDocument CashedKitchenBoonReport = null;

        public ReportFunctions(UnitOfWork uow) : base(uow)
        {
            d = new Functions(uow.db);
        }

        public async Task<ReportDTO> DeliveryAccountReport(string deliveryId, DateSM sm, string sessionId = null, int langIndex = 0)
        {
            sm = sm ?? new DateSM();
            string where = $" And tbl_SaleBills.SysK = '{SysK}'";
            string currencyName = (await Db.tbl_branches.FirstOrDefaultAsync(p => p.Id == BranchId && p.SysK == SysK))?.LogoUrl ?? Messages.EGP;

            string deliveryName = "";
            if (deliveryId != null)
            {
                deliveryName = (await Db.tbl_deliverymen.FirstOrDefaultAsync(p => p.Id == deliveryId && p.SysK == SysK)).de_name ?? "";
                where += $" and tbl_SaleBills.DeliveryManId = N'{deliveryId}' ";
            }
            if (sessionId != null)
                where += $" and tbl_SaleBills.Session_Id = N'{sessionId}' ";

            if (sm.FromDate != null)
                where += $"and tbl_SaleBills.Date >= '{sm.FromDate.Value.ToString("yyyy/MM/dd")}' ";

            if (sm.ToDate != null)
                where += $"and tbl_SaleBills.Date <= '{sm.ToDate.Value.ToString("yyyy/MM/dd")}' ";

            string recieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={MachineId} AND SysK = '{SysK}'").Rows[0][0].ToString();

            string query = $@"SELECT tbl_SaleBills.Date, tbl_SaleBills.Count, tbl_SaleBills.Client_Name, tbl_SaleBills.FinalValue, tbl_SaleBills.type, tbl_users.user_name, tbl_SaleBills.CashPaid, tbl_SaleBills.ChargingCost, tbl_SaleBills.VisaPaid, 
                         tbl_SaleBills.Client_Address,case when tbl_SaleBills.CollectedFromDeliver = 1 then N'تم التحصيل' else N'لم يتم التحصيل'end as status
                        FROM  tbl_SaleBills INNER JOIN
                              tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id And tbl_SaleBills.SysK = tbl_users.SysK
                        WHERE ( ISNULL(tbl_SaleBills.IsDeleted, 0) <> 1) {where}  ORDER BY tbl_SaleBills.Count";


            string reportName = langIndex == 1 ? "Delivery_Report_EN.rpt" : "Delivery_Report_AR.rpt";
            string reportTitle = langIndex == 1 ? "Delivery Account" : " حساب الدليفري";

            //string reportName = "Delivery_Report_AR.rpt";
            //string reportTitle = "الحساب اليومي للديلفري";

            var session = await Db.tbl_casher_sessions.FirstOrDefaultAsync(p => p.Id == sessionId && p.SysK == SysK && p.IsDeleted != true);
            Dictionary<string, object> pairs = new Dictionary<string, object>();
            pairs.Add("DeliveryName", deliveryName);
            pairs.Add("SessionNo", session?.No ?? 0);
            pairs.Add("MachineNo", session?.tbl_cashier_machines.Name ?? "");
            pairs.Add("CurrencyName", currencyName);

            var table = d.GetDataTable(query);


            decimal total = 0;
            decimal collectedCash = 0;
            decimal uncollectedCash = 0;
            decimal collectedVisa = 0;
            decimal uncollectedVisa = 0;
            foreach (DataRow item in table.Rows)
            {
                total += decimal.Parse(item["FinalValue"].ToString());
                if (item["status"].ToString() == "تم التحصيل")
                {
                    collectedCash += Convert.ToDecimal(item["CashPaid"] != DBNull.Value ? item["CashPaid"] : 0);
                    collectedVisa += Convert.ToDecimal(item["VisaPaid"] != DBNull.Value ? item["VisaPaid"] : 0);
                }
                else
                {
                    uncollectedCash += Convert.ToDecimal(item["CashPaid"] != DBNull.Value ? item["CashPaid"] : 0);
                    uncollectedVisa += Convert.ToDecimal(item["VisaPaid"] != DBNull.Value ? item["VisaPaid"] : 0);
                }
            }
            pairs.Add("TotalBills", total);
            pairs.Add("UnCollected", uncollectedCash);
            pairs.Add("Collected", collectedCash);
            pairs.Add("UnCollectedVisa", uncollectedVisa);
            pairs.Add("CollectedVisa", collectedVisa);
            return new ReportDTO { Query = query, ReportName = reportName, ReportTitle = reportTitle, Pairs = pairs };
        }

        public async Task<ReportDTO> PrintSaleBillReport(string billId, string userId = null, int? machineId = null, string branchEmail = null, bool? branchPointActive = null, int langIndex = 0)
        {

            string PointsCount = "";

            var bill = await Db.tbl_SaleBills.FindAsync(billId, SysK);
            // جلب المعاملات مع المنتجات مباشرة للذاكرة
            var transactions = await Db.tbl_sale_bill_transactions
                .Where(p => p.sale_bill_Id == bill.Id && p.SysK == SysK && p.IsDeleted != true)
                .Select(p => new
                {
                    Quantity = p.Quantity ?? 1,
                    PointsCount = p.tbl_product.PointsCount ?? 0
                })
                .ToListAsync(); // تحميل البيانات في الذاكرة

            var currentBranch = await Db.tbl_branches.FindAsync(BranchId, SysK);

            // حساب نقاط العميل إذا كانت مفعلة
            if ((branchPointActive ?? currentBranch.PointsActive) == true)
            {
                int totalPoints = transactions
                    .Sum(item => Convert.ToInt32(item.PointsCount * item.Quantity));

                PointsCount = totalPoints.ToString();
            }

            // اسم العملة
            string currencyName = (await Db.tbl_branches
                .FirstOrDefaultAsync(p => p.Id == (bill.BranchId ?? currentBranch.Id) && p.SysK == SysK))
                ?.LogoUrl ?? Messages.EGP;


            //bill = await Db.tbl_SaleBills.FindAsync(bill.Id, SysK);

            string query = "";

            bool hasAdditions = bill.tbl_sale_bill_transactions.Any(p => p.RelatedTransactionId != null && p.SysK == SysK);

            if (!hasAdditions)
            {
                query = $@"SELECT 
                            x.*,
                            -- حساب السعر بعد الضريبة لكل وحدة
                            CAST(
                                CASE 
                                    WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
                                    THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
                                    ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
                                END AS decimal(18,2)
                            ) AS PriceAfterVat,
                        
                            -- حساب الإجمالي بعد الضريبة لكل صنف
                            CAST(
                                CASE 
                                    WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
                                    THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
                                    ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
                                END AS decimal(18,2)
                            ) AS TotalAfterVat,
                        
                            -- الإضافات الأربعة كما هي فارغة
                            '' AS FirstAdditionName, '' AS FirstAdditionQuantity, '' AS FirstAdditionUPrice, '' AS FirstAdditionTPrice,
                            '' AS SecondAdditionName, '' AS SecondAdditionQuantity, '' AS SecondAdditionUPrice, '' AS SecondAdditionTPrice,
                            '' AS ThirdAdditionName, '' AS ThirdAdditionQuantity, '' AS ThirdAdditionUPrice, '' AS ThirdAdditionTPrice,
                            '' AS FourthAdditionName, '' AS FourthAdditionQuantity, '' AS FourthAdditionUPrice, '' AS FourthAdditionTPrice
                        
                        FROM (
                            SELECT 
                                Id, 
                                No, 
                                Name, 
                                SysK,
                                CAST(UnitPrice AS float) AS UnitPrice,
                                CAST(Quantity AS float) AS Quantity,
                                CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
                                sale_bill_Id, 
                                Notes
                            FROM tbl_sale_bill_transactions
                            WHERE (IsDeleted IS NULL OR IsDeleted <> 1) 
                                  AND sale_bill_Id = N'{bill.Id}' And tbl_sale_bill_transactions.SysK = '{SysK}'
                        ) x
                        INNER JOIN tbl_SaleBills b
                            ON b.Id = x.sale_bill_Id And b.SysK = x.SysK
                        ORDER BY x.No;
                        ";

            }
            else
            {
                // Query مع الإضافات الأربعة
                query = $@"SELECT 
                            x.*,
                        
                            -- حساب السعر بعد الضريبة لكل صنف رئيسي
                            CAST(
                                CASE 
                                    WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
                                    THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
                                    ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
                                END AS decimal(18,2)
                            ) AS PriceAfterVat,
                        
                            CAST(
                                CASE 
                                    WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
                                    THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
                                    ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
                                END AS decimal(18,2)
                            ) AS TotalAfterVat,
                        
                            -- الإضافات الأربعة لكل صنف
                            (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                     FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=1) AS FirstAdditionName,
                            (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                         FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=1) AS FirstAdditionQuantity,
                            (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=1) AS FirstAdditionUPrice,
                            (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=1) AS FirstAdditionTPrice,
                        
                            -- نفس الشيء للإضافة الثانية
                            (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                     FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=2) AS SecondAdditionName,
                            (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                         FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=2) AS SecondAdditionQuantity,
                            (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=2) AS SecondAdditionUPrice,
                            (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=2) AS SecondAdditionTPrice,
                        
                            -- الإضافة الثالثة
                            (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                     FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=3) AS ThirdAdditionName,
                            (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                         FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=3) AS ThirdAdditionQuantity,
                            (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=3) AS ThirdAdditionUPrice,
                            (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=3) AS ThirdAdditionTPrice,
                        
                            -- الإضافة الرابعة
                            (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                     FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=4) AS FourthAdditionName,
                            (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                         FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=4) AS FourthAdditionQuantity,
                            (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=4) AS FourthAdditionUPrice,
                            (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND (IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}') y WHERE _No=4) AS FourthAdditionTPrice
                        
                        FROM (
                            SELECT 
                                Id, No, Name, SysK, CAST(UnitPrice AS float) AS UnitPrice,
                                CAST(Quantity AS float) AS Quantity,
                                CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
                                sale_bill_Id, Notes
                            FROM tbl_sale_bill_transactions
                            WHERE (IsDeleted IS NULL OR IsDeleted <> 1)  AND SysK = '{SysK}'
                                  AND sale_bill_Id = N'{bill.Id}' 
                                  AND RelatedTransactionId IS NULL
                        ) x
                        INNER JOIN tbl_SaleBills b
                            ON b.Id = x.sale_bill_Id AND b.SysK = x.SysK
                        ORDER BY x.No;
                        
                        ";
            }
            // التحقق من عدد الصفوف
            var dtRowCount = d.GetDataTable(query).Rows.Count;
            var trxCount = bill.tbl_sale_bill_transactions.Count(p => p.IsDeleted != true && p.RelatedTransactionId == null && p.SysK == SysK);

            if (dtRowCount != trxCount)
                throw new BadRequestException(Messages.ReviewInvoice);

            var machine = await Db.tbl_cashier_machines.FindAsync(MachineId, SysK);
            //string receiptPrinter = d.GetDataTable($"SELECT TOP 1 Reciept_Printer_Name FROM tbl_cashier_machines WHERE Id={machineId ?? machine.Id}").Rows[0][0].ToString();

            string taxNum = branchEmail ?? currentBranch.email ?? "";
            var isCountPerSession = (await Db.tbl_branches.FirstOrDefaultAsync(p => p.Id == (bill.BranchId ?? currentBranch.Id) && p.SysK == SysK)).IsCountPerSession;

            var paymentItems = new List<string>();

            // الكاش (الدرج)
            decimal cashAmount = bill.CashPaid ?? 0;
            if (cashAmount > 0)
            {
                paymentItems.Add(string.Format(Messages.CashAmountFormat, d.formatdecimals(cashAmount)));
            }

            // الخزائن الأخرى (إنستا باي - بنك - ... إلخ)
            var safePayments = await Uow.db.tbl_MoneySafeTrxs
                .Where(x => x.BillId == bill.Id &&
                            x.IsDeleted != true && x.SysK == SysK)
                .GroupBy(x => x.tbl_MoneySafes.Name)
                .Select(g => new
                {
                    SafeName = g.Key,
                    Amount = g.Sum(x => x.MoneyIn ?? 0)
                })
                .ToListAsync();

            foreach (var item in safePayments)
            {
                if (item.Amount > 0)
                {
                    paymentItems.Add($"{d.formatdecimals(item.Amount)} {item.SafeName}");
                }
            }

            string paymentType;

            if (paymentItems.Any())
            {
                paymentType = string.Join(" + ", paymentItems);
            }
            else
            {
                paymentType = bill.VisaPaid == 0
                    ? "Cash"
                    : (bill.VisaPaid != 0 && bill.CashPaid != 0)
                        ? "Cash & Visa"
                        : "Visa";
            }
            var locale = Db.tbl_branches.Where(b => b.Id == BranchId && b.SysK == SysK && b.IsDeleted != true).Select(x => x.Locale).FirstOrDefault() ?? "مصري";
            var billType = GetBillTypeByLocale(bill.type, locale);
            Dictionary<string, object> repParams = new Dictionary<string, object>()
            {
                {"Printed", bill.Printed == true ? "1" : "0"},
                {"BillCode", (isCountPerSession == true ? bill.CountPerSession?.ToString() : bill.Count.ToString()) ?? bill.Count.ToString()},
                {"SessionNo", bill.tbl_casher_sessions.No},
                {"MachineNo", bill.tbl_casher_sessions.tbl_cashier_machines.Name},
                {"Type", bill.type},
                {"Total", bill.Total},
                {"disP", bill.DiscountPercent == 0 ? 0 : bill.DiscountPercent.Value},
                {"disV", bill.DiscountValue},
                {"AfterDiscount", bill.TotalAfterDiscount},
                {"vatP", bill.VatPercent},
                {"vatV", bill.VatValue},
                {"EntertainmentPercent",    (bill.EntertainmentTaxValue ??0 )== 0 ? 0 : Convert.ToInt32((bill.EntertainmentTaxValue / bill.Total) * 100)},
                {"EntertainmentV", bill.EntertainmentTaxValue ?? 0},
                {"BillNotes", machine.BillNotes ?? ""},
                {"AfterVat", bill.TotalAfterVat},
                {"Final", bill.FinalValue},
                {"Points", PointsCount},
                {"CurrencyName", currencyName},
                {"Notes", bill?.Notes ?? ""},
                {"taxNum", taxNum.Length > 4 ? Messages.TaxNumberLabel + taxNum : ""},
                {"cashPaid", bill.IsDone == true ? bill.CashPaid?.ToString() : ""},
                {"VisaPaid", bill.IsDone == true ? bill.VisaPaid?.ToString("G29") : ""},
                {"Paid", bill.IsDone == true ? bill.Paid?.ToString("G29") : ""},
                {"cashRest", bill.IsDone == true ? bill.RestPaid?.ToString("G29") : ""},
                {"PayType", paymentType}
                //{"PayType", bill.VisaPaid == 0 ? "Cash" : (bill.VisaPaid != 0 && bill.CashPaid != 0) ? "Cash & Visa" : (bill.VisaPaid != 0 && bill.CashPaid == 0) ? "Visa" : "Cash"}
            };

            // بيانات العميل والديون
            if (bill.Client_Id != null)
            {
                decimal depits = d.GetCustomerDepits(bill.Client_Id, SysK);
                decimal oldDepits = (bill.CashPaid < bill.FinalValue) ? depits - (bill.RestPaid ?? 0) : 0;
                repParams.Add("depits", depits > 0 || oldDepits > 0 ? depits.ToString("G29") : "");
                repParams.Add("oldDepits", depits > 0 || oldDepits > 0 ? oldDepits.ToString("G29") : "");
            }
            else
            {
                repParams.Add("depits", "");
                repParams.Add("oldDepits", "");
            }

            // إعداد بيانات التقرير حسب نوع الفاتورة
            string reportName = langIndex == 1 ? "TakeawaySaleBill_EN.rpt" : "TakeawaySaleBill.rpt";
            if (bill.type == "تيك اواي")
            {
                repParams.Add("ClientName", bill.Client_Name ?? "");
                repParams.Add("ClientPhone", bill.Client_Phone ?? "");
                repParams.Add("ClientAddress", "");
                repParams.Add("Delivery", "");
                repParams.Add("DService", 0);
                repParams.Add("service", 0);
                repParams.Add("servicePer", 0);
                repParams.Add("SalaName", "");
                repParams.Add("TableName", "");
                repParams.Add("TableNo", "");
                repParams.Add("SalaCaptin", "");
                repParams.Add("AfterService", "");
            }
            else if (bill.type == "دليفري")
            {
                string phone = string.Join(" - ", bill.tbl_clients?.ClientPhones.Select(x => x.PhoneNo) ?? new List<string>());
                repParams.Add("ClientName", bill.Client_Name ?? "");
                repParams.Add("ClientPhone", $"({bill.tbl_clients.client_no})-{phone}");
                repParams.Add("ClientAddress", bill.Client_Address);
                repParams.Add("Delivery", bill.tbl_deliverymen?.de_name ?? "");
                repParams.Add("DService", bill.ChargingCost);
                repParams.Add("TableNo", "");
                repParams.Add("service", 0);
                repParams.Add("SalaName", "");
                repParams.Add("TableName", "");
                repParams.Add("SalaCaptin", "");
                repParams.Add("servicePer", 0);
                repParams.Add("AfterService", "");
            }
            else
            {
                repParams.Add("ClientName", bill.Client_Name ?? "");
                repParams.Add("ClientPhone", "");
                repParams.Add("ClientAddress", "");
                repParams.Add("Delivery", "");
                repParams.Add("DService", 0);
                repParams.Add("servicePer", (bill.TotalAfterDiscount == 0) ? 0 : Convert.ToInt32((bill.Service / bill.TotalAfterDiscount) * 100));
                repParams.Add("service", bill.Service ?? 0);
                repParams.Add("SalaName", bill.tbl_Tables?.TablesCategory?.Name ?? bill.RoomDevice?.Room?.Name ?? "");
                repParams.Add("TableNo", bill.tbl_Tables?.No ?? bill.RoomDevice?.No ?? 0);
                repParams.Add("TableName", bill.tbl_Tables?.Name ?? bill.RoomDevice?.Name ?? "");
                repParams.Add("SalaCaptin", bill.tbl_SalaCaptain?.sc_Name ?? "");
                repParams.Add("AfterService", bill.TotalAfterService?.ToString("G29") ?? "");
            }
            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = bill.is_refund == true ? Messages.SalesReturn : bill.paymentTypeId == 2 ? Messages.DeferredSalesInvoice : "",
                Pairs = repParams
            };
        }
        public async Task<ReportDTO> PrintCaptainAccountReport(string captainId, string sessionId, int langIndex = 0)
        {
            string captainName = "";
            if (captainId != null)
            {
                captainName = (await Db.tbl_SalaCaptain.FirstOrDefaultAsync(p => p.Id == captainId && p.SysK == SysK)).sc_Name;
            }
            string query = $@"SELECT  tbl_SaleBills.Date, tbl_SaleBills.Count, tbl_SaleBills.Client_Name, tbl_SaleBills.FinalValue, tbl_SaleBills.type, tbl_users.user_name, tbl_SaleBills.CashPaid, tbl_SaleBills.Service, tbl_SaleBills.VisaPaid, 
                         tbl_SaleBills.ChargingCost
                         FROM tbl_SaleBills INNER JOIN
                         tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id And tbl_SaleBills.SysK = tbl_users.SysK
                                  WHERE (tbl_SaleBills.SalaCaptinId = N'{captainId}') AND (tbl_SaleBills.Session_Id = N'{sessionId}') AND tbl_SaleBills.SysK = '{SysK}'
                                  ORDER BY tbl_SaleBills.Count ";

            string reportName = "CaptinDailyOrders_AR.rpt";
            string reportTitle = "الحسات اليومي لكابتن الصالة";

            if (langIndex == 1)
            {
                reportName = "CaptinDailyOrders_EN.rpt";
                reportTitle = "Daily Captain Services";
            }

            var session = await Db.tbl_casher_sessions.FirstOrDefaultAsync(p => p.Id == sessionId && p.SysK == SysK);

            Dictionary<string, object> pairs = new Dictionary<string, object>();
            pairs.Add("CaptinName", captainName);
            pairs.Add("StartDate", session.DateFrom);
            pairs.Add("EndDate", session.DateTo == null ? "" : session.DateTo.Value.ToString());
            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = pairs
            };
        }
        public async Task<ReportDTO> PrintPurchaseBillReport(string billId, int? langIndex = 0)
        {

            var currencyBranch = await Db.tbl_branches.FirstOrDefaultAsync(p => p.Id == BranchId && p.SysK == SysK);
            string currencyName = currencyBranch?.LogoUrl ?? Messages.EGP;

            var bill = await Db.tbl_purchase_bills.FindAsync(billId, SysK);

            string query = $@"select x.Id,ISNULL( x.ProductName,x.ComponentName) as Name, x.Quantity,x.UnitPrice,x.DiscountValue,x.TotalPrice from (
                            SELECT tbl_Purchase_Bill_Transactions.Id, tbl_Purchase_Bill_Transactions.Bill_Id, tbl_Purchase_Bill_Transactions.Quantity, tbl_Purchase_Bill_Transactions.No, tbl_Purchase_Bill_Transactions.UnitPrice, 
                                   tbl_Purchase_Bill_Transactions.TotalBeforeDiscont, tbl_Purchase_Bill_Transactions.DiscountPercent, tbl_Purchase_Bill_Transactions.DiscountValue, tbl_Purchase_Bill_Transactions.TotalPrice, tbl_Purchase_Bill_Transactions.SysK,
                                   tbl_Purchase_Bill_Transactions.UnitId, tbl_component.Name AS ComponentName, tbl_product.Name AS ProductName, tbl_units.Name AS UnitName
                            FROM   tbl_Purchase_Bill_Transactions INNER JOIN
                         tbl_units ON tbl_Purchase_Bill_Transactions.UnitId = tbl_units.Id And tbl_Purchase_Bill_Transactions.SysK = tbl_units.SysK LEFT OUTER JOIN
                         tbl_component ON tbl_Purchase_Bill_Transactions.Component_Id = tbl_component.Id And tbl_Purchase_Bill_Transactions.SysK = tbl_component.SysK LEFT OUTER JOIN
                         tbl_product ON tbl_Purchase_Bill_Transactions.ItemId = tbl_product.Id And tbl_Purchase_Bill_Transactions.SysK = tbl_product.SysK

						 )x
						 where x.Bill_Id='{bill.Id}' And x.SysK = '{SysK}'
						 order by No";
            var DtRowCount = d.GetDataTable(query).Rows.Count;
            if (DtRowCount == 0)
            {
                throw new BadRequestException(Messages.ReviewInvoice);
            }

            string taxNum = currencyBranch.email ?? "";
            Dictionary<string, object> RepParams = new Dictionary<string, object>();
            var IsCountPerSession = currencyBranch.IsCountPerSession;
            RepParams.Add("BillCode", bill.No);
            RepParams.Add("SessionNo", bill.tbl_casher_sessions.No);
            RepParams.Add("MachineNo", bill.tbl_casher_sessions.tbl_cashier_machines.Name);
            RepParams.Add("Total", bill.Total);
            RepParams.Add("disP", bill.DiscountPercent == 0 ? "" : bill.DiscountPercent.Value.ToString("G29"));
            RepParams.Add("disV", bill.DiscountValue);
            RepParams.Add("AfterDiscount", bill.TotalAfterDiscount);
            RepParams.Add("vatP", bill.VatPercent);
            RepParams.Add("vatV", bill.VatValue);
            RepParams.Add("AfterVat", bill.TotalAfterVat);
            RepParams.Add("Final", bill.FinalValue);

            RepParams.Add("CurrencyName", currencyName);
            RepParams.Add("Paid", bill.Paid);
            RepParams.Add("Rest", bill.Rest);

            RepParams.Add("ClientName", bill.tbl_clients?.client_name ?? "");
            RepParams.Add("ClientPhone", bill.tbl_clients?.client_phone ?? "");

            string reportName = "PurchaseBill.rpt";

            if (langIndex == 1)
            {
                reportName = "PurchaseInvoice_EN.rpt";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = "",
                Pairs = RepParams
            };
        }
        public async Task printSaleBill2(tbl_SaleBills bill, UnitOfWork uow = null, string userId = null, int? machineId = null,
            string branchEmail = null, bool? branchPointActive = null, bool isDeleted = false, int langIndex = 0)
        {
            try
            {
                using (Entities db = new Entities(uow.CS))
                {
                    Functions d = new Functions();
                    string PointsCount = "";

                    var currentBranch = await db.tbl_branches.FindAsync(uow.BranchId, uow.SysK);
                    var currentUser = await db.tbl_users.FindAsync(uow.UserId, uow.SysK);
                    var currentMachine = await db.tbl_cashier_machines.FindAsync(uow.MachineId, uow.SysK);

                    // ==========================================
                    // 1. جلب المعاملات (LINQ) باستخدام if / else
                    // ==========================================
                    var transactionsQuery = db.tbl_sale_bill_transactions
                        .Where(p => p.sale_bill_Id == bill.Id && p.SysK == SysK);

                    if (isDeleted)
                    {
                        transactionsQuery = transactionsQuery.Where(p => p.IsDeleted == true);
                    }
                    else
                    {
                        transactionsQuery = transactionsQuery.Where(p => p.IsDeleted != true);
                    }

                    var transactions = transactionsQuery
                        .Select(p => new
                        {
                            Quantity = p.Quantity ?? 1,
                            PointsCount = p.tbl_product.PointsCount ?? 0
                        })
                        .ToList();

                    // حساب نقاط العميل
                    if ((branchPointActive ?? currentBranch.PointsActive) == true)
                    {
                        int totalPoints = transactions
                            .Sum(item => Convert.ToInt32(item.PointsCount * item.Quantity));

                        PointsCount = totalPoints.ToString();
                    }

                    // اسم العملة
                    string currencyName = (await db.tbl_branches
                        .FirstOrDefaultAsync(p => p.Id == (bill.BranchId ?? currentBranch.Id) && p.SysK == SysK))?.LogoUrl ?? Messages.EgyptianPound;

                    bill = await db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == bill.Id && p.SysK == SysK);
                    string query = "";

                    // ==========================================
                    // 2. تحديد شرط SQL باستخدام if / else
                    // ==========================================
                    string sqlIsDeletedCondition = "";
                    if (isDeleted)
                    {
                        sqlIsDeletedCondition = $"IsDeleted = 1 AND SysK = '{SysK}'";
                    }
                    else
                    {
                        sqlIsDeletedCondition = $"(IsDeleted IS NULL OR IsDeleted <> 1) AND SysK = '{SysK}'";
                    }

                    bool hasAdditions = bill.tbl_sale_bill_transactions.Any(p => p.RelatedTransactionId != null && p.SysK == SysK);

                    if (!hasAdditions)
                    {
                        query = $@"SELECT 
                            x.*,
                            CAST(
                                CASE 
                                    WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
                                    THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
                                    ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
                                END AS decimal(18,2)
                            ) AS PriceAfterVat,
                        
                            CAST(
                                CASE 
                                    WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
                                    THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
                                    ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
                                END AS decimal(18,2)
                            ) AS TotalAfterVat,
                        
                            '' AS FirstAdditionName, '' AS FirstAdditionQuantity, '' AS FirstAdditionUPrice, '' AS FirstAdditionTPrice,
                            '' AS SecondAdditionName, '' AS SecondAdditionQuantity, '' AS SecondAdditionUPrice, '' AS SecondAdditionTPrice,
                            '' AS ThirdAdditionName, '' AS ThirdAdditionQuantity, '' AS ThirdAdditionUPrice, '' AS ThirdAdditionTPrice,
                            '' AS FourthAdditionName, '' AS FourthAdditionQuantity, '' AS FourthAdditionUPrice, '' AS FourthAdditionTPrice
                        
                        FROM (
                            SELECT 
                                Id, 
                                SysK,        
                                No, 
                                Name, 
                                CAST(UnitPrice AS float) AS UnitPrice,
                                CAST(Quantity AS float) AS Quantity,
                                CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
                                sale_bill_Id, 
                                Notes
                            FROM tbl_sale_bill_transactions
                            WHERE {sqlIsDeletedCondition} 
                                  AND sale_bill_Id = N'{bill.Id}'
                        ) x
                        INNER JOIN tbl_SaleBills b
                            ON b.Id = x.sale_bill_Id AND b.SysK = x.SysK
                        ORDER BY x.No;";
                    }
                    else
                    {
                        query = $@"SELECT 
                            x.*,
                        
                            CAST(
                                CASE 
                                    WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
                                    THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
                                    ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
                                END AS decimal(18,2)
                            ) AS PriceAfterVat,
                        
                            CAST(
                                CASE 
                                    WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
                                    THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
                                    ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
                                END AS decimal(18,2)
                            ) AS TotalAfterVat,
                        
                            (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                     FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=1) AS FirstAdditionName,
                            (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                         FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=1) AS FirstAdditionQuantity,
                            (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=1) AS FirstAdditionUPrice,
                            (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=1) AS FirstAdditionTPrice,
                        
                            (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                     FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=2) AS SecondAdditionName,
                            (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                         FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=2) AS SecondAdditionQuantity,
                            (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=2) AS SecondAdditionUPrice,
                            (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=2) AS SecondAdditionTPrice,
                        
                            (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                     FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=3) AS ThirdAdditionName,
                            (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                         FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=3) AS ThirdAdditionQuantity,
                            (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=3) AS ThirdAdditionUPrice,
                            (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=3) AS ThirdAdditionTPrice,
                        
                            (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                     FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=4) AS FourthAdditionName,
                            (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                         FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=4) AS FourthAdditionQuantity,
                            (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=4) AS FourthAdditionUPrice,
                            (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id AND SysK = x.SysK) y WHERE _No=4) AS FourthAdditionTPrice
                        
                        FROM (
                            SELECT 
                                Id,SysK ,No, Name, CAST(UnitPrice AS float) AS UnitPrice,
                                CAST(Quantity AS float) AS Quantity,
                                CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
                                sale_bill_Id, Notes
                            FROM tbl_sale_bill_transactions
                            WHERE {sqlIsDeletedCondition} 
                                  AND sale_bill_Id = N'{bill.Id}' 
                                  AND RelatedTransactionId IS NULL
                        ) x
                        INNER JOIN tbl_SaleBills b
                            ON b.Id = x.sale_bill_Id AND b.SysK = x.SysK
                        ORDER BY x.No;";
                    }

                    // ==========================================
                    // 3. التحقق من عدد الصفوف باستخدام if / else
                    // ==========================================
                    var dtRowCount = d.GetDataTable(query).Rows.Count;
                    int trxCount = 0;

                    if (isDeleted)
                    {
                        trxCount = bill.tbl_sale_bill_transactions
                            .Count(p => p.IsDeleted == true && p.RelatedTransactionId == null && p.SysK == SysK);
                    }
                    else
                    {
                        trxCount = bill.tbl_sale_bill_transactions
                            .Count(p => p.IsDeleted != true && p.RelatedTransactionId == null && p.SysK == SysK);
                    }

                    if (dtRowCount != trxCount)
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ReviewInvoice);

                    string receiptPrinter = d.GetDataTable($"SELECT TOP 1 Reciept_Printer_Name FROM tbl_cashier_machines WHERE Id={machineId ?? currentMachine.Id} And SysK = '{SysK}'").Rows[0][0].ToString();
                    string taxNum = branchEmail ?? currentBranch.email;
                    var isCountPerSession = (await db.tbl_branches.FirstOrDefaultAsync(p => p.Id == (bill.BranchId ?? currentBranch.Id) && p.SysK == SysK)).IsCountPerSession;

                    var paymentItems = new List<string>();

                    // الكاش (الدرج)
                    decimal cashAmount = bill.CashPaid ?? 0;

                    if (bill.Is_Cash == false)
                    {
                        cashAmount = 0;
                    }

                    if (bill.IsCashVisa == true)
                    {
                        cashAmount = bill.CashPaid ?? 0;
                    }

                    if (bill.IsManyMoneySafes == true)
                    {
                        cashAmount = bill.CashPaid ?? 0;
                    }

                    if (cashAmount > 0)
                    {
                        paymentItems.Add(string.Format(Messages.CashAmountFormat, d.formatdecimals(cashAmount)));
                    }

                    // الخزائن الأخرى (إنستا باي - بنك - ... إلخ)
                    var safePayments = await db.tbl_MoneySafeTrxs
                        .Where(x => x.BillId == bill.Id &&
                                    x.IsDeleted != true && x.SysK == SysK)
                        .GroupBy(x => x.tbl_MoneySafes.Name)
                        .Select(g => new
                        {
                            SafeName = g.Key,
                            Amount = g.Sum(x => x.MoneyIn ?? 0)
                        })
                        .ToListAsync();

                    foreach (var item in safePayments)
                    {
                        if (item.Amount > 0)
                        {
                            paymentItems.Add($"{d.formatdecimals(item.Amount)} {item.SafeName}");
                        }
                    }

                    string paymentType;

                    if (paymentItems.Any())
                    {
                        paymentType = string.Join(" + ", paymentItems);
                    }
                    else
                    {
                        paymentType = bill.VisaPaid == 0
                            ? "Cash"
                            : (bill.VisaPaid != 0 && bill.CashPaid != 0)
                                ? "Cash & Visa"
                                : "Visa";
                    }

                    Dictionary<string, object> repParams = new Dictionary<string, object>()
                    {
                        {"Printed", bill.Printed == true ? "1" : "0"},
                        {"BillCode", (isCountPerSession == true ? bill.CountPerSession?.ToString() : bill.Count.ToString()) ?? bill.Count.ToString()},
                        {"SessionNo", bill.tbl_casher_sessions.No},
                        //{"BillDate", bill.Date},
                        {"MachineNo", bill.tbl_casher_sessions.tbl_cashier_machines.Name},
                        {"Type", bill.type},
                        {"Total", bill.Total},
                        {"disP", bill.DiscountPercent == 0 ? 0 : bill.DiscountPercent.Value},
                        {"disV", bill.DiscountValue},
                        {"AfterDiscount", bill.TotalAfterDiscount},
                        {"vatP", bill.VatPercent},
                        {"vatV", bill.VatValue},
                        {"EntertainmentPercent", (bill.EntertainmentTaxValue ?? 0) == 0 ? 0 : Convert.ToInt32((bill.EntertainmentTaxValue / bill.Total) * 100)},
                        {"EntertainmentV", bill.EntertainmentTaxValue ?? 0},
                        {"BillNotes", currentMachine.BillNotes ?? ""},
                        {"AfterVat", bill.TotalAfterVat},
                        {"Final", bill.FinalValue},
                        {"Points", PointsCount},
                        {"CurrencyName", currencyName},
                        {"Notes", bill?.Notes ?? ""},
                        {"taxNum", taxNum.Length > 4 ? Messages.TaxNumberLabel + taxNum : ""},
                        {"cashPaid", bill.IsDone == true ? bill.CashPaid?.ToString() : ""},
                        {"VisaPaid", bill.IsDone == true ? bill.VisaPaid?.ToString("G29") : ""},
                        {"Paid", bill.IsDone == true ? bill.Paid?.ToString("G29") : ""},
                        {"cashRest", bill.IsDone == true ? bill.RestPaid?.ToString("G29") : ""},
                        {"PayType", paymentType}
                        //{"PayType", bill.VisaPaid == 0 ? "Cash" : (bill.VisaPaid != 0 && bill.CashPaid != 0) ? "Cash & Visa" : (bill.VisaPaid != 0 && bill.CashPaid == 0) ? "Visa" : "Cash"}
                    };

                    // بيانات العميل والديون
                    if (bill.Client_Id != null)
                    {
                        decimal depits = d.GetCustomerDepits(bill.Client_Id, uow.SysK);
                        decimal oldDepits = bill.paymentTypeId == 2 ? depits - (bill.Bill_Rest ?? 0) : 0;
                        repParams.Add("depits", depits > 0 || oldDepits > 0 ? depits.ToString("G29") : "");
                        repParams.Add("oldDepits", depits > 0 || oldDepits > 0 ? oldDepits.ToString("G29") : "");
                    }
                    else
                    {
                        repParams.Add("depits", "");
                        repParams.Add("oldDepits", "");
                    }

                    // إعداد بيانات التقرير حسب نوع الفاتورة
                    string reportName = langIndex == 1 ? "TakeawaySaleBill_EN.rpt" : "TakeawaySaleBill.rpt";
                    if (bill.type == "تيك اواي")
                    {
                        repParams.Add("ClientName", bill.Client_Name ?? "");
                        repParams.Add("ClientPhone", bill.Client_Phone ?? "");
                        repParams.Add("ClientAddress", "");
                        repParams.Add("Delivery", "");
                        repParams.Add("DService", 0);
                        repParams.Add("service", 0);
                        repParams.Add("servicePer", 0);
                        repParams.Add("SalaName", "");
                        repParams.Add("TableName", "");
                        repParams.Add("TableNo", "");
                        repParams.Add("SalaCaptin", "");
                        repParams.Add("AfterService", "");
                    }
                    else if (bill.type == "دليفري")
                    {
                        string phone = string.Join(" - ", bill.tbl_clients?.ClientPhones.Select(x => x.PhoneNo) ?? new List<string>());
                        repParams.Add("ClientName", bill.Client_Name ?? "");
                        repParams.Add("ClientPhone", $"({bill.tbl_clients.client_no})-{phone}");
                        repParams.Add("ClientAddress", bill.Client_Address);
                        repParams.Add("Delivery", bill.tbl_deliverymen?.de_name ?? "");
                        repParams.Add("DService", bill.ChargingCost);
                        repParams.Add("TableNo", "");
                        repParams.Add("service", 0);
                        repParams.Add("SalaName", "");
                        repParams.Add("TableName", "");
                        repParams.Add("SalaCaptin", "");
                        repParams.Add("servicePer", 0);
                        repParams.Add("AfterService", "");
                    }
                    else
                    {
                        repParams.Add("ClientName", bill.Client_Name ?? "");
                        repParams.Add("ClientPhone", "");
                        repParams.Add("ClientAddress", "");
                        repParams.Add("Delivery", "");
                        repParams.Add("DService", 0);
                        repParams.Add("servicePer", (bill.TotalAfterDiscount == 0) ? 0 : Convert.ToInt32((bill.Service / bill.TotalAfterDiscount) * 100));
                        repParams.Add("service", bill.Service ?? 0);
                        repParams.Add("SalaName", bill.tbl_Tables?.TablesCategory?.Name ?? bill.RoomDevice?.Room?.Name ?? "");
                        repParams.Add("TableNo", bill.tbl_Tables?.No ?? bill.RoomDevice?.No ?? 0);
                        repParams.Add("TableName", bill.tbl_Tables?.Name ?? bill.RoomDevice?.Name ?? "");
                        repParams.Add("SalaCaptin", bill.tbl_SalaCaptain?.sc_Name ?? "");
                        repParams.Add("AfterService", bill.TotalAfterService?.ToString("G29") ?? "");
                    }

                    // تحميل وطباعة التقرير
                    try
                    {
                        string path = AppDomain.CurrentDomain.BaseDirectory;
                        string logoUrl = Path.Combine(path, "Images", "logo.jpg");
                        string headerSlideUrl = Path.Combine(path, "Images", "header.jpg");

                        if (!File.Exists(logoUrl)) logoUrl = "";

                        ReportDocument repDoc = new ReportDocument();
                        string rptPath = Path.Combine(path, "rpt", reportName);

                        if (!File.Exists(rptPath))
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ReportFileNotFound, Environment.NewLine, rptPath));
                            return;
                        }

                        repDoc.Load(rptPath);

                        DataTable dtReport = !string.IsNullOrEmpty(query) ? d.GetDataTable(query) : new DataTable();
                        repDoc.SetDataSource(dtReport);

                        // تحديد العنوان حسب حالة الحذف
                        string billTitle = isDeleted
                            ? Messages.CancelledInvoice
                            : (bill.is_refund == true ? Messages.SalesReturn : bill.paymentTypeId == 2 ? Messages.DeferredSalesInvoice : "");

                        // باراميترات عامة
                        repDoc.SetParameterValue("CompanyName", currentBranch.branch_name);
                        // 1. تجميع الأرقام وغير الفارغة فقط
                        var phoneList = new[]
                        {
                            currentBranch.branch_mobile,
                            currentBranch.branch_mobile2,
                            currentBranch.branch_phone
                        }
                        .Where(p => !string.IsNullOrWhiteSpace(p));

                        // 2. دمج الأرقام بفاصل "-" وإرسالها للتقرير
                        string companyPhones = string.Join(" - ", phoneList);

                        repDoc.SetParameterValue("CompanyPhone", companyPhones);
                        repDoc.SetParameterValue("CompanyAddress", currentBranch.branch_address);
                        repDoc.SetParameterValue("ImageUrl", logoUrl);
                        repDoc.SetParameterValue("HeaderSlideUrl", headerSlideUrl);
                        repDoc.SetParameterValue("Title", billTitle);
                        repDoc.SetParameterValue("ReportDate", DateTime.Now.ToLongDateString());
                        repDoc.SetParameterValue("UserName", currentUser.user_name);

                        // باراميترات إضافية
                        foreach (var item in repParams)
                        {
                            try { repDoc.SetParameterValue(item.Key, item.Value); }
                            catch (Exception ex) { DevExpress.XtraEditors.XtraMessageBox.Show($"Parameter error: {item.Key}\n{ex.Message}"); }
                        }

                        // الطباعة أو PDF
                        if (!string.IsNullOrEmpty(receiptPrinter))
                        {
                            try
                            {
                                System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings() { PrinterName = receiptPrinter, Copies = 1 };
                                System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings() { PrinterSettings = p };
                                repDoc.PrintToPrinter(p, ps, false);
                            }
                            catch
                            {
                                string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
                                Directory.CreateDirectory(pdfDir);
                                string pdfPath = Path.Combine(pdfDir, $"{(userId ?? currentUser.Id)}_{reportName.Split('.')[0]}.pdf");
                                repDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
                                System.Diagnostics.Process.Start(pdfPath);
                            }
                        }
                        else
                        {
                            string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
                            Directory.CreateDirectory(pdfDir);
                            string pdfPath = Path.Combine(pdfDir, $"{(userId ?? currentUser.Id)}_{reportName.Split('.')[0]}.pdf");
                            repDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
                            System.Diagnostics.Process.Start(pdfPath);
                        }

                        repDoc.Close();
                        repDoc.Dispose();
                    }
                    catch (Exception ex)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show($"Load report failed:\n{ex.Message}\n{ex.StackTrace}");
                    }

                    bill.Printed = true;
                    db.SaveChanges();
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerChanges.ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", bill.Id)
                        },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"{ex.Message} \n {ex.StackTrace}");
            }
        }
        public async Task printBoon(tbl_SaleBills bill, UnitOfWork uow = null, int? machineId = null, string machineName = null, int? branchId = null, string userId = null)
        {
            try
            {
                using (Entities db = new Entities(uow.CS))
                {

                    var currentBranch = await db.tbl_branches.FindAsync(uow.BranchId, uow.SysK);
                    var currentUser = await db.tbl_users.FindAsync(uow.UserId, uow.SysK);
                    var currentMachine = await db.tbl_cashier_machines.FindAsync(uow.MachineId, uow.SysK);

                    bill = await db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == bill.Id && p.SysK == SysK);
                    if (bill == null) return;

                    string sessionNo = bill.tbl_casher_sessions?.No?.ToString() ?? "";

                    var repParams = new Dictionary<string, object>();

                    var branch = await db.tbl_branches.FirstOrDefaultAsync(p => p.Id == (bill.BranchId ?? currentBranch.Id) && p.SysK == SysK);
                    bool? isCountPerSession = branch?.IsCountPerSession;
                    string billTypeLocalized = GetBillTypeByLocale(bill.type, currentBranch.Locale);

                    string billCode = isCountPerSession == true
                        ? (bill.CountPerSession?.ToString() ?? bill.Count.ToString())
                        : bill.Count.ToString();

                    string tableName = bill.tbl_Tables?.Name
                        ?? bill.RoomDevice?.Name
                        ?? "";

                    string salaName = bill.tbl_Tables?.TablesCategory?.Name
                        ?? bill.RoomDevice?.Room?.Name
                        ?? "";

                    string tableNo = bill.tbl_Tables != null
                                 ? $"طاولة رقم : {bill.tbl_Tables.No} - {bill.tbl_Tables.Name}"
                                 : (bill.RoomDevice != null
                                     ? $"جهاز رقم : {bill.RoomDevice.No} - {bill.RoomDevice.Name}"
                                     : "");

                    // 2. إضافة البارامترات إلى القاموس بأمان تام
                    repParams.Add("BillCode", billCode);
                    repParams.Add("ClientName", bill.Client_Name ?? "");
                    repParams.Add("SessionNo", sessionNo);
                    repParams.Add("MachineNo", machineName ?? currentMachine?.Name ?? "");
                    repParams.Add("Type", billTypeLocalized ?? "");
                    repParams.Add("total", (bill.FinalValue ?? 0).ToString());
                    repParams.Add("TableName", tableName);
                    repParams.Add("SalaName", salaName);
                    repParams.Add("TableNo", tableNo);
                    repParams.Add("subBill", bill.KitchenPrinted == true ? "*** ملحق للطلب (MODIFIED) ***" : "طلب جديد (NEW)");
                    repParams.Add("SalaCaptain", bill.tbl_SalaCaptain?.sc_Name ?? "");
                    repParams.Add("Final", bill.FinalValue ?? 0);
                    repParams.Add("ClientPhone", bill.Client_Phone ?? "");
                    repParams.Add("ClientAddress", bill.Client_Address ?? "");
                    repParams.Add("BillNotes", bill.Notes ?? "");
                    repParams.Add("CategoryName", "");

                    DataTable dtPrinter = d.GetDataTable($@"
                                            SELECT DISTINCT tbl_CategoriesGroupItem.GroupId
                                            FROM tbl_sale_bill_transactions
                                            INNER JOIN tbl_product ON tbl_sale_bill_transactions.Product_Id = tbl_product.Id AND tbl_sale_bill_transactions.SysK = tbl_product.SysK
                                            INNER JOIN tbl_CategoriesGroupItem ON tbl_product.Category_Id = tbl_CategoriesGroupItem.CategoryId AND tbl_product.SysK = tbl_CategoriesGroupItem.SysK
                                            WHERE ISNULL(tbl_CategoriesGroupItem.IsDeleted, 0) <> 1 AND tbl_CategoriesGroupItem.SysK = '{SysK}' 
                                            AND RelatedTransactionId IS NULL AND sale_bill_Id = N'{bill.Id}' AND tbl_sale_bill_transactions.SysK = '{SysK}'");

                    var otherProducts = await db.tbl_sale_bill_transactions
                        .Where(p => p.SysK == SysK && p.sale_bill_Id == bill.Id &&
                                    p.RelatedTransactionId == null &&
                                    p.tbl_product != null &&
                                    p.tbl_product.SysK == SysK &&
                                    p.tbl_product.tbl_categories != null &&
                                    p.tbl_product.tbl_categories.SysK == SysK &&
                                    !p.tbl_product.tbl_categories.tbl_CategoriesGroupItem.Where(x => x.IsDeleted != true && x.SysK == SysK).Any())
                        .ToListAsync();


                    int printerCount = dtPrinter.Rows.Count + (otherProducts.Count > 0 ? 1 : 0);
                    repParams.Add("MoreThanOnePrinter", printerCount > 1 ? "1" : "0");

                    foreach (DataRow row in dtPrinter.Rows)
                    {
                        if (row[0] == DBNull.Value || string.IsNullOrEmpty(row[0].ToString()))
                            continue;

                        string printer = row[0].ToString();
                        var newRepParams = new Dictionary<string, object>();

                        int groupCount = Convert.ToInt32($"select count(*) from tbl_CategoriesGroupItem where ISNULL(tbl_CategoriesGroupItem.IsDeleted, 0) <> 1 AND GroupId = N'{printer}' AND SysK = '{SysK}'".ExecuteScalar(uow.CS) ?? 0);
                        if (groupCount == 1)
                        {
                            string catName = (d.ExecuteScaler($@"select category_name from tbl_categories where Id = (select top(1) CategoryId from tbl_CategoriesGroupItem where ISNULL(tbl_CategoriesGroupItem.IsDeleted, 0) <> 1 AND GroupId = N'{printer}' AND SysK = '{SysK}') AND SysK = '{SysK}'") ?? "").ToString();
                            repParams["CategoryName"] = catName;

                            foreach (var item in repParams)
                                newRepParams[item.Key] = (item.Key == "CategoryName") ? catName : item.Value;
                        }


                        string query = $@";WITH Additions AS (
                            SELECT 
                                RelatedTransactionId,
                                SysK,
                                Name,
                                Quantity,
                                UnitPrice,
                                TotalPrice,
                                QuantityToPrint,
                                IsDeleted,
                                ROW_NUMBER() OVER (PARTITION BY RelatedTransactionId ORDER BY Id ASC) AS rn
                            FROM tbl_sale_bill_transactions
                            WHERE RelatedTransactionId IS NOT NULL
                              AND QuantityToPrint <> 0 AND SysK = '{SysK}'  -- فقط الإضافات التي لها كمية للطباعة
                        )

                        SELECT 
                            x.Id,
                            x.No,
                            -- اسم الصنف الأساسي: نضيف (ملغي) لو IsDeleted = 1
                            CASE WHEN x.IsDeleted = 1 THEN N'**ملغي**' + x.Name  ELSE x.Name END AS Name,
                            x.UnitPrice,
                            x.QuantityToPrint,
                            x.TotalPrice,
                            x.sale_bill_Id,
                            x.Notes,
                            x.deleted,             -- العمود الجديد
                            x.Category_Id,
                            x.category_name,
                            x.productNotes,

                            -- إضافة الأولى
                            CASE WHEN a1.IsDeleted = 1 THEN  N'**ملغي**' + a1.Name  ELSE a1.Name END AS FirstAdditionName,
                            a1.Quantity AS FirstAdditionQuantity,
                            a1.UnitPrice AS FirstAdditionUPrice,
                            a1.TotalPrice AS FirstAdditionTPrice,

                            -- إضافة الثانية
                            CASE WHEN a2.IsDeleted = 1 THEN   N'**ملغي**' + a2.Name  ELSE a2.Name END AS SecondAdditionName,
                            a2.Quantity AS SecondAdditionQuantity,
                            a2.UnitPrice AS SecondAdditionUPrice,
                            a2.TotalPrice AS SecondAdditionTPrice,

                            -- إضافة الثالثة
                            CASE WHEN a3.IsDeleted = 1 THEN N'**ملغي**' + a3.Name  ELSE a3.Name END AS ThirdAdditionName,
                            a3.Quantity AS ThirdAdditionQuantity,
                            a3.UnitPrice AS ThirdAdditionUPrice,
                            a3.TotalPrice AS ThirdAdditionTPrice,

                            -- إضافة الرابعة
                            CASE WHEN a4.IsDeleted = 1 THEN  N'**ملغي**' + a4.Name ELSE a4.Name END AS FourthAdditionName,
                            a4.Quantity AS FourthAdditionQuantity,
                            a4.UnitPrice AS FourthAdditionUPrice,
                            a4.TotalPrice AS FourthAdditionTPrice

                        FROM (
                            SELECT 
                                t.Id, 
                                t.No, 
                                t.Name AS Name,
                                t.UnitPrice, 
                                t.QuantityToPrint, 
                                t.TotalBeforeDiscont AS TotalPrice,
                                t.sale_bill_Id, 
                                t.Notes,

                                CASE WHEN t.IsDeleted = 1 OR t.QuantityToPrint < 0 THEN N'ملغي' ELSE '' END AS deleted,
                                p.Category_Id, 
                                c.category_name, 
                                p.Notes AS productNotes,
                                t.IsDeleted
                            FROM tbl_sale_bill_transactions t
                            INNER JOIN tbl_product p ON t.Product_Id = p.Id AND t.SysK = p.SysK
                            INNER JOIN tbl_categories c ON p.Category_Id = c.Id AND p.SysK = c.SysK
                            INNER JOIN tbl_CategoriesGroupItem g ON c.Id = g.CategoryId AND c.SysK = g.SysK
                            WHERE t.sale_bill_Id = N'{bill.Id}'
                              AND t.SysK = '{SysK}'
                              AND t.RelatedTransactionId IS NULL
                              AND ISNULL(g.IsDeleted, 0) <> 1
                              AND g.GroupId = N'{printer}'
                              AND(
                                  t.QuantityToPrint <> 0
                                  OR EXISTS(
                                      SELECT 1
                                      FROM tbl_sale_bill_transactions a
                                      WHERE a.RelatedTransactionId = t.Id
                                        AND a.QuantityToPrint <> 0
                                        AND a.SysK = t.SysK
                                  )
                              )
                        ) x
                        LEFT JOIN Additions a1 ON a1.RelatedTransactionId = x.Id AND a1.rn = 1 AND a1.SysK = x.SysK
                        LEFT JOIN Additions a2 ON a2.RelatedTransactionId = x.Id AND a2.rn = 2 AND a2.SysK = x.SysK
                        LEFT JOIN Additions a3 ON a3.RelatedTransactionId = x.Id AND a3.rn = 3 AND a3.SysK = x.SysK
                        LEFT JOIN Additions a4 ON a4.RelatedTransactionId = x.Id AND a4.rn = 4 AND a4.SysK = x.SysK

                        ORDER BY x.No;";


                        string printerName = (d.ExecuteScaler($@"select top 1 PrinterName from tbl_CategoriesGroup where ISNULL(IsDeleted, 0) <> 1 and Id=N'{printer}' AND SysK = '{SysK}'") ?? "").ToString();

                        if (d.GetDataTable(query).Rows.Count > 0)
                            printBoonToPrinter(query, uow, printerName, "KitchenBoon.rpt", "بون التجهيز", newRepParams.Count == 0 ? repParams : newRepParams, null, 1, CashedKitchenBoonReport);
                    }

                    if (otherProducts.Count > 0)
                    {

                        string query = $@";WITH Additions AS (
                            SELECT 
                                RelatedTransactionId,
                                SysK,
                                Name,
                                Quantity,
                                UnitPrice,
                                TotalPrice,
                                QuantityToPrint,
                                IsDeleted,
                                ROW_NUMBER() OVER(PARTITION BY RelatedTransactionId ORDER BY Id ASC) AS rn
                            FROM tbl_sale_bill_transactions
                            WHERE RelatedTransactionId IS NOT NULL
                              AND QuantityToPrint <> 0
                              AND SysK = '{SysK}'
                        )

                        SELECT 
                            x.Id,
                            x.No,
                            -- الصف الأساسي: نضيف (ملغي) لو IsDeleted = 1
                            CASE WHEN x.IsDeleted = 1 THEN N'**ملغي**' + x.Name  ELSE x.Name END AS Name,
                            x.UnitPrice,
                            x.QuantityToPrint,
                            x.TotalBeforeDiscont AS TotalPrice,
                            x.sale_bill_Id,
                            x.Notes,
                            p.Category_Id,
                            c.category_name,
                            p.Notes AS productNotes,

                           -- العمود الجديد
                            CASE WHEN x.QuantityToPrint < 0 THEN N'ملغي' ELSE N'' END AS deleted,


                            -- إضافة الأولى
                            CASE WHEN a1.IsDeleted = 1 THEN  N'**ملغي**' + a1.Name  ELSE a1.Name END AS FirstAdditionName,
                            a1.Quantity AS FirstAdditionQuantity,
                            a1.UnitPrice AS FirstAdditionUPrice,
                            a1.TotalPrice AS FirstAdditionTPrice,

                            -- إضافة الثانية
                            CASE WHEN a2.IsDeleted = 1 THEN  N'**ملغي**' + a2.Name ELSE a2.Name END AS SecondAdditionName,
                            a2.Quantity AS SecondAdditionQuantity,
                            a2.UnitPrice AS SecondAdditionUPrice,
                            a2.TotalPrice AS SecondAdditionTPrice,

                            -- إضافة الثالثة
                            CASE WHEN a3.IsDeleted = 1 THEN  N'**ملغي**' + a3.Name  ELSE a3.Name END AS ThirdAdditionName,
                            a3.Quantity AS ThirdAdditionQuantity,
                            a3.UnitPrice AS ThirdAdditionUPrice,
                            a3.TotalPrice AS ThirdAdditionTPrice,

                            -- إضافة الرابعة
                            CASE WHEN a4.IsDeleted = 1 THEN  N'**ملغي**'+ a4.Name  ELSE a4.Name END AS FourthAdditionName,
                            a4.Quantity AS FourthAdditionQuantity,
                            a4.UnitPrice AS FourthAdditionUPrice,
                            a4.TotalPrice AS FourthAdditionTPrice

                        FROM tbl_sale_bill_transactions x
                        LEFT JOIN tbl_product p ON x.Product_Id = p.Id AND x.SysK = p.SysK
                        LEFT JOIN tbl_categories c ON p.Category_Id = c.Id AND p.SysK = c.SysK
                        LEFT JOIN Additions a1 ON a1.RelatedTransactionId = x.Id AND a1.SysK = x.SysK AND a1.rn = 1
                        LEFT JOIN Additions a2 ON a2.RelatedTransactionId = x.Id AND a2.SysK = x.SysK AND a2.rn = 2
                        LEFT JOIN Additions a3 ON a3.RelatedTransactionId = x.Id AND a3.SysK = x.SysK AND a3.rn = 3
                        LEFT JOIN Additions a4 ON a4.RelatedTransactionId = x.Id AND a4.SysK = x.SysK AND a4.rn = 4
                        WHERE 
                            x.sale_bill_Id = N'{bill.Id}'
                            AND x.SysK = '{SysK}'
                            AND x.RelatedTransactionId IS NULL
                            AND (
                                x.QuantityToPrint <> 0
                                OR EXISTS (
                                    SELECT 1
                                    FROM tbl_sale_bill_transactions a
                                    WHERE a.RelatedTransactionId = x.Id
                                      AND a.QuantityToPrint <> 0
                                      AND a.SysK = x.SysK
                                )
                            )
                            AND p.Category_Id NOT IN (
                                SELECT CategoryId
                                FROM tbl_CategoriesGroupItem
                                WHERE ISNULL(IsDeleted, 0) <> 1
                                AND SysK = '{SysK}'
                            )
                        ORDER BY x.No;";

                        repParams["CategoryName"] = "";

                        string kitchenPrinter = d.GetDataTable($@"SELECT TOP 1 KitchenPrinter FROM tbl_cashier_machines WHERE Id={machineId ?? currentMachine.Id} AND SysK = '{SysK}'")
                            .Rows[0][0].ToString();

                        if (d.GetDataTable(query).Rows.Count > 0)
                            printBoonToPrinter(query, uow, kitchenPrinter, "KitchenBoon.rpt", "بون التجهيز", repParams, null, 1, CashedKitchenBoonReport);
                    }


                    bill.KitchenPrinted = true;
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
            }
        }
        public async Task printBoonToPrinter(string query, UnitOfWork uow,
                                  string printername,
                                  string ReportName,
                                  string Title,
                                  Dictionary<string, object> Controls,
                                  DataTable DTSubReport = null,
                                  int CopiesNumber = 1,
                                  ReportDocument CashedReport = null)
        {
            string UserName, companyName, BranchMobile, branch_address, LogoUrl, HeaderSlideUrl;

            var currentBranch = await uow.db.tbl_branches.FindAsync(uow.BranchId, uow.SysK);
            var currentUser = await uow.db.tbl_users.FindAsync(uow.UserId, uow.SysK);
            var currentMachine = await uow.db.tbl_cashier_machines.FindAsync(uow.MachineId, uow.SysK);

            companyName = currentBranch.branch_name;
            branch_address = currentBranch.branch_address;
            BranchMobile = currentBranch.branch_phone + " - " + currentBranch.branch_mobile;
            UserName = currentUser.user_name;
            string Date = DateTime.Now.ToLongDateString();
            string path = AppDomain.CurrentDomain.BaseDirectory;
            LogoUrl = Path.Combine(path, "Images", "logo.jpg");
            HeaderSlideUrl = Path.Combine(path, "Images", "header.jpg");
            if (!File.Exists(LogoUrl)) LogoUrl = "";

            ReportDocument RepDoc = new ReportDocument();
            DataTable DTReport = null;

            try
            {
                RepDoc.Load(Path.Combine(path, "rpt", ReportName));

                if (!string.IsNullOrEmpty(query))
                {
                    DTReport = d.GetDataTable(query);

                    foreach (DataColumn col in DTReport.Columns)
                        col.ReadOnly = false;

                    // ✅ تنسيق الأرقام بشكل صحيح
                    foreach (DataRow row in DTReport.Rows)
                    {
                        for (int j = 0; j < DTReport.Columns.Count; j++)
                        {
                            if (decimal.TryParse(row[j]?.ToString(), out decimal num))
                                row[j] = (num % 1 == 0) ? ((int)num).ToString() : num.ToString();
                        }
                    }

                    RepDoc.SetDataSource(DTReport);
                }

                // ✅ إعدادات التقرير العامة
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? "يمكنكم الاتصال علي الأرقام التالية " + "\n " + BranchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? "يمكنكم زيارتنا في العنوان التالي " + "\n " + branch_address : "");
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", Title ?? "بون التجهيز");
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);

                // ✅ تمرير باقي البراميترز إن وجدت
                if (Controls != null && Controls.Count > 0)
                {
                    foreach (var item in Controls)
                    {
                        try
                        {
                            RepDoc.SetParameterValue(item.Key, item.Value);
                        }
                        catch { }
                    }
                }

                // ✅ طباعة أو تصدير PDF
                if (!string.IsNullOrEmpty(printername))
                {
                    var p = new System.Drawing.Printing.PrinterSettings
                    {
                        PrinterName = printername,
                        Copies = (short)CopiesNumber
                    };
                    var ps = new System.Drawing.Printing.PageSettings { PrinterSettings = p };

                    RepDoc.PrintToPrinter(p, ps, false);
                }
                else
                {
                    string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
                    Directory.CreateDirectory(pdfDir);
                    string pdfPath = Path.Combine(pdfDir, $"{currentUser.Id}_{Path.GetFileNameWithoutExtension(ReportName)}.pdf");

                    RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
                    System.Diagnostics.Process.Start(pdfPath);
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                if (RepDoc != null)
                {
                    RepDoc.Close();
                    RepDoc.Dispose();
                }
            }
        }
        private static string GetBillTypeByLocale(string billType, string locale)
        {
            if (locale == "سعودي")
            {
                if (billType == "تيك اواي") return "سفري";
                if (billType == "دليفري") return "توصيل";
                if (billType == "صالة") return "محلي";
            }

            // افتراضي (مصري)
            return billType;
        }

        public async Task printReciveBoon(tbl_SaleBills bill, UnitOfWork uow)
        {
            var currentBranch = await uow.db.tbl_branches.FindAsync(uow.BranchId, uow.SysK);
            var currentUser = await uow.db.tbl_users.FindAsync(uow.UserId, uow.SysK);
            var currentMachine = await uow.db.tbl_cashier_machines.FindAsync(uow.MachineId, uow.SysK);

            // التحقق من نوع الفاتورة وإعدادات الفرع
            if (bill.type == "صالة" && currentBranch.CaptinOrderNotRecieveBoon == true)
                return;

            using (var db = new Entities(uow.CS))
            {
                // جلب بيانات الفرع
                string currencyName = await db.tbl_branches
                    .Where(p => p.Id == currentBranch.Id && p.SysK == SysK)
                    .Select(p => p.LogoUrl)
                    .FirstOrDefaultAsync() ?? "جنيه";

                // إعادة تحميل بيانات الفاتورة من قاعدة البيانات
                bill = await db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == bill.Id && p.SysK == SysK);
                if (bill == null) return;

                // في حالة عدم وجود معاملات فرعية (additions)

                string Query = "";
                if (bill.tbl_sale_bill_transactions.Any(p => p.RelatedTransactionId != null && p.SysK == SysK) == false)
                {
                    Query = $@"select * ,
                '' as FirstAdditionName, '' as FirstAdditionQuantity ,'' as FirstAdditionUPrice , '' as FirstAdditionTPrice ,
                '' as SecondAdditionName,'' as SecondAdditionQuantity , '' as SecondAdditionUPrice , '' as SecondAdditionTPrice   ,
                '' as ThirdAdditionName, '' as ThirdAdditionQuantity ,'' as ThirdAdditionUPrice ,'' as ThirdAdditionTPrice ,
                '' as FourthAdditionName,'' as FourthAdditionQuantity ,'' as FourthAdditionUPrice ,'' as FourthAdditionTPrice 
                 from (SELECT Id, No, Name, cast(UnitPrice as float) AS UnitPrice,
                 cast( Quantity as float)  AS Quantity, cast( TotalBeforeDiscont as float) AS TotalBeforeDiscont,
                  sale_bill_Id, Notes
                                              FROM tbl_sale_bill_transactions
                                              WHERE (IsDeleted is null or IsDeleted <> 1) and (sale_bill_Id = N'{bill.Id}' AND SysK = '{SysK}'))x
                                              ORDER BY No";
                }
                else
                {
                    Query = $@"select * , (
                                select Top 1 Name from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=1  ) as FirstAdditionName, (
                                select Top 1 Quantity from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=1  ) as FirstAdditionQuantity , (
                                select Top 1 UnitPrice from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=1  ) as FirstAdditionUPrice , (
                                select Top 1 TotalBeforeDiscont from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=1  ) as FirstAdditionTPrice 

                                 , (
                                select Top 1 Name from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=2  ) as SecondAdditionName, (
                                select Top 1 Quantity from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=2  ) as SecondAdditionQuantity , (
                                select Top 1 UnitPrice from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=2  ) as SecondAdditionUPrice , (
                                select Top 1 TotalBeforeDiscont from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=2  ) as SecondAdditionTPrice 

                                  , (
                                select Top 1 Name from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=3  ) as ThirdAdditionName, (
                                select Top 1 Quantity from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=3  ) as ThirdAdditionQuantity , (
                                select Top 1 UnitPrice from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=3  ) as ThirdAdditionUPrice , (
                                select Top 1 TotalBeforeDiscont from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=3  ) as ThirdAdditionTPrice 

                                 , (
                                select Top 1 Name from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=4  ) as FourthAdditionName, (
                                select Top 1 Quantity from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=4  ) as FourthAdditionQuantity , (
                                select Top 1 UnitPrice from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=4  ) as FourthAdditionUPrice , (
                                select Top 1 TotalBeforeDiscont from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                                 where RelatedTransactionId=x.Id AND SysK = '{SysK}') y where _No=4  ) as FourthAdditionTPrice 

                                 from (SELECT       Id, No, Name, cast( UnitPrice as float) AS UnitPrice,
                                 cast( Quantity as float)  AS Quantity, cast( TotalBeforeDiscont as float) AS TotalBeforeDiscont,
                                  sale_bill_Id, Notes
                                  FROM            tbl_sale_bill_transactions
                                  WHERE (IsDeleted is null or IsDeleted <> 1) and (sale_bill_Id = N'{bill.Id}' 
                			      and RelatedTransactionId is null AND SysK = '{SysK}'))x
                                  ORDER BY No";
                }

                // اسم الطابعة
                string recivePrinterName = d.GetDataTable(
                    $"SELECT TOP 1 Usage_Printer_Name FROM tbl_cashier_machines WHERE Id = {currentMachine.Id} AND SysK = '{SysK}'"
                ).Rows[0][0].ToString();

                // إعداد التقرير
                string sessionNo = bill.tbl_casher_sessions?.No?.ToString() ?? "";
                bool? isCountPerSession = await db.tbl_branches
                    .Where(p => p.Id == currentBranch.Id && p.SysK == SysK)
                    .Select(p => p.IsCountPerSession)
                    .FirstOrDefaultAsync();

                var repParams = new Dictionary<string, object>
                {
                    ["BillCode"] = (isCountPerSession == true
                        ? bill.CountPerSession?.ToString()
                        : bill.Count.ToString()) ?? bill.Count.ToString(),
                    ["ClientName"] = bill.Client_Name ?? "",
                    ["SessionNo"] = sessionNo,
                    ["MachineNo"] = currentMachine?.Name ?? "",
                    ["Type"] = bill.type ?? "",
                    ["TableNo"] = bill.TableId == null ? "" : bill.tbl_Tables?.No.ToString() ?? "",
                    ["total"] = bill.Total.ToString(),
                    ["Final"] = bill.FinalValue.ToString(),
                    ["subBill"] = bill.KitchenPrinted == true ? "ملحق" : "",
                    ["CurrencyName"] = currencyName,
                    ["ClientPhone"] = bill.Client_Phone ?? ""
                };

                // طباعة التقرير
                PrintAutomatic(Query, uow, recivePrinterName, "ReciveBoon.rpt", "بون الاستلام", repParams, null);
            }
        }
        public async void PrintAutomatic(
                                    string query,
                                    UnitOfWork uow,
                                    string printername,
                                    string ReportName,
                                    string Title,
                                    Dictionary<string, object> Controls,
                                    DataTable DTSubReport = null,
                                    int CopiesNumber = 1,
                                    ReportDocument CashedReport = null)
        {
            try
            {
                var currentBranch = await uow.db.tbl_branches.FindAsync(uow.BranchId, uow.SysK);
                var currentUser = await uow.db.tbl_users.FindAsync(uow.UserId, uow.SysK);
                var currentMachine = await uow.db.tbl_cashier_machines.FindAsync(uow.MachineId, uow.SysK);

                string UserName, companyName, BranchMobile, branch_address, LogoUrl, HeaderSlideUrl;

                companyName = currentBranch.branch_name;
                branch_address = currentBranch.branch_address;
                BranchMobile = currentBranch.branch_phone + " - " + currentBranch.branch_mobile;
                UserName = currentUser.user_name;
                string Date = DateTime.Now.ToLongDateString();
                string pathh = AppDomain.CurrentDomain.BaseDirectory + "/rpt/";
                LogoUrl = Path.Combine(pathh, "Images", "logo.jpg");
                HeaderSlideUrl = Path.Combine(pathh, "Images", "header.jpg");
                if (!File.Exists(LogoUrl)) LogoUrl = "";

                ReportDocument RepDoc = null;
                if (CashedReport != null)
                {
                    RepDoc = CashedReport;
                }
                else
                {
                    RepDoc = new ReportDocument();
                    RepDoc.Load(pathh + ReportName);
                }

                if (DTSubReport != null)
                {
                    RepDoc.SetDataSource(DTSubReport);
                }
                else if (!string.IsNullOrEmpty(query))
                {
                    DataTable DTReport = d.GetDataTable(query);
                    if (DTReport != null)
                    {
                        foreach (DataColumn col in DTReport.Columns)
                            col.ReadOnly = false;

                        foreach (DataRow row in DTReport.Rows)
                        {
                            for (int j = 0; j < DTReport.Columns.Count; j++)
                            {
                                if (decimal.TryParse(row[j]?.ToString(), out decimal num))
                                    row[j] = (num % 1 == 0) ? ((int)num).ToString() : num.ToString();
                            }
                        }
                        RepDoc.SetDataSource(DTReport);
                    }
                }

                // إعدادات التقرير
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? "يمكنكم الاتصال علي الأرقام التالية " + "\n " + BranchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? "يمكنكم زيارتنا في العنوان التالي " + "\n " + branch_address : "");
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", Title);
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);


                if (Controls != null && Controls.Count > 0)
                {
                    var parameterFields = RepDoc.DataDefinition.ParameterFields;
                    foreach (var item in Controls)
                    {
                        try
                        {
                            // دي أسرع لإنها بتتعامل مباشرة مع الكولكشن
                            var param = parameterFields[item.Key];
                            if (param != null)
                                RepDoc.SetParameterValue(item.Key, item.Value);
                        }
                        catch { }
                    }
                }

                if (!string.IsNullOrEmpty(printername))
                {
                    try
                    {

                        var p = new System.Drawing.Printing.PrinterSettings
                        {
                            PrinterName = printername,
                            Copies = (short)CopiesNumber
                        };
                        var ps = new System.Drawing.Printing.PageSettings { PrinterSettings = p };

                        RepDoc.PrintToPrinter(p, ps, false);
                        if (CashedReport == null)
                        {
                            RepDoc.Close();
                            RepDoc.Dispose();
                        }
                    }
                    catch
                    {
                        string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
                        Directory.CreateDirectory(reportPath);
                        //new ReportMaker.frmCrystalReportViewer(RepDoc).Show();
                    }
                }
                else
                {
                    string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
                    Directory.CreateDirectory(reportPath);
                    //new ReportMaker.frmCrystalReportViewer(RepDoc).Show();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ReportName + "\n" + ex.Message + "\n" + ex.InnerException);
            }
        }
    }

}
