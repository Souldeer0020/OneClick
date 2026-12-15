using Newtonsoft.Json;
using OneClickBusiness.Base;
using OneClickData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.MenuhatBusiness.Menuhat
{
    public class MainCategoryServices : BaseService
    {
        Functions f;
        ApiService service;
        public MainCategoryServices(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            service = new ApiService(uow);
        }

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
                    return root.result ?? root.data;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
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
                return null;
            }
        }
    }
    public class MenuMainCategory
    {
        public int? id { get; set; }
        public int no { get; set; }
        public int menuId { get; set; }
        public string name { get; set; }
        public string name_En { get; set; }
        public string photoURL { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public int catOrder { get; set; }
        public bool? isDeleted { get; set; }
    }
    public class MainCategoryRoot
    {
        public string status { get; set; }
        public string message { get; set; }
        public MenuMainCategory result { get; set; }
        public MenuMainCategory data { get; set; }
        public int? totalCount { get; set; }
    }
    public class MenuMainCategoryView
    {
        public int? id { get; set; }
        public int rowNo { get; set; }
        public int no { get; set; }
        public int menuId { get; set; }
        public string clientName { get; set; }
        public string clientName_En { get; set; }
        public string menuMainCategoryName { get; set; }
        public string menuMainCategoryName_En { get; set; }
        public string photoURL { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public int catOrder { get; set; }
    }
}
