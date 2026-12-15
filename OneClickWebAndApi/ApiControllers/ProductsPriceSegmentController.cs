using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ProductsPriceSegmentController : BaseApiController
    {
        private readonly ProductsPriceSegmentBusiness _productsPriceSegmentBusiness;

        public ProductsPriceSegmentController(ProductsPriceSegmentBusiness productsPriceSegmentBusiness)
        {
            _productsPriceSegmentBusiness = productsPriceSegmentBusiness;
        }

        [Route("api/ProductsPriceSegment/{productId}"), HttpGet]
        public async Task<IHttpActionResult> Get(string productId)
        {

            var result = await _productsPriceSegmentBusiness.GetByIdAsync(productId);
            return Ok(result);
        }

        [ApiPermissionFilter(256)]
        [Route("api/ProductsPriceSegment/{productId}"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] List<ProductPriceSegmentDTO> dto, string productId)
        {
            var result = await _productsPriceSegmentBusiness.AddEditProductPriceSegmentsAsync(productId, dto);

            return result
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(256)]
        [Route("api/ProductsPriceSegment/{productId}"), HttpPut]
        public async Task<IHttpActionResult> Edit([FromBody] List<ProductPriceSegmentDTO> dto, string productId)
        {
            await _productsPriceSegmentBusiness.AddEditProductPriceSegmentsAsync(productId, dto);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));

        }
        [ApiPermissionFilter(256)]
        [Route("api/ProductsPriceSegment/{productId}"), HttpDelete]
        public async Task<IHttpActionResult> DeleteByProduct(string productId)
        {
            await _productsPriceSegmentBusiness.DeleteAsync(productId);
            return Ok(ApiResponse<object>.Ok(Messages.DeletedSuccessfully));
        }

    }

}

