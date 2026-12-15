using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.Data;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Permissions;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.ModelsMenue;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class SaleBillsController : BaseApiController
    {
        private readonly BillBusiness _billBusiness;
        private readonly PermissionBusiness _permissionBusiness;
        private readonly SaleBillBusiness _saleBillBusiness;
        private readonly SessionBusiness _sessionBusiness;
        private readonly CollectionProductsBusiness _collectionProductsBusiness;
        private readonly CollectionComponentsBusiness _collectionComponentsBusiness;
        private readonly ReportFunctions _reportFunctions;
        private readonly PlayStatyionBusiness _playStatyionBusiness;
        private readonly UnitOfWork _unitOfWork;

        public SaleBillsController(BillBusiness billBusiness, PermissionBusiness permissionBusiness, SaleBillBusiness saleBillBusiness, SessionBusiness sessionBusiness, CollectionProductsBusiness collectionProductsBusiness, CollectionComponentsBusiness collectionComponentsBusiness, ReportFunctions reportFunctions, PlayStatyionBusiness playStatyionBusiness, UnitOfWork unitOfWork)
        {
            _billBusiness = billBusiness;
            _permissionBusiness = permissionBusiness;
            _saleBillBusiness = saleBillBusiness;
            _sessionBusiness = sessionBusiness;
            _collectionProductsBusiness = collectionProductsBusiness;
            _collectionComponentsBusiness = collectionComponentsBusiness;
            _reportFunctions = reportFunctions;
            _playStatyionBusiness = playStatyionBusiness;
            _unitOfWork = unitOfWork;
        }

        [BranchPermissionFilter(3)]
        [Route("api/bills/sales"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] SaleBillsSM sm)
        {
            if (sm?.IsCurrentSession ?? false)
            {
                if (!CurrentUser.IsAdmin)
                {
                    var hasPermission = await _permissionBusiness.HasPermissionAsync(113); //عرض فواتير مبيعات الوردية الحالية 
                    if (!hasPermission)
                        return Content(HttpStatusCode.Forbidden, ApiResponse<object>.Fail(Messages.PermissionDenied, 403));
                }
                var sessionId = await _sessionBusiness.GetCurrentSessionId();

                if (string.IsNullOrWhiteSpace(sessionId))
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Fail(Messages.ShiftMustBeOpened, 400));
                sm.SessionId = sessionId;
            }

            var result = await _billBusiness.GetSaleBillsAsync(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(3)]
        [Route("api/bills/sales/{billId}"), HttpGet]
        public async Task<IHttpActionResult> GetSaleBillDetails(string billId, bool? includeDeleted)
        {
            var result = await _billBusiness.GetSaleBillsDetailsAsync(billId, includeDeleted ?? false);

            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            Console.WriteLine(json);
            return Ok(result);
        }

        [ApiPermissionFilter(131)]
        [Route("api/bills/sales/{billId}/delivery/{deliveryId}"), HttpPut]
        public async Task<IHttpActionResult> ChangeBillDelivery(string billId, string deliveryId)
        {
            await _billBusiness.ChangeDeliveryAsync(billId, deliveryId);
            return Ok(ApiResponse<object>.Ok(Messages.BillDeliveryChangedSuccessfully));
        }

        [ApiPermissionFilter(1)]
        [Route("api/bills/sales/current"), HttpGet]
        public async Task<IHttpActionResult> GetCurrentOrders(string phone = null)
        {
            var result = await _billBusiness.GetCurrentOrdersAsync(phone);
            return Ok(result);
        }
        private decimal RoundCashier(decimal value)
        {
            // قرب لأقرب 0.01
            decimal rounded = Math.Round(value, 2, MidpointRounding.AwayFromZero);

            decimal integerPart = Math.Floor(rounded);
            decimal fraction = rounded - integerPart;

            // أي رقم ≥ 0.9 بعد الفاصلة → نقرب للعدد الصحيح التالي
            if (fraction >= 0.9m)
                return integerPart + 1;

            return rounded;
        }
        
        [BranchAccessFilter]
        [Route("api/bills/sales"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] SaleBillWebDto dto, bool isTablet = false)
        {

            string sessionId = await _sessionBusiness.GetCurrentSessionId();

            if (string.IsNullOrWhiteSpace(sessionId))
                throw new BadRequestException(Messages.ShiftMustBeOpened);

            #region supposed to be prepared in the business

            decimal totalAfterDiscount = (dto.Total ?? 0) - (dto.DiscountValue ?? 0);
            decimal totalAfterService = totalAfterDiscount + (dto.Service ?? 0);
            decimal totalAfterVat = RoundCashier(totalAfterService + (dto.TaxValue ?? 0));
            decimal finalValue = totalAfterVat + (dto.ChargingCost ?? 0);

            var isAagel = !dto.IsCash ?? false;
            decimal paid;
            if (!isAagel)
            {
                paid = finalValue;
            }
            else
            {
                paid = dto.Paid ?? 0;
            }
            #endregion

            #region Prepare Dto
            var safes = dto.safes
                 .Select(item =>
                 {
                     return new BillSafesDTO
                     {
                         SafeId = item.SafeId,
                         Value = item.Value,
                     };
                 }).ToList();

            var transactions = dto.Transactions
                .Select((item, index) => new SaleBillTransactionDto
                {
                    Id = item.Id,
                    UserId = CurrentUser.UserId,
                    SessionId = sessionId,
                    ComponentID = item.ComponentID,
                    ItemId = item.ItemId,
                    name = item.Name,
                    UnitId = item.UnitId,
                    notes = item.Notes,
                    relatedTrxID = null,
                    RowNo = index + 1,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    DiscountPercent = item.DiscountPercent,
                    DiscountValue = item.DiscountValue,
                    TimeStop = item.TimeStop,
                    AddedDate = item.AddedDate,
                }).ToList();

            var transactionCount = transactions.Count;

            var additions = dto.Additions
           .Select((item, index) =>
           {
               var parent = transactions.FirstOrDefault(p =>
                   p.ItemId == item.RelatedItemId ||
                   p.ComponentID == item.RelatedItemId);

               if (parent == null)
                   throw new ValidationException(Messages.InvalidAdditionParent);

               return new SaleBillTransactionDto
               {
                   Id = item.Id,
                   UserId = CurrentUser.UserId,
                   SessionId = sessionId,
                   ComponentID = item.ComponentID,
                   ItemId = item.ItemId,
                   name = item.Name,
                   UnitId = item.UnitId,
                   notes = item.Notes,
                   relatedTrxID = item.RelatedTrxID,
                   RowNo = transactionCount + index + 1,
                   RelatedItemId = item.RelatedItemId,
                   RelatedRowNo = parent.RowNo,
                   Quantity = item.Quantity,
                   UnitPrice = item.UnitPrice,
                   DiscountPercent = item.DiscountPercent,
                   DiscountValue = item.DiscountValue,
                   TimeStop = item.TimeStop,
                   AddedDate = item.AddedDate,
               };
           }).ToList();

            var businessDto = new SaleBillDto
            {
                Id = null,

                BillDate = DateTime.Now,
                Client_Id = dto.ClientId,
                Client_Name = dto.ClientName,
                Client_Address = dto.ClientAddress,
                Client_Phone = dto.ClientPhone,
                Session_Id = sessionId,
                User_Id = CurrentUser.UserId,
                Is_Cash = dto.IsCash,
                type = dto.TypeId,
                SalaCaptinId = dto.CaptainId,
                IsDone = dto.IsDone,
                IsRefund = dto.IsRefund,
                BranchId = CurrentUser.BranchId,
                TableId = dto.TableId,
                Total = dto.Total,
                DiscountPercent = dto.DiscountPercent,
                DiscountValue = dto.DiscountValue,
                Service = dto.Service,
                VatPercent = dto.TaxPercent,
                VatValue = dto.TaxValue,
                ChargingCost = dto.ChargingCost,
                Paid = dto.Paid,
                Rest = dto.Rest,
                CashPaid = dto.CashPaid,
                VisaPaid = dto.VisaPaid,
                PersonsCount = dto.PersonsCount,
                TableTime = dto.TableTime,
                RoomId = dto.RoomId,
                DeviceId = dto.DeviceId,
                StoreId = dto.StoreId,
                EMenuBillId = dto.EMenuBillId,
                paymentTypeId = dto.PaymentTypeId,
                RestPaid = dto.RestPaid,
                DeliveryAreaCostId = dto.DeliveryAreaCostId,
                Notes = dto.Notes,
                InKitchen = dto.InKitchen,
                CarType = dto.CarType,
                CarColor = dto.CarColor,
                CarPlateNo = dto.CarPlateNo,
                UseBillTypeInDailyCounts = dto.UseBillTypeInDailyCounts,
                CountIsSessionNotTimes = dto.CountIsSessionNotTimes,
                TreasuryId = dto.TreasuryId,
                IsMethodsOfPayment = dto.IsMethodsOfPayment,
                safes = safes,
                Transactions = transactions,
                Additions = additions,
                Bill_Paid = paid,
                Bill_Rest = isAagel ? (finalValue - paid) : 0,
            };
            #endregion

            if (!CurrentUser.IsAdmin)
            {
                var permissions = await _permissionBusiness.CurrentPermissionsAsync();

                var validator = new SaleBillPermissionValidator(permissions, _unitOfWork);
                await validator.Validate(businessDto);
            }

            var result = await _saleBillBusiness.AddEditSaleBillAsync(null, CurrentUser.SysK, businessDto, isTablet);

            if (result == null)
                return Ok(ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

            _saleBillBusiness.AddSaleBillLog(result, sessionId, true);

            return Ok(ApiResponse<object>.Ok(
                new
                {
                    billId = result.Id
                },
                Messages.AddedSuccessfully
            ));
        }

        [ApiPermissionFilter(213)]
        [Route("api/bills/sales/{id}/finish"), HttpPost]
        public async Task<IHttpActionResult> Finish(string id, string deliveryId = null, decimal? paidAmount = null)
        {
            await _saleBillBusiness.FinishOrder(id, CurrentUser.IsAdmin, deliveryId, paidAmount);
            return Ok(ApiResponse<object>.Ok(Messages.InvoiceClosedSuccessfully));
        }

        [ApiPermissionFilter(127)]
        [Route("api/bills/sales/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] SaleBillWebDto dto, bool isTablet = false)
        {
            #region supposed to be prepared in the business
            decimal totalAfterDiscount = (dto.Total ?? 0) - (dto.DiscountValue ?? 0);
            decimal totalAfterService = totalAfterDiscount + (dto.Service ?? 0);
            decimal totalAfterVat = RoundCashier(totalAfterService + (dto.TaxValue ?? 0));
            decimal finalValue = totalAfterVat + (dto.ChargingCost ?? 0);

            var isAagel = !dto.IsCash ?? false;
            decimal paid;
            if (!isAagel)
            {
                paid = finalValue;
            }
            else
            {
                paid = dto.Paid ?? 0;
            }
            #endregion
            #region Prepare Dto
            var transactions = dto.Transactions
        .Select((item, index) => new SaleBillTransactionDto
        {
            Id = item.Id,
            UserId = CurrentUser.UserId,
            SessionId = dto.SessionId,
            ComponentID = item.ComponentID,
            ItemId = item.ItemId,
            name = item.Name,
            UnitId = item.UnitId,
            notes = item.Notes,
            relatedTrxID = item.RelatedTrxID,
            RowNo = index + 1,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            DiscountPercent = item.DiscountPercent,
            DiscountValue = item.DiscountValue,
            TimeStop = item.TimeStop,
            AddedDate = item.AddedDate,
        }).ToList();

            var transactionCount = transactions.Count;

            var additions = dto.Additions
           .Select((item, index) =>
           {
               var parent = transactions.FirstOrDefault(p =>
                   p.ItemId == item.RelatedItemId ||
                   p.ComponentID == item.RelatedItemId);

               if (parent == null)
                   throw new ValidationException(Messages.InvalidAdditionParent);

               return new SaleBillTransactionDto
               {
                   Id = item.Id,
                   UserId = CurrentUser.UserId,
                   SessionId = dto.SessionId,
                   ComponentID = item.ComponentID,
                   ItemId = item.ItemId,
                   name = item.Name,
                   UnitId = item.UnitId,
                   notes = item.Notes,
                   relatedTrxID = item.RelatedTrxID,
                   RowNo = transactionCount + index,
                   RelatedItemId = item.RelatedItemId,
                   RelatedRowNo = parent.RowNo,
                   Quantity = item.Quantity,
                   UnitPrice = item.UnitPrice,
                   DiscountPercent = item.DiscountPercent,
                   DiscountValue = item.DiscountValue,
                   TimeStop = item.TimeStop,
                   AddedDate = item.AddedDate,
               };
           }).ToList();

            var businessDto = new SaleBillDto
            {
                Id = id,
                BillDate = dto.BillDate,
                Client_Id = dto.ClientId,
                Client_Name = dto.ClientName,
                Client_Address = dto.ClientAddress,
                Client_Phone = dto.ClientPhone,
                Session_Id = dto.SessionId,
                User_Id = CurrentUser.UserId,
                Is_Cash = dto.IsCash,
                type = dto.TypeId,
                SalaCaptinId = dto.CaptainId,
                IsDone = dto.IsDone,
                IsRefund = dto.IsRefund,
                BranchId = CurrentUser.BranchId,
                TableId = dto.TableId,
                Total = dto.Total,
                DiscountPercent = dto.DiscountPercent,
                DiscountValue = dto.DiscountValue,
                Service = dto.Service,
                VatPercent = dto.TaxPercent,
                VatValue = dto.TaxValue,
                ChargingCost = dto.ChargingCost,
                Paid = dto.Paid,
                Rest = dto.Rest,
                CashPaid = dto.CashPaid,
                VisaPaid = dto.VisaPaid,
                PersonsCount = dto.PersonsCount,
                TableTime = dto.TableTime,
                RoomId = dto.RoomId,
                DeviceId = dto.DeviceId,
                StoreId = dto.StoreId,
                EMenuBillId = dto.EMenuBillId,
                paymentTypeId = dto.PaymentTypeId,
                RestPaid = dto.RestPaid,
                DeliveryAreaCostId = dto.DeliveryAreaCostId,
                Notes = dto.Notes,
                InKitchen = dto.InKitchen,
                CarType = dto.CarType,
                CarColor = dto.CarColor,
                CarPlateNo = dto.CarPlateNo,
                UseBillTypeInDailyCounts = dto.UseBillTypeInDailyCounts,
                CountIsSessionNotTimes = dto.CountIsSessionNotTimes,
                Transactions = transactions,
                Additions = additions,
                Bill_Paid = paid,
                Bill_Rest = isAagel ? (finalValue - paid) : 0,
            };

            #endregion

            if (!CurrentUser.IsAdmin)
            {
                var permissions = await _permissionBusiness.CurrentPermissionsAsync();

                var oldBill = await _unitOfWork.db.tbl_SaleBills
                    .SingleOrDefaultAsync(x =>
                        x.Id == id &&
                        x.SysK == CurrentUser.SysK &&
                        x.IsDeleted != true);

                if (oldBill == null)
                    throw new BadRequestException(Messages.InvoiceNotFound);

                var validator = new UpdateSaleBillPermissionValidator(permissions, _unitOfWork, id);
                await validator.Validate(businessDto);
            }

            var result = await _saleBillBusiness.AddEditSaleBillAsync(id, CurrentUser.SysK, businessDto, isTablet);

            if (result == null)
                return Ok(ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

            string sessionId = await _sessionBusiness.GetCurrentSessionId();

            _saleBillBusiness.AddSaleBillLog(result, sessionId, false);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

        }

        [BranchPermissionFilter(91)]
        [Route("api/bills/sales/deleted"), HttpGet]
        public async Task<IHttpActionResult> DeletedOrders([FromUri] PaginationDTO dto,int? branchId = null)
        {

            var result = await _billBusiness.GetDeletedOrdersAsync(dto,branchId);
            return Ok(result);
        }

        [ApiPermissionFilter(2)]
        [Route("api/bills/sales/{billId}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string billId)
        {

            await _billBusiness.DeleteSaleBillAsync(billId);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        //[ApiPermissionFilter(121)]
        //[Route("api/bills/sales/{billId}/restore"), HttpPut]
        //public async Task<IHttpActionResult> RestoreDeletedBill(string billId)
        //{
        //    await _billBusiness.RestoreDeletedBillAsync(billId);

        //    return Ok(ApiResponse<object>.Ok(Messages.RestoredSuccessfully));
        //}

        //[ApiPermissionFilter(125)]
        //[Route("api/bills/sales/{billId}/permanently-delete"), HttpDelete]
        //public async Task<IHttpActionResult> PermanentlyDeleteBill(string billId)
        //{
        //    await _billBusiness.PermanentlyDeleteBillAsync(billId);

        //    return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        //}

        [BranchPermissionFilter(6)]
        [Route("api/bills/sales/products-collection"), HttpGet]
        public async Task<IHttpActionResult> ProductCollection([FromUri] PaginationDTO dto, [FromUri] CollectionSaleProductsSM sm)
        {
            if (!string.IsNullOrEmpty(sm?.BillType))
            {
                sm.BillType = OneClickBusiness.Common.Helper.ToArabic(
                    (OrderType)int.Parse(sm.BillType)
                );
            }
            var result = await _collectionProductsBusiness.GetCollectionSaleProducts(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(110)]
        [Route("api/bills/sales/products-collection/report"), HttpGet]
        public IHttpActionResult PrepareProductCollectionReport([FromUri] CollectionSaleProductsSM sm, string search = null)
        {
            sm = sm ?? new CollectionSaleProductsSM();
            if (!string.IsNullOrEmpty(sm.BillType))
            {
                sm.BillType = OneClickBusiness.Common.Helper.ToArabic(
                    (OrderType)int.Parse(sm.BillType)
                );
            }
            string reportName = "ProductCollection.rpt";

            DataTable data = _collectionProductsBusiness.GetItemsSoldQuantityAdo(

                sm.BranchId != null
                ? sm.BranchId
                : null,

                string.IsNullOrEmpty(sm.SessionId)
                ? null
                : sm.SessionId,

                string.IsNullOrEmpty(sm.CategoryId)
                ? null
                : sm.CategoryId,

                string.IsNullOrEmpty(sm.BillType)
                ? null
                : sm.BillType,

                sm.FromDate != null
                ? sm.FromDate
                : null,

                sm.ToDate != null
                ? sm.ToDate
                : null,

                string.IsNullOrEmpty(search)
                ? null
                : search,

                sm.MenuId != null
                ? sm.MenuId
                : null,

                sm.SessionDate != null
                ? sm.SessionDate
                : null,

                string.IsNullOrEmpty(sm.CaptainId)
                ? null
                : sm.CaptainId

            );

            var path = ReportService.GeneratePdf(
                reportName,
                null,
                "",
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                null,
                data);

            return Ok(path);
        }

        [ApiPermissionFilter(7)]
        [Route("api/bills/sales/components-collection"), HttpGet]
        public async Task<IHttpActionResult> ComponentCollection([FromUri] PaginationDTO dto, [FromUri] CollectionSaleComponentsSM sm)
        {
            var result = await _collectionComponentsBusiness.GetCollectionSaleComponents(dto, sm);
            return Ok(result);
        }

        [Route("api/bills/sales/offers"), HttpGet]
        public async Task<IHttpActionResult> GetCurrentCategoryOffers()
        {
            var result = await _billBusiness.GetCurrentCategoryOffers();
            return Ok(result);
        }

        [Route("api/bills/sales/{billId}/person-count"), HttpPut]
        public async Task<IHttpActionResult> ChangeBillDevice(string billId, int personCount)
        {

            var result = await _playStatyionBusiness.UpdateBillPersonsCountAsync(billId, personCount);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.PersonCountUpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [Route("api/bills/sales/{billId}/device/{newDeviceId}")]
        [HttpPut]
        public async Task<IHttpActionResult> ChangeBillDevice(string billId, string newDeviceId)
        {
            var result = await _playStatyionBusiness.ChangeBillDeviceAsync(billId, newDeviceId);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.BillDeviceChangedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(110)]
        [Route("api/bills/sales/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] SaleBillReport sm)
        {
            var data = _billBusiness.GetSaleBillReport(sm);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                data.Pairs);

            return Ok(path);
        }

        [ApiPermissionFilter(110)]
        [Route("api/bills/{id}/sales/report"), HttpGet]
        public async Task<IHttpActionResult> PrepareSaleBillReport(string id)
        {
            var data = await _reportFunctions.PrintSaleBillReport(id);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                data.Pairs);

            return Ok(path);
        }


    }
}

