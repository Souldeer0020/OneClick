using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OneClickPOS.Data.EMenuData
{
    public class Constants
    {
        //public static string baseUrl = "http://zits.ddns.net:500/api";
        public static string baseUrl = "http://192.168.1.150:500/api"; 
    }

    public class ApiService
    {
        private static readonly HttpClient client;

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

        //public async Task<string> PutDataAsync(string url, string jsonData)
        //{
        //    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

        //    using (var request = new HttpRequestMessage(HttpMethod.Post, url))
        //    {
        //        request.Content = content;
        //        request.Headers.Add("X-HTTP-Method-Override", "PUT");
        //        request.Headers.Add("X-Method-Override", "PUT");

        //        HttpResponseMessage response = await client.SendAsync(request);
        //        response.EnsureSuccessStatusCode();
        //        return await response.Content.ReadAsStringAsync();
        //    }
        //}

        public async Task<string> DeleteDataAsync(string url)
        {
            //var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.DeleteAsync(url);
            //response.EnsureSuccessStatusCode();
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
                var db = new OneClickData.Models.Entities(Program.CS);
                string url = "https://api.zahran4it.com/api/Contact";
                var clients = db.tbl_clients.Where(p => p.Is_customer == true && p.SeeYou != true).ToList();

                // 1. تحويل القيم بأمان مع مراعاة نوع الحقل الأصلي
                int userMenuId = 0;
                if (Program.currentCompany != null)
                    int.TryParse(Program.currentCompany.EMenuId?.ToString(), out userMenuId);

                int userId = 0;
                if (Program.currentCompany != null)
                    int.TryParse(Program.currentCompany.EMenuUserId?.ToString(), out userId);

                int cityId = Program.EMenu != null ? Program.EMenu.cityId : 0;
                int govId = Program.EMenu != null ? Program.EMenu.governmentId : 0;

                // 2. بناء القائمة مع مطابقة الـ Swagger (clientId كـ string)
                var lst = clients.Select((x, i) => new
                {
                    mobile = x.client_phone ?? "",
                    name = x.client_name ?? "",
                    address = x.client_address ?? "",
                    userMenuId = userMenuId,
                    userId = userId,
                    clientId = x.Id.ToString(),
                    cityId = cityId,
                    governmentId = govId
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
                            // المقارنة هنا تتم بتحويل الطرفين لـ string تجنباً لاختلاف الأنواع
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
                        System.Windows.Forms.MessageBox.Show(ex.Message);
                        break;
                    }
                }
            });
        }
    }
}
