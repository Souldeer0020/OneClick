using Newtonsoft.Json;
using OneClickPOS.Data.EMenuData.Business;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OneClickPOS.Data.EMenuData
{
    public class UserServices
    {
        ApiService service = new ApiService();
      
        public async Task<UserAddress> GetUserAddress()
        {
            try
            {
                var url = $"{Constants.baseUrl}/UsersAddress/GetByUserId";
                string responseString = await service.GetDataAsync(url);
                UserAddressRoot root = JsonConvert.DeserializeObject<UserAddressRoot>(responseString);
                return root.result != null && root.result.Count > 0 ? root.result[0] : null;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }
    }
}
