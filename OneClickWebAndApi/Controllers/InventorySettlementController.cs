using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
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
    public class InventorySettlementController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(InventorySettlementSM sm, int pageIndex = 1,  string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var inventorySettlementBusiness = new InventorySettlementBusiness(uow);
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };
                var result = await inventorySettlementBusiness.GetInventorySettlement(dto, sm);
                return Json(new
                {
                    success = true,
                    data = result.Data,
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetProductSuggestions(string term, int take = 10)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var products = dropDownBusiness.GetProductSuggestions(term, take);

                return Json(products, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetComponentSuggestions(string term, int take = 10)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var components = dropDownBusiness.GetComponentSuggestions(term, take);

                return Json(components, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetItemsForSettlement(string search = "",
             string type = "", string categoryId = "", string componentCategoryId = "", string storeId = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var result = new List<object>();
                var inventoryBusiness = new InventoryBusiness(uow);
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
                            result.Add(new
                            {
                                ProductId = item.Id,
                                ComponentId = (string)null,
                                UnitId = item.UnitId,
                                ProductName = item.Name,
                                Barcode = item.Barcode,
                                CurrentBalance = item.Balance,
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
                            result.Add(new
                            {
                                ProductId = (string)null,
                                ComponentId = item.Id,
                                UnitId = item.UnitId,
                                ProductName = item.Name,
                                Barcode = item.Barcode,
                                CurrentBalance = item.Balance,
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
                        result.Add(new
                        {
                            ProductId = item.Id,
                            ComponentId = (string)null,
                            UnitId = item.UnitId,
                            ProductName = item.Name,
                            Barcode = item.Barcode,
                            CurrentBalance = item.Balance,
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
                        result.Add(new
                        {
                            ProductId = (string)null,
                            ComponentId = item.Id,
                            UnitId = item.UnitId,
                            ProductName = item.Name,
                            Barcode = item.Barcode,
                            CurrentBalance = item.Balance,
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

        [HttpGet]
        public async Task<JsonResult> GetInventoryByNo(int inventoryNo)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var inventorySettlementBusiness = new InventorySettlementBusiness(uow);
                var target = await inventorySettlementBusiness.GetInventoryByNoAsync(inventoryNo);

                if (target == null)
                    return Json(new { success = false }, JsonRequestBehavior.AllowGet);

                string dateStr = target.Date != null ? Convert.ToDateTime(target.Date).ToString("yyyy-MM-dd") : "";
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
                    date = dateStr,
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
        public async Task<JsonResult> GetInventoryById(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var inventorySettlementBusiness = new InventorySettlementBusiness(uow);
                var target = await inventorySettlementBusiness.GetInventoryByIdAsync(id);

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
                    date = target.Date != null ? Convert.ToDateTime(target.Date).ToString("yyyy-MM-dd") : "",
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
        public async Task<ActionResult> GetStoresByBranch(int branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var stores = dropDownBusiness.LoadStoreByBranch(branchId);
                var storesList = stores.Select(s => new
                {
                    Value = s.Id,
                    Text = s.Name
                }).ToList();
                var branchManager = await uow.db.tbl_branches.Where(p => p.Id == branchId && p.SysK == user.SK).Select(x => x.branch_manager).FirstOrDefaultAsync();

                return Json(new { stores = storesList, branchManager = branchManager ?? "" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetStoreManager(string storeId) 
        {
            var user = User as CustomPrincipal;
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var storeManager = await uow.db.tbl_stores
                    .Where(p => p.Id == storeId && p.SysK == user.SK)
                    .Select(x => x.store_resident)
                    .FirstOrDefaultAsync();

                return Json(new { storeManager = storeManager ?? "" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        [PermissionFilterAttribute(20)]
        public async Task<ActionResult> Index(InventorySettlementSM sm, string productName = "", string type = "", int inventoryNo = 0, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var store = new OneClickBusiness.Business.StoreBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var allDto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };
                var allBranches = dropDownBusiness.LoadBranches();
                var inventorySettlementBusiness = new InventorySettlementBusiness(uow);
                var allResult = await inventorySettlementBusiness.GetInventorySettlement(new PaginationDTO
                {
                    PageSize = 1000000000
                }, sm);
                var nextNo = await inventorySettlementBusiness.GetNoAsync();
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
                string selectedBranchId = uow.BranchId.ToString();
                string selectedStoreId = sm.StoreId;

                if (targetItem != null)
                {
                    var storeRecord = await uow.db.tbl_stores.FirstOrDefaultAsync(s => s.store_name == targetItem.StoreName && s.SysK == uow.SysK);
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

                var branchManager = await uow.db.tbl_branches.Where(p => p.Id == branchId && p.SysK == uow.SysK).Select(x => x.branch_manager).FirstOrDefaultAsync();
                var storeManager = await uow.db.tbl_stores.Where(p => p.Id == sm.StoreId && p.SysK == uow.SysK).Select(x => x.store_resident).FirstOrDefaultAsync();

                int? branchIdParam = null;
                if (!string.IsNullOrEmpty(selectedBranchId) && int.TryParse(selectedBranchId, out int parsedId))
                {
                    branchIdParam = parsedId;
                }

                if (targetItem != null)
                {
                    var storeRecord = await uow.db.tbl_stores.FirstOrDefaultAsync(s => s.store_name == targetItem.StoreName && s.SysK == uow.SysK);
                    if (storeRecord != null)
                    {
                        selectedBranchId = storeRecord.branch_id.ToString();
                    }

                    ViewBag.SettlementNumber = targetItem.No;
                    ViewBag.CurrentBillNo = targetItem.ExternalNumber;
                    ViewBag.dtpDate = targetItem.Date;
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

        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var inventorySettlementBusiness = new InventoryBusiness(uow);
                    await inventorySettlementBusiness.DeleteInventoryAdjustmentAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteItemDetail(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var detail = await uow.db.tbl_inventory_details
                        .FirstOrDefaultAsync(d => d.Id == id && d.IsDeleted != true && d.SysK == uow.SysK);

                    if (detail == null)
                    {
                        return Json(new { success = false, message = Messages.ItemNotFound });
                    }

                    detail.IsDeleted = true;
                    detail.LastActionUserId = uow.UserId;
                    detail.LastModifiedDate = DateTime.Now;
                    int saved = await uow.db.SaveChangesAsync();
                    if (saved > 0)
                    {
                        return Json(new { success = true, message = Messages.DeletedSuccessfully });
                    }
                    else
                    {
                        return Json(new { success = false, message = Messages.ErrorWhileDeleting });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public ActionResult InventorySettlementComponentAndItemForm(string id = null)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var dropDownBusiness = new DropDownBusiness(uow);
                    ViewBag.GetAllCategory = new SelectList(dropDownBusiness.LoadCategories(), "Id", "Name");
                    ViewBag.GetAllComponentCategories = new SelectList(dropDownBusiness.LoadComponentCategories(), "Id", "Name");

                    return PartialView("_InventorySettlementComponentAndItemForm");
                }
            }
            catch (Exception ex)
            {
                return Content("<div class='alert alert-danger p-3'>" + ex.Message + "</div>");
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveInventorySettlementComponentAndItemForm(InventoryAdjustmentDto dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var inventoryBusiness = new InventoryBusiness(uow);
                    var inventorySettlementBusiness = new InventorySettlementBusiness(uow);

                    var no = await inventorySettlementBusiness.GetNoAsync();
                    if (dto.ExternalNumber == 0)
                        dto.ExternalNumber = no;
                    dto.Number = no;

                    await inventoryBusiness.AddInventoryAdjustmentAsync(dto);
                    return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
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