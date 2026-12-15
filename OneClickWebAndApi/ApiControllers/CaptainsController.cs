using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]

    [SessionKeyFilter]
    public class CaptainsController : BaseApiController
    {
        private readonly SalaCaptainBusiness _salaCaptainBusiness;

        public CaptainsController(SalaCaptainBusiness salaCaptainBusiness)
        {
            _salaCaptainBusiness = salaCaptainBusiness;
        }

        [BranchPermissionFilter(77)]
        [Route("api/Captains"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] SalaCaptainSM sm)
        {

            var result = await _salaCaptainBusiness.GetAllAsync(dto, sm);

            var responseList = result.Data.Select(captain => new SalaCaptainWebResponse
            {
                Id = captain.Id,
                No = captain.No,
                SalaCaptainName = captain.SalaCaptainName,
                Phone1 = captain.Phone1,
                Phone2 = captain.Phone2,
                Address = captain.Address,
                BirthDate = captain.BirthDate,
                Available = captain.Available,
                Default = captain.Default,
                IdNumber = captain.IdNumber,
                HallId = captain.HallId,
                HallName = captain.HallName,
                WarrantyIdNumber = captain.WarrantyIdNumber,
                BranchId = captain.BranchId,
                BranchName = captain.BranchName
            }).ToList();

            var pagedResponse = PagedResponse<SalaCaptainWebResponse>.Create(
                responseList,
                dto?.Page ?? 1,
                dto?.PageSize ?? 10,
                result.TotalCounts
            );
            return Ok(pagedResponse);
        }

        [ApiPermissionFilter(77)]
        [HttpGet]
        [Route("api/SalaCaptains/{id}")]
        public async Task<IHttpActionResult> GetById(string id)
        {
            var businessDto = await _salaCaptainBusiness.GetByIdAsync(id);

            if (businessDto == null)
                return Ok(ApiResponse<object>.Fail(Messages.ItemNotFound, 404));


            var webDto = new SalaCaptainWebResponse
            {
                Id = businessDto.Id,
                No = businessDto.No,
                SalaCaptainName = businessDto.SalaCaptainName,
                Phone1 = businessDto.Phone1,
                Phone2 = businessDto.Phone2,
                Address = businessDto.Address,
                BirthDate = businessDto.BirthDate,
                IdNumber = businessDto.IdNumber,
                HallId = businessDto.HallId,
                HallName = businessDto.HallName,
                WarrantyIdNumber = businessDto.WarrantyIdNumber,
                Available = businessDto.Available,
                Default = businessDto.Default,
                BranchId = businessDto.BranchId,
            };

            return Ok(webDto);
        }

        [BranchPermissionFilter(78)]
        [Route("api/Captains"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] SalaCaptainWebDTO dto)
        {
            var businessDto = new SalaCaptainDTO
            {
                SalaCaptainName = dto.SalaCaptainName,
                Phone1 = dto.Phone1,
                Phone2 = dto.Phone2,
                Address = dto.Address,
                BirthDate = dto.BirthDate,
                IdNumber = dto.IdNumber,
                WarrantyIdNumber = dto.WarrantyIdNumber,
                TableCategoryId = dto.HallId,
                Default = dto.Default,
                BranchId = dto.BranchId
            };

            var result = await _salaCaptainBusiness.AddEditSalaCaptainAsync(null, businessDto, true);

            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(78)]
        [Route("api/Captains/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] SalaCaptainWebDTO dto)
        {
            var businessDto = new SalaCaptainDTO
            {
                SalaCaptainName = dto.SalaCaptainName,
                Phone1 = dto.Phone1,
                Phone2 = dto.Phone2,
                Address = dto.Address,
                BirthDate = dto.BirthDate,
                IdNumber = dto.IdNumber,
                WarrantyIdNumber = dto.WarrantyIdNumber,
                TableCategoryId = dto.HallId,
                Default = dto.Default,
                BranchId = dto.BranchId
            };

            var result = await _salaCaptainBusiness.AddEditSalaCaptainAsync(id, businessDto, true);
            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        [ApiPermissionFilter(79)]
        [Route("api/Captains/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _salaCaptainBusiness.DeleteAsync(id);

            if (result)
                return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(78)]
        [Route("api/Captains/toggle-availability"), HttpPost]
        public async Task<IHttpActionResult> ToggleAvailability(List<string> captainIds)
        {
            await _salaCaptainBusiness.ToggleCaptainAvailabilityAsync(captainIds);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [ApiPermissionFilter(78)]
        [Route("api/Captains/SetAllAvailable"), HttpPost]
        public async Task<IHttpActionResult> SetAllAvailable()
        {
            await _salaCaptainBusiness.SetAllAvailable();

            return Ok(ApiResponse<object>.Ok(Messages.AssignedSuccessfully));
        }

        [ApiPermissionFilter(78)]
        [Route("api/Captains/UnSetAvailable"), HttpPost]
        public async Task<IHttpActionResult> SetAllNonAvailable()
        {
            await _salaCaptainBusiness.SetAllNonAvailable();

            return Ok(ApiResponse<object>.Ok(Messages.UnassignedSuccessfully));
        }
    }

}

