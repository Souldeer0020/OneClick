using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class MoneySafesController : BaseApiController
    {
        private readonly MoneySafesBusiness _safesBusiness;

        public MoneySafesController(MoneySafesBusiness safesBusiness)
        {
            _safesBusiness = safesBusiness;
        }

        [BranchPermissionFilter(257)]
        [Route("api/MoneySafes"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, int? branchId = null)
        {

            var result = await _safesBusiness.GetAllAsync(dto, branchId);
            return Ok(result);
        }

        [BranchPermissionFilter(258)]
        [Route("api/MoneySafes"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] MoneySafeDTO dto)
        {
            var result = await _safesBusiness.AddEditMoneySafeAsync(dto);

            return result
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [BranchPermissionFilter(258)]
        [Route("api/MoneySafes/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] MoneySafeDTO dto)
        {
            dto.Id = id;
            var result = await _safesBusiness.AddEditMoneySafeAsync(dto);

            return result
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(259)]
        [Route("api/MoneySafes/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _safesBusiness.DeleteMoneySafeAsync(id);

            return result
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(263)]
        [Route("api/MoneySafes/Report/{safeId}"), HttpGet]
        public IHttpActionResult Report([FromUri] PaginationDTO dto, string safeId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var filter = new SafeStatementFilterDTO
            {
                SafeId = safeId,
                FromDate = fromDate,
                ToDate = toDate,
                Search = dto.Search
            };
            var result = _safesBusiness.GetSafeStatementWithSummary(filter);
            var totalCounts = result.Data.Count;

            var pagedRows = result.Data
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();
            var paged = PagedResponse<SafeAccountVM, SafeStatementSummaryVM>.Create(pagedRows, dto.Page, dto.PageSize, totalCounts, result.Summary);
            return Ok(paged);
        }

        [ApiPermissionFilter(48)]
        [Route("api/MoneySafes/Reports/Monthly"), HttpGet]
        public async Task<IHttpActionResult> MonthlySafeReport([FromUri] DateSM sm, string sessionId = null)
        {
            var langIndex = Helpers.LanguageHelper.IsEnglish ? 1 : 0;
            var result = await _safesBusiness.GetMonthlySafeReportAsync(sm, sessionId, langIndex);
            return Ok(result);
        }

        [Route("api/MoneySafes/{id}/Balances"), HttpGet]
        public async Task<IHttpActionResult> GetMoneySafeBalance(string id)
        {
            var result = await _safesBusiness.GetSafeBalanceAsync(id, DateTime.Now.AddDays(1));
            return Ok(result);
        }

        [ApiPermissionFilter(71)]
        [Route("api/MoneySafes/Defaults"), HttpPut]
        public async Task<IHttpActionResult> MachineDefaultSafes([FromBody] CashierMachineSafesDTO dto)
        {

            dto.MachineId = CurrentUser.MachineId;

            var result = await _safesBusiness.UpdateMachineDefaultSafesAsync(dto);

            return result
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [Route("api/MoneySafes/Defaults"), HttpGet]
        public async Task<IHttpActionResult> GetMachineDefaultSafes()
        {
            var result = await _safesBusiness.GetCashierMachineWithSafesAsync(CurrentUser.MachineId);
            return Ok(result);
        }
    }

}

