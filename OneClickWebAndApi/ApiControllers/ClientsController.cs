using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebApi.Data.ImportantFunctions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ClientsController : BaseApiController
    {
        private readonly ClientsBusiness _clientsBusiness;

        public ClientsController(ClientsBusiness clientsBusiness)
        {
            _clientsBusiness = clientsBusiness;
        }

        [BranchPermissionFilter(35)]
        [Route("api/clients"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] ClientSM sm)
        {
            var result = await _clientsBusiness.GetClientsAsync(dto, sm);
            return Ok(result);
        }
        [ApiPermissionFilter(35)]
        [Route("api/clients/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _clientsBusiness.GetClientById(id);
            return Ok(result);
        }
        [BranchPermissionFilter(34)]
        [Route("api/clients"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ClientDTO dto)
        {
            dto.ClientNo = await _clientsBusiness.GetClientNoAsync();
            dto.BranchId = dto.BranchId;

            var isSuccess = await _clientsBusiness.AddEditClientAsync(dto);
            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(34)]
        [Route("api/clients/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ClientDTO dto)
        {
            dto.Id = id;
            dto.BranchId = dto.BranchId;
            var isSuccess = await _clientsBusiness.AddEditClientAsync(dto);

            if (isSuccess)
                return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

            return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

        [ApiPermissionFilter(42)]
        [Route("api/clients/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _clientsBusiness.DeleteClientAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [Route("api/clients/{id}/credits"), HttpGet]
        public async Task<decimal> GetCustomerDepits(string id)
        {
            return await _clientsBusiness.GetCustomerDepits(id);
        }

        [ApiPermissionFilter(132)]
        [Route("api/clients/inactive"), HttpGet]
        public async Task<IHttpActionResult> GetDeActiveClients([FromUri] PaginationDTO dto)
        {
            var result = await _clientsBusiness.GetDeActiveClients(dto);
            return Ok(result);
        }

        [Route("api/clients/{id}/addresses"), HttpGet]
        public async Task<IHttpActionResult> GetClientsAddresses(string id)
        {
            var result = await _clientsBusiness.GetClientAddresses(id);
            return Ok(result);
        }
        [Route("api/clients/{id}/addresses"), HttpPut]
        public async Task<IHttpActionResult> AddEditAddresses(string id, List<ClientAddressDTO> dto)
        {
            var result = await _clientsBusiness.AddEditAddresses(id, dto);
            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }
        [ApiPermissionFilter(225)]
        [Route("api/clients/{id}/previous-bills"), HttpGet]
        public async Task<IHttpActionResult> GetPreviousBill(string id)
        {
            var result = await _clientsBusiness.GetClientPreviousSaleBill(id);
            return Ok(result);
        }

        [BranchPermissionFilter(110)]
        [Route("api/client/report"), HttpGet]
        public IHttpActionResult PrepareBoonReport([FromUri]ClientSM sm)
        {
            sm = sm ?? new ClientSM();

            var data = _clientsBusiness.GetClientsReport(sm);
            string reportName = "Client_AR.rpt";
            string reportTitle = "تقرير العملاء";


            var path = ReportService.GeneratePdf(
                reportName,
                null,
                reportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                null,
                data.Rows);

            return Ok(path);
        }
    }

}

