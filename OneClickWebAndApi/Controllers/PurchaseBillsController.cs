using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Models;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;
using OneClickBusiness.VM;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class PurchaseBillsController : Controller
    {
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var PurchasesBill = new PurchasesBusiness(uow);
                    await PurchasesBill.DeletePurchaseBillAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(14)]
        public async Task<ActionResult> Index(PurchaseBillsSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var billBusiness = new BillBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286);

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;

                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = sm.BranchId ?? currentBranchId;

                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId);

                    ViewBag.BranchId = selectedBranchId;
                    sm.BranchId = selectedBranchId;
                }
                else
                {
                    sm.BranchId = currentBranchId;

                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(currentBranchId), "Id", "Name", currentBranchId);

                    ViewBag.BranchId = currentBranchId;
                }

                ViewBag.GetAllStores = new SelectList(
                    dropDownBusiness.LoadStores(sm.BranchId), "Id", "Name", sm.StoreId);

                ViewBag.StoreId = sm.StoreId;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await billBusiness.GetPurchaseBillsAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<PurchaseBillsVM>(), summary = new PurchaseSummary() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data,
                        summary = result.Summary,
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.Vendors = new SelectList(dropDownBusiness.LoadAllSupplier(), "Id", "Name");
                ViewBag.VendorId = sm.VendorId;
                ViewBag.NoFrom = sm.FromNum;
                ViewBag.NoTo = sm.ToNum;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-dd");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-dd");

                return View(result);
            }
        }
        [HttpGet]
        public async Task<ActionResult> GetDetailsBillPurchase(string billId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ViewBag.ShowSearch = false;
                if (string.IsNullOrEmpty(billId))
                {
                    return RedirectToAction("Index");
                }
                try
                {
                    var billBusiness = new BillBusiness(uow);
                    var result = await billBusiness.GetPurchaseBillsDetailsAsync(billId);

                    if (result == null)
                    {
                        return RedirectToAction("Index");
                    }
                    return View(result);
                }
                catch (Exception)
                {
                    return RedirectToAction("Index");
                }
            }
        }

        [HttpGet]
        public ActionResult getLastNo()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var purchasesBusiness = new PurchasesBusiness(uow);

                return Json(new
                {
                    success = true,
                    Data = purchasesBusiness.GetPurchasesMaxNoAsync()
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetUnitsByMaterialId(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var units = await dropDownBusiness.GetItemUnitsAsync(null, id);
                return Json(new { success = true, data = units }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetUnitsByComponentId(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var units = await dropDownBusiness.GetComponentUnitsAsync(null, id);
                return Json(new { success = true, data = units }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetItemUnitsWithPrice(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var unitsWithPrice = await dropDownBusiness.GetItemUnitsWithPriceAsync(null, id, true);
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
        public async Task<ActionResult> GetProductByCategoryId(string CategoryId = null, string searchText = null, string parentId = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                IQueryable<tbl_product> query = uow.db.tbl_product
                    .Where(p => p.Deleted != true
                             && p.IsDeleted != true
                             && p.IsNotVisible != true
                             && p.tbl_categories.isVisable != false
                             && p.SysK == uow.SysK
                             && (string.IsNullOrEmpty(CategoryId) || p.Category_Id == CategoryId)
                             && (string.IsNullOrEmpty(parentId) || p.parent_Id == parentId)
                             && p.IsAddition != true);

                if (!string.IsNullOrEmpty(searchText))
                {
                    var keywords = searchText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string keyword in keywords)
                    {
                        string temp = keyword;
                        query = query.Where(p => p.Name.Contains(temp) || p.Barcode == temp);
                    }
                }


                var haveParentItemsIds = query
                    .Where(p => p.parent_Id != null)
                    .Select(p => p.Id)
                    .ToHashSet();

                var rawItems = await query
                    .OrderBy(p => p.No)
                    .Take(2000)
                    .Select(x => new
                    {
                        x.Id,
                        x.Name,
                        x.PurchasePrice,
                        x.parent_Id,
                        ParentName = x.tbl_products_parents.Name,
                        x.UnitId
                    })
                    .AsNoTracking()
                    .ToListAsync();

                var parentChoosenlst = new HashSet<string>();
                var result = new List<object>();

                if (!string.IsNullOrEmpty(parentId))
                {
                    var children = rawItems
                        .Where(x => x.parent_Id == parentId)
                        .Select(x => new
                        {
                            x.Id,
                            x.Name,
                            Price = x.PurchasePrice,
                            IsParent = false,
                            x.UnitId
                        })
                        .ToList();

                    return Json(children, JsonRequestBehavior.AllowGet);
                }

                foreach (var item in rawItems)
                {
                    bool isParentItem = haveParentItemsIds.Contains(item.Id);

                    if (isParentItem && item.parent_Id != null)
                    {
                        if (parentChoosenlst.Contains(item.parent_Id))
                            continue;

                        parentChoosenlst.Add(item.parent_Id);

                        result.Add(new
                        {
                            Id = item.parent_Id,
                            RealId = item.Id,
                            Name = item.ParentName,
                            Price = (decimal?)null,
                            IsParent = true,
                            item.UnitId
                        });
                    }
                    else if (!isParentItem)
                    {
                        result.Add(new
                        {
                            item.Id,
                            item.Name,
                            Price = item.PurchasePrice,
                            IsParent = false,
                            item.UnitId
                        });
                    }
                }

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult GetStoresByBranch(int branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var stores = dropDownBusiness.LoadStoreByBranch(branchId);
                var storesList = stores.Select(s => new
                {
                    Value = s.Id,
                    Text = s.Name
                }).ToList();
                return Json(storesList, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(11)]
        [HttpGet]
        public async Task<ActionResult> Create(bool isRefund = false)
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);
                var machineSettingBusiness = new MachineSettingBusiness(uow);
                var currentSession = await sessionBusiness.GetCurrentSessionId();

                if (currentSession == null)
                {
                    TempData["ErrorMessage"] = Messages.ShiftMustBeOpened;
                    return RedirectToAction("Index", "Home");
                }

                var dropDownBusiness = new DropDownBusiness(uow);
                var purchasesBusiness = new PurchasesBusiness(uow);
                var currentBranch = await uow.db.tbl_branches.FindAsync(user.BranchId, user.SK);
                var currentMachine = await uow.db.tbl_cashier_machines
                                    .Where(x => x.Id == user.MachineId && x.SysK == user.SK)
                                    .Select(x => new
                                    {
                                        x.DefaultMainSafeId,
                                        x.DefaultInstaSafeId,
                                        x.DefaultVodafoneCashSafeId
                                    })
                                    .FirstOrDefaultAsync();

                ViewBag.UseMoneySafeWhileSaleing = await machineSettingBusiness.GetUseMoneySafeWhileSaleing();
                ViewBag.MustUseSafes = currentBranch?.MustUseMoneySafeForTrx ?? false;

                ViewBag.Safes = dropDownBusiness.LoadMoneySafes()
                                .Select(x => new SelectListItem
                                {
                                    Value = x.Id.ToString(),
                                    Text = x.Name
                                })
                                .ToList();

                if (ViewBag.MustUseSafes == true)
                {
                    ViewBag.CashSafe = currentMachine?.DefaultMainSafeId?.ToString();
                    ViewBag.InstaSafe = currentMachine?.DefaultInstaSafeId?.ToString();
                    ViewBag.VodafoneCashSafe = currentMachine?.DefaultVodafoneCashSafeId?.ToString();
                    ViewBag.SafeId = currentMachine?.DefaultMainSafeId?.ToString();

                }
                else
                {
                    ViewBag.CashSafe = null;
                    ViewBag.InstaSafe = null;
                    ViewBag.VodafoneCashSafe = null;
                }

                ViewBag.GetCurrentCount = await purchasesBusiness.GetPurchasesMaxNoAsync();
                ViewBag.Branches = dropDownBusiness.LoadBranches()
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name
                    })
                    .ToList();
                ViewBag.BranchId = user.BranchId.ToString();
                ViewBag.allStores = dropDownBusiness.LoadStores();
                ViewBag.AllVendors = dropDownBusiness.LoadAllVendors();
                ViewBag.allMenue = dropDownBusiness.LoadItemMenues();
                ViewBag.AllComponent = uow.db.tbl_component.Where(c => c.IsDeleted != true && c.SysK == uow.SysK).Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name,
                    Price = c.Price,
                    UnitId = c.UnitId
                }).ToList();
                ViewBag.AllUnits = dropDownBusiness.LoadAllUnitsAsync();
                ViewBag.AlllMoneySafes = dropDownBusiness.LoadMoneySafes();
                ViewBag.IsRefund = isRefund;
                return View();
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create(PurchaseBillDto dto)
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var rawIsRefund = Request.QueryString["IsRefund"];

                    var purchasesBusiness = new PurchasesBusiness(uow);
                    var sessionBusiness = new SessionBusiness(uow);

                    var session = await sessionBusiness.GetCurrentSessionId();
                    if (session != null)
                        dto.Session_Id = session;

                    if (user.UserId != null)
                        dto.UserId = user.UserId;

                    if (string.IsNullOrEmpty(dto.Id))
                        dto.BranchId = user.BranchId; 

                    dto.IsRefund = Convert.ToBoolean(rawIsRefund);

                    var result = await purchasesBusiness.AddEditPurchaseBillAsync(dto.Id, dto);

                    return Json(new
                    {
                        success = true
                    }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new
                    {
                        success = false,
                        Message = ex.Message
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(12)]
        public async Task<ActionResult> PurchaseBillRefund()
        { 
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);
                var CurrentSession = await sessionBusiness.GetCurrentSessionId();

                if (CurrentSession == null)
                {
                    TempData["ErrorMessage"] = Messages.ShiftMustBeOpened;
                    return RedirectToAction("Index", "Home");
                }

                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.GetCurrentCount = (uow.db.tbl_purchase_bills?.Where(s => s.Is_Refund != true).Max(s => s.No) ?? 0) + 1;
                ViewBag.allStores = dropDownBusiness.LoadStores();
                ViewBag.AllVendors = dropDownBusiness.LoadAllVendors();
                ViewBag.allMenue = dropDownBusiness.LoadItemMenues();
                ViewBag.allCategory = dropDownBusiness.LoadCategories();
                ViewBag.AllComponent = dropDownBusiness.LoadComponents().Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name,
                    Price = uow.db.tbl_component.FirstOrDefault(d => d.Id == c.Id && d.SysK == uow.SysK)?.Price
                }).ToList();
                ViewBag.AllUnits = dropDownBusiness.LoadAllUnitsAsync();
                ViewBag.AlllMoneySafes = dropDownBusiness.LoadMoneySafes();
                return View();
            }
        }

        [HttpPost]
        public async Task<ActionResult> PurchaseBillRefund(PurchaseBillDto dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var user = User as CustomPrincipal;
                    var purchasesBusiness = new PurchasesBusiness(uow);

                    var session = await uow.db.tbl_casher_sessions.FirstOrDefaultAsync(s => s.Casher_Id == user.UserId && s.IsDeleted != true && s.SysK == user.SK && s.Status == true);
                    if (session != null)
                        dto.Session_Id = session.Id;

                    if (user.UserId != null)
                        dto.UserId = user.UserId;

                    dto.IsRefund = true;

                    var result = await purchasesBusiness.AddEditPurchaseBillAsync(dto.Id, dto);
                    return Json(new
                    {
                        success = true
                    }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new
                    {
                        success = false,
                        Message = ex.Message
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }
     
        public ActionResult GetAllVendors() 
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                DropDownBusiness dropDownBusiness = new DropDownBusiness(uow);

                var result = dropDownBusiness.LoadAllVendors();
                return Json(new
                {
                    success = true,
                    Data = result,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetUnitByProductId(string ProductId, bool IsItem = true)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                if (IsItem)
                {
                    var result = await dropDownBusiness.GetItemUnitsWithPriceAsync(null, ProductId, true);
                    return Json(result, JsonRequestBehavior.AllowGet);

                }
                else
                {
                    var result = await dropDownBusiness.GetComponentUnitsWithPriceAsync(null, ProductId, true);
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}