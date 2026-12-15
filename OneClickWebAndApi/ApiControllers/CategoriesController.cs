using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Helpers;
using OneClickWebAndApi.Responses;
using OneClickWebApi.Data.ImportantFunctions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class CategoriesController : BaseApiController
    {
        private readonly CategoryBusiness _categoryBusiness;

        public CategoriesController(CategoryBusiness categoryBusiness)
        {
            _categoryBusiness = categoryBusiness;
        }

        [ApiPermissionFilter(58)]
        [Route("api/Categories"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        {

            var result = await _categoryBusiness.GetAllAsync(dto);
            var hasAdditionCategory = await _categoryBusiness.HasAdditionCategory();
            var responseList = result.Data.Select(Category => new CategoryVM
            {
                Id = Category.Id,
                No = Category.No,
                CategoryName = Category.CategoryName,
                CategoryDescription = Category.CategoryDescription,
                IsAddition = Category.IsAddition,
                MenuName = Category.MenuName,
                DiscountPercent = Category.DiscountPercent,
                IsVisable = Category.IsVisable,
                MenuId = Category.MenuId,
                EMenuSubCategoryId = Category.EMenuSubCategoryId,
            }).ToList();

            var pagedResponse = PagedResponse<CategoryVM, bool>.Create(
                    responseList,
                    dto?.Page ?? 1,
                    dto?.PageSize ?? 10,
                    result.TotalCounts,
                    hasAdditionCategory
                );
            return Ok(pagedResponse);
        }

        [ApiPermissionFilter(59)]
        [Route("api/Categories"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] CategoryDTO dto)
        {
            if (!ModelState.IsValid)
                return Ok(ApiResponse<object>.Fail(Messages.DataRequired, 400));

            var result = await _categoryBusiness.AddEditAsync(dto);

            if (result == null)
                return Ok(ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

            return Ok(ApiResponse<object>.Ok(Messages.AddedSuccessfully));
        }

        [ApiPermissionFilter(59)]
        [Route("api/Categories/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] CategoryDTO dto)
        {
            if (!ModelState.IsValid)
                return Ok(ApiResponse<object>.Fail(Messages.DataRequired, 400));

            var result = await _categoryBusiness.AddEditAsync(dto, id);

            if (result == null)
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

        }

        [ApiPermissionFilter(60)]
        [Route("api/Categories/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _categoryBusiness.DeleteAsync(id);

            if (result == null)
                return Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));

            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

        [ApiPermissionFilter(234)]
        [Route("api/Categories/SetAdditionCategory/{id}"), HttpPost]
        public async Task<IHttpActionResult> SetAdditionCategory(string id)
        {
            await _categoryBusiness.AssignAdditionCategory(id);

            return Ok(ApiResponse<object>.Ok(Messages.CategoryAddonEnabled));
        }

        [ApiPermissionFilter(235)]
        [Route("api/Categories/ClearAdditionCategories"), HttpPost]
        public async Task<IHttpActionResult> ClearAdditionCategories()
        {
            await _categoryBusiness.UnassignAllAdditionCategories();

            return Ok(ApiResponse<object>.Ok(Messages.CategoryAddonDisabled));
        }

        [ApiPermissionFilter(110)]
        [Route("api/Categories/report"), HttpGet]
        public IHttpActionResult PrepareReport([FromUri] NumberSm sm, int? langIndex = 0)
        {
            sm = sm ?? new NumberSm();

            var data = _categoryBusiness.GetCategoriesReport(
                sm.FromNum,
                sm.ToNum,
                langIndex.Value);

            var path = ReportService.GeneratePdf(
                data.ReportName,
                data.Query,
                data.ReportTitle,
                CurrentUser.UserId,
                CurrentUser.UserName,
                CurrentUser.SysK);

            return Ok(path);
        }
    }

}

