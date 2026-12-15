using Newtonsoft.Json;
using OneClickBusiness.Base;
using OneClickData;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.MenuhatBusiness.Menuhat
{
    public class EMenuServices: BaseService
    {
        Functions f;
        ApiService service;
        public EMenuServices(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            service = new ApiService(uow);
        }

        public int progressVal = 0;

        public async Task<EMenu> AddMenu(string MenuName, int? GovernmentId, int? CityId, int FieldId, TimeSpan? start, TimeSpan? end, string Address, decimal? lat, decimal? lng)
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
                    isVisable = true,
                    deliverymthod = 3,
                    deliveryCompanyIds = Array.Empty<int>()
                });

                var response = await service.PostDataAsync(url, jsonStr);
                Response<EMenu> res = JsonConvert.DeserializeObject<Response<EMenu>>(response.Result);
                return res.data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<EMenu> EditMenu(int menuId, string MenuName, int GovernmentId, int CityId, int FieldId, TimeSpan? start, TimeSpan? end, string Address, decimal? lat, decimal? lng)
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
                return res.data;
            }
            catch (Exception ex)
            {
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
                return res.data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task UpdateMyMenu(string MenueSerial)
        {
            using (Entities db = new Entities(CS))
            {
                int i = 0;
                decimal allCount = db.tbl_product.Where(p => p.SysK == SysK).Count();

                MainCategoryServices mainCatSer = new MainCategoryServices(Uow);
                SubCategoryServices subCatSer = new SubCategoryServices(Uow);
                ProductServices productSer = new ProductServices(Uow);


                foreach (var itemMenu in db.ItemsMenus.Where(p => p.SysK == SysK).ToList())
                {
                    MenuMainCategory mainCategory;
                    if (itemMenu.EMenuMainCategoryId == null)
                    {
                        mainCategory = await mainCatSer.AddMainCategory(itemMenu.EMenuMainCategoryId, itemMenu.Name, string.Empty, MenueSerial);
                        itemMenu.EMenuMainCategoryId = mainCategory?.id;
                        db.SaveChanges();
                    }
                    else
                    {
                        mainCategory = await mainCatSer.EditMainCategory(itemMenu.EMenuMainCategoryId.Value, itemMenu.Name, string.Empty, MenueSerial);
                    }

                    if (itemMenu.EMenuMainCategoryId == null)
                        continue;

                    foreach (var category in db.tbl_categories.Where(p => p.MenuId == itemMenu.Id && p.SysK == SysK).ToList())
                    {
                        MenuSubCategory subCategory = null;
                        if (category.EMenuSubCategoryId == null)
                        {
                            subCategory = await subCatSer.AddSubCategory(CatId: category.EMenuSubCategoryId, CatName: category.category_name, CatDescription: category.category_description, MainCatId: itemMenu.EMenuMainCategoryId.Value, serial: MenueSerial);
                            category.EMenuSubCategoryId = subCategory?.id;
                            db.SaveChanges();
                        }
                        else
                        {
                            if (category.IsDeleted == true)
                            {
                            }
                            else
                            {
                                subCategory = await subCatSer.EditSubCategory(CatId: category.EMenuSubCategoryId.Value, CatName: category.category_name, CatDescription: category.category_description, MainCatId: itemMenu.EMenuMainCategoryId.Value, serial: MenueSerial);
                                category.EMenuSubCategoryId = subCategory?.id;
                                db.SaveChanges();
                            }
                        }



                        if (category.EMenuSubCategoryId == null)
                            continue;

                        int mainCatId = itemMenu.EMenuMainCategoryId.Value;
                        int subCatId = category.EMenuSubCategoryId.Value;
                        // -------------------------------------------------------------

                        foreach (var product in db.tbl_product.Where(p => p.SysK == SysK && p.Deleted != true && p.Category_Id == category.Id && p.parent_Id == null && p.IsAddition != true).ToList())
                        {
                            MenuProduct menuProduct = null;
                            i = i + 1;
                            if (product.EMenuProductId == null)
                            {
                                menuProduct = await productSer.AddProduct(ProductId: product.EMenuProductId, ProductName: product.Name, ProductDescription: product.Description, MainCatId: mainCatId, SubCatId: subCatId, price: product.PriceList, serial: MenueSerial, additions: null);
                                var obj = db.tbl_product.Find(product.Id, SysK);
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
                                    menuProduct = await productSer.EditProduct(ProductId: product.EMenuProductId.Value, ProductName: product.Name, ProductDescription: product.Description, MainCatId: mainCatId, SubCatId: subCatId, price: product.PriceList, serial: MenueSerial, additions: null);
                                }
                            }

                            if (allCount > 0)
                                progressVal = Convert.ToInt32((i / allCount) * 100);


                        }

                        foreach (var parent in db.tbl_products_parents.Where(p => p.SysK == SysK && p.IsDeleted != true && p.CategoryId == category.Id).ToList())
                        {
                            var details = db.tbl_product.Where(p => p.SysK == SysK && p.Deleted != true && p.parent_Id == parent.Id).Select(x => new ProductPrice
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
                                    MenuProduct menuParentProduct = (await productSer.AddProduct(ProductId: parent.EMenuProductId, ProductName: parent.Name, ProductDescription: string.Empty, MainCatId: mainCatId, SubCatId: subCatId, price: 0, serial: MenueSerial, details: details)) as MenuProduct;
                                    if (menuParentProduct != null)
                                    {
                                        parent.EMenuProductId = menuParentProduct.id;
                                        db.SaveChanges();

                                        foreach (var xxx in menuParentProduct.details)
                                        {
                                            if (xxx.oneClickProductId != null)
                                            {
                                                var iitem = db.tbl_product.Find(xxx.oneClickProductId, SysK);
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
                                    MenuProduct menuProduct = await productSer.EditProduct(ProductId: parent.EMenuProductId.Value, ProductName: parent.Name, ProductDescription: string.Empty, MainCatId: mainCatId, SubCatId: subCatId, price: 0, serial: MenueSerial, details: details);
                                    if (menuProduct != null)
                                    {
                                        parent.EMenuProductId = menuProduct.id;
                                        db.SaveChanges();
                                    }

                                    var DeletedDetails = db.tbl_product.Where(p => p.SysK == SysK && p.Deleted == true && p.parent_Id == parent.Id).ToList();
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
            }
        }
    }
    public class EMenu
    {
        public int? id { get; set; }
        public int rowNo { get; set; }
        public int no { get; set; }
        public int userId { get; set; }
        public string fullName { get; set; }
        public string clientName { get; set; }
        public string clientName_En { get; set; }
        public string serial { get; set; }
        public int governmentId { get; set; }
        public string government_Ar { get; set; }
        public string government_En { get; set; }
        public int cityId { get; set; }
        public string city_Ar { get; set; }
        public string city_En { get; set; }
        public string address { get; set; }
        public string address_En { get; set; }
        public int fieldId { get; set; }
        public string field_Ar { get; set; }
        public string field_En { get; set; }
        public string fieldImageUrl { get; set; }
        public DateTime createdDate { get; set; }
        public DateTime expireDate { get; set; }
        public string notes { get; set; }
        public string logoURL { get; set; }
        public string pdfURL { get; set; }
        public string qrCodePath { get; set; }
        public bool? hasNoImage { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public int? orderConditionId { get; set; }
        public string orderConditions_Ar { get; set; }
        public string orderConditions_En { get; set; }
        public decimal? rate { get; set; }
        public int? visitsCount { get; set; }
        public bool? isSponser { get; set; }
        public string fromTime { get; set; }
        public string toTime { get; set; }
        public bool? isOpen { get; set; }
        public bool? isVisable { get; set; }
        public int? statusOpen { get; set; }
    }
    public class Response<T>
    {
        public string message { set; get; }
        public T data { set; get; }
    }
}
