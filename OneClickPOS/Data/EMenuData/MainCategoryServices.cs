using Newtonsoft.Json;
using OneClickPOS.Data.EMenuData.Business;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OneClickPOS.Data.EMenuData
{
    public class MainCategoryServices
    {
        ApiService service = new ApiService();
        public async Task<MenuMainCategory> AddMainCategory(int? CatId, string CatName, string CatDescription, string serial)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuMainCategories/{serial}";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    id = 0,
                    name = CatName,
                    name_En = CatName,
                    description = CatDescription ?? "",
                    description_En = CatDescription ?? "",
                    photoURL = new { base64String = "" },
                });
               
                var response = await service.PostDataAsync(url, jsonStr);
                if (response.IsSuccess)
                {
                    MainCategoryRoot root = JsonConvert.DeserializeObject<MainCategoryRoot>(response.Result);
                    return root.result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<MenuMainCategory> EditMainCategory(int CatId, string CatName, string CatDescription, string serial)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuMainCategories/{CatId}";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    id = CatId,
                    name = CatName,
                    name_En = CatName,
                    description = CatDescription ?? "",
                    description_En = CatDescription ?? "",
                    catOrder = 0,
                });
                
                string responseString = await service.PutDataAsync(url, jsonStr);
                MainCategoryRoot root = JsonConvert.DeserializeObject<MainCategoryRoot>(responseString);
                return root.result;
            }
            catch (Exception ex)
            {
                
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<MenuMainCategoryView> GetMainCategory(int? CatId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuMainCategories/{CatId}";
                string responseString = await service.GetDataAsync(url);
                Response<MenuMainCategoryView> root = JsonConvert.DeserializeObject<Response<MenuMainCategoryView>>(responseString);
                return root.data;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }
    }
}
