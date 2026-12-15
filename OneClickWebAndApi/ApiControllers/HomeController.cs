using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Models;
using OneClickWebAndApi.Responses;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class HomeController : BaseApiController
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly HomeBusiness _homeBusiness;

        public HomeController(UnitOfWork unitOfWork,HomeBusiness homeBusiness)
        {
            _unitOfWork = unitOfWork;
            _homeBusiness = homeBusiness;
        }

        [Route("api/home"), HttpGet]
        public async Task<IHttpActionResult> Get()
        {
            var result = await _homeBusiness.GetDashboardAsync(CurrentUser.IsAdmin);
            return Ok(result);
        }
 }

}

