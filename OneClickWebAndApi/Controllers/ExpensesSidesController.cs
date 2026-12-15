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
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ExpensesSidesController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int pageIndex = 1,  string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var expensesBusiness = new ExpensesBusiness(uow);
        //        var result = await expensesBusiness.GetAllExpensesSideAsync(dto);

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
        [PermissionFilterAttribute(9)]
        public async Task<ActionResult> Index(ExpencesSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var expensesBusiness = new ExpensesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await expensesBusiness.GetAllExpensesSideAsync(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<DropDownVM<string>>() }, JsonRequestBehavior.AllowGet);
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

                ViewBag.GetAllExpensesSides = new SelectList(dropDownBusiness.LoadExpensesSide(), "Id", "Name");
                ViewBag.ExpencesSideId = sm.ExpencesSideId;

                return View(result);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(90)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var expensesBusiness = new ExpensesBusiness(uow);
                    await expensesBusiness.DeleteExpenceSideAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(89)]
        public ActionResult ExpenseSideForm(string id = null)
        {

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var expensesBusiness = new ExpensesBusiness(uow);
                var model = new ExpenceSideDTO();

                if (!string.IsNullOrEmpty(id))
                {
                    var dropdownData = expensesBusiness.GetExpensesSideById(id);
                    model.Id = dropdownData.Id;
                    model.SideName = dropdownData.Name;
                    model.UserId = user.UserId;
                }

                return PartialView("_ExpenseSideForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveExpenseSide(string Id, ExpenceSideDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var expensesBusiness = new ExpensesBusiness(uow);

                    dto.Date = DateTime.Now;
                    dto.UserId = user.UserId;
                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        await expensesBusiness.AddEditExpenceSideAsync(dto);
                        return Json(new
                        {
                            success = true,
                            message = Messages.AddedSuccessfully,
                            reloadTable = true
                        });
                    }
                    else
                    {
                        dto.Id = Id;
                        await expensesBusiness.AddEditExpenceSideAsync(dto);
                        return Json(new
                        {
                            success = true,
                            message = Messages.UpdatedSuccessfully,
                            reloadTable = true
                        });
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