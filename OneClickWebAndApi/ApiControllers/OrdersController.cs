using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Resources;
using OneClickBusiness.Waiter;
using OneClickData.ModelsMenue;
using OneClickWebAndApi.Data.ImportantFunctions;
using OneClickWebAndApi.Responses;
using OneClickWebApi.Data.ImportantFunctions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    public class OrdersController : BaseApiController
    {
        private readonly OrdersBusiness _ordersBusiness;
        private readonly SaleBillBusiness _saleBillBusiness;
        private readonly UnitOfWork _unitOfWork;
        private readonly MergeTablesBusiness _mergeTablesBusiness;

        public OrdersController(OrdersBusiness ordersBusiness, SaleBillBusiness saleBillBusiness, UnitOfWork unitOfWork, MergeTablesBusiness mergeTablesBusiness)
        {
            _ordersBusiness = ordersBusiness;
            _saleBillBusiness = saleBillBusiness;
            _unitOfWork = unitOfWork;
            _mergeTablesBusiness = mergeTablesBusiness;
        }

        [Route("api/orders/{billId}"), HttpGet]
        public async Task<IHttpActionResult> Get(string billId)
        {
            var result = await _saleBillBusiness.GetOrderById(billId);
            return Ok(result);
        }

        private SaleBillDto MapToSaleBillDto(CreateOrderRequest request, string sessionId)
        {
            var transactions = new List<SaleBillTransactionDto>();
            var additions = new List<SaleBillTransactionDto>();

            var rowNo = 1;

            foreach (var item in request.Items)
            {
                transactions.Add(new SaleBillTransactionDto
                {
                    Id = item.TrxId,
                    ItemId = item.ItemId,
                    name = item.Name,
                    notes = item.Notes,

                    Quantity = item.Quantity,
                    UnitId = item.UnitId,
                    UnitPrice = item.UnitPrice,

                    DiscountPercent = 0,
                    DiscountValue = 0,

                    RowNo = rowNo
                });

                foreach (var addition in item.Additions)
                {
                    additions.Add(new SaleBillTransactionDto
                    {
                        Id = addition.TrxId,

                        ItemId = addition.AdditionId,
                        ComponentID = null,

                        name = addition.Name,
                        notes = "",

                        Quantity = addition.Quantity,
                        UnitPrice = addition.UnitPrice,

                        UnitId = "1",

                        DiscountPercent = 0,
                        DiscountValue = 0,

                        RelatedItemId = item.ItemId,
                        RelatedRowNo = rowNo
                    });
                }

                rowNo++;
            }

            decimal total =
                transactions.Sum(x => x.Quantity * x.UnitPrice) +
                additions.Sum(x => x.Quantity * x.UnitPrice);

            return new SaleBillDto
            {
                BranchId = CurrentUser.BranchId,
                Session_Id = sessionId,
                User_Id = CurrentUser.UserId,
                StoreId = request.StoreId,

                type = 2,

                TableId = request.TableId,
                SalaCaptinId = request.CaptinId,

                PersonsCount = request.PersonCount,

                Is_Cash = true,

                Total = total,
                CashPaid = total,
                Bill_Paid = total,
                Bill_Rest = 0,
                DiscountPercent = 0,
                DiscountValue = 0,
                ChargingCost = 0,
                Transactions = transactions,
                Additions = additions
            };
        }

        [Route("api/orders"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] CreateOrderRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CaptinId))
                throw new BadRequestException(Messages.CaptainRequired);

            string sessionId = CurrentUser.SessionId;

            if (string.IsNullOrWhiteSpace(sessionId))
                throw new BadRequestException(Messages.ShiftMustBeOpened);

            await _ordersBusiness.ValidateSessionAsync(sessionId);

            var dto = MapToSaleBillDto(request, sessionId);

            var result = await _saleBillBusiness.CreateNewOrder(null, dto);

            var bill = await _unitOfWork.db.tbl_SaleBills.AsNoTracking().FirstOrDefaultAsync(p => p.Id == result.Id && p.SysK == CurrentUser.SysK);

            var Machine = await _unitOfWork.db.tbl_cashier_machines.AsNoTracking().FirstOrDefaultAsync(p => p.Id == _unitOfWork.MachineId && p.SysK == CurrentUser.SysK);

            ReportFunctions.PrintBoon(bill, CurrentUser.SysK, Machine.Id, Machine.Name, CurrentUser.BranchId, bill.User_Id);

            return Ok(result);
        }

        [Route("api/orders/{billId}"), HttpPut]
        public async Task<IHttpActionResult> Put([FromBody] CreateOrderRequest request, string billId)
        {
            string sessionId = CurrentUser.SessionId;

            if (string.IsNullOrWhiteSpace(sessionId))
                throw new BadRequestException(Messages.ShiftMustBeOpened);

            await _ordersBusiness.ValidateSessionAsync(sessionId);

            var dto = MapToSaleBillDto(request, sessionId);

            var result = await _saleBillBusiness.CreateNewOrder(billId, dto);

            var bill = await _unitOfWork.db.tbl_SaleBills.AsNoTracking().FirstOrDefaultAsync(p => p.Id == result.Id && p.SysK == CurrentUser.SysK);

            var Machine = await _unitOfWork.db.tbl_cashier_machines.AsNoTracking().FirstOrDefaultAsync(p => p.Id == _unitOfWork.MachineId && p.SysK == CurrentUser.SysK);

            ReportFunctions.PrintBoon(bill, CurrentUser.SysK, Machine.Id, Machine.Name, bill.BranchId, bill.User_Id);

            return Ok(result);
        }

        [Route("api/orders/{billId}/change-table"), HttpPut]
        public async Task<IHttpActionResult> ChangeTable(string billId, string oldTableId, string newTableId)
        {
            var result = await _ordersBusiness.ChangeTable(billId, oldTableId, newTableId);

            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.TableChangedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [Route("api/orders/{fromBillId}/merge-with/{toBillId}")]
        [HttpPut]
        public IHttpActionResult MergeTables(string fromBillId, string toBillId)
        {
            var result = _mergeTablesBusiness.MergeTablesWithServerChanges(fromBillId, toBillId);

            if (result != null)
                return Ok(ApiResponse<object>.Ok(Messages.TablesMergedSuccessfully));

            return Content(HttpStatusCode.InternalServerError,
                ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [Route("api/orders/get-bill-by-table/{tableId}")]
        [HttpGet]
        public async Task<IHttpActionResult> GetBillByTableId(string tableId)
        {
            try
            {
                string SysK = CurrentUser.SysK;

           
                var bill = await _unitOfWork.db.tbl_SaleBills
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.TableId == tableId && p.IsDone != true && p.IsDeleted != true && p.SysK == SysK);

                if (bill == null)
                {
                    return Content(HttpStatusCode.NotFound, ApiResponse<object>.Fail(Messages.No_open_bill_found_for_this_table, 404));
                }

              
                var allTransactions = await _unitOfWork.db.tbl_sale_bill_transactions
                    .AsNoTracking()
                    .Where(p => p.IsDeleted != true && p.sale_bill_Id == bill.Id && p.SysK == SysK)
                    .OrderBy(p => p.No)
                    .ToListAsync();

                var mainItems = allTransactions.Where(p => p.RelatedTransactionId == null).ToList();
                var additions = allTransactions.Where(p => p.RelatedTransactionId != null).ToList();

       
                var Transactions = mainItems.Select(trx => new
                {
                    Id = trx.Id,
                    ItemId = trx.Product_Id,
                    Name = trx.Name,
                    Quantity = trx.Quantity,
                    UnitPrice = trx.UnitPrice,
                    TotalPrice = trx.TotalPrice,
                    UnitId = trx.UnitId,
                    Notes = trx.Notes,
                    Additions = additions
                        .Where(a => a.RelatedTransactionId == trx.Id)
                        .Select(a => new
                        {
                            Id = a.Id,
                            ItemId = a.Product_Id,
                            Name = a.Name,
                            Quantity = a.Quantity,
                            UnitPrice = a.UnitPrice,
                            TotalPrice = a.TotalPrice,
                            RelatedTrxID = a.RelatedTransactionId
                        }).ToList()
                }).ToList();

                var responseData = new
                {
                    BillId = bill.Id,
                    TableId = bill.TableId,
                    Total = bill.Total,
                    DiscountValue = bill.DiscountValue,
                    Service = bill.Service,
                    VatValue = bill.VatValue,
                    FinalValue = bill.FinalValue,
                    Transactions = Transactions
                };

                return Ok(ApiResponse<object>.Ok(responseData));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(ex.Message, 500));
            }
        }

        [Route("api/orders/split-bill"), HttpPost]
        public async Task<IHttpActionResult> SplitBill([FromBody] SplitBillRequestDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.OriginalBillId) || dto.ItemsToMove == null || !dto.ItemsToMove.Any())
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Fail(Messages.SplitDataIsIncomplete, 400));
            }

            try
            {

                if (string.IsNullOrEmpty(dto.User_Id))
                {
                    dto.User_Id = CurrentUser.UserId;
                }

                bool isSplitSuccess = await _ordersBusiness.SplitBillAsync(dto);

                if (isSplitSuccess)
                {
                    return Ok(ApiResponse<object>.Ok(Messages.BillHasBeenSplit));
                }

                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.An_error_occurred_while_splitting_the_bill, 500));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(ex.Message, 500));
            }
        }

    }



}