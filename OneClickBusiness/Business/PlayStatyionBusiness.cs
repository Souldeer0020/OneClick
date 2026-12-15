using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Exceptions;
using System.Collections.Generic;
using OneClickBusiness.Helpers;
using System.Threading.Tasks;
using OneClickBusiness.Sync;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickData.Models;
using OneClickBusiness.VM;
using System.Data.Entity;
using OneClickData;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickBusiness.Business
{
    public class PlayStatyionBusiness : BaseService
    {
        public PlayStatyionBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }
        
        Functions f = new Functions();

        public async Task<List<RoomDTO>> GetRoomsAsync(int branchId)
        {
            return await Db.Rooms
                .Where(p =>
                    p.IsDeleted != true &&
                    p.BranchId == branchId &&
                    p.SysK == SysK)
                .OrderBy(p => p.No)
                .Select(p => new RoomDTO
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.Name,
                    BranchId = p.BranchId
                })
                .ToListAsync();
        }

        public async Task<RoomDTO> GetRoomByIdAsync(string roomId)
        {
            return await Db.Rooms
                .Where(p =>
                    p.Id == roomId &&
                    p.IsDeleted != true &&
                    p.SysK == SysK)
                .Select(p => new RoomDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    BranchId = p.BranchId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> AddEditRoomAsync(RoomDTO dto)
        {
            using (var tr =   Db.Database.BeginTransaction())
            {
                try
                {
                    bool isUpdate = false;
                    Room room;

                    // ==========================
                    // Check If Exists (Update)
                    // ==========================
                    room = await Db.Rooms
                        .FirstOrDefaultAsync(p => p.Id == dto.Id && p.IsDeleted != true && p.SysK == SysK);

                    if (room != null)
                    {
                        // ===== UPDATE =====
                        room.Name = dto.Name;
                        room.LastModifiedDate = DateTime.Now;
                        room.LastActionUserId = UserId;
                        isUpdate = true;
                    }
                    else
                    {
                        // ===== INSERT =====
                        room = new Room
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = dto.Name,
                            BranchId = dto.BranchId,
                            IsDeleted = false,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            LastModifiedDate = null,
                            No = (await Db.Rooms
                                    .Where(p => p.BranchId == dto.BranchId && p.SysK == SysK)
                                    .MaxAsync(p => (int?)p.No) ?? 0) + 1,
                            SysK = SysK
                        };

                          Db.Rooms.Add(room);
                    }

                    await Db.SaveChangesAsync();
                      tr.Commit();

                    // ==========================
                    // ServerChanges
                    // ==========================
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isUpdate ? ServerAction.Update : ServerAction.Insert,
                        tableName = "Rooms",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", room.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };

                    ServerChanges.SaveServerChanges(serverChange);

                    // ==========================
                    // Insert Log
                    // ==========================
                    await Task.Run(() =>
                    {
                        f.InsertIntoLog(
                            "Rooms",
                            "شاشة القاعات",
                            isUpdate ? "تعديل قاعة" : "إضافة قاعة",
                            $"تم {(isUpdate ? "تعديل" : "إضافة")} القاعة: {room.Name}",
                            null,
                            null,
                            room.Id,
                            UserId,
                            SessionId,
                            SysK
                        );
                    });

                    return true;
                }
                catch(Exception ex)
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteRoomAsync(string roomId)
        {
            using (var tr =   Db.Database.BeginTransaction())
            {
                try
                {
                    var room = await Db.Rooms
                        .FirstOrDefaultAsync(p => p.Id == roomId && p.IsDeleted != true && p.SysK == SysK);

                    if (room == null)
                        return false;

                    bool hasDevices = await Db.RoomDevices
                        .AnyAsync(p => p.RoomId == roomId && p.IsDeleted != true && p.SysK == SysK);

                    if (hasDevices)
                        throw new ConflictException(Messages.RoomHasDevices);

                    // =====================
                    // Soft Delete
                    // =====================
                    room.IsDeleted = true;
                    room.LastModifiedDate = DateTime.Now;
                    room.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();
                      tr.Commit();

                    // =====================
                    // ServerChanges
                    // =====================
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "Rooms",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", room.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };

                    ServerChanges.SaveServerChanges(serverChange);

                    // =====================
                    // Insert Log
                    // =====================
                    await Task.Run(() =>
                    {
                        f.InsertIntoLog(
                            "Rooms",
                            "شاشة القاعات",
                            "حذف قاعة",
                            $"تم حذف القاعة: {room.Name}",
                            null,
                            null,
                            room.Id,UserId,SessionId,SysK
                            
                        );
                    });

                    return true;
                }
                catch
                {
                     tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<List<DeviceView>> GetDevicesAsync(int branchId)
        {
            return await Db.RoomDevices
                .Where(p =>
                    p.IsDeleted != true &&
                    p.BranchId == branchId &&
                    p.SysK == SysK)
                .OrderBy(p => p.No)
                .Select(p => new DeviceView
                {
                    Id = p.Id,
                    No = p.No ?? 1,
                    Name = p.Name,
                    RoomId = p.RoomId,
                    RoomName = p.Room.Name
                })
                .ToListAsync();
        }

        public async Task<DeviceDTO> GetDeviceByIdAsync(string deviceId)
        {
            return await Db.RoomDevices
                .Where(p =>
                    p.Id == deviceId &&
                    p.IsDeleted != true &&
                    p.SysK == SysK)
                .Select(p => new DeviceDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    RoomId = p.RoomId,
                    BranchId = p.BranchId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeviceExistsAsync(string deviceId)
        {
            return await Db.RoomDevices
                .AnyAsync(p =>
                    p.Id == deviceId &&
                    p.IsDeleted != true &&
                    p.SysK == SysK);
        }

        public async Task<bool> AddEditDeviceAsync(DeviceDTO dto)
        {
            using (var tr =   Db.Database.BeginTransaction())
            {
                try
                {
                    bool isUpdate = false;
                    RoomDevice device;

                    device = await Db.RoomDevices
                        .FirstOrDefaultAsync(p => p.Id == dto.Id && p.IsDeleted != true && p.SysK == SysK);

                    if (device != null)
                    {
                        // ===== UPDATE =====
                        device.Name = dto.Name;
                        device.RoomId = dto.RoomId;
                        device.LastModifiedDate = DateTime.Now;
                        device.LastActionUserId = UserId;
                        isUpdate = true;
                    }
                    else
                    {
                        int nextNo = (await Db.RoomDevices
                            .Where(p => p.BranchId == dto.BranchId && p.SysK == SysK)
                            .MaxAsync(p => (int?)p.No) ?? 0) + 1;

                        device = new RoomDevice
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = dto.Name,
                            RoomId = dto.RoomId,
                            BranchId = dto.BranchId,
                            No = nextNo,
                            IsDeleted = false,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK
                    };

                          Db.RoomDevices.Add(device);
                    }

                    await Db.SaveChangesAsync();
                      tr.Commit();

                    // ======================
                    // ServerChanges
                    // ======================
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isUpdate ? ServerAction.Update : ServerAction.Insert,
                        tableName = "RoomDevices",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", device.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    // ======================
                    // Insert Log
                    // ======================
                    await Task.Run(() =>
                    {
                        f.InsertIntoLog(
                            "RoomDevices",
                            "شاشة الأجهزة",
                            isUpdate ? "تعديل جهاز" : "إضافة جهاز",
                            $"تم {(isUpdate ? "تعديل" : "إضافة")} الجهاز: {device.Name}",
                            null,
                            null,
                            device.Id,
                            UserId,
                            SessionId,
                            SysK
                        );
                    });

                    return true;
                }
                catch
                {
                      tr.Rollback();
                    throw;
                }
            }
        }
        
        public async Task<bool> DeleteDeviceAsync(string deviceId)
        {
              using (var tr =   Db.Database.BeginTransaction())
            {
                try
                {
                    var device = await Db.RoomDevices
                        .FirstOrDefaultAsync(p => p.Id == deviceId && p.IsDeleted != true && p.SysK == SysK);

                    if (device == null) return false;

                    // ===== حذف منطقي =====
                    device.IsDeleted = true;
                    device.LastModifiedDate = DateTime.Now;
                    device.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();
                      tr.Commit();

                    // ======================
                    // ServerChanges
                    // ======================
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "RoomDevices",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", device.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    // ======================
                    // Insert Log
                    // ======================
                    await Task.Run(() =>
                    {
                        f.InsertIntoLog(
                            "RoomDevices",
                            "شاشة الأجهزة",
                            "حذف جهاز",
                            $"تم حذف الجهاز: {device.Name}",
                            null,
                            null,
                            device.Id,
                            UserId,
                            SessionId,
                            SysK
                        );
                    });

                    return true;
                }
                catch
                {
                      tr.Rollback();
                    throw;
                }
            }
        }

        //

        public async Task<List<RoomViewerVM>> GetRoomDevicesViewerAsync(string roomId, int branchId)
        {
            var devices = await Db.RoomDevices.Where(p => p.RoomId == roomId && p.BranchId == branchId && p.IsDeleted != true && p.SysK == SysK).OrderBy(p => p.No).ToListAsync();

            var activeBills = await Db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone != true && p.type == "قاعة" && p.SysK == SysK).ToListAsync();

            List<RoomViewerVM> result = new List<RoomViewerVM>();

            foreach (var device in devices)
            {
                var bill = activeBills.FirstOrDefault(p => p.DeviceId == device.Id && p.SysK == SysK);

                int hours = 0;
                int minutes = 0;

                if (bill != null)
                {
                    TimeSpan duration = DateTime.Now - bill.Date;

                    hours = duration.Hours;
                    minutes = duration.Minutes;
                }

                result.Add(new RoomViewerVM
                {
                    DeviceId = device.Id,
                    DeviceNo = device.No ?? 1,
                    DeviceName = device.Name,
                    RoomId = device.RoomId,
                    RoomName = device.Room?.Name,
                    BillId = bill?.Id,
                    HasActiveBill = bill != null,
                    Printed = bill?.Printed == true,
                    Hours = hours,
                    Minutes = minutes,
                    ImagePath = device.ImagePath
                });
            }

            return result;
        }

        public async Task<RoomStatisticsVM> GetRoomStatisticsAsync(string roomId, int branchId)
        {
            var devices = await Db.RoomDevices.Where(p => p.RoomId == roomId && p.BranchId == branchId && p.IsDeleted != true && p.SysK == SysK).ToListAsync();

            var busyDeviceIds = await Db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone != true && p.DeviceId != null && p.SysK == SysK).Select(p => p.DeviceId).Distinct().ToListAsync();

            int all = devices.Count;

            int busy = devices.Count(p => busyDeviceIds.Contains(p.Id));

            int available = all - busy;

            return new RoomStatisticsVM
            {
                AllDevices = all,
                BusyDevices = busy,
                AvailableDevices = available
            };
        }

        public async Task<tbl_SaleBills> GetBillByDeviceAsync(string deviceId)
        {
            return await Db.tbl_SaleBills.Where(p => p.DeviceId == deviceId && p.IsDeleted != true && p.IsDone != true && p.SysK == SysK).OrderByDescending(p => p.Count).FirstOrDefaultAsync();
        }

        public async Task<List<AvailableDeviceVM>> GetAvailableDevicesAsync(string roomId, string currentDeviceId = null)
        {
            var busyIds = await Db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone != true && p.DeviceId != null && p.SysK == SysK).Select(p => p.DeviceId).Distinct().ToListAsync();

            if (!string.IsNullOrEmpty(currentDeviceId))
            {
                busyIds.Remove(currentDeviceId);
            }

            return await Db.RoomDevices.Where(p => p.RoomId == roomId && p.IsDeleted != true && !busyIds.Contains(p.Id) && p.SysK == SysK).OrderBy(p => p.No)
                .Select(p => new AvailableDeviceVM
                {
                    Id = p.Id,
                    Name = p.No + " - " + p.Name
                }).ToListAsync();
        }

        public async Task<bool> UpdateBillPersonsCountAsync(string billId, int personsCount)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = await Db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == billId && p.IsDeleted != true && p.SysK == SysK);

                    if (bill == null)
                        return false;

                    bill.PersonsCount = personsCount;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    ServerChanges.SaveServerChanges(
                        new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                    await Task.Run(() =>
                    {
                        f.InsertIntoLog(
                            "tbl_SaleBills",
                            "شاشة البيع",
                            "تعديل عدد الأشخاص",
                            $"تم تعديل عدد الأشخاص للفاتورة رقم {bill.Count}",
                            null,
                            null,
                            bill.Id,
                            UserId,
                            SessionId,
                            SysK);
                    });

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> ChangeBillDeviceAsync(string billId, string newDeviceId)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = await Db.tbl_SaleBills.FirstOrDefaultAsync(p => p.Id == billId && p.SysK == SysK && p.IsDeleted != true);

                    if (bill == null)
                        return false;

                    bill.DeviceId = newDeviceId;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    ServerChanges.SaveServerChanges(
                        new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<tbl_SaleBills> SetBillPrintedAsync(string deviceId)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = await Db.tbl_SaleBills.Where(p => p.DeviceId == deviceId && p.IsDeleted != true && p.IsDone != true && p.SysK == SysK).OrderByDescending(p => p.Count).FirstOrDefaultAsync();

                    if (bill == null)
                        return null;

                    bill.Printed = true;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    ServerChanges.SaveServerChanges(
                        new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                    return bill;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<tbl_SaleBills> FinishBillAsync(string deviceId, string sessionId)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var bill = await Db.tbl_SaleBills.Where(p => p.DeviceId == deviceId && p.IsDone != true && p.IsDeleted != true && p.SysK == SysK).OrderByDescending(p => p.Count).FirstOrDefaultAsync();

                    if (bill == null)
                        return null;

                    bill.IsDone = true;
                    bill.Session_Id = sessionId;
                    bill.Date = DateTime.Now;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    ServerChanges.SaveServerChanges(
                        new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                    return bill;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<tbl_SaleBills>GetCurrentActiveBillByDeviceAsync(string deviceId)
        {
            return await Db.tbl_SaleBills.Where(p => p.DeviceId == deviceId && p.IsDeleted != true && p.IsDone != true && p.type == "قاعة" && p.SysK == SysK).OrderByDescending(p => p.Count).FirstOrDefaultAsync();
        }

        //

        public async Task<string> GetDeviceImagePathAsync(string deviceId)
        {
            return await Db.RoomDevices
                .Where(p => p.Id == deviceId && p.IsDeleted != true && p.SysK == SysK)
                .Select(p => p.ImagePath)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> SaveDeviceImageAsync(string deviceId, System.Drawing.Image image, string imageLocation)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var device = await Db.RoomDevices
                        .FirstOrDefaultAsync(p =>
                            p.Id == deviceId &&
                            p.IsDeleted != true &&
                            p.SysK == SysK);

                    if (device == null)
                        return false;

                    bool isNewImage =
                        string.IsNullOrEmpty(device.ImagePath) ||
                        !imageLocation.Contains(device.ImagePath);

                    if (!isNewImage)
                        return true;

                    device.ImagePath = ImageHelper.SaveImage(image, imageLocation);

                    device.LastModifiedDate = DateTime.Now;
                    device.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    ServerChanges.SaveServerChanges(
                        new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "RoomDevices",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", device.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                    await Task.Run(() =>
                    {
                        f.InsertIntoLog(
                            "RoomDevices",
                            "شاشة الأجهزة",
                            "تحديث صورة الجهاز",
                            $"تم تحديث صورة الجهاز: {device.Name}",
                            null,
                            null,
                            device.Id,
                            UserId,
                            SessionId,
                            SysK);
                    });

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteDeviceImageAsync(string deviceId)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var device = await Db.RoomDevices
                        .FirstOrDefaultAsync(p =>
                            p.Id == deviceId &&
                            p.IsDeleted != true 
                            && p.SysK == SysK);

                    if (device == null)
                        return false;

                    device.ImagePath = null;
                    device.LastModifiedDate = DateTime.Now;
                    device.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    ServerChanges.SaveServerChanges(
                        new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "RoomDevices",
                            keysValues =
                                new List<KeyValuePair<string, string>>
                                {
                            new KeyValuePair<string, string>(
                                "Id",
                                device.Id)
                                },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }
        
        //

        public int GetCount()
        {
            var c = f.GetDataTable(
                $@"select MAX(Count)
           from tbl_SaleBills
           where BranchId={BranchId}
             and SysK=N'{SysK}'")
                .Rows[0][0];

            if (c == null || c.ToString() == "")
                return 1;

            return (int)c + 1;
        }

        public int GetYearCount()
        {
            var c = f.GetDataTable(
                $@"select MAX(YearCount)
           from tbl_SaleBills
           where BranchId={BranchId}
             and SysK=N'{SysK}'
             and YEAR(Date)=YEAR(GETDATE())")
                .Rows[0][0];

            if (c == null || c.ToString() == "")
                return 1;

            return (int)c + 1;
        }
    }
}