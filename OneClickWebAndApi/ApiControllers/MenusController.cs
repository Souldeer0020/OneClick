using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class MenusController : BaseApiController
    {
        private readonly MenuBusiness _menuBusiness;

        public MenusController(MenuBusiness menuBusiness)
        {
            _menuBusiness = menuBusiness;
        }

        [ApiPermissionFilter(231)]
        [Route("api/Menus"), HttpGet]
        public async Task<IHttpActionResult> Get([FromUri] PaginationDTO dto)
        {

            var result = await _menuBusiness.GetAllAsync(dto);
            return Ok(result);
        }

        [ApiPermissionFilter(231)]
        [Route("api/Menus/{id}"), HttpGet]
        public async Task<IHttpActionResult> Get(int id)
        {
            var result = await _menuBusiness.GetByIdAsync(id);
            return Ok(result);
        }

        [ApiPermissionFilter(232)]
        [Route("api/Menus"), HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] MenuDTO dto)
        {
            var result = await _menuBusiness.AddEditMenuAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.AddedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(232)]
        [Route("api/Menus/{id}"), HttpPut]
        public async Task<IHttpActionResult> Edit(int id, [FromBody] MenuDTO dto)
        {
            dto.Id = id;

            var result = await _menuBusiness.AddEditMenuAsync(dto);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

        [ApiPermissionFilter(233)]
        [Route("api/Menus/{id}"), HttpDelete]
        public async Task<IHttpActionResult> Delete(int id)
        {
            var result = await _menuBusiness.DeleteAsync(id);

            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.DeletedSuccessfully))
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }


    }
}
