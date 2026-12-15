using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ProductsController : BaseApiController
    {
        private readonly ProductBusiness _productBusiness;

        public ProductsController(ProductBusiness productBusiness)
        {
            _productBusiness = productBusiness;
        }

        [ApiPermissionFilter(64)]
        [Route("api/Products"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto, string categoryId = null, bool? isMultiSize = null, bool? calculateItemCost = null)
        {
            calculateItemCost = calculateItemCost ?? false;
            var result = await _productBusiness.GetAllAsync(dto, categoryId, isMultiSize, calculateItemCost.Value);
            return Ok(result);
        }

        [ApiPermissionFilter(64)]
        [Route("api/Products/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var result = await _productBusiness.GetProductByIdAsync(id);
            return Ok(result);
        }

        [ApiPermissionFilter(65)]
        [Route("api/Products"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ProductDTO dto)
        {

            var result = await _productBusiness.AddEditProductWithTransactionAsync(dto);

            return result != null
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(65)]
        [Route("api/Products/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ProductDTO dto)
        {
            dto.Id = id;
            var result = await _productBusiness.AddEditProductWithTransactionAsync(dto);

            return result != null
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(66)]
        [Route("api/Products/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _productBusiness.DeleteProductAsync(id);

            return result
                   ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                   : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }
        [Route("api/Products/UpdatePricesByCategory/{categoryId}"), HttpPut]
        public async Task<IHttpActionResult> UpdatePricesByCategory(string categoryId, decimal? percent = null, decimal? value = null)
        {
            var result = await _productBusiness.UpdatePricesByCategoryAsync(categoryId, percent, value);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.PricesUpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }
        [Route("api/Products/UpdatePricesByBill/{billNo}"), HttpPut]
        public async Task<IHttpActionResult> UpdatePricesByBill(int billNo, decimal? percent = null, decimal? value = null)
        {
            var result = await _productBusiness.UpdatePricesByBillAsync(billNo, percent, value);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.PricesUpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [Route("api/Products/Counts/{categoryId}"), HttpGet]
        public async Task<IHttpActionResult> GetCountProductsByCategoryId(string categoryId)
        {
            var result = await _productBusiness.GetCountProductsByCategoryId(categoryId);
            return Ok(result);
        }
        [Route("api/Products/{id}/Additions"), HttpGet]
        public async Task<IHttpActionResult> GetProductAdditions(string id)
        {
            var result = await _productBusiness.GetProductAdditions(id);
            return Ok(result);
        }
    }
}

