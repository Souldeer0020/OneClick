using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace OneClickWebAndApi.Helpers
{
    public static class SMS
    {
        private const string SmsApiUrl = "https://zits.ddns.net:650/api/sms/send";
        private const string SecretKey = "1188";


        public static async Task<bool> SendSmsAsync(string phone, string message)
        {
            try
            {
                var payload = new
                {
                    Secret = SecretKey,
                    Messages = new[]
                    {
                        new { Phone = phone, Msg = message }
                    }
                };

                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
                };

                using (var client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromSeconds(30);

                    var json = JsonConvert.SerializeObject(payload);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(SmsApiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        // ممكن تعمل log للـ response هنا
                        return true;
                    }

                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SMS Error: {ex.Message}");
                return false;
            }
        }

        public static string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }
    }
}