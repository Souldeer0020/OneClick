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
    public class AuthServices : BaseService
    {
        Functions f;
        ApiService service;
        public AuthServices(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            service = new ApiService(uow);
        }

        public async Task<RegisterResult> Register(string FullName, string Mobile1, string Mobile2, string Email, string Pass, int CityId, int GovernmentId, string Address)
        {
            try
            {
                var url = $"{Constants.baseUrl}/Auth/register";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    userTypeId = 1,
                    fullName = FullName,
                    mobile = Mobile1,
                    mobile2 = Mobile2,
                    email = Email,
                    username = Mobile1 + "_1",
                    password = Pass,
                    defaultLang = "ar",
                    photoURL = "",
                    governmentId = GovernmentId,
                    cityId = CityId,
                    address = Address,
                    appId = 2
                });

                var responce = await service.PostDataAsync(url, jsonStr);
                if (responce.IsSuccess)
                {
                    Response<EMenuUser> res = JsonConvert.DeserializeObject<Response<EMenuUser>>(responce.Result);
                    if (res != null && res.data != null)
                    {
                        service.setToken(res.data.token);

                        using (Entities db = new Entities(CS))
                        {
                            var com = db.tbl_branches.Find(BranchId, SysK) ?? db.tbl_branches.FirstOrDefault(b => b.SysK == SysK);
                            if (com != null)
                            {
                                com.EMenuUsername = Functions.Encrypt(Email);
                                com.EMenuPassword = Functions.Encrypt(Pass);
                                db.SaveChanges();
                            }
                        }

                        return new RegisterResult { IsSuccess = true, Data = res.data };
                    }
                    else
                    {
                        string errorDetails = !string.IsNullOrEmpty(res?.message) ? res.message : (!string.IsNullOrEmpty(responce.Message) ? responce.Message : responce.Result);
                        return new RegisterResult { IsSuccess = false, Message = errorDetails };
                    }
                }
                else
                {
                    string errorDetails = !string.IsNullOrEmpty(responce.Message) ? responce.Message : responce.Result;
                    return new RegisterResult { IsSuccess = false, Message = errorDetails };
                }
            }
            catch (Exception ex)
            {
                return new RegisterResult { IsSuccess = false, Message = ex.Message };
            }
        }
        public async Task<EMenuUser> Login(string Mobile, string Pass)
        {
            try
            {
                var url = $"{Constants.baseUrl}/Auth/login";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    appId = 2,
                    mobile = Mobile,
                    password = Pass,
                });

                var response = await service.PostDataAsync(url, jsonStr);
                Response<EMenuUser> res = JsonConvert.DeserializeObject<Response<EMenuUser>>(response.Result);
                if (res.data != null)
                {
                    service.setToken(res.data.token);
                    using (Entities db = new Entities(CS))
                    {
                        var com = db.tbl_branches.Find(BranchId, SysK) ?? db.tbl_branches.FirstOrDefault(b => b.SysK == SysK);
                        if (com != null)
                        {
                            if (Mobile.Contains("@") || string.IsNullOrEmpty(com.EMenuUsername))
                            {
                                com.EMenuUsername = Functions.Encrypt(Mobile);
                            }
                            com.EMenuPassword = Functions.Encrypt(Pass);
                            db.SaveChanges();
                        }
                    }

                    return res.data;
                }
                else
                {
                    throw new Exception("حدث  خطأ اثناء التسجيل");
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
    public class EMenuUser
    {
        public string message { get; set; }
        public bool isAuthenticated { get; set; }
        public string fullName { get; set; }       
        public string username { get; set; }
        public string email { get; set; }
        public int userTypeId { get; set; }
        public int? uId { get; set; }
        public int? id { get; set; }
        public int? cityId { get; set; }           
        public int? governmentId { get; set; }     
        public int? cartMenuCount { get; set; }
        public string token { get; set; }
        public string defaultLang { get; set; }
        public bool? businessOwner { get; set; }
        public int? addressId { get; set; }        
        public bool? isFreeTrail { get; set; }     
        public bool? isSubscriber { get; set; }   
        public string address { get; set; }
    }
    public class RegisterResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public EMenuUser Data { get; set; }
    }
}
