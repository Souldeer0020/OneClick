using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;


namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ExpensesListController : Controller
    {
        [HttpGet]
        [PermissionFilterAttribute(9)]
        public async Task<ActionResult> Index(ExpencesSM model, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var expensesBusiness = new ExpensesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;

                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = model.BranchId ?? currentBranchId;

                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(),
                        "Id",
                        "Name",
                        selectedBranchId
                    );

                    ViewBag.BranchId = selectedBranchId;
                    model.BranchId = selectedBranchId;
                }
                else
                {
                    model.BranchId = currentBranchId;

                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(currentBranchId),
                        "Id",
                        "Name",
                        currentBranchId
                    );

                    ViewBag.BranchId = currentBranchId;
                }

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await expensesBusiness.GetAllAsync(dto, model, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<ExpencesVM>(), summary = new ExpencesSummaryVM() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.Id,
                            x.Name,
                            x.Value,
                            Date_Time = x.Date_Time.ToString("dd/MM/yyyy hh:mm tt"),
                            x.SideId,
                            x.SideName,
                            x.No,
                            x.UserName,
                            x.BranchName
                        }),
                        summary = result.Summary,
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.NoFrom = model.FromNum;
                ViewBag.NoTo = model.ToNum;
                ViewBag.DateFrom = model.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = model.ToDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.AllSides = dropDownBusiness.LoadExpensesSide();
                ViewBag.Users = dropDownBusiness.LoadUsers();
                ViewBag.ExpencesSide = model.ExpencesSideId;
                ViewBag.CasherId = model.CasherId;

                return View(result);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(44)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);
                    var expensesBusiness = new ExpensesBusiness(uow);

                    var currentSession = await sessionBusiness.GetCurrentSessionId();
                    if (currentSession == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    await expensesBusiness.DeleteExpenceAsync(id);
                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(8)]
        public async Task<ActionResult> ExpenseForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);
                var expensesBusiness = new ExpensesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var user = User as CustomPrincipal;
                var currentBranch = await uow.db.tbl_branches.FindAsync(user.BranchId, user.SK);
                var currentMachine = await uow.db.tbl_cashier_machines.FindAsync(user.MachineId, user.SK);
                var currentSession = await sessionBusiness.GetCurrentSessionId();
                if (currentSession == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                    }
                }

                ViewBag.UseMoneySafeWhileSaleing = currentBranch?.UseMoneySafeWhileSaleing ?? false;    
                ViewBag.MustUseSafes = currentBranch?.MustUseMoneySafeForTrx ?? false; 

                if (ViewBag.MustUseSafes == true)
                {
                    string cashSafeId = currentMachine?.DefaultMainSafeId?.ToString();
                    string instaSafeId = currentMachine?.DefaultInstaSafeId?.ToString();
                    string vodafoneSafeId = currentMachine?.DefaultVodafoneCashSafeId?.ToString();

                    ViewBag.CashSafe = cashSafeId;
                    ViewBag.InstaSafe = instaSafeId;
                    ViewBag.VodafoneCashSafe = vodafoneSafeId;
                }
                else
                {
                    ViewBag.CashSafe = null;
                    ViewBag.InstaSafe = null;
                    ViewBag.VodafoneCashSafe = null;
                }

                if (ViewBag.UseMoneySafeWhileSaleing == true)
                {
                    ViewBag.Safes = dropDownBusiness.LoadMoneySafes();
                }
                else
                {
                    ViewBag.Safes = null;
                }

                ExpencesVM model = null;
                if (!string.IsNullOrEmpty(id))
                {
                    model = await expensesBusiness.GetById(id);

                    ViewBag.Name = model?.Name ?? "";
                    ViewBag.Value = model?.Value ?? 0;
                    ViewBag.InsertDate = model != null && model.Date_Time != DateTime.MinValue ? model.Date_Time.ToString("yyyy-MM-ddTHH:mm") : "";
                    ViewBag.SideId = model?.SideId ?? "";
                    ViewBag.SelectedSideId = model?.SideId;
                    ViewBag.ExistSafeId = model.SafeId;
                    ViewBag.BranchesId = model.BranchId;
                }

                ViewBag.ExpensesSides = dropDownBusiness.LoadExpensesSide();
                ViewBag.Branches = dropDownBusiness.LoadBranches();
                return PartialView("_ExpenseForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveExpense(string Id, ExpenceDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var expensesBusiness = new ExpensesBusiness(uow);
                    var sessionBusiness = new SessionBusiness(uow);

                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        dto.Session_Id = await sessionBusiness.GetCurrentSessionId();
                        dto.Casher_Id = uow.UserId;
                        dto.CreatedUserId = uow.UserId;
                        dto.No = await expensesBusiness.GetNoAsync();

                        await expensesBusiness.AddEditExpencesAsync(dto, false);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        await expensesBusiness.AddEditExpencesAsync(dto, true);

                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}