using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickData.Extentions;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System;
using OneClickBusiness.Helpers;
using System.Runtime.Remoting;

namespace OneClickBusiness.Business
{
    public class PartnersBusiness : BaseService
    {
        Functions f = new Functions();
        MoneySafeTransacionsBusiness moneyTrxBus = null;

        public PartnersBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            moneyTrxBus = new MoneySafeTransacionsBusiness(uow);
        }

        public async Task<PagedResponse<PartnerVM, PartnerSummaryVM>> GetAllPartnersAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null) dto = new PaginationDTO();

            var query = Db.Partners
                .Include(x => x.PartnerTransactions)
                .Where(x => x.IsDeleted != true && x.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(x => x.PartnerName.Contains(search) || x.PartnerCode.Contains(search));
            }

            int totalCounts = await query.CountAsync();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                bool dir = sortingDto.Dir;
                switch (sortingDto.ColumnName.ToLower())
                {
                    case "partnercode":
                        query = dir ? query.OrderBy(x => x.PartnerCode) : query.OrderByDescending(x => x.PartnerCode);
                        break;
                    case "partnername":
                        query = dir ? query.OrderBy(x => x.PartnerName) : query.OrderByDescending(x => x.PartnerName);
                        break;
                    case "phone":
                        query = dir ? query.OrderBy(x => x.Phone) : query.OrderByDescending(x => x.Phone);
                        break;
                    case "sharepercentage":
                        query = dir ? query.OrderBy(x => x.SharePercentage) : query.OrderByDescending(x => x.SharePercentage);
                        break;
                    case "openbalance":
                        query = dir ? query.OrderBy(x => x.OpenBalance) : query.OrderByDescending(x => x.OpenBalance);
                        break;
                    default:
                        query = query.OrderBy(x => x.PartnerCode);
                        break;
                }
            }
            else
            {
                query = query.OrderBy(x => x.PartnerCode);
            }

            var rawData = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            var data = rawData.Select(p =>
            {
                decimal deposits = p.PartnerTransactions != null
                    ? p.PartnerTransactions.Where(x => x.IsDeleted != true && x.SysK == SysK && (x.TrxType == 1 || x.TrxType == 3)).Sum(x => (decimal?)x.Amount) ?? 0
                    : 0;

                decimal withdrawals = p.PartnerTransactions != null
                    ? p.PartnerTransactions.Where(x => x.IsDeleted != true && x.SysK == SysK && x.TrxType == 2).Sum(x => (decimal?)x.Amount) ?? 0
                    : 0;

                decimal net = p.OpenBalance + deposits - withdrawals;

                return new PartnerVM
                {
                    Id = p.Id,
                    PartnerCode = p.PartnerCode,
                    PartnerName = p.PartnerName,
                    Phone = p.Phone,
                    Address = p.Address,
                    SharePercentage = p.SharePercentage,
                    OpenBalance = p.OpenBalance,
                    TotalDeposits = deposits,
                    TotalWithdrawals = withdrawals,
                    NetBalance = net,
                    Notes = p.Notes
                };
            }).ToList();

            // Calculate global summary for the filtered partners
            var partnerIds = await query.Select(x => x.Id).ToListAsync();

            decimal totalOpenBalance = 0;
            decimal totalSharePercentage = 0;
            decimal totalDeposits = 0;
            decimal totalWithdrawals = 0;

            if (partnerIds.Any())
            {
                totalOpenBalance = await query.SumAsync(x => (decimal?)x.OpenBalance) ?? 0;
                totalSharePercentage = await query.SumAsync(x => (decimal?)x.SharePercentage) ?? 0;

                var trxSums = await Db.PartnerTransactions
                    .Where(t => t.IsDeleted != true && t.SysK == SysK && partnerIds.Contains(t.PartnerId))
                    .GroupBy(t => t.TrxType)
                    .Select(g => new { TrxType = g.Key, Total = g.Sum(x => (decimal?)x.Amount) ?? 0 })
                    .ToListAsync();

                totalDeposits = trxSums.Where(x => x.TrxType == 1 || x.TrxType == 3).Sum(x => x.Total);
                totalWithdrawals = trxSums.Where(x => x.TrxType == 2).Sum(x => x.Total);
            }

            decimal totalNetBalance = totalOpenBalance + totalDeposits - totalWithdrawals;

            var summary = new PartnerSummaryVM
            {
                PartnersCount = totalCounts,
                TotalOpenBalance = totalOpenBalance,
                TotalDeposits = totalDeposits,
                TotalWithdrawals = totalWithdrawals,
                TotalNetBalance = totalNetBalance,
                TotalSharePercentage = totalSharePercentage
            };

            f.InsertIntoLog("Partners", "حسابات الشركاء", "عرض", "عرض سجل الشركاء", null, null, null, UserId, SessionId, SysK);

            return PagedResponse<PartnerVM, PartnerSummaryVM>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public async Task AddEditPartnerAsync(PartnerDTO dto)
        {
            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    Partner partner;
                    bool isNew = string.IsNullOrEmpty(dto.Id);

                    if (isNew)
                    {
                        partner = new Partner
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = SysK,
                            PartnerCode = dto.PartnerCode,
                            PartnerName = dto.PartnerName,
                            Phone = dto.Phone,
                            Address = dto.Address,
                            SharePercentage = dto.SharePercentage,
                            OpenBalance = dto.OpenBalance,
                            Notes = dto.Notes,
                            IsDeleted = false,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = dto.UserId
                        };
                        Db.Partners.Add(partner);
                    }
                    else
                    {
                        partner = await Db.Partners.FirstOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK);
                        if (partner == null)
                            throw new NotFoundException(Messages.ItemNotFound);

                        partner.PartnerCode = dto.PartnerCode;
                        partner.PartnerName = dto.PartnerName;
                        partner.Phone = dto.Phone;
                        partner.Address = dto.Address;
                        partner.SharePercentage = dto.SharePercentage;
                        partner.OpenBalance = dto.OpenBalance;
                        partner.Notes = dto.Notes;
                        partner.LastActionUserId = dto.UserId;
                        partner.LastModifiedDate = DateTime.Now;
                    }

                    await Db.SaveChangesAsync();
                    trans.Commit();

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "Partners",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", partner.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    f.InsertIntoLog("Partners", "حسابات الشركاء", isNew ? "إضافة" : "تعديل",
                        isNew ? $"إضافة شريك جديد: {partner.PartnerName}" : $"تعديل بيانات الشريك: {partner.PartnerName}",
                        null, null, partner.Id, dto.UserId, null, SysK);
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        public async Task AddPartnerTransactionAsync(PartnerTrxDTO dto)
        {
            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    if (string.IsNullOrEmpty(dto.Id))
                        dto.Id = Guid.NewGuid().ToString();

                    int nextNo = (await Db.PartnerTransactions.Where(x => x.SysK == SysK).MaxAsync(x => (int?)x.No) ?? 0) + 1;

                    var trx = new PartnerTransaction
                    {
                        Id = dto.Id,
                        SysK = SysK,
                        PartnerId = dto.PartnerId,
                        No = nextNo,
                        TrxDate = dto.TrxDate,
                        TrxType = dto.TrxType,
                        Amount = dto.Amount,
                        Notes = dto.Notes,
                        IsDeleted = false,
                        CreatedDate = DateTime.Now,
                        CreatedUserId = dto.UserId
                    };

                    Db.PartnerTransactions.Add(trx);
                    await Db.SaveChangesAsync();

                    #region Safe Transaction (ربط الحركة بالخزينة)
                    if (dto.safes != null && dto.safes.Count > 0 && dto.Amount > 0)
                    {
                        int nextSafeNo = (await Db.tbl_MoneySafeTrxs.Where(x => x.SysK == SysK).MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        foreach (var safe in dto.safes)
                        {
                            // TrxType: 1 (إيداع رأس مال) أو 3 (توزيع أرباح) تعتبر وارد للخزينة أو منصرف حسب السياق. 
                            // لنفترض: 1 إيداع (قبض للخزينة MoneyIn)، 2 مسحوبات (صرف من الخزينة MoneyOut)
                            bool isMoneyIn = (dto.TrxType == 1);

                            var safeTrx = new tbl_MoneySafeTrxs
                            {
                                Id = Guid.NewGuid().ToString(),
                                No = nextSafeNo++,
                                ConstraintId = isMoneyIn ? "1" : "2",
                                MoneyIn = isMoneyIn ? dto.Amount : 0,
                                MoneyOut = !isMoneyIn ? dto.Amount : 0,
                                PartnerId = dto.PartnerId,
                                CasherMachineId = MachineId,
                                Date = dto.TrxDate,
                                Notes = $"حركة شريك رقم {trx.No} - {dto.Notes}",
                                SafeId = safe.SafeId,
                                SessionId = dto.Session_Id,
                                UserId = dto.UserId,
                                InsertDate = DateTime.Now,
                                IsDeleted = false,
                                SysK = SysK
                            };

                            Db.tbl_MoneySafeTrxs.Add(safeTrx);

                            ServerChanges.SaveServerChanges(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_MoneySafeTrxs",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safeTrx.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                        await Db.SaveChangesAsync();
                    }
                    #endregion

                    trans.Commit();

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "PartnerTransactions",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    f.InsertIntoLog("PartnerTransactions", "حركات الشركاء", "إضافة",
                        $"تسجيل حركة شريك بمبلغ {dto.Amount}", null, null, trx.Id, dto.UserId, dto.Session_Id, SysK);
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeletePartnerAsync(string partnerId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    // 1. جلب الشريك
                    var partner = await Db.Partners
                        .SingleOrDefaultAsync(p => p.Id == partnerId && p.SysK == SysK && p.IsDeleted != true);

                    if (partner == null)
                        return false;

                    // 2. حذف منطقي للشريك
                    partner.IsDeleted = true;
                    partner.LastActionUserId = UserId;
                    partner.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    #region Delete Associated MoneySafeTrxs (حذف حركات الخزينة المرتبطة بالشريك إن وجدت)
                    var safes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.PartnerId == partner.Id && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var safe in safes)
                    {
                        await moneyTrxBus.DeleteAsync(safe.Id);

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safe.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }
                    #endregion

                    // 3. حذف منطقي لحركات الشريك المالية المرتبطة به
                    var partnerTrxs = await Db.PartnerTransactions
                        .Where(p => p.PartnerId == partner.Id && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var trx in partnerTrxs)
                    {
                        trx.IsDeleted = true;
                        trx.LastActionUserId = UserId;
                        trx.LastModifiedDate = DateTime.Now;

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "PartnerTransactions",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();
                    transaction.Commit();

                    // 4. إضافة أمر المزامنة للشريك نفسه
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "Partners",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", partner.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // تنفيذ المزامنة
                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    // 5. تسجيل الحدث في الـ Log
                    f.InsertIntoLog(
                        "Partners",
                        "حسابات الشركاء",
                        "حذف",
                        $"تم حذف الشريك: {partner.PartnerName}",
                        null,
                        null,
                        partner.Id,
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw new ServerException(Messages.ErrorWhileDeleting);
                }
            }
        }

        public async Task<PartnerDTO> GetPartnerByIdAsync(string id)
        {
            var p = await Db.Partners.FirstOrDefaultAsync(x => x.Id == id && x.SysK == SysK && x.IsDeleted != true);
            if (p == null) return null;
            return new PartnerDTO
            {
                Id = p.Id,
                PartnerCode = p.PartnerCode,
                PartnerName = p.PartnerName,
                Phone = p.Phone,
                Address = p.Address,
                SharePercentage = p.SharePercentage,
                OpenBalance = p.OpenBalance,
                Notes = p.Notes
            };
        }

        public async Task<string> GetNextPartnerCodeAsync()
        {
            var partners = await Db.Partners.Where(x => x.SysK == SysK).Select(x => x.PartnerCode).ToListAsync();
            int maxCode = 0;
            foreach (var code in partners)
            {
                if (!string.IsNullOrWhiteSpace(code))
                {
                    var digits = new string(code.Where(char.IsDigit).ToArray());
                    if (int.TryParse(digits, out int num) && num > maxCode)
                    {
                        maxCode = num;
                    }
                }
            }
            return $"P-{(maxCode + 1):D2}";
        }

        public async Task<List<PartnerTrxVM>> GetPartnerTransactionsAsync(string partnerId)
        {
            var trxs = await Db.PartnerTransactions
                .Include(x => x.Partner)
                .Where(x => x.PartnerId == partnerId && x.IsDeleted != true && x.SysK == SysK)
                .OrderByDescending(x => x.TrxDate)
                .ThenByDescending(x => x.No)
                .ToListAsync();

            var safeTrxs = await Db.tbl_MoneySafeTrxs
                .Include(x => x.tbl_MoneySafes)
                .Where(x => x.PartnerId == partnerId && x.IsDeleted != true && x.SysK == SysK)
                .ToListAsync();

            return trxs.Select(x =>
            {
                string typeName = "أخرى";
                if (x.TrxType == 1) typeName = "إيداع رأس مال";
                else if (x.TrxType == 2) typeName = "مسحوبات";
                else if (x.TrxType == 3) typeName = "توزيع أرباح";

                var relatedSafe = safeTrxs.FirstOrDefault(s => s.Date.Date == x.TrxDate.Date && (s.MoneyIn == x.Amount || s.MoneyOut == x.Amount));

                return new PartnerTrxVM
                {
                    Id = x.Id,
                    PartnerId = x.PartnerId,
                    PartnerName = x.Partner?.PartnerName,
                    No = x.No,
                    TrxDate = x.TrxDate,
                    TrxType = x.TrxType,
                    TrxTypeName = typeName,
                    Amount = x.Amount,
                    Notes = x.Notes,
                    SafeName = relatedSafe?.tbl_MoneySafes?.Name ?? "-"
                };
            }).ToList();
        }
        #region Partners Report
        public async Task<ReportDTO> GetPartnersReportAsync(
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetAllPartnersAsync(dto, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<PartnerVM>();

            var pairs = new Dictionary<string, object>
    {
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "PartnersCount", (result?.Summary?.PartnersCount ?? rows.Count).ToString() },
        { "TotalOpenBalance", (result?.Summary?.TotalOpenBalance ?? 0m).ToString("0.##") },
        { "TotalDeposits", (result?.Summary?.TotalDeposits ?? 0m).ToString("0.##") },
        { "TotalWithdrawals", (result?.Summary?.TotalWithdrawals ?? 0m).ToString("0.##") },
        { "TotalNetBalance", (result?.Summary?.TotalNetBalance ?? 0m).ToString("0.##") },
        { "TotalSharePercentage", (result?.Summary?.TotalSharePercentage ?? 0m).ToString("G29") + "%" }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "PartnersReport_AR.rpt" : "PartnersReport_EN.rpt",
                ReportTitle = isArabic ? "تقرير حسابات الشركاء" : "Partners Accounts Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
    }
}