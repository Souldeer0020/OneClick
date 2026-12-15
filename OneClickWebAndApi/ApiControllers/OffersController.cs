using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class OffersController : BaseApiController
    {
        private readonly OfferBusiness _offerBusiness;
        private readonly UnitOfWork _unitOfWork;

        public OffersController(OfferBusiness offerBusiness, UnitOfWork unitOfWork)
        {
            _offerBusiness = offerBusiness;
            _unitOfWork = unitOfWork;
        }

        [Route("api/Offers"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        {
            var result = await _offerBusiness.GetAllAsync(dto);
            return Ok(result);
        }

        [Route("api/Offers"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ProductOfferWebDTO dto)
        {
            var defaultCatId = _unitOfWork.db.tbl_Company.FirstOrDefault(p => p.SysK == CurrentUser.SysK).DefaultCategoryId;
            if (string.IsNullOrEmpty(defaultCatId))
                return Ok(ApiResponse<object>.Fail(Messages.OffersSectionMustBeSelected, 400));
            var no = await _offerBusiness.GetOfferMaxNoAsync();
            var businessDto = new ProductOfferDTO
            {
                No = no,
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = defaultCatId,
                UnitId = "1",
                SupportedCategories = dto.SupportedCategories
            };
            var result = await _offerBusiness.AddEditOfferAsync(businessDto);

            return result != null
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [Route("api/Offers/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(string id, [FromBody] ProductOfferWebDTO dto)
        {
            var businessDto = new ProductOfferDTO
            {
                Id = id,
                Name = dto.Name,
                Price = dto.Price,
                SupportedCategories = dto.SupportedCategories

            };

            var result = await _offerBusiness.AddEditOfferAsync(businessDto);
            return result != null
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [Route("api/Offers/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var result = await _offerBusiness.DeleteOfferAsync(id);

            return result != null
             ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
             : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

    }
}

