using Newtonsoft.Json;
using OneClickData.Models;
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
    public class EMenuServices
    {
        ApiService service = new ApiService();
        public int progressVal = 0;
        public async Task<EMenu> AddMenu(string MenuName, int GovernmentId, int CityId, int FieldId, TimeSpan start, TimeSpan end, string Address, decimal lat, decimal lng)
        {
            try
            {
                var url = $"{Constants.baseUrl}/ClientsMenus";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    id = 0,
                    clientName = MenuName,
                    clientName_En = MenuName,
                    governmentId = GovernmentId,
                    cityId = CityId,
                    address = Address,
                    address_En = Address,
                    fieldId = FieldId,
                    orderConditionId = 1,
                    latitude = lat,
                    longitude = lng,
                    notes = "",
                    fromTime = start,
                    toTime = end,
                    logoURL = new { base64String = "", },
                    pdfURL = new { base64String = "", },
                    isVisable = true
                });

                var response = await service.PostDataAsync(url, jsonStr);
                Response<EMenu> res = JsonConvert.DeserializeObject<Response<EMenu>>(response.Result);

                Program.EMenu = res.data;
                return res.data;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<EMenu> EditMenu(int menuId, string MenuName, int GovernmentId, int CityId, int FieldId, TimeSpan start, TimeSpan end, string Address, decimal lat, decimal lng)
        {
            try
            {
                var url = $"{Constants.baseUrl}/ClientsMenus/{menuId}";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    clientName = MenuName,
                    clientName_En = MenuName,
                    governmentId = GovernmentId,
                    cityId = CityId,
                    address = Address,
                    address_En = Address,
                    fieldId = FieldId,
                    orderConditionId = 1,
                    latitude = lat,
                    longitude = lng,
                    notes = "",
                    fromTime = start,
                    toTime = end,
                    logoURL = new { base64String = "", },
                    pdfURL = new { base64String = "", },
                    isVisable = true
                });

                string responseString = await service.PutDataAsync(url, jsonStr);
                Response<EMenu> res = JsonConvert.DeserializeObject<Response<EMenu>>(responseString);
                Program.EMenu = res.data;
                return res.data;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task<EMenu> GetMenu(string MenuId)
        {
            try
            {
                var url = $"{Constants.baseUrl}/ClientsMenus/{MenuId}";
                string responseString = await service.GetDataAsync(url);
                Response<EMenu> res = JsonConvert.DeserializeObject<Response<EMenu>>(responseString);
                Program.EMenu = res.data;
                Program.EMenuSerial = res.data?.serial;
                return res.data;
            }
            catch (Exception ex)
            {
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }

        public async Task UpdateMyMenu()
        {
            using (Entities db = new Entities(Program.CS))
            {
                int i = 0;
                decimal allCount = db.tbl_product.Where(p => p.SysK == Program.SysK).Count();
                MainCategoryServices mainCatSer = new MainCategoryServices ();
                SubCategoryServices subCatSer = new SubCategoryServices();
                ProductServices productSer = new ProductServices();

                await Task.Run(async () =>
                {
                    foreach (var itemMenu in db.ItemsMenus.Where(p => p.SysK == Program.SysK).ToList())
                    {
                        MenuMainCategory mainCategory;
                        if (itemMenu.EMenuMainCategoryId == null)
                        {
                            mainCategory = await mainCatSer.AddMainCategory(itemMenu.EMenuMainCategoryId, itemMenu.Name, string.Empty, Program.EMenuSerial);
                            itemMenu.EMenuMainCategoryId = mainCategory?.id;
                            db.SaveChanges();
                        }
                        else
                        {
                            mainCategory = await mainCatSer.EditMainCategory(itemMenu.EMenuMainCategoryId.Value, itemMenu.Name, string.Empty, Program.EMenuSerial);
                        }

                        // إذا فشل إنشاء أو جلب القسم الرئيسي لا يمكن المتابعة
                        if (itemMenu.EMenuMainCategoryId == null)
                            continue;

                        foreach (var category in db.tbl_categories.Where(p => p.MenuId == itemMenu.Id && p.SysK == Program.SysK).ToList())
                        {
                            MenuSubCategory subCategory = null;
                            if (category.EMenuSubCategoryId == null)
                            {
                                subCategory = await subCatSer.AddSubCategory(CatId: category.EMenuSubCategoryId, CatName: category.category_name, CatDescription: category.category_description, MainCatId: itemMenu.EMenuMainCategoryId.Value, serial: Program.EMenuSerial);
                                category.EMenuSubCategoryId = subCategory?.id;
                                db.SaveChanges();
                            }
                            else
                            {
                                if (category.IsDeleted == true)
                                {
                                    // DELETE CODE
                                }
                                else
                                {
                                    subCategory = await subCatSer.EditSubCategory(CatId: category.EMenuSubCategoryId.Value, CatName: category.category_name, CatDescription: category.category_description, MainCatId: itemMenu.EMenuMainCategoryId.Value, serial: Program.EMenuSerial);
                                    category.EMenuSubCategoryId = subCategory?.id;
                                    db.SaveChanges();
                                }
                            }

                     
        
                            if (category.EMenuSubCategoryId == null)
                                continue;

                            int mainCatId = itemMenu.EMenuMainCategoryId.Value;
                            int subCatId = category.EMenuSubCategoryId.Value;
                            // -------------------------------------------------------------

                            foreach (var product in db.tbl_product.Where(p => p.SysK == Program.SysK && p.Deleted != true && p.Category_Id == category.Id && p.parent_Id == null).ToList())
                            {
                                MenuProduct menuProduct = null;
                                i = i + 1;
                                if (product.EMenuProductId == null)
                                {
                                    menuProduct = await productSer.AddProduct(ProductId: product.EMenuProductId, ProductName: product.Name, ProductDescription: product.Description, MainCatId: mainCatId, SubCatId: subCatId, price: product.PriceList, serial: Program.EMenuSerial);
                                    var obj = db.tbl_product.Find(product.Id, Program.SysK);
                                    if (obj != null && menuProduct != null)
                                    {
                                        obj.EMenuProductId = menuProduct.id;
                                        db.SaveChanges();
                                    }
                                }
                                else
                                {
                                    if (product.Deleted == true)
                                    {
                                        await productSer.DeleteProduct(product.EMenuProductId);
                                    }
                                    else
                                    {
                                        menuProduct = await productSer.EditProduct(ProductId: product.EMenuProductId.Value, ProductName: product.Name, ProductDescription: product.Description, MainCatId: mainCatId, SubCatId: subCatId, price: product.PriceList, serial: Program.EMenuSerial);
                                    }
                                }

                                if (allCount > 0)
                                    progressVal = Convert.ToInt32((i / allCount) * 100);
                            }

                            foreach (var parent in db.tbl_products_parents.Where(p => p.SysK == Program.SysK && p.IsDeleted != true && p.CategoryId == category.Id).ToList())
                            {
                                var details = db.tbl_product.Where(p => p.SysK == Program.SysK && p.Deleted != true && p.parent_Id == parent.Id).Select(x => new ProductPrice
                                {
                                    id = x.EMenuProductId ?? 0,
                                    title = x.size_Id == null ? x.Name : x.tbl_sizes.SizeName,
                                    title_En = x.size_Id == null ? x.Name : x.tbl_sizes.SizeName,
                                    price = x.PriceList,
                                    oneClickParentId = x.parent_Id,
                                    oneClickProductId = x.Id,
                                }).ToList();

                                if (details.Count() > 0)
                                {
                                    if (parent.EMenuProductId == null)
                                    {
                                        MenuProduct menuParentProduct = (await productSer.AddProduct(ProductId: parent.EMenuProductId, ProductName: parent.Name, ProductDescription: string.Empty, MainCatId: mainCatId, SubCatId: subCatId, price: 0, serial: Program.EMenuSerial, details: details)) as MenuProduct;
                                        if (menuParentProduct != null)
                                        {
                                            parent.EMenuProductId = menuParentProduct.id;
                                            db.SaveChanges();

                                            foreach (var xxx in menuParentProduct.details)
                                            {
                                                if (xxx.oneClickProductId != null)
                                                {
                                                    var iitem = db.tbl_product.Find(xxx.oneClickProductId, Program.SysK);
                                                    if (iitem != null)
                                                    {
                                                        iitem.EMenuProductId = xxx.id;
                                                        db.SaveChanges();
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        MenuProduct menuProduct = await productSer.EditProduct(ProductId: parent.EMenuProductId.Value, ProductName: parent.Name, ProductDescription: string.Empty, MainCatId: mainCatId, SubCatId: subCatId, price: 0, serial: Program.EMenuSerial, details: details);
                                        if (menuProduct != null)
                                        {
                                            parent.EMenuProductId = menuProduct.id;
                                            db.SaveChanges();
                                        }

                                        var DeletedDetails = db.tbl_product.Where(p => p.SysK == Program.SysK && p.Deleted == true && p.parent_Id == parent.Id).ToList();
                                        foreach (var item in DeletedDetails)
                                        {
                                            await productSer.DeleteProduct(item.EMenuProductId);
                                        }
                                    }
                                }
                                else if (parent.EMenuProductId != null)
                                {
                                    await productSer.DeleteProduct(parent.EMenuProductId);
                                }
                            }
                        }
                        db.SaveChanges();
                    }
                });
            }
        }
    }
}
