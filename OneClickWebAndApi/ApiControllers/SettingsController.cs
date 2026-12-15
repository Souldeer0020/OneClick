using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using OneClickWebAndApi.WebDTO;
using OneClickWebApi.Data.ImportantFunctions;
using System;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    [Auth.JwtAuthentication]
    [SessionKeyFilter]
    public class SettingsController : BaseApiController
    {
        private readonly MachineSettingBusiness _machineSettingBusiness;
        private readonly CompanyBusiness _companyBusiness;

        public SettingsController(MachineSettingBusiness machineSettingBusiness, CompanyBusiness companyBusiness)
        {
            _machineSettingBusiness = machineSettingBusiness;
            _companyBusiness = companyBusiness;
        }

        [Route("api/settings"), HttpGet]
        public async Task<IHttpActionResult> Get()
        {
            var result = await _machineSettingBusiness.GetSettings();
            return Ok(result);
        }
       
        [ApiPermissionFilter(93)]
        [Route("api/settings/company"), HttpPut]
        public async Task<IHttpActionResult> UpdateCompanySetting([FromBody] CompanyWebDTO dto)
        {
            var businessDto = new CompanyDTO
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Manager = dto.Manager,
                Mobile1 = dto.Mobile1,
                Mobile2 = dto.Mobile2,
                DefaultCategoryId = dto.DefaultCategoryId
            };

            // 1. تم تعديل اسم الدالة إلى AddOrUpdateCompanyAsync
            // 2. تم حذف البرامتر الثاني (bool isEdit) لأن الدالة تعمل بنظام Upsert تلقائياً
            await _companyBusiness.AddOrUpdateCompanyAsync(businessDto);

            return Ok(ApiResponse<object>.Ok(Messages.UpdatedSuccessfully));
        }

        [ApiPermissionFilter(93)]
        [Route("api/settings/machine"), HttpPost]
        public async Task<IHttpActionResult> UpdateMachineSettings([FromBody] MachineSettingsDTO dto)
        {

            dto.Id = CurrentUser.MachineId;
            var result = await _machineSettingBusiness.AddEditMachineSettingsAsync(dto);

            return result 
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully)) 
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }
       
        [ApiPermissionFilter(93)]
        [Route("api/settings/branch"), HttpPost]
        public async Task<IHttpActionResult> UpdateBranchSettings([FromBody] BranchSettingsDTO dto)
        {

            dto.Id = CurrentUser.BranchId;

            var result = await _machineSettingBusiness.UpdateBranchSettingsAsync(dto);


            return result
                ? Content(HttpStatusCode.OK, ApiResponse<object>.Ok(Messages.UpdatedSuccessfully)) 
                : Content(HttpStatusCode.InternalServerError, ApiResponse<object>.Fail(Messages.ErrorWhileSaving, 500));
        }

    }
}