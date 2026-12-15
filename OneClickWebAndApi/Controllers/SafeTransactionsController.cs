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
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class SafeTransactionsController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(MoneySafeTRansactionSM sm, int pageIndex = 1,  string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var safeTransactionBusiness = new MoneySafeTransacionsBusiness(uow);
        //        var result = await safeTransactionBusiness.GetAllAsync(dto, sm);

        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data.Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                Date = !string.IsNullOrEmpty(x.Date)
        //                    ? DateTime.Parse(x.Date).ToString("dd/MM/yyyy")
        //                    : null,
        //                x.Time,
        //                x.MachineName,
        //                x.SafeName,
        //                x.ConstraintId,
        //                x.ConstraintName,
        //                x.ConstraintNameEn,
        //                x.MoneyIn,
        //                x.MoneyOut,
        //                x.Session,
        //                x.Notes,
        //                x.SafeNotes
        //            }),
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [PermissionFilterAttribute(260)]
        [HttpGet]
        public async Task<ActionResult> Index(MoneySafeTRansactionSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var moneySafeTransacionsBusiness = new MoneySafeTransacionsBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await moneySafeTransacionsBusiness.GetAllAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<MoneySafesTrxsVM>() }, JsonRequestBehavior.AllowGet);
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
                            x.No,
                            Date = !string.IsNullOrEmpty(x.Date)
                                ? DateTime.Parse(x.Date).ToString("dd/MM/yyyy")
                                : null,
                            x.Time,
                            x.MachineName,
                            x.SafeName,
                            x.ConstraintId,
                            x.ConstraintName,
                            x.ConstraintNameEn,
                            x.MoneyIn,
                            x.MoneyOut,
                            x.Session,
                            x.Notes,
                            x.SafeNotes
                        }),
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.AllSafes = dropDownBusiness.LoadMoneySafes();
                ViewBag.OperationsTypes = dropDownBusiness.LoadMoneySafeConstraints(false);
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.SafeId = sm.SafeId;
                ViewBag.OperationType = sm.OperationId;

                return View(result);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(262)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var moneySafeTransacionsBusiness = new MoneySafeTransacionsBusiness(uow);
                    await moneySafeTransacionsBusiness.DeleteMoneySafeTransactionAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private async Task<string> GetCurrentMachineName(UnitOfWork uow)
        {
            return await uow.db.tbl_cashier_machines
                .Where(x => x.Id == uow.MachineId && x.IsDeleted != true && x.SysK == uow.SysK)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();
        }

        [HttpGet]
        [PermissionFilterAttribute(261)]
        public async Task<ActionResult> SafeTransactionForm(string id = null, string SafeId = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var moneySafeTransacionsBusiness = new MoneySafeTransacionsBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                MoneySafesTrxsVM model = null;
                if (!string.IsNullOrEmpty(id))
                {
                    model = moneySafeTransacionsBusiness.GetByID(id);
                    var query = await uow.db.tbl_MoneySafeTrxs
                                        .Where(p => p.Id == id && p.IsDeleted != true && p.SysK == uow.SysK)
                                        .Select(p => new { p.Id, p.ConstraintId, p.SafeId, p.SessionId, p.Date })
                                        .FirstOrDefaultAsync();
                    ViewBag.SessionId = await sessionBusiness.GetCurrentSessionId();
                    ViewBag.OperationId = query.ConstraintId;
                    ViewBag.MonySafeId = query.SafeId;
                    if (query.ConstraintId == "7")
                    {
                        var targetTrx = await uow.db.tbl_MoneySafeTrxs
                                        .Where(p => p.ConstraintId == "7" &&
                                                    p.SessionId == query.SessionId &&
                                                    p.Date == query.Date &&
                                                    p.Id != query.Id &&
                                                    p.IsDeleted != true &&
                                                    p.SysK == uow.SysK)
                                        .Select(p => p.SafeId)
                                        .FirstOrDefaultAsync();

                        if (targetTrx != null)
                        {
                            ViewBag.TargetSafeId = targetTrx;
                        }
                    }
                }
                else
                {
                    ViewBag.No = (await uow.db.tbl_MoneySafeTrxs
                                        .Where(x => x.SysK == uow.SysK)
                                        .Select(x => (int?)x.No)
                                        .MaxAsync() ?? 0) + 1;

                    model = new MoneySafesTrxsVM()
                    {
                        No = ViewBag.No,
                        MachineName = await GetCurrentMachineName(uow)
                    };
                }

                ViewBag.OperationType = dropDownBusiness.LoadMoneySafeConstraints(true);
                ViewBag.Sessions = dropDownBusiness.LoadAllSessions();
                ViewBag.MoneySafeId = SafeId;
                ViewBag.MoneySafe = dropDownBusiness.LoadMoneySafes() ?? new List<DropDownVM<string>>();

                return PartialView("_SafesTransactionForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveSafeTransaction(string Id, MoneySafesTrxsDto dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var moneySafesBusiness = new MoneySafeTransacionsBusiness(uow);
                    var machineId = await OneClickWebAndApi.Data.ImportantFunctions.Functions.GetMachineIdOfServerMachine(uow.SysK, "Web-Machine");

                    if (machineId == 0)
                        return Json(new { success = false, message = Messages.ServerMachineNotFound });

                    dto.BoxId = machineId;

                    try
                    {
                        await moneySafesBusiness.AddEditMoneySafesTrxsAsync(Id, dto);

                        var message = string.IsNullOrWhiteSpace(Id)
                            ? Messages.AddedSuccessfully
                            : Messages.UpdatedSuccessfully;

                        return Json(new { success = true, message = message, reloadTable = true });
                    }
                    catch (Exception ex)
                    {
                        return Json(new { success = false, message = ex.Message });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}