using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using System.Threading.Tasks;
using System.Web.Http;
using OneClickBusiness.Base;
using System.Security.Claims;
using OneClickWebApi.Data.ImportantFunctions;
using OneClickWebAndApi.Filters;
using OneClickBusiness.VM;
using OneClickData.Services;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Collections.Generic;
using OneClickBusiness.Helpers;
using OneClickData.Extentions;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class StatementsController : BaseApiController
    {
        private readonly AccountsBusiness _accountsBusiness;
        private readonly ClientsBusiness _clientsBusiness;
        private readonly VendorBusiness _vendorBusiness;
        private readonly UnitOfWork _unitOfWork;

        public StatementsController(AccountsBusiness accountsBusiness, ClientsBusiness clientsBusiness, UnitOfWork unitOfWork, VendorBusiness vendorBusiness)
        {
            _accountsBusiness = accountsBusiness;
            _clientsBusiness = clientsBusiness;
            _unitOfWork = unitOfWork;
            _vendorBusiness = vendorBusiness;
        }

        [ApiPermissionFilter(41)]
        [Route("api/accounts/clients/{id}/statements/summary"), HttpGet]
        public async Task<IHttpActionResult> ClientStatementsSummary([FromUri] PaginationDTO dto, [FromUri] ClientConsolidationSM sm, string id)
        {
            sm.ClientId = id;
            var result = await _clientsBusiness.GetClientStatementsSummary(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(110)]
        [Route("api/accounts/clients/{id}/statements/summary/report"), HttpGet]
        public IHttpActionResult ClientStatementsSummaryReport([FromUri] DateSM sm, string id)
        {
            string reportName = "ClientStatement.rpt";

            var data = _clientsBusiness.GetClientStatement(id, sm.FromDate, sm.ToDate);
            Dictionary<string, object> pairs = new Dictionary<string, object>
            {
                { "CompanyName", data.CompanyName },
                { "BranchAddress", data.BranchAddress },
                { "BranchMobile", data.BranchMobile },

                { "ClientName", data.ClientName },
                { "ClientCode", data.ClientCode },
                { "ClientAddress", data.ClientAddress },
                { "ClientPhone", data.ClientPhone },

                { "StartDate", data.StartDate },
                { "EndDate", data.EndDate },

                { "ImageUrl", data.ImageUrl },

                { "totalDepits", data.TotalDepits.FormatDecimals() },
                { "TotalCredits", data.TotalCredits.FormatDecimals() },
                { "TotalBalnce", data.Balance.FormatDecimals() },

                { "TotalSales", data.TotalSales },
                { "TotalRefundedSales", data.TotalRefundedSales },
                { "NetSales", data.NetSales }
            };

            var path = ReportService.GeneratePdf(
                reportName,
                null,
                "",
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                pairs,
                data.Rows);

            return Ok(path);
        }

        [ApiPermissionFilter(41)]
        [Route("api/accounts/clients/{id}/statements/detailed"), HttpGet]
        public async Task<IHttpActionResult> ClientStatementsDetailed([FromUri] PaginationDTO dto, [FromUri] CustomerStatementSM sm, string id)
        {
            sm.ClientId = id;
            var result = await _clientsBusiness.GetClientStatementsDetailed(dto, sm);
            return Ok(result);
        }

        [ApiPermissionFilter(110)]
        [Route("api/accounts/clients/{id}/statements/detailed/report"), HttpGet]
        public IHttpActionResult ClientStatementsDetailedReport([FromUri] DateSM sm, string id)
        {
            string reportName = "ConsolidatedClientStatement.rpt";
            string reportTitle = "كشف حساب عميل";

            var data = _clientsBusiness.GetClientStatementSummary(id, sm.FromDate, sm.ToDate);
            Dictionary<string, object> pairs = new Dictionary<string, object>
            {
                { "CompanyName", data.CompanyName },
                { "BranchAddress", data.BranchAddress },
                { "BranchMobile", data.BranchMobile },

                { "ClientName", data.ClientName },
                { "ClientCode", data.ClientCode },
                { "ClientAddress", data.ClientAddress },
                { "ClientPhone", data.ClientPhone },

                { "StartDate", data.StartDate },
                { "EndDate", data.EndDate },

                { "totalDepits", data.TotalDepits.showThousandSeperatorToStr() },
                { "TotalCredits", data.TotalCredits.showThousandSeperatorToStr() },
                { "TotalBalnce", data.TotalBalance.showThousandSeperatorToStr() },

                { "TotalSales", data.TotalSales },
                { "TotalRefundedSales", data.TotalRefundedSales },
                { "NetSales", data.NetSales }
            };

            var path = ReportService.GeneratePdf(
                reportName,
                null,
                reportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                pairs,
                data.Rows);

            return Ok(path);
        }

        [ApiPermissionFilter(33)]
        [Route("api/accounts/vendors/{id}/statements/summary"), HttpGet]
        public async Task<IHttpActionResult> VendorStatementsSummary([FromUri] PaginationDTO dto, [FromUri] ClientConsolidationSM sm, string id)
        {
            sm.ClientId = id;

            var result = await _clientsBusiness.GetClientStatementsSummary(dto, sm, false);
            return Ok(result);
        }
        [ApiPermissionFilter(110)]
        [Route("api/accounts/vendors/{id}/statements/summary/report"), HttpGet]
        public IHttpActionResult VendorStatementsReport([FromUri] DateSM sm, string id)
        {
            string reportName = "ConsolidatedVendorStatement.rpt";
            string reportTitle = "كشف حساب مورد";

            var data = _vendorBusiness.GetVendorReport(id, sm.FromDate, sm.ToDate);

            Dictionary<string, object> pairs = new Dictionary<string, object>
            {
                { "CompanyName", data.CompanyName },
                { "BranchAddress", data.BranchAddress },
                { "BranchMobile", data.BranchMobile },

                { "ClientName", data.ClientName },
                { "ClientCode", data.ClientNo },

                { "StartDate", data.StartDate },
                { "EndDate", data.EndDate },

                { "totalDepits", data.TotalDebits.showThousandSeperatorToStr() },
                { "TotalCredits", data.TotalCredits.showThousandSeperatorToStr() },
                { "TotalBalnce", data.Balance.showThousandSeperatorToStr() },

            };

            var path = ReportService.GeneratePdf(
                reportName,
                null,
                reportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                pairs,
                data.Rows);

            return Ok(path);
        }


        [ApiPermissionFilter(33)]
        [Route("api/accounts/vendors/{id}/statements/detailed"), HttpGet]
        public async Task<IHttpActionResult> VendorStatementsDetailed([FromUri] PaginationDTO dto, [FromUri] CustomerStatementSM sm, string id)
        {
            sm.ClientId = id;

            var result = await _clientsBusiness.GetClientStatementsDetailed(dto, sm, false);
            return Ok(result);
        }

        [ApiPermissionFilter(110)]
        [Route("api/accounts/vendors/{id}/statements/detailed/report"), HttpGet]
        public IHttpActionResult VendorStatementsDetailedReport([FromUri] DateSM sm, string id)
        {
            string reportName = "CRVendorStatement.rpt";

            var data = _vendorBusiness.GetVendorStatement(id, sm.FromDate, sm.ToDate);
            Dictionary<string, object> pairs = new Dictionary<string, object>
            {
                { "CompanyName", data.CompanyName },
                { "BranchAddress", data.BranchAddress },
                { "BranchMobile", data.BranchMobile },

                { "ClientName", data.ClientName },
                { "ClientPhone", data.ClientPhone },
                { "ClientAddress", data.ClientAddress },
                { "ClientCode", data.ClientCode },

                { "BillDate", data.BillDate },

                { "ImageUrl", data.ImageUrl },

                { "totalDepits", data.TotalDebits.FormatDecimals() },
                { "TotalCredits", data.TotalCredits.FormatDecimals() },

                { "totalBalnce", data.Balance },
            };

            var path = ReportService.GeneratePdf(
                reportName,
                null,
                "",
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK,
                pairs,
                data.Rows);

            return Ok(path);

        }
    }
}

