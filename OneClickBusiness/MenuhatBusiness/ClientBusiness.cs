using OneClickData.Extentions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace OneClickBusiness.MenuhatBusiness
{
    public class ClientBusiness
    {
        string con;

        public ClientBusiness(string con)
        {
            this.con = con;
        }

        string clientStatementsQuery = $@"
                                union all
                                
                                select Id, AddDate as date, client_no as OperationNo,   N'رصيد افتتاحي' as Statement, '' as UnitName, Notes = '', 0 as quantity, 0 as price, case when Is_vendor = 1 then 0 else convert(float, OpenBalance) end as depitor, case when Is_customer = 1 then 0 else convert(float, OpenBalance) end as creditor, balance = 0, Id AS ClientId
                                from tbl_clients
                                where (Is_Deleted <> 1 or Is_Deleted is null) and(Id = @ClientId or @ClientId is null) and OpenBalance > 0
                                
                                union all
                                
                                select Id, Date_Time as date, No as OperationNo, case when RecievedFrom > 0 then N'سداد عميل' else N'سداد مورد' end as Statement, '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, Paidto) as depitor, convert(float, RecievedFrom) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_client_payments
                                where (IsDeleted <> 1 or IsDeleted is null) and(Client_Id = @ClientId or @ClientId is null) and (RecievedFrom > 0 or Paidto > 0)
                                

                                union all

								select ClientsDiscounts.Id as Id ,Date as date, No as OperationNo, N'(خصم عميل)' as Statement,'' as UnitName, Notes = '', 0 as quantity, 0 as price,   convert(float,0) as depitor,  convert(float,value) as creditor, balance = 0, ClientId AS ClientId
                                from ClientsDiscounts
                                where  (IsDeleted<> 1 or IsDeleted is null) and (ClientId = @ClientId or @ClientId is null) and (Value != 0) ";

        public string getClientQuery(bool isSummary = false , bool isCustomer = true)
        {
            string part = "";
            if (isSummary)
            {
                if (isCustomer)
                    part = @"select Id, Date as date, Count as OperationNo, case when is_refund = 1 then N'مرتجع بيع' else N'فاتورة بيع' end as Statement, '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when is_refund = 1 then CashPaid + VisaPaid else FinalValue end) as depitor, convert(float, case when (is_refund <> 1 or is_refund is null) or is_refund is null then CashPaid + VisaPaid else FinalValue end) as creditor, balance = 0, Client_Id AS ClientId
                         from tbl_SaleBills
                         where (IsDeleted <> 1 or IsDeleted is null) and(Client_Id = @ClientId or @ClientId is null)";
                else
                    part = @"select Id, Date as date, No as OperationNo, case when is_refund = 1 then N'مرتجع شراء' else N'فاتورة شراء' end as Statement, '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when (is_refund <> 1 or is_refund is null) or is_refund is null then Paid else FinalValue end) as depitor, convert(float, case when is_refund = 1 then Paid else FinalValue end) as creditor, balance = 0, Client_Id AS ClientId
                         from tbl_purchase_bills
                         where (IsDeleted <> 1 or IsDeleted is null) and(Client_Id = @ClientId or @ClientId is null)";
            }
            else
            {
                if (isCustomer)
                    part = @"SELECT bill.Id ,bill.Date as date, bill.Count as OperationNo, 
tx.Name + case when bill.is_refund = 1 then N'  (مرتجع بيع)  ' else N'  (بيع)  ' end as Statement, unit.Name as UnitName, Notes = '',
Convert(float,tx.Quantity) as quantity, convert(float,case when tx.Quantity = 0 then 0 else tx.TotalPrice / tx.Quantity end) as price,

convert(float ,case when is_refund = 1 then 0 else tx.TotalPrice end) as depitor,
convert(float, case when (is_refund <> 1 or is_refund is null) then 0 else tx.TotalPrice end) as creditor,

balance = 0, bill.Client_Id AS ClientId
                                FROM tbl_sale_bill_transactions as tx INNER JOIN tbl_SaleBills as bill ON tx.sale_bill_Id = bill.Id inner join tbl_units as unit on tx.UnitId = unit.Id
                                WHERE (tx.IsDeleted <> 1 or tx.IsDeleted is null) and (bill.Client_Id = @ClientId or @ClientId is null)
                                
                                union all                    
                                select Id ,Date as date, Count as OperationNo, case when is_refund = 1 then N'مصاريف توصيل مرتجع بيع' else N'مصاريف توصيل فاتورة بيع' end as Statement, '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when (is_refund <> 1 or is_refund is null) then ChargingCost else 0 end) as depitor, convert(float, case when is_refund = 1 then ChargingCost else 0 end) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_SaleBills
                                where (ChargingCost>0) and (IsDeleted <> 1 or IsDeleted is null) and (Client_Id = @ClientId or @ClientId is null) 
                                
                                union all                    
    
                                select Id ,Date as date, Count as OperationNo, case when is_refund = 1 then N'دفعة مرتجع بيع' else N'دفعة فاتورة بيع' end as Statement, '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when is_refund = 1 then CashPaid + VisaPaid else 0 end) as depitor, convert(float, case when (is_refund <> 1 or is_refund is null) then CashPaid + VisaPaid else 0 end) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_SaleBills
                                where (CashPaid + VisaPaid > 0) and (IsDeleted <> 1 or IsDeleted is null) and (Client_Id = @ClientId or @ClientId is null) ";

                else
                    part = @"SELECT 
    bill.Id,
    bill.Date as date,
    bill.No as OperationNo,
    ISNULL(Product.Name, Component.Name) + 
        CASE 
            WHEN bill.is_refund = 1 THEN N'  (مرتجع شراء)  ' 
            ELSE N'  (شراء)  ' 
        END as Statement,
    unit.Name as UnitName,
    Notes = '',
    Convert(float, tx.Quantity) as quantity,
    convert(float, CASE WHEN tx.Quantity = 0 THEN 0 ELSE tx.TotalPrice / tx.Quantity END) as price,
    convert(float, CASE WHEN (is_refund <> 1 OR is_refund IS NULL) THEN 0 ELSE tx.TotalPrice END) as depitor,
    convert(float, CASE WHEN is_refund = 1 THEN 0 ELSE tx.TotalPrice END) as creditor,
    balance = 0,
    bill.Client_Id AS ClientId
FROM 
    tbl_Purchase_Bill_Transactions as tx 
    INNER JOIN tbl_purchase_bills as bill ON tx.Bill_Id = bill.Id 
    LEFT JOIN tbl_product as Product ON Product.Id = tx.ItemId
    LEFT JOIN tbl_component as Component ON Component.Id =  tx.Component_Id
    INNER JOIN tbl_units as unit ON tx.UnitId = unit.Id
WHERE 
    (bill.Client_Id = @ClientId OR @ClientId IS NULL)

                                
                                union all                    
                                select Id ,Date as date, No as OperationNo, case when is_refund = 1 then N'مصاريف توصيل مرتجع شراء' else N'مصاريف توصيل فاتورة شراء' end as Statement, '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when is_refund = 1 then ChargingCost else 0 end) as depitor, convert(float, case when (is_refund <> 1 or is_refund is null) then ChargingCost else 0 end) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_purchase_bills
                                where (ChargingCost>0) and (IsDeleted <> 1 or IsDeleted is null) and (Client_Id = @ClientId or @ClientId is null) 
                                
                                union all                    
    
                                select Id ,Date as date, No as OperationNo, case when is_refund = 1 then N'دفعة مرتجع شراء' else N'دفعة فاتورة شراء' end as Statement, '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when (is_refund <> 1 or is_refund is null) then Paid else 0 end) as depitor, convert(float, case when is_refund = 1 then Paid else 0 end) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_purchase_bills
                                where (Paid > 0) and (IsDeleted <> 1 or IsDeleted is null) and (Client_Id = @ClientId or @ClientId is null) ";
            }

            return part + clientStatementsQuery;
        }

        public List<ClientStatement> clientStatementInDetails(string clientId, bool isCustomer = true)
        {
            try
            {
                string query = $@"declare @ClientId nvarchar(50) = N'{clientId}'  {getClientQuery(false, isCustomer)}";
                DataTable dt = query.GetDataTable(con);
                List<ClientStatement> statements =
                    (from rw in dt.AsEnumerable()
                     select new ClientStatement()
                     {
                         Id = rw["Id"].ToString(),
                         Date = Convert.ToDateTime(rw["date"]),
                         OperationNo = (rw["OperationNo"] == DBNull.Value || rw["OperationNo"] == null) ? null : (int?)Convert.ToInt32(rw["OperationNo"]),
                         Statement = rw["Statement"].ToString(),
                         UnitName = rw["UnitName"].ToString(),
                         quantity = Convert.ToDecimal(rw["quantity"]),
                         price = Convert.ToDecimal(rw["price"]),
                         depitor = Convert.ToDecimal((rw["depitor"] == DBNull.Value || rw["depitor"] == null) ? 0 : rw["depitor"]),
                         creditor = Convert.ToDecimal((rw["creditor"] == DBNull.Value || rw["creditor"] == null) ? 0 : rw["creditor"]),
                         balance = 0,
                     }).ToList();

                return statements;
            }
            catch
            {
                return new List<ClientStatement>();
            }
        }

        public List<ClientAccountSum> clientStatementInSummary(string clientId)
        {
            string query = $@"declare @ClientId nvarchar(50) = N'{clientId}' {getClientQuery(true)}";
            DataTable dt = query.GetDataTable(con);
            List<ClientAccountSum> statements =
                (from rw in dt.AsEnumerable()
                 select new ClientAccountSum()
                 {
                     Date = Convert.ToDateTime(rw["date"]),
                     OperationNo = (rw["OperationNo"] == DBNull.Value || rw["OperationNo"] == null) ? null : (int?)Convert.ToInt32(rw["OperationNo"]),
                     Statement = rw["Statement"].ToString(),
                     //UnitName = rw["UnitName"].ToString(),
                     //quantity = Convert.ToDecimal(rw["quantity"]),
                     //price = Convert.ToDecimal(rw["price"]),
                     ClientBranch = "",
                     Notes = rw["Notes"].ToString(),
                     depitor = Convert.ToDecimal((rw["depitor"] == DBNull.Value || rw["depitor"] == null) ? 0 : rw["depitor"]),
                     creditor = Convert.ToDecimal((rw["creditor"] == DBNull.Value || rw["creditor"] == null) ? 0 : rw["creditor"]),
                     balance = 0,
                 }).ToList();

            return statements;
        }

        public decimal ClientBalance(string ClientId, bool isCustomer = true/*, DateTime? dateto = null*/, string clientBranchId = null)
        {
            string query = $@"declare @ClientId nvarchar(50) = N'{ClientId}',
                                        {(clientBranchId == null ? "@ClientBranchId nvarchar(50) = NULL" : $"@ClientBranchId nvarchar(50) = N'{clientBranchId}'")} 
                            select sum(x.depitor) as depitor, sum(x.creditor) as creditor
                            from({getClientQuery()}) x";


            List<object> val = query.ExcuteMultiValueQuery(con, new List<string> { "depitor", "creditor" });
            decimal depitor = Convert.ToDecimal(val[0]);
            decimal creditor = Convert.ToDecimal(val[1]);

            if (isCustomer)
                return Math.Round(depitor - creditor, 2);

            else
                return Math.Round(creditor - depitor, 2);
        }
    }

    public class ClientStatement
    {
        public DateTime Date { get; set; }
        public string Id { get; set; }
        public int? OperationNo { get; set; }
        public string Statement { get; set; }
        public string UnitName { get; set; }
        public decimal? quantity { get; set; }
        public decimal? price { get; set; }
        public decimal? depitor { get; set; }
        public decimal? creditor { get; set; }
        public decimal? balance { get; set; }
    }

    public class ClientAccountSum
    {
        public DateTime Date { get; set; }
        public int? OperationNo { get; set; }
        public string Statement { get; set; }
        public string ClientBranch { get; set; }
        public string Notes { get; set; }
        public decimal depitor { get; set; }
        public decimal creditor { get; set; }
        public decimal balance { get; set; }
    }
}
