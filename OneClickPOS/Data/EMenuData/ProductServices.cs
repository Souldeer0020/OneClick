using DevExpress.Utils.OAuth.Provider;
using Newtonsoft.Json;
using OneClickPOS.Data.EMenuData.Business;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace OneClickPOS.Data.EMenuData
{
    public class ProductServices
    {
        ApiService service = new ApiService();
        public async Task<MenuProduct> AddProduct(int? ProductId, string ProductName, string ProductDescription, int MainCatId, int SubCatId, decimal price, string serial, List<ProductPrice> details = null)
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
                });

                var response = await service.PostDataAsync(url, jsonStr);
                if (response.IsSuccess)
                {
                    //List<MenuProduct> product = JsonConvert.DeserializeObject<List<MenuProduct>>(response.Result);
                    //return product.FirstOrDefault();
                    MenuProduct product = JsonConvert.DeserializeObject<MenuProduct>(response.Result);
                    return product;
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show( response.Result);
                    return null;
                }
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
            }
            return null;
        }

        public async Task<MenuProduct> EditProduct(int ProductId, string ProductName, string ProductDescription, int MainCatId, int SubCatId, decimal price, string serial, List<ProductPrice> details = null)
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
                });

                string responseString = await service.PutDataAsync(url, jsonStr);
                //List<MenuProduct> product = JsonConvert.DeserializeObject<List<MenuProduct>>(responseString);
                //return product.FirstOrDefault();
                MenuProduct product = JsonConvert.DeserializeObject<MenuProduct>(responseString);
                return product;

            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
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
                        System.Windows.Forms.MessageBox.Show(response.Result);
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
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<ProductPrice> EditProductPrice(int priceId, string title, decimal price, string productId, string parentId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuProducts/UpdateMenuProductPrice/{Program.EMenuSerial}";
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
                MainBusiness.ShowInternetErrorMessage(ex);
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
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<bool> DeleteProduct(int? ProductId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/MenuProducts/{ProductId}";
                string responseString = await service.DeleteDataAsync(url);
                //List<MenuProduct> product = JsonConvert.DeserializeObject<List<MenuProduct>>(responseString);
                return true;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return false;
            }
        }
    }
}
