using OneClickBusiness.SearchModel;
using System.Collections.Generic;
using OneClickBusiness.Helpers;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.VM;
using OneClickData;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class RevenuesExpensesBusiness : BaseService
    {
        Functions f;
        ValidateFunctions ValidateFunctions;
        List<ServerChangeDTO> serverChangesToSend = new List<ServerChangeDTO>();

        public RevenuesExpensesBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            ValidateFunctions = new ValidateFunctions(uow);
        }

        public async Task<RevenuesExpensesVM> GetRevenuesExpenses(RevenuesExpensesSM sm)
        {
            sm.dateFrom = DateFilterHelper.NormalizeFrom(sm.dateFrom);
            sm.dateTo = DateFilterHelper.NormalizeTo(sm.dateTo);

            decimal? preBalabace = PreBalance(sm.dateFrom);

            var model = new RevenuesExpensesVM
            {
                SaleBills = Db.tbl_SaleBills
                    .Where(p => p.SysK == SysK
                             && p.Date >= sm.dateFrom
                             && p.Date <= sm.dateTo
                             && p.IsDeleted != true
                             && p.is_refund != true
                             && p.IsDone == true)
                    .Sum(p => (decimal?)p.FinalValue),

                RefundPurchase = Db.tbl_purchase_bills
                    .Where(p => p.SysK == SysK
                             && p.Date >= sm.dateFrom
                             && p.Date <= sm.dateTo
                             && p.IsDeleted != true
                             && p.Is_Refund == true)
                    .Sum(p => (decimal?)p.FinalValue),

                ClientPayments = Db.tbl_client_payments
                    .Where(p => p.SysK == SysK
                             && p.Date_Time >= sm.dateFrom
                             && p.Date_Time <= sm.dateTo
                             && p.IsDeleted != true
                             && p.tbl_clients.Is_customer == true)
                    .Sum(p => (decimal?)p.RecievedFrom),

                BoxIn = Db.tbl_box_inout
                    .Where(p => p.SysK == SysK
                             && p.Date >= sm.dateFrom
                             && p.Date <= sm.dateTo
                             && p.IsDeleted != true
                             && p.Is_In == true)
                    .Sum(p => (decimal?)p.Value),

                EmployeePayments = Db.tbl_employees_payments
                    .Where(p => p.SysK == SysK
                             && p.Date.HasValue
                             && p.Date.Value >= sm.dateFrom
                             && p.Date.Value <= sm.dateTo
                             && p.IsDeleted != true)
                    .Sum(p => (decimal?)p.Value),

                PurchaseBills = Db.tbl_purchase_bills
                    .Where(p => p.SysK == SysK
                             && p.Date >= sm.dateFrom
                             && p.Date <= sm.dateTo
                             && p.IsDeleted != true
                             && p.Is_Refund != true)
                    .Sum(p => (decimal?)p.Paid),

                RefundSaleBills = Db.tbl_SaleBills
                    .Where(p => p.SysK == SysK
                             && p.Date >= sm.dateFrom
                             && p.Date <= sm.dateTo
                             && p.IsDeleted != true
                             && p.is_refund == true
                             && p.IsDone == true)
                    .Sum(p => (decimal?)p.FinalValue),

                VendorPayments = Db.tbl_client_payments
                    .Where(p => p.SysK == SysK
                             && p.Date_Time >= sm.dateFrom
                             && p.Date_Time <= sm.dateTo
                             && p.IsDeleted != true
                             && p.tbl_clients.Is_vendor == true)
                    .Sum(p => (decimal?)p.Paidto),

                BoxOut = Db.tbl_box_inout
                    .Where(p => p.SysK == SysK
                             && p.Date >= sm.dateFrom
                             && p.Date <= sm.dateTo
                             && p.IsDeleted != true
                             && p.Is_In == false)
                    .Sum(p => (decimal?)p.Value),

                Expenses = Db.tbl_expences
                    .Where(p => p.SysK == SysK
                             && p.Date_Time >= sm.dateFrom
                             && p.Date_Time <= sm.dateTo
                             && p.IsDeleted != true)
                    .Sum(p => (decimal?)p.Value),

                EmployeeSalaries = Db.tbl_salary
                    .Where(p => p.SysK == SysK
                             && p.ReceveDate.HasValue
                             && p.IsDeleted != true
                             && p.ReceveDate.Value >= sm.dateFrom
                             && p.ReceveDate.Value <= sm.dateTo
                             && p.IsDeleted != true)
                    .Sum(p => (decimal?)p.ReceveValue),

                EmployeeAdvance = Db.tbl_employee_advences
                    .Where(p => p.SysK == SysK
                             && p.Date.HasValue
                             && p.Date.Value >= sm.dateFrom
                             && p.Date.Value <= sm.dateTo
                             && p.IsDeleted != true)
                    .Sum(p => (decimal?)p.Value),

                EmployeePrize = Db.tbl_prizes_punishments
                    .Where(p => p.SysK == SysK
                             && p.Date.HasValue
                             && p.Date.Value >= sm.dateFrom
                             && p.Date.Value <= sm.dateTo
                             && p.IsDeleted != true
                             && p.IsPrize == true)
                    .Sum(p => (decimal?)p.Value),

                PreBalance = preBalabace
            };

            model.EmployeesAdvanceAndPrize =
                (model.EmployeeAdvance ?? 0) +
                (model.EmployeePrize ?? 0);

            model.TotalInput =
                (model.SaleBills ?? 0) +
                (model.RefundPurchase ?? 0) +
                (model.ClientPayments ?? 0) +
                (model.BoxIn ?? 0) +
                (model.EmployeePayments ?? 0);

            model.TotalOutput =
                (model.PurchaseBills ?? 0) +
                (model.RefundSaleBills ?? 0) +
                (model.VendorPayments ?? 0) +
                (model.BoxOut ?? 0) +
                (model.Expenses ?? 0) +
                (model.EmployeeSalaries ?? 0);

            model.FinalBalance =
                (model.PreBalance ?? 0) +
                (model.TotalInput ?? 0) -
                (model.TotalOutput ?? 0);

            return model;
        }

        private decimal? PreBalance(DateTime? dtpFrom)
        {
            var saleBills = Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.Date <= dtpFrom && p.IsDeleted != true && p.is_refund != true && p.IsDone == true).ToList().Sum(p => p.FinalValue ?? 0);
            var refundPurchase = Db.tbl_purchase_bills.Where(p => p.SysK == SysK && p.Date <= dtpFrom && p.IsDeleted != true && p.Is_Refund == true).ToList().Sum(p => p.FinalValue ?? 0);
            var clientPayments = Db.tbl_client_payments.Where(p => p.SysK == SysK && p.Date_Time <= dtpFrom && p.IsDeleted != true && p.tbl_clients.Is_customer == true).ToList().Sum(p => Convert.ToDecimal(p.RecievedFrom));
            var boxIn = Db.tbl_box_inout.Where(p => p.SysK == SysK && p.Date <= dtpFrom && p.IsDeleted != true && p.Is_In == true).ToList().Sum(p => Convert.ToDecimal(p.Value));
            var employeePayments = Db.tbl_employees_payments.Where(p => p.SysK == SysK && p.Date.Value <= dtpFrom && p.IsDeleted != true).ToList().Sum(p => Convert.ToDecimal(p.Value));

            var purchasebills = Db.tbl_purchase_bills.Where(p => p.SysK == SysK && p.Date <= dtpFrom && p.IsDeleted != true && p.Is_Refund != true).ToList().Sum(p => p.FinalValue ?? 0);
            var refundSale = Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.Date <= dtpFrom && p.IsDeleted != true && p.is_refund == true && p.IsDone == true).ToList().Sum(p => p.FinalValue ?? 0);
            var vendorPayments = Db.tbl_client_payments.Where(p => p.SysK == SysK &&  p.Date_Time <= dtpFrom && p.IsDeleted != true && p.tbl_clients.Is_vendor == true).ToList().Sum(p => Convert.ToDecimal(p.Paidto));
            var boxOut = Db.tbl_box_inout.Where(p => p.SysK == SysK && p.Date <= dtpFrom && p.IsDeleted != true && p.Is_In == false).ToList().Sum(p => Convert.ToDecimal(p.Value));
            var expenses = Db.tbl_expences.Where(p => p.SysK == SysK && p.Date_Time <= dtpFrom && p.IsDeleted != true).ToList().Sum(p => Convert.ToDecimal(p.Value));
            var employeeAdvance = Db.tbl_employee_advences.Where(p => p.SysK == SysK && p.Date.Value <= dtpFrom && p.IsDeleted != true).ToList().Sum(p => Convert.ToDecimal(p.Value));
            var employeeSalaries = Db.tbl_salary.Where(p => p.SysK == SysK && p.ReceveDate.Value <= dtpFrom).ToList().Sum(p => Convert.ToDecimal(p.ReceveValue));

            var PreBalance = (saleBills + refundPurchase + clientPayments + boxIn + employeePayments) - (purchasebills + refundSale + vendorPayments + boxOut + expenses + employeeAdvance + employeeSalaries);
            
            return PreBalance;
        }
    }
}

