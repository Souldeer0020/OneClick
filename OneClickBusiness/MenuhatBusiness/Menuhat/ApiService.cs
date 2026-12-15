using OneClickBusiness.Base;
using OneClickData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.MenuhatBusiness.Menuhat
{
    public class Constants
    {
       // public static string baseUrl = "https://api.zahran4it.com/api";

        //public static string baseUrl = "http://zits.ddns.net:500/api";
          public static string baseUrl = "http://192.168.1.150:500/api";
    }

    public class ApiService : BaseService
    {
        private static readonly HttpClient client;
        Functions f;

        public ApiService(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        static ApiService()
        {
            if (client == null)
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            }
        }

        public async Task<string> GetDataAsync(string url)
        {
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public class ApiResult
        {
            public bool IsSuccess { get; set; }
            public int StatusCode { get; set; }
            public string Result { get; set; }
            public string Message
            {
                get
                {
                    if (string.IsNullOrWhiteSpace(Result))
                        return string.Empty;

                    try
                    {
                        var obj = Newtonsoft.Json.Linq.JObject.Parse(Result);
                        if (obj["message"] != null)
                        {
                            return obj["message"].ToString();
                        }
                    }
                    catch
                    {

                    }
                    return Result;
                }
            }
        }
        public async Task<ApiResult> PostDataAsync(string url, string jsonData)
        {
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync(url, content);

            string body = await response.Content.ReadAsStringAsync();

            return new ApiResult
            {
                IsSuccess = response.IsSuccessStatusCode,
                StatusCode = (int)response.StatusCode,
                Result = body
            };
        }
        public async Task<ApiResult> NewPutDataAsync(string url, string jsonData)
        {
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PutAsync(url, content);

            string body = await response.Content.ReadAsStringAsync();

            return new ApiResult
            {
                IsSuccess = response.IsSuccessStatusCode,
                StatusCode = (int)response.StatusCode,
                Result = body
            };
        }

        public async Task<string> PutDataAsync(string url, string jsonData)
        {
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PutAsync(url, content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> DeleteDataAsync(string url)
        {
            HttpResponseMessage response = await client.DeleteAsync(url);
            return await response.Content.ReadAsStringAsync();
        }

        public void setToken(string token)
        {
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task publish()
        {
            await Task.Run(async () =>
            {
                var db = new OneClickData.Models.Entities(CS);
                string url = "https://api.zahran4it.com/api/Contact";
                var clients = db.tbl_clients.Where(p => p.Is_customer == true && p.SeeYou != true).ToList();

                var currentCompany = db.tbl_branches.Find(Uow.BranchId, Uow.SysK).tbl_Company;

                int userMenuId = 0;
                if (currentCompany != null)
                    int.TryParse(currentCompany.EMenuId?.ToString(), out userMenuId);

                int userId = 0;
                if (currentCompany != null)
                    int.TryParse(currentCompany.EMenuUserId?.ToString(), out userId);

                var lst = clients.Select((x, i) => new
                {
                    mobile = x.client_phone ?? "",
                    name = x.client_name ?? "",
                    address = x.client_address ?? "",
                    userMenuId = userMenuId,
                    userId = userId,
                    clientId = x.Id.ToString(),
                }).ToList();

                int times = lst.Count / 100;
                int reminder = lst.Count % 100;
                if (reminder > 0) times += 1;

                for (int i = 0; i < times; i++)
                {
                    try
                    {
                        var currentPage = lst.Skip(100 * i).Take(100).ToList();
                        var jsonStr = Newtonsoft.Json.JsonConvert.SerializeObject(currentPage);
                        await PostDataAsync(url, jsonStr);

                        foreach (var item in currentPage)
                        {
                            var cl = clients.FirstOrDefault(p => p.Id.ToString() == item.clientId);
                            if (cl != null)
                            {
                                cl.SeeYou = true;
                            }
                        }
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        break;
                    }
                }
            });
        }
    }
}
