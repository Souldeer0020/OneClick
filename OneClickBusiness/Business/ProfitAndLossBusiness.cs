using OneClickBusiness.SearchModel;
using System.Collections.Generic;
using OneClickBusiness.Services;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.VM;
using System.Data.Entity;
using System.Linq;
using System.Data;
using System;

namespace OneClickBusiness.Business
{
    public class ProfitAndLossBusiness : BaseService
    {
        SessionBusiness sessionBusiness;
        InventoryService inventoryService;
        List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

        public ProfitAndLossBusiness(UnitOfWork uow) : base(uow)
        {
            inventoryService = new InventoryService(uow);
            sessionBusiness = new SessionBusiness(uow);
        }

        public async Task<ProfitAndLossVM> GetProfitAndLoss(ProfitAndLossSM sm)
        {
            if (sm == null)
                sm = new ProfitAndLossSM();

            DateTime dateFrom = sm?.dateFrom ?? DateTime.Today;
            DateTime dateTo = sm?.dateTo ?? DateTime.Today.AddDays(1).AddSeconds(-1);

            decimal totalSales = await GetTotalSales(dateTo, dateFrom, sm.BranchId);
            decimal totalSalesRefund = await GetTotalSalesRefund(dateTo, dateFrom, sm.BranchId);
            decimal salesBalance = totalSales - totalSalesRefund;
            decimal stockBeforeCost = await StockBalanceBeforeCost(dateFrom, sm.BranchId);
            decimal totalPurchases = await GetTotalPurchases(dateTo, dateFrom, sm.BranchId);
            decimal totalPurchasesRefund = await GetTotalPurchasesRefund(dateTo, dateFrom, sm.BranchId);
            decimal purchasesBalance = totalPurchases - totalPurchasesRefund;
            decimal allStockCost = stockBeforeCost + purchasesBalance;
            decimal stockCostAfter = await StockBalanceBeforeCost(dateTo, sm.BranchId);
            decimal salesCost = allStockCost - stockCostAfter;
            decimal profit = salesBalance - salesCost;
            decimal totalInput = await GetTotalInput(dateTo, dateFrom,sm.BranchId);
            decimal totalOutput = await GetTotalOutput(dateTo, dateFrom,sm.BranchId);
            decimal finalBalance = profit + totalInput - totalOutput;

            ProfitAndLossVM vm = new ProfitAndLossVM()
            {
                TotalSales = totalSales,
                TotalSalesRefund = totalSalesRefund,
                salesBalance = salesBalance,

                StockBeforCost = stockBeforeCost,
                TotalPurchases = totalPurchases,
                TotalPurchasesRefund = totalPurchasesRefund,
                PurchasesBalance = purchasesBalance,

                AllStockCost = allStockCost,
                StockCostAfter = stockCostAfter,

                SalesCost = salesCost,
                Profet = profit,

                TotalInput = totalInput,
                TotalOutput = totalOutput,

                FinalBalanec = finalBalance,
            };
            return vm;
        }

        private async Task<decimal> GetTotalSales(DateTime dateTo, DateTime dateFrom, int? branchId)
        {
            return await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.IsDeleted != true && p.Date < dateTo && p.Date >= dateFrom && p.is_refund != true && p.IsDone == true && (branchId == null || p.BranchId == branchId)).SumAsync(p => (decimal?)p.FinalValue) ?? 0;
        }

        private async Task<decimal> GetTotalInput(DateTime dateTo, DateTime dateFrom, int? branchId)
        {
            var boxIn = await Db.tbl_box_inout.Where(p => p.SysK == SysK && p.IsDeleted != true && p.Date < dateTo && p.Date >= dateFrom && p.Is_In == true && (branchId == null || p.tbl_casher_sessions.Branch_Id == branchId) ).SumAsync(p => (decimal?)p.Value) ?? 0;
            var payments = await Db.tbl_employees_payments.Where(p => p.SysK == SysK && p.IsDeleted != true && p.Date.Value < dateTo && p.Date.Value >= dateFrom && (branchId == null || p.BranchId == branchId)).SumAsync(p => (decimal?)p.Value) ?? 0;
            return boxIn + payments;
        }

        private async Task<decimal> GetTotalOutput(DateTime dateTo, DateTime dateFrom, int? branchId)
        {
            var expenses = await Db.tbl_expences.Where(p => p.SysK == SysK && p.Date_Time < dateTo && p.Date_Time >= dateFrom && p.IsDeleted != true && (branchId == null || p.tbl_casher_sessions.Branch_Id == branchId)).SumAsync(p => (decimal?)p.Value) ?? 0;
            var boxOut = await Db.tbl_box_inout.Where(p => p.SysK == SysK && p.IsDeleted != true && p.Date < dateTo && p.Date >= dateFrom && p.Is_In == false && (branchId == null || p.tbl_casher_sessions.Branch_Id == branchId)).SumAsync(p => (decimal?)p.Value) ?? 0;
            var salaries = await Db.tbl_salary.Where(p => p.SysK == SysK && p.IsDeleted != true && p.ReceveDate.Value < dateTo && p.ReceveDate.Value >= dateFrom && (branchId == null || p.BranchId == branchId)).SumAsync(p => (decimal?)p.ReceveValue) ?? 0;
            var advances = await Db.tbl_employee_advences.Where(p => p.SysK == SysK && p.IsDeleted != true && p.Date.Value < dateTo && p.Date.Value >= dateFrom && (branchId == null || p.BranchId == branchId)).SumAsync(p => (decimal?)p.Value) ?? 0;
            var prize = await Db.tbl_prizes_punishments.Where(p => p.SysK == SysK && p.IsDeleted != true && p.Date.Value < dateTo && p.Date.Value >= dateFrom && (branchId == null || p.BranchId == branchId)).SumAsync(p => (decimal?)p.Value) ?? 0;
            return expenses + boxOut + salaries + advances + prize;
        }

        private async Task<decimal> GetTotalSalesRefund(DateTime dateTo, DateTime dateFrom, int? branchId)
        {
            return await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.IsDeleted != true && p.Date < dateTo && p.Date >= dateFrom && p.is_refund == true && (branchId == null || p.BranchId == branchId)).SumAsync(p => (decimal?)p.FinalValue) ?? 0;
        }

        private async Task<decimal> GetTotalPurchases(DateTime dateTo, DateTime dateFrom, int? branchId)
        {
            return await Db.tbl_purchase_bills.Where(p => p.SysK == SysK && p.IsDeleted != true && p.Date < dateTo && p.Date >= dateFrom && p.Is_Refund != true && (branchId == null || p.Branch_Id == branchId)).SumAsync(p => (decimal?)p.FinalValue) ?? 0;
        }

        private async Task<decimal> GetTotalPurchasesRefund(DateTime dateTo, DateTime dateFrom, int? branchId)
        {
            return await Db.tbl_purchase_bills.Where(p => p.SysK == SysK && p.IsDeleted != true && p.Date < dateTo && p.Date >= dateFrom && p.Is_Refund == true && (branchId == null || p.Branch_Id == branchId)).SumAsync(p => (decimal?)p.FinalValue) ?? 0;
        }

        public async Task<decimal> StockBalanceBeforeCost(DateTime dateFrom, int? branchId)
        {
            dateFrom = dateFrom.Date;

            decimal total = 0;

            // 🔹 Products
            var products = await Db.tbl_product
                .AsNoTracking()
                .Where(p => p.Deleted != true && p.IsDeleted != true && p.SysK == SysK)
                .Select(p => new
                {
                    p.Id,
                    p.UnitId,
                    UnitFactor = p.tbl_units.QuantityFromParent ?? 1,
                    DefaultPrice = p.PurchasePrice ?? 0,
                    p.StockTypeIndex
                })
                .ToListAsync();

            var productIds = products.Select(p => p.Id).ToList();

            var openP = await inventoryService.GetOpenBalancesAsync(productIds, true, null, branchId);
            var movP = await inventoryService.GetMovementsAsync(productIds, dateFrom, true, null, branchId);
            var priceP = await inventoryService.GetLastPricesAsync(productIds, dateFrom, branchId, true);

            foreach (var p in products)
            {
                if (p.StockTypeIndex != 0) continue;

                total += inventoryService.CalculateItemValue(
                    p.Id,
                    p.UnitFactor,
                    p.DefaultPrice,
                    p.UnitId,
                    openP,
                    movP,
                    priceP);
            }

            // 🔹 Components
            var comps = await Db.tbl_component
                .AsNoTracking()
                .Where(c => c.IsDeleted != true && c.SysK == SysK)
                .Select(c => new
                {
                    c.Id,
                    c.UnitId,
                    UnitFactor = c.tbl_units.QuantityFromParent ?? 1,
                    DefaultPrice = c.PurchasePrice ?? 0
                })
                .ToListAsync();

            var compIds = comps.Select(c => c.Id).ToList();

            var openC = await inventoryService.GetOpenBalancesAsync(compIds, false, null, branchId);
            var movC = await inventoryService.GetMovementsAsync(compIds, dateFrom, false, null, branchId);
            var priceC = await inventoryService.GetLastPricesAsync(compIds, dateFrom, branchId, false);

            foreach (var c in comps)
            {
                total += inventoryService.CalculateItemValue(
                    c.Id,
                    c.UnitFactor,
                    c.DefaultPrice,
                    c.UnitId,
                    openC,
                    movC,
                    priceC);


            }

            return total;
        }

    }
}
