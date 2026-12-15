using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickBusiness.Helpers;
using System.Runtime.Remoting;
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

namespace OneClickBusiness.Business
{
    public class MoneySafeTransacionsBusiness : BaseService
    {
        Functions f;
        List<ServerChangeDTO> serverChangesToSend = new List<ServerChangeDTO>();

        public MoneySafeTransacionsBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        #region Helper Methods

        private async Task<int> GetNextNoAsync(Entities db, string sysK)
        {
            return (await db.tbl_MoneySafeTrxs
                .Where(x => x.SysK == sysK)
                .Select(x => (int?)x.No)
                .MaxAsync() ?? 0) + 1;
        }

        private void AddServerChange(List<ServerChangeDTO> list, ServerAction action, string tableName, string id)
        {
            list.Add(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = action,
                tableName = tableName,
                keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", id)
                },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = SysK
            });
        }

        private async Task HandleTransferToNormalAsync(tbl_MoneySafeTrxs obj, List<ServerChangeDTO> serverChanges)
        {
            var transferTo = await Db.tbl_MoneySafeTrxs
                .FirstOrDefaultAsync(p => p.SafeTrx == obj.SafeTrx && p.Id != obj.Id && p.SysK == SysK && p.IsDeleted != true);

            if (transferTo != null)
            {
                transferTo.IsDeleted = true;
                transferTo.LastModifiedDate = DateTime.Now;
                transferTo.LastActionUserId = UserId;
                AddServerChange(serverChanges, ServerAction.Delete, "tbl_MoneySafeTrxs", transferTo.Id);
            }
        }

        private async Task HandleTransferToTransferAsync(tbl_MoneySafeTrxs obj, MoneySafesTrxsDto dto, List<ServerChangeDTO> serverChanges)
        {
            var transferTo = await Db.tbl_MoneySafeTrxs
                .FirstOrDefaultAsync(p => p.SafeTrx == obj.SafeTrx && p.Id != obj.Id && p.SysK == SysK && p.IsDeleted != true);

            if (transferTo != null)
            {
                transferTo.CasherMachineId = dto.BoxId;
                transferTo.ConstraintId = dto.MoneySafeOperationId;
                transferTo.SessionId = dto.BoxSessionId;
                transferTo.Date = dto.Date;
                transferTo.MoneyIn = dto.Money;
                transferTo.MoneyOut = 0;
                transferTo.SafeId = dto.SecondarySafeId;
                transferTo.SecondarySafeId = dto.SafeId;
                transferTo.Notes = dto.Notes;
                transferTo.LastModifiedDate = DateTime.Now;
                transferTo.LastActionUserId = UserId;
                AddServerChange(serverChanges, ServerAction.Update, "tbl_MoneySafeTrxs", transferTo.Id);
            }
        }

        private async Task HandleNormalToTransferAsync(MoneySafesTrxsDto dto, string safeTrx, List<ServerChangeDTO> serverChanges)
        {
            int nextNo = await GetNextNoAsync(Db, SysK);

            var transferTo = new tbl_MoneySafeTrxs
            {
                Id = Guid.NewGuid().ToString(),
                No = nextNo,
                CasherMachineId = dto.BoxId,
                ConstraintId = dto.MoneySafeOperationId,
                SessionId = dto.BoxSessionId,
                Date = dto.Date,
                MoneyIn = dto.Money,
                MoneyOut = 0,
                SafeTrx = safeTrx,
                SafeId = dto.SecondarySafeId,
                SecondarySafeId = dto.SafeId,
                Notes = dto.Notes,
                CreatedUserId = UserId,
                CreatedDate = DateTime.Now,
                InsertDate = DateTime.Now,
                IsDeleted = false,
                SysK = SysK
            };

            Db.tbl_MoneySafeTrxs.Add(transferTo);
            AddServerChange(serverChanges, ServerAction.Insert, "tbl_MoneySafeTrxs", transferTo.Id);
        }

        // ✅ حذف SaveChanges من هنا
        private async Task HandleBoxInOutAsync(tbl_MoneySafeTrxs obj, decimal moneyIn, decimal moneyOut, List<ServerChangeDTO> serverChanges)
        {
            // Delete Old BoxInOut
            var relatedInOut = await Db.tbl_box_inout
                .FirstOrDefaultAsync(p =>
                    p.SafeTrxID == obj.Id &&
                    p.SysK == SysK &&
                    p.IsDeleted != true);

            if (relatedInOut != null)
            {
                relatedInOut.IsDeleted = true;
                relatedInOut.LastModifiedDate = DateTime.Now;
                relatedInOut.LastActionUserId = UserId;
                AddServerChange(serverChanges, ServerAction.Delete, "tbl_box_inout", relatedInOut.Id);
            }

            // Insert BoxInOut
            if (obj.ConstraintId == "1" || obj.ConstraintId == "2")
            {
                int nextNo = (await Db.tbl_box_inout
                    .Where(x => x.SysK == SysK)
                    .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                var inout = new tbl_box_inout
                {
                    Id = Guid.NewGuid().ToString(),
                    Date = obj.Date,
                    Value = obj.ConstraintId == "2" ? moneyOut : moneyIn,
                    Is_In = obj.ConstraintId == "2",
                    No = nextNo,
                    Side = "",
                    IsDeleted = false,
                    SafeTrxID = obj.Id,
                    Session_Id = obj.SessionId,
                    CreatedDate = DateTime.Now,
                    CreatedUserId = UserId,
                    SysK = SysK
                };

                Db.tbl_box_inout.Add(inout);
                obj.BoxInOutId = inout.Id;

                AddServerChange(serverChanges, ServerAction.Insert, "tbl_box_inout", inout.Id);
                AddServerChange(serverChanges, ServerAction.Update, "tbl_MoneySafeTrxs", obj.Id);
            }

            // ❌ حذف SaveChanges من هنا - يتم استدعاؤه مرة واحدة في الدالة الرئيسية
        }

        #endregion

        #region Public Methods

        public async Task<PagedResponse<MoneySafesTrxsVM>> GetAllAsync(PaginationDTO dto, MoneySafeTRansactionSM SM, SortingDto sortingDto = null)
        {
            try
            {
                if (dto == null)
                    dto = new PaginationDTO();

                if (SM == null)
                    SM = new MoneySafeTRansactionSM();

                var query = Db.tbl_MoneySafeTrxs.Where(x => x.IsDeleted != true && x.SysK == SysK);

                if (!string.IsNullOrEmpty(SM.SafeId))
                    query = query.Where(x => x.SafeId == SM.SafeId);

                if (!string.IsNullOrEmpty(SM.OperationId))
                    query = query.Where(x => x.ConstraintId == SM.OperationId);

                DateTime? fromDate = DateFilterHelper.NormalizeFrom(SM.FromDate);
                DateTime? toDate = DateFilterHelper.NormalizeTo(SM.ToDate);

                if (fromDate.HasValue)
                    query = query.Where(x => x.Date >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(x => x.Date <= toDate.Value);

                if (!string.IsNullOrWhiteSpace(dto.Search))
                {
                    var search = dto.Search.Trim();
                    query = query.Where(x =>
                        x.Notes.Contains(search) ||
                        x.SafeNotes.Contains(search));
                }

                var total = await query.CountAsync();

                // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
                if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
                {
                    if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                    {
                        query = query.OrderByDynamic("No", sortingDto.Dir);
                    }
                    else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                    {
                        query = query.OrderByDynamic("Date", sortingDto.Dir);
                    }
                    else if (sortingDto.ColumnName.Equals("SafeName", StringComparison.OrdinalIgnoreCase))
                    {
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.tbl_MoneySafes.Name)
                            : query.OrderByDescending(p => p.tbl_MoneySafes.Name);
                    }
                    else if (sortingDto.ColumnName.Equals("ConstraintName", StringComparison.OrdinalIgnoreCase))
                    {
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.tbl_MoneySafeConstraints.Name)
                            : query.OrderByDescending(p => p.tbl_MoneySafeConstraints.Name);
                    }
                    else if (sortingDto.ColumnName.Equals("MoneyIn", StringComparison.OrdinalIgnoreCase))
                    {
                        query = query.OrderByDynamic("MoneyIn", sortingDto.Dir);
                    }
                    else if (sortingDto.ColumnName.Equals("MoneyOut", StringComparison.OrdinalIgnoreCase))
                    {
                        query = query.OrderByDynamic("MoneyOut", sortingDto.Dir);
                    }
                    else
                    {
                        query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                    }
                }
                else
                {
                    query = query.OrderByDescending(x => x.No);
                }

                var rawData = await query
                    .Skip((dto.Page - 1) * dto.PageSize)
                    .Take(dto.PageSize)
                    .Select(x => new
                    {
                        x.Id,
                        x.No,
                        x.Date,
                        MachineName = x.tbl_cashier_machines.Name,
                        SafeId = x.tbl_MoneySafes.Id,
                        SafeName = x.tbl_MoneySafes.Name,
                        x.SecondarySafeId,
                        x.SafeNotes,
                        ConstraintName = x.tbl_MoneySafeConstraints.Name,
                        ConstraintNameEn = x.tbl_MoneySafeConstraints.NameEn,
                        ConstraintId = x.ConstraintId,
                        x.MoneyIn,
                        x.MoneyOut,
                        Session = x.tbl_casher_sessions.No.ToString(),
                        x.Notes,
                    })
                    .ToListAsync();

                var data = rawData.Select(x => new MoneySafesTrxsVM
                {
                    Id = x.Id,
                    No = x.No,
                    Date = x.Date.ToShortDateString(),
                    Time = x.Date.ToShortTimeString(),
                    MachineName = x.MachineName,
                    SafeId = x.SafeId,
                    SafeName = x.SafeName,
                    SecondarySafeId = x.SecondarySafeId,
                    SafeNotes = x.SafeNotes,
                    ConstraintName = x.ConstraintName.GetLocalized(x.ConstraintNameEn),
                    ConstraintId = x.ConstraintId,
                    MoneyIn = x.MoneyIn,
                    MoneyOut = x.MoneyOut,
                    Session = x.Session,
                    Notes = x.Notes,
                }).ToList();

                return PagedResponse<MoneySafesTrxsVM>.Create(data, dto.Page, dto.PageSize, total);
            }
            catch
            {
                throw new ServerException(Messages.ErrorLoadingData);
            }
        }
        public async Task<bool> CanEditTransactionAsync(string id)
        {
            return await Db.tbl_MoneySafeTrxs
                .AnyAsync(p =>
                    p.Id == id &&
                    p.IsDeleted != true &&
                    p.SysK == SysK &&
                    p.BillId == null &&
                    p.ExpencesId == null &&
                    p.ClientPaymentId == null &&
                    p.EmpAdvencesId == null &&
                    p.EmpPaymentsId == null);
        }

        public async Task<bool> CanModifyTransactionAsync(string id)
        {
            return await Db.tbl_MoneySafeTrxs
                .AnyAsync(p =>
                    p.Id == id &&
                    p.IsDeleted != true &&
                    p.SysK == SysK &&
                    p.BillId == null &&
                    p.ExpencesId == null &&
                    p.ClientPaymentId == null &&
                    p.EmpAdvencesId == null &&
                    p.EmpPaymentsId == null);
        }

        public MoneySafesTrxsVM GetByID(string safeTrId)
        {
            var query = Db.tbl_MoneySafeTrxs
                .Include(x => x.tbl_MoneySafes)
                .Where(p => p.Id == safeTrId && p.IsDeleted != true && p.SysK == SysK);

            var data = query.AsEnumerable().Select(p => new MoneySafesTrxsVM
            {
                Id = p.Id,
                No = p.No,
                Date = p.Date.ToShortDateString(),
                Time = p.Date.ToShortTimeString(),
                MachineName = p.tbl_cashier_machines != null ? p.tbl_cashier_machines.Name : "",
                SafeId = p.tbl_MoneySafes != null ? p.tbl_MoneySafes.Id : "",
                SafeName = p.tbl_MoneySafes != null ? p.tbl_MoneySafes.Name : "",
                SecondarySafeId = p.SecondarySafeId,
                ConstraintName = p.tbl_MoneySafeConstraints != null ? p.tbl_MoneySafeConstraints.Name : "",
                ConstraintNameEn = p.tbl_MoneySafeConstraints != null ? p.tbl_MoneySafeConstraints.NameEn : "",
                ConstraintId = p.ConstraintId,
                MoneyIn = p.MoneyIn,
                MoneyOut = p.MoneyOut,
                Session = p.tbl_casher_sessions != null ? p.tbl_casher_sessions.No.ToString() : "",
                Notes = p.Notes
            }).FirstOrDefault();

            if (data != null && data.ConstraintId == "7" && data.MoneyIn > 0)
            {
                var tempSafeId = data.SafeId;
                data.SafeId = data.SecondarySafeId;
                data.SecondarySafeId = tempSafeId;
                data.SafeName = Db.tbl_MoneySafes
                    .Where(x => x.Id == data.SafeId && x.SysK == SysK && x.IsDeleted != true)
                    .Select(x => x.Name)
                    .FirstOrDefault();
                data.MoneyOut = data.MoneyIn;
                data.MoneyIn = 0;
            }

            return data;
        }

        public async Task<int> GetNoAsync()
        {
            return (await Db.tbl_MoneySafeTrxs
                .Where(x => x.SysK == SysK)
                .Select(x => (int?)x.No)
                .MaxAsync() ?? 0) + 1;
        }

        public async Task<bool> AddEditMoneySafesTrxsAsync(string id, MoneySafesTrxsDto dto)
        {
            if (dto == null)
                throw new BadRequestException(Messages.DataRequired);

            if (string.IsNullOrWhiteSpace(dto.BoxSessionId))
                throw new BadRequestException(Messages.ShiftMustBeOpened);

            if (dto.MoneySafeOperationId == "7" && dto.SafeId == dto.SecondarySafeId)
                throw new BadRequestException(Messages.CantTransferToSameSafe);

            decimal moneyIn = 0;
            decimal moneyOut = 0;

            switch (dto.MoneySafeOperationId)
            {
                case "1":
                case "6":
                    moneyIn = dto.Money;
                    break;
                case "2":
                case "5":
                case "7":
                    moneyOut = dto.Money;
                    break;
                default:
                    throw new BadRequestException(Messages.InvalidEntryType);
            }

            var serverChanges = new List<ServerChangeDTO>();
            DbContextTransaction tr = null;

            try
            {
                tr = Db.Database.BeginTransaction();

                bool isNew = string.IsNullOrEmpty(id);
                bool willBeTransfer = dto.MoneySafeOperationId == "7";

                tbl_MoneySafeTrxs obj;

                if (isNew)
                {
                    obj = new tbl_MoneySafeTrxs
                    {
                        Id = Guid.NewGuid().ToString(),
                        No = await GetNextNoAsync(Db, SysK),
                        CreatedUserId = UserId,
                        CreatedDate = DateTime.Now,
                        InsertDate = DateTime.Now,
                        IsDeleted = false,
                        SysK = SysK
                    };
                    Db.tbl_MoneySafeTrxs.Add(obj);
                }
                else
                {
                    obj = await Db.tbl_MoneySafeTrxs
                        .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                    if (obj == null)
                        throw new NotFoundException(Messages.RecordNotFoundForEdit);

                    if (obj.BillId != null || obj.BoxInOutId != null || obj.ExpencesId != null ||
                        obj.ClientPaymentId != null || obj.EmpAdvencesId != null || obj.EmpPaymentsId != null)
                    {
                        throw new NotFoundException(Messages.EditTransactionFromSourceScreen);
                    }

                    obj.LastModifiedDate = DateTime.Now;
                    obj.LastActionUserId = UserId;
                }

                bool wasTransfer = !isNew && !string.IsNullOrWhiteSpace(obj.SafeTrx);
                string safeTrx = obj.SafeTrx;

                if (!wasTransfer && willBeTransfer)
                    safeTrx = Guid.NewGuid().ToString();

                obj.SafeTrx = willBeTransfer ? safeTrx : null;
                obj.SecondarySafeId = willBeTransfer ? dto.SecondarySafeId : null;
                obj.CasherMachineId = dto.BoxId;
                obj.ConstraintId = dto.MoneySafeOperationId;
                obj.SessionId = dto.BoxSessionId;
                obj.Date = dto.Date;
                obj.MoneyIn = moneyIn;
                obj.MoneyOut = moneyOut;
                obj.SafeId = dto.SafeId;
                obj.Notes = dto.Notes;

                AddServerChange(serverChanges, isNew ? ServerAction.Insert : ServerAction.Update, "tbl_MoneySafeTrxs", obj.Id);

                if (wasTransfer && !willBeTransfer)
                    await HandleTransferToNormalAsync(obj, serverChanges);
                else if (wasTransfer && willBeTransfer)
                    await HandleTransferToTransferAsync(obj, dto, serverChanges);
                else if (!wasTransfer && willBeTransfer)
                    await HandleNormalToTransferAsync(dto, safeTrx, serverChanges);

                await HandleBoxInOutAsync(obj, moneyIn, moneyOut, serverChanges);

                // ✅ SaveChanges مرة واحدة فقط هنا
                await Db.SaveChangesAsync();

                if (tr != null && tr.UnderlyingTransaction.Connection != null)
                {
                    tr.Commit();
                }

                foreach (var sc in serverChanges)
                    ServerChanges.SaveServerChanges(sc);

                string operationType = willBeTransfer ? "تحويل" : (moneyIn > 0 ? "إيداع" : "سحب");
                decimal amount = moneyIn > 0 ? moneyIn : moneyOut;

                f.InsertIntoLog(
                    "tbl_MoneySafeTrxs",
                    "شاشة حركات الخزائن",
                    isNew ? "إضافة" : "تعديل",
                    isNew
                        ? $"تم إضافة حركة {operationType} رقم {obj.No} بقيمة {amount}"
                        : $"تم تعديل حركة {operationType} رقم {obj.No} بقيمة {amount}",
                    null, null, obj.Id, UserId, null, SysK);

                return true;
            }
            catch
            {
                try
                {
                    if (tr != null && tr.UnderlyingTransaction.Connection != null)
                    {
                        tr.Rollback();
                    }
                }
                catch
                {
                    // تجاهل
                }

                throw;
            }
            finally
            {
                if (tr != null)
                {
                    tr.Dispose();
                }
            }
        }

        public async Task<bool> DeleteMoneySafeTransactionAsync(string id)
        {
            var serverChanges = new List<ServerChangeDTO>();
            DbContextTransaction tr = null;

            try
            {
                tr = Db.Database.BeginTransaction();

                var obj = await Db.tbl_MoneySafeTrxs
                    .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                if (obj == null)
                    return false;

                var protectedConstraints = new HashSet<string> { "1", "2", "5", "6", "7" };

                if (protectedConstraints.Contains(obj.ConstraintId))
                {
                    if (obj.BillId != null || obj.BoxInOutId != null || obj.ExpencesId != null ||
                        obj.ClientPaymentId != null || obj.EmpAdvencesId != null || obj.EmpPaymentsId != null)
                    {
                        throw new NotFoundException(Messages.DeleteTransactionFromSourceScreen);
                    }
                }

                bool isTransfer = obj.ConstraintId == "7" && !string.IsNullOrWhiteSpace(obj.SafeTrx);
                if (isTransfer)
                {
                    var transferTo = await Db.tbl_MoneySafeTrxs
                        .FirstOrDefaultAsync(p => p.SafeTrx == obj.SafeTrx && p.Id != obj.Id && p.SysK == SysK && p.IsDeleted != true);

                    if (transferTo != null)
                    {
                        transferTo.IsDeleted = true;
                        transferTo.LastModifiedDate = DateTime.Now;
                        transferTo.LastActionUserId = UserId;
                        AddServerChange(serverChanges, ServerAction.Delete, "tbl_MoneySafeTrxs", transferTo.Id);
                    }
                }

                obj.IsDeleted = true;
                obj.LastModifiedDate = DateTime.Now;
                obj.LastActionUserId = UserId;

                await Db.SaveChangesAsync();

                AddServerChange(serverChanges, ServerAction.Delete, "tbl_MoneySafeTrxs", obj.Id);

                if (tr != null && tr.UnderlyingTransaction.Connection != null)
                {
                    tr.Commit();
                }

                foreach (var sc in serverChanges)
                    ServerChanges.SaveServerChanges(sc);

                return true;
            }
            catch
            {
                try
                {
                    if (tr != null && tr.UnderlyingTransaction.Connection != null)
                    {
                        tr.Rollback();
                    }
                }
                catch
                {
                    // تجاهل
                }
                throw;
            }
            finally
            {
                tr?.Dispose();
            }
        }

        public async Task<bool> DeleteAsync(string id, bool withTransaction = false)
        {
            DbContextTransaction tr = null;

            if (withTransaction)
                tr = Db.Database.BeginTransaction();

            try
            {
                var relatedtrx = await Db.tbl_MoneySafeTrxs
                    .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                if (relatedtrx == null)
                    return false;

                relatedtrx.IsDeleted = true;
                relatedtrx.LastModifiedDate = DateTime.Now;
                relatedtrx.LastActionUserId = UserId;

                await Db.SaveChangesAsync();

                var sc = new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Delete,
                    tableName = "tbl_MoneySafeTrxs",
                    keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", relatedtrx.Id)
                    },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                };

                if (withTransaction)
                {
                    tr.Commit();
                    ServerChanges.SaveServerChanges(sc);
                }

                return true;
            }
            catch
            {
                if (withTransaction)
                    tr.Rollback();
                throw;
            }
        }

        public async Task<bool> DeleteAsyncMoneySafeBill(Entities db, string id, List<ServerChangeDTO> serverChangesList)
        {
            try
            {
                var relatedtrx = await db.tbl_MoneySafeTrxs
                    .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                if (relatedtrx == null)
                    return false;

                relatedtrx.IsDeleted = true;
                relatedtrx.LastModifiedDate = DateTime.Now;
                relatedtrx.LastActionUserId = UserId;

                await db.SaveChangesAsync();

                var sc = new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Delete,
                    tableName = "tbl_MoneySafeTrxs",
                    keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", relatedtrx.Id)
                    },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                };

                serverChangesList?.Add(sc);

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<tbl_MoneySafeTrxs> AddMoneySafeTransactionBill(Entities db, string trxId, MoneySafesTrxsBillDto dto, List<ServerChangeDTO> serverChangesList)
        {
            try
            {
                tbl_MoneySafeTrxs safeTrx = new tbl_MoneySafeTrxs()
                {
                    Id = Guid.NewGuid().ToString(),
                    No = db.tbl_MoneySafeTrxs.Where(x => x.SysK == SysK).Max(x => (int?)x.No) + 1 ?? 1,
                    CasherMachineId = Uow.MachineId,
                    ConstraintId = dto.ConstraintId,
                    SessionId = dto.SessionId,
                    Date = dto.Date,
                    MoneyIn = dto.MoneyIn,
                    MoneyOut = dto.MoneyOut,
                    SafeId = dto.SafeId,
                    IsDeleted = false,
                    InsertDate = DateTime.Now,
                    LastModifiedDate = null,
                    BillId = dto.BillId,
                    BoxInOutId = dto.BoxInOutId,
                    ClientPaymentId = dto.ClientPaymentId,
                    ExpencesId = dto.ExpencesId,
                    SysK = Uow.SysK,
                    UserId = dto.UserId,
                    Notes = dto.Notes,
                    SafeNotes = dto.SafeNotes,
                };

                db.tbl_MoneySafeTrxs.Add(safeTrx);
                await db.SaveChangesAsync();

                var sc = new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Insert,
                    tableName = "tbl_MoneySafeTrxs",
                    keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", safeTrx.Id)
                    },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                };

                serverChangesList?.Add(sc);

                return safeTrx;
            }
            catch
            {
                return null;
            }
        }

        public async Task<tbl_MoneySafeTrxs> AddMoneySafeTransactionBillAsync(
    Entities db,
    string trxId,
    MoneySafesTrxsBillDto dto,
    List<ServerChangeDTO> serverChangesList)
        {
            // لا نبتلع الاستثناءات - ندعها تنتقل للـ Caller ليقوم بالـ Rollback
            // لا نستدعى SaveChangesAsync هنا - الـ Caller سيتكفل بها داخل الـ Transaction

            // ===== توليد رقم تسلسلي بشكل async =====
            int? currentMaxNo = await db.tbl_MoneySafeTrxs
                .Where(x => x.SysK == SysK)
                .MaxAsync(x => (int?)x.No);

            int nextNo = (currentMaxNo ?? 0) + 1;

            tbl_MoneySafeTrxs safeTrx = new tbl_MoneySafeTrxs()
            {
                Id = string.IsNullOrWhiteSpace(trxId) ? Guid.NewGuid().ToString() : trxId,
                No = nextNo,
                CasherMachineId = Uow.MachineId,
                ConstraintId = dto.ConstraintId,
                SessionId = dto.SessionId,
                Date = dto.Date,
                MoneyIn = dto.MoneyIn,
                MoneyOut = dto.MoneyOut,
                SafeId = dto.SafeId,
                IsDeleted = false,
                InsertDate = DateTime.Now,
                LastModifiedDate = null,
                BillId = dto.BillId,
                BoxInOutId = dto.BoxInOutId,
                ClientPaymentId = dto.ClientPaymentId,
                ExpencesId = dto.ExpencesId,
                SysK = Uow.SysK,
                UserId = dto.UserId,
                Notes = dto.Notes,
                SafeNotes = dto.SafeNotes,
            };

            db.tbl_MoneySafeTrxs.Add(safeTrx);

            // نضيف Server Change الآن لكن دون حفظ
            var sc = new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = ServerAction.Insert,
                tableName = "tbl_MoneySafeTrxs",
                keysValues = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("Id", safeTrx.Id)
        },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = SysK
            };

            serverChangesList?.Add(sc);

            // نعيد الكائن (تم إضافته للـ Change Tracker، سيُحفظ عند SaveChangesAsync في الـ Caller)
            return safeTrx;
        }

        #endregion
    }
}