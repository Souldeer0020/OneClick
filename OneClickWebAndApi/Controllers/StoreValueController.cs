using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Data.ImportantFunctions;
using OneClickWebAndApi.Helpers;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class StoreValueController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(StoreValueSM sm, string productName = "", string type = "", int pageIndex = 1, string search = "")
        {
    
            using (var uow = UnitOfWorkHelper.Create(this))
            {
           
               
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                sm.Type = 3;
                var inventoryBusiness = new InventoryBusiness(uow);
                var result = await inventoryBusiness.GetStoreValue(dto, sm);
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
        public async Task<ActionResult> GetStoresByBranch(int? branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var hasUseAllBranchesPermission =
                    user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);

                if (!hasUseAllBranchesPermission)
                {
                    branchId = uow.BranchId;
                }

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

        // GET: StoreValue
        [HttpGet]
        [PermissionFilterAttribute(24)]
        public async Task<ActionResult> Index(StoreValueSM sm, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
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

                sm.Type = 3;

                var allStores = dropDownBusiness.LoadStores(sm.BranchId).ToList();

                if (string.IsNullOrEmpty(sm.StoreId) ||
                    sm.StoreId == "0" ||
                    !allStores.Any(s => s.Id.ToString() == sm.StoreId))
                {
                    sm.StoreId = allStores.FirstOrDefault()?.Id.ToString();
                }

                ViewBag.GetAllStores = new SelectList(allStores, "Id", "Name", sm.StoreId);
                ViewBag.StoreId = sm.StoreId;
                ViewBag.DateFrom = sm.BeforeDate;
                ViewBag.Type = sm.Type; 
                var dto = new PaginationDTO
                {
                    Search = search?.Trim()
                };

                var inventoryBusiness = new InventoryBusiness(uow);
                dto.Page = 1;
                dto.PageSize = 1000000;
                var result = await inventoryBusiness.GetStoreValue(dto, sm);

                return View(result);
            }
        }
        [HttpGet]
        [PermissionFilterAttribute(24)]
        public async Task<ActionResult> StoreValueReportView(StoreValueSM sm, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var selectedBranchId = hasUseAllBranchesPermission
                    ? (sm.BranchId ?? uow.BranchId)
                    : uow.BranchId;

                ViewBag.Branches = hasUseAllBranchesPermission
                    ? new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId)
                    : new SelectList(dropDownBusiness.LoadBranches(uow.BranchId), "Id", "Name", uow.BranchId);

                var allStores = dropDownBusiness.LoadStores(selectedBranchId).ToList();
                ViewBag.GetAllStores = new SelectList(allStores, "Id", "Name", sm.StoreId);

                ViewBag.BranchId = selectedBranchId;
                ViewBag.StoreId = sm.StoreId;
                ViewBag.DateFrom = (sm.BeforeDate ?? DateTime.Now).ToString("yyyy-MM-ddTHH:mm");
                ViewBag.Type = (sm.Type == 1 || sm.Type == 2) ? sm.Type : 1;
                ViewBag.Search = search;

                return View();
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(24)]
        public async Task<ActionResult> StoreValueReport_Print(StoreValueSM sm, string search = "", int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var reportsBusiness = new ReportsBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                if (!hasUseAllBranchesPermission)
                    sm.BranchId = uow.BranchId;

                bool isArabic = langIndex != 1;
                var data = await reportsBusiness.GetStoreValueReportAsync(sm, search, isArabic);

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