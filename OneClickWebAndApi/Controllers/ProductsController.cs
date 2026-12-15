using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData.Models;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using OneClickWebApi.Data.ImportantFunctions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Xml.Linq;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize] 
    public class ProductsController : Controller
    {
        private string CS = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();
        private static Random random = new Random();

        [PermissionFilterAttribute(64)]
        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1, string search = "", string categoryId = null, bool? isMultiSize = null, bool IsCalculateItemCost = false, SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var _productBusiness = new ProductBusiness(uow);
                var result = await _productBusiness.GetAllAsync(dto, categoryId, isMultiSize, IsCalculateItemCost, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<ProductsVM>() }, JsonRequestBehavior.AllowGet);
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

                return View(result);
            }
        }

        [HttpGet]
        public ActionResult EditArrange(string RowId, int NewArrange)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {

                var result = uow.db.tbl_product.FirstOrDefault(p => p.Id == RowId && p.SysK == uow.SysK && p.IsDeleted != true);

                result.No = NewArrange;
                uow.db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = Messages.OrderUpdatedSuccessfully,
                    newValue = NewArrange
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(66)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var productBusiness = new ProductBusiness(uow);

                    bool result = await productBusiness.DeleteProductAsync(id);

                    if (result)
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

        [PermissionFilterAttribute(65)]
        [HttpGet]
        public async Task<ActionResult> ProductForm(string id = null, bool isModal = false)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var productBusiness = new ProductBusiness(uow);
                var model = new ProductDetailsVM();

                ViewBag.IsModal = isModal; // <-- Store parameter in ViewBag
                ViewBag.Categories = dropDownBusiness.LoadCategories();
                ViewBag.Units = dropDownBusiness.LoadAllUnitsAsync();
                int? maxNo = uow.db.tbl_product
                            .Where(p => p.Deleted != true && p.IsAddition != true)
                            .Select(p => p.No).DefaultIfEmpty(0).Max();
                ViewBag.No = maxNo + 1;
                ViewBag.Stores = dropDownBusiness.LoadStores();
                ViewBag.Additions = dropDownBusiness.LoadAdditions();
                ViewBag.Component = dropDownBusiness.LoadComponents();
                if (string.IsNullOrEmpty(id))
                {
                    // Must return PartialView, NOT View()
                    return PartialView("ProductForm", model);
                }
                else
                {
                    try
                    {
                        model = await productBusiness.GetProductByIdAsync(id);
                        ViewBag.No = model.No;
                        if (model == null)
                        {
                            TempData["ErrorMessage"] = Messages.ItemNotFoundOrDeleted;
                            return RedirectToAction("Index");
                        }

                        return PartialView("ProductForm", model);
                    }
                    catch (Exception)
                    {
                        TempData["ErrorMessage"] = Messages.ItemNotFoundOrDeleted;
                        return RedirectToAction("Index");
                    }
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveProduct(ProductDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var productBusiness = new ProductBusiness(uow);
                    if (string.IsNullOrWhiteSpace(dto.Id))
                    {
                        var result = await productBusiness.AddEditProductWithTransactionAsync(dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        var result = await productBusiness.AddEditProductWithTransactionAsync(dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public ActionResult GetMltiSizeProduct()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.Categories = dropDownBusiness.LoadCategories();
                ViewBag.Units = dropDownBusiness.LoadAllUnitsAsync();
                ViewBag.Sizes = dropDownBusiness.LoadAllSizes();

                return PartialView("_AddMltiSizeProduct");
            }
        }

        [PermissionFilterAttribute(65)]
        [HttpPost]
        public async Task<JsonResult> AddMltiSizeProduct(ProductParentDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var productBusiness = new ProductMultiSizeBusiness(uow);

                    await productBusiness.AddEditParentWithTransactionAsync(dto);
                }

                return Json(new { success = true, message = Messages.ProductSavedSuccessfully });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = Messages.ErrorOccurred + ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult> GetUnitByComponentId(string ComponentId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var data = await dropDownBusiness.GetComponentUnitsAsync(null, ComponentId);
                return Json(new { data = data });
            }
        }

        public ActionResult PriceItemForm()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllCatergory = dropDownBusiness.LoadCategories();

                return PartialView("PriceItems");
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetCountProductByCategoryId(string CategoryId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var count = await uow.db.tbl_product.Where(p => p.IsDeleted !=true && p.SysK == uow.SysK && p.Category_Id == CategoryId).CountAsync();

                return Json(new { data = count }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> SavePriceItem(PriceItemModel model)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ProductBusiness productBusiness = new ProductBusiness(uow); 
                try
                {
                    if (model == null)
                        return Json(new { success = false, message = Messages.InvalidData });

                    if (model.SalePercent == 0 && model.SaleValue == 0)
                        return Json(new { success = false, message = Messages.PercentageOrValueRequired });

                    bool result = false;

                    if (model.IsCategory ?? false)
                    {
                        if (model.ProductCount <= 0)
                            return Json(new { success = false, message = Messages.NoProductsInCategory });

                        result = await productBusiness.UpdatePricesByCategoryAsync(model.CatId, model.SalePercent, model.SaleValue);
                    }
                    else 
                    {
                        if (model.BiilNo == null)
                            return Json(new { success = false, message = Messages.InvalidInvoiceNumber });

                        var bill = uow.db.tbl_purchase_bills.Any(p => p.No == model.BiilNo && p.IsDeleted != true && p.Is_Refund != true && p.SysK == uow.SysK);

                        if (!bill)
                            return Json(new { success = false, message = Messages.InvoiceNotFound });

                        result = await productBusiness.UpdatePricesByBillAsync(model.BiilNo ?? 0, model.SalePercent, model.SaleValue);
                    }
                    return Json(new { success = result, message = Messages.CategoryPricesUpdatedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.ErrorProcessingRequest,
                        error = ex.Message 
                    });
                }
            }
        }

        //[HttpGet]
        //public async Task<ActionResult> SearchOffers(int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var offerBusiness = new OfferBusiness(uow);

        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search
        //        };

        //        var models = await offerBusiness.GetAllAsync(dto);
        //        return Json(new
        //        {
        //            success = true,
        //            data = models.Data,
        //            totalCount = models.TotalCounts, 
        //            page = models.PageNumber,
        //            pageSize = models.PageSize,
        //            totalPages = models.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [PermissionFilterAttribute(64)]
        [HttpGet]
        public async Task<ActionResult> OffersForm(int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var offerBusiness = new OfferBusiness(uow);

                PaginationDTO DTO = new PaginationDTO()
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var models = await offerBusiness.GetAllAsync(DTO, sortingDto);

                if (models == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<ProductOfferVM>() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("OffersForm");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = models.Data,
                        totalCount = models.TotalCounts,
                        page = models.PageNumber,
                        pageSize = models.PageSize,
                        totalPages = models.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(models);
            }
        }

        public async Task<ActionResult> AddEditProductOffersForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var model = new AddEditOffersModel();

                var DefaultCatId = uow.db.tbl_Company.FirstOrDefault(c => c.IsDeleted != true && c.SysK == uow.SysK).DefaultCategoryId;

                var items = new List<Item>();
                items.AddRange(await uow.db.tbl_categories.Where(p => p.SysK == uow.SysK && p.IsDeleted != true && p.Id != DefaultCatId).OrderBy(x => x.category_no).Select(x =>
                         new Item
                         {
                             Id = x.Id,
                             Text = x.category_name
                         }).ToListAsync());

                if (!string.IsNullOrEmpty(id))
                {

                    var offer = await uow.db.tbl_product.FirstOrDefaultAsync(p => p.Id == id && p.SysK == uow.SysK);

                    model.ProductId = offer.Id;
                    model.Name = offer.Name;
                    model.Price = offer.PriceList;
                    model.No = offer.No;


                    List<string> catIds = offer.IfOfferSupportedCats.Split(',').ToList();

                    for (int i = 0; i < items.Count; i++)
                    {
                        Item item = items[i] as Item;
                        if (item != null && catIds.Contains(item.Id))
                        {
                            items[i].IsChecked = true;
                        }
                        else
                        {
                            items[i].IsChecked = false;
                        }
                    }
                }
                ViewBag.No = (await uow.db.tbl_product.Where(p => p.Deleted != null && p.TypeId == 2 && p.SysK == uow.SysK).MaxAsync(x => (int?)x.No)??0) + 1;
                ViewBag.AllCategory = items;
                return PartialView("AddEdirOfferProduct", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteOffers(string ProductOfferId)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var OfferBusiness = new OfferBusiness(uow);
                    var result = await OfferBusiness.DeleteOfferAsync(ProductOfferId);
                    return Json(new
                    {
                        success = true,
                        message = Messages.DeletedSuccessfully
                    });

                    //var offer = await uow.db.tbl_product.FirstOrDefaultAsync(p => p.Id == ProductOfferId);
                    //if (offer != null)
                    //{
                    //    offer.Deleted = true;
                    //    offer.LastModifiedDate = DateTime.Now;
                    //    var serverChange = new ServerChangeDTO
                    //    {
                    //        connectionStr = uow.CS,
                    //        action = ServerChanges.ServerAction.Update,
                    //        tableName = "tbl_product",
                    //        machineId = uow.MachineId,
                    //        synchronization = uow.sync,
                    //        pos = uow.pos,
                    //        SysK = uow.SysK,
                    //        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", offer.Id) }

                    //    };
                    //    uow.db.SaveChanges();
                    //    ServerChanges.SaveServerChanges(serverChange);
                    //}
                    //return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveOffer(List<Item> items, AddEditOffersModel model)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var company = await uow.db.tbl_Company.FirstOrDefaultAsync(c => c.IsDeleted != true && c.SysK == uow.SysK);

                    if (company == null)
                    {
                        return Json(new { success = false, message = Messages.CompanyDataNotFound });
                    }

                    var DefaultCatId = company.DefaultCategoryId;

                    if (DefaultCatId == null || string.IsNullOrEmpty(DefaultCatId.ToString()))
                    {
                        return Json(new { success = false, message = Messages.SelectOffersSectionFirst });
                    }
                 
                    // تجميع الأقسام المختارة
                    string CatList = "";
                    if (items != null && items.Any())
                    {
                        foreach (var checkedItem in items)
                        {
                            if (checkedItem.IsChecked == true)
                            {
                                CatList += checkedItem.Id + ",";
                            }
                        }
                        CatList = CatList.TrimEnd(',');
                    }
              
                    // التحقق من وجود المنتج (تعديل) أم إضافة جديدة
                    tbl_product item;
                    ServerChangeDTO serverChange;

                    if (!string.IsNullOrEmpty(model.ProductId))
                    {
                        // تعديل منتج موجود
                        item = await uow.db.tbl_product.FirstOrDefaultAsync(p => p.Id == model.ProductId && p.SysK == uow.SysK);

                        if (item == null)
                        {
                            return Json(new { success = false, message = Messages.ItemNotFound });
                        }

                        // تحديث البيانات
                        item.No = model.No;
                        item.Name = model.Name;
                        item.PriceList = model.Price ?? 0;
                        item.IfOfferSupportedCats = CatList;
                        item.arrange = model.No;
                        serverChange = new ServerChangeDTO
                        {
                            connectionStr = uow.CS,
                            action = ServerChanges.ServerAction.Update,
                            tableName = "tbl_product",
                            machineId = uow.MachineId,
                            synchronization = uow.sync,
                            pos = uow.pos,
                            SysK = uow.SysK,
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) }

                        };

                    }
                    else
                    {
                        // إضافة منتج جديد
                        item = new tbl_product()
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = uow.SysK,
                            No = model.No,
                            Name = model.Name,
                            PriceList = model.Price ?? 0,
                            Barcode = RandomString(10),
                            Deleted = false,
                            Category_Id = DefaultCatId.ToString(),
                            TypeId = 2,
                            StockTypeIndex = 2,
                            IsAddition = false,
                            arrange = model.No,
                            OpenBalance = 0,
                            UnitId = "1",
                            IfOfferSupportedCats = CatList
                        };
                        uow.db.tbl_product.Add(item);
                        serverChange = new ServerChangeDTO
                        {
                            connectionStr = uow.CS,
                            action = ServerChanges.ServerAction.Insert,
                            tableName = "tbl_product",
                            machineId = uow.MachineId,
                            synchronization = uow.sync,
                            pos = uow.pos,
                            SysK = uow.SysK,
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) }

                        };


                    }
                    await uow.db.SaveChangesAsync();
                    ServerChanges.SaveServerChanges(serverChange);

                    if (string.IsNullOrEmpty(model.ProductId))
                    return Json(new { success = true, message = Messages.AddedSuccessfully });

                    else
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = Messages.ErrorOccurred + ex.Message });
            }
        }

        private async Task<string> GetCategoryNames(string catIds)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                if (string.IsNullOrEmpty(catIds)) return "";

                var ids = catIds.Split(',').ToList();
                var names = await uow.db.tbl_categories.Where(c => ids.Contains(c.Id) && c.SysK == uow.SysK).Select(c => c.category_name).ToListAsync();

                return string.Join(" , ", names);
            }
                
        }
        #region Products Report
        [PermissionFilterAttribute(64)]
        [HttpGet]
        public ActionResult ProductsReport(
            string search = "",
            string categoryId = null,
            bool? isMultiSize = null,
            bool IsCalculateItemCost = false,
            SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var allCategories = dropDownBusiness.LoadCategories();

                ViewBag.Categories = new SelectList(allCategories, "Id", "Name", categoryId);
                ViewBag.CategoryId = categoryId;
                ViewBag.IsMultiSize = isMultiSize.HasValue ? isMultiSize.Value.ToString().ToLower() : "";
                ViewBag.IsCalculateItemCost = IsCalculateItemCost;
                ViewBag.Search = search;
                ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
                ViewBag.SortDir = sortingDto?.Dir ?? true;

                return View();
            }
        }

        [PermissionFilterAttribute(64)]
        [HttpGet]
        public async Task<ActionResult> ProductsReport_Print(
            string search = "",
            string categoryId = null,
            bool? isMultiSize = null,
            bool IsCalculateItemCost = false,
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var productBusiness = new ProductBusiness(uow);

                bool isArabic = langIndex != 1;
                var data = await productBusiness.GetProductsReportAsync(
                    search,
                    categoryId,
                    isMultiSize,
                    IsCalculateItemCost,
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
        #endregion
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

        public static string RandomString(int length)
        {
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
    public class PriceItemModel
    {
        public bool? IsCategory { get; set; }
        public string CatId { get; set; }
        public int? ProductCount { get; set; }
        public int? BiilNo { get; set; }
        public decimal? SalePercent { get; set; }
        public decimal? SaleValue { get; set; }
    }
    public class OffersModel {
        public string ProductId { get; set; }
        public int? No { get; set; }
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public string CategoryName { get; set; }
    }
    public class AddEditOffersModel
    {
        public string ProductId { get; set; }
        public int? No { get; set; }
        public string Name { get; set; }
        public decimal? Price { get; set; }
    }
    public class Item
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public bool? IsChecked { get; set; }
    }
}