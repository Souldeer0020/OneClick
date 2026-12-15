using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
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
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class DamagedItemsController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(MortalSM sm, int pageIndex = 1,  string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var mortalsBusiness = new MortalsBusiness(uow);
                var result = await mortalsBusiness.GetAsync(dto, sm);

                return Json(new
                {
                    success = true,
                    data = result.Data.Select(x => new
                    {
                        x.Id,
                        x.No,
                        x.StoreId,
                        x.StoreName,
                        x.BranchName,
                        x.CashierId,
                        x.UserName,
                        x.StoreManager,
                        x.BranchManager,
                        x.FirstWittness,
                        x.SecondWitness,
                        Date = $"{x.Date} {x.Time}"
                    }),
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(276)]
        public async Task<ActionResult> Details(MortalSM sm, string productName = "", string type = "", int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var mortalsBusiness = new MortalsBusiness(uow);
                var result = await mortalsBusiness.GetAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<MortalVM>() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Details");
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

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;
                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = sm.BranchId ?? currentBranchId;

                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId);
                    ViewBag.BranchId = selectedBranchId;
                    sm.BranchId = selectedBranchId;
                }
                else
                {
                    sm.BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(currentBranchId), "Id", "Name", currentBranchId);
                    ViewBag.BranchId = currentBranchId;
                }

                ViewBag.GetAllStores = new SelectList(dropDownBusiness.LoadStores(), "Id", "Name", sm.StoreId);
                ViewBag.Users = new SelectList(dropDownBusiness.LoadUsers(), "Id", "Name", sm.CashierId);
                ViewBag.ProductName = productName;
                ViewBag.Type = type;
                ViewBag.CashierId = sm?.CashierId;
                ViewBag.StoreId = sm?.StoreId;
                ViewBag.DateFrom = sm?.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm?.ToDate?.ToString("yyyy-MM-ddTHH:mm");

                return View(result);
            }
        }
        #region Mortals Report
        [HttpGet]
        [PermissionFilterAttribute(276)]
        public async Task<ActionResult> MortalsReport(
            MortalSM sm,
            string search = "",
            SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                var currentBranchId = uow.BranchId;

                if (hasUseAllBranchesPermission)
                {
                    sm.BranchId = sm.BranchId ?? currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", sm.BranchId);
                }
                else
                {
                    sm.BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(currentBranchId), "Id", "Name", currentBranchId);
                }

                var stores = sm.BranchId.HasValue
                    ? dropDownBusiness.LoadStores(sm.BranchId.Value)
                    : dropDownBusiness.LoadStores();

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;
                ViewBag.BranchId = sm.BranchId;
                ViewBag.GetAllStores = new SelectList(stores, "Id", "Name", sm.StoreId);
                ViewBag.StoreId = sm.StoreId;
                ViewBag.Users = new SelectList(dropDownBusiness.LoadUsers(), "Id", "Name", sm.CashierId);
                ViewBag.CashierId = sm.CashierId;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm") ?? "";
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm") ?? "";
                ViewBag.Search = search;
                ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
                ViewBag.SortDir = sortingDto?.Dir ?? true;

                return View();
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(276)]
        public async Task<ActionResult> MortalsReport_Print(
            MortalSM sm,
            string search = "",
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var mortalsBusiness = new MortalsBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                if (!hasUseAllBranchesPermission)
                {
                    sm.BranchId = uow.BranchId;
                }

                bool isArabic = langIndex != 1;
                var data = await mortalsBusiness.GetMortalsReportAsync(sm, search, sortingDto, isArabic);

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
        #endregion
        [HttpGet]
        public async Task<JsonResult> GetDamagedItemsByNo(int inventoryNo)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var mortalsBusiness = new MortalsBusiness(uow);
                var target = await mortalsBusiness.GetAsync(
                    new PaginationDTO { Page = 1, PageSize = int.MaxValue },
                    new MortalSM()
                );

                var item = target.Data.FirstOrDefault(x => x.No == inventoryNo);

                if (item == null)
                    return Json(new { success = false }, JsonRequestBehavior.AllowGet);

                var fullItem = await mortalsBusiness.GetByIdAsync(item.Id);

                var realDate = await uow.db.Mortals
                      .Where(x => x.Id == fullItem.Id && x.SysK == user.SK)
                      .Select(x => (DateTime?)(x.realDate ?? x.date))
                      .FirstOrDefaultAsync();

                int? currentBranchId = null;
                var storeRecord = await uow.db.tbl_stores.FirstOrDefaultAsync(s => s.store_name == fullItem.StoreName && s.SysK == user.SK);
                if (storeRecord != null)
                {
                    currentBranchId = storeRecord.branch_id;
                }

                return Json(new
                {
                    success = true,
                    id = fullItem.Id,
                    no = fullItem.No,
                    externalNumber = fullItem.ExternalNumber,
                    date = realDate.HasValue
                         ? realDate.Value.ToString("yyyy-MM-dd")
                         : DateTime.Now.ToString("yyyy-MM-dd"),
                    branchId = currentBranchId,
                    branchManager = fullItem.BranchManager,
                    storeManager = fullItem.StoreManager,
                    witness1 = fullItem.FirstWittness,
                    witness2 = fullItem.SecondWitness,
                    storeName = fullItem.StoreName,
                    details = fullItem.Details
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetDamagedItemsById(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var mortalsBusiness = new MortalsBusiness(uow);
                var target = await mortalsBusiness.GetByIdAsync(id);

                var realDate = await uow.db.Mortals
                     .Where(x => x.Id == id && x.SysK == user.SK)
                     .Select(x => (DateTime?)(x.realDate ?? x.date))
                     .FirstOrDefaultAsync();

                if (target == null)
                    return Json(new { success = false }, JsonRequestBehavior.AllowGet);

                int? currentBranchId = null;
                var storeRecord = await uow.db.tbl_stores.FirstOrDefaultAsync(s => s.store_name == target.StoreName && s.SysK == user.SK);
                if (storeRecord != null)
                {
                    currentBranchId = storeRecord.branch_id;
                }

                return Json(new
                {
                    success = true,
                    id = target.Id,
                    no = target.No,
                    externalNumber = target.ExternalNumber,
                    date = GetDateTimeLocal(realDate),
                    branchId = currentBranchId,
                    branchManager = target.BranchManager,
                    storeManager = target.StoreManager,
                    witness1 = target.FirstWittness,
                    witness2 = target.SecondWitness,
                    storeName = target.StoreName,
                    details = target.Details
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetItemsForDamagedItems(string search = "",
            string type = "", string categoryId = "", string componentCategoryId = "", string storeId = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var result = new List<object>();
                var inventoryBusiness = new InventoryBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                search = search?.Trim();

                if (!string.IsNullOrEmpty(search))
                {
                    if (type == "صنف")
                    {
                        var response = await inventoryBusiness.GetStockBalance(storeId, true, null);
                        var filteredData = response.Where(x =>
                                                !string.IsNullOrEmpty(x.Name) &&
                                                x.Name.Trim().Equals(search.Trim(), StringComparison.OrdinalIgnoreCase))
                                            .ToList();

                        foreach (var item in filteredData)
                        {
                            var unitPrices = await dropDownBusiness.GetItemUnitsWithPriceAsync(itemId: item.Id, isPurchasePrice: true);
                            var itemPrice = unitPrices.FirstOrDefault(x => x.Id == item.UnitId)?.Price ?? 0;

                            result.Add(new
                            {
                                ProductId = item.Id,
                                ComponentId = (string)null,
                                UnitId = item.UnitId,
                                ProductName = item.Name,
                                Barcode = item.Barcode,
                                CurrentBalance = item.Balance,
                                ItemPrice = itemPrice,
                                RealBalance = 0,
                                Increase = 0,
                                Decrease = 0,
                                Type = "صنف"
                            });
                        }
                    }
                    else if (type == "خامة")
                    {
                        var response = await inventoryBusiness.GetStockBalance(storeId, false, null);
                        var filteredData = response.Where(x =>
                                      !string.IsNullOrEmpty(x.Name) &&
                                      x.Name.Trim().Equals(search.Trim(), StringComparison.OrdinalIgnoreCase))
                                  .ToList();

                        foreach (var item in filteredData)
                        {
                            var unitPrices = await dropDownBusiness.GetComponentUnitsWithPriceAsync(componentId: item.Id, isPurchasePrice: true);
                            var itemPrice = unitPrices.FirstOrDefault(x => x.Id == item.UnitId)?.Price ?? 0;

                            result.Add(new
                            {
                                ProductId = (string)null,
                                ComponentId = item.Id,
                                UnitId = item.UnitId,
                                ProductName = item.Name,
                                Barcode = item.Barcode,
                                CurrentBalance = item.Balance,
                                ItemPrice = itemPrice,
                                RealBalance = 0,
                                Increase = 0,
                                Decrease = 0,
                                Type = "خامة"
                            });
                        }
                    }
                }
                else if (type == "AllProducts" || type == "ByCategory")
                {
                    var catId = type == "ByCategory" ? categoryId : null;
                    var response = await inventoryBusiness.GetStockBalance(storeId, true, catId);

                    foreach (var item in response)
                    {
                        var unitPrices = await dropDownBusiness.GetItemUnitsWithPriceAsync(itemId: item.Id, isPurchasePrice: true);
                        var itemPrice = unitPrices.FirstOrDefault(x => x.Id == item.UnitId)?.Price ?? 0;

                        result.Add(new
                        {
                            ProductId = item.Id,
                            ComponentId = (string)null,
                            UnitId = item.UnitId,
                            ProductName = item.Name,
                            Barcode = item.Barcode,
                            CurrentBalance = item.Balance,
                            ItemPrice = itemPrice,
                            RealBalance = 0,
                            Increase = 0,
                            Decrease = 0,
                            Type = "صنف"
                        });
                    }
                }
                else if (type == "AllComponents" || type == "ByComponentCategory")
                {
                    var compCatId = type == "ByComponentCategory" ? componentCategoryId : null;
                    var response = await inventoryBusiness.GetStockBalance(storeId, false, compCatId);

                    foreach (var item in response)
                    {
                        var unitPrices = await dropDownBusiness.GetComponentUnitsWithPriceAsync(componentId: item.Id, isPurchasePrice: true);
                        var itemPrice = unitPrices.FirstOrDefault(x => x.Id == item.UnitId)?.Price ?? 0;

                        result.Add(new
                        {
                            ProductId = (string)null,
                            ComponentId = item.Id,
                            UnitId = item.UnitId,
                            ProductName = item.Name,
                            Barcode = item.Barcode,
                            CurrentBalance = item.Balance,
                            ItemPrice = itemPrice,
                            RealBalance = 0,
                            Increase = 0,
                            Decrease = 0,
                            Type = "خامة"
                        });
                    }
                }

                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
        }

        private string GetDateTimeLocal(DateTime? date)
        {
            return (date ?? DateTime.Now).ToString("yyyy-MM-ddTHH:mm");
        }

        [HttpGet]
        [PermissionFilterAttribute(276)]
        public async Task<ActionResult> Index(MortalSM sm, string productName = "", string type = "", int inventoryNo = 0,
                 int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var store = new OneClickBusiness.Business.StoreBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var allDto = new PaginationDTO
                {
                    Page = 1,
                    Search = search?.Trim()
                };
                var allBranches = dropDownBusiness.LoadBranches();
                var mortalsBusiness = new MortalsBusiness(uow);
                var allResult = await mortalsBusiness.GetAsync(new PaginationDTO
                {
                    PageSize = 1000000000,
                }, sm);
                var nextNo = await mortalsBusiness.GetNoAsync();
                var targetItem = inventoryNo > 0 ? allResult.Data.FirstOrDefault(x => x.No == inventoryNo) : null;
                var availableNumbers = allResult.Data.Select(x => x.No).OrderBy(x => x).ToList();
                if (!availableNumbers.Contains(nextNo))
                {
                    availableNumbers.Add(nextNo);
                }

                ViewBag.AvailableNumbersList = string.Join(",", availableNumbers);
                ViewBag.ProductName = productName;
                ViewBag.Type = type;
                ViewBag.CashierId = sm.CashierId;

                string selectedBranchId = user.BranchId.ToString();
                string selectedStoreId = sm.StoreId;

                if (targetItem != null)
                {
                    var storeRecord = await uow.db.tbl_stores.FirstOrDefaultAsync(s => s.store_name == targetItem.StoreName && s.SysK == user.SK);
                    if (storeRecord != null)
                    {
                        selectedBranchId = storeRecord.branch_id.ToString();
                        selectedStoreId = storeRecord.Id;
                    }
                }
                else if (string.IsNullOrEmpty(selectedBranchId) && allBranches?.Any() == true)
                {
                    selectedBranchId = allBranches.FirstOrDefault()?.Id.ToString();
                }

                int.TryParse(selectedBranchId, out int branchId);

                ViewBag.GetAllStores = new SelectList(dropDownBusiness.LoadStoreByBranch(branchId), "Id", "Name", selectedStoreId);
                ViewBag.StoreId = selectedStoreId;
                ViewBag.Branches = new SelectList(allBranches, "Id", "Name", selectedBranchId);
                ViewBag.SelectedBranchId = selectedBranchId;

                var branchManager = await uow.db.tbl_branches.Where(p => p.Id == branchId && p.SysK == user.SK).Select(x => x.branch_manager).FirstOrDefaultAsync();
                var storeManager = await uow.db.tbl_stores.Where(p => p.Id == sm.StoreId && p.SysK == user.SK).Select(x => x.store_resident).FirstOrDefaultAsync();

                int? branchIdParam = null;
                if (!string.IsNullOrEmpty(selectedBranchId) && int.TryParse(selectedBranchId, out int parsedId))
                {
                    branchIdParam = parsedId;
                }

                if (targetItem != null)
                {
                    var storeRecord = await uow.db.tbl_stores.FirstOrDefaultAsync(s => s.store_name == targetItem.StoreName && s.SysK == user.SK);
                    if (storeRecord != null)
                    {
                        selectedBranchId = storeRecord.branch_id.ToString();
                    }

                    ViewBag.SettlementNumber = targetItem.No;
                    ViewBag.CurrentBillNo = targetItem.ExternalNumber;
                    ViewBag.dtpDate = await uow.db.Mortals
                        .Where(x => x.Id == targetItem.Id && x.SysK == user.SK)
                        .Select(x => (DateTime?)(x.realDate ?? x.date))
                        .FirstOrDefaultAsync()
                        ?? DateTime.Now;
                    ViewBag.BranchManager = !string.IsNullOrEmpty(targetItem.BranchManager) ? targetItem.BranchManager : (branchManager ?? "");
                    ViewBag.Wittness1 = targetItem.FirstWittness;
                    ViewBag.Wittness2 = targetItem.SecondWitness;
                    ViewBag.cmbStore = targetItem.StoreName;
                    ViewBag.StoreManager = !string.IsNullOrEmpty(targetItem.StoreManager) ? targetItem.StoreManager : (storeManager ?? "");
                    ViewBag.InventoryId = targetItem.Id;
                    ViewBag.InventoryNo = targetItem.No;
                    ViewBag.InventoryCountAll = allResult.TotalCounts;
                }
                else
                {
                    ViewBag.SettlementNumber = nextNo;
                    ViewBag.CurrentBillNo = nextNo;
                    ViewBag.dtpDate = DateTime.Now;
                    ViewBag.InventoryNo = nextNo;
                    ViewBag.InventoryCountAll = nextNo;
                    ViewBag.BranchManager = branchManager ?? "";
                    ViewBag.StoreManager = storeManager ?? "";
                }

                ViewBag.MaxNo = nextNo;
                ViewBag.ShowSearch = false;
                return View(allResult);
            }
        }

        [PermissionFilterAttribute(278)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var mortalsBusiness = new MortalsBusiness(uow);
                    var deleted = await mortalsBusiness.DeleteAsync(id);

                    return Json(new
                    {
                        success = deleted,
                        message = deleted ? Messages.DeletedSuccessfully : Messages.ErrorWhileDeleting
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(277)]
        [HttpGet]
        public ActionResult DamagedItemsComponentAndItemForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                ViewBag.GetAllCategory = new SelectList(dropDownBusiness.LoadCategories(), "Id", "Name");
                ViewBag.GetAllComponentCategories = new SelectList(dropDownBusiness.LoadComponentCategories(), "Id", "Name");
                return PartialView("_DamagedItemsComponentAndItemForm");
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveDamagedItemsComponentAndItemForm(AddMortalDto dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var mortalsBusiness = new MortalsBusiness(uow);
                    var no = await mortalsBusiness.GetNoAsync();
                    if (dto.ExternalNumber == 0)
                        dto.ExternalNumber = no;
                    await mortalsBusiness.AddMortalAsync(dto);
                    return Json(new
                    {
                        success = true,
                        message = Messages.AddedSuccessfully,
                        reloadTable = true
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