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
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class SalaCaptainController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int pageIndex = 1, string search = "", int? noFrom = null, int? noTo = null, string phone = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var salaCaptainBusiness = new SalaCaptainBusiness(uow);
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };
        //        var sm = new SalaCaptainSM
        //        {
        //            NoFrom = noFrom,
        //            NoTo = noTo,
        //            Phone = phone
        //        };

        //        var result = await salaCaptainBusiness.GetAllAsync(dto, sm);

        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data.Cast<SalaCaptainVM>().Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                x.SalaCaptainName,
        //                x.HallId,
        //                x.HallName,
        //                x.Phone1,
        //                x.Phone2,
        //                x.Address,
        //                x.WarrantyIdNumber,
        //                x.IdNumber,
        //                x.IdImage,
        //                x.Image,
        //                BirthDate = !string.IsNullOrWhiteSpace(x.BirthDate)
        //                    ? Convert.ToDateTime(x.BirthDate).ToString("dd-MM-yyyy")
        //                    : "",
        //                x.Available,
        //                x.Default
        //            }),
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [PermissionFilterAttribute(77)]
        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1, string search = "", int? noFrom = null, int? noTo = null, string phone = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var salaCaptainBusiness = new SalaCaptainBusiness(uow);
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };
                var sm = new SalaCaptainSM
                {
                    NoFrom = noFrom,
                    NoTo = noTo,
                    Phone = phone
                };
                var result = await salaCaptainBusiness.GetAllAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<SalaCaptainVM>() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data.Cast<SalaCaptainVM>().Select(x => new
                        {
                            x.Id,
                            x.No,
                            x.SalaCaptainName,
                            x.HallId,
                            x.HallName,
                            x.Phone1,
                            x.Phone2,
                            x.Address,
                            x.WarrantyIdNumber,
                            x.IdNumber,
                            x.IdImage,
                            x.Image,
                            BirthDate = !string.IsNullOrWhiteSpace(x.BirthDate)
                                ? Convert.ToDateTime(x.BirthDate).ToString("dd-MM-yyyy")
                                : "",
                            x.Available,
                            x.Default
                        }),
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.Phone = phone;
                ViewBag.NoFrom = noFrom;
                ViewBag.NoTo = noTo;

                return View(result);
            }
        }

        [PermissionFilterAttribute(79)]
        [HttpPost]
        public async Task<ActionResult> Delete(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var salaCaptainBusiness = new SalaCaptainBusiness(uow);
                    var result = await salaCaptainBusiness.DeleteAsync(id);
                    TempData["Deleted"] = Messages.DeletedSuccessfully;

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SetAvailableByDeliveryId(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var salaCaptainBusiness = new SalaCaptainBusiness(uow);
                    await salaCaptainBusiness.SetAvailableByCaptainId(id);

                    return Json(new { success = true, message = Messages.AssignedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(78)]
        [HttpPost]
        public async Task<JsonResult> SetAllAvailable()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var salaCaptainBusiness = new SalaCaptainBusiness(uow);
                    await salaCaptainBusiness.SetAllAvailable();

                    return Json(new { success = true, message = Messages.AssignedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(78)]
        [HttpPost]
        public async Task<JsonResult> SetAllNonAvailable()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var salaCaptainBusiness = new SalaCaptainBusiness(uow);
                    await salaCaptainBusiness.SetAllNonAvailable();

                    return Json(new { success = true, message = Messages.UnassignedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(78)]
        [HttpGet]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            var SalaCaptainVM = new SalaCaptainVM();

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var dropDownBusiness = new DropDownBusiness(uow);
                    var salaCaptainBusiness = new SalaCaptainBusiness(uow);
                    ViewBag.Halls = dropDownBusiness.LoadAllHalls();
                    if (!string.IsNullOrEmpty(id))
                    {
                        var model = await salaCaptainBusiness.GetByIdAsync(id);
                        SalaCaptainVM = new SalaCaptainVM()
                        {
                            Id = model.Id,
                            No = model.No,
                            SalaCaptainName = model.SalaCaptainName,
                            Phone1 = model.Phone1,
                            Phone2 = model.Phone2,
                            Address = model.Address,
                            BirthDate = model.BirthDate,
                            Available = model.Available,
                            Default = model.Default,
                            HallId = model.HallId
                        };
                        ViewBag.IdNumber = model.IdNumber;
                        ViewBag.WarrantyIdNumber = model.WarrantyIdNumber;

                    }
                    return PartialView("_SalaCaptainForm", SalaCaptainVM);
                }
                catch (Exception ex)
                {
                    return PartialView("_SalaCaptainForm", SalaCaptainVM);
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(string id, SalaCaptainDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var salaCaptainBusiness = new SalaCaptainBusiness(uow);
                    dto.BranchId = uow.BranchId;
                    if (string.IsNullOrWhiteSpace(id))
                    {
                        var result = await salaCaptainBusiness.AddEditSalaCaptainAsync(null, dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        var result = await salaCaptainBusiness.AddEditSalaCaptainAsync(id, dto);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}