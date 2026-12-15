using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OneClickBusiness.Base;
using OneClickData.Models;
using OneClickWebAndApi.Controllers;
using OneClickWebAndApi.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Caching;

namespace OneClickWebAndApi.Helpers
{
    public static class SubscriptionHelper
    {
        public const string BaseUrl = "https://customers.zahran4it.com/";
        private const string PricingCacheKey = "SubscriptionServicePricing_5";
        private static readonly TimeSpan AccessCacheDuration = TimeSpan.FromHours(6);

        #region جلب آخر طلب اشتراك للشركة
        public static UserSubscription GetLatestCompanySubscription(UnitOfWork uow, int companyId)
        {
            if (uow == null)
                return null;

            return uow.db.UserSubscriptions.Where(s => s.CompanyId == companyId && s.IsDeleted != true && s.SysK == uow.SysK).OrderByDescending(s => s.Id).FirstOrDefault();
        }
        #endregion

        #region التحقق هل الشركة ما زالت داخل الفترة المجانية
        public static bool IsCompanyInFreeTrial(tbl_Company company)
        {
            if (company == null || !company.CreatedDate.HasValue)
                return false;

            double daysPassed = (DateTime.Today - company.CreatedDate.Value.Date).TotalDays;
            return daysPassed < 7;
        }
        #endregion

        #region جلب أسعار الباقات 
        public static async Task<(List<ServicePricingDto> Items, string Error)> FetchServicePricingAsync()
        {
            var cache = HttpRuntime.Cache;
            if (cache != null && cache[PricingCacheKey] is List<ServicePricingDto> cachedPricing && cachedPricing.Count > 0)
                return (cachedPricing, null);

            try
            {
                using (var client = CreateApiClient(30))
                {
                    var response = await client.GetAsync($"GetServicePricing/{5}").ConfigureAwait(false);
                    if (!response.IsSuccessStatusCode)
                        return (new List<ServicePricingDto>(), $"فشل جلب البيانات: {response.StatusCode}");

                    var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var items = JsonConvert.DeserializeObject<List<ServicePricingDto>>(responseContent) ?? new List<ServicePricingDto>();

                    if (cache != null && items.Count > 0)
                    {
                        cache.Insert(
                            PricingCacheKey,
                            items,
                            null,
                            DateTime.UtcNow.Add(AccessCacheDuration),
                            Cache.NoSlidingExpiration,
                            CacheItemPriority.Normal,
                            null);
                    }

                    return (items, null);
                }
            }
            catch (Exception ex)
            {
                return (new List<ServicePricingDto>(), $"حدث خطأ أثناء الاتصال: {ex.Message}");
            }
        }
        #endregion

        #region جلب حالة طلب الاشتراك 
        public static async Task<(ApiRequestStatusDto Data, string Error)> FetchRequestInfoAsync(int requestId, string serial)
        {
            try
            {
                using (var client = CreateApiClient(30))
                {
                    var serialParam = Uri.EscapeDataString(serial ?? string.Empty);
                    var response = await client.GetAsync($"GetRequestInfo/{requestId}/{serialParam}").ConfigureAwait(false);

                    if (!response.IsSuccessStatusCode)
                        return (null, $"فشل جلب البيانات: {response.StatusCode}");

                    var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    
                    if (string.IsNullOrWhiteSpace(responseContent))
                        return (null, null);

                    var token = JToken.Parse(responseContent);

                    var obj = token as JObject ?? (token as JArray)?.FirstOrDefault() as JObject;
                    
                    return (obj?.ToObject<ApiRequestStatusDto>(), null);
                }
            }
            catch (Exception ex)
            {
                return (null, $"حدث خطأ أثناء الاتصال: {ex.Message}");
            }
        }
        #endregion

        public static bool EvaluateSubscriptionActive(UserSubscription subscription, ApiRequestStatusDto apiData)
        {
            return EvaluateSubscriptionState(subscription, apiData) == SubscriptionState.Active;
        }

        #region تقييم حالة اشتراك الشركة بناءً على StatusId و StatusName و ExpireDate من الـ API
        public static SubscriptionState EvaluateSubscriptionState(UserSubscription subscription, ApiRequestStatusDto apiData)
        {
            DateTime? expireDate = IsValidDate(apiData.ExpireDate) ? apiData.ExpireDate : (DateTime?)null;
            string statusLower = (apiData.StatusName ?? string.Empty).Trim().ToLowerInvariant();

            if (apiData.StatusId == 4 || statusLower == "license blocked")
                return SubscriptionState.Blocked;

            if (apiData.StatusId == 3 || statusLower == "license expired")
                return SubscriptionState.Expired;

            if (apiData.StatusId == 2 || statusLower == "need confirmation")
                return SubscriptionState.Pending;

            if (expireDate.HasValue)
                return expireDate.Value.Date >= DateTime.Today ? SubscriptionState.Active : SubscriptionState.Expired;

            return SubscriptionState.Pending;
        }
        #endregion

        public static async Task<(bool HasAccess, bool IsTrialEnded)> CheckUserAccessAsync(CustomPrincipal user)
        {
            var status = await GetUserAccessStatusAsync(user).ConfigureAwait(false);
            return (status.HasAccess, status.IsTrialEnded);
        }

        public static async Task<SubscriptionAccessStatus> GetUserAccessStatusAsync(CustomPrincipal user)
        {
            // الجزء ده بيعمل كاش مؤقت على مستوى الطلب الواحد (Per-Request Cache)
            #region عشان لو فحصت صلاحية الاشتراك (SubscriptionAccessStatus) لنفس المستخدم والفرع أكتر من مرة أثناء نفس الـ HTTP Request، متعيدش الحساب أو الاستعلام تاني.
            string cacheKey = GetAccessCacheKey(user);
            var currentItems = HttpContext.Current?.Items;
            if (currentItems != null && currentItems[cacheKey] is SubscriptionAccessStatus requestStatus)
                return requestStatus;
            #endregion

            #region الجزء ده بيضيف طبقة كاش ثانية على مستوى السيرفر كله (HttpRuntime.Cache) بعد ما فشل الكاش المؤقت الخاص بالطلب الواحد (HttpContext.Current.Items).

            var cache = HttpRuntime.Cache;
            if (cache != null && cache[cacheKey] is SubscriptionAccessStatus cachedStatus && cachedStatus.HasAccess)
            {
                if (currentItems != null)
                    currentItems[cacheKey] = cachedStatus;
                return cachedStatus;
            }
            #endregion

            SubscriptionAccessStatus resultStatus;

            using (var uow = UnitOfWorkHelper.Create(user))
            {
                var company = GetCurrentCompany(uow);

                var subscription = GetLatestCompanySubscription(uow, company.Id);

                if (subscription != null)
                {
                    var apiResult = await FetchRequestInfoAsync(subscription.RequestId, subscription.Serial).ConfigureAwait(false);

                    SyncSubscriptionStatusInDb(uow, subscription, apiResult.Data);
                    
                    var state = EvaluateSubscriptionState(subscription, apiResult.Data);

                    if (state == SubscriptionState.Active)
                    {
                        var pricingResult = await FetchServicePricingAsync().ConfigureAwait(false);
                        var pricing = pricingResult.Items.FirstOrDefault(p => p.Id == subscription.PricingId) ?? pricingResult.Items.FirstOrDefault(p => p.LicenseTypeId == subscription.LicenseTypeId);

                        DateTime? endDate = IsValidDate(apiResult.Data.ExpireDate) ? apiResult.Data.ExpireDate : (DateTime?)null;

                        resultStatus = new SubscriptionAccessStatus
                        {
                            HasAccess = true,
                            IsSubscribed = true,
                            PlanName = pricing?.LicenseTypeName ?? GetFallbackPlanName(subscription.LicenseTypeId),
                            EndDate = endDate
                        };
                        DateTime? expiryBoundary = endDate.HasValue ? endDate.Value.Date.AddDays(1) : (DateTime?)null;
                        CacheAccessGranted(cache, cacheKey, resultStatus, expiryBoundary);
                    }
                    else if (state == SubscriptionState.Pending)
                    {
                        cache?.Remove(cacheKey);
                        resultStatus = new SubscriptionAccessStatus
                        {
                            HasAccess = false,
                            IsPendingRequest = true,
                            IsTrialEnded = false
                        };
                    }
                    else if (state == SubscriptionState.Blocked)
                    {
                        cache?.Remove(cacheKey);
                        resultStatus = new SubscriptionAccessStatus
                        {
                            HasAccess = false,
                            IsBlocked = true,
                            IsPendingRequest = false,
                            IsTrialEnded = false
                        };
                    }
                    else
                    {
                        cache?.Remove(cacheKey);
                        resultStatus = new SubscriptionAccessStatus
                        {
                            HasAccess = false,
                            IsPendingRequest = false,
                            IsTrialEnded = false
                        };
                    }
                }
                else
                {
                    bool inFreeTrial = IsCompanyInFreeTrial(company);
                    if (inFreeTrial)
                    {
                        int daysPassed = company.CreatedDate.HasValue
                            ? Math.Max(0, (int)(DateTime.Today - company.CreatedDate.Value.Date).TotalDays)
                            : 0;

                        DateTime? trialEnd = company.CreatedDate.HasValue
                            ? company.CreatedDate.Value.Date.AddDays(7)
                            : (DateTime?)null;

                        resultStatus = new SubscriptionAccessStatus
                        {
                            HasAccess = true,
                            IsFreeTrial = true,
                            RemainingTrialDays = Math.Max(0, 7 - daysPassed),
                            EndDate = trialEnd
                        };

                        CacheAccessGranted(cache, cacheKey, resultStatus, trialEnd);
                    }
                    else
                    {
                        cache?.Remove(cacheKey);
                        resultStatus = new SubscriptionAccessStatus { HasAccess = false, IsTrialEnded = true };
                    }
                }
            }

            if (currentItems != null)
                currentItems[cacheKey] = resultStatus;

            return resultStatus;
        }
 
        #region تحديث حاله الاشتراك في الداتا بيز بناء علي الرد من ال API
        public static void SyncSubscriptionStatusInDb(UnitOfWork uow, UserSubscription subscription, ApiRequestStatusDto apiData)
        {
            if (uow == null || subscription == null || apiData == null || apiData.StatusId <= 0)
                return;

            if (subscription.StatusId == apiData.StatusId)
                return;

            subscription.StatusId = apiData.StatusId;
            subscription.LastModifiedDate = DateTime.Now;
            subscription.LastActionUserId = uow.UserId;     

            uow.db.SaveChanges();
        }
        #endregion

        #region تحديث كائن البيانات في الذاكرة
        public static void ApplyApiStatus(SubscriptionRequestInfoDto target, ApiRequestStatusDto apiData)
        {
            if (target == null || apiData == null)
                return;

            if (apiData.StatusId > 0) target.StatusId = apiData.StatusId;

            if (!string.IsNullOrWhiteSpace(apiData.StatusName)) target.StatusName = apiData.StatusName;

            if (IsValidDate(apiData.SubscribeDate))
            {
                target.SubscribeDate = apiData.SubscribeDate;
                target.StartDate = apiData.SubscribeDate;
            }

            if (IsValidDate(apiData.ExpireDate))
            {
                target.ExpireDate = apiData.ExpireDate;
                target.EndDate = apiData.ExpireDate;
            }
        }
        #endregion

        #region Helper Functions
        public static string GetFallbackPlanName(int licenseTypeId)
        {
            switch (licenseTypeId)
            {
                case 1: return "شهري";
                case 2: return "ربع سنوي";
                case 3: return "نصف سنوي";
                case 4: return "سنوي";
                default: return string.Empty;
            }
        }
        public static HttpClient CreateApiClient(int timeoutSeconds = 30)
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };

            return new HttpClient(handler)
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = TimeSpan.FromSeconds(timeoutSeconds)
            };
        }
        public static tbl_Company GetCurrentCompany(UnitOfWork uow)
        {
            if (uow == null)
                return null;

            return uow.db.tbl_branches.Find(uow.BranchId, uow.SysK)?.tbl_Company
                ?? uow.db.tbl_Company.FirstOrDefault(c => c.SysK == uow.SysK && c.IsDeleted != true);
        }
        private static bool IsValidDate(DateTime dt)
        {
            return dt.Year > 1900;
        }
        private static string GetAccessCacheKey(CustomPrincipal user)
        {
            return $"SubscriptionAccess_{user?.SK}_{user?.BranchId}";
        }
        private static void CacheAccessGranted(Cache cache, string cacheKey, SubscriptionAccessStatus status, DateTime? boundaryLocal)
        {
            if (cache == null || status == null)
                return;

            TimeSpan ttl = AccessCacheDuration;
            if (boundaryLocal.HasValue)
            {
                TimeSpan remaining = boundaryLocal.Value - DateTime.Now;
                if (remaining <= TimeSpan.Zero)
                    return;

                if (remaining < ttl)
                    ttl = remaining;
            }

            cache.Insert(
                cacheKey,
                status,
                null,
                DateTime.UtcNow.Add(ttl),
                Cache.NoSlidingExpiration,
                CacheItemPriority.Normal,
                null);
        }
        public static void InvalidateAccessCache(CustomPrincipal user)
        {
            if (user == null)
                return;

            HttpRuntime.Cache?.Remove(GetAccessCacheKey(user));
        }
        #endregion
    }

    public class ApiRequestStatusDto
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public DateTime SubscribeDate { get; set; }
        public DateTime ExpireDate { get; set; }
    }

    public enum SubscriptionState
    {
        Active,
        Pending,
        Expired,
        Blocked
    }

    public class SubscriptionAccessStatus
    {
        public bool HasAccess { get; set; }
        public bool IsTrialEnded { get; set; }
        public bool IsFreeTrial { get; set; }
        public bool IsSubscribed { get; set; }
        public bool IsPendingRequest { get; set; }
        public bool IsBlocked { get; set; }
        public int RemainingTrialDays { get; set; }
        public string PlanName { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
