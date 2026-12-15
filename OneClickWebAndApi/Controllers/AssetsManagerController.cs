using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class AssetsManagerController : Controller
    {
        [PermissionFilterAttribute(32)]
        [HttpGet]
        public async Task<ActionResult> Index(AssetSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null, bool isAjax = false)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                DropDownBusiness dropDownBusiness = new DropDownBusiness(uow);
                AssetsBusiness assetsBusiness = new AssetsBusiness(uow);

                var result = await assetsBusiness.GetAllAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest() || isAjax)
                    {
                        return Json(new { success = false, data = new List<AssetVM>(), summary = new AssetSummaryVM() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                var branchesList = dropDownBusiness.LoadBranches();
                ViewBag.Branches = new SelectList(branchesList, "Id", "Name");

                var categoriesPaged = await assetsBusiness.GetAllCategoriesAsync(new PaginationDTO { Page = 1, PageSize = 1000 });
                ViewBag.Categories = new SelectList(categoriesPaged?.Data ?? new List<DropDownVM<string>>(), "Id", "Name");

                var safesList = dropDownBusiness.LoadMoneySafes();
                ViewBag.Safes = new SelectList(safesList, "Id", "Name");

                bool isAjaxCall = Request.IsAjaxRequest() || isAjax || string.Equals(Request.QueryString["isAjax"], "true", StringComparison.OrdinalIgnoreCase);

                if (isAjaxCall)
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

                return View(result);
            }
        }

        #region Categories
        [HttpGet]
        public async Task<ActionResult> AssetCategories(string Search = null, SortingDto sortingDto = null)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var query = uow.db.AssetCategories.AsNoTracking().Where(x => x.SysK == uow.SysK && x.IsDeleted != true);

                    if (!string.IsNullOrWhiteSpace(Search))
                    {
                        Search = Search.Trim();
                        query = query.Where(x => x.CategoryName.Contains(Search) || (x.CategoryCode != null && x.CategoryCode.Contains(Search)));
                    }

                    var col = sortingDto?.ColumnName;
                    var isAsc = sortingDto?.Dir ?? true;

                    if (!string.IsNullOrEmpty(col))
                    {
                        switch (col.Trim().ToLower())
                        {
                            case "categorycode":
                                query = isAsc ? query.OrderBy(x => x.CategoryCode) : query.OrderByDescending(x => x.CategoryCode);
                                break;
                            case "categoryname":
                                query = isAsc ? query.OrderBy(x => x.CategoryName) : query.OrderByDescending(x => x.CategoryName);
                                break;
                            case "defaultdepreciationrate":
                                query = isAsc ? query.OrderBy(x => x.DefaultDepreciationRate) : query.OrderByDescending(x => x.DefaultDepreciationRate);
                                break;
                            case "defaultlifemonths":
                                query = isAsc ? query.OrderBy(x => x.DefaultLifeMonths) : query.OrderByDescending(x => x.DefaultLifeMonths);
                                break;
                            case "notes":
                                query = isAsc ? query.OrderBy(x => x.Notes) : query.OrderByDescending(x => x.Notes);
                                break;
                            default:
                                query = query.OrderBy(x => x.CreatedDate);
                                break;
                        }
                    }
                    else
                    {
                        query = query.OrderBy(x => x.CreatedDate);
                    }

                    var result = await query.ToListAsync();

                    ViewBag.SortColumn = col;
                    ViewBag.SortDir = isAsc ? "true" : "false";
                    ViewBag.Search = Search;

                    if (Request.IsAjaxRequest() || string.Equals(Request.QueryString["isAjax"], "true", StringComparison.OrdinalIgnoreCase))
                    {
                        return Json(new
                        {
                            success = true,
                            data = result.Select(x => new
                            {
                                x.Id,
                                x.CategoryCode,
                                x.CategoryName,
                                x.DefaultDepreciationRate,
                                x.DefaultLifeMonths,
                                x.DepreciationMethod,
                                x.Notes
                            })
                        }, JsonRequestBehavior.AllowGet);
                    }
                    return View(result);
                }
            }
            catch (Exception ex)
            {
                if (Request.IsAjaxRequest() || string.Equals(Request.QueryString["isAjax"], "true", StringComparison.OrdinalIgnoreCase))
                {
                    return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
                }
                throw;
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetNextCategoryCode()
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    AssetsBusiness assetsBusiness = new AssetsBusiness(uow);
                    var nextCode = await assetsBusiness.GetNextAssetCategoryCodeAsync();
                    return Json(new { success = true, code = nextCode }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> AssetCategoriesForm(string Id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                AssetCategoryDTO model = new AssetCategoryDTO();
                if (!string.IsNullOrEmpty(Id))
                {
                    AssetsBusiness assetsBusiness = new AssetsBusiness(uow);
                    model = await assetsBusiness.GetCategoryByIdAsync(Id);
                }
                else
                {
                    var codes = uow.db.AssetCategories.Where(x => x.SysK == uow.SysK && x.IsDeleted != true).Select(x => x.CategoryCode).ToList();

                    int nextNum = 1;
                    foreach (var code in codes)
                    {
                        if (!string.IsNullOrEmpty(code))
                        {
                            var match = System.Text.RegularExpressions.Regex.Match(code, @"\d+");
                            if (match.Success && int.TryParse(match.Value, out int num))
                            {
                                if (num >= nextNum) nextNum = num + 1;
                            }
                        }
                    }
                    model.CategoryCode = $"CAT-{nextNum:D2}";
                }

                return PartialView("AssetCategoriesForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveAssetCategory(AssetCategoryDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.CategoryName))
                {
                    return Json(new { success = false, message = "يرجى إدخال اسم التصنيف" });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    dto.UserId = uow.UserId;

                    if (string.IsNullOrWhiteSpace(dto.CategoryCode))
                    {
                        var codes = uow.db.AssetCategories
                            .Where(x => x.SysK == uow.SysK && x.IsDeleted != true)
                            .Select(x => x.CategoryCode)
                            .ToList();

                        int nextNum = 1;
                        foreach (var code in codes)
                        {
                            if (!string.IsNullOrEmpty(code))
                            {
                                var match = System.Text.RegularExpressions.Regex.Match(code, @"\d+");
                                if (match.Success && int.TryParse(match.Value, out int num))
                                {
                                    if (num >= nextNum) nextNum = num + 1;
                                }
                            }
                        }
                        dto.CategoryCode = $"CAT-{nextNum:D2}";
                    }

                    var business = new AssetsBusiness(uow);
                    await business.AddEditCategoryAsync(dto);

                    return Json(new
                    {
                        success = true,
                        message = string.IsNullOrEmpty(dto.Id) ? Messages.AddedSuccessfully : Messages.UpdatedSuccessfully
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteCategory(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return Json(new { success = false, message = Messages.ItemNotFound });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var business = new AssetsBusiness(uow);
                    var result = await business.DeleteCategoryAsync(id);
                    if (result)
                    {
                        return Json(new { success = true, message = Messages.DeletedSuccessfully });
                    }
                    return Json(new { success = false, message = Messages.ItemNotFound });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion


        [PermissionFilterAttribute(32)]
        [HttpGet]
        public ActionResult CalculateMonthlyDepreciationModal()
        {
            return PartialView("CalculateMonthlyDepreciationModal");
        }

        [PermissionFilterAttribute(32)]
        [HttpPost]
        public async Task<ActionResult> CalculateMonthlyDepreciationAsync(int Year, int Month)
        {
            if (Month < 1 || Month > 12 || Year < 2000 || Year > 2100)
            {
                return Json(new
                {
                    success = false,
                    message = "يرجى تحديد سنة وشهر صالحين لحساب الإهلاك"
                }, JsonRequestBehavior.AllowGet);
            }

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var assetsBusiness = new AssetsBusiness(uow);

                    int count = await assetsBusiness.CalculateMonthlyDepreciationAsync(Year, Month);

                    return Json(new
                    {
                        success = true,
                        count = count,
                        message = $"تم حساب إهلاك {count} أصل بنجاح لشهر {Month:D2}/{Year}"
                           
                    }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new
                    {
                        success = false,
                        message = "حدث خطأ أثناء حساب الإهلاك: " + ex.Message
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [PermissionFilterAttribute(32)]
        [HttpPost]
        public async Task<ActionResult> DisposeAsset(AssetDisposalDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.AssetId))
                {
                    return Json(new { success = false, message = "يرجى تحديد الأصل المراد استبعاده" });
                }

                if (dto.DisposalDate == null)
                {
                    dto.DisposalDate = DateTime.Now;
                }

                if (dto.DisposalType == 1 && dto.SaleAmount > 0 && string.IsNullOrWhiteSpace(dto.SafeId))
                {
                    return Json(new { success = false, message = "يرجى تحديد الخزينة عند بيع الأصل" });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    AssetsBusiness assetsBusiness = new AssetsBusiness(uow);
                    var result = await assetsBusiness.DisposeAssetAsync(dto);
                    if (result)
                    {
                        return Json(new { success = true, message = "تم استبعاد الأصل بنجاح" });
                    }
                    return Json(new { success = false, message = "فشلت عملية استبعاد الأصل" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(32)]
        [HttpGet]
        public async Task<ActionResult> IndexForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var assetsBusiness = new AssetsBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                AssetDTO model = new AssetDTO();
                string selectedSafeId = null;

                if (!string.IsNullOrEmpty(id))
                {
                    var assetVM = await assetsBusiness.GetById(id);
                    if (assetVM != null)
                    {
                        model = new AssetDTO
                        {
                            Id = assetVM.Id,
                            AssetCode = assetVM.AssetCode,
                            AssetName = assetVM.AssetName,
                            CategoryId = assetVM.CategoryId,
                            BranchId = assetVM.BranchId,
                            PurchaseDate = assetVM.PurchaseDate,
                            ServiceStartDate = assetVM.ServiceStartDate,
                            PurchaseCost = assetVM.PurchaseCost,
                            AdditionalCosts = assetVM.AdditionalCosts,
                            TotalCost = assetVM.TotalCost,
                            SalvageValue = assetVM.SalvageValue,
                            DepreciationRate = assetVM.DepreciationRate,
                            LifeMonths = assetVM.LifeMonths,
                            Status = assetVM.Status,
                            Notes = assetVM.Notes
                        };
                        selectedSafeId = assetVM.SafeId;
                    }
                }
                else
                {
                    model.AssetCode = await assetsBusiness.GetNextAssetCodeAsync();
                    model.PurchaseDate = DateTime.Now;
                    model.ServiceStartDate = DateTime.Now;
                    model.Status = 1;
                }

                var categoriesPaged = await assetsBusiness.GetAllCategoriesAsync(new PaginationDTO { Page = 1, PageSize = 1000 });
                ViewBag.Categories = new SelectList(categoriesPaged?.Data ?? new List<DropDownVM<string>>(), "Id", "Name", model.CategoryId);
                ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", model.BranchId);
                ViewBag.Safes = new SelectList(dropDownBusiness.LoadMoneySafes(), "Id", "Name", selectedSafeId);
                ViewBag.SelectedSafeId = selectedSafeId;

                return PartialView("IndexForm", model);
            }
        }

        [PermissionFilterAttribute(32)]
        [HttpGet]
        public async Task<JsonResult> GetNextAssetCode()
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var assetsBusiness = new AssetsBusiness(uow);
                    var code = await assetsBusiness.GetNextAssetCodeAsync();
                    return Json(new { success = true, code = code }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(32)]
        [HttpGet]
        public async Task<JsonResult> GetCategoryDefaults(string categoryId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(categoryId))
                {
                    return Json(new { success = false, message = "معرف التصنيف مطلوب" }, JsonRequestBehavior.AllowGet);
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var assetsBusiness = new AssetsBusiness(uow);
                    var cat = await assetsBusiness.GetCategoryByIdAsync(categoryId);
                    if (cat != null)
                    {
                        decimal rate = cat.DefaultDepreciationRate;
                        int months = cat.DefaultLifeMonths;

                        if (months > 0 && rate <= 0)
                        {
                            rate = Math.Round((12m / months) * 100m, 2);
                        }
                        else if (rate > 0 && months <= 0)
                        {
                            months = (int)Math.Round((12m / rate) * 100m);
                        }

                        return Json(new { success = true, rate = rate, months = months }, JsonRequestBehavior.AllowGet);
                    }
                    return Json(new { success = false, message = "التصنيف غير موجود" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(32)]
        [HttpGet]
        public async Task<JsonResult> GetAsset(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var assetsBusiness = new AssetsBusiness(uow);
                    var asset = await assetsBusiness.GetById(id);
                    if (asset != null)
                    {
                        return Json(new { success = true, data = asset }, JsonRequestBehavior.AllowGet);
                    }
                    return Json(new { success = false, message = "الأصل غير موجود" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(32)]
        [HttpPost]
        public async Task<JsonResult> SaveAsset(AssetDTO dto, string SafeId = null)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.AssetName))
                {
                    return Json(new { success = false, message = "يرجى إدخال اسم الأصل" });
                }

                if (string.IsNullOrWhiteSpace(dto.CategoryId))
                {
                    return Json(new { success = false, message = "يرجى اختيار تصنيف الأصل" });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var assetsBusiness = new AssetsBusiness(uow);

                    if (!string.IsNullOrWhiteSpace(SafeId))
                    {
                        dto.safes = new List<SafesDTO>
                        {
                            new SafesDTO { SafeId = SafeId, Notes = "شراء أصل ثابت" }
                        };
                    }

                    bool isEdit = !string.IsNullOrEmpty(dto.Id);
                    if (!dto.BranchId.HasValue || dto.BranchId.Value == 0)
                    {
                        dto.BranchId = uow.BranchId;
                    }
                    var result = await assetsBusiness.AddEditAssetAsync(dto, isEdit);

                    if (result)
                    {
                        return Json(new { success = true, message = isEdit ? "تم تعديل الأصل بنجاح" : "تمت إضافة الأصل بنجاح" });
                    }

                    return Json(new { success = false, message = "حدث خطأ أثناء حفظ الأصل" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(32)]
        [HttpPost]
        public async Task<JsonResult> DeleteAsset(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var assetsBusiness = new AssetsBusiness(uow);
                    var result = await assetsBusiness.DeleteAssetAsync(id);
                    if (result)
                    {
                        return Json(new { success = true, message = Messages.DeletedSuccessfully });
                    }
                    return Json(new { success = false, message = "حدث خطأ أثناء الحذف" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #region Assets Report
        [PermissionFilterAttribute(32)]
        [HttpGet]
        public async Task<ActionResult> AssetsReport(
            AssetSM sm,
            string search = "",
            SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var assetsBusiness = new AssetsBusiness(uow);

                var branchesList = dropDownBusiness.LoadBranches();
                ViewBag.Branches = new SelectList(branchesList, "Id", "Name", sm.BranchId);

                var categoriesPaged = await assetsBusiness.GetAllCategoriesAsync(new PaginationDTO { Page = 1, PageSize = 1000 });
                ViewBag.Categories = new SelectList(categoriesPaged?.Data ?? new List<DropDownVM<string>>(), "Id", "Name", sm.CategoryId);

                ViewBag.BranchId = sm.BranchId;
                ViewBag.CategoryId = sm.CategoryId;
                ViewBag.FromPurchaseDate = sm.FromPurchaseDate?.ToString("yyyy-MM-dd") ?? "";
                ViewBag.ToPurchaseDate = sm.ToPurchaseDate?.ToString("yyyy-MM-dd") ?? "";
                ViewBag.Search = search;
                ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
                ViewBag.SortDir = sortingDto?.Dir ?? true;

                return View();
            }
        }

        [PermissionFilterAttribute(32)]
        [HttpGet]
        public async Task<ActionResult> AssetsReport_Print(
            AssetSM sm,
            string search = "",
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var assetsBusiness = new AssetsBusiness(uow);

                bool isArabic = langIndex != 1;
                var data = await assetsBusiness.GetAssetsReportAsync(sm, search, sortingDto, isArabic);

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
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}