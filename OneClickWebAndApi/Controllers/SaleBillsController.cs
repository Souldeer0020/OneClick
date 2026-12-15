using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Extension;
using Microsoft.Ajax.Utilities;
using OneClickBusiness;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Permissions;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Migrations;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class SaleBillsController : Controller
    {
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var saleBill = new BillBusiness(uow);
                    await saleBill.DeleteSaleBillAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(91)]
        [HttpGet]
        public async Task<ActionResult> SearchDeletedOrders(int pageIndex = 1, string search = "", int? BranchId = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286);

                if (!hasUseAllBranchesPermission)
                {
                    BranchId = uow.BranchId;
                }

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var billBusiness = new BillBusiness(uow);
                var result = await billBusiness.GetDeletedOrdersAsync(dto, BranchId);

                return Json(new
                {
                    success = true,
                    data = result.Data.Select(x => new
                    {
                        x.BillId,
                        x.No,
                        Date = $"{x.Date} {x.Time}",
                        x.ClientPhone,
                        x.ClientName,
                        x.CashierName,
                        x.DeliveryManName,
                        x.CaptainName,
                        x.BillType,
                        x.Type,
                        x.Total,
                        x.DiscountPercent,
                        x.DiscountValue,
                        x.TotalAfterDiscount,
                        x.Service,
                        x.TotalAfterService,
                        x.TaxPercent,
                        x.TaxValue,
                        x.TotalAfterTax,
                        x.ChargingCost,
                        x.FinalValue,
                        x.Paid,
                        x.Rest,
                        x.RestPaid,
                        DeletedDate = DateTime.TryParse(x.DeletedDate, out var deletedDate)
                            ? deletedDate.ToString("yyyy/MM/dd hh:mm tt")
                            : x.DeletedDate,
                        x.LastUserDeletedBill
                    }),
                    summary = result.Summary,
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(3)]
        [HttpGet]
        public async Task<JsonResult> GetTwoDaysBills(int pageIndex = 1, int? branchId = null)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var permissionBusiness = new PermissionBusiness(uow);
                    var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                    var currentBranchId = uow.BranchId;

                    var billBusiness = new BillBusiness(uow);

                    DateTime from = DateTime.Now.Date.AddDays(-2);
                    DateTime to = DateTime.Now.Date.AddDays(1).AddSeconds(-1);

                    var dto = new PaginationDTO
                    {
                        Page = pageIndex,
                        PageSize = 50
                    };

                    var sm = new SaleBillsSM
                    {
                        FromDate = from,
                        ToDate = to,
                        BranchId = (!hasUseAllBranchesPermission || branchId == null) ? currentBranchId : branchId
                    };

                    var result = await billBusiness.GetSaleBillsAsync(dto, sm);

                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.BillId,
                            x.No,
                            Date = !string.IsNullOrWhiteSpace(x.Date) && !string.IsNullOrWhiteSpace(x.Time)
                                ? (
                                    DateTime.TryParse(x.Date + " " + x.Time, out var dt)
                                        ? dt.ToString("dd/MM/yyyy hh:mm tt")
                                        : x.Date
                                  )
                                : x.Date ?? "",
                            x.Time,
                            x.ClientPhone,
                            x.ClientName,
                            x.ClientAddress,
                            x.CasherName,
                            x.DeliveryManName,
                            x.TableNo,
                            x.TimeDuration,
                            x.CaptainName,
                            x.Type,
                            x.BillType,
                            x.Total,
                            x.DiscountPercent,
                            x.DiscountValue,
                            x.TotalAfterDiscount,
                            x.Service,
                            x.TotalAfterService,
                            x.TaxPercent,
                            x.TaxValue,
                            x.TotalAfterTax,
                            x.ChargingCost,
                            x.FinalValue,
                            x.CashPaid,
                            x.VisaPaid,
                            x.BillRest,
                            x.BillPaid,
                            SafeNames = x.SafeNames ?? "الدرج"
                        }),
                        summary = new
                        {
                            TotalFinal = result.Summary?.TotalFinal,
                            TotalPaidCash = result.Summary?.TotalPaidCash,
                            TotalPaidVisa = result.Summary?.TotalPaidVisa,
                            TotalPaid = result.Summary?.TotalPaid,
                            TotalService = result.Summary?.TotalService,
                            TotalDisValue = result.Summary?.TotalDisValue,
                            TotalTaxValue = result.Summary?.TotalTaxValue,
                            TotalChargingCost = result.Summary?.TotalChargingCost,
                            SalaCaptinCount = result.Summary?.SalaCaptinCount,
                            DeliveryCount = result.Summary?.DeliveryCount,
                            TakeAwayCount = result.Summary?.TakeAwayCount
                        },
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    data = new List<object>(),
                    summary = (object)null,
                    totalCount = 0,
                    page = 1,
                    totalPages = 1
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(3)]
        [HttpGet]
        public async Task<JsonResult> GetDeliveryBills(int pageIndex = 1, int? branchId = null)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var permissionBusiness = new PermissionBusiness(uow);
                    var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                    var currentBranchId = uow.BranchId;

                    var billBusiness = new BillBusiness(uow);

                    DateTime yesterday = DateTime.Now.AddDays(-1).Date;
                    DateTime from = yesterday;
                    DateTime to = yesterday.AddDays(1).AddSeconds(-1);

                    var dto = new PaginationDTO
                    {
                        Page = pageIndex,
                        PageSize = 50
                    };

                    var sm = new SaleBillsSM
                    {
                        FromDate = from,
                        ToDate = to,
                        OrderTypeId = 1,
                        BranchId = (!hasUseAllBranchesPermission || branchId == null) ? currentBranchId : branchId
                    };

                    var result = await billBusiness.GetSaleBillsAsync(dto, sm);

                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.BillId,
                            x.No,
                            Date = !string.IsNullOrWhiteSpace(x.Date) && !string.IsNullOrWhiteSpace(x.Time)
                                ? (
                                    DateTime.TryParse(x.Date + " " + x.Time, out var dt)
                                        ? dt.ToString("dd/MM/yyyy hh:mm tt")
                                        : x.Date
                                  )
                                : x.Date ?? "",
                            x.Time,
                            x.ClientPhone,
                            x.ClientName,
                            x.ClientAddress,
                            x.CasherName,
                            x.DeliveryManName,
                            x.TableNo,
                            x.TimeDuration,
                            x.CaptainName,
                            x.Type,
                            x.BillType,
                            x.Total,
                            x.DiscountPercent,
                            x.DiscountValue,
                            x.TotalAfterDiscount,
                            x.Service,
                            x.TotalAfterService,
                            x.TaxPercent,
                            x.TaxValue,
                            x.TotalAfterTax,
                            x.ChargingCost,
                            x.FinalValue,
                            x.CashPaid,
                            x.VisaPaid,
                            x.BillRest,
                            x.BillPaid,
                            SafeNames = x.SafeNames ?? "الدرج"
                        }),
                        summary = new
                        {
                            TotalFinal = result.Summary?.TotalFinal,
                            TotalPaidCash = result.Summary?.TotalPaidCash,
                            TotalPaidVisa = result.Summary?.TotalPaidVisa,
                            TotalPaid = result.Summary?.TotalPaid,
                            TotalService = result.Summary?.TotalService,
                            TotalDisValue = result.Summary?.TotalDisValue,
                            TotalTaxValue = result.Summary?.TotalTaxValue,
                            TotalChargingCost = result.Summary?.TotalChargingCost,
                            SalaCaptinCount = result.Summary?.SalaCaptinCount,
                            DeliveryCount = result.Summary?.DeliveryCount,
                            TakeAwayCount = result.Summary?.TakeAwayCount
                        },
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    data = new List<object>(),
                    summary = (object)null,
                    totalCount = 0,
                    page = 1,
                    totalPages = 1
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(3)]
        [HttpGet]
        public async Task<JsonResult> GetCurrentSessionBills(int pageIndex = 1, int? branchId = null)
        {
            try
            {
                var user = User as CustomPrincipal;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var billBusiness = new BillBusiness(uow);
                    var sessionBusiness = new SessionBusiness(uow);
                    var permissionBusiness = new PermissionBusiness(uow);
                    var hasPermission = await permissionBusiness.HasPermissionAsync(113);
                    if (!user.IsAdmin) 
                    {
                        if (!hasPermission)
                        {
                            return Json(new
                            {
                                success = false,
                                message = Messages.PermissionDenied,
                                data = new List<object>(),
                                summary = (object)null,
                                totalCount = 0,
                                page = 1,
                                totalPages = 1
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                    var currentBranchId = uow.BranchId;

                    var dto = new PaginationDTO
                    {
                        Page = pageIndex,
                        PageSize = 50
                    };

                    var sm = new SaleBillsSM
                    {
                        IsCurrentSession = true,
                        BranchId = (!hasUseAllBranchesPermission || branchId == null) ? currentBranchId : branchId
                    };

                    var sessionId = await sessionBusiness.GetCurrentSessionId();

                    if (string.IsNullOrWhiteSpace(sessionId))
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.ShiftMustBeOpened,
                            data = new List<object>(),
                            summary = (object)null,
                            totalCount = 0,
                            page = 1,
                            totalPages = 1
                        }, JsonRequestBehavior.AllowGet);
                    }

                    sm.SessionId = sessionId;

                    var result = await billBusiness.GetSaleBillsAsync(dto, sm);

                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.BillId,
                            x.No,
                            Date = !string.IsNullOrWhiteSpace(x.Date) && !string.IsNullOrWhiteSpace(x.Time)
                                ? (
                                    DateTime.TryParse(x.Date + " " + x.Time, out var dt)
                                        ? dt.ToString("dd/MM/yyyy hh:mm tt")
                                        : x.Date
                                  )
                                : x.Date ?? "",
                            x.Time,
                            x.ClientPhone,
                            x.ClientName,
                            x.ClientAddress,
                            x.CasherName,
                            x.DeliveryManName,
                            x.TableNo,
                            x.TimeDuration,
                            x.CaptainName,
                            x.Type,
                            x.BillType,
                            x.Total,
                            x.DiscountPercent,
                            x.DiscountValue,
                            x.TotalAfterDiscount,
                            x.Service,
                            x.TotalAfterService,
                            x.TaxPercent,
                            x.TaxValue,
                            x.TotalAfterTax,
                            x.ChargingCost,
                            x.FinalValue,
                            x.CashPaid,
                            x.VisaPaid,
                            x.BillRest,
                            x.BillPaid,
                            SafeNames = x.SafeNames ?? "الدرج"
                        }),
                        summary = new
                        {
                            TotalFinal = result.Summary?.TotalFinal,
                            TotalPaidCash = result.Summary?.TotalPaidCash,
                            TotalPaidVisa = result.Summary?.TotalPaidVisa,
                            TotalPaid = result.Summary?.TotalPaid,
                            TotalService = result.Summary?.TotalService,
                            TotalDisValue = result.Summary?.TotalDisValue,
                            TotalTaxValue = result.Summary?.TotalTaxValue,
                            TotalChargingCost = result.Summary?.TotalChargingCost,
                            SalaCaptinCount = result.Summary?.SalaCaptinCount,
                            DeliveryCount = result.Summary?.DeliveryCount,
                            TakeAwayCount = result.Summary?.TakeAwayCount
                        },
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    data = new List<object>(),
                    summary = (object)null,
                    totalCount = 0,
                    page = 1,
                    totalPages = 1
                }, JsonRequestBehavior.AllowGet);
            }
        }
        
        [PermissionFilterAttribute(3)]
        [HttpGet]
        public async Task<ActionResult> Index(SaleBillsSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var billBusiness = new BillBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var allCaptains = dropDownBusiness.LoadAllCaptains();
                var deliveries = dropDownBusiness.LoadDeliveryMen();
                var allStores = dropDownBusiness.LoadStores().ToList();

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

                ViewBag.StoreId = sm.StoreId;
                ViewBag.GetAllStores = new SelectList(allStores, "Id", "Name", sm.StoreId);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                if (sm != null && sm.FromDate is null)
                {
                    var now = DateTime.Today;
                    sm.FromDate = new DateTime(now.Year, now.Month, 1);
                }

                if (sm != null && sm.ToDate is null)
                {
                    sm.ToDate = DateTime.Today.AddDays(1).AddSeconds(-1);
                }

                var result = await billBusiness.GetSaleBillsAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<SaleBillVM>(), summary = new SaleBillSummary() }, JsonRequestBehavior.AllowGet);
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
                            x.BillId,
                            x.No,
                            Date = !string.IsNullOrWhiteSpace(x.Date) && !string.IsNullOrWhiteSpace(x.Time)
                                ? (
                                    DateTime.TryParse(x.Date + " " + x.Time, out var dt)
                                        ? dt.ToString("dd/MM/yyyy hh:mm tt")
                                        : x.Date
                                  )
                                : x.Date ?? "",
                            x.Time,
                            x.ClientPhone,
                            x.ClientName,
                            x.ClientAddress,
                            x.CasherName,
                            x.DeliveryManName,
                            x.TableNo,
                            x.TimeDuration,
                            x.CaptainName,
                            x.Type,
                            x.BillType,
                            x.Total,
                            x.DiscountPercent,
                            x.DiscountValue,
                            x.TotalAfterDiscount,
                            x.Service,
                            x.TotalAfterService,
                            x.TaxPercent,
                            x.TaxValue,
                            x.TotalAfterTax,
                            x.ChargingCost,
                            x.FinalValue,
                            x.CashPaid,
                            x.VisaPaid,
                            x.BillRest,
                            x.BillPaid,
                            SafeNames = x.SafeNames ?? "الدرج"
                        }),
                        summary = new
                        {
                            TotalFinal = result.Summary?.TotalFinal,
                            TotalPaidCash = result.Summary?.TotalPaidCash,
                            TotalPaidVisa = result.Summary?.TotalPaidVisa,
                            TotalPaid = result.Summary?.TotalPaid,
                            TotalService = result.Summary?.TotalService,
                            TotalDisValue = result.Summary?.TotalDisValue,
                            TotalTaxValue = result.Summary?.TotalTaxValue,
                            TotalChargingCost = result.Summary?.TotalChargingCost,
                            SalaCaptinCount = result.Summary?.SalaCaptinCount,
                            DeliveryCount = result.Summary?.DeliveryCount,
                            TakeAwayCount = result.Summary?.TakeAwayCount
                        },
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.AllCaptains = new SelectList(allCaptains, "Id", "Name", sm.SalaCaptainId);
                ViewBag.NoFrom = sm.FromNum;
                ViewBag.NoTo = sm.ToNum;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.GetAllCasher = dropDownBusiness.LoadUsers();
                ViewBag.SelectedCashierId = sm.CasherId;
                ViewBag.SelectedClientId = sm.ClientId;
                ViewBag.SelectedCaptainId = sm.SalaCaptainId;
                ViewBag.SessionId = sm.SessionId;
                ViewBag.DeliveryId = sm.DeliveryId;
                ViewBag.AllSessions = dropDownBusiness.LoadAllSessions();
                ViewBag.AllClients = dropDownBusiness.LoadAllClients();
                ViewBag.AllDeliveries = new SelectList(deliveries, "Id", "Name");

                return View(result);
            }
        }
        [HttpGet]
        public async Task<JsonResult> SearchPhones(string term)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                if (string.IsNullOrEmpty(term) || term.Length < 2)
                    return Json(new List<object>(), JsonRequestBehavior.AllowGet); // تعديل هنا

                var clients = await uow.db.tbl_clients
                               .Where(c => c.client_phone != null
                                           && c.client_phone.Contains(term)
                                           && c.IsDeleted != true
                                           && c.Is_vendor != true)
                               .Select(c => new {
                                   c.Id,
                                   c.client_phone,
                                   c.client_name,
                                   c.client_address
                               })
                               .Distinct()
                               .Take(5)
                               .ToListAsync();

                return Json(clients, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> SearchClientsByName(string term)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                if (string.IsNullOrEmpty(term) || term.Length < 2)
                    return Json(new List<object>(), JsonRequestBehavior.AllowGet);

                var clients = await uow.db.tbl_clients
                               .Where(c => c.client_name != null
                                           && c.client_name.Contains(term)
                                           && c.IsDeleted != true
                                           && c.Is_vendor != true)
                               .Select(c => new {
                                   c.Id,
                                   c.client_phone,
                                   c.client_name,
                                   c.client_address
                               })
                               .Distinct()
                               .Take(5)
                               .ToListAsync();

                return Json(clients, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> PrintBill(string billId)
        {
            try
            {
                var user = User as CustomPrincipal;
                if (user == null)
                    return Content(Messages.AccessDenied);

                string selectedId = billId;

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    tbl_SaleBills bill = await uow.db.tbl_SaleBills.AsNoTracking().FirstOrDefaultAsync(p => p.Id == selectedId);
                    if (bill == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.InvoiceNotFoundInDatabase,
                        }, JsonRequestBehavior.AllowGet);
                    }
                    //if (string.IsNullOrEmpty(uow.db.tbl_cashier_machines.Find(user.MachineId, user.SK).Reciept_Printer_Name))
                    //{
                        return Json(new { success = true, message = "NoPrintedFound", billId = bill.Id }, JsonRequestBehavior.AllowGet);
                    //}
                    //else { await printSaleBill2(bill, null, null, null, null, false, uow); }

                   

                    //return Json(new
                    //{
                    //    success = true,
                    //    message = "",
                    //}, JsonRequestBehavior.AllowGet);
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
        [HttpGet]
        public ActionResult PrintBillPage(string billId)
        {
            var user = User as CustomPrincipal;
            if (user == null) return Content(Messages.AccessDenied);

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var saleBill = uow.db.tbl_SaleBills.Find(billId, user.SK);
                if (saleBill == null) return HttpNotFound("الفاتورة غير موجودة");

                var trans = uow.db.tbl_sale_bill_transactions.Where(s => s.IsDeleted != true && s.sale_bill_Id == saleBill.Id && s.SysK == user.SK).ToList();

                BillPrintViewModel billPrintViewModel = new BillPrintViewModel
                {
                    ClientName = saleBill.Client_Name,
                    ClientPhone = saleBill.Client_Phone,
                    BranchName = uow.db.tbl_branches.Find(saleBill.BranchId, user.SK)?.branch_name,
                    Date = saleBill.Date.ToString(),
                    Bill = saleBill,
                    Details = trans
                };

                if (saleBill.TableId != null)
                {
                    ViewBag.TableName = uow.db.tbl_Tables.Find(saleBill.TableId, user.SK).Name; 
                }

                return View("PrintBill", billPrintViewModel);
            }
        }
        [HttpGet]
        public async Task<ActionResult> PrintPurchaseBill(string billId )
        {
            try
            {
                var user = User as CustomPrincipal;

                if (user == null)
                    return Content(Messages.AccessDenied);

                var f = new Functions();

                string selectedId = billId;

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var bill = await uow.db.tbl_purchase_bills.AsNoTracking().FirstOrDefaultAsync(p => p.Id == selectedId);
                    if (bill == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.InvoiceNotFoundInDatabase,
                        }, JsonRequestBehavior.AllowGet);
                    }

                    string recieptPrinter = f.GetDataTable(
                           $"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={uow.MachineId} and SysK='{uow.SysK}'")
                           .Rows[0][0]
                           .ToString();

                    var data = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions.PrintPurchaseBillReport(bill.Id, uow);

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


        [PermissionFilterAttribute(3)]
        [HttpPost]
        public async Task<ActionResult> ChangeDelivery(string orderId, string deliveryManId, bool printAfterSave = false)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(orderId))
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.InvalidInvoiceNumber
                    });
                }

                if (string.IsNullOrWhiteSpace(deliveryManId))
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.PleaseSelectDriver
                    });
                }

                var user = User as CustomPrincipal;

                if (user == null)
                {
                    return new HttpStatusCodeResult(401);
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var billBusiness = new BillBusiness(uow);
                    var reportFunctions = new ReportFunctions(uow);

                    await billBusiness.ChangeDeliveryAsync(
                        orderId,
                        deliveryManId);

                    if (printAfterSave)
                    {
                        var order = billBusiness.GetSaleBillById(orderId);

                    }

                    return Json(new
                    {
                        success = true,
                    });
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                return Json(new
                {
                    success = false,
                    message = Messages.LoadingError
                });
            }
            catch (NotFoundException ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [PermissionFilterAttribute(3)]
        [HttpGet]
        public ActionResult GetTablesSaleBills(string hallId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var billBusiness = new BillBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.Halls = dropDownBusiness.LoadTableCategoryBranch(user.BranchId);
                ViewBag.SelectedHallId = hallId;
                var tables = dropDownBusiness.LoadAllTables(hallId);
                ViewBag.ShowSearch = false;
                return View();
            }
        }

        [PermissionFilterAttribute(3)]
        [HttpGet]
        public async Task<ActionResult> GetBillHistory(string billId)
        {
            if (string.IsNullOrWhiteSpace(billId))
                return RedirectToAction("Index");

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var billBusiness = new SaleBillBusiness(uow);
                var versions = await billBusiness.GetBillVersionsAsync(billId);
                return View(versions);
            }
        }

        [PermissionFilterAttribute(3)]
        [HttpGet]
        public async Task<ActionResult> GetBillVersionDetails(long versionId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var billBusiness = new SaleBillBusiness(uow);
                var details = await billBusiness.GetBillVersionDetailsAsync(versionId);

                if (details == null)
                    return Json(new { success = false, message = Messages.InvoiceNotFoundOrDeleted }, JsonRequestBehavior.AllowGet);

                return Json(new { success = true, data = details }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(3)]
        [HttpGet]
        public async Task<ActionResult> GetDetailsBillSales(string billId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var billBusiness = new BillBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var bills = dropDownBusiness.LoadUsers(false);

                if (string.IsNullOrEmpty(billId))
                {
                    billId = bills.First().Id;
                }

                ViewBag.ShowSearch = false;

                var result = await billBusiness.GetSaleBillsDetailsAsync(billId,true);
                return View(result);
            }
        }

        [PermissionFilterAttribute(91)]
        [HttpGet]
        public async Task<ActionResult> GetDetailsDeletedOrders(int? BranchId, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286);

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;
                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = BranchId ?? currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(),
                        "Id",
                        "Name",
                        selectedBranchId);
                    ViewBag.BranchId = selectedBranchId;
                    BranchId = selectedBranchId;
                }
                else
                {
                    BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(currentBranchId),
                        "Id",
                        "Name",
                        currentBranchId);
                    ViewBag.BranchId = currentBranchId;
                }

                var billBusiness = new BillBusiness(uow);
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await billBusiness.GetDeletedOrdersAsync(dto, BranchId, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<DeletedOrderVM>(), summary = new DeletedOrdersSummary() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("GetDetailsDeletedOrders");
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

                return View(result);
            }
        }

        [PermissionFilterAttribute(91)]
        [HttpPost]
        public async Task<ActionResult> RestoreDeletedBill(string billId)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var billBusiness = new BillBusiness(uow);

                    await billBusiness.RestoreDeletedBillAsync(billId);
                    return Json(new
                    {
                        success = true,
                        message = Messages.AddedSuccessfully 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [PermissionFilterAttribute(91)]
        [HttpPost]
        public async Task<ActionResult> PrintDeletedBill(string billId)
        {
            try
            {
                var user = User as CustomPrincipal;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var bill = await uow.db.tbl_SaleBills
                        .SingleOrDefaultAsync(p => p.Id == billId && p.SysK == user.SK);

                    if (bill == null)
                    {
                        return Json(new { success = false, message = Messages.InvoiceNotFound });
                    }

                    await printSaleBill2(
                          bill: bill,
                          userId: user.UserId,
                          machineId: user.MachineId,
                          branchEmail: null,
                          branchPointActive: null,
                          isDeleted: true,
                          uow: uow
                      );
                    
                     return Json(new
                     {
                         success = true,
                         message = Messages.PrintCommandSentSuccessfully
                     });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [PermissionFilterAttribute(1)]
        [HttpGet]
        public async Task<ActionResult> Create(bool isRefund = false)
        {
            var user = User as CustomPrincipal;

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);

                var currentSessionId = await sessionBusiness.GetCurrentSessionId();

                if (currentSessionId == null)
                {
                    TempData["ErrorMessage"] = Messages.ShiftMustBeOpened;
                    return RedirectToAction("Index", "Home");
                }

                var currentBranch = await uow.db.tbl_branches
                    .AsNoTracking().FirstOrDefaultAsync(x => x.Id == user.BranchId && x.SysK == user.SK);

                var currentMachine = await uow.db.tbl_cashier_machines
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == user.MachineId && x.SysK == user.SK && x.BranchId == user.BranchId);

                string cashSafeId = null;
                string instaSafeId = null;
                string vodafoneCashSafeId = null;

                if (currentBranch?.MustUseMoneySafeForTrx ?? false)
                {
                    cashSafeId = currentMachine?.DefaultMainSafeId?.ToString();
                    instaSafeId = currentMachine?.DefaultInstaSafeId?.ToString();
                    vodafoneCashSafeId = currentMachine?.DefaultVodafoneCashSafeId?.ToString();
                }

                var safes = dropDownBusiness.LoadMoneySafes();
                var menus = dropDownBusiness.LoadItemMenues();

                var showTakeawayClient = currentMachine?.ShowTikwayClient ?? false;

                var currentBillCount = await uow.db.tbl_SaleBills.Where(x => x.is_refund == isRefund)
                    .MaxAsync(x => (int?)x.Count) ?? 0;

                var nextBillNumber = currentBillCount + 1;

                var allComponents = await uow.db.tbl_component.AsNoTracking()
                    .Where(x => x.IsDeleted != true && x.SysK == uow.SysK)
                    .Select(x => new
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Price = x.Price,
                        UnitId = x.UnitId
                    }).ToListAsync();

                var allAdditions = await uow.db.tbl_product.AsNoTracking()
                    .Where(x =>
                        x.IsDeleted != true &&
                        x.Deleted != true &&
                        x.SysK == uow.SysK &&
                        x.IsAddition == true)
                    .Select(x => new
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Price = x.PriceList,
                        UnitId = x.UnitId
                    }).ToListAsync();

                var phones = await uow.db.tbl_clients.AsNoTracking()
                    .Where(x => x.IsDeleted != true && x.SysK == uow.SysK).Select(x => x.client_phone).ToListAsync();

                #region Setting
                ViewBag.UseMoneySafeWhileSaleing = currentBranch?.UseMoneySafeWhileSaleing ?? false;
                ViewBag.MustUseSafes = currentBranch?.MustUseMoneySafeForTrx ?? false;
                ViewBag.ShowPaymentType = currentBranch?.ShowPaymentType ?? false;
                ViewBag.ShowVisaPayment = currentBranch?.ShowVisaPayment ?? false;
                ViewBag.local = currentBranch?.Locale;
                ViewBag.IsVat = currentBranch?.ShowPriceAfterVat ?? false;
                ViewBag.ShowPaymentScreen = currentBranch?.ShowPaymentScreen ?? false;
                #endregion

                #region ViewBags

                ViewBag.CashSafe = cashSafeId;
                ViewBag.InstaSafe = instaSafeId;
                ViewBag.VodafoneCashSafe = vodafoneCashSafeId;
                ViewBag.Safes = currentBranch?.UseMoneySafeWhileSaleing ?? false ? safes : null;
                ViewBag.AllSafes = safes;
                ViewBag.MoneySaves = safes;
                ViewBag.ShowTikwayClient = showTakeawayClient;
                ViewBag.GetCurrentCount = nextBillNumber;
                ViewBag.IsRefund = isRefund;
                ViewBag.allStores = dropDownBusiness.LoadStores(uow.BranchId);
                ViewBag.allMenue = menus;
                ViewBag.AllComponent = allComponents;
                ViewBag.AllAdditions = allAdditions;
                ViewBag.allDeliveryTextArea = dropDownBusiness.LoadDeliveryAreaCosts();
                ViewBag.allSalaCaptain = dropDownBusiness.LoadAllCaptains(true);
                ViewBag.AllSala = dropDownBusiness.LoadAllHalls();
                ViewBag.AllUnits = dropDownBusiness.LoadAllUnitsAsync();
                ViewBag.AllClients = dropDownBusiness.LoadAllClients();
                ViewBag.Phones = phones;
                ViewBag.DeliveryMen = dropDownBusiness.LoadDeliveryMen(true);

                #endregion

                return View();
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create(SaleBillDto dto, bool IsRefund = false, bool IsWhatsappActive = false)
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var serverChanges = new List<ServerChangeDTO>();

                var currentBranch = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK);
                var currentUser = uow.db.tbl_users.Find(uow.UserId, uow.SysK);
                var currentMachine = uow.db.tbl_cashier_machines.Find(uow.MachineId, uow.SysK);
                
                var saleBillBusiness = new SaleBillBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);

                dto.IsDone = IsRefund ? true :  false;
                dto.IsRefund = IsRefund;

                int Max = 0;

                if (dto.Additions != null)
                {
                    Max = 0;
                    foreach (var item in dto.Additions)
                    {
                        item.RowNo = Max + 1;
                        item.AddedDate = DateTime.Now;
                        item.UnitId = "1";
                        Max++;
                    }
                }

                if (string.IsNullOrEmpty(dto.Id))
                {
                    var session = await sessionBusiness.GetCurrentSessionId();
                    if (session != null)
                        dto.Session_Id = session;

                    if (uow.BranchId != null)
                        dto.BranchId = (int)uow.BranchId;

                    if (user.UserId != null)
                        dto.User_Id = user.UserId;


                    
                }
                else 
                {
                    var bill = await uow.db.tbl_SaleBills.FirstOrDefaultAsync(s => s.Id == dto.Id && s.SysK == uow.SysK);
                    dto.Session_Id = bill.Session_Id;
                    dto.BranchId = (int)bill.BranchId;
                    dto.User_Id = bill.User_Id;
                }
                if (dto.type == 2)
                {
                    var tableId = dto.TableId;

                    var IsAvailable = uow.db.tbl_SaleBills.Any(s => s.SysK == uow.SysK && s.IsDeleted != true &&
                                                                    s.IsDone != true && s.is_refund != true && s.type == "صالة" &&
                                                                    s.TableId == tableId && (dto.Id == null || s.Id != dto.Id));

                    if (IsAvailable)
                    {
                        return Json(new
                        {
                            message = Messages.TableOccupied,
                            success = false
                        }, JsonRequestBehavior.AllowGet);
                    }

                }

                var permissionBusiness = new PermissionBusiness(uow);

                if (!user.IsAdmin)
                {
                    var permissions = await permissionBusiness.CurrentPermissionsAsync();
                    var validator = new SaleBillPermissionValidator(permissions, uow);
                    await validator.Validate(dto);
                }

                if (string.IsNullOrEmpty(dto.Client_Id) && !string.IsNullOrEmpty(dto.Client_Phone))
                {
                    ClientsBusiness clientBusiness = new ClientsBusiness(uow);


                    var Clientdto = new ClientDTO
                    {
                        Id = null,
                        Name = dto.Client_Name ?? "",
                        Phone = dto.Client_Phone,
                        Address = dto.Client_Address ?? "",
                        Notes = "",
                        OpenBalance = dto.RestPaid ?? 0,
                        BranchId = user.BranchId,
                    };
                    await clientBusiness.AddEditClientAsync(Clientdto);

                    var client = uow.db.tbl_clients.FirstOrDefault(c => c.IsDeleted != true && c.Is_Deleted != true && c.client_phone == Clientdto.Phone && c.client_name == Clientdto.Name);

                    dto.Client_Id = client.Id;
                    dto.Client_Name = client.client_name;
                    dto.Client_Phone = client.client_phone;
                }

                var result = await saleBillBusiness.AddEditSaleBillAsync(dto.Id, uow.SysK, dto, false);

                //if (IsRefund == true)
                //{
                //    ReportFunctions reportFunctions = new ReportFunctions(uow);

                //    reportFunctions.printSaleBill2(result, uow);
                //    if (dto.Id == null && user.IsAdmin == null)
                //        return Json(new
                //        {
                //            success = true
                //        }, JsonRequestBehavior.AllowGet);
                //}

                //if (IsWhatsappActive == true && dto.type == 1 && IsRefund != true)
                //{
                //    string items = string.Join("\n", dto.Transactions.Select(item => $"{Math.Round((double)item.Quantity, 3)} {item.name} * {Math.Round((double)item.UnitPrice, 2)} = {Math.Round((double)(item.UnitPrice * item.Quantity), 2)}"));
                //    string countLabel = currentBranch?.IsCountPerSession == true ? result.CountPerSession.ToString() : result.Count.ToString();
                //    string msg = $"*{currentBranch?.branch_name}*\n=====================\n🟡 حالة الأوردر : تحت التجهيز\n📄 رقم الطلب : {countLabel}\n🕓 وقت الطلب : {result.Date:yyyy/MM/dd - HH:mm:ss tt}\n=====================\n📦 الكمية    الصنف    السعر    القيمة\n{items}\n=====================\n🚚 خدمة التوصيل : {Math.Round((double)result.ChargingCost, 2)}\n💵 الاجمالي : {Math.Round((double)result.FinalValue, 2)}";

                //    if (IsWhatsappActive && result.Client_Id != null)
                //    {
                //        var Customerphone = uow.db.tbl_clients.AsNoTracking().Where(x => x.Id == result.Client_Id).Select(x => x.client_phone).FirstOrDefault();
                //        string phone = NormalizePhone(Customerphone);
                //        if (!string.IsNullOrWhiteSpace(phone))
                //        {
                //            Whatsapp_business.SendMessage(new MessageModel() { date = DateTime.Now, message = msg, number = phone, attachmentUrl = "" });
                //        }
                //    }

                //}
                 //if (currentBranch.IsKidsArea == true && IsRefund != true)
                 //   { 
                 //       var currbill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == result.Id);
                 //       if (currbill != null)
                 //       {
                 //           currbill.PersonsCount = int.TryParse(result.PersonsCount.ToString(), out int persons) && persons > 0 ? persons : 1;
                 //           currbill.KidsAreaEndDate = result.KidsAreaEndDate ;
                 //           uow.db.SaveChanges();
                 //           serverChanges.Add(new ServerChangeDTO { connectionStr = uow.CS, action = ServerAction.Update, tableName = "tbl_SaleBills", keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", currbill.Id) }, machineId = uow.MachineId, synchronization = uow.sync, pos = uow.pos, SysK = uow.SysK });
                 //       }
                 //   }

                    //if (currentMachine?.PrintKitchen == true && IsRefund != true)
                    //{
                    //    ReportFunctions reportFunctions = new ReportFunctions(uow);
                    //        reportFunctions.printBoon(result, uow); 
                    //}

                    //if (currentMachine?.Print_Usage == true && IsRefund != true && dto.type != 2)
                    //{
                    //    ReportFunctions reportFunctions = new ReportFunctions(uow);
                    //    reportFunctions.printReciveBoon(result, uow);
                    //}

                    //ReportFunctions reportFunctions1 = new ReportFunctions(uow);
                    //if (dto.type == 0 && currentMachine?.AutoFinishTakeaway == true && currentMachine?.AutoPrintTakeaway == true && IsRefund != true)
                    //{
                    //    int copies = (currentMachine.BillCopies ?? 1) > 1 ? (currentMachine.BillCopies ?? 1) : 1;
                    //    for (int i = 0; i < copies; i++) reportFunctions1.printSaleBill2(result);
                    //}

                    //if (dto.type == 2 && currentMachine?.AutoFinshSalaOreder == true && IsRefund != true)
                    //{
                    //    int copies = (currentMachine.BillCopies ?? 1) > 1 ? (currentMachine.BillCopies ?? 1) : 1;
                    //    for (int i = 0; i < copies; i++) reportFunctions1.printSaleBill2(result, uow);
                    //}

                    //if (dto.type == 1 && currentMachine?.AutoFinishDelivery == true && IsRefund != true)
                    //{
                    //    //new FrmChooseDelivery(newBill.Id, false).ShowDialog();
                    //    //var currentbill = uow.db.tbl_SaleBills.Find(newBill.Id, uow.SysK);
                    //    //updateOrdersList();

                    //    if (result?.DeliveryManId != null)
                    //    {
                    //        int copies = (Program.Machine.BillCopies ?? 1) > 1 ? (Program.Machine.BillCopies ?? 1) : 1;
                    //        for (int i = 0; i < copies; i++) ReportFunctions.printSaleBill2(newBill);
                    //    }
                    //}
                
                return Json(new
                {
                    success = true
                }, JsonRequestBehavior.AllowGet);
            }
        }
        public static string NormalizePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return "";

            phone = phone.Trim()
                         .Replace(" ", "")
                         .Replace("-", "");

            if (phone.StartsWith("+"))
                phone = phone.Substring(1);

            if (phone.StartsWith("00"))
                phone = phone.Substring(2);

            // لو الرقم بالفعل دولي
            if (phone.StartsWith("20") ||
                phone.StartsWith("966") ||
                phone.StartsWith("971") ||
                phone.StartsWith("218"))
            {
                return phone;
            }

            // مصر
            if (phone.StartsWith("01") && phone.Length == 11)
                return "20" + phone.Substring(1);

            // السعودية
            if (phone.StartsWith("05") && phone.Length == 10)
                return "966" + phone.Substring(1);

            // الإمارات
            if (phone.StartsWith("5") && phone.Length == 9)
                return "971" + phone;

            // ليبيا
            if (phone.StartsWith("09") && phone.Length == 10)
                return "218" + phone.Substring(1);

            return phone;
        }
        #region كل دي دوال تخص شاشه البيع
        [HttpGet]
        public async Task<JsonResult> GetNextClientNo()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                int nextClientNo = (await uow.db.tbl_clients.Where(c => c.SysK == uow.SysK).MaxAsync(c => (int?)c.client_no) ?? 0) + 1;
                return Json(new { success = true, clientNo = nextClientNo }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(ClientDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var clientsBusiness = new ClientsBusiness(uow);
                    dto.ClientNo = await clientsBusiness.GetClientNoAsync();
                    dto.BranchId = (int)uow.BranchId;

                    var result = await clientsBusiness.AddEditClientAsync(dto);

                    return Json(new
                    {
                        success = true,
                        message = string.IsNullOrWhiteSpace(dto.Id) ? Messages.AddedSuccessfully : Messages.UpdatedSuccessfully,
                        reloadTable = true
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetProductByCategoryId(string CategoryId = null, string searchText = null)
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
               IQueryable<tbl_product> query = uow.db.tbl_product
                    .Where(p => p.Deleted != true
                             && p.IsDeleted != true
                             && p.IsNotVisible != true
                             && p.tbl_categories.isVisable != false
                             && p.SysK == uow.SysK
                             && (string.IsNullOrEmpty(CategoryId) || p.Category_Id == CategoryId)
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
                        x.PriceList,
                        x.parent_Id,
                        ParentName = x.tbl_products_parents.Name,
                        UnitId = x.UnitId,
                        SpicyNormalPopUp = x.SpicyNormalPopUp,
                        PartsCount = x.PartsCount,
                    })
                    .AsNoTracking()
                    .ToListAsync();

                var parentChoosenlst = new HashSet<string>();
                var result = new List<object>();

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
                            item.UnitId,
                            SpicyNormalPopUp = item.SpicyNormalPopUp,
                            PartsCount = item.PartsCount,
                            isHasAddition = uow.db.ProductAdditions.Any(p => p.ProductId == item.Id && p.IsDeleted != true)
                        });
                    }
                    else if (!isParentItem)
                    {
                        result.Add(new
                        {
                            item.Id,
                            item.Name,
                            Price = item.PriceList,
                            IsParent = false,
                            item.UnitId,
                            SpicyNormalPopUp = item.SpicyNormalPopUp,
                            PartsCount = item.PartsCount,
                            isHasAddition = uow.db.ProductAdditions.Any(p => p.ProductId == item.Id && p.IsDeleted != true)
                        });
                    }
                }

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetSizesByParentId(string ParentId)
        {
            var user = User as CustomPrincipal;
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sizes = await uow.db.tbl_product
                    .Where(p => p.parent_Id == ParentId && p.Deleted != true && p.SysK == uow.SysK)
                    .OrderBy(p => p.tbl_sizes.OrderNo)
                    .Select(p => new
                    {
                        FullName = p.Name,
                        SizeName = p.tbl_sizes.SizeName ?? "بدون",
                        Price = p.PriceList,
                        Id = p.Id
                    })
                    .AsNoTracking()
                    .ToListAsync();

                return Json(sizes, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult GetTableNumberByHallId(string HallId)
        {
            try
            {
                var user = User as CustomPrincipal;

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var dropDownBusiness = new DropDownBusiness(uow);
                    var tableNumber = dropDownBusiness.LoadAllTableStatus(HallId);

                    return Json(tableNumber, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = Messages.ErrorLoadingData,
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetAllBillWithNotDone()
        {
            try
            {
                var user = User as CustomPrincipal;
                if (user == null)
                {
                    return Json(new { success = false, message = Messages.AccessDenied }, JsonRequestBehavior.AllowGet);
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    string CS = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();
                    var db = uow.db;
                    var f = new Functions(CS);

                    bool isAdmin = f.IsAdmin(user.UserId, user.SK);

                    var session = await db.tbl_casher_sessions
                        .FirstOrDefaultAsync(s =>
                            s.Casher_Id == user.UserId &&
                            s.IsDeleted != true &&
                            s.SysK == user.SK &&
                            s.Status == true
                        );

                    var sessionId = session?.Id;

                    var branch = await db.tbl_branches
                        .FirstOrDefaultAsync(b => b.Id == uow.BranchId && b.SysK == uow.SysK && b.IsDeleted != true);
                    bool salesBySession = branch?.SalesBySession ?? false;

                    string sql = @"
    SELECT
        sb.Id,
        ISNULL(sb.Count, 0) AS Count,
        ISNULL(sb.CountPerSession, 0) AS CountPerSession,
        sb.Session_Id,
        CONVERT(VARCHAR(10), sb.Date, 120) AS تاريخ,
        CONVERT(VARCHAR(5), sb.Date, 108) AS وقت,
        sb.[type] AS نوع,
        ISNULL(sb.FinalValue, 0) AS قيمة,
        ISNULL(sb.Bill_Paid, 0) AS مدفوع,
        ISNULL(sb.CashPaid, 0) AS cashpaid,
        ISNULL(sb.VisaPaid, 0) AS VisaPaid,
        ISNULL(sb.Bill_Rest, 0) AS rest,
        sc.sc_Name AS كابتن,
        ISNULL(CAST(t.No AS NVARCHAR(50)), '') AS طاولة,
        CASE WHEN t.Id IS NOT NULL THEN '(' + ISNULL(tc.Name, '') + ')' ELSE '' END AS اسم_الصافة,
        sb.Client_Name AS زبون,
        sb.Client_Phone AS محمول,
        sb.Client_Address AS عنوان,
        CASE 
            WHEN t.Id IS NOT NULL THEN CAST(t.No AS NVARCHAR(50)) + ' - ' + ISNULL(t.Name, '')
            ELSE '' 
        END AS رقم_الطاولة,
        ISNULL(u.user_name, '') AS اسم_المستخدم,
        ISNULL((DATEDIFF(MINUTE, sb.Date, GETDATE()) % 60 + 60) % 60, 0) AS MinutesElapsed,
        ISNULL(DATEDIFF(HOUR, sb.Date, GETDATE()), 0) AS HoursElapsed,
        sb.Date AS _starttime,
        sb.Printed
    FROM tbl_SaleBills sb
    LEFT JOIN tbl_Tables t ON sb.TableId = t.Id
    LEFT JOIN TablesCategories tc ON t.TableCategoryId = tc.Id
    LEFT JOIN tbl_SalaCaptain sc ON sb.SalaCaptinId = sc.Id
    LEFT JOIN tbl_users u ON sb.User_Id = u.Id
    WHERE ISNULL(sb.IsDeleted, 0) <> 1
      AND ISNULL(sb.IsDone, 0) <> 1
      AND ISNULL(sb.is_refund, 0) <> 1
      AND sb.DeviceId IS NULL
      AND sb.RoomId IS NULL
      AND (
            @SalesBySession = 0 
            OR @IsAdmin = 1
            OR sb.Session_Id = @SessionId
          )
      AND sb.SysK = @SysK
    ORDER BY sb.Count;";

                    var orders = db.Database.SqlQuery<OrderDto>(
                        sql,
                        new SqlParameter("@BranchId", uow.BranchId),
                        new SqlParameter("@SessionId", (object)sessionId ?? DBNull.Value),
                        new SqlParameter("@SalesBySession", salesBySession),
                        new SqlParameter("@IsAdmin", isAdmin),
                        new SqlParameter("@SysK", uow.SysK)
                    ).ToList();

                    var orderDict = orders.ToDictionary(o => o.Id.ToString());

                    return Json(orderDict, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = Messages.ErrorLoadingData,
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
             
        [HttpPost]
        public async Task<ActionResult> SetBillWithDone(string BillId, string DeliveryManId = null, decimal? Paid = null)
        {
            try
            {
                var user = User as CustomPrincipal;
                if (user == null)
                {
                    return Json(new { success = false, message = Messages.AccessDenied }, JsonRequestBehavior.AllowGet);
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {

                  
                    var bill = await uow.db.tbl_SaleBills.FirstOrDefaultAsync(p =>p.Id == BillId &&p.IsDeleted != true);
                    var saleBillBusiness = new SaleBillBusiness(uow);

                    
                    if (bill == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "الفاتورة غير موجودة"
                        }, JsonRequestBehavior.AllowGet);
                    }

                    await saleBillBusiness.FinishOrder(
                        BillId,
                        user.IsAdmin,
                        DeliveryManId,
                        bill.Paid
                    );
                    return Json(new { success = true }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (BadRequestException ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (NotFoundException ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = Messages.ErrorLoadingData,
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetBillById(string BillId)
        {
            var user = User as CustomPrincipal;
            if (user == null) return Json(new { success = false, message = Messages.AccessDenied }, JsonRequestBehavior.AllowGet);

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var db = uow.db;

                    if (string.IsNullOrEmpty(BillId))
                        return Json(new { success = false, message = Messages.InvoiceIdEmpty }, JsonRequestBehavior.AllowGet);

                    var bill = await db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == BillId && p.SysK == user.SK && p.IsDeleted != true);

                    if (bill == null)
                        return Json(new { success = false, message = Messages.InvoiceNotFound }, JsonRequestBehavior.AllowGet);

                    var details = await db.tbl_sale_bill_transactions
                        .Where(d => d.sale_bill_Id == bill.Id && d.SysK == user.SK && d.IsDeleted != true)
                        .Select(d => new
                        {
                            Id = d.Product_Id ?? d.ComponentId,
                            IsItem = d.RelatedTransactionId != null ? "3" : d.Product_Id != null ? "1" : "2",
                            d.No,
                            d.Name,
                            d.Quantity,
                            UnitName = d.tbl_units != null ? d.tbl_units.Name : "",
                            d.UnitId,
                            d.UnitPrice,
                            d.TotalBeforeDiscont,
                            d.TotalPrice,
                            d.Notes,
                            relatedRowNo = db.tbl_sale_bill_transactions.FirstOrDefault(s => s.SysK == uow.SysK && s.Id == d.RelatedTransactionId).No,
                            relatedItemId = db.tbl_sale_bill_transactions.FirstOrDefault(s => s.SysK == uow.SysK && s.Id == d.RelatedTransactionId).Product_Id ?? db.tbl_sale_bill_transactions.FirstOrDefault(s => s.SysK == uow.SysK && s.Id == d.RelatedTransactionId).ComponentId,
                            parentName = db.tbl_sale_bill_transactions.FirstOrDefault(s => s.SysK == uow.SysK && s.Id == d.RelatedTransactionId).tbl_product.Name ?? db.tbl_sale_bill_transactions.FirstOrDefault(s => s.SysK == uow.SysK && s.Id == d.RelatedTransactionId).tbl_component.Name
                        }).OrderBy(v => v.No)
                        .ToListAsync();

                    var storePermission = await db.tbl_stock_permissions
                        .FirstOrDefaultAsync(s => s.ConstraintRowId == bill.Id && s.SysK == user.SK && s.IsDeleted != true);

                    var storeId = storePermission?.store_id;


                    var _Safes = await db.tbl_MoneySafeTrxs
                        .AsNoTracking()
                        .Where(p => p.IsDeleted != true && p.BillId == bill.Id)
                        .Select(k => new
                        {
                            k.SafeId, Value = k.MoneyIn
                        })
                        .ToListAsync();

                    return Json(new
                    {
                        success = true,
                        header = new
                        {
                            bill.Count,
                            bill.Id,
                            bill.EMenuBillId,
                            bill.type,
                            StoreId = storeId,
                            bill.Client_Id,
                            bill.Client_Name,
                            bill.Client_Phone,
                            bill.Client_Address,
                            bill.DeliveryAreaCostId,
                            bill.SalaCaptinId,
                            bill.TableId,
                            SalaId = db.tbl_Tables.FirstOrDefault(t => t.SysK == uow.SysK && t.IsDeleted != true && t.Id == bill.TableId)?.TableCategoryId,
                            bill.Total,
                            bill.DiscountPercent,
                            bill.DiscountValue,
                            bill.TotalAfterDiscount,
                            bill.Service,
                            bill.VatPercent,
                            bill.VatValue,
                            bill.FinalValue,
                            bill.Paid,
                            bill.paymentTypeId,
                            bill.ChargingCost,
                            bill.Is_Cash,
                            bill.CashPaid,
                            bill.VisaPaid,
                            bill.IsManyMoneySafes,
                            bill.Notes,
                        },
                        details = details.Select(d => new
                        {
                            itemName = d.Name,
                            IsItem = d.IsItem,
                            d.UnitId,
                            Id = d.Id,
                            RowNo = d.No,
                            quantity = d.Quantity,
                            unit = d.UnitName,
                            price = d.UnitPrice,
                            total = d.TotalBeforeDiscont,
                            totalAfterDiscount = d.TotalPrice,
                            notes = d.Notes ?? "",
                            relatedItemId = d.relatedItemId,
                            relatedRowNo = d.relatedRowNo,
                            parentName = d.parentName
                        }),
                        Safes = _Safes.Select(l => new
                        {
                            Id = l.SafeId, l.Value
                        })
                    }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = Messages.ErrorRetrievingInvoiceData, error = ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetphoneByClientId(string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                return Json(new { success = false, phone = "" }, JsonRequestBehavior.AllowGet);

            var user = User as CustomPrincipal;

            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var clientPhone = await uow.db.tbl_clients
                        .AsNoTracking()
                        .Where(c => (string.IsNullOrEmpty(clientId) || c.Id == clientId.Trim()) && c.IsDeleted != true && c.SysK == uow.SysK).Select(x => new { x.client_phone, x.client_address }).FirstOrDefaultAsync();

                    return Json(new { success = true, phone = clientPhone }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception)
            {
                return Json(new { success = false, phone = "" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetClientIdByPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return Json(new { success = false, message = Messages.InvalidPhoneNumber }, JsonRequestBehavior.AllowGet);

            var user = User as CustomPrincipal;

            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var cleanPhone = phone.Trim();
                    var clientId = await uow.db.tbl_clients
                        .AsNoTracking()
                        .Where(c => c.client_phone == cleanPhone && c.IsDeleted != true && c.SysK == uow.SysK && c.Is_vendor != true)
                        .Select(x => new { x.Id, x.client_address }).FirstOrDefaultAsync();

                    return Json(new { success = true, ClientId = clientId }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = Messages.ErrorSearching }, JsonRequestBehavior.AllowGet);
            }
        }

        public static async Task printSaleBill2(tbl_SaleBills bill, string userId = null, int? machineId = null, 
                string branchEmail = null, bool? branchPointActive = null, bool isDeleted = false, UnitOfWork uow = null)
        {
            try
            {
                using (Entities db = new Entities(uow.CS))
                {
                    Functions d = new Functions();
                    string PointsCount = "";

                    var CurrentUser = await db.tbl_users.FirstOrDefaultAsync(b => b.SysK == uow.SysK && b.Id == uow.UserId);
                    var CurrentMachine= await db.tbl_cashier_machines.FirstOrDefaultAsync(b => b.SysK == uow.SysK && b.Name == "Web-Machine");

                    var transactionsQuery = db.tbl_sale_bill_transactions
                        .Where(p => p.sale_bill_Id == bill.Id);

                    if (isDeleted)
                    {
                        transactionsQuery = transactionsQuery.Where(p => p.IsDeleted == true);
                    }
                    else
                    {
                        transactionsQuery = transactionsQuery.Where(p => p.IsDeleted != true);
                    }

                    var transactions = await transactionsQuery
                        .Select(p => new
                        {
                            Quantity = p.Quantity ?? 1,
                            PointsCount = p.tbl_product.PointsCount ?? 0
                        })
                        .ToListAsync();

                    // حساب نقاط العميل
                    if ((branchPointActive ?? CurrentUser.tbl_branches.PointsActive) == true)
                    {
                        int totalPoints = transactions
                            .Sum(item => Convert.ToInt32(item.PointsCount * item.Quantity));

                        PointsCount = totalPoints.ToString();
                    }

                    // اسم العملة
                    string currencyName = db.tbl_branches
                        .FirstOrDefault(p => p.Id == (bill.BranchId ?? CurrentUser.tbl_branches.Id))?.LogoUrl ?? "جنيه";

                    bill = db.tbl_SaleBills.FirstOrDefault(p => p.Id == bill.Id);
                    string query = "";

                    string sqlIsDeletedCondition = "";
                    if (isDeleted)
                    {
                        sqlIsDeletedCondition = "IsDeleted = 1";
                    }
                    else
                    {
                        sqlIsDeletedCondition = "(IsDeleted IS NULL OR IsDeleted <> 1)";
                    }

                    bool hasAdditions = bill.tbl_sale_bill_transactions.Any(p => p.RelatedTransactionId != null);

                    if (!hasAdditions)
                    {
                        query = $@"SELECT 
    x.*,
    CAST(
        CASE 
            WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
            THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
            ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        END AS decimal(18,2)
    ) AS PriceAfterVat,

    CAST(
        CASE 
            WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
            THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
            ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        END AS decimal(18,2)
    ) AS TotalAfterVat,

    '' AS FirstAdditionName, '' AS FirstAdditionQuantity, '' AS FirstAdditionUPrice, '' AS FirstAdditionTPrice,
    '' AS SecondAdditionName, '' AS SecondAdditionQuantity, '' AS SecondAdditionUPrice, '' AS SecondAdditionTPrice,
    '' AS ThirdAdditionName, '' AS ThirdAdditionQuantity, '' AS ThirdAdditionUPrice, '' AS ThirdAdditionTPrice,
    '' AS FourthAdditionName, '' AS FourthAdditionQuantity, '' AS FourthAdditionUPrice, '' AS FourthAdditionTPrice

FROM (
    SELECT 
        Id, 
        No, 
        Name, 
        CAST(UnitPrice AS float) AS UnitPrice,
        CAST(Quantity AS float) AS Quantity,
        CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
        sale_bill_Id, 
        Notes
    FROM tbl_sale_bill_transactions
    WHERE {sqlIsDeletedCondition} 
          AND sale_bill_Id = N'{bill.Id}'
) x
INNER JOIN tbl_SaleBills b
    ON b.Id = x.sale_bill_Id
ORDER BY x.No;";
                    }
                    else
                    {
                        query = $@"SELECT 
    x.*,

    CAST(
        CASE 
            WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
            THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
            ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        END AS decimal(18,2)
    ) AS PriceAfterVat,

    CAST(
        CASE 
            WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
            THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
            ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        END AS decimal(18,2)
    ) AS TotalAfterVat,

    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionName,
    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionQuantity,
    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionUPrice,
    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionTPrice,

    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionName,
    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionQuantity,
    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionUPrice,
    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionTPrice,

    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionName,
    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionQuantity,
    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionUPrice,
    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionTPrice,

    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionName,
    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionQuantity,
    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionUPrice,
    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionTPrice

FROM (
    SELECT 
        Id, No, Name, CAST(UnitPrice AS float) AS UnitPrice,
        CAST(Quantity AS float) AS Quantity,
        CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
        sale_bill_Id, Notes
    FROM tbl_sale_bill_transactions
    WHERE {sqlIsDeletedCondition} 
          AND sale_bill_Id = N'{bill.Id}' 
          AND RelatedTransactionId IS NULL
) x
INNER JOIN tbl_SaleBills b
    ON b.Id = x.sale_bill_Id
ORDER BY x.No;";
                    }

                    var dtRowCount = d.GetDataTable(query).Rows.Count;
                    int trxCount = 0;

                    if (isDeleted)
                    {
                        trxCount = bill.tbl_sale_bill_transactions
                            .Count(p => p.IsDeleted == true && p.RelatedTransactionId == null);
                    }
                    else
                    {
                        trxCount = bill.tbl_sale_bill_transactions
                            .Count(p => p.IsDeleted != true && p.RelatedTransactionId == null);
                    }

                    string receiptPrinter = d.GetDataTable($"SELECT TOP 1 Reciept_Printer_Name FROM tbl_cashier_machines WHERE Id={machineId ?? CurrentMachine.Id }").Rows[0][0].ToString();
                    string taxNum = branchEmail ?? CurrentUser.tbl_branches.email;
                    var isCountPerSession = db.tbl_branches.FirstOrDefault(p => p.Id == (bill.BranchId ?? CurrentUser.tbl_branches.Id)).IsCountPerSession;

                    var paymentItems = new List<string>();

                    decimal cashAmount = bill.CashPaid ?? 0;

                    if (bill.Is_Cash == false)
                    {
                        cashAmount = 0;
                    }

                    if (bill.IsCashVisa == true)
                    {
                        cashAmount = bill.CashPaid ?? 0;
                    }

                    if (bill.IsManyMoneySafes == true)
                    {
                        cashAmount = bill.CashPaid ?? 0;
                    }

                    if (cashAmount > 0)
                    {
                        paymentItems.Add($"{d.formatdecimals(cashAmount)} كاش");
                    }

                    var safePayments = await db.tbl_MoneySafeTrxs
                        .Where(x => x.BillId == bill.Id &&
                                    x.IsDeleted != true)
                        .GroupBy(x => x.tbl_MoneySafes.Name)
                        .Select(g => new
                        {
                            SafeName = g.Key,
                            Amount = g.Sum(x => x.MoneyIn ?? 0)
                        })
                        .ToListAsync();

                    foreach (var item in safePayments)
                    {
                        if (item.Amount > 0)
                        {
                            paymentItems.Add($"{d.formatdecimals(item.Amount)} {item.SafeName}");
                        }
                    }

                    string paymentType;

                    if (paymentItems.Any())
                    {
                        paymentType = string.Join(" + ", paymentItems);
                    }
                    else
                    {
                        paymentType = bill.VisaPaid == 0
                            ? "Cash"
                            : (bill.VisaPaid != 0 && bill.CashPaid != 0)
                                ? "Cash & Visa"
                                : "Visa";
                    }

                    Dictionary<string, object> repParams = new Dictionary<string, object>()
            {
                {"Printed", bill.Printed == true ? "1" : "0"},
                {"BillCode", (isCountPerSession == true ? bill.CountPerSession?.ToString() : bill.Count.ToString()) ?? bill.Count.ToString()},
                {"SessionNo", bill.tbl_casher_sessions.No},
                {"MachineNo", bill.tbl_casher_sessions.tbl_cashier_machines.Name},
                {"Type", bill.type},
                {"Total", bill.Total},
                {"disP", bill.DiscountPercent == 0 ? 0 : bill.DiscountPercent.Value},
                {"disV", bill.DiscountValue},
                {"AfterDiscount", bill.TotalAfterDiscount},
                {"vatP", bill.VatPercent},
                {"vatV", bill.VatValue},
                {"EntertainmentPercent", (bill.EntertainmentTaxValue ?? 0) == 0 ? 0 : Convert.ToInt32((bill.EntertainmentTaxValue / bill.Total) * 100)},
                {"EntertainmentV", bill.EntertainmentTaxValue ?? 0},
                {"BillNotes", CurrentMachine.BillNotes ?? ""},
                {"AfterVat", bill.TotalAfterVat},
                {"Final", bill.FinalValue},
                {"Points", PointsCount},
                {"CurrencyName", currencyName},
                {"Notes", bill?.Notes ?? ""},
                {"taxNum", taxNum.Length > 4 ? "الرقم الضريبي : " + taxNum : ""},
                {"cashPaid", bill.IsDone == true ? bill.CashPaid?.ToString() : ""},
                {"VisaPaid", bill.IsDone == true ? bill.VisaPaid?.ToString("G29") : ""},
                {"Paid", bill.IsDone == true ? bill.Paid?.ToString("G29") : ""},
                {"cashRest", bill.IsDone == true ? bill.RestPaid?.ToString("G29") : ""},
                {"PayType", paymentType}
            };

                    if (bill.Client_Id != null)
                    {
                        decimal depits = d.GetCustomerDepits(bill.Client_Id, uow.SysK);
                        decimal oldDepits = (bill.CashPaid < bill.FinalValue) ? depits - (bill.RestPaid ?? 0) : 0;
                        repParams.Add("depits", depits > 0 || oldDepits > 0 ? depits.ToString("G29") : "");
                        repParams.Add("oldDepits", depits > 0 || oldDepits > 0 ? oldDepits.ToString("G29") : "");
                    }
                    else
                    {
                        repParams.Add("depits", "");
                        repParams.Add("oldDepits", "");
                    }

                    string reportName = "TakeawaySaleBill.rpt";
                    if (bill.type == "تيك اواي")
                    {
                        repParams.Add("ClientName", bill.Client_Name ?? "");
                        repParams.Add("ClientPhone", bill.Client_Phone ?? "");
                        repParams.Add("ClientAddress", "");
                        repParams.Add("Delivery", "");
                        repParams.Add("DService", 0);
                        repParams.Add("service", 0);
                        repParams.Add("servicePer", 0);
                        repParams.Add("SalaName", "");
                        repParams.Add("TableName", "");
                        repParams.Add("TableNo", "");
                        repParams.Add("SalaCaptin", "");
                        repParams.Add("AfterService", "");
                    }
                    else if (bill.type == "دليفري")
                    {
                        string phone = string.Join(" - ", bill.tbl_clients?.ClientPhones.Select(x => x.PhoneNo) ?? new List<string>());
                        repParams.Add("ClientName", bill.Client_Name ?? "");
                        repParams.Add("ClientPhone", $"({bill.tbl_clients.client_no})-{phone}");
                        repParams.Add("ClientAddress", bill.Client_Address);
                        repParams.Add("Delivery", bill.tbl_deliverymen?.de_name ?? "");
                        repParams.Add("DService", bill.ChargingCost);
                        repParams.Add("TableNo", "");
                        repParams.Add("service", 0);
                        repParams.Add("SalaName", "");
                        repParams.Add("TableName", "");
                        repParams.Add("SalaCaptin", "");
                        repParams.Add("servicePer", 0);
                        repParams.Add("AfterService", "");
                    }
                    else
                    {
                        repParams.Add("ClientName", bill.Client_Name ?? "");
                        repParams.Add("ClientPhone", "");
                        repParams.Add("ClientAddress", "");
                        repParams.Add("Delivery", "");
                        repParams.Add("DService", 0);
                        repParams.Add("servicePer", (bill.TotalAfterDiscount == 0) ? 0 : Convert.ToInt32((bill.Service / bill.TotalAfterDiscount) * 100));
                        repParams.Add("service", bill.Service ?? 0);
                        repParams.Add("SalaName", bill.tbl_Tables?.TablesCategory?.Name ?? bill.RoomDevice?.Room?.Name ?? "");
                        repParams.Add("TableNo", bill.tbl_Tables?.No ?? bill.RoomDevice?.No ?? 0);
                        repParams.Add("TableName", bill.tbl_Tables?.Name ?? bill.RoomDevice?.Name ?? "");
                        repParams.Add("SalaCaptin", bill.tbl_SalaCaptain?.sc_Name ?? "");
                        repParams.Add("AfterService", bill.TotalAfterService?.ToString("G29") ?? "");
                    }

                    // تحميل وطباعة التقرير
                    try
                    {
                        string path = AppDomain.CurrentDomain.BaseDirectory;
                        string logoUrl = Path.Combine(path, "Images", "logo.jpg");
                        string headerSlideUrl = Path.Combine(path, "Images", "header.jpg");

                        if (!System.IO.File.Exists(logoUrl)) logoUrl = "";

                        ReportDocument repDoc = new ReportDocument();
                        string rptPath = Path.Combine(path, "rpt", reportName);

                        if (!System.IO.File.Exists(rptPath))
                        {
                           // DevExpress.XtraEditors.XtraMessageBox.Show($"❌ ملف التقرير غير موجود:\n{rptPath}");
                            return;
                        }

                        repDoc.Load(rptPath);

                        DataTable dtReport = !string.IsNullOrEmpty(query) ? d.GetDataTable(query) : new DataTable();
                        repDoc.SetDataSource(dtReport);

                        // تحديد العنوان حسب حالة الحذف
                        string billTitle = isDeleted
                            ? "فاتورة ملغاة"
                            : (bill.is_refund == true ? "مرتجع بيع" : bill.paymentTypeId == 2 ? "فاتوره بيع اجل" : "");

                        // باراميترات عامة
                        repDoc.SetParameterValue("CompanyName", CurrentUser.tbl_branches.branch_name);
                        // 1. تجميع الأرقام وغير الفارغة فقط
                        var phoneList = new[]
                        {
                            CurrentUser.tbl_branches.branch_mobile,
                            CurrentUser.tbl_branches.branch_mobile2,
                            CurrentUser.tbl_branches.branch_phone,
}
                        .Where(p => !string.IsNullOrWhiteSpace(p));

                        // 2. دمج الأرقام بفاصل "-" وإرسالها للتقرير
                        string companyPhones = string.Join(" - ", phoneList);

                        repDoc.SetParameterValue("CompanyPhone", companyPhones);
                        repDoc.SetParameterValue("CompanyAddress", CurrentUser.tbl_branches.branch_address);
                        repDoc.SetParameterValue("ImageUrl", logoUrl);
                        repDoc.SetParameterValue("HeaderSlideUrl", headerSlideUrl);
                        repDoc.SetParameterValue("Title", billTitle);
                        repDoc.SetParameterValue("ReportDate", DateTime.Now.ToLongDateString());
                        repDoc.SetParameterValue("UserName", CurrentUser.user_name);

                        // باراميترات إضافية
                        foreach (var item in repParams)
                        {
                            try { repDoc.SetParameterValue(item.Key, item.Value); }
                            catch (Exception ex) {/* DevExpress.XtraEditors.XtraMessageBox.Show($"Parameter error: {item.Key}\n{ex.Message}");*/ }
                        }

                        // الطباعة أو PDF
                        if (!string.IsNullOrEmpty(receiptPrinter))
                        {
                            try
                            {
                                System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings() { PrinterName = receiptPrinter, Copies = 1 };
                                System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings() { PrinterSettings = p };
                                repDoc.PrintToPrinter(p, ps, false);
                            }
                            catch
                            {
                                string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
                                Directory.CreateDirectory(pdfDir);
                                string pdfPath = Path.Combine(pdfDir, $"{(userId ?? CurrentUser.Id)}_{reportName.Split('.')[0]}.pdf");
                                repDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
                                System.Diagnostics.Process.Start(pdfPath);
                            }
                        }
                        else
                        {
                            string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
                            Directory.CreateDirectory(pdfDir);
                            string pdfPath = Path.Combine(pdfDir, $"{(userId ?? CurrentUser.Id)}_{reportName.Split('.')[0]}.pdf");
                            repDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
                            System.Diagnostics.Process.Start(pdfPath);
                        }

                        repDoc.Close();
                        repDoc.Dispose();
                    }
                    catch (Exception ex)
                    {
                       // DevExpress.XtraEditors.XtraMessageBox.Show($"Load report failed:\n{ex.Message}\n{ex.StackTrace}");
                    }

                    bill.Printed = true;
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                //DevExpress.XtraEditors.XtraMessageBox.Show($"{ex.Message} \n {ex.StackTrace}");
            }
        }

        [HttpGet]
        public JsonResult IsCheckPhoneExists(string Phone)
        {
            if (string.IsNullOrWhiteSpace(Phone)) return Json(new { exists = false }, JsonRequestBehavior.AllowGet);

            var user = User as CustomPrincipal;
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                bool exists = uow.db.tbl_clients
                    .AsNoTracking()
                    .Any(c => c.IsDeleted != true && c.client_phone == Phone.Trim() && c.SysK == uow.SysK);

                return Json(new { exists = exists }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveClient(ClientViewModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Phone))
                return Json(new { success = false, message = Messages.IncompleteCustomerData });

            var user = User as CustomPrincipal;
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    string cleanPhone = model.Phone.Trim();

                    if (uow.db.tbl_clients.Any(c => c.IsDeleted != true && c.client_phone == cleanPhone && c.SysK == uow.SysK))
                    {
                        return Json(new { success = false, message = Messages.PhoneNumberAlreadyExists });
                    }

                    var client = new tbl_clients
                    {
                        Id = Guid.NewGuid().ToString(),
                        client_name = model.Name,
                        client_phone = cleanPhone,
                        client_address = model.Address,
                        description = model.Notes,
                        OpenBalance = model.OpeningBalance,
                        CreatedDate = DateTime.Now,
                        AddDate = DateTime.Now,
                        SysK = uow.SysK,
                        Is_customer = true,
                        IsDeleted = false,
                        Is_vendor = false,
                        branch_id = (int?)uow.BranchId ?? 0,
                        client_no = (await uow.db.tbl_clients.Where(c => c.SysK == uow.SysK).MaxAsync(c => (int?)c.client_no) ?? 0) + 1,
                        CreatedUserId = uow.UserId
                    };

                    uow.db.tbl_clients.Add(client);
                    uow.db.SaveChanges();

                    return Json(new { success = true, clientId = client.Id, message = Messages.CustomerAddedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = Messages.ErrorOccurred + ex.Message });
                }
            }
        }

        [HttpGet]
        public JsonResult GetAllClients()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var clients = dropDownBusiness.LoadAllClients();

                return Json(clients, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult GetClientForm()
        {
            return PartialView("_ClientFormPartial");
        }

        [HttpGet]
        public async Task<ActionResult> GetAddressByClientId(string clientId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var result = await uow.db.ClientAddresses.Where(s => s.IsDeleted != true && s.SysK == uow.SysK && s.ClientId == clientId).Select(a => new
                {
                    Address = a.Address,
                    ClientId = a.ClientId
                }).ToListAsync();

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetBillsByClientId(string clientId)
        {
            var user = User as CustomPrincipal;
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var client = await uow.db.tbl_clients
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s =>
                        s.IsDeleted != true &&
                        s.SysK == uow.SysK &&
                        s.Id == clientId);

                if (client == null)
                {
                    return Json(new { success = false, message = Messages.ClientNotFound }, JsonRequestBehavior.AllowGet);
                }

                var clientInfo = new
                {
                    ClientNo = client.client_no.ToString(),
                    AddDate = client.AddDate.HasValue ? client.AddDate.Value.ToString("yyyy-MM-dd") : "",
                    ClientName = client.client_name,
                    CustomerAddress = client.client_address ?? "",
                    OpenBalance = client.OpenBalance.HasValue ? client.OpenBalance.Value.ToString() : "0"
                };

                // الفواتير
                var billsData = await uow.db.tbl_SaleBills
                    .Where(p =>
                        p.IsDeleted != true &&
                        p.Client_Id == clientId &&
                        p.SysK == uow.SysK)
                    .OrderByDescending(p => p.Count)
                    .Select(x => new
                    {
                        x.Id,
                        bill_no = x.Count,
                        countPerSession = x.CountPerSession,
                        bill_date = x.Date,

                        client_name = x.Client_Name ?? "",

                        x.Total,
                        x.DiscountPercent,
                        x.DiscountValue,
                        x.TotalAfterDiscount,
                        x.Service,
                        x.TotalAfterService,
                        x.VatValue,
                        x.VatPercent,
                        x.TotalAfterVat,
                        x.ChargingCost,
                        x.FinalValue,

                        x.DeliveryManId,
                        x.Paid,
                        x.Rest,
                        x.SalaCaptinId,
                        x.Client_Phone,

                        CasherId = x.tbl_users != null
                            ? x.tbl_users.user_name
                            : "",

                        x.Client_Id,
                        x.type,

                        Casher_Id = x.tbl_casher_sessions != null
                            ? x.tbl_casher_sessions.Casher_Id
                            : "",

                        de_name = x.DeliveryManId != null
                            ? x.tbl_deliverymen.de_name
                            : "",

                        sc_Name = x.SalaCaptinId != null
                            ? x.tbl_SalaCaptain.sc_Name
                            : "",

                        is_refund = x.is_refund
                    })
                    .ToListAsync();

                var bills = billsData
                    .Select(x => new
                    {
                        x.Id,
                        bill_no = x.bill_no,
                        countPerSession = x.countPerSession,

                        bill_date = x.bill_date,
                        DateString = x.bill_date.ToString("yyyy-MM-dd"),
                        bill_time = x.bill_date.ToShortTimeString(),

                        client_name = x.client_name,

                        Total = Math.Round(
                            x.Total.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        DiscountPercent = Math.Round(
                            x.DiscountPercent.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        DiscountValue = Math.Round(
                            x.DiscountValue.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        TotalAfterDiscount = Math.Round(
                            x.TotalAfterDiscount.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        Service = Math.Round(
                            x.Service.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        TotalAfterService = Math.Round(
                            x.TotalAfterService.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        VatValue = Math.Round(
                            x.VatValue.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        VatPercent = Math.Round(
                            x.VatPercent.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        TotalAfterVat = Math.Round(
                            x.TotalAfterVat.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        ChargingCost = Math.Round(
                            x.ChargingCost.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        FinalValue = Math.Round(
                            x.FinalValue.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        x.DeliveryManId,
                        x.Paid,
                        x.Rest,
                        x.SalaCaptinId,
                        x.Client_Phone,

                        x.CasherId,

                        x.Client_Id,
                        x.type,

                        x.Casher_Id,
                        x.de_name,
                        x.sc_Name,

                        billType = x.is_refund == true
                            ? "مرتجع بيع"
                            : "فاتورة بيع"
                    })
                    .ToList();


                // إرجاع البيانات معًا
                return Json(new
                {
                    success = true,
                    clientInfo = clientInfo,
                    bills = bills
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetDepits(string Id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var clientsBusiness = new ClientsBusiness(uow);
                    decimal result = await clientsBusiness.GetCustomerDepits(Id);

                    return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    data = 0,
                    message = Messages.ErrorFetchingIndebtedness + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveClientPayments(ClientPaymentDTO dto)
        {
            var user = User as CustomPrincipal;
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var SessionId = uow.db.tbl_casher_sessions.FirstOrDefault(s => s.Casher_Id == user.UserId && s.IsDeleted != true && s.SysK == user.SK && s.Status == true)?.Id;
                    var clientsBusiness = new ClientsBusiness(uow);

                    if (string.IsNullOrWhiteSpace(dto.Id))
                    {

                        dto.BranchId = user.BranchId;
                        dto.SessionId = SessionId;
                        dto.CreatedUserId = user.UserId;
                        dto.No = await clientsBusiness.GetPaymentNoAsync();

                        await clientsBusiness.AddEditClientPaymentAsync(dto, false);

                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        await clientsBusiness.AddEditClientPaymentAsync(dto, true);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetCategoryByMenueId(int? MenueId)
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                // قسم العروض
                var DefaultCategoryId = uow.db.tbl_Company.FirstOrDefault(c => c.SysK == uow.SysK && c.IsDeleted != true).DefaultCategoryId;

                var query = uow.db.tbl_categories.Where(p => p.SysK == uow.SysK &&
                             p.IsDeleted != true && p.isVisable == true && p.Is_Additions != true);

                if (MenueId.HasValue && MenueId.Value > 0)
                {
                    query = query.Where(p => p.MenuId == MenueId.Value);
                }

                var result = query.OrderBy(p => p.category_name)
                                 .Select(x => new
                                 {
                                     Id = x.Id,
                                     Name = x.category_name,
                                     DefaultCategoryId = x.Id == DefaultCategoryId ? true : false,
                                 }).ToList();

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetUnitByProductId(string ProductId, bool IsItem = true)
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                if (IsItem)
                {
                    var result = await dropDownBusiness.GetItemUnitsWithPriceAsync(null, ProductId);
                    return Json(result, JsonRequestBehavior.AllowGet);

                }
                else
                {
                    var result = await dropDownBusiness.GetComponentUnitsWithPriceAsync(null, ProductId);
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        public ActionResult GetAllOffers()
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var cId = uow.db.tbl_Company.Where(c => c.SysK == uow.SysK && c.IsDeleted != true).Select(p => p.DefaultCategoryId).FirstOrDefault();
                var offers = uow.db.tbl_product
                    .Where(p => p.Deleted != true && p.TypeId == 2 && p.Category_Id == cId)
                    .OrderBy(p => p.No)
                    .ToList();

                return PartialView("_Offers", offers);
            }
        }

        [HttpGet]
        public ActionResult GetCategorOfOfferOffers(string OfferId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var result = uow.db.tbl_product
                    .Where(p => p.Deleted != true && p.TypeId == 2 && p.Id == OfferId).FirstOrDefault();

                var catIds = (result.IfOfferSupportedCats ?? "")
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                var categories = uow.db.tbl_categories
                    .Where(c => c.IsDeleted != true
                             && c.SysK == uow.SysK
                             && catIds.Contains(c.Id))
                    .Select(c => new
                    {
                        Id = c.Id,
                        Name = c.category_name
                    })
                    .OrderBy(c => c.Name)
                    .ToList();

                return Json(categories, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult GetTransferBetweenTwoOrder(string OldOrderId, string NewOrderId, string t)
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
               var oldBill = uow.db.tbl_SaleBills.SingleOrDefault(p => p.Id == OldOrderId && p.SysK == uow.SysK);
               var newBill = uow.db.tbl_SaleBills.SingleOrDefault(p => p.Id == NewOrderId && p.SysK == uow.SysK);

                TRansferTwoOrdersModel model = new TRansferTwoOrdersModel()
                {
                    OldNo = oldBill.Count,
                    NewNo = newBill.Count,

                    OldDiscountPercentage = Math.Round(oldBill.DiscountPercent.Value, 2).ToString("G29"),
                    OldDiscountValue = Math.Round(oldBill.DiscountValue.Value, 2).ToString("G29"),

                    OldVatPercent = Math.Round(oldBill.VatPercent.Value, 2).ToString("G29"),
                    OldVatValue = Math.Round(oldBill.VatValue.Value, 2).ToString("G29"),

                    OldDeliveryService = Math.Round(oldBill.ChargingCost.Value, 2).ToString("G29"),

                    firstServicePercent = oldBill.TotalAfterDiscount.Value != 0
                    ? (oldBill.Service.Value / oldBill.TotalAfterDiscount.Value) * 100
                    : 0,

                    OldsalaServicePercent = oldBill.TotalAfterDiscount.Value != 0
                    ? Math.Round(((oldBill.Service.Value / oldBill.TotalAfterDiscount.Value) * 100), 2).ToString("G29")
                    : "0",

                    OldsalaServiceValue = Math.Round((oldBill.Service.Value), 2).ToString("G29"),

                    OldFinalValue = Math.Round((oldBill.FinalValue.Value), 2).ToString("G29"),
                    OldPaidValue = Math.Round((oldBill.Paid.Value), 2).ToString("G29"),

                    NewDiscountPercentage = Math.Round(newBill.DiscountPercent.Value, 2).ToString("G29"),
                    NewDiscountValue = Math.Round(newBill.DiscountValue.Value, 2).ToString("G29"),

                    NewDeliveryService = Math.Round(newBill.ChargingCost.Value, 2).ToString("G29"),

                    NewVatPercent = Math.Round(newBill.VatPercent.Value, 2).ToString("G29"),
                    NewVatValue = Math.Round(newBill.VatValue.Value, 2).ToString("G29"),

                    secondServicePercent = newBill.TotalAfterDiscount.Value != 0
                    ? (newBill.Service.Value / newBill.TotalAfterDiscount.Value) * 100
                    : 0,

                    NewsalaServicePercent = newBill.TotalAfterDiscount.Value != 0
                    ? Math.Round(((newBill.Service.Value / newBill.TotalAfterDiscount.Value) * 100), 2).ToString("G29")
                    : "0",

                    NewsalaServiceValue = Math.Round((newBill.Service.Value), 2).ToString("G29"),

                    NewFinalValue = Math.Round((newBill.FinalValue.Value), 2).ToString("G29"),
                    NewPaidValue = Math.Round((newBill.Paid.Value), 2).ToString("G29"),
                };

                ViewBag.OldOrderNo = oldBill.Count;
                ViewBag.NewOrderNo = oldBill.Count;

                List<tbl_sale_bill_transactions> oldBillTransactions = null;
                List<tbl_sale_bill_transactions> newBillTransactions = null;

                oldBillTransactions = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.sale_bill_Id == OldOrderId && p.SysK == uow.SysK).OrderBy(p => p.No).ToList();
                newBillTransactions = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.sale_bill_Id == NewOrderId && p.SysK == uow.SysK).OrderBy(p => p.No).ToList();

                decimal Totals = 0;
                #region CalculateOldOrder

                foreach (var trx in oldBillTransactions.Where(p => p.RelatedTransactionId == null && p.IsDeleted != true && p.SysK == uow.SysK))
                {
                    tbl_sale_bill_transactions tbl_Sale_Bill_Transactions = new tbl_sale_bill_transactions()
                    {
                        Product_Id = trx.Product_Id != null ? trx.Product_Id : trx.ComponentId,
                        Name = trx.Name,
                        Quantity = trx.Quantity,
                        UnitPrice = trx.UnitPrice,
                        TotalBeforeDiscont = trx.TotalBeforeDiscont,
                        DiscountPercent = trx.DiscountPercent,
                        DiscountValue = trx.DiscountValue,
                        TotalPrice = trx.TotalPrice,
                        UnitId = trx.UnitId,
                        Id = trx.Id
                    };
                    Totals += (trx.UnitPrice * trx.Quantity) ?? 0;
                    model.oldBillTransactions.Add(tbl_Sale_Bill_Transactions);
                }
                model.OldTotalitems = Totals.ToString("G29");
                Totals = 0;

                #endregion

                // لحساب اجمالي الاضافات
                foreach (var trx in oldBillTransactions.Where(p => p.RelatedTransactionId != null && p.IsDeleted != true && p.SysK == uow.SysK))
                {
                    Totals += (trx.UnitPrice * trx.Quantity) ?? 0;
                }
                model.OldTotalAddition = Totals.ToString("G29") ;
                Totals = 0;

                #region CalculatNewOrder
                decimal total = 0;
                decimal additionTotal = 0;

                foreach (var trx in newBillTransactions.Where(p => p.RelatedTransactionId == null && p.IsDeleted != true && p.SysK == uow.SysK))
                {
                    tbl_sale_bill_transactions tbl_Sale_Bill_Transactions = new tbl_sale_bill_transactions()
                    {
                        Product_Id = trx.Product_Id != null ? trx.Product_Id : trx.ComponentId,
                        Name = trx.Name,
                        Quantity = trx.Quantity,
                        UnitPrice = trx.UnitPrice,
                        TotalBeforeDiscont = trx.TotalBeforeDiscont,
                        DiscountPercent = trx.DiscountPercent,
                        DiscountValue = trx.DiscountValue,
                        TotalPrice = trx.TotalPrice,
                        UnitId = trx.UnitId,
                        Id = trx.Id
                    };
                    Totals += (trx.UnitPrice * trx.Quantity) ?? 0;
                    model.newBillTransactions.Add(tbl_Sale_Bill_Transactions);
                }
                model.NewTotalitems = Totals.ToString("G29");
                Totals = 0;
                #endregion

                // لحساب اجمالي الاضافات
                foreach (var trx in newBillTransactions.Where(p => p.RelatedTransactionId != null && p.IsDeleted != true && p.SysK == uow.SysK))
                {
                    Totals += (trx.UnitPrice * trx.Quantity) ?? 0;
                }
                model.NewTotalAddition = Totals.ToString("G29");
                Totals = 0;

                return Json(model, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult ExecuteSingleItemTransfer(string OldOrderId, string NewOrderId, string ItemToTransfer)
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                using (var db = uow.db)
                {
                    using (var transaction = db.Database.BeginTransaction())
                    {
                        try
                        {
                            #region جلب البيانات المطلوبة

                            var oldTransaction = db.tbl_sale_bill_transactions
                                .AsNoTracking()
                                .FirstOrDefault(t =>
                                    t.Id == ItemToTransfer &&
                                    t.sale_bill_Id == OldOrderId &&
                                    t.IsDeleted != true);

                            if (oldTransaction == null)
                            {
                                return Json(new
                                {
                                    success = false,
                                    message = Messages.ItemNotFoundInSourceInvoice
                                });
                            }

                            var oldBill = db.tbl_SaleBills
                                .FirstOrDefault(p =>
                                    p.Id == OldOrderId &&
                                    p.SysK == uow.SysK);

                            if (oldBill == null)
                            {
                                return Json(new
                                {
                                    success = false,
                                    message = Messages.SourceInvoiceNotFound
                                });
                            }

                            var newBill = db.tbl_SaleBills
                                .FirstOrDefault(p =>
                                    p.Id == NewOrderId &&
                                    p.SysK == uow.SysK);

                            if (newBill == null)
                            {
                                return Json(new
                                {
                                    success = false,
                                    message = Messages.TargetInvoiceNotFound
                                });
                            }

                            var oldBillTransactions = db.tbl_sale_bill_transactions
                                .AsNoTracking()
                                .Where(p =>
                                    p.sale_bill_Id == OldOrderId &&
                                    p.IsDeleted != true &&
                                    p.Id != oldTransaction.Id)
                                .OrderBy(p => p.No) // تم التعديل هنا للحفاظ على الترتيب
                                .ToList();

                            var newBillTransactions = db.tbl_sale_bill_transactions
                                .AsNoTracking()
                                .Where(p =>
                                    p.sale_bill_Id == NewOrderId &&
                                    p.IsDeleted != true)
                                .OrderBy(p => p.No) // تم التعديل هنا
                                .ToList();

                            // الصنف المنقول
                            var transferredItem = new tbl_sale_bill_transactions
                            {
                                Id = Guid.NewGuid().ToString(),
                                sale_bill_Id = NewOrderId,
                                No = newBillTransactions.Count + 1,

                                Product_Id = oldTransaction.Product_Id,
                                ComponentId = oldTransaction.ComponentId,
                                Name = oldTransaction.Name,
                                UnitId = oldTransaction.UnitId,
                                UnitPrice = oldTransaction.UnitPrice,
                                Quantity = oldTransaction.Quantity,
                                TotalBeforeDiscont = oldTransaction.TotalBeforeDiscont,
                                DiscountPercent = oldTransaction.DiscountPercent,
                                DiscountValue = oldTransaction.DiscountValue,
                                TotalPrice = oldTransaction.TotalPrice,
                                RelatedTransactionId = oldTransaction.RelatedTransactionId,
                                QuantityToPrint = oldTransaction.QuantityToPrint,
                                QuantityPrinted = oldTransaction.QuantityPrinted,
                                KitchenPrinded = oldTransaction.KitchenPrinded,
                                UnitCost = oldTransaction.UnitCost,
                                TotalCost = oldTransaction.TotalCost,
                                Notes = oldTransaction.Notes,
                                EMenuTransactionId = oldTransaction.EMenuTransactionId,

                                IsDeleted = false,
                                SysK = uow.SysK,
                                CreatedDate = DateTime.Now
                            };

                            newBillTransactions.Add(transferredItem);

                            #endregion

                            #region حذف وإعادة إنشاء الفاتورة المصدر

                            var oldPerm = db.tbl_stock_permissions
                                .FirstOrDefault(p => p.ConstraintRowId == OldOrderId);

                            if (oldPerm != null)
                            {
                                db.tbl_stock_permissions_info.RemoveRange(
                                    oldPerm.tbl_stock_permissions_info);
                            }

                            var oldDbTransactions = db.tbl_sale_bill_transactions
                                .Where(t => t.sale_bill_Id == OldOrderId)
                                .ToList();

                            db.tbl_sale_bill_transactions.RemoveRange(oldDbTransactions);

                            db.SaveChanges();

                            int oldNo = 1;

                            foreach (var trx in oldBillTransactions.OrderBy(p => p.No)) // تم التعديل هنا
                            {
                                var newTrx = new tbl_sale_bill_transactions
                                {
                                    Id = trx.Id,
                                    sale_bill_Id = OldOrderId,
                                    No = oldNo,

                                    Product_Id = trx.Product_Id,
                                    ComponentId = trx.ComponentId,
                                    Name = trx.Name,
                                    UnitId = trx.UnitId,
                                    UnitPrice = trx.UnitPrice,
                                    Quantity = trx.Quantity,
                                    TotalBeforeDiscont = trx.TotalBeforeDiscont,
                                    DiscountPercent = trx.DiscountPercent,
                                    DiscountValue = trx.DiscountValue,
                                    TotalPrice = trx.TotalPrice,
                                    RelatedTransactionId = trx.RelatedTransactionId,
                                    QuantityToPrint = trx.QuantityToPrint,
                                    QuantityPrinted = trx.QuantityPrinted,
                                    KitchenPrinded = trx.KitchenPrinded,
                                    UnitCost = trx.UnitCost,
                                    TotalCost = trx.TotalCost,
                                    Notes = trx.Notes,
                                    EMenuTransactionId = trx.EMenuTransactionId,

                                    IsDeleted = false,
                                    SysK = uow.SysK,
                                    CreatedDate = DateTime.Now
                                };

                                db.tbl_sale_bill_transactions.Add(newTrx);

                                db.SaveChanges();

                                if (oldPerm != null)
                                {
                                    InsertStockPermissionInfo(
                                        uow,
                                        oldPerm.Id,
                                        trx.Product_Id == null ? trx.ComponentId : null,
                                        trx.Product_Id == null ? null : trx.Product_Id,
                                        oldNo,
                                        0,
                                        trx.Quantity ?? 0,
                                        trx.UnitId,
                                        trx.Id
                                    );
                                }

                                oldNo++;
                            }

                            #endregion

                            #region حذف وإعادة إنشاء الفاتورة الهدف

                            var newPerm = db.tbl_stock_permissions
                                .FirstOrDefault(p => p.ConstraintRowId == NewOrderId);

                            if (newPerm != null)
                            {
                                db.tbl_stock_permissions_info.RemoveRange(
                                    newPerm.tbl_stock_permissions_info);
                            }

                            var newDbTransactions = db.tbl_sale_bill_transactions
                                .Where(t => t.sale_bill_Id == NewOrderId)
                                .ToList();

                            db.tbl_sale_bill_transactions.RemoveRange(newDbTransactions);

                            db.SaveChanges();

                            int newNo = 1;

                            foreach (var trx in newBillTransactions.OrderBy(p => p.No)) // تم التعديل هنا
                            {
                                var newTrx = new tbl_sale_bill_transactions
                                {
                                    Id = trx.Id,
                                    sale_bill_Id = NewOrderId,
                                    No = newNo,

                                    Product_Id = trx.Product_Id,
                                    ComponentId = trx.ComponentId,
                                    Name = trx.Name,
                                    UnitId = trx.UnitId,
                                    UnitPrice = trx.UnitPrice,
                                    Quantity = trx.Quantity,
                                    TotalBeforeDiscont = trx.TotalBeforeDiscont,
                                    DiscountPercent = trx.DiscountPercent,
                                    DiscountValue = trx.DiscountValue,
                                    TotalPrice = trx.TotalPrice,
                                    RelatedTransactionId = trx.RelatedTransactionId,
                                    QuantityToPrint = trx.QuantityToPrint,
                                    QuantityPrinted = trx.QuantityPrinted,
                                    KitchenPrinded = trx.KitchenPrinded,
                                    UnitCost = trx.UnitCost,
                                    TotalCost = trx.TotalCost,
                                    Notes = trx.Notes,
                                    EMenuTransactionId = trx.EMenuTransactionId,

                                    IsDeleted = false,
                                    SysK = uow.SysK,
                                    CreatedDate = DateTime.Now
                                };

                                db.tbl_sale_bill_transactions.Add(newTrx);

                                db.SaveChanges();

                                if (newPerm != null)
                                {
                                    InsertStockPermissionInfo(
                                        uow,
                                        newPerm.Id,
                                        trx.Product_Id == null ? trx.ComponentId : null,
                                        trx.Product_Id == null ? null : trx.Product_Id,
                                        newNo,
                                        0,
                                        trx.Quantity ?? 0,
                                        trx.UnitId,
                                        trx.Id
                                    );
                                }

                                newNo++;
                            }

                            #endregion

                            #region إعادة حساب الفاتورة المصدر

                            decimal oldTotal = oldBillTransactions.Sum(t => t.TotalBeforeDiscont ?? 0);

                            decimal oldDiscountPercent = oldBill.DiscountPercent ?? 0;
                            decimal oldDiscountValue = oldTotal * (oldDiscountPercent / 100);
                            decimal oldTotalAfterDiscount = oldTotal - oldDiscountValue;

                            decimal oldService = oldBill.Service ?? 0;
                            decimal oldChargingCost = oldBill.ChargingCost ?? 0;
                            decimal oldVatPercent = oldBill.VatPercent ?? 0;

                            decimal oldVatValue =
                                (oldTotalAfterDiscount + oldService + oldChargingCost)
                                * (oldVatPercent / 100);

                            decimal oldFinalValue =
                                oldTotalAfterDiscount +
                                oldService +
                                oldChargingCost +
                                oldVatValue;

                            oldBill.Total = oldTotal;
                            oldBill.DiscountValue = oldDiscountValue;
                            oldBill.TotalAfterDiscount = oldTotalAfterDiscount;
                            oldBill.VatValue = oldVatValue;
                            oldBill.TotalAfterVat = oldTotalAfterDiscount + oldVatValue;
                            oldBill.TotalAfterService = oldTotalAfterDiscount + oldService;
                            oldBill.FinalValue = oldFinalValue;

                            if (oldBill.paymentTypeId == 1)
                            {
                                oldBill.CashPaid = oldFinalValue;
                                oldBill.VisaPaid = 0;
                                oldBill.RestPaid = 0;
                            }
                            else if (oldBill.paymentTypeId == 2)
                            {
                                oldBill.RestPaid =
                                    oldFinalValue -
                                    (oldBill.CashPaid ?? 0) -
                                    (oldBill.VisaPaid ?? 0);
                            }

                            oldBill.Paid = oldFinalValue;
                            oldBill.Rest = 0;

                            #endregion

                            #region إعادة حساب الفاتورة الهدف

                            decimal newTotal = newBillTransactions.Sum(t => t.TotalBeforeDiscont ?? 0);

                            decimal newDiscountPercent = newBill.DiscountPercent ?? 0;
                            decimal newDiscountValue = newTotal * (newDiscountPercent / 100);
                            decimal newTotalAfterDiscount = newTotal - newDiscountValue;

                            decimal newService = newBill.Service ?? 0;
                            decimal newChargingCost = newBill.ChargingCost ?? 0;
                            decimal newVatPercent = newBill.VatPercent ?? 0;

                            decimal newVatValue =
                                (newTotalAfterDiscount + newService + newChargingCost)
                                * (newVatPercent / 100);

                            decimal newFinalValue =
                                newTotalAfterDiscount +
                                newService +
                                newChargingCost +
                                newVatValue;

                            newBill.Total = newTotal;
                            newBill.DiscountValue = newDiscountValue;
                            newBill.TotalAfterDiscount = newTotalAfterDiscount;
                            newBill.VatValue = newVatValue;
                            newBill.TotalAfterVat = newTotalAfterDiscount + newVatValue;
                            newBill.TotalAfterService = newTotalAfterDiscount + newService;
                            newBill.FinalValue = newFinalValue;

                            if (newBill.paymentTypeId == 1)
                            {
                                newBill.CashPaid = newFinalValue;
                                newBill.VisaPaid = 0;
                                newBill.RestPaid = 0;
                            }
                            else if (newBill.paymentTypeId == 2)
                            {
                                newBill.RestPaid =
                                    newFinalValue -
                                    (newBill.CashPaid ?? 0) -
                                    (newBill.VisaPaid ?? 0);
                            }

                            newBill.Paid = newFinalValue;
                            newBill.Rest = 0;

                            #endregion

                            db.SaveChanges();

                            transaction.Commit();

                            return Json(new
                            {
                                success = true,
                                message = $"✅ تم نقل {oldTransaction.Name} بنجاح",
                                oldBillTotal = oldFinalValue,
                                newBillTotal = newFinalValue,
                                NewItemId = transferredItem.Id

                            });
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();

                            return Json(new
                            {
                                success = false,
                                message = $"❌ حدث خطأ: {ex.Message}",
                            });
                        }
                    }
                }
            }
        }

        [HttpPost]
        public ActionResult GetCostByDeliveyAreaId(string DeliverAreaCostId)
        {
            try
            {
                var user = User as CustomPrincipal;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var result = uow.db.DeliveryAreaCosts
                        .FirstOrDefault(c => c.IsDeleted != true && c.SysK == uow.SysK && c.Id == DeliverAreaCostId);

                    if (result != null)
                    {
                        return Json(new
                        {
                            success = true,
                            cost = result.DeliveryCost
                        });
                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.AreaNotFound
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        
        private void InsertStockPermissionInfo(UnitOfWork uow, string permissionId, string componentId, string productId, int no,
                    decimal inQuantity, decimal outQuantity, string unitId, string transactionId)
        {
            var permissionInfo = new tbl_stock_permissions_info
            {
                Id = Guid.NewGuid().ToString(),
                stock_permission_id = permissionId,
                No = no,
                component_Id = componentId,
                ItemId = productId,
                stock_in = Convert.ToDouble(inQuantity),
                stock_out = Convert.ToDouble(outQuantity),
                UnitId = unitId,
                TransactionId = transactionId,
                SysK = uow.SysK,
                IsDeleted = false,
                CreatedDate = DateTime.Now
            };
            uow.db.tbl_stock_permissions_info.Add(permissionInfo);
        }

        [HttpPost]
        public ActionResult TranslateOrderBetweenTwoTables(string OldTable, string NewTable)
        {
            try
            {
                var user = User as CustomPrincipal;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var BillId = uow.db.tbl_SaleBills.FirstOrDefault(b => b.SysK == user.SK && b.IsDeleted != true && b.TableId == OldTable &&
                    b.IsDone != true && b.is_refund != true);

                    if (BillId == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.NoActiveInvoiceForTable
                        });
                    }

                    BillId.TableId = NewTable;
                    BillId.LastModifiedDate = DateTime.Now;

                    uow.db.SaveChanges();

                    return Json(new
                    {
                        success = true,
                        message = Messages.TableChangedSuccessfully
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost]
        public ActionResult TranslateOrderFromTableToOtherTable(string fromBillId, string toBillId)
        {
            try
            {
                var user = User as CustomPrincipal;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var FromBill = uow.db.tbl_SaleBills.FirstOrDefault(b => b.SysK == user.SK && b.IsDeleted != true && b.TableId == fromBillId &&
                    b.IsDone != true && b.is_refund != true);

                    var toBill = uow.db.tbl_SaleBills.FirstOrDefault(b => b.SysK == user.SK && b.IsDeleted != true && b.TableId == toBillId &&
                    b.IsDone != true && b.is_refund != true);

                    #region Stock Permissions
                    var permFrom = uow.db.tbl_stock_permissions
                        .FirstOrDefault(p => p.ConstraintTypeId == 2 && p.ConstraintRowId == fromBillId && p.IsDeleted != true && p.SysK == uow.SysK);

                    var permTo = uow.db.tbl_stock_permissions
                        .FirstOrDefault(p => p.ConstraintTypeId == 2 && p.ConstraintRowId == toBillId && p.IsDeleted != true && p.SysK == uow.SysK);

                    if (permFrom != null && permTo != null)
                    {
                        int maxNo = permTo.tbl_stock_permissions_info
                            .Where(p => p.IsDeleted != true && p.SysK == uow.SysK)
                            .Max(p => p.No) ?? 0;

                        List<tbl_stock_permissions_info> infoList = new List<tbl_stock_permissions_info>();

                        permFrom.tbl_stock_permissions_info
                            .Where(p => p.IsDeleted != true && p.SysK == uow.SysK)
                            .ToList()
                            .ForEach(x =>
                            {
                                infoList.Add(new tbl_stock_permissions_info
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = x.No + maxNo,
                                    stock_permission_id = permTo.Id,
                                    component_Id = x.component_Id,
                                    IsDeleted = false,
                                    ItemId = x.ItemId,
                                    stock_in = x.stock_in,
                                    stock_out = x.stock_out,
                                    TransactionId = x.TransactionId,
                                    TrxUnitId = x.TrxUnitId,
                                    CreatedDate = DateTime.Now,


                                });
                            });

                        uow.db.tbl_stock_permissions_info.AddRange(infoList);
                        uow.db.SaveChanges();

                        // Soft delete permission info
                        foreach (var info in permFrom.tbl_stock_permissions_info)
                        {
                            info.IsDeleted = true;
                        }

                        // Soft delete permission
                        permFrom.IsDeleted = true;

                        uow.db.SaveChanges();
                    }

                    #endregion

                    #region Transactions Merge

                    var fromTransactions = uow.db.tbl_sale_bill_transactions
                        .Where(p => p.sale_bill_Id == fromBillId && p.IsDeleted != true && p.SysK == uow.SysK)
                        .ToList();

                    var toTransactions = uow.db.tbl_sale_bill_transactions
                        .Where(p => p.sale_bill_Id == toBillId && p.IsDeleted != true && p.SysK == uow.SysK)
                        .ToList();

                    int MaxTransactionNo = toTransactions.Max(x => x.No) ?? 0;

                    bool isExist = false;
                    bool isHaveRelatedTrx = false;

                    foreach (var trx in fromTransactions.OrderBy(p => p.RelatedTransactionId).ToList())
                    {
                        var toTrx = toTransactions.FirstOrDefault(p => p.Product_Id == trx.Product_Id && p.SysK == uow.SysK);

                        var toRelated = toTransactions
                            .Where(p => p.RelatedTransactionId == toTrx?.Id && p.SysK == uow.SysK)
                            .ToList();

                        var toRelatedIds = toRelated.Select(x => x.Product_Id).ToList();

                        var fromRelated = fromTransactions
                            .Where(p => p.RelatedTransactionId == trx.Id && p.SysK == uow.SysK)
                            .ToList();

                        var fromRelatedIds = fromRelated.Select(x => x.Product_Id).ToList();

                        if (toTrx != null)
                        {
                            isExist = true;
                            if (toRelated.Count == fromRelated.Count && toRelated.Count != 0)
                                isHaveRelatedTrx = true;
                        }

                        point:
                        if (isExist && trx.RelatedTransactionId == null)
                        {
                            if (isHaveRelatedTrx)
                            {
                                foreach (var item in toRelatedIds)
                                {
                                    if (!fromRelatedIds.Contains(item))
                                    {
                                        isExist = false;
                                        isHaveRelatedTrx = false;
                                        goto point;
                                    }
                                }
                            }

                            toTrx.Quantity += trx.Quantity;
                            toTrx.TotalBeforeDiscont += trx.TotalBeforeDiscont;
                            toTrx.DiscountPercent = (toTrx.DiscountPercent + trx.DiscountPercent) / 2;
                            toTrx.DiscountValue += trx.DiscountValue;
                            toTrx.TotalPrice += trx.TotalPrice;
                            toTrx.TotalCost += trx.TotalCost;
                            toTrx.QuantityToPrint += trx.QuantityToPrint;
                            toTrx.QuantityPrinted += trx.QuantityPrinted;
                            toTrx.KitchenPrinded = true;
                            toTrx.CreatedDate = trx.CreatedDate;
                            toTrx.LastModifiedDate = DateTime.Now;

                            trx.IsDeleted = true;

                            if (isHaveRelatedTrx)
                            {
                                foreach (var trxxx in fromRelated)
                                {
                                    var toTrxxx = toTransactions.FirstOrDefault(
                                        p => p.Product_Id == trxxx.Product_Id && p.RelatedTransactionId == toTrx.Id && p.SysK == uow.SysK);

                                    if (toTrxxx != null)
                                    {
                                        toTrxxx.Quantity += trxxx.Quantity;
                                        toTrxxx.TotalBeforeDiscont += trxxx.TotalBeforeDiscont;
                                        toTrxxx.DiscountPercent =
                                            (toTrxxx.DiscountPercent + trxxx.DiscountPercent) / 2;
                                        toTrxxx.DiscountValue += trxxx.DiscountValue;
                                        toTrxxx.TotalPrice += trxxx.TotalPrice;
                                        toTrxxx.TotalCost += trxxx.TotalCost;
                                        toTrxxx.QuantityPrinted += trxxx.QuantityPrinted;
                                        toTrxxx.QuantityToPrint += trxxx.QuantityToPrint;
                                        toTrxxx.KitchenPrinded = true;
                                        toTrxxx.CreatedDate = trxxx.CreatedDate;
                                        toTrxxx.LastModifiedDate = DateTime.Now;
                                    }

                                    trxxx.IsDeleted = true;
                                }
                            }
                        }
                        else
                        {
                            trx.sale_bill_Id = toBillId;
                            trx.No = ++MaxTransactionNo;
                        }

                        isExist = false;
                        isHaveRelatedTrx = false;
                    }

                    uow.db.SaveChanges();

                    #endregion

                    #region Bills Totals Merge

                    var NewBill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == toBill.Id && p.IsDeleted != true && p.SysK == uow.SysK);

                    NewBill.DiscountValue = (NewBill.DiscountValue ?? 0) + (FromBill.DiscountValue ?? 0);
                    NewBill.DiscountPercent = ((NewBill.DiscountPercent ?? 0) + (FromBill.DiscountPercent ?? 0)) / 2;
                    NewBill.Total = (NewBill.Total ?? 0) + (FromBill.Total ?? 0);
                    NewBill.TotalAfterDiscount = (NewBill.TotalAfterDiscount ?? 0) + (FromBill.TotalAfterDiscount ?? 0);
                    NewBill.FinalValue = (NewBill.FinalValue ?? 0) + (FromBill.FinalValue ?? 0);
                    NewBill.Service = (NewBill.Service ?? 0) + (FromBill.Service ?? 0);
                    NewBill.ChargingCost = (NewBill.ChargingCost ?? 0) + (FromBill.ChargingCost ?? 0);
                    NewBill.Paid += FromBill.Paid;
                    NewBill.Rest += FromBill.Rest;
                    NewBill.CashPaid = (NewBill.CashPaid ?? 0) + (FromBill.CashPaid ?? 0);
                    NewBill.VisaPaid = (NewBill.VisaPaid ?? 0) + (FromBill.VisaPaid ?? 0);
                    NewBill.RestPaid = (NewBill.RestPaid ?? 0) + (FromBill.RestPaid ?? 0);
                    NewBill.TotalAfterService = (NewBill.TotalAfterService ?? 0) + (FromBill.TotalAfterService ?? 0);
                    NewBill.TotalAfterVat = (NewBill.TotalAfterVat ?? 0) + (FromBill.TotalAfterVat ?? 0);
                    NewBill.VatPercent = ((NewBill.VatPercent ?? 0) + (FromBill.VatPercent ?? 0)) / 2;
                    NewBill.VatValue = (NewBill.VatValue ?? 0) + (FromBill.VatValue ?? 0);
                    NewBill.paymentTypeId = NewBill.VisaPaid > 0 ? 2 : 1;
                    NewBill.LastModifiedDate = DateTime.Now;
                    NewBill.SysK = uow.SysK;

                    uow.db.SaveChanges();

                    FromBill.IsDeleted = true;
                    FromBill.LastModifiedDate = DateTime.Now;
                    uow.db.SaveChanges();

                    #endregion

                    return Json(new
                    {
                        success = true,
                        message = $"تم نقل الحساب من الطاولة {FromBill.tbl_Tables.Name} إلى الطاولة {toBill.tbl_Tables.Name} بنجاح"
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost]
        public ActionResult GetTranslateOrderFromTableToOtherTableDetails(string fromBillId, string toBillId)
        {
            try
            {
                var user = User as CustomPrincipal;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var FromBill = uow.db.tbl_SaleBills.FirstOrDefault(b => b.SysK == user.SK && b.IsDeleted != true && b.TableId == fromBillId &&
                    b.IsDone != true && b.is_refund != true);

                    var toBill = uow.db.tbl_SaleBills.FirstOrDefault(b => b.SysK == user.SK && b.IsDeleted != true && b.TableId == toBillId &&
                    b.IsDone != true && b.is_refund != true);

                    TransferBillFromTableToOther model = new TransferBillFromTableToOther()
                    {
                        FromNo = FromBill.Count,
                        ToNo = toBill.Count,

                        TotalFrom = FromBill.FinalValue ?? 0,
                        TotalTo = toBill.FinalValue ?? 0,

                        DateFrom = FromBill.Date != null ? FromBill.Date.ToString("yyyy/MM/dd HH:mm:ss") : "",
                        DateTo = toBill.Date != null ? toBill.Date.ToString("yyyy/MM/dd HH:mm:ss") : ""
                    };

                    return Json(new
                    {
                        data = model,
                        success = true,
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GetDivideBillDetails(string TableId)
        {
            try
            {
                var user = User as CustomPrincipal;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var oldBill = uow.db.tbl_SaleBills.FirstOrDefault(b => b.SysK == user.SK && b.IsDeleted != true && b.TableId == TableId &&b.IsDone != true && b.is_refund != true);
                    var oldBillTransactions = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.sale_bill_Id == oldBill.Id && p.SysK == uow.SysK).OrderBy(p => p.No).ToList();

                    if(oldBill.FinalValue == 0)
                        return Json(new
                        {
                            message = Messages.NoBalanceOnInvoice,
                            success = false,
                        });

                    decimal servicePercent = (oldBill.Service.Value / oldBill.TotalAfterDiscount.Value) * 100;
                    DivideBill divideBill = new DivideBill()
                    {
                        Total = Math.Round(oldBill.Total.Value, 1, MidpointRounding.AwayFromZero).ToString(),
                        Paid = Math.Round(oldBill.Paid.Value, 1, MidpointRounding.AwayFromZero).ToString(),
                        OldDiscountPercentage = Math.Round(oldBill.DiscountPercent.Value, 1, MidpointRounding.AwayFromZero).ToString(),
                        NewDiscountPercentage = Math.Round(oldBill.DiscountPercent.Value, 1, MidpointRounding.AwayFromZero).ToString(),
                        OldVatPercent = Math.Round(oldBill.VatPercent.Value, 1, MidpointRounding.AwayFromZero).ToString(),
                        NewVatPercent = Math.Round(oldBill.VatPercent.Value, 1, MidpointRounding.AwayFromZero).ToString(),
                        OldsalaServicePercent = Math.Round(servicePercent, 1, MidpointRounding.AwayFromZero).ToString(),
                        NewsalaServicePercent = Math.Round(servicePercent, 1, MidpointRounding.AwayFromZero).ToString()
                    };
                    foreach (var item in oldBillTransactions) 
                    {
                        SaleBilltransactionsModel saleBilltransactionsModel = new SaleBilltransactionsModel()
                        {
                            Id = item.Id,
                            Name = item.Name,
                            Unit = item.tbl_units.Name,
                            UnitPrice = item.UnitPrice?.ToString("F2"),
                            Quantity = item.Quantity?.ToString("F2"),
                            TotalBeforeDiscound = item.TotalBeforeDiscont?.ToString("F2"),
                            Final = item.TotalPrice?.ToString("F2"),
                        };
                        divideBill.tbl_Sale_Bill_Transactions.Add(saleBilltransactionsModel);
                    }
                    

                    return Json(new
                    {
                        Data = divideBill,
                        success = true,
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.ToString()
                });
            }
        }
  
        [HttpPost]
        public async Task<JsonResult> SaveDivideBill(string OriginalTableId, int PaymentType, string SalaId, string TableId , bool IsCash , DivideBill divideBill, 
            List<SaleBilltransactionsModel> OldModel,
            List<SaleBilltransactionsModel> NewModel, decimal? _CashPaid, decimal? _VisaPaid)
        {
            try
            {
                var user = User as CustomPrincipal;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                   Functions f = new Functions(uow.db);
                    SessionBusiness sessionBusiness = new SessionBusiness(uow);
                    SaleBillBusiness billBusiness = new SaleBillBusiness(uow);

                    var OldModel2 = OldModel ??  new List<SaleBilltransactionsModel>();
                    var NewModel2 = NewModel ?? new List<SaleBilltransactionsModel>();

                    List<SaleBillTransactionDto> saleBillTransactions = new List<SaleBillTransactionDto>();

                    decimal CashPaid = _CashPaid ?? 0, VisaPaid = _VisaPaid??0;
                    var oldBillId = GetBillIdByTableId(OriginalTableId);
                    var oldModelIds = OldModel2.Select(x => x.Id).ToList();
                    var newModelIds = NewModel2.Select(x => x.Id).ToList();

                    var oldBillTransactions = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.sale_bill_Id == oldBillId && p.SysK == uow.SysK && oldModelIds.Contains(p.Id)).OrderBy(p => p.No).ToList();
                    var newBillTransactions = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.sale_bill_Id == oldBillId && p.SysK == uow.SysK && newModelIds.Contains(p.Id)).OrderBy(p => p.No).ToList(); ;
                  
                    int oldNo = 1, No = 1;

                    switch (PaymentType)
                    {
                        case 1:
                             CashPaid = Math.Round(decimal.Parse(divideBill.NewFinal), 4).removeZeros();
                            break;
                        case 2:
                             VisaPaid = Math.Round(decimal.Parse(divideBill.NewFinal), 4).removeZeros();
                            break;
                        case 3:
                            CashPaid = Math.Round(_CashPaid??0, 4).removeZeros();
                            VisaPaid = Math.Round(_VisaPaid??0, 4).removeZeros();
                            break;
                    }

                    #region Edit Old Bill
                    salebillparams OldBillParams = new salebillparams()
                    {
                        total = decimal.Parse(divideBill.Total),
                        discountPercent = decimal.Parse(divideBill.OldDiscountPercentage),
                        discountValue = decimal.Parse(divideBill.OldDiscountAmount),
                        totalAfterDiscount = decimal.Parse(divideBill.Total) - decimal.Parse(divideBill.OldDiscountAmount),
                        vatPercent = decimal.Parse(divideBill.OldVatPercent),
                        vatValue = decimal.Parse(divideBill.OldVatAmount),
                        totalAfterVat = decimal.Parse(divideBill.Total) - decimal.Parse(divideBill.OldDiscountAmount) + decimal.Parse(divideBill.OldVatAmount),
                        service = decimal.Parse(divideBill.OldsalaServiceAmount),
                        totalAfterService = decimal.Parse(divideBill.Total) - decimal.Parse(divideBill.OldDiscountAmount)
                                            + decimal.Parse(divideBill.OldVatAmount)
                                            + decimal.Parse(divideBill.OldsalaServiceAmount),
                        finalValue = decimal.Parse(divideBill.Total) - decimal.Parse(divideBill.OldDiscountAmount)
                                     + decimal.Parse(divideBill.OldVatAmount)
                                     + decimal.Parse(divideBill.OldsalaServiceAmount),
                        paid = decimal.Parse(divideBill.Total) - decimal.Parse(divideBill.OldDiscountAmount)
                               + decimal.Parse(divideBill.OldVatAmount)
                               + decimal.Parse(divideBill.OldsalaServiceAmount),
                        rest = 0
                    };

                    var OldBill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == oldBillId && p.IsDeleted == false && p.SysK == uow.SysK);

                    var Oldperm = uow.db.tbl_stock_permissions
                        .FirstOrDefault(p => p.ConstraintRowId == oldBillId && p.IsDeleted == false && p.SysK == uow.SysK);

                    #region Soft Delete Old Stock Permission Info
                    if (Oldperm != null)
                    {
                        foreach (var info in Oldperm.tbl_stock_permissions_info.Where(p => p.IsDeleted == false))
                        {
                            info.IsDeleted = true;
                        }
                    }
                    #endregion

                    #region Soft Delete Old Transactions
                    foreach (var trx in OldBill.tbl_sale_bill_transactions.Where(p => p.IsDeleted == false))
                    {
                        trx.IsDeleted = true;
                    }
                    #endregion

                    uow.db.SaveChanges();

                    #region Update Bill Totals
                    OldBill.Date = OldBill.Date;
                    OldBill.Total = OldBillParams.total;
                    OldBill.DiscountPercent = OldBillParams.discountPercent;
                    OldBill.DiscountValue = OldBillParams.discountValue;
                    OldBill.TotalAfterDiscount = OldBillParams.totalAfterDiscount;
                    OldBill.Service = OldBillParams.service;
                    OldBill.TotalAfterService = OldBillParams.totalAfterService;
                    OldBill.VatPercent = OldBillParams.vatPercent;
                    OldBill.VatValue = OldBillParams.vatValue;
                    OldBill.TotalAfterVat = OldBillParams.totalAfterVat;
                    OldBill.ChargingCost = OldBillParams.chargingCost;
                    OldBill.FinalValue = OldBillParams.finalValue;

                    OldBill.CashPaid =
                        OldBill.paymentTypeId == 2
                            ? OldBill.CashPaid
                            : (OldBill.VisaPaid == null || OldBill.VisaPaid == 0)
                                ? OldBillParams.finalValue
                                : (OldBillParams.finalValue - OldBill.VisaPaid);

                    OldBill.VisaPaid =
                        OldBill.paymentTypeId == 2
                            ? OldBill.VisaPaid
                            : (OldBill.VisaPaid == null || OldBill.VisaPaid == 0)
                                ? 0
                                : OldBill.VisaPaid;

                    OldBill.RestPaid =
                        OldBill.paymentTypeId == 1
                            ? 0
                            : (OldBillParams.finalValue - OldBill.CashPaid - OldBill.VisaPaid);

                    OldBill.Paid = OldBillParams.paid;
                    OldBill.Rest = OldBillParams.rest;

                    uow.db.SaveChanges();

                    #endregion

                    #region Re-Insert Transactions
                    foreach (var trx in oldBillTransactions.OrderBy(p => p.RelatedTransactionId).ToList())
                    {
                        uow.db.tbl_sale_bill_transactions.AddOrUpdate(new tbl_sale_bill_transactions
                        {
                            Id = trx.Id,
                            sale_bill_Id = oldBillId,
                            No = oldNo,
                            Product_Id = trx.Product_Id,
                            ComponentId = trx.ComponentId,
                            Name = trx.Name,
                            UnitId = trx.UnitId,
                            UnitPrice = trx.UnitPrice,
                            Quantity = trx.Quantity,
                            TotalBeforeDiscont = trx.TotalBeforeDiscont,
                            DiscountPercent = trx.DiscountPercent,
                            DiscountValue = trx.DiscountValue,
                            TotalPrice = trx.TotalPrice,
                            RelatedTransactionId = trx.RelatedTransactionId,
                            QuantityToPrint = trx.QuantityToPrint,
                            QuantityPrinted = trx.QuantityPrinted,
                            KitchenPrinded = true,
                            UnitCost = trx.UnitCost,
                            TotalCost = trx.TotalCost,
                            Notes = trx.Notes,
                            EMenuTransactionId = trx.EMenuTransactionId,
                            IsDeleted = false,
                            SysK = uow.SysK
                        });

                        uow.db.SaveChanges();

                        if (Oldperm != null)
                        {
                            f.InsertStockPermissionInfo(
                                Oldperm.Id,
                                trx.Product_Id == null ? trx.ComponentId : null,
                                trx.Product_Id == null ? null : trx.Product_Id,
                                oldNo,
                                0,
                                trx.Quantity ?? 0,
                                trx.UnitId,
                                trx.Id,
                                user.UserId,
                                user.SK
                            );
                        }

                        oldNo++;
                    }
                    #endregion

                    #endregion

                    #region Edit New Bill
                    foreach (var trx in newBillTransactions.Where(p => p.RelatedTransactionId == null).ToList())
                    {
                        saleBillTransactions.Add(new SaleBillTransactionDto()
                        {
                            ItemId = trx.Product_Id,
                            ComponentID = trx.ComponentId,
                            DiscountPercent = trx.DiscountPercent ?? 0,
                            DiscountValue = trx.DiscountValue ?? 0,
                            name = trx.Name,
                            notes = trx.Notes,
                            Quantity = trx.Quantity ?? 1,
                            relatedTrxID = null,
                            RowNo = No,
                            UnitId = trx.UnitId,
                            UnitPrice = trx.UnitPrice ?? 0,
                            KitchenPrinded = true,
                            QuantityPrinted = trx.QuantityPrinted ?? 1,
                            Quantitytoprint = trx.QuantityToPrint ?? 0,
                            CreatedDate = DateTime.Now,

                        });
                        No++;
                    }

                    List<SaleBillTransactionDto> saleBillAdditions = new List<SaleBillTransactionDto>();
                    foreach (var trx in newBillTransactions.Where(p => p.RelatedTransactionId != null).ToList())
                    {
                        saleBillAdditions.Add(new SaleBillTransactionDto()
                        {
                            Id = trx.Id,
                            ItemId = trx.Product_Id,
                            ComponentID = trx.ComponentId,
                            DiscountPercent = trx.DiscountPercent ?? 0,
                            DiscountValue = trx.DiscountValue ?? 0,
                            name = trx.Name,
                            notes = trx.Notes,
                            Quantity = trx.Quantity ?? 1,
                            relatedTrxID = trx.RelatedTransactionId,
                            RowNo = No,
                            RelatedItemId = null,
                            RelatedRowNo = null,
                            UnitPrice = trx.UnitPrice ?? 0,
                            UnitId = trx.UnitId,
                            KitchenPrinded = true,
                            QuantityPrinted = trx.QuantityPrinted ?? 1,
                            Quantitytoprint = trx.QuantityToPrint ?? 0,
                            CreatedDate = DateTime.Now,

                        });
                        No++;
                    }
                    // Add Or Edit SaleBill
                    var perm = uow.db.tbl_stock_permissions
                        .FirstOrDefault(p => p.ConstraintRowId == OldBill.Id);

                    if (perm == null)
                        throw new Exception("Stock permission not found for old bill.");

                    SaleBillDto billDto = new SaleBillDto()
                    {
                        Id = Guid.NewGuid().ToString(),
                        BillDate = DateTime.Now,
                        StoreId = perm.store_id,
                        type = 2,
                        Printed = false,
                        User_Id = user.UserId,
                        BranchId = (int) uow.BranchId,
                        Session_Id = await sessionBusiness.GetCurrentSessionId(),

                        Client_Id = OldBill.Client_Id,
                        Client_Name = OldBill.Client_Name,
                        Client_Phone = OldBill.Client_Phone,
                        Client_Address = OldBill.Client_Address,

                        Total = Math.Round(decimal.Parse(divideBill.NewTotal), 4).removeZeros(),
                        DiscountPercent = Math.Round(decimal.Parse(divideBill.NewDiscountPercentage), 4).removeZeros(),
                        DiscountValue = Math.Round(decimal.Parse(divideBill.NewDiscountAmount), 4).removeZeros(),
                        Service = Math.Round(decimal.Parse(divideBill.NewsalaServiceAmount), 2).removeZeros(),
                        VatPercent = Math.Round(decimal.Parse(divideBill.NewVatPercent), 4).removeZeros(),
                        VatValue = Math.Round(decimal.Parse(divideBill.NewVatAmount), 2).removeZeros(),
                        ChargingCost = 0,
                        FinalValue = Math.Round(decimal.Parse(divideBill.NewFinal), 4).removeZeros(),
                        CashPaid = CashPaid,
                        VisaPaid = VisaPaid,
                        RestPaid = Math.Round(decimal.Parse(divideBill.NewFinal) - (CashPaid) - (VisaPaid), 4).removeZeros(),
                        Paid = Math.Round(decimal.Parse(divideBill.NewFinal), 4).removeZeros(),
                        Rest = 0,

                        kitchenprinted = true,
                        paymentTypeId = 1,
                        Is_Cash = IsCash,
                        SalaCaptinId = OldBill.SalaCaptinId,
                        TableId = TableId != null ? TableId : OldBill.TableId,
                        IsDone = TableId != null ? false : true,
                        CountIsSessionNotTimes = uow.db.tbl_branches.FirstOrDefault(b => b.IsDeleted != true && b.SysK == uow.SysK && b.Id == uow.BranchId).CountIsSessionNotTimes,
                        UseBillTypeInDailyCounts = uow.db.tbl_cashier_machines.FirstOrDefault(b => b.IsDeleted != true && b.SysK == uow.SysK && b.Name == "ServerMachine").UseBillTypeInDailyCounts,

                        Transactions = saleBillTransactions,
                        Additions = saleBillAdditions,
                        IsRefund = false,
                        CreatedDate = DateTime.Now,
                        CreatedUserId = user.UserId
                    };


                    var saleBill = await billBusiness.AddEditSaleBillAsync(null, uow.SysK, billDto);


                    #endregion

                    return Json(new
                    {
                        success = true,
                    });
                }
            }
            catch (Exception ex)
            
            {
                return Json(new
                {
                    success = false,
                    message = ex.ToString()
                });
            }
        }

        [HttpPost]
        public JsonResult SetPersonCount(string TableId, int Count)
        {
            try
            {
                var user = User as CustomPrincipal;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var Bill = uow.db.tbl_SaleBills.FirstOrDefault(b => b.SysK == user.SK && b.IsDeleted != true && b.TableId == TableId &&
                    b.IsDone != true && b.is_refund != true);

                    if (Bill != null)
                    {
                        Bill.PersonsCount = Count;
                        Bill.LastModifiedDate = DateTime.Now;

                        uow.db.SaveChanges();
                        return Json(new
                        {
                            success = true,
                        });
                    }
                    else 
                    {
                        return Json(new
                        {
                            success = false,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.ToString()
                });
            }
        }
     
        public string GetBillIdByTableId(string TableId) 
        {
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                    var BillId = uow.db.tbl_SaleBills.FirstOrDefault(b => b.SysK == user.SK && b.IsDeleted != true && b.TableId == TableId &&
                    b.IsDone != true && b.is_refund != true);

                return BillId.Id;
            }
        }
        public async Task<ActionResult> GetAdditionByProductId(string ProductId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var productBusiness = new ProductBusiness(uow);

                var _data = await productBusiness.GetProductAdditions(ProductId);
                return Json(new { success = true, data = _data }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region Deleted Orders Report
        [PermissionFilterAttribute(91)]
        [HttpGet]
        public async Task<ActionResult> DeletedOrdersReport(
            int? BranchId,
            string search = "",
            SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var hasUseAllBranchesPermission =
                    user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);

                var selectedBranchId = hasUseAllBranchesPermission
                    ? (BranchId ?? uow.BranchId)
                    : uow.BranchId;

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;
                ViewBag.BranchId = selectedBranchId;
                ViewBag.Branches = new SelectList(
                    hasUseAllBranchesPermission
                        ? dropDownBusiness.LoadBranches()
                        : dropDownBusiness.LoadBranches(uow.BranchId),
                    "Id",
                    "Name",
                    selectedBranchId);

                ViewBag.Search = search;
                ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
                ViewBag.SortDir = sortingDto?.Dir ?? true;

                return View();
            }
        }

        [PermissionFilterAttribute(91)]
        [HttpGet]
        public async Task<ActionResult> DeletedOrdersReport_Print(
            int? BranchId,
            string search = "",
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var billBusiness = new BillBusiness(uow);

                var hasUseAllBranchesPermission =
                    user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);

                if (!hasUseAllBranchesPermission)
                    BranchId = uow.BranchId;

                bool isArabic = langIndex != 1;
                var data = await billBusiness.GetDeletedOrdersReportAsync(BranchId, search, sortingDto, isArabic);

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
    #region Models
    public class SaleBilltransactionsModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Quantity { get; set; }
        public string UnitPrice { get; set; }
        public string TotalBeforeDiscound { get; set; }
        public string Final { get; set; }
    }
    public class TRansferTwoOrdersModel
    {
        public int? NewNo { get; set; }
        public int? OldNo { get; set; }

        public string OldDiscountPercentage { get; set; }
        public string OldDiscountValue { get; set; }

        public string OldVatPercent { get; set; }
        public string OldVatValue { get; set; }


        public string OldDeliveryService { get; set; }

        public decimal? firstServicePercent { get; set; }
        public string OldsalaServicePercent { get; set; }
        public string OldsalaServiceValue { get; set; }

        public string OldFinalValue { get; set; }
        public string OldPaidValue { get; set; }

        public string OldTotalitems { get; set; }
        public string OldTotalAddition { get; set; }


        public string NewDiscountPercentage { get; set; }
        public string NewDiscountValue { get; set; }


        public string NewDeliveryService { get; set; }
        public string NewDeliveryValue { get; set; }

        public string NewVatPercent { get; set; }
        public string NewVatValue { get; set; }

        public decimal? secondServicePercent { get; set; }
        public string NewsalaServicePercent { get; set; }
        public string NewsalaServiceValue { get; set; }

        public string NewFinalValue { get; set; }
        public string NewPaidValue { get; set; }

        public string NewTotalitems { get; set; }
        public string NewTotalAddition { get; set; }
        public List<tbl_sale_bill_transactions> oldBillTransactions { get; set; } = new List<tbl_sale_bill_transactions>();
        public List<tbl_sale_bill_transactions> newBillTransactions { get; set; } = new List<tbl_sale_bill_transactions>();
    }
    public class salebillparams
    {
        public string clientName { get; set; }
        public string tableId { get; set; }
        public string SalaCaptinId { get; set; }
        public decimal total { get; set; }
        public decimal discountPercent { get; set; }
        public decimal discountValue { get; set; }
        public decimal totalAfterDiscount { get; set; }
        public decimal service { get; set; }
        public decimal totalAfterService { get; set; }
        public decimal vatPercent { get; set; }
        public decimal vatValue { get; set; }
        public decimal totalAfterVat { get; set; }
        public decimal chargingCost { get; set; }
        public decimal finalValue { get; set; }
        public decimal paid { get; set; }
        public decimal rest { get; set; }
        public bool isCash { get; set; }
        public decimal? cashPaid { get; set; }
        public decimal? visaPaid { get; set; }
        public decimal? restPaid { get; set; }
        public int paymentTpyeId { get; set; }
    }
    public class BillPrintViewModel
    {
        public tbl_SaleBills Bill { get; set; }
        public List<tbl_sale_bill_transactions> Details { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string BranchName { get; set; }
        public string StoreName { get; set; }
        public string Date { get; set; }
    }
    public class OrderDto
    {
        public string Id { get; set; }
        public int Count { get; set; }
        public int CountPerSession { get; set; }
        public string Session_Id { get; set; }
        public string تاريخ { get; set; }
        public string وقت { get; set; }
        public string نوع { get; set; }
        public decimal قيمة { get; set; }
        public decimal مدفوع { get; set; }
        public decimal cashpaid { get; set; }
        public decimal VisaPaid { get; set; }
        public decimal rest { get; set; }
        public string كابتن { get; set; }
        public string طاولة { get; set; }
        public string اسم_الصافة { get; set; }
        public string زبون { get; set; }
        public string محمول { get; set; }
        public string عنوان { get; set; }
        public string رقم_الطاولة { get; set; }
        public string اسم_المستخدم { get; set; }
        public int MinutesElapsed { get; set; }
        public int HoursElapsed { get; set; }
        public DateTime _starttime { get; set; }
        public bool? Printed { get; set; }
    }
    public class DivideBill
    {
        public string Total { get; set; }
        public string Paid { get; set; }

        public string OldDiscountPercentage { get; set; }
        public string OldVatPercent { get; set; }
        public string OldsalaServicePercent { get; set; }

        public string OldDiscountAmount { get; set; }
        public string OldVatAmount { get; set; }
        public string OldsalaServiceAmount { get; set; }


        public string NewTotal { get; set; }

        public string NewDiscountPercentage { get; set; }
        public string NewVatPercent { get; set; }
        public string NewsalaServicePercent { get; set; }

        public string NewDiscountAmount { get; set; }
        public string NewVatAmount { get; set; }
        public string NewsalaServiceAmount { get; set; }

        public string NewFinal { get; set; }

        public List<SaleBilltransactionsModel> tbl_Sale_Bill_Transactions { get; set; } = new List<SaleBilltransactionsModel>();
    }


    public class ClientViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
        public decimal OpeningBalance { get; set; }
    }
    public class TransferBillFromTableToOther
    {
        public int FromNo { get; set; }
        public int ToNo { get; set; }

        public decimal TotalFrom { get; set; }
        public decimal TotalTo { get; set; }

        public string DateFrom { get; set; }
        public string DateTo { get; set; }
    }
    #endregion
}
