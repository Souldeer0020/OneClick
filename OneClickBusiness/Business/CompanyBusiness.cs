using static OneClickBusiness.Sync.ServerChanges;
using System.Data.Entity.Validation;
using OneClickBusiness.Exceptions;
using System.Collections.Generic;
using OneClickBusiness.Resources;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickData.Models;
using System.Data.Entity;
using OneClickData;
using System;

namespace OneClickBusiness.Business
{
    public class CompanyBusiness : BaseService
    {
        public CompanyBusiness(UnitOfWork uow) : base(uow) { f = new Functions(uow.CS); }

        Functions f = new Functions();

        public async Task AddOrUpdateCompanyAsync(CompanyDTO dto, bool IsFromSetting = false)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // 1. البحث عن الشركة الموجودة في النظام للـ SysK الحالي
                    var company = await Db.tbl_Company
                        .FirstOrDefaultAsync(x => x.IsDeleted != true && x.SysK == SysK);

                    bool isEdit = company != null;
                    string actionText = isEdit ? "تعديل" : "إضافة";

                    // 2. التحقق من القسم الافتراضي
                    if (await IsAdditionCategory(dto.DefaultCategoryId) && !string.IsNullOrEmpty(dto.DefaultCategoryId))
                        throw new BadRequestException(Messages.AdditionCategoryCannotBeAssignedAsOffer);

                    if (isEdit)
                    {
                        if (IsFromSetting)
                        {
                            company.DefaultCategoryId = dto.DefaultCategoryId;
                        }
                        else
                        {
                            company.branch_name = dto.Name;
                            company.branch_address = dto.Address;
                            company.branch_phone = dto.Phone;
                            company.branch_mobile = dto.Mobile1;
                            company.branch_mobile2 = dto.Mobile2;
                            company.email = dto.Email;
                            company.branch_manager = dto.Manager;
                            company.DefaultCategoryId = dto.DefaultCategoryId;

                            if (!string.IsNullOrEmpty(dto.LogoUrl))
                                company.LogoUrl = dto.LogoUrl;

                            if (dto.Logo != null)
                                company.logo = dto.Logo;

                            company.LastModifiedDate = DateTime.Now;
                            company.LastActionUserId = UserId;
                        }
                    }
                    else
                    {
                        // --- حالة الإضافة لأول مرة (Insert) ---
                        company = new tbl_Company
                        {
                            branch_name = dto.Name,
                            branch_address = dto.Address,
                            branch_phone = dto.Phone,
                            branch_mobile = dto.Mobile1,
                            branch_mobile2 = dto.Mobile2,
                            email = dto.Email,
                            branch_manager = dto.Manager,
                            DefaultCategoryId = dto.DefaultCategoryId,
                            LogoUrl = dto.LogoUrl,
                            logo = dto.Logo,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK
                        };

                        Db.tbl_Company.Add(company);
                    }

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    try
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            tableName = "tbl_Company",
                            action = isEdit ? ServerAction.Update : ServerAction.Insert,
                            keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", company.Id.ToString())
                    },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }
                    catch (Exception ex)
                    {
                        // تسجيل الخطأ إن وجد دون تعطيل شاشة الأعدادات
                    }

                    // 6. كتابة الـ Log
                    f.InsertIntoLog(
                        "tbl_Company",
                        "شاشة الأعدادات",
                        actionText,
                        isEdit ? "تم تعديل بيانات الشركة" : "تم إضافة بيانات شركة",
                        null,
                        null,
                        company.Id.ToString(),
                        UserId,
                        SessionId,
                        Uow.SysK
                    );
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }
         
        private async Task<bool> IsAdditionCategory(string id)
        {
            return await Db.tbl_categories.AnyAsync(c => c.SysK == SysK && c.Id == id && c.IsDeleted != true && c.Is_Additions == true);
        }
    }
}