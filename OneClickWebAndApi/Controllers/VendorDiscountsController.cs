using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Data.ImportantFunctions;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
namespace OneClickWebAndApi.Controllers
{
    [Authorize]
    public class VendorDiscountsController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(VendorDiscountsSM sm, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var vendorBusiness = new VendorBusiness(uow);
                var result = await vendorBusiness.GetVendorDiscounts(dto, sm);

                return Json(new
                {
                    success = true,
                    data = result.Data.Select(x => new
                    {
                        x.Id,
                        x.No,
                        x.VendorId,
                        x.VendorName,
                        x.UserName,
                        x.Value,

                        Date = x.Date != DateTime.MinValue
                            ? x.Date.ToString("dd/MM/yyyy")
                            : "",

                        Time = x.Date != DateTime.MinValue
                            ? x.Date.ToString("hh:mm tt")
                            : "",

                        x.DateString,
                        x.TimeString,
                        x.Notes
                    }),
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(9)]
        public async Task<ActionResult> Index(VendorDiscountsSM sm, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var vendorBusiness = new VendorBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                ViewBag.NoFrom = sm.FromNum;
                ViewBag.NoTo = sm.ToNum;
                ViewBag.Users = new SelectList(dropDownBusiness.LoadUsers(),
                    "Id",
                    "Name"
                );
                ViewBag.CashierId = sm.CasherId;

                var result = await vendorBusiness.GetVendorDiscounts(dto, sm);
                return View(result);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(216)]
        public async Task<ActionResult> VendorDiscountForm(string id = null)
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);
                var vendorBusiness = new VendorBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var model = new VendorDiscountDTO();

                var vendors = dropDownBusiness.LoadAllVendors();

                ViewBag.Vendors = new SelectList(
                    vendors,
                    "Id",
                    "Name"
                );

                var currentSession = await sessionBusiness.GetCurrentSessionId();

                if (currentSession == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.ShiftMustBeOpened
                        }, JsonRequestBehavior.AllowGet);
                    }

                    return RedirectToAction("Index");
                }

                ViewBag.CurrentSessionId = currentSession;

                if (!string.IsNullOrWhiteSpace(id))
                {
                    var discount =
                        await vendorBusiness.GetClientDiscountDataByIdAsync(id);

                    model = discount;

                    ViewBag.VendorId = model.VendorId;
                    ViewBag.SupplierCredits = model.Credits;
                }
                else
                {
                    ViewBag.SupplierCredits = 0;
                }

                return PartialView("_VendorDiscountsForm", model);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(216)]
        public async Task<JsonResult> SaveVendorDiscountForm(
            VendorDiscountDTO dto)
        {
            try
            {
                if (dto == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.ItemSelectionRequired
                    });
                }

                if (string.IsNullOrWhiteSpace(dto.VendorId) &&
                    string.IsNullOrWhiteSpace(dto.Id))
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.PleaseSelectVendor
                    });
                }

                if (dto.Value <= 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.PleaseEnterDiscountValue
                    });
                 }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;

                    var sessionBusiness = new SessionBusiness(uow);
                    var vendorBusiness = new VendorBusiness(uow);

                    var isEdit = !string.IsNullOrWhiteSpace(dto.Id);

                    if (!isEdit)
                    {
                        var currentSession =
                            await sessionBusiness.GetCurrentSessionId();

                        if (currentSession == null)
                        {
                            return Json(new
                            {
                                success = false,
                                message = Messages.ShiftMustBeOpened
                            });
                        }

                        dto.SessionId = currentSession;
                        dto.BranchId = user.BranchId;
                        dto.UserId = user.UserId;
                    }
                    else
                    {
                        var existingDiscount = await vendorBusiness.GetClientDiscountDataByIdAsync(dto.Id);

                        if (existingDiscount == null)
                        {
                            return Json(new
                            {
                                success = false,
                                message = Messages.StatementNotFound
                            });
                        }

                        dto.BranchId = existingDiscount.BranchId;
                        dto.UserId = user.UserId;
                    }

                    var savedEntity =
                        await vendorBusiness.SaveVendorDiscountAsync(dto);

                    return Json(new
                    {
                        success = true,
                        message = isEdit
                            ? Messages.UpdatedSuccessfully
                            : Messages.AddedSuccessfully,

                        reloadTable = true,
                        discountId = savedEntity.Id,
                        no = savedEntity.No
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.InnerException?.InnerException?.Message
                               ?? ex.InnerException?.Message
                               ?? ex.Message
                });
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(30)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.ItemSelectionRequired
                    });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);
                    var vendorBusiness = new VendorBusiness(uow);

                    var currentSession =
                        await sessionBusiness.GetCurrentSessionId();

                    if (currentSession == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.ShiftMustBeOpened
                        });
                    }

                    var user = User as CustomPrincipal;

                    await vendorBusiness.DeleteVendorDiscountAsync(
                        id,
                        user.UserId
                    );

                    return Json(new
                    {
                        success = true,
                        message = Messages.DeletedSuccessfully,
                        reloadTable = true
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.InnerException?.InnerException?.Message
                               ?? ex.InnerException?.Message
                               ?? ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetDebits(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    return Json(new
                    {
                        success = false,
                        data = 0,
                        message = Messages.PleaseSelectVendor
                    }, JsonRequestBehavior.AllowGet);
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var vendorBusiness = new VendorBusiness(uow);

                    var result =
                        await vendorBusiness.GetSupplierCredits(id);

                    return Json(new
                    {
                        success = true,
                        data = result
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    data = 0,
                    message = Messages.ErrorFetchingIndebtedness + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        [PermissionFilterAttribute(9)]
        public ActionResult VendorDiscountsReport(VendorDiscountsSM sm = null, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                if (sm == null)
                    sm = new VendorDiscountsSM();

                ViewBag.Users = new SelectList(dropDownBusiness.LoadUsers(), "Id", "Name", sm.CasherId);
                ViewBag.NoFrom = sm.FromNum;
                ViewBag.NoTo = sm.ToNum;
                ViewBag.CashierId = sm.CasherId;
                ViewBag.Search = search;

                return View(sm);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(9)]
        public async Task<ActionResult> VendorDiscountsReport_Print(
            VendorDiscountsSM sm,
            string search = "",
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var vendorBusiness = new VendorBusiness(uow);

                if (sm == null)
                    sm = new VendorDiscountsSM();

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                if (!hasUseAllBranchesPermission)
                {
                    sm.BranchId = uow.BranchId;
                }

                bool isArabic = langIndex != 1;
                var data = await vendorBusiness.GetVendorDiscountsReportAsync(sm, search, isArabic);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.DataTable);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        protected override void HandleUnknownAction(string actionName)
        {
            RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }
    }
}