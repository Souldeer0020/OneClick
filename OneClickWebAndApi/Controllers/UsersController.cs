using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickData;
using OneClickData.Models;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class UsersController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(int pageIndex = 1, string search = "", string userId = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var userBusiness = new UserBusiness(uow);
                dynamic result;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                if (string.IsNullOrEmpty(userId))
                {
                    result = await userBusiness.GetAllAsync(dto);
                }
                else
                {
                    result = await userBusiness.GetAllUserPermissionsAsync(dto, userId);
                }

                return Json(new
                {
                    success = true,
                    data = result.Data,
                    totalCount = result.TotalCounts,
                    page = result.PageNumber ?? result.Page,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> SearchUserPermissions(int pageIndex = 1, int pageSize = 1000, string search = "", string userId = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var userBusiness = new UserBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    PageSize = pageSize,
                    Search = search?.Trim()
                };

                var result = await userBusiness.GetAllUserPermissionsAsync(dto, userId);

                return Json(new
                {
                    success = true,
                    data = result.Data, 
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(70)]
        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1, int pageSize = 10, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    PageSize = pageSize,
                    Search = search?.Trim()
                };

                var userBusiness = new UserBusiness(uow);
                var result = await userBusiness.GetAllAsync(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<UserVM>() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data,
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }

        [PermissionFilterAttribute(73)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var userBusiness = new UserBusiness(uow);

                    await userBusiness.DeleteUserAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> GrantAdmin(string id)
        {
            var user = User as CustomPrincipal;
            if (user == null)
                return Json(new { success = false, message = Messages.UnauthorizedAccess });

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var userBusiness = new UserBusiness(uow);
                    await userBusiness.GrantAdmin(id);
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> RevokeAdmin(string id)
        {
            var user = User as CustomPrincipal;
            if (user == null)
                return Json(new { success = false, message = Messages.UnauthorizedAccess });

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var userBusiness = new UserBusiness(uow);
                    await userBusiness.RevokeAdmin(id);
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> GrantAccess(string id)
        {
            var user = User as CustomPrincipal;
            if (user == null)
                return Json(new { success = false, message = Messages.UnauthorizedAccess });

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var userBusiness = new UserBusiness(uow);
                    await userBusiness.GrantAccess(id);
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> RevokeAccess(string id)
        {
            var user = User as CustomPrincipal;
            if (user == null)
                return Json(new { success = false, message = Messages.UnauthorizedAccess });

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var userBusiness = new UserBusiness(uow);
                    await userBusiness.RevokeAccess(id);
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(71)]
        [HttpGet]
        public async Task<ActionResult> GetAllUserPermmissions(int pageIndex = 1, int pageSize = 200, string userId = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var userBusiness = new UserBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var users = dropDownBusiness.LoadUsers(false);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    PageSize = pageSize,
                };

                ViewBag.Users = new SelectList(users, "Id", "Name");

                if (string.IsNullOrEmpty(userId))
                {
                    userId = users?.FirstOrDefault()?.Id;
                }

                ViewBag.UserID = userId;

                var result = await userBusiness.GetAllUserPermissionsAsync(dto, userId);

                if (Request.IsAjaxRequest())
                {
                    return PartialView(result);
                }

                return View(result);
            }
        }
        [HttpPost]
        public async Task<ActionResult> AssignPermissions(List<UserPermissionDto> dto, string userId)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var userBusiness = new UserBusiness(uow);
                    var result = await userBusiness.AssignUserPermissionsAsync(dto, userId);

                    return Json(new { success = true, message = Messages.PermissionsAssignedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult> ChangeCommandsPassword(CommandPasswordDTO dto, string userId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var userBusiness = new UserBusiness(uow);
                var result = await userBusiness.ChangeCommandsPasswordAsync(userId, dto);
                if (result)
                    TempData["SuccessMessage"] = Messages.PermissionsAssignedSuccessfully;
                else
                    TempData["ErrorMessage"] = Messages.SomethingWentWrong;

                return RedirectToAction("Index");
            }
        }

        [PermissionFilterAttribute(72)]
        [HttpGet]
        public async Task<ActionResult> UserForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var model = new UserDTO();
                try
                {
                    var userBusiness = new UserBusiness(uow);
                    var dropDownBusiness = new DropDownBusiness(uow);
                    var user = User as CustomPrincipal;

                    if (!string.IsNullOrEmpty(id))
                    {
                        var userData = await userBusiness.GetByIdAsync(id);
                        if (userData != null)
                        {
                            model.Id = userData.Id;
                            model.Name = userData.Name;
                            model.username = userData.UserName;
                            model.Email = userData.Email;
                        }

                        var userEntity = await uow.db.tbl_users.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == uow.SysK);
                        if (userEntity != null)
                        {
                            ViewBag.Pass = Functions.Decrypt(userEntity.user_password);

                            model.BranchId = userEntity.branch_id;
                        }
                    }

                    var allBranches = dropDownBusiness.LoadBranches();
                    ViewBag.AllBranches = allBranches;

                    return PartialView("_UserForm", model);
                }
                catch (Exception ex)
                {
                    return PartialView("_UserForm", model);
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUser(string Id, UserDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var userBusiness = new UserBusiness(uow);
                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        var result = await userBusiness.AddEditUserAsync(dto, null);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        var result = await userBusiness.AddEditUserAsync(dto, Id);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveCommandPass(string UserId, string OldCommandPass, string NewCommandPass)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var f = new Functions();
                    tbl_users us = await uow.db.tbl_users.FirstOrDefaultAsync(p => p.Id == UserId && p.IsDeleted != true && p.SysK == uow.SysK);

                    if (us == null)
                    {
                        return Json(new { success = false, message = Messages.UserNotFound });
                    }

                    string oldPass = null;
                    if (!string.IsNullOrEmpty(us.CommandsPassword)) 
                    {
                        oldPass = Functions.Encrypt(OldCommandPass);
                        if (oldPass != us.CommandsPassword)
                        {
                            return Json(new { success = false, message = Messages.CurrentPasswordIncorrect });
                        }
                    }

                    us.LastActionUserId = user.UserId;
                    us.LastModifiedDate = DateTime.Now;
                    us.CommandsPassword = string.IsNullOrEmpty(NewCommandPass) ? null : Functions.Encrypt(NewCommandPass);

                    if (uow.db.SaveChanges() > 0)
                    {
                        f.InsertIntoLog("tbl_users",
                            "تغيير كلمة السر",
                            "تغيير كلمة سر المستخدم",
                            "تغيير كلمة سر المستخدم رقم " + us.No + " اسم المستخدم هو " + us.user_name,
                            null, null, us.Id, user.UserId, uow.SessionId, uow.SysK);

                        return Json(new { success = true, message = Messages.PasswordChangedSuccessfully });
                    }
                    else
                    {
                        return Json(new { success = false, message = Messages.ErrorSavingPassword });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = Messages.ErrorOccurred + ex.Message });
            }
        }
      
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }
    }
}