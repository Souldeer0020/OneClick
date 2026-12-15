using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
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
    [SessionLoginKey]
    [Authorize]
    public class DeActiveClientsController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var clientsBusiness = new ClientsBusiness(uow);
        //        var result = await clientsBusiness.GetDeActiveClients(dto);
        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data.Select(x => new
        //            {
        //                x.No,
        //                x.ClientNo,
        //                x.Name,
        //                x.Phone,
        //                x.Address,
        //                LastBillDate = x.LastBillDate.HasValue
        //                    ? x.LastBillDate.Value.ToString("dd/MM/yyyy hh:mm tt")
        //                    : ""
        //            }),
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        [PermissionFilterAttribute(132)]
        public async Task<ActionResult> Index(int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var clientsBusiness = new ClientsBusiness(uow);
                var result = await clientsBusiness.GetDeActiveClients(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<DeActiveClientVM>() }, JsonRequestBehavior.AllowGet);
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
                            x.No,
                            x.ClientNo,
                            x.Name,
                            x.Phone,
                            x.Address,
                            LastBillDate = x.LastBillDate.HasValue
                                ? x.LastBillDate.Value.ToString("dd/MM/yyyy hh:mm tt")
                                : ""
                        }),
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }
        [HttpGet]
        [PermissionFilterAttribute(132)]
        public ActionResult DeActiveClientsReport(
           string search = "",
           SortingDto sortingDto = null)
        {
            ViewBag.Search = search;

            ViewBag.SortColumn = sortingDto?.ColumnName ?? "";

            ViewBag.SortDir = sortingDto?.Dir ?? true;

            return View();
        }
        [HttpGet]
        [PermissionFilterAttribute(132)]
        public async Task<ActionResult> DeActiveClientsReport_Print(
     string search = "",
     SortingDto sortingDto = null,
     int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;

                var clientsBusiness = new ClientsBusiness(uow);

                bool isArabic = langIndex != 1;

                var data = await clientsBusiness.GetDeActiveClientsReportAsync(
                    search,
                    sortingDto,
                    isArabic);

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
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}