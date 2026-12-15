using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class PartnersManagerController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Index(string Search = "", int pageIndex = 1, SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var partnersBusiness = new PartnersBusiness(uow);
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = Search?.Trim()
                };

                var result = await partnersBusiness.GetAllPartnersAsync(dto, sortingDto);

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.Id,
                            x.PartnerCode,
                            x.PartnerName,
                            x.Phone,
                            x.Address,
                            SharePercentage = x.SharePercentage.ToString("G29"),
                            OpenBalance = x.OpenBalance.ToString("N2"),
                            TotalDeposits = x.TotalDeposits.ToString("N2"),
                            TotalWithdrawals = x.TotalWithdrawals.ToString("N2"),
                            NetBalance = x.NetBalance.ToString("N2"),
                            x.Notes
                        }),
                        totalCount = result.TotalCounts,
                        summary = new
                        {
                            PartnersCount = result.Summary?.PartnersCount ?? result.TotalCounts,
                            TotalOpenBalance = result.Summary?.TotalOpenBalance.ToString("N2") ?? "0.00",
                            TotalDeposits = result.Summary?.TotalDeposits.ToString("N2") ?? "0.00",
                            TotalWithdrawals = result.Summary?.TotalWithdrawals.ToString("N2") ?? "0.00",
                            TotalNetBalance = result.Summary?.TotalNetBalance.ToString("N2") ?? "0.00",
                            TotalSharePercentage = result.Summary?.TotalSharePercentage.ToString("G29") ?? "0"
                        },
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }

        [HttpGet]
        public async Task<ActionResult> IndexForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var partnersBusiness = new PartnersBusiness(uow);
                PartnerDTO model = new PartnerDTO();

                if (!string.IsNullOrEmpty(id))
                {
                    model = await partnersBusiness.GetPartnerByIdAsync(id) ?? new PartnerDTO();
                }
                else
                {
                    model.PartnerCode = await partnersBusiness.GetNextPartnerCodeAsync();
                    if (string.IsNullOrWhiteSpace(model.PartnerCode))
                    {
                        model.PartnerCode = "P-01";
                    }
                }

                return PartialView("_IndexForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SavePartner(PartnerDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.PartnerName))
                {
                    return Json(new { success = false, message = "يرجى إدخال اسم الشريك" });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var partnersBusiness = new PartnersBusiness(uow);
                    dto.UserId = uow.UserId;

                    if (string.IsNullOrWhiteSpace(dto.PartnerCode))
                    {
                        dto.PartnerCode = await partnersBusiness.GetNextPartnerCodeAsync();
                        if (string.IsNullOrWhiteSpace(dto.PartnerCode))
                        {
                            dto.PartnerCode = "P-01";
                        }
                    }

                    await partnersBusiness.AddEditPartnerAsync(dto);

                    return Json(new
                    {
                        success = true,
                        message = string.IsNullOrEmpty(dto.Id) ? "تمت إضافة الشريك بنجاح" : "تم تعديل بيانات الشريك بنجاح"
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeletePartner(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return Json(new { success = false, message = "معرف الشريك مطلوب" });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var partnersBusiness = new PartnersBusiness(uow);
                    var result = await partnersBusiness.DeletePartnerAsync(id);

                    if (result)
                    {
                        return Json(new { success = true, message = Messages.DeletedSuccessfully });
                    }
                    return Json(new { success = false, message = "تعذر حذف الشريك" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult> TransactionForm(string partnerId = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                ViewBag.Safes = new SelectList(dropDownBusiness.LoadMoneySafes(), "Id", "Name");

                var model = new PartnerTrxDTO
                {
                    PartnerId = partnerId,
                    TrxDate = DateTime.Now,
                    TrxType = 1
                };

                if (!string.IsNullOrEmpty(partnerId))
                {
                    var partnersBusiness = new PartnersBusiness(uow);
                    var p = await partnersBusiness.GetPartnerByIdAsync(partnerId);
                    ViewBag.PartnerName = p?.PartnerName ?? "";
                }
                else
                {
                    var partnersBusiness = new PartnersBusiness(uow);
                    var partnersRes = await partnersBusiness.GetAllPartnersAsync(new PaginationDTO { Page = 1, PageSize = 1000 });
                    ViewBag.Partners = new SelectList(partnersRes.Data, "Id", "PartnerName");
                }

                return PartialView("_TransactionForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveTransaction(PartnerTrxDTO dto, string SafeId = null)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.PartnerId))
                {
                    return Json(new { success = false, message = "يرجى تحديد الشريك" });
                }

                if (dto.Amount <= 0)
                {
                    return Json(new { success = false, message = "يرجى إدخال مبلغ صحيح أكبر من الصفر" });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var partnersBusiness = new PartnersBusiness(uow);
                    dto.UserId = uow.UserId;
                    dto.Session_Id = uow.SessionId;

                    if (!string.IsNullOrWhiteSpace(SafeId))
                    {
                        dto.SafeId = SafeId;
                        dto.safes = new List<SafesDTO>
                        {
                            new SafesDTO { SafeId = SafeId, Notes = dto.Notes }
                        };
                    }

                    await partnersBusiness.AddPartnerTransactionAsync(dto);

                    return Json(new { success = true, message = "تم تسجيل الحركة المالية بنجاح" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetPartnerTransactions(string partnerId)
        {
            try
            {
                if (string.IsNullOrEmpty(partnerId))
                {
                    return Json(new { success = false, message = "معرف الشريك مطلوب" }, JsonRequestBehavior.AllowGet);
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var partnersBusiness = new PartnersBusiness(uow);
                    var partner = await partnersBusiness.GetPartnerByIdAsync(partnerId);
                    var trxs = await partnersBusiness.GetPartnerTransactionsAsync(partnerId);

                    return Json(new
                    {
                        success = true,
                        partner = partner != null ? new
                        {
                            partner.Id,
                            partner.PartnerCode,
                            partner.PartnerName,
                            partner.Phone,
                            partner.SharePercentage,
                            OpenBalance = partner.OpenBalance.ToString("N2")
                        } : null,
                        data = trxs.Select(x => new
                        {
                            x.Id,
                            x.No,
                            TrxDate = x.TrxDate.ToString("yyyy-MM-dd"),
                            x.TrxType,
                            x.TrxTypeName,
                            Amount = x.Amount.ToString("N2"),
                            x.Notes,
                            x.SafeName
                        })
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetNextPartnerCode()
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var partnersBusiness = new PartnersBusiness(uow);
                    var code = await partnersBusiness.GetNextPartnerCodeAsync();
                    return Json(new { success = true, code = code }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        #region Partners Report
        [HttpGet]
        public ActionResult PartnersReport(
            string Search = "",
            SortingDto sortingDto = null)
        {
            ViewBag.Search = Search;
            ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
            ViewBag.SortDir = sortingDto?.Dir ?? true;

            return View();
        }

        [HttpGet]
        public async Task<ActionResult> PartnersReport_Print(
            string Search = "",
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var partnersBusiness = new PartnersBusiness(uow);

                bool isArabic = langIndex != 1;
                var data = await partnersBusiness.GetPartnersReportAsync(Search, sortingDto, isArabic);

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
