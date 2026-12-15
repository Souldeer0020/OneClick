using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class ProductMultiSizeController : BaseApiController
    {
        private readonly ProductMultiSizeBusiness _productMultiSizeBusiness;

        public ProductMultiSizeController(ProductMultiSizeBusiness productMultiSizeBusiness)
        {
            _productMultiSizeBusiness = productMultiSizeBusiness;
        }

        [Route("api/product/{id}/sizes"), HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {

            var result = await _productMultiSizeBusiness.GetProductDetails(id);
            return Ok(result);
        }


        [Route("api/product/sizes"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ProductParentDTO dto)
        {

            var result = await _productMultiSizeBusiness.AddEditParentWithTransactionAsync(dto);

            return result != null
                    ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                    : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [Route("api/product/{id}/sizes"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ProductParentDTO dto)
        {
            dto.Id = id;
            var result = await _productMultiSizeBusiness.AddEditParentWithTransactionAsync(dto);

            return result != null
                    ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                    : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

    }
}

