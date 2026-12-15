using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickData;
using OneClickData.Models;
using OneClickWebAndApi.Filters;
using OneClickWebAndApi.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickWebAndApi.ApiControllers
{
    public class AuthController : BaseApiController
    {
        private readonly AuthBusiness _authBusiness;
        private readonly UnitOfWork _unitOfWork;
        public AuthController(AuthBusiness authBusiness, UnitOfWork unitOfWork)
        {
            _authBusiness = authBusiness;
            _unitOfWork = unitOfWork;
        }

        [Route("api/Auth/Login"), HttpPost]
        public async Task<IHttpActionResult> Login([FromBody] LoginDTO dto)
        {
            try
            {
                var result = await _authBusiness.Login(dto.CompanyPhone, dto.Username, dto.Password);
                var user = result.User;
                var company = result.Company;

                if (user == null)
                {
                    return Content(HttpStatusCode.Unauthorized, ApiResponse<LoginResponse>.Fail(Messages.InvalidUsernameOrPassword, 401));
                }

                if (!(dto.LogoutOtherSessions ?? false) &&
                    !string.IsNullOrWhiteSpace(company.SessionKey))
                {
                    return Content(
                        HttpStatusCode.Conflict,
                        ApiResponse<LoginResponse>.Fail(
                            Messages.ForceLoginConfirmation,
                            409)
                    );
                }
                company.SessionKey = Guid.NewGuid().ToString();
                await _unitOfWork.db.SaveChangesAsync();

                    var sessionId = await _authBusiness.GetCurrentSessionId(user.branch_id, user.Id, 1, user.SysK);
                var machineName = "Mobile-Machine";
                var machineId = await Data.ImportantFunctions.Functions.GetMachineIdOfServerMachine(user.SysK, machineName);
                if (machineId == 0)
                {
                    tbl_cashier_machines model = new tbl_cashier_machines()
                    {
                        Id = (_unitOfWork.db.tbl_cashier_machines.Where(s => s.SysK == company.SysK).Max(n => (int?)n.Id) ?? 0) + 1,
                        SysK = result.Company.SysK,
                        BranchId = user.branch_id,
                        Name = machineName,
                        BillCopies = 1,
                        CreatedDate = DateTime.Now,
                        CreatedUserId = user.Id
                    };
                    _unitOfWork.db.tbl_cashier_machines.Add(model);
                    _unitOfWork.db.SaveChanges();
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = _unitOfWork.CS,
                        tableName = "tbl_cashier_machines",
                        action = ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", machineId.ToString()) },
                        machineId = machineId,
                        synchronization = _unitOfWork.sync,
                        pos = _unitOfWork.pos,
                        SysK = company.SysK
                    });
                    machineId = model.Id;
                }

                string jwtToken = Auth.JwtAuthManager
                    .GenerateJWTToken(
                    Functions.GetCurrentServerDate().ToString("yyyy-MM-dd"), user.Id, result.Company.Id, machineId, user.user_name, result.Company.SysK, sessionId ?? "", user.Is_Admin ?? false, user.branch_id, 9000, company.SessionKey, "");

                var response = new LoginResponse
                {
                    JwtToken = jwtToken,
                    User = new LoginUserResponse
                    {
                        Id = user.Id,
                        UserName = user.user_name,
                        Email = user.user_email,
                        CompanyId = company.Id,
                        CompanyName = company.branch_name,
                        IsAdmin = user.Is_Admin,
                    },
                    Branch = new LoginBranchResponse
                    {
                        BranchId = user.branch_id,
                        BranchManager = user.tbl_branches.branch_manager,
                    },
                    Machine = new LoginMachineResponse
                    {
                        MachineId = machineId,
                        MachineName = machineName
                    }
                };

                return Ok(ApiResponse<LoginResponse>.Ok(
                     response,
                    Messages.LoginSuccess
                 ));

            }
            catch (Exception ex)
            {
                return Content(
                    HttpStatusCode.InternalServerError,
                    ApiResponse<LoginResponse>.Fail(Messages.UnexpectedError, 500)
                );
            }
        }

        [Route("api/auth/local-login"), HttpPost]
        public async Task<IHttpActionResult> LocalLogin([FromBody] LoginRequest dto)
        {

            if (!ModelState.IsValid)
            {
                return Content(
                HttpStatusCode.BadRequest,
                ApiResponse<LoginResponse>.Fail(Messages.DataRequired, 400)
            );
            }
            var localLoginResult = await _authBusiness.LocalLogin(dto.Username, dto.Password, dto.POSMachineId);
            var user = localLoginResult.User;
            var company = await _authBusiness.GetCompany(user.SysK);

            string jwtToken = Auth.JwtAuthManager.GenerateJWTToken(
                Functions.GetCurrentServerDate().ToString("yyyy-MM-dd"),
                user.Id,
                company.Id,
                dto.POSMachineId,
                user.user_name,
                user.SysK,
                localLoginResult.SessionId,
                user.Is_Admin,
                user.branch_id,
                9000,
                "",
                "Local");

            var response = new LoginResponse
            {
                JwtToken = jwtToken,
                User = new LoginUserResponse
                {
                    Id = user.Id,
                    UserName = user.user_name,
                    Email = user.user_email,
                    CompanyId = company.Id,
                    CompanyName = company.branch_name,
                    IsAdmin = user.Is_Admin,
                },
                Branch = new LoginBranchResponse
                {
                    BranchId = user.branch_id,
                    BranchManager = user?.tbl_branches?.branch_manager ?? "",
                },
                Machine = new LoginMachineResponse
                {
                    MachineId = dto.POSMachineId,
                    MachineName = localLoginResult.MachineName
                }
            };
            return Ok(ApiResponse<LoginResponse>.Ok(response, Messages.LoginSuccess));
        }

        [Auth.JwtAuthentication]
        [SessionKeyFilter]
        [Route("api/Auth/Logout"), HttpPost]
        public async Task<IHttpActionResult> Logout()
        {
            try
            {

                var company = await _unitOfWork.db.tbl_Company.FindAsync(CurrentUser.CompanyId, CurrentUser.SysK);
                company.SessionKey = null;
                await _unitOfWork.db.SaveChangesAsync();

                return Ok();

            }
            catch (Exception ex)
            {
                return Content(
                    HttpStatusCode.InternalServerError,
                    ApiResponse<LoginResponse>.Fail(Messages.UnexpectedError, 500)
                );
            }
        }

        [Route("api/Auth/LoadAllLoggedInMachines"), HttpGet]
        public async Task<IHttpActionResult> LoadAllLoggedInMachines()
        {
            var result = await _authBusiness.LoadAllLoggedInMachines();
            return Ok(result);
        }
    }
}
