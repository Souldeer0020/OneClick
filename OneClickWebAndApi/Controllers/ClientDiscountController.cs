using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Data.ImportantFunctions;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ClientDiscountController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(ClientsDiscountsSM model, int pageIndex = 1, string Search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var clientsBusiness = new ClientsBusiness(uow);

        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = Search
        //        };

        //        var result = await clientsBusiness.GetClientsDiscounts(dto, model);
        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data,
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        [PermissionFilterAttribute(227)]
        public async Task<ActionResult> Index(ClientsDiscountsSM model, int pageIndex = 1, string Search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var clientsBusiness = new ClientsBusiness(uow);

                ViewBag.Users = new SelectList(dropDownBusiness.LoadUsers(), "Id", "Name", model?.CasherId);
                ViewBag.CashierId = model?.CasherId;
                ViewBag.NoFrom = model?.FromNum;
                ViewBag.NoTo = model?.ToNum;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = Search?.Trim()
                };

                var result = await clientsBusiness.GetClientsDiscounts(dto, model, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<ClientsDiscountVM>() }, JsonRequestBehavior.AllowGet);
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

        [HttpPost]
        [PermissionFilterAttribute(229)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);
                    var clientsBusiness = new ClientsBusiness(uow);
                    var user = User as CustomPrincipal;
                    var CurrentSession = await sessionBusiness.GetCurrentSessionId();
                    if (CurrentSession == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    await clientsBusiness.DeleteClientDiscountAsync(id, user.UserId);
                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(228)]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ClientDiscountDTO model = null;
                var dropDownBusiness = new DropDownBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);
                var clientsBusiness = new ClientsBusiness(uow);
                var CurrentSession = await sessionBusiness.GetCurrentSessionId();
                if (CurrentSession == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                    }
                }

                var clients = await uow.db.tbl_clients
                              .Where(p => p.SysK == uow.SysK
                                  && p.Is_Deleted != true
                                  && p.IsDeleted != true
                                  && p.Is_customer == true)
                              .OrderBy(p => p.client_name)
                              .Select(x => new
                              {
                                  x.Id,
                                  x.client_name,
                                  x.client_phone
                              })
                              .ToListAsync();

                ViewBag.AllClients = clients.ToDictionary(
                    x => x.Id,
                    x => $"{x.client_name} | {x.client_phone}"
                );

                if (!string.IsNullOrEmpty(id))
                {
                    model = clientsBusiness.GetClientDiscountById(id);
                    var TotalCredit = await clientsBusiness.GetCustomerDepits(model.ClientId);

                    ViewBag.OriginalDepits = TotalCredit + model.Value;
                    ViewBag.TotalAfterDiscount = TotalCredit;
                }
                else
                {
                    model = new ClientDiscountDTO();
                }

                return PartialView("_UnitForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(ClientDiscountDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var session = await uow.db.tbl_casher_sessions.FirstOrDefaultAsync(s => s.Casher_Id == user.UserId && s.IsDeleted != true && s.SysK == user.SK && s.Status == true);
                    var SessionId = session?.Id;
                    var clientsBusiness = new ClientsBusiness(uow);

                    if (string.IsNullOrWhiteSpace(dto.Id))
                    {

                        dto.BranchId = user.BranchId;
                        dto.SessionId = SessionId;
                        dto.No = await clientsBusiness.GetDiscounNoAsync();
                        dto.UserId = user.UserId;

                        await clientsBusiness.SaveClientDiscountAsync(dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        dto.BranchId = user.BranchId;
                        dto.SessionId = SessionId;
                        dto.UserId = user.UserId;

                        await clientsBusiness.SaveClientDiscountAsync(dto);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetDepits(string Id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    ClientsBusiness clientsBusiness = new ClientsBusiness(uow);

                    decimal result = await clientsBusiness.GetCustomerDepits(Id);

                    return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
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
        #region Client Discounts Report

        [HttpGet]
        [PermissionFilterAttribute(227)]
        public ActionResult ClientDiscountReport(
            ClientsDiscountsSM model,
            string search = "")
        {
            ViewBag.CasherId = model?.CasherId ?? "";
            ViewBag.FromNum = model?.FromNum;
            ViewBag.ToNum = model?.ToNum;
            ViewBag.Search = search;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.Users = new SelectList(
                    dropDownBusiness.LoadUsers(),
                    "Id",
                    "Name",
                    model?.CasherId
                );
            }

            return View(model);
        }

        [HttpGet]
        [PermissionFilterAttribute(227)]
        public async Task<ActionResult> ClientDiscountReport_Print(
            ClientsDiscountsSM model,
            string search = "",
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;

                var clientsBusiness = new ClientsBusiness(uow);

                bool isArabic = langIndex == 0;

                var data = await clientsBusiness.GetClientsDiscountReportAsync(
                    model,
                    search,
                    isArabic
                );

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.DataTable
                );

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}