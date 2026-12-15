
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.MenuhatBusiness
{
    public class StockPermissionBusiness:BaseService
    {
        public StockPermissionBusiness(UnitOfWork uow) : base(uow)
        {
        }

        public tbl_stock_permissions AddEditStockPermission(string oldPermId, StockPermissionDto dto)
        {
            try
            {
                using (var db = new Entities(Uow.CS))
                {
                    // هات رقم No بأسرع طريقة
                    //int nextNo = (db.tbl_stock_permissions.Select(p => (int?)p.No).DefaultIfEmpty(0).Max() ?? 0) + 1;
                    int nextNo = ((int?)db.Database.SqlQuery<int?>(
                                                                    "SELECT MAX(No) FROM tbl_stock_permissions"
                                                                ).FirstOrDefault() ?? 0) + 1;

                    // هات اسم مدير المخزن فقط (أسرع من FirstOrDefault)
                    string storeManager = db.tbl_stores
                                            .Where(p => p.Id == dto.StoreId)
                                            .Select(p => p.store_resident)
                                            .FirstOrDefault() ?? "";

                    tbl_stock_permissions perm;

                    if (!string.IsNullOrEmpty(oldPermId))
                    {
                        // تعديل
                        perm = db.tbl_stock_permissions.Find(oldPermId);
                        if (perm == null) // لو مش موجود نضيف جديد
                        {
                            perm = new tbl_stock_permissions { Id = oldPermId };
                            db.tbl_stock_permissions.Add(perm);
                        }
                    }
                    else
                    {
                        // إضافة
                        perm = new tbl_stock_permissions
                        {
                            Id = Guid.NewGuid().ToString(),
                            date = DateTime.Now,
                            No = nextNo,
                            SessionId = dto.SessionId
                        };
                        db.tbl_stock_permissions.Add(perm);
                    }

                    // تحديث باقي الخصائص
                    perm.branch_id = dto.BranchId;
                    perm.ConstraintTypeId = dto.ConstraintTypeId;
                    perm.ConstraintRowId = dto.ConstraintId;
                    perm.store_id = dto.StoreId;
                    perm.store_manager = storeManager;
                    perm.type = dto.IsIn ? "اذن استلام" : "اذن صرف";
                    perm.IsDeleted = false;

                    db.SaveChanges();
                    return perm;
                }
            }
            catch
            {
                return null;
            }
        }

        public tbl_stock_permissions InsertStockPermission(int ConstraintTypeId, string ConstraintId, string StoreID, bool IsIn, string sessionId, DateTime date, List<ServerChangeDTO> serverChangesList)
        {
            var No = Convert.ToInt32(Db.tbl_stock_permissions.Where(x => x.SysK == SysK).Max(p => p.No)) + 1;
            var Store = Db.tbl_stores.FirstOrDefault(p => p.Id == StoreID && p.SysK == SysK);
            tbl_stock_permissions perm = new tbl_stock_permissions()
            {
                branch_id = BranchId.Value,
                ConstraintTypeId = ConstraintTypeId,
                ConstraintRowId = ConstraintId,
                date = date,
                Id = Guid.NewGuid().ToString(),
                No = No,
                store_id = StoreID,
                store_manager = Store == null ? "" : Store.store_resident,
                type = IsIn ? "اذن استلام" : "اذن صرف",
                SessionId = sessionId,
                IsDeleted = false,
                CreatedUserId = UserId,
                CreatedDate = DateTime.Now,
                SysK = SysK
            };
            Db.tbl_stock_permissions.Add(perm);

            serverChangesList.Add(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = ServerAction.Insert,
                tableName = "tbl_stock_permissions",
                keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", perm.Id)
                },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = SysK
            });
            return perm;
        }
    }
}
