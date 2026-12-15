using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ExpensesSideController : BaseApiController
    {
        private readonly ExpensesBusiness _expensesBusiness;

        public ExpensesSideController(ExpensesBusiness expensesBusiness)
        {
            _expensesBusiness = expensesBusiness;
        }


        [ApiPermissionFilter(89)]
        [Route("api/ExpensesSide"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ExpenceSideDTO dto)
        {
            dto.Date = DateTime.Now;
            await _expensesBusiness.AddEditExpenceSideAsync(dto);
            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [ApiPermissionFilter(89)]
        [Route("api/ExpensesSide/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ExpenceSideDTO dto)
        {
            dto.Id = id;

            await _expensesBusiness.AddEditExpenceSideAsync(dto);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [ApiPermissionFilter(90)]
        [Route("api/ExpensesSide/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _expensesBusiness.DeleteExpenceSideAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

        }

    }

}

