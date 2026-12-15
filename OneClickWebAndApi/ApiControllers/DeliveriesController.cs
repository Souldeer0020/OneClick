using Microsoft.IdentityModel.Tokens;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class DeliveriesController : BaseApiController
    {
        private readonly DeliveryBusiness _deliveryBusiness;

        public DeliveriesController(DeliveryBusiness deliveryBusiness)
        {
            _deliveryBusiness = deliveryBusiness;
        }

        [BranchPermissionFilter(74)]
        [Route("api/deliveries"), HttpGet]
        public async Task<IHttpActionResult> GetDeliveries([FromUri] PaginationDTO dto, [FromUri] DeliverSM sm)
        {
            var result = await _deliveryBusiness.GetAllAsync(dto, sm);

            var responseList = result.Data.Select(delivery => new DeliveryWebResponse
            {
                Id = delivery.Id,
                No = delivery.No,
                DeliverName = delivery.DeliverName,
                Phone1 = delivery.Phone1,
                Phone2 = delivery.Phone2,
                Address = delivery.Address,
                BirthDate = delivery.BirthDate,
                IdNumber = delivery.IdNumber,
                WarrantyIdNumber = delivery.WarrantyIdNumber,
                Available = delivery.Available,
                Default = delivery.Default,
                BranchId = delivery.BranchId,
                BranchName = delivery.BranchName
            }).ToList();

            var pagedResponse = PagedResponse<DeliveryWebResponse>.Create(
                responseList,
                dto?.Page ?? 1,
                dto?.PageSize ?? 10,
                result.TotalCounts
            );

            return Ok(pagedResponse);
        }

        [ApiPermissionFilter(74)]
        [Route("api/Deliveries/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _deliveryBusiness.GetByIdAsync(id);
            return Ok(result);
        }

        [BranchPermissionFilter(75)]
        [Route("api/Deliveries"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] DeliveryWebDTO dto)
        {
            var businessDto = new DeliveryDTO
            {
                BranchId = dto.BranchId,
                DeliverName = dto.DeliverName,
                Phone1 = dto.Phone1,
                Phone2 = dto.Phone2,
                Address = dto.Address,
                BirthDate = dto.BirthDate,
                IdNumber = dto.IdNumber,
                WarrantyIdNumber = dto.WarrantyIdNumber,
                Default = dto.Default

            };
            await _deliveryBusiness.AddEditDeliverymanAsync(businessDto, true);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [BranchPermissionFilter(75)]
        [Route("api/Deliveries/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] DeliveryWebDTO dto)
        {
            var businessDto = new DeliveryDTO
            {
                Id = id,
                BranchId = dto.BranchId,
                DeliverName = dto.DeliverName,
                Phone1 = dto.Phone1,
                Phone2 = dto.Phone2,
                Address = dto.Address,
                BirthDate = dto.BirthDate,
                IdNumber = dto.IdNumber,
                WarrantyIdNumber = dto.WarrantyIdNumber,
                Default = dto.Default
            };
            await _deliveryBusiness.AddEditDeliverymanAsync(businessDto, true);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

        }

        [ApiPermissionFilter(76)]
        [Route("api/Deliveries/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _deliveryBusiness.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [ApiPermissionFilter(75)]
        [Route("api/deliveries/toggle-availability"), HttpPost]
        public async Task<IHttpActionResult> ToggleAvailability(List<string> deliveryIds)
        {
            await _deliveryBusiness.ToggleDeliveryAvailabilityAsync(deliveryIds);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }
        [ApiPermissionFilter(75)]
        [Route("api/Deliveries/{id}/UnSetAvailable"), HttpPost]
        public async Task<IHttpActionResult> UnAvailable(string id)
        {
            await _deliveryBusiness.SetAvailableByDeliveryId(id);

            return Ok(ApiResponse<object>.Ok(Messages.AssignedSuccessfully));
        }
        [ApiPermissionFilter(75)]
        [Route("api/Deliveries/SetAllAvailable"), HttpPost]
        public async Task<IHttpActionResult> SetAllAvailable()
        {
            await _deliveryBusiness.SetAllAvailable();

            return Ok(ApiResponse<object>.Ok(Messages.AssignedSuccessfully));
        }

        [ApiPermissionFilter(75)]
        [Route("api/Deliveries/UnSetAvailable"), HttpPost]
        public async Task<IHttpActionResult> SetAllNonAvailable()
        {
            await _deliveryBusiness.SetAllNonAvailable();

            return Ok(ApiResponse<object>.Ok(Messages.UnassignedSuccessfully));
        }
    }

}

