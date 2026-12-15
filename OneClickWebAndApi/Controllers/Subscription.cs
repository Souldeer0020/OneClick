using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OneClickData.Models;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class SubscriptionController : Controller
    {
        public async Task<ActionResult> Index()
        {
            var currentUser = User as CustomPrincipal;
            if (currentUser != null)
            {
                var status = await SubscriptionHelper.GetUserAccessStatusAsync(currentUser);
                if (status.IsPendingRequest || status.IsSubscribed || status.IsBlocked)
                {
                    return RedirectToAction("GetRequestInfo");
                }
            }

            var pricingResult = await SubscriptionHelper.FetchServicePricingAsync();
            if (!string.IsNullOrWhiteSpace(pricingResult.Error))
                ViewBag.Error = pricingResult.Error;

            return View(pricingResult.Items);
        }

        public async Task<ActionResult> GetRequestInfo()
        {
            var requestInfo = new SubscriptionRequestInfoDto();

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var company = SubscriptionHelper.GetCurrentCompany(uow);
                if (company == null)
                {
                    ViewBag.Error = "تعذر تحديد بيانات الشركة الحالية.";
                    return View("GetRequestInfo", requestInfo);
                }

                var result = SubscriptionHelper.GetLatestCompanySubscription(uow, company.Id);
                if (result == null)
                {
                    ViewBag.Error = "لا يوجد طلب اشتراك مسجل حالياً.";
                    return View("GetRequestInfo", requestInfo);
                }

                requestInfo.RequestId = result.RequestId;
                requestInfo.Serial = result.Serial;
                requestInfo.LicenseTypeId = result.LicenseTypeId;
                requestInfo.PricingId = result.PricingId;
                requestInfo.StatusId = result.StatusId;
                requestInfo.CreatedDate = result.CreatedDate;

                var pricingResult = await SubscriptionHelper.FetchServicePricingAsync();
                var matchedPlan = pricingResult.Items.FirstOrDefault(p => p.Id == result.PricingId)
                    ?? pricingResult.Items.FirstOrDefault(p => p.LicenseTypeId == result.LicenseTypeId);
                if (matchedPlan != null)
                {
                    requestInfo.LicenseTypeName = matchedPlan.LicenseTypeName;
                    requestInfo.Price = matchedPlan.Price;
                }

                var apiResult = await SubscriptionHelper.FetchRequestInfoAsync(result.RequestId, result.Serial);
                if (apiResult.Data != null)
                {
                    int? previousStatusId = result.StatusId;
                    SubscriptionHelper.SyncSubscriptionStatusInDb(uow, result, apiResult.Data);
                    SubscriptionHelper.ApplyApiStatus(requestInfo, apiResult.Data);
                    if (previousStatusId != result.StatusId)
                        SubscriptionHelper.InvalidateAccessCache(User as CustomPrincipal);
                }
                else if (!string.IsNullOrWhiteSpace(apiResult.Error))
                {
                    ViewBag.Error = apiResult.Error;
                }
            }

            return View("GetRequestInfo", requestInfo);
        }

        //[NonAction]
        //public bool IsFreeTrial()
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var company = SubscriptionHelper.GetCurrentCompany(uow);
        //        return SubscriptionHelper.IsCompanyInFreeTrial(company);
        //    }
        //}

        //[NonAction]
        //public async Task<bool> IsSubscriptionActive()
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var company = SubscriptionHelper.GetCurrentCompany(uow);
        //        if (company == null)
        //            return false;

        //        var subscription = SubscriptionHelper.GetLatestCompanySubscription(uow, company.Id);
        //        if (subscription == null)
        //            return false;

        //        var apiResult = await SubscriptionHelper.FetchRequestInfoAsync(subscription.RequestId, subscription.Serial);
        //        SubscriptionHelper.SyncSubscriptionStatusInDb(uow, subscription, apiResult.Data);
        //        return SubscriptionHelper.EvaluateSubscriptionActive(subscription, apiResult.Data);
        //    }
        //}

        [HttpPost]
        public async Task<JsonResult> RequestSubscription(RequestSubscriptionDto model)
        {
            if (model == null || model.PricingId <= 0 || model.LicenseTypeId <= 0)
                return Json(new { success = false, message = "بيانات الباقة غير صحيحة." });

            if (string.IsNullOrWhiteSpace(model.UserFullName))
                return Json(new { success = false, message = "يرجى إدخال الاسم بالكامل." });

            if (string.IsNullOrWhiteSpace(model.UserPhone))
                return Json(new { success = false, message = "يرجى إدخال رقم الهاتف." });

            try
            {
                var currentUser = User as CustomPrincipal;

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var company = SubscriptionHelper.GetCurrentCompany(uow);
                    if (company == null)
                        return Json(new { success = false, message = "تعذر تحديد بيانات الشركة الحالية." });

                    var existingSubscription = SubscriptionHelper.GetLatestCompanySubscription(uow, company.Id);
                    if (existingSubscription != null)
                    {
                        var currentApiResult = await SubscriptionHelper.FetchRequestInfoAsync(existingSubscription.RequestId, existingSubscription.Serial);
                        SubscriptionHelper.SyncSubscriptionStatusInDb(uow, existingSubscription, currentApiResult.Data);
                        var currentState = SubscriptionHelper.EvaluateSubscriptionState(existingSubscription, currentApiResult.Data);

                        switch (currentState)
                        {
                            case SubscriptionState.Active:
                                return Json(new
                                {
                                    success = false,
                                    message = "اشتراكك الحالي سارٍ بالفعل ولا يحتاج إلى تسجيل طلب جديد.",
                                    redirectUrl = Url.Action("GetRequestInfo", "Subscription")
                                });
                                break;

                            case SubscriptionState.Pending:
                                return Json(new
                                {
                                    success = false,
                                    message = "يوجد طلب اشتراك قيد المراجعة أو التأكيد بالفعل.",
                                    redirectUrl = Url.Action("GetRequestInfo", "Subscription")
                                });
                                break;

                            case SubscriptionState.Blocked:
                                return Json(new
                                {
                                    success = false,
                                    message = "الاشتراك موقوف/محظور، يرجى مراجعة بيانات الاشتراك أو التواصل مع الدعم.",
                                    redirectUrl = Url.Action("GetRequestInfo", "Subscription")
                                });
                                break;
                                //case SubscriptionState.Expired:
                                //default:
                                //    // هنا الاشتراك منتهي (أو غير موجود)، فالمستخدم يقدر يكمل ويقدم طلب اشتراك/تجديد جديد
                                //    break;
                        }

                        //if (currentState != SubscriptionState.Expired)
                        //{
                        //    return Json(new
                        //    {
                        //        success = false,
                        //        message = "لديك طلب اشتراك مسجل بالفعل.",
                        //        redirectUrl = Url.Action("GetRequestInfo", "Subscription")
                        //    });
                        //}
                    }

                    var payload = new
                    {
                        Id = 0,
                        LicenseTypeId = model.LicenseTypeId,
                        PricingId = model.PricingId,
                        UserId = int.TryParse(currentUser?.UserId, out int parsedUid) ? parsedUid : (company.EMenuUserId ?? 0),
                        UserFullName = model.UserFullName.Trim(),
                        UserPhone = model.UserPhone.Trim()
                    };

                    string responseContent;
                    using (var client = SubscriptionHelper.CreateApiClient())
                    {
                        var jsonBody = JsonConvert.SerializeObject(payload);
                        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                        var response = await client.PostAsync("RequestMenuhatSubscription", content);
                        responseContent = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            return Json(new
                            {
                                success = false,
                                message = $"فشل إرسال طلب الاشتراك ({response.StatusCode})."
                            });
                        }
                    }

                    var parsed = ParseRequestSubscriptionResponse(responseContent);
                    string sysK = uow.SysK ?? company.SysK ?? string.Empty;

                    string safeSerial = parsed.Serial ?? string.Empty;
                    if (safeSerial.Length > 20)
                        safeSerial = safeSerial.Substring(0, 20);

                    if (existingSubscription != null)
                    {
                        // تحديث الصف الوحيد للشركة بدلاً من إضافة صف جديد عند التجديد بعد الانتهاء
                        existingSubscription.RequestId = parsed.RequestId;
                        existingSubscription.Serial = safeSerial;
                        existingSubscription.LicenseTypeId = model.LicenseTypeId;
                        existingSubscription.PricingId = model.PricingId;
                        existingSubscription.StatusId = parsed.StatusId ?? 2;
                        existingSubscription.LastModifiedDate = DateTime.Now;
                        existingSubscription.LastActionUserId = currentUser?.UserId ?? "0";
                        existingSubscription.IsDeleted = false;
                    }
                    else
                    {
                        int nextId = (uow.db.UserSubscriptions
                            .Where(s => s.SysK == sysK)
                            .Select(s => (int?)s.Id)
                            .Max() ?? 0) + 1;

                        var entity = new UserSubscription
                        {
                            Id = nextId,
                            SysK = sysK,
                            CompanyId = company.Id,
                            RequestId = parsed.RequestId,
                            Serial = safeSerial,
                            LicenseTypeId = model.LicenseTypeId,
                            PricingId = model.PricingId,
                            StatusId = parsed.StatusId ?? 2,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = currentUser?.UserId ?? "0",
                            IsDeleted = false
                        };

                        uow.db.UserSubscriptions.Add(entity);
                    }

                    uow.db.SaveChanges();

                    SubscriptionHelper.InvalidateAccessCache(currentUser);

                    return Json(new
                    {
                        success = true,
                        message = "تم إرسال طلب الاشتراك بنجاح.",
                        redirectUrl = Url.Action("GetRequestInfo", "Subscription")
                    });
                }
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                var validationErrors = string.Join(" | ", dbEx.EntityValidationErrors
                    .SelectMany(e => e.ValidationErrors)
                    .Select(e => $"{e.PropertyName}: {e.ErrorMessage}"));
                return Json(new { success = false, message = $"خطأ في التحقق من البيانات: {validationErrors}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"حدث خطأ أثناء إرسال الطلب: {ex.Message}" });
            }
        }

        private static (int RequestId, string Serial, int? StatusId) ParseRequestSubscriptionResponse(string responseContent)
        {
            if (string.IsNullOrWhiteSpace(responseContent))
                return (0, string.Empty, null);

            var trimmed = responseContent.Trim();
            if (int.TryParse(trimmed, out int rawId))
                return (rawId, string.Empty, null);

            var token = JToken.Parse(trimmed);
            JObject obj = token as JObject ?? (token as JArray)?.FirstOrDefault() as JObject;
            if (obj == null)
                return (0, string.Empty, null);

            JObject dataObj = obj["data"] as JObject ?? obj["Data"] as JObject ?? obj;

            int requestId = (int?)dataObj["requestId"]
                ?? (int?)dataObj["RequestId"]
                ?? (int?)dataObj["id"]
                ?? (int?)dataObj["Id"]
                ?? 0;

            string serial = (string)dataObj["serial"]
                ?? (string)dataObj["Serial"]
                ?? (string)obj["serial"]
                ?? (string)obj["Serial"]
                ?? string.Empty;

            int? statusId = (int?)dataObj["statusId"]
                ?? (int?)dataObj["StatusId"]
                ?? (int?)obj["statusId"]
                ?? (int?)obj["StatusId"];

            return (requestId, serial, statusId);
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }
    }

    public class ServicePricingDto
    {
        public int Id { get; set; }
        public int LicenseTypeId { get; set; }
        public string LicenseTypeName { get; set; }
        public decimal Price { get; set; }
    }

    public class SubscriptionRequestInfoDto
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public string Serial { get; set; }
        public int LicenseTypeId { get; set; }
        public string LicenseTypeName { get; set; }
        public int PricingId { get; set; }
        public decimal Price { get; set; }
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? SubscribeDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Notes { get; set; }
    }

    public class RequestSubscriptionDto
    {
        public int Id { get; set; }
        public int LicenseTypeId { get; set; }
        public int PricingId { get; set; }
        public string UserId { get; set; }
        public string UserFullName { get; set; }
        public string UserPhone { get; set; }
    }
}