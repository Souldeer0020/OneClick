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
    public class SubCategoryServices : BaseService
    {
        Functions f;
        ApiService service;
        public SubCategoryServices(UnitOfWork uow) : base(uow)
        {
            f = new Functions(CS);
            service = new ApiService(uow);
        }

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
                    return null;
                }
            }
            catch (Exception ex)
            {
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
                return null;
            }
        }
    }
    public class MenuSubCategory
    {
        public int? id { get; set; }
        public int no { get; set; }
        public string name { get; set; }
        public string name_En { get; set; }
        public int menuId { get; set; }
        public int menuCategoryId { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public int catOrder { get; set; }
        public string photoURL { get; set; }
        public bool? isDeleted { get; set; }
    }

    public class MenuSubCategoryView
    {
        public int? id { get; set; }
        public int rowNo { get; set; }
        public int no { get; set; }
        public string menuSubCategoryName { get; set; }
        public string menuSubCategoryName_En { get; set; }
        public int menuId { get; set; }
        public int menuCategoryId { get; set; }
        public string menuCategoryName { get; set; }
        public string menuCategoryName_En { get; set; }
        public string clientName { get; set; }
        public string clientName_En { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public int catOrder { get; set; }
        public string photoURL { get; set; }

    }
}
