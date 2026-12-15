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
    public class ProductServices : BaseService
    {
        Functions f;
        ApiService service;
        public ProductServices(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            service = new ApiService(uow);
        }

        public async Task<MenuProduct> AddProduct(int? ProductId, string ProductName, string ProductDescription, int MainCatId, int SubCatId, decimal price, string serial, List<ProductPrice> details = null, List <ProductAdditionDto> additions = null)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuProducts/AddMenuProduct/{serial}";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    id = 0,
                    name = ProductName,
                    name_En = ProductName,
                    menuCategoryId = MainCatId,
                    menuSubCategoryId = SubCatId,
                    price = price,
                    haveMoreInfo = details?.Count > 0 == true,
                    description = ProductDescription,
                    description_En = ProductDescription,
                    photoURL = new { base64String = "" },
                    details = details ?? new List<ProductPrice>(),
                    additions = additions ?? new List<ProductAdditionDto>()
                });

                var response = await service.PostDataAsync(url, jsonStr);
                if (response.IsSuccess)
                {
                    MenuProduct product = JsonConvert.DeserializeObject<MenuProduct>(response.Result);
                    return product;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
            }
            return null;
        }

        public async Task<MenuProduct> EditProduct(int ProductId, string ProductName, string ProductDescription, int MainCatId, int SubCatId, decimal price, string serial, List<ProductPrice> details = null, List<ProductAdditionDto> additions = null)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuProducts/UpdateMenuProduct/{ProductId}";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    id = ProductId,
                    name = ProductName,
                    name_En = ProductName,
                    menuCategoryId = MainCatId,
                    menuSubCategoryId = SubCatId,
                    price = price,
                    haveMoreInfo = details?.Count > 0 == true,
                    description = ProductDescription,
                    description_En = ProductDescription,
                    photoURL = new { base64String = "" },
                    details = details ?? new List<ProductPrice>(),
                    additions = additions ?? new List<ProductAdditionDto>()
                });

                string responseString = await service.PutDataAsync(url, jsonStr);
                MenuProduct product = JsonConvert.DeserializeObject<MenuProduct>(responseString);
                return product;

            }
            catch (Exception ex)
            {
            }
            return null;
        }

        public async Task<ProductPrice> AddProductPrice(int? MainProductId, string title, decimal price, string productId, string parentId)
        {
            try
            {
                if (MainProductId != null)
                {
                    var url = $"{Constants.baseUrl}/MenuProducts/AddMenuProductPrice?MenuProductId={MainProductId}";
                    var jsonStr = JsonConvert.SerializeObject(new
                    {
                        id = 0,
                        title,
                        title_En = title,
                        price,
                        oneClickParentId = parentId,
                        oneClickProductId = productId,
                    });

                    var response = await service.PostDataAsync(url, jsonStr);
                    if (response.IsSuccess)
                    {
                        ProductRoot product = JsonConvert.DeserializeObject<ProductRoot>(response.Result);
                        return product.result;
                    }
                    else
                    {
                        return null;
                    }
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

        public async Task<ProductPrice> EditProductPrice(int priceId, string title, decimal price, string productId, string parentId, string MenueSerial)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuProducts/UpdateMenuProductPrice/{MenueSerial}";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    id = priceId,
                    title,
                    title_En = title,
                    price,
                    oneClickParentId = parentId,
                    oneClickProductId = productId,
                });

                string responseString = await service.PutDataAsync(url, jsonStr);
                ProductRoot product = JsonConvert.DeserializeObject<ProductRoot>(responseString);
                return product.result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<MenuProduct> GetProduct(int? ProductId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuProducts/AddMenuProduct/{ProductId}";
                string responseString = await service.GetDataAsync(url);
                List<MenuProduct> product = JsonConvert.DeserializeObject<List<MenuProduct>>(responseString);
                return product.FirstOrDefault();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> DeleteProduct(int? ProductId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuProducts/{ProductId}";
                string responseString = await service.DeleteDataAsync(url);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
    public class MenuProduct
    {
        public int? id { get; set; }
        public int no { get; set; }
        public string name { get; set; }
        public string name_En { get; set; }
        public int menuCategoryId { get; set; }
        public int menuSubCategoryId { get; set; }
        public decimal? price { get; set; }
        public string photoURL { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public bool haveMoreInfo { get; set; }
        public List<ProductPrice> details { get; set; }
    }
    public class ProductRoot
    {
        public string status { get; set; }
        public Message message { get; set; }
        public ProductPrice result { get; set; }
        public int? totalCount { get; set; }
    }

    public class ProductPrice
    {
        public int? id { get; set; }
        public string title { get; set; }
        public string title_En { get; set; }
        public string oneClickParentId { get; set; }
        public string oneClickProductId { get; set; }
        public decimal price { get; set; }
    }
    public class Message
    {
        public string name { get; set; }
        public string value { get; set; }
        public bool resourceNotFound { get; set; }
        public object searchedLocation { get; set; }
    }
    public class ProductAdditionDto
    {
        public int id { get; set; } = 0;
        public string name { get; set; }
        public string name_En { get; set; }
        public decimal price { get; set; }
    }
}
