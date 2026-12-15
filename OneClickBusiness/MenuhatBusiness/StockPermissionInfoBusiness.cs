
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickData;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Threading.Tasks;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.MenuhatBusiness
{
    public class StockPermissionInfoBusiness:BaseService
    {
        Functions f;
        public StockPermissionInfoBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }
        public async Task <tbl_stock_permissions_info> InsertStockPermissionInfo(string stockPermissionId, string component_Id, string item_id, int No, decimal InQuantity, decimal OutQuantity, string UnitId, string trxId,List<ServerChangeDTO> serverChangesList)
        {
            var CurrentUnit = await Db.tbl_units.FirstOrDefaultAsync(p => p.Id == UnitId && p.SysK == SysK);
            decimal newInQuant = InQuantity * CurrentUnit.QuantityFromParent.Value;
            decimal newOutQuant = OutQuantity * CurrentUnit.QuantityFromParent.Value;
            var info = new tbl_stock_permissions_info()
            {
                Id = Guid.NewGuid().ToString(),
                component_Id = component_Id,
                ItemId = item_id,
                No = No,
                stock_in = (double)newInQuant,
                stock_out = (double)newOutQuant,
                stock_permission_id = stockPermissionId,
                IsDeleted = false,
                TrxUnitId = UnitId,
                TransactionId = trxId,
                CreatedDate = DateTime.Now,
                CreatedUserId = UserId,
                SysK = SysK
            };
            Db.tbl_stock_permissions_info.Add(info);

            serverChangesList.Add(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action =  ServerAction.Insert,
                tableName = "tbl_stock_permissions_info",
                keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", info.Id)
                },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = SysK
            });
            return info;
        }
        public async Task<tbl_stock_permissions_info> AddEditStockPermissionInfo(string oldInfoId, StockPermissionInfoDto dto, List<ServerChangeDTO> serverChangesList)
        {
            var unitFactor = await Db.tbl_units
                               .Where(p => p.Id == dto.UnitId && p.SysK == SysK)
                               .Select(p => p.QuantityFromParent.Value)
                               .FirstOrDefaultAsync();

            decimal newInQuant = dto.InQuantity * unitFactor;
            decimal newOutQuant = dto.OutQuantity * unitFactor;

            tbl_stock_permissions_info info;

            if (!string.IsNullOrEmpty(oldInfoId))
            {
                // تعديل
                info = await Db.tbl_stock_permissions_info.FirstOrDefaultAsync(p => p.Id == oldInfoId && p.SysK == SysK);
                if (info == null) // لو مش موجود اعتبرها إضافة
                {
                    info = new tbl_stock_permissions_info { Id = oldInfoId, SysK = SysK };
                    Db.tbl_stock_permissions_info.Add(info);
                }
            }
            else
            {
                // إضافة
                info = new tbl_stock_permissions_info { Id = Guid.NewGuid().ToString(), SysK = SysK };
                Db.tbl_stock_permissions_info.Add(info);
            }

            // تحديث الخصائص
            info.component_Id = dto.ComponentId;
            info.ItemId = dto.ItemId;
            info.No = dto.No;
            info.stock_in = (double)newInQuant;
            info.stock_out = (double)newOutQuant;
            info.stock_permission_id = dto.StockPermissionId;
            info.IsDeleted = false;
            info.TransactionId = dto.TransactionId;
            info.TrxUnitId = dto.UnitId;
        
            serverChangesList.Add(new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = !string.IsNullOrEmpty(oldInfoId) ? ServerAction.Update : ServerAction.Insert,
                tableName = "tbl_stock_permissions_info",
                keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", info.Id)
                },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = SysK
            });
            return info;

        }

    }
}