using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using OneClickData.Services;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    public class PlayStationController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Index()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var playStatyion = new PlayStatyionBusiness(uow);

                ViewBag.Rooms = await playStatyion.GetRoomsAsync(user.BranchId);
                ViewBag.AllDevices = await playStatyion.GetDevicesAsync(user.BranchId);

                return View();
            }
        }
        #region Add And Edit Rooms
        [HttpGet]
        public async Task<ActionResult> GetAllRooms()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var playStatyion = new PlayStatyionBusiness(uow);

                var model = await playStatyion.GetRoomsAsync(user.BranchId);

                return Json(model, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetAllDevice()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var playStatyion = new PlayStatyionBusiness(uow);

                var model = await playStatyion.GetDevicesAsync(user.BranchId);

                return Json(model, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> AddEditRooms(RoomDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var playStatyion = new PlayStatyionBusiness(uow);

                dto.BranchId = user.BranchId;

                if (uow.db.Rooms.Any(r => r.Name == dto.Name && r.IsDeleted != true && r.SysK == uow.SysK))
                    return Json(new { success = false, message = Messages.HallNameAlreadyExists });

                bool result = await playStatyion.AddEditRoomAsync(dto);

                var newRoom = uow.db.Rooms.FirstOrDefault(r => r.Name == dto.Name && r.BranchId == dto.BranchId && r.SysK == uow.SysK);

                return Json(new { success = result, id = newRoom?.Id });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteRooms(string RoomId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                PlayStatyionBusiness playStatyion = new PlayStatyionBusiness(uow);

                var user = User as CustomPrincipal;
                Debug.WriteLine($"Deleting room: RoomId={RoomId}, SysK={uow.SysK}, BranchId={user?.BranchId}"); 

                if (uow.db.RoomDevices.Any(r => r.RoomId == RoomId && r.IsDeleted != true && r.SysK == uow.SysK))
                    return Json(new { success = false, message = Messages.CannotDeleteHallWithDevices });

                bool result = await playStatyion.DeleteRoomAsync(RoomId);
                return Json(new
                {
                    success = result,
                    message = result ? Messages.HallDeletedSuccess : Messages.DeleteError
                });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddDevice(DeviceDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var playStatyion = new PlayStatyionBusiness(uow);

                if (uow.db.RoomDevices.Any(r => r.Name == dto.Name && r.IsDeleted != true && r.SysK == uow.SysK && r.Id != dto.Id))
                    return Json(new { success = false, message = Messages.DeviceNameAlreadyExists });

                dto.BranchId = user.BranchId;

                bool result = await playStatyion.AddEditDeviceAsync(dto);

                string deviceId = dto.Id;

                if (result && string.IsNullOrEmpty(deviceId))
                {
                    var newDevice = await uow.db.RoomDevices
                        .Where(r => r.Name == dto.Name
                                 && r.RoomId == dto.RoomId
                                 && r.BranchId == dto.BranchId
                                 && r.IsDeleted != true
                                 && r.SysK == uow.SysK)
                        .OrderByDescending(r => r.CreatedDate)
                        .FirstOrDefaultAsync();

                    deviceId = newDevice?.Id;
                }

                return Json(new { success = result, id = deviceId });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteDevice(string DeviceId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var playStatyion = new PlayStatyionBusiness(uow);

                bool result = await playStatyion.DeleteDeviceAsync(DeviceId);
                return Json(new { success = result });
            }
        }

        #endregion

        #region Start And End Devices
        public async Task<ActionResult> GetRoomDevicesViewerAsync()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var playStatyion = new PlayStatyionBusiness(uow);
                var user = User as CustomPrincipal;

                ViewBag.Rooms = await playStatyion.GetRoomsAsync(user.BranchId);
                ViewBag.ShowSearch = false;
                return View();
            }
        }

        [HttpGet]
        public async Task<ActionResult> StartEndDevices(string deviceId = null, bool IsEdit = false)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var dropDownBusiness = new DropDownBusiness(uow);
                    var user = User as CustomPrincipal;

                    var categories = dropDownBusiness.LoadCategories();
                    var menus = dropDownBusiness.LoadItemMenues();
                    var stores = dropDownBusiness.LoadStores(user.BranchId);

                    ViewBag.Categories = categories.Select(c => new CategoryDto
                    {
                        Id = c.Id.ToString(),
                        Name = c.Name
                    }).ToList();
                    ViewBag.Menus = menus.Select(m => new MenuDto
                    {
                        Id = m.Id.ToString(),
                        Name = m.Name
                    }).ToList();
                    ViewBag.Stores = stores.Select(s => new StoreDto
                    {
                        Id = s.Id.ToString(),
                        Name = s.Name
                    }).ToList();
                    var device = await uow.db.RoomDevices
                                    .FirstOrDefaultAsync(d =>
                                        d.IsDeleted != true &&
                                        d.SysK == uow.SysK &&
                                        d.Id == deviceId);

                    ViewBag.DeviceName = device?.Name;
                    ViewBag.SelectedDeviceId = deviceId;
                    ViewBag.IsEdit = IsEdit;
                    ViewBag.BillNo = (await uow.db.tbl_SaleBills.Where(s => s.SysK == uow.SysK && s.BranchId == user.BranchId && s.DeviceId != null).MaxAsync(m => (int?)m.Count) ?? 0) + 1;
                }
                return View();
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<ActionResult> Start(SaleBillDto model)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var sessionBusiness = new SessionBusiness(uow);
                var saleBillBusiness = new SaleBillBusiness(uow);

                if (string.IsNullOrEmpty(model.Id))
                {
                    model.Session_Id = await sessionBusiness.GetCurrentSessionId();
                    model.BranchId = user.BranchId;
                    model.CreatedUserId = user.UserId;
                }
                else
                {
                    var Bill = GetBillByDeviceId(model.DeviceId);
                    model.Session_Id = Bill.Session_Id;
                    model.BranchId = (int)Bill.BranchId;
                    model.CreatedUserId = Bill.CreatedUserId;
                }
                var saleBillResult = await saleBillBusiness.AddEditSaleBillAsync(model.Id ?? model.Id, uow.SysK, model);

                return Json(new
                {
                    success = true,
                    message = Messages.InvoiceSavedSuccessfully,
                });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetBillDetails(string deviceId)
        {
            try
            {
                var user = User as CustomPrincipal;
                if (user == null)
                {
                    return Json(new { success = false, message = Messages.LoginRequired });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var bill = GetBillByDeviceId(deviceId);

                    if (bill == null)
                    {
                        return Json(new { success = false, message = Messages.InvoiceNotFound });
                    }
                    var storePermission = await uow.db.tbl_stock_permissions.Where(s => s.ConstraintRowId == bill.Id && s.SysK == user.SK && s.IsDeleted != true).FirstOrDefaultAsync();

                    ViewBag.StoreId = storePermission?.store_id?.ToString() ?? "";

                    var transactions = await uow.db.tbl_sale_bill_transactions
                        .Where(d => d.sale_bill_Id == bill.Id &&
                                   d.SysK == user.SK &&
                                   d.IsDeleted != true &&
                                   d.RelatedTransactionId == null)
                        .OrderBy(d => d.No)
                        .ToListAsync();

                    var additions = await uow.db.tbl_sale_bill_transactions
                        .Where(a => a.sale_bill_Id == bill.Id &&
                                   a.SysK == user.SK &&
                                   a.IsDeleted != true &&
                                   a.RelatedTransactionId != null)
                        .ToListAsync();

                    return Json(new
                    {
                        success = true,
                        bill = new
                        {
                            bill.Count,
                            bill.Id,
                            bill.Total,
                            bill.DiscountPercent,
                            bill.DiscountValue,
                            bill.FinalValue,
                            bill.Paid,
                            bill.Is_Cash,
                            BillDate = bill.Date.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                            StoreId = storePermission.store_id.ToString()
                        },
                        transactions = transactions.Select(t => new
                        {
                            t.Id,
                            t.Product_Id,
                            t.Name,
                            t.UnitId,
                            t.Notes,
                            RowNo = t.No ?? 0,
                            Quantity = t.Quantity ?? 0,
                            UnitPrice = t.UnitPrice ?? 0,
                            RelatedTransactionId = t.RelatedTransactionId ?? ""
                        }),
                        additions = additions.Select(a => new
                        {
                            a.Id,
                            a.Product_Id,
                            a.Name,
                            Quantity = a.Quantity ?? 0,
                            UnitPrice = a.UnitPrice ?? 0,
                            RelatedRowNo = a.No ?? 0,
                            RelatedItemId = a.Id ?? "",
                            RelatedTransactionId = a.RelatedTransactionId ?? ""
                        })
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult> FinishBill(string deviceId = null)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var playStatyionBusiness = new PlayStatyionBusiness(uow);

                    var CurrentSession = uow.db.tbl_casher_sessions.FirstOrDefault(s => s.Casher_Id == user.UserId && s.IsDeleted != true && s.SysK == user.SK && s.Status == true).Id;

                    await playStatyionBusiness.FinishBillAsync(deviceId, CurrentSession);

                    return RedirectToAction(nameof(GetRoomDevicesViewerAsync));
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = Messages.ErrorLoadingPage;
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<ActionResult> GetDevicesByRoomId(string RoomId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var playStatyion = new PlayStatyionBusiness(uow);
                var user = User as CustomPrincipal;

                var _data = await playStatyion.GetRoomDevicesViewerAsync(RoomId, user.BranchId);
                return Json(new { success = true, data = _data });
            }
        }
        [HttpPost]
        public async Task<ActionResult> GetAllDevices()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var _data = await (
                            from d in uow.db.RoomDevices
                            join b in uow.db.tbl_SaleBills.Where(x =>
                                x.IsDeleted != true &&
                                x.IsDone != true &&
                                x.type == "قاعة" &&
                                x.SysK == uow.SysK)
                            on d.Id equals b.DeviceId into bills
                            from bill in bills.DefaultIfEmpty()
                            where d.BranchId == user.BranchId
                               && d.IsDeleted != true
                               && d.SysK == uow.SysK
                            orderby d.No
                            select new RoomViewerVM
                            {
                                DeviceId = d.Id,
                                DeviceName = d.Name,
                                HasActiveBill = bill != null,
                            }).ToListAsync();
                return Json(new { success = true, data = _data });
            }
        }

        [HttpGet]
        public ActionResult GetProductByCategoryId(string CatId, string searchText = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                IQueryable<tbl_product> query = uow.db.tbl_product
                   .Where(p => p.Deleted != true
                            && p.IsDeleted != true
                            && p.IsNotVisible != true
                            && p.tbl_categories.isVisable != false
                            && p.SysK == uow.SysK
                            && (string.IsNullOrEmpty(CatId) || p.Category_Id == CatId)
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

                var rawItems = query
                    .OrderBy(p => p.No)
                    .Take(2000)
                    .Select(x => new
                    {
                        x.Id,
                        x.No,
                        x.Name,
                        x.PriceList,
                        x.parent_Id,
                        ParentName = x.tbl_products_parents.Name,
                        UnitId = x.UnitId,
                    })
                    .AsNoTracking()
                    .ToList();

                var parentChoosenlst = new HashSet<string>();
                var _data = new List<object>();

                foreach (var item in rawItems)
                {
                    bool isParentItem = haveParentItemsIds.Contains(item.Id);

                    if (isParentItem && item.parent_Id != null)
                    {
                        if (parentChoosenlst.Contains(item.parent_Id))
                            continue;

                        parentChoosenlst.Add(item.parent_Id);

                        _data.Add(new
                        {
                            Id = item.parent_Id,
                            item.No,
                            RealId = item.Id,
                            Name = item.ParentName,
                            Price = (decimal?)null,
                            IsParent = true,
                            item.UnitId,
                            HasAdditions = uow.db.ProductAdditions.Any(p => p.IsDeleted != true && p.SysK == uow.SysK && p.ProductId == item.Id)
                        });
                    }
                    else if (!isParentItem)
                    {
                        _data.Add(new
                        {
                            item.Id,
                            item.No,
                            item.Name,
                            Price = item.PriceList,
                            IsParent = false,
                            item.UnitId,
                            HasAdditions = uow.db.ProductAdditions.Any(p => p.IsDeleted != true && p.SysK == uow.SysK && p.ProductId == item.Id)
                        });
                    }
                }
                return Json(new { success = true, data = _data }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetUnitsByProductId(string ProductId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                var _data = await dropDownBusiness.GetItemUnitsWithPriceAsync(null, ProductId);
                return Json(new { success = true, data = _data }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetProductSizes(string ParentId)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sizes = await uow.db.tbl_product
                        .Where(p => p.parent_Id == ParentId
                                    && p.IsDeleted != true
                                    && p.Deleted != true
                                    && p.SysK == uow.SysK)
                        .Select(x => new
                        {
                            x.Id,
                            x.No,
                            x.Name,
                            Price = x.PriceList,
                            x.UnitId,
                            HasAdditions = uow.db.ProductAdditions.Any(a => a.IsDeleted != true && a.ProductId == x.Id)
                        })
                        .OrderBy(x => x.Name)
                        .AsNoTracking()
                        .ToListAsync();

                    return Json(new { success = true, data = sizes }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, data = new List<object>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetAdditionByProductId(string ProductId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var productBusiness = new ProductBusiness(uow);

                var _data = await productBusiness.GetProductAdditions(ProductId);
                return Json(new { success = true, data = _data }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult CalcTimer(string DeviceId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var bill = GetBillByDeviceId(DeviceId);
                int hours = 0, minutes = 0, secounds = 0;

                if (bill != null)
                {
                    TimeSpan duration = DateTime.Now - bill.Date;
                    hours = duration.Hours;
                    minutes = duration.Minutes;
                    secounds = duration.Seconds;
                }

                return Json(new
                {
                    success = true,
                    hours = hours,
                    minutes = minutes,
                    seconds = secounds
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult> SetPersonCount(string DeviceId, int Count)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var playStatyionBusiness = new PlayStatyionBusiness(uow);

                var bill = GetBillByDeviceId(DeviceId);

                var reslt = await playStatyionBusiness.UpdateBillPersonsCountAsync(bill.Id, Count);

                return Json(new
                {
                    success = reslt == true ? true : false,
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult> ChangeBillDeviceAsync(string OldDeviceId, string NewDeviceId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var playStatyionBusiness = new PlayStatyionBusiness(uow);
                var bill = GetBillByDeviceId(OldDeviceId);
                var reslt = await playStatyionBusiness.ChangeBillDeviceAsync(bill.Id, NewDeviceId);
                return Json(new
                {
                    success = reslt == true ? true : false,
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult> Print(string DeviceId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var playStatyionBusiness = new PlayStatyionBusiness(uow);
                var reportFunctions = new ReportFunctions(uow);

                var bill = GetBillByDeviceId(DeviceId);

                tbl_SaleBills reslt = await playStatyionBusiness.SetBillPrintedAsync(bill.Id);

                ReportDTO data = await reportFunctions.PrintSaleBillReport(bill.Id);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK,
                                        data.Pairs);

                return Json(new
                {
                    success = true,
                    url = path
                });
            }
        }
        #endregion

        public tbl_SaleBills GetBillByDeviceId(string DeviceId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                return uow.db.tbl_SaleBills.FirstOrDefault(s => s.IsDeleted != true && s.IsDone != true && s.DeviceId == DeviceId && s.type == "قاعة" && s.SysK == uow.SysK && s.BranchId == user.BranchId);
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }

    public class CartItem
    {
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
        public string Notes { get; set; }
    }
    public class StartEndDevicesViewModel
    {
        public bool IsEdit { get; set; }
        public string SelectedDeviceId { get; set; }
        public string DeviceName { get; set; }
        public int DeviceNo { get; set; }

        // بيانات الفاتورة
        public string BillId { get; set; }
        public string BillDate { get; set; }
        public decimal BillTotal { get; set; }
        public decimal BillDiscountPercent { get; set; }
        public decimal BillDiscountValue { get; set; }
        public decimal BillFinalValue { get; set; }
        public decimal BillPaid { get; set; }
        public bool BillIsCash { get; set; }
        public string StoreId { get; set; }

        // القوائم
        public List<CategoryDto> Categories { get; set; }
        public List<MenuDto> Menus { get; set; }
        public List<StoreDto> Stores { get; set; }

        // تفاصيل الفاتورة (في حالة التعديل)
        public List<TransactionDto> Transactions { get; set; }
        public List<AdditionDto> Additions { get; set; }
    }
    public class CategoryDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class MenuDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class StoreDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class TransactionDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string name { get; set; }
        public string UnitId { get; set; }
        public string notes { get; set; }
        public int RowNo { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string RelatedTransactionId { get; set; }
    }
    public class AdditionDto
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string name { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int RelatedRowNo { get; set; }
        public string RelatedTransactionId { get; set; }
        public string RelatedItemId { get; set; }
    }
}