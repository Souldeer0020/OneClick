using Newtonsoft.Json;
using OneClickPOS.Data.EMenuData.Business;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OneClickPOS.Data.EMenuData
{
    public class SubCategoryServices
    {
        ApiService service = new ApiService();
        public async Task<MenuSubCategory> AddSubCategory(int? CatId, string CatName, string CatDescription, int MainCatId, string serial)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuSubCategories/{serial}";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    id = 0,
                    name = CatName,
                    name_En = CatName,
                    menuCategoryId = MainCatId,
                    description = CatDescription,
                    description_En = CatDescription,
                    catOrder = 0,
                    photoURL = new { base64String = "" },
                });

                var response = await service.PostDataAsync(url, jsonStr);
                if (response.IsSuccess)
                {
                    Response<MenuSubCategory> root = JsonConvert.DeserializeObject<Response<MenuSubCategory>>(response.Result);
                    return root.data;
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show(response.Result);
                    return null;

                }
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<MenuSubCategory> EditSubCategory(int CatId, string CatName, string CatDescription, int MainCatId, string serial)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuSubCategories/{CatId}?serial={serial}";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    name = CatName,
                    name_En = CatName,
                    menuCategoryId = MainCatId,
                    description = CatDescription,
                    description_En = CatDescription,
                    catOrder = 0,
                });

                string responseString = await service.PutDataAsync(url, jsonStr);
                Response<MenuSubCategory> root = JsonConvert.DeserializeObject<Response<MenuSubCategory>>(responseString);
                return root.data;                    
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<MenuSubCategoryView> GetSubCategory(int? CatId, int MenuCategoryId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuSubCategories/{CatId}?MenuCategoryId={MenuCategoryId}";
                string responseString = await service.GetDataAsync(url);
                Response<MenuSubCategoryView> root = JsonConvert.DeserializeObject<Response<MenuSubCategoryView>>(responseString);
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
