using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData;
using OneClickWebAndApi.Data;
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
    public class StoreTransfersController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(StoreTransferSM sm, string productName = "", string type = "",
        //    int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var inventoryTransferBusiness = new InventoryTransferBusiness(uow);
        //        var result = await inventoryTransferBusiness.GetStoreTransfers(dto, sm);
        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data.Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                x.TransferFrom,
        //                x.TransferTo,
        //                x.ManagerFrom,
        //                x.ManagerTo,
        //                Date = x.Date.ToString("dd/MM/yyyy hh:mm tt"),
        //                x.SystemUser
        //            }),
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        public async Task<ActionResult> GetItemUnitsWithPrice(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                var unitsWithPrice = await dropDownBusiness.GetItemUnitsWithPriceAsync(null, id);

                return Json(new { success = true, data = unitsWithPrice }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetComponentUnitsWithPrice(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var unitsWithPrice = await dropDownBusiness.GetComponentUnitsWithPriceAsync(null, id);
                return Json(new { success = true, data = unitsWithPrice }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult GetStoresByBranch(int branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                var stores = dropDownBusiness.LoadStores(branchId)
                    .Select(s => new
                    {
                        Value = s.Id,
                        Text = s.Name
                    })
                    .ToList();

                return Json(stores, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(23)]
        public async Task<ActionResult> Index(StoreTransferSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                var currentBranchId = uow.BranchId;

                // If user doesn't have permission, or sm.BranchId wasn't provided, fallback to current branch
                if (!hasUseAllBranchesPermission || !sm.BranchId.HasValue)
                {
                    sm.BranchId = currentBranchId;
                }

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var inventoryTransferBusiness = new InventoryTransferBusiness(uow);
                var result = await inventoryTransferBusiness.GetStoreTransfers(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<StockTransfersVM>() }, JsonRequestBehavior.AllowGet);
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
                            x.TransferFrom,
                            x.TransferTo,
                            x.ManagerFrom,
                            x.ManagerTo,
                            Date = x.Date.ToString("dd/MM/yyyy hh:mm tt"),
                            x.SystemUser
                        }),
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;
                ViewBag.BranchId = sm.BranchId;
                ViewBag.Branches = new SelectList(hasUseAllBranchesPermission ? dropDownBusiness.LoadBranches() : dropDownBusiness.LoadBranches(currentBranchId), "Id", "Name", sm.BranchId);
                ViewBag.GetAllStores = new SelectList(dropDownBusiness.LoadStores(sm.BranchId), "Id", "Name", sm.StoreFrom);
                ViewBag.StoreFromId = sm.StoreFrom;
                ViewBag.StoreToId = sm.StoreTo;
                ViewBag.NoFrom = sm.FromNum;
                ViewBag.NoTo = sm.ToNum;
                ViewBag.DateFrom = sm.FromDate.HasValue ? sm.FromDate.Value.ToString("yyyy-MM-ddTHH:mm") : "";
                ViewBag.DateTo = sm.ToDate.HasValue ? sm.ToDate.Value.ToString("yyyy-MM-ddTHH:mm") : "";

                return View(result);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(87)]
        public async Task<ActionResult> Details(string transferId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var inventoryTransferBusiness = new InventoryTransferBusiness(uow);
                var result = await inventoryTransferBusiness.GetStockTransferByIdAsync(transferId);
                ViewBag.ShowSearch = false;
                return View(result);
            }
        }

        [HttpGet]
        public ActionResult PrintStockTransferDetails(string transferId)
        {
            try
            {
                var user = User as CustomPrincipal;
                if (user == null)
                    return Content(Messages.AccessDenied);

                Functions f = new Functions();

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    string recieptPrinter = f.GetDataTable(
                           $"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={uow.MachineId} and SysK='{uow.SysK}'")
                           .Rows[0][0]
                           .ToString();

                    var data = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions.PrintStockTransferDetails(transferId, uow);
                    if (data != null)
                    {
                        OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions.PrintAutomatic(
                            uow,
                            data.Query,
                            recieptPrinter,
                            data.ReportName,
                            data.ReportTitle,
                            data.Pairs,
                            null);
                    }
                    return Json(new
                    {
                        success = true,
                        message = "",
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(270)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var inventoryTransferBusiness = new InventoryTransferBusiness(uow);
                    await inventoryTransferBusiness.DeleteStockTransferAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(87)]
        public async Task<ActionResult> CreateEdit (string id = null , int? branchId = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                StockTransferDetailsVM stockTransferDetailsVM = null;   
                var inventoryTransferBusiness = new InventoryTransferBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);
                var model = new StockTransferDto();
                if (!string.IsNullOrEmpty(id))
                {
                    try
                    {
                        var vm = await inventoryTransferBusiness.GetStockTransferByIdAsync(id);
                        if (vm != null)
                        {
                            model = new StockTransferDto
                            {
                                Id = vm.Id,
                                No = vm.No ?? 0,
                                Date = vm.Date,
                                StoreFromId = vm.StoreFromId,
                                StoreToId = vm.StoreToId,
                                
                                Notes = vm.Notes,
                                Items = vm.Items?.Select(i => new StockTransferItemDto
                                {
                                    Type = i.ItemType,
                                    ItemId = i.ItemType == "صنف" ? i.ItemId : null,
                                    ComponentId = i.ItemType == "خامة" ? i.ItemId : null,
                                    Quantity = i.Quantity.HasValue ? (decimal)i.Quantity.Value : 0m,
                                    UnitId = i.UnitId,
                                    ItemName = i.ItemName,
                                    Barcode = i.Barcode
                                }).ToList() ?? new List<StockTransferItemDto>()
                            };
                            stockTransferDetailsVM = new StockTransferDetailsVM();
                            stockTransferDetailsVM.FromBranchId = vm.FromBranchId;
                            stockTransferDetailsVM.ToBranchId = vm.ToBranchId;
                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["Error"] = Messages.ErrorLoadingData + ": " + ex.Message;
                    }
                }

                var allItems = await dropDownBusiness.LoadAllItems();

                var products = allItems.Where(x => x.IsItem).ToList();
                var components = allItems.Where(x => !x.IsItem).ToList();

                ViewBag.ShowSearch = false;
                
                ViewBag.UserId = user.UserId;
                ViewBag.SessionId = await sessionBusiness.GetCurrentSessionId();

                ViewBag.TransferNo = await inventoryTransferBusiness.GetMaxNo();

                ViewBag.AllBranches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name");
                ViewBag.GetAllStores = new SelectList(dropDownBusiness.LoadStores(branchId), "Id", "Name");

                ViewBag.AllProducts = new SelectList(products, "Id", "Name");
                ViewBag.AllBarcodeProducts = new SelectList(products.Where(x => !string.IsNullOrEmpty(x.Barcode)), "Id", "Barcode");

                ViewBag.AllComponents = new SelectList(components, "Id", "Name");
                ViewBag.AllBarcodeComponents = new SelectList(components.Where(x => !string.IsNullOrEmpty(x.Barcode)), "Id", "Barcode");
                if (stockTransferDetailsVM is null)
                {
                    stockTransferDetailsVM = new StockTransferDetailsVM();
                    stockTransferDetailsVM.FromBranchId = user.BranchId;
                    stockTransferDetailsVM.ToBranchId = user.BranchId;
                }

                ViewBag.BranchId = user.BranchId;
                ViewBag.SelectedBranchFrom = stockTransferDetailsVM.FromBranchId.ToString();
                ViewBag.SelectedBranchTo = stockTransferDetailsVM.ToBranchId.ToString();

                return View("CreateEdit", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> Save(string id, StockTransferDto dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var inventoryTransferBusiness = new StoreBusiness(uow);
                    dto.Id = id;
                    await inventoryTransferBusiness.AddEditStockTransferAsync(dto);

                    bool isEdit = !string.IsNullOrEmpty(id);
                    return Json(new
                    {
                        success = true,
                        message = isEdit ? Messages.UpdatedSuccessfully : Messages.AddedSuccessfully,
                        redirectUrl = Url.Action("Index", "StoreTransfers")
                    });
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