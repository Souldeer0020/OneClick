using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OneClickWebApi.Data.ImportantFunctions
{
    public static class RestHelper
    {
        public static async Task<string> CallRestService(string baseAddress, string resourcePath, HttpMethod method, HttpContent content = null)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseAddress);

                HttpResponseMessage response = null;
                if (method == HttpMethod.Get)

                {
                    response = await client.GetAsync(resourcePath);
                }
                else if (method == HttpMethod.Post)
                {
                    response = await client.PostAsync(resourcePath, content);
                }
                else if (method == HttpMethod.Put)
                {
                    response = await client.PutAsync(resourcePath, content);
                }
                else if (method == HttpMethod.Delete)
                {
                    response = await client.DeleteAsync(resourcePath);
                }

                if (response != null && response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    return responseContent;
                }
                else
                {
                    return null;
                }
            }
        }

    }

    public class Status
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public bool Error { get; set; }
        public List<object> ValidationErrors { get; set; }
    }

    public class Data
    {
        public string Message { get; set; }
        public int Code { get; set; }
        public int RefId { get; set; }
    }

    public class SendSMSResponse
    {
        public Status Status { get; set; }
        public Data Data { get; set; }
    }
    public class SendSMSResponseToWattsApp
    {
        public int Id { get; set; }
        public int AppId { get; set; }
        public string phone { get; set; }
        public string SK { get; set; }
        public DateTime Date { get; set; }
        public bool Verified { get; set; }
        public int UserId { get; set; }
        public string App { get; set; }


    }
}
