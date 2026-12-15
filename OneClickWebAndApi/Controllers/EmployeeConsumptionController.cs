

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
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class EmployeeConsumptionController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(EmployeeConsumptionSM sm, int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var employeesBusiness = new EmployeesBusiness(uow);
        //        var dropDownBusiness = new DropDownBusiness(uow);

        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var result = await employeesBusiness.GetAllEmployeesConsumptionAsync(dto, sm);
        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data.Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                Date = x.Date.HasValue ?
        //                x.Date.Value.ToString("dd/MM/yyyy hh:mm tt") : null,
        //                x.Notes,
        //                x.EmployeeName,
        //                x.CasherName,
        //                x.BranchName,
        //                TotalConsumption = (x.TotalConsumption ?? 0).ToString("0.00")
        //            }),
        //            summary = result.Summary != null ? new
        //            {
        //                Final = result.Summary.Final
        //            } : null,
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        [PermissionFilterAttribute(100)]
        public async Task<ActionResult> Index(EmployeeConsumptionSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;

                var errorMessage = TempData["ErrorMessage"];
                if (errorMessage != null)
                {
                    TempData.Keep("ErrorMessage");
                }

                var sessionBusiness = new SessionBusiness(uow);
                var employeesBusiness = new EmployeesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;

                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = sm.BranchId ?? currentBranchId;

                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(),
                        "Id",
                        "Name",
                        selectedBranchId
                    );

                    ViewBag.BranchId = selectedBranchId;
                    sm.BranchId = selectedBranchId;
                }
                else
                {
                    sm.BranchId = currentBranchId;

                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(currentBranchId),
                        "Id",
                        "Name",
                        currentBranchId
                    );

                    ViewBag.BranchId = currentBranchId;
                }

                ViewBag.AllUsers = dropDownBusiness.LoadUsers();
                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees(sm.BranchId);
                ViewBag.AllSessions = new SelectList(dropDownBusiness.LoadAllSessions(), "Id", "Name", sm.SessionId);
                ViewBag.SessionId = sm.SessionId;
                ViewBag.UserId = sm.userId;
                ViewBag.EmployeeId = sm.EmployeeId;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm");

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await employeesBusiness.GetAllEmployeesConsumptionAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<EmployeesConsumptionsVM>(), summary = new EmployeeAdvanceSummary() }, JsonRequestBehavior.AllowGet);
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
                            Date = x.Date.HasValue ?
                            x.Date.Value.ToString("dd/MM/yyyy hh:mm tt") : null,
                            x.Notes,
                            x.EmployeeName,
                            x.CasherName,
                            x.BranchName,
                            TotalConsumption = (x.TotalConsumption ?? 0).ToString("0.00")
                        }),
                        summary = result.Summary != null ? new
                        {
                            Final = result.Summary.Final
                        } : null,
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
        [PermissionFilterAttribute(100)]
        public async Task<ActionResult> Details(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);
                var result = await employeesBusiness.GetEmployeeConsumptionByIdAsync(id);
                if (result == null)
                {
                    return RedirectToAction("Index");
                }

                ViewBag.CurrentId = id;
                ViewBag.ShowSearch = false;
                return View(result);
            }
        }

        [HttpGet]
        public ActionResult GetSessionByCasherId(string casherId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                var result = dropDownBusiness.LoadAllSessions(casherId);

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(101)]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);
                    var CurrentSession = await sessionBusiness.GetCurrentSessionId();
                    if (CurrentSession == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            TempData["ErrorMessage"] = Messages.ShiftMustBeOpened;
                            return RedirectToAction("Index");
                        }
                    }

                    var EmpBusiness = new EmployeesBusiness(uow);
                    await EmpBusiness.DeleteEmployeeConsumptionAsync(id);
                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(99)]
        public async Task<ActionResult> CreateEmployeeConsumption()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);
                var user = User as CustomPrincipal;
                var currentSession = await sessionBusiness.GetCurrentSessionId();

                if (currentSession == null)
                {
                    TempData["ErrorMessage"] = Messages.ShiftMustBeOpened;
                    return RedirectToAction("Index");
                }

                var dropDownBusiness = new DropDownBusiness(uow);
                var employeesBusiness = new EmployeesBusiness(uow);

                ViewBag.AllProduct = dropDownBusiness.LoadAllProducts();
                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();
                ViewBag.AllStores = dropDownBusiness.LoadStores(user.BranchId);
                ViewBag.CurrentNo = await employeesBusiness.GetEmployeeConsumptionNoAsync();

                return View();
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateEmployeeConsumption(EmployeeConsumptionDTO model, bool IsPrint)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);
                var sessionId = await sessionBusiness.GetCurrentSessionId();
                int no = await employeesBusiness.GetEmployeeConsumptionNoAsync();

                model.BranchId = (int)uow.BranchId;
                model.SessionId = sessionId;
                model.No = no;
                var result = await employeesBusiness.AddEditEmployeeConsumptionAsync(model, false);
                if (IsPrint)
                {
                    return Json(new
                    {
                        success = true,
                        isPrint = true,
                        orderId = result.Id
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = true,
                        isPrint = false,
                        message = Messages.AddedSuccessfully
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        public ActionResult GetProductById(string productId, string Barcode)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    productId = productId?.Trim();
                    Barcode = Barcode?.Trim();

                    var query = uow.db.tbl_product.Where(p => p.IsDeleted != true && p.SysK == uow.SysK);

                    if (!string.IsNullOrEmpty(Barcode))
                        query = query.Where(p => p.Barcode == Barcode);
                    else if (!string.IsNullOrEmpty(productId))
                        query = query.Where(p => p.Id == productId);
                    else
                        return Json(new { success = false, message = Messages.EnterBarcodeOrProductId }, JsonRequestBehavior.AllowGet);

                    var product = query.FirstOrDefault();

                    if (product != null)
                    {
                        return Json(new
                        {
                            success = true,
                            message = Messages.ProductLoaded,
                            data = new
                            {
                                id = product.Id,
                                Name = product.Name,
                                Price = product.PriceList,
                                unitName = product.tbl_units.Name,
                                UnitId = product.tbl_units.Id,
                                Barcode = product.Barcode
                            }
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        string errorMsg = !string.IsNullOrEmpty(Barcode)
                            ? Messages.ProductNotFoundByBarcode
                            : Messages.ProductNotFound;

                        return Json(new
                        {
                            success = false,
                            message = errorMsg
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = Messages.ErrorLoadingData + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetAllCategory()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                uow.db.Configuration.LazyLoadingEnabled = false;
                uow.db.Configuration.ProxyCreationEnabled = false;

                var categories = await uow.db.tbl_categories
                    .Where(c => c.SysK == uow.SysK && c.IsDeleted != true && c.isVisable == true && c.Is_Additions != true)
                    .Select(c => new
                    {
                        Id = c.Id,
                        Name = c.category_name
                    }).ToListAsync();

                if (categories != null)
                {
                    return Json(new
                    {
                        success = true,
                        message = Messages.ProductLoaded,
                        data = categories,
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.CategoriesNotFound 
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetProductByCategoryId(string CategoryId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                CategoryId = CategoryId?.Trim();

                var product = await uow.db.tbl_product
                    .Where(c => c.Category_Id == CategoryId && c.SysK == uow.SysK && c.IsDeleted != true)
                    .Select(c => new
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Price = c.PriceList
                    }).ToListAsync();

                if (product != null)
                {
                    return Json(new
                    {
                        success = true,
                        message = Messages.ProductLoaded,
                        data = product,
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.NoCategoryProducts
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetAllComponent()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var component = await uow.db.tbl_component
                    .Where(c => c.SysK == uow.SysK && c.IsDeleted != true)
                    .Select(x => new
                    {
                        x.Id,
                        x.Name,
                        x.Price,
                        x.UnitId
                    }).ToListAsync();

                if (component != null)
                {
                    return Json(new
                    {
                        success = true,
                        message = Messages.ProductLoaded,
                        data = component,
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.ComponentsNotFound
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetComponentById(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                id = id?.Trim();

                var component = await uow.db.tbl_component
                    .Where(c => c.SysK == uow.SysK && c.IsDeleted != true && c.Id == id)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        c.Price,
                        c.MinQuantity,
                        UnitId = c.tbl_units.Id,
                        UnitName = c.tbl_units.Name
                    }).FirstOrDefaultAsync();

                if (component != null)
                {
                    return Json(new
                    {
                        success = true,
                        data = component,
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        [Route("EmployeeConsumption/PrintOrder/{id}")]
        public async Task<ActionResult> PrintOrder(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                id = id?.Trim();

                var order = await uow.db.tbl_employees_consumptions
                    .FirstOrDefaultAsync(x => x.SysK == uow.SysK
                                      && x.Id == id
                                      && x.IsDeleted != true);

                if (order == null)
                    return HttpNotFound();

                var details = await uow.db.tbl_employees_consumption_details
                    .Where(x => x.ConsumptionId == id && x.IsDeleted != true)
                    .Select(x => new EmployeeConsumptionPrintVM
                    {
                        Name = string.IsNullOrEmpty(x.ProductId) ? x.tbl_component.Name : x.tbl_product.Name,
                        Quantity = x.Quantity ?? 0,
                        Price = x.Price ?? 0,
                        Total = (x.Quantity ?? 0) * (x.Price ?? 0)
                    })
                    .ToListAsync();

                ViewBag.date = order.Date?.ToString("yyyy-MM-dd");
                ViewBag.Notes = order.Notes;
                ViewBag.EmpName = order.tbl_employees.EmpName;
                ViewBag.No = order.No;

                return View(details);
            }
        }
        [HttpGet]
        public async Task<ActionResult> EmployeeConsumptionReport_View(string id)
        {
            if (string.IsNullOrEmpty(id))
                return HttpNotFound();

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var empBusiness = new EmployeesBusiness(uow);
                var data = await empBusiness.GetEmployeeConsumptionByIdAsync(id);

                if (data == null)
                    return HttpNotFound();

                ViewBag.ConsumptionId = id;
                ViewBag.No = data.No;
                ViewBag.EmployeeName = data.EmployeeName;
                ViewBag.Date = data.Date;

                return View();
            }
        }

        [HttpGet]
        public async Task<ActionResult> EmployeeConsumptionReport_Print(string id, int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var reportsBusiness = new ReportsBusiness(uow);
                bool isArabic = langIndex != 1;

                var data = await reportsBusiness.GetEmployeeConsumptionReportAsync(id, isArabic);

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
    public class EmployeeConsumptionPrintVM
    {
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
    }

}