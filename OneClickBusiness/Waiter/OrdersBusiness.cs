using DevExpress.XtraEditors.Filtering;
using DevExpress.XtraPrinting.Native;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Resources;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData;
using OneClickData.Extentions;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.Waiter
{
    public class OrdersBusiness : BaseService
    {
        Functions f;

        public OrdersBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }
        public async Task<PagedResponse<OrderVM>> GetBillsAsync(PaginationDTO dto, OrderSM sm)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new OrderSM();
            int skip = (dto.Page - 1) * dto.PageSize;

            var parameters = new List<SqlParameter>();
            var where = new StringBuilder();

            where.Append("sb.SysK = @SysK ");
            where.Append("AND ISNULL(sb.IsDeleted,0) = 0 ");

            parameters.Add(new SqlParameter("@SysK", SysK));

            if (sm.IsVisa.HasValue)
            {
                where.Append(" AND sb.Is_Cash = @IsCash");
                parameters.Add(new SqlParameter("@IsCash", sm.IsVisa.Value ? 0 : 1));
            }

            if (sm.IsRefund.HasValue)
            {
                where.Append(" AND sb.is_refund = @IsRefund");
                parameters.Add(new SqlParameter("@IsRefund", sm.IsRefund));
            }

            if (!string.IsNullOrWhiteSpace(sm.SessionId))
            {
                where.Append(" AND sb.Session_Id = @SessionId");
                parameters.Add(new SqlParameter("@SessionId", sm.SessionId));
            }

            if (!string.IsNullOrWhiteSpace(sm.UserId))
            {
                where.Append(" AND sb.User_Id = @UserId");
                parameters.Add(new SqlParameter("@UserId", sm.UserId));
            }

            if (!string.IsNullOrWhiteSpace(sm.OrderType))
            {
                where.Append(" AND sb.type = @OrderType");
                parameters.Add(new SqlParameter("@OrderType", sm.OrderType));
            }

            if (!string.IsNullOrWhiteSpace(sm.CaptinId))
            {
                where.Append(" AND sb.SalaCaptinId = @CaptinId");
                parameters.Add(new SqlParameter("@CaptinId", sm.CaptinId));
            }

            if (!string.IsNullOrWhiteSpace(sm.ClientId))
            {
                where.Append(" AND sb.Client_Id = @ClientId");
                parameters.Add(new SqlParameter("@ClientId", sm.ClientId));
            }

            if (!string.IsNullOrWhiteSpace(sm.DeliveryId))
            {
                where.Append(" AND sb.DeliveryManId = @DeliveryId");
                parameters.Add(new SqlParameter("@DeliveryId", sm.DeliveryId));
            }

            if (sm.FromDate.HasValue)
            {
                where.Append(" AND sb.Date >= @FromDate");
                parameters.Add(new SqlParameter("@FromDate", sm.FromDate.Value));
            }

            if (sm.ToDate.HasValue)
            {
                where.Append(" AND sb.Date < @ToDate");
                parameters.Add(new SqlParameter("@ToDate", sm.ToDate.Value.AddDays(1)));
            }

            string countSql = $@"
            SELECT COUNT(*)
            FROM tbl_SaleBills sb
            WHERE {where}";

            int total = await Db.Database
                .SqlQuery<int>(countSql, parameters.ToArray())
                .FirstOrDefaultAsync();

            var parameters2 = parameters
                .Select(x => new SqlParameter(x.ParameterName, x.Value))
                .ToList();

            parameters2.Add(new SqlParameter("@offset", skip));
            parameters2.Add(new SqlParameter("@pageSize", dto.PageSize));

            string sql = $@"
                            SELECT
                                sb.Id,
                                sb.Date,
                                sb.Count,
                                sb.CountPerSession,
                                sb.DailyCount,
                                sb.YearCount,
                                sb.Client_Id AS ClientId,
                                sb.Client_Name AS ClientName,
                                sb.Client_Address AS ClientAddress,
                                sb.Client_Phone AS ClientPhone,
                                sb.Session_Id AS SessionId,
                                sb.User_Id AS UserId,
                                u.user_name AS UserName,
                                sb.Is_Cash AS IsCash,
                                sb.is_refund AS IsRefund,
                                sb.type AS Type,
                                sb.SalaCaptinId,
                                sc.sc_Name AS SalaCaptinName,
                                sb.IsDone,
                                sb.DeliveryManId,
                                dm.de_name AS DeliveryManName,
                                sb.TableId,
                                t.No AS TableNo,
                                t.Name AS TableName,
                                t.TableCategoryId,
                                tc.Name AS TableCategoryName,
                                sb.Total,
                                sb.DiscountPercent,
                                sb.DiscountValue,
                                sb.TotalAfterDiscount,
                                sb.Service,
                                sb.TotalAfterService,
                                sb.VatPercent,
                                sb.VatValue,
                                sb.TotalAfterVat,
                                sb.ChargingCost,
                                sb.FinalValue,
                                sb.Paid,
                                sb.Rest,
                                sb.Printed,
                                sb.KitchenPrinted,
                                sb.CashPaid,
                                sb.CollectedFromDeliver,
                                sb.KitchenDone,
                                sb.BranchId,
                                b.branch_name AS BranchName
                            FROM tbl_SaleBills sb

                            LEFT JOIN tbl_branches b
                                ON sb.BranchId = b.Id
                               AND b.SysK = @SysK

                            LEFT JOIN tbl_SalaCaptain sc
                                ON sb.SalaCaptinId = sc.Id
                               AND sc.SysK = @SysK

                            LEFT JOIN tbl_deliverymen dm
                                ON sb.DeliveryManId = dm.Id
                               AND dm.SysK = @SysK

                            LEFT JOIN tbl_Tables t
                                ON sb.TableId = t.Id
                               AND t.SysK = @SysK

                            LEFT JOIN tbl_users u
                                ON sb.User_Id = u.Id
                               AND u.SysK = @SysK

                            LEFT JOIN TablesCategories tc
                                ON t.TableCategoryId = tc.Id
                               AND tc.SysK = @SysK

                            WHERE {where}

                            ORDER BY sb.Date DESC

                            OFFSET @offset ROWS
                            FETCH NEXT @pageSize ROWS ONLY";

            var data = await Db.Database
                .SqlQuery<OrderVM>(sql, parameters2.ToArray())
                .ToListAsync();

            return PagedResponse<OrderVM>.Create(
                data,
                dto.Page,
                dto.PageSize,
                total);
        }

        public async Task<bool> ChangeTable(string billId, string oldTableId, string newTableId)
        {
            var bill = await Db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == billId && p.TableId == oldTableId && p.IsDone == false && p.IsDeleted != true && p.SysK == SysK);
            if (bill != null)
            {
                if (Db.tbl_SaleBills.Any(p => p.TableId == newTableId && p.IsDone == false && p.IsDeleted != true))
                {
                    // الطاولة مشغولة باوردر أخر
                    throw new BadRequestException(Messages.TableOccupiedByAnotherOrder);
                }
                bill.TableId = newTableId;
                Db.SaveChanges();


                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_SaleBills",
                    keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", bill.Id)
                    },
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = SysK
                });

                // تم تغير الطاولة
                return true;
            }
            // الاوردر غير موجود بقاعدة البيانات

            throw new NotFoundException(Messages.OrderNotFound);
        }

        public async Task ValidateSessionAsync(string sessionId)
        {
            var session = await Db.tbl_casher_sessions
                .FirstOrDefaultAsync(x =>
                    x.Id == sessionId &&
                    x.SysK == SysK);

            if (session == null ||
                session.Status != true ||
                session.DateTo != null)
            {
                throw new BadRequestException(Messages.ShiftMustBeOpened);
            }
        }



        public async Task<bool> SplitBillAsync(SplitBillRequestDTO dto)
        {
            try
            {
                SessionBusiness sessionBusiness = new SessionBusiness(Uow);
                SaleBillBusiness billBusiness = new SaleBillBusiness(Uow);

                string SysK = Uow.SysK;
                var serverChangesList = new List<ServerChangeDTO>();

                void AddChange(string tableName, string id, ServerAction action)
                {
                    serverChangesList.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = action,
                        tableName = tableName,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });
                }

                var originalBill = Uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == dto.OriginalBillId && p.IsDeleted == false && p.SysK == SysK);
                if (originalBill == null) return false;

                var branch = Uow.db.tbl_branches.Find(originalBill.BranchId, SysK);
                if (branch == null) throw new Exception(Messages.ErrorFetchingBranch);

                var originalStockPermission = Uow.db.tbl_stock_permissions
                    .FirstOrDefault(p => p.ConstraintRowId == dto.OriginalBillId && p.IsDeleted == false && p.SysK == SysK);

                var allOriginalTransactions = Uow.db.tbl_sale_bill_transactions
                    .Where(p => p.IsDeleted != true && p.sale_bill_Id == originalBill.Id && p.SysK == SysK)
                    .OrderBy(p => p.No).ToList();

                // === 1. التحقق من عدم ترك الفاتورة فارغة تماماً ===
                bool isMovingEverything = dto.ItemsToMove.All(moveItem =>
                {
                    var originalTrx = allOriginalTransactions.FirstOrDefault(x =>
                        x.Id != null && x.Id.Trim().Equals(moveItem.TransactionId.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        string.IsNullOrEmpty(x.RelatedTransactionId));

                    if (originalTrx == null) return false;
                    decimal currentQty = (decimal)(originalTrx.Quantity ?? 0);
                    return moveItem.QuantityToMove >= currentQty;
                });

                int totalMainItemsCount = allOriginalTransactions.Count(x => string.IsNullOrEmpty(x.RelatedTransactionId));
                if (isMovingEverything && dto.ItemsToMove.Count >= totalMainItemsCount)
                {
                    throw new Exception(Messages.Cannot_move_all_items_and_leave_the_original_bill_empty);
                }

                if (originalStockPermission != null)
                {
                    foreach (var info in originalStockPermission.tbl_stock_permissions_info.Where(p => p.IsDeleted == false))
                    {
                        info.IsDeleted = true;
                        originalStockPermission.LastModifiedDate = DateTime.Now;
                        originalStockPermission.LastActionUserId = dto.User_Id;
                        AddChange("tbl_stock_permissions_info", info.Id, ServerAction.Update);
                    }
                }

                List<SaleBillTransactionDto> newBillTransactions = new List<SaleBillTransactionDto>();
                List<SaleBillTransactionDto> newBillAdditions = new List<SaleBillTransactionDto>();
                int newBillRowNumber = 1;
                int newAdditionRowNumber = 1;

                foreach (var itemToMove in dto.ItemsToMove)
                {
                    if (string.IsNullOrEmpty(itemToMove.TransactionId)) continue;

                    var originalItem = allOriginalTransactions.FirstOrDefault(x =>
                        x.Id != null &&
                        x.Id.Trim().Equals(itemToMove.TransactionId.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        string.IsNullOrEmpty(x.RelatedTransactionId));

                    if (originalItem == null) continue;

                    decimal quantityToMove = itemToMove.QuantityToMove;
                    decimal currentOriginalQty = (decimal)(originalItem.Quantity ?? 0);
                    string newMainTrxId = Guid.NewGuid().ToString();

                    // حساب الخصم للفاتورة الجديدة للصنف الأساسي
                    decimal originalItemDiscount = (originalItem.DiscountValue ?? 0);
                    decimal newMainTrxDiscount = currentOriginalQty > 0
                        ? Math.Round((originalItemDiscount / currentOriginalQty) * quantityToMove, 3)
                        : originalItemDiscount;

                    newBillTransactions.Add(new SaleBillTransactionDto()
                    {
                        Id = newMainTrxId,
                        ItemId = originalItem.Product_Id,
                        ComponentID = originalItem.ComponentId,
                        DiscountPercent = originalItem.DiscountPercent ?? 0,
                        DiscountValue = newMainTrxDiscount,
                        name = originalItem.Name,
                        notes = originalItem.Notes,
                        Quantity = quantityToMove,
                        relatedTrxID = null,
                        RowNo = newBillRowNumber++,
                        UnitId = originalItem.UnitId,
                        UnitPrice = originalItem.UnitPrice ?? 0,
                        KitchenPrinded = false,
                        QuantityPrinted = quantityToMove,
                        Quantitytoprint = quantityToMove,
                        CreatedDate = DateTime.Now,
                    });

                    var itemAdditions = allOriginalTransactions.Where(t => t.RelatedTransactionId == originalItem.Id).ToList();
                    foreach (var Addition in itemAdditions)
                    {
                        decimal addQty = (decimal)(Addition.Quantity ?? 1);
                        decimal moveAdditionQty = currentOriginalQty > 0 ? Math.Round(addQty * (quantityToMove / currentOriginalQty), 3) : addQty;

                        // حساب الخصم للفاتورة الجديدة للإضافات
                        decimal originalAddDiscount = (Addition.DiscountValue ?? 0);
                        decimal newAddDiscount = addQty > 0
                            ? Math.Round((originalAddDiscount / addQty) * moveAdditionQty, 3)
                            : originalAddDiscount;

                        newBillAdditions.Add(new SaleBillTransactionDto()
                        {
                            Id = Guid.NewGuid().ToString(),
                            ItemId = Addition.Product_Id,
                            ComponentID = Addition.ComponentId,
                            DiscountPercent = Addition.DiscountPercent ?? 0,
                            DiscountValue = newAddDiscount,
                            name = Addition.Name,
                            notes = Addition.Notes,
                            Quantity = moveAdditionQty,
                            relatedTrxID = newMainTrxId,
                            RowNo = newAdditionRowNumber++,
                            UnitPrice = Addition.UnitPrice ?? 0,
                            UnitId = Addition.UnitId,
                            KitchenPrinded = false,
                            QuantityPrinted = moveAdditionQty,
                            Quantitytoprint = moveAdditionQty,
                            CreatedDate = DateTime.Now,
                        });

                        if (quantityToMove >= currentOriginalQty)
                        {
                            Addition.IsDeleted = true;
                        }
                        else
                        {
                            decimal remainingAddQty = Math.Round(addQty - moveAdditionQty, 3);
                            Addition.Quantity = remainingAddQty;
                            Addition.QuantityPrinted = remainingAddQty;
                            Addition.QuantityToPrint = remainingAddQty;
                            Addition.TotalPrice = Math.Round(remainingAddQty * (Addition.UnitPrice ?? 0), 3);

                            if (Addition.DiscountValue > 0 && addQty > 0)
                            {
                                Addition.DiscountValue = Math.Round((originalAddDiscount / addQty) * remainingAddQty, 3);
                            }
                            Addition.IsDeleted = false;
                        }
                        Addition.LastModifiedDate = DateTime.Now;
                        Addition.LastActionUserId = dto.User_Id;
                        AddChange("tbl_sale_bill_transactions", Addition.Id, ServerAction.Update);
                    }

                    if (quantityToMove >= currentOriginalQty)
                    {
                        originalItem.IsDeleted = true;
                        originalItem.LastModifiedDate = DateTime.Now;
                        originalItem.LastActionUserId = dto.User_Id;
                        AddChange("tbl_sale_bill_transactions", originalItem.Id, ServerAction.Update);
                    }
                    else
                    {
                        decimal remainingQty = Math.Round(currentOriginalQty - quantityToMove, 3);
                        originalItem.Quantity = remainingQty;
                        originalItem.TotalBeforeDiscont = Math.Round(remainingQty * (originalItem.UnitPrice ?? 0), 3);
                        originalItem.QuantityToPrint = remainingQty;
                        originalItem.QuantityPrinted = remainingQty;

                        if (originalItem.DiscountValue > 0 && currentOriginalQty > 0)
                        {
                            originalItem.DiscountValue = Math.Round((originalItemDiscount / currentOriginalQty) * remainingQty, 3);
                        }

                        originalItem.TotalPrice = Math.Round((originalItem.TotalBeforeDiscont ?? 0) - (originalItem.DiscountValue ?? 0), 3);
                        originalItem.IsDeleted = false;
                        originalItem.LastModifiedDate = DateTime.Now;
                        originalItem.LastActionUserId = dto.User_Id;
                        AddChange("tbl_sale_bill_transactions", originalItem.Id, ServerAction.Update);
                    }
                }

                var remainingTransactions = allOriginalTransactions.Where(x => x.IsDeleted == false).ToList();
                int oldBillRowNumber = 1;

                foreach (var remainingItem in remainingTransactions)
                {
                    remainingItem.No = oldBillRowNumber;
                    Uow.db.tbl_sale_bill_transactions.AddOrUpdate(remainingItem);
                    AddChange("tbl_sale_bill_transactions", remainingItem.Id, ServerAction.Update);

                    if (originalStockPermission != null)
                    {
                        Functions f = new Functions(Uow.db);
                        f.InsertStockPermissionInfo(
                            originalStockPermission.Id,
                            remainingItem.Product_Id == null ? remainingItem.ComponentId : null,
                            remainingItem.Product_Id == null ? null : remainingItem.Product_Id,
                            oldBillRowNumber,
                            0,
                            (decimal)(remainingItem.Quantity ?? 0),
                            remainingItem.UnitId,
                            remainingItem.Id,
                            originalBill.User_Id,
                            SysK
                        );
                    }
                    oldBillRowNumber++;
                }

                decimal billDiscountPercent = originalBill.DiscountPercent ?? 0;
                decimal newOldTotal = remainingTransactions.Where(x => string.IsNullOrEmpty(x.RelatedTransactionId)).Sum(x => x.TotalBeforeDiscont) ?? 0;
                decimal newOldDisc = billDiscountPercent > 0 ? (newOldTotal * billDiscountPercent / 100).removeZeros() : remainingTransactions.Where(x => string.IsNullOrEmpty(x.RelatedTransactionId)).Sum(x => x.DiscountValue) ?? 0;

                decimal oldAfterDisc = newOldTotal - newOldDisc;
                decimal oldService = (((branch.ServecePercent ?? 0) * oldAfterDisc / 100)).removeZeros();
                decimal oldAfterService = oldAfterDisc + oldService;
                decimal oldVat = (((branch.VatPercent ?? 0) * oldAfterService / 100)).removeZeros();
                decimal oldFinal = oldAfterService + oldVat + (originalBill.ChargingCost ?? 0);

                originalBill.Total = newOldTotal;
                originalBill.DiscountValue = newOldDisc;
                originalBill.TotalAfterDiscount = oldAfterDisc;
                originalBill.Service = oldService;
                originalBill.TotalAfterService = oldAfterService;
                originalBill.VatValue = oldVat;
                originalBill.TotalAfterVat = oldAfterService + oldVat;
                originalBill.FinalValue = oldFinal;
                originalBill.Paid = oldFinal;
                originalBill.CashPaid = oldFinal;
                originalBill.Bill_Paid = oldFinal;
                originalBill.Bill_Rest = 0;
                originalBill.LastModifiedDate = DateTime.Now;
                originalBill.LastActionUserId = dto.User_Id;
                originalBill.Notes = string.IsNullOrEmpty(originalBill.Notes) ? Messages.BillHasBeenSplit : originalBill.Notes + " - " + Messages.BillHasBeenSplit;

                Uow.db.SaveChanges();
                AddChange("tbl_SaleBills", originalBill.Id, ServerAction.Update);

                decimal newBillTotalVal = newBillTransactions.Sum(x => x.UnitPrice * (decimal)x.Quantity) + newBillAdditions.Sum(x => x.UnitPrice * (decimal)x.Quantity);
                decimal newBillDiscVal = billDiscountPercent > 0
                                         ? (newBillTotalVal * billDiscountPercent / 100).removeZeros()
                                         : newBillTransactions.Sum(x => x.DiscountValue) + newBillAdditions.Sum(x => x.DiscountValue);
                decimal newBillNet = newBillTotalVal - newBillDiscVal;
                decimal newBillServ = (((branch.ServecePercent ?? 0) * newBillNet / 100)).removeZeros();
                decimal newBillAfterServ = newBillNet + newBillServ;
                decimal newBillVat = (((branch.VatPercent ?? 0) * newBillAfterServ / 100)).removeZeros();
                decimal newBillFinal = newBillAfterServ + newBillVat;

                SaleBillDto newBillDto = new SaleBillDto()
                {
                    Id = Guid.NewGuid().ToString(),
                    BillDate = DateTime.Now,
                    StoreId = originalStockPermission?.store_id,
                    type = 2,
                    Printed = false,
                    User_Id = dto.User_Id,
                    BranchId = originalBill.BranchId ?? 1,
                    Session_Id = originalBill.Session_Id, // تأكدي إن ده مش بـ null في الـ Debug
                    Client_Id = originalBill.Client_Id,
                    Client_Name = originalBill.Client_Name,
                    Client_Phone = originalBill.Client_Phone,
                    Client_Address = originalBill.Client_Address,
                    Total = newBillTotalVal,
                    DiscountValue = newBillDiscVal,
                    DiscountPercent = billDiscountPercent,
                    Service = newBillServ,
                    VatPercent = branch.VatPercent ?? 0,
                    VatValue = newBillVat,
                    ChargingCost = 0,
                    FinalValue = newBillFinal,
                    CashPaid = newBillFinal,
                    VisaPaid = 0,
                    RestPaid = 0,
                    Paid = newBillFinal,
                    Rest = 0,
                    kitchenprinted = originalBill.KitchenPrinted,
                    paymentTypeId = 1,
                    Is_Cash = true,
                    SalaCaptinId = originalBill.SalaCaptinId,
                    TableId = originalBill.TableId,
                    IsDone = false,
                    CountIsSessionNotTimes = branch.CountIsSessionNotTimes,
                    Transactions = newBillTransactions,
                    Additions = newBillAdditions,
                    IsRefund = false,
                    Bill_Paid = newBillFinal,
                    Bill_Rest = 0,
                    CreatedDate = DateTime.Now,
                    CreatedUserId = dto.User_Id,
                    Notes = $"Split from bill No. {originalBill.Count}",
                    PersonsCount = originalBill.PersonsCount,
                    TableTime=originalBill.TableTime
                    
                };

                if (newBillTransactions.Count == 0 && newBillAdditions.Count == 0) return false;

                
                var createdNewBill = await billBusiness.AddEditSaleBillAsync(null, SysK, newBillDto);
                if (createdNewBill == null) throw new Exception(Messages.AddError);

                foreach (var sc in serverChangesList)
                {
                    ServerChanges.SaveServerChanges(sc);
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(Messages.An_error_occurred_while_splitting_the_bill, ex);
            }
        }
    }
}