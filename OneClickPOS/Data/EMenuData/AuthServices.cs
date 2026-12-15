using Newtonsoft.Json;
using OneClickData;
using OneClickData.Models;
using OneClickPOS;
using OneClickPOS.Data.EMenuData.Business;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Data.EMenuData
{
    public class AuthServices
    {
        public ApiService service = new ApiService();
        
        public async Task<EMenuUser> Register(string FullName, string Mobile1, string Mobile2, string Email, string Pass, int CityId, int GovernmentId, string Address)
        {
            try
            {
                var url = $"{Constants.baseUrl}/Auth/register";
                var jsonStr = JsonConvert.SerializeObject(new
                {
                    userTypeId = 1,    // عميل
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
                    appId = 2 // عشان الباك اند يعرف ان دا يوزر تبع منيوهات
                });

                var responce  = await service.PostDataAsync(url, jsonStr);
                if (responce.IsSuccess )
                {
                    Response<EMenuUser> res = JsonConvert.DeserializeObject<Response<EMenuUser>>(responce.Result);
                    if (res.data != null)
                    {
                        Program.EMenuUser = res.data;
                        service.setToken(res.data.token);

                        using (Entities db = new Entities(Program.CS))
                        {
                            var com = db.tbl_branches.Find(Program.currentBranch.Id, Program.SysK);
                            com.EMenuUsername = Functions.Encrypt(Email);
                            com.EMenuPassword = Functions.Encrypt(Pass);
                            db.SaveChanges();
                        }

                        return res.data;
                    }
                    else
                    {
                        // نظهر نص الرسالة الحقيقي القادم من السيرفر
                        string errorDetails = !string.IsNullOrEmpty(responce.Message) ? responce.Message : responce.Result;
                        DevExpress.XtraEditors.XtraMessageBox.Show($"فشل التسجيل:\n{errorDetails}", "خطأ من السيرفر", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return null;
                    }
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(responce.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"خطأ في الاتصال: {ex.Message}", "خطأ شبكة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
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

                var response  = await service.PostDataAsync(url, jsonStr);
                Response<EMenuUser> res = JsonConvert.DeserializeObject<Response<EMenuUser>>(response.Result);
                if (res.data != null)
                {
                    Program.EMenuUser = res.data;
                    service.setToken(res.data.token);
                    using (Entities db = new Entities(Program.CS))
                    {
                        var com = db.tbl_branches.Find(Program.currentBranch.Id, Program.SysK);
                        com.EMenuUsername = Functions.Encrypt(Mobile);
                        com.EMenuPassword = Functions.Encrypt(Pass);
                        db.SaveChanges();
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
                MainBusiness.ShowInternetErrorMessage(ex);
                return null;
            }
        }
    }
}