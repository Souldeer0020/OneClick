using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class ProductsPriceSegmentBusiness : BaseService
    {
        Functions f;
        List<ServerChangeDTO> serverChangesToSend = new List<ServerChangeDTO>();

        public ProductsPriceSegmentBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<List<ProductsPriceSegmentVM>> GetByIdAsync(string productId)
        {
            var result = await Db.tbl_productsPriceSegment.Where(p => p.IsDeleted != true && p.ProductId == productId && p.SysK == SysK)
                .Select(x => new ProductsPriceSegmentVM
                {
                    Id = x.Id,
                    UnitId = x.UnitId,
                    UnitName = x.tbl_units.Name,
                    Price = x.Price,
                    MinQuantity = x.MinQ,
                    MaxQuantity = x.MaxQ

                })
                .ToListAsync();

            return result;
        }

        public async Task<bool> AddEditProductPriceSegmentsAsync(string productId, List<ProductPriceSegmentDTO> segments)
        {
            if (segments == null || !segments.Any())
                throw new BadRequestException(Messages.NoDataToSave);

            if (string.IsNullOrEmpty(productId))
                throw new BadRequestException(Messages.ItemMustBeSelectedFirst);

            foreach (var item in segments)
            {
                if (item.MinQ <= 0 || item.MaxQ <= 0)
                    throw new BadRequestException(Messages.QuantityMustBeGreaterThanZero);

                if (item.MinQ > item.MaxQ)
                    throw new BadRequestException(Messages.MinQuantityCannotExceedMax);

                if (item.Price <= 0)
                    throw new BadRequestException(Messages.PriceRequired);
            }

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var oldSegments = await Db.tbl_productsPriceSegment
                        .Where(p => p.ProductId == productId && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    var serverChanges = new List<ServerChangeDTO>();

                    // لتخزين اللوج بعد commit
                    var logsToInsert = new List<(string action, string entityId)>();

                    // ===== Add / Update =====
                    foreach (var dto in segments)   
                    {
                        var entity = oldSegments.FirstOrDefault(p => p.Id == dto.Id);
                        bool isNew = entity == null;

                        if (isNew)
                        {
                            entity = new tbl_productsPriceSegment
                            {
                                Id = string.IsNullOrEmpty(dto.Id) ? Guid.NewGuid().ToString() : dto.Id,
                                ProductId = productId,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId,
                                SysK = SysK
                            };
                            Db.tbl_productsPriceSegment.Add(entity);
                        }

                        entity.MinQ = dto.MinQ;
                        entity.MaxQ = dto.MaxQ;
                        entity.Price = dto.Price;
                        entity.UnitId = dto.UnitId;
                        entity.IsDeleted = false;
                        entity.LastModifiedDate = DateTime.Now;
                        entity.LastActionUserId = UserId;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = isNew ? ServerAction.Insert : ServerAction.Update,
                            tableName = "tbl_productsPriceSegment",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", entity.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        // حفظ بيانات اللوج مؤقتاً
                        logsToInsert.Add((isNew ? "إضافة" : "تعديل", entity.Id));
                    }

                    // ===== Delete old not sent =====
                    var sentIds = segments.Select(p => p.Id).ToList();

                    foreach (var old in oldSegments.Where(p => !sentIds.Contains(p.Id)))
                    {
                        old.IsDeleted = true;
                        old.LastModifiedDate = DateTime.Now;
                        old.LastActionUserId = UserId;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_productsPriceSegment",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", old.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        logsToInsert.Add(("حذف", old.Id));
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // ===== بعد commit نعمل اللوب على اللوج =====
                    foreach (var log in logsToInsert)
                    {
                        f.InsertIntoLog(
                            "tbl_productsPriceSegment",
                            "شاشة الأسعار المقطعية",
                            log.action,
                            $"تم {log.action} شريحة سعرية للمنتج رقم {productId}",
                            null,
                            null,
                            log.entityId,
                            UserId,
                            null,
                            SysK
                        );
                    }

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }
        
        public async Task<bool> DeleteAsync(string productId)
        {
            var serverChangesToSend = new List<ServerChangeDTO>();
            var logsToInsert = new List<string>(); // لتخزين الـ entityId للـ log

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    if (string.IsNullOrEmpty(productId))
                        throw new BadRequestException(Messages.ItemMustBeSelectedFirst);

                    var segments = await Db.tbl_productsPriceSegment
                        .Where(p => p.ProductId == productId && p.SysK == SysK && p.IsDeleted != true)
                        .ToListAsync();

                    if (!segments.Any())
                        return false;

                    foreach (var segment in segments)
                    {
                        segment.IsDeleted = true;
                        segment.LastModifiedDate = DateTime.Now;
                        segment.LastActionUserId = UserId;

                        serverChangesToSend.Add(new ServerChangeDTO()
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_productsPriceSegment",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", segment.Id.ToString()) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        // حفظ الـ id للـ log بعد commit
                        logsToInsert.Add(segment.Id);
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // ===== Insert Log بعد commit =====
                    foreach (var id in logsToInsert)
                    {
                        f.InsertIntoLog(
                            "tbl_productsPriceSegment",
                            "شاشة الأسعار المقطعية",
                            "حذف",
                            $"تم حذف شريحة سعرية للمنتج رقم {productId}",
                            null,
                            null,
                            id,
                            UserId,
                            null,
                            SysK
                        );
                    }

                    // حفظ التغييرات للسيرفر
                    foreach (var sc in serverChangesToSend)
                        ServerChanges.SaveServerChanges(sc);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }
    }
}
