using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Permissions;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Helpers;
using OneClickWebAndApi.Responses;
using OneClickWebApi.Data.ImportantFunctions;
using System.Collections.Generic;
using System.Data.Entity;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ClientPaymentsController : BaseApiController
    {
        private readonly ClientsBusiness _clientsBusiness;
        private readonly SessionBusiness _sessionBusiness;
        private readonly PermissionBusiness _permissionBusiness ;
        private readonly UnitOfWork _unitOfWork;

        public ClientPaymentsController(ClientsBusiness clientsBusiness, SessionBusiness sessionBusiness, PermissionBusiness permissionBusiness, UnitOfWork unitOfWork)
        {
            _clientsBusiness = clientsBusiness;
            _sessionBusiness = sessionBusiness;
            _permissionBusiness = permissionBusiness;
            _unitOfWork = unitOfWork;
        }

        [ApiPermissionFilter(36)]
        [Route("api/client/payment"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, [FromUri] PaymentCustomersSM sm)
        {
            var result = await _clientsBusiness.GetPaymentCustomers(dto, sm);
            return Ok(result);
        }

        [BranchPermissionFilter(37)]
        [Route("api/client/payment"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ClientPaymentDTO dto)
        {
            string sessionId = await _sessionBusiness.GetCurrentSessionId();
            if (string.IsNullOrEmpty(sessionId))
                return Ok(ApiResponse<object>.Fail(Messages.ShiftMustBeOpened, 400));

            var debts = await _clientsBusiness.GetCustomerDepits(dto.ClientId);
            if (!CurrentUser.IsAdmin)
            {
                var permissions = await _permissionBusiness.CurrentPermissionsAsync();

                new ClientPaymentValidator(permissions).Validate(dto,debts);
            }
            dto.SessionId = sessionId;
            dto.CreatedUserId = CurrentUser.UserId;
            dto.BranchId = dto.BranchId;
            dto.No = await _clientsBusiness.GetPaymentNoAsync();
            await _clientsBusiness.AddEditClientPaymentAsync(dto, false);

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [BranchPermissionFilter(214)]
        [Route("api/client/payment/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ClientPaymentDTO dto)
        {
            string sessionId = await _sessionBusiness.GetCurrentSessionId();
            if (string.IsNullOrEmpty(sessionId))
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Fail(Messages.ShiftMustBeOpened, 400));
            var debts = await _clientsBusiness.GetCustomerDepits(dto.ClientId);

            if (!CurrentUser.IsAdmin)
            {
                var permissions = await _permissionBusiness.CurrentPermissionsAsync();

                new ClientPaymentValidator(permissions)
                    .Validate(dto, debts);
            }

            dto.SessionId = sessionId;
            dto.Id = id;
            dto.CreatedUserId = CurrentUser.UserId;
            dto.BranchId = dto.BranchId;
            await _clientsBusiness.AddEditClientPaymentAsync(dto, true);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [ApiPermissionFilter(38)]
        [Route("api/client/payment/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            await _clientsBusiness.DeleteClientPaymentAsync(id);

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [ApiPermissionFilter(110)]
        [Route("api/client/payment/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] PaymentCustomersSM sm, int? langIndex = 0)
        {
            sm = sm ?? new PaymentCustomersSM();

            var data = _clientsBusiness.GetClientPaymentsReport(sm);
            string reportName = "ClientPaymentsReport_AR.rpt";
            string reportTitle = "تقرير سداد";

            if (langIndex == 1)
            {
                reportName = "ClientPaymentsReport_EN.rpt";
                reportTitle = "Payment Report";
            }

            var path = ReportService.GeneratePdf(
                reportName,
                null,
                reportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                null,
                data.Rows.ToArray());

            return Ok(path);
        }

        [ApiPermissionFilter(110)]
        [Route("api/client/payment/{id}/report"), HttpGet]
        public IHttpActionResult PrepareBoonReport(string id)
        {

            var data = _clientsBusiness.GetClientPaymentBoonReport(id);

            string reportName = "PaymentBoon.rpt";

            var pairs = new Dictionary<string, object>
                {
                    { "CustomerName", data.CustomerName },
                    { "No", data.No },
                    { "Date", data.Date },
                    { "RecievedFrom", data.RecievedFrom },
                    { "PaidTo", data.PaidTo },
                    { "BalanceBefore", data.BalanceBefore },
                    { "Balance", data.Balance },
                    { "DisPer", data.DisPer }
                };

            var path = ReportService.GeneratePdf(
                reportName,
                null,
                "",
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                pairs,
                null);

            return Ok(path);
        }

    }

}

