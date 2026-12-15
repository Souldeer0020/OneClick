using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Exceptions;
using System.Collections.Generic;
using OneClickBusiness.Resources;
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
    public class ProductMultiSizeBusiness : BaseService
    {
        Functions f;
        public ProductMultiSizeBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        Functions d = new Functions();

        public async Task<ProductMultiSizeVM> GetProductDetails(string productId)
        {

            var product = await Db.tbl_product.FirstOrDefaultAsync(p => p.Id == productId && p.IsDeleted != true && p.Deleted != true && p.SysK == SysK);
            if (product == null)
                throw new NotFoundException(Messages.ItemNotFound);

            var parent = await Db.tbl_products_parents.FirstOrDefaultAsync(p => p.Id == product.parent_Id && p.IsDeleted != true && p.SysK == SysK);
            if (parent == null)
                throw new NotFoundException(Messages.ItemNotFound);

            var products = await Db.tbl_product
                .Where(p => p.parent_Id == parent.Id && p.IsDeleted != true && p.Deleted != true && p.SysK == SysK)
                .Select(p => new ProductMultiSize
                {
                    SizeId = p.size_Id,
                    SizeName = Db.tbl_sizes.Where(s => s.Id == p.size_Id && s.IsDeleted != true && s.SysK == SysK)
                                .Select(s => s.SizeName)
                                .FirstOrDefault(),
                    Price = p.PriceList,
                    Barcode = p.Barcode
                }).ToListAsync();

            return new ProductMultiSizeVM
            {
                ParentId = parent.Id,
                Name = parent.Name,
                CategoryId = parent.CategoryId,
                UnitId = product.UnitId,
                StockTypeIndex = product.StockTypeIndex,
                Sizes = products
            };

        }

        public async Task<tbl_products_parents> AddEditParentWithTransactionAsync(ProductParentDTO dto)
        {
            var serverChanges = new List<ServerChangeDTO>();

            using (var tr = Db.Database.BeginTransaction())  // Transaction تقليدي بدون async
            {
                try
                {
                    bool isNew = string.IsNullOrEmpty(dto.Id);

                    var parent = isNew
                        ? new tbl_products_parents
                        {
                            Id = Guid.NewGuid().ToString(),
                            IsDeleted = false,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK
                        }
                        : Db.tbl_products_parents.First(x => x.Id == dto.Id && x.IsDeleted != true && x.SysK == SysK);

                    parent.Name = dto.Name;
                    parent.CategoryId = dto.CategoryId;

                    if (isNew)
                    {
                        Db.tbl_products_parents.Add(parent);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_products_parents",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", parent.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });
                    }
                    else
                    {
                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_products_parents",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", parent.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK

                        });
                    }

                    await Db.SaveChangesAsync();

                    // ===== Products (Sizes) =====
                    int no = Db.tbl_product.Any(p => p.SysK == SysK) ? Db.tbl_product.Where(p => p.SysK == SysK).Max(p => p.No) ?? 0 : 0;

                    var existing = Db.tbl_product
                        .Where(p => p.parent_Id == parent.Id && p.IsDeleted != true && p.Deleted != true && p.SysK == SysK).ToList();

                    // حذف أو علامة حذف للمنتجات غير الموجودة
                    foreach (var p in existing)
                    {
                        if (!dto.Sizes.Any(x => x.SizeId == p.size_Id && p.IsDeleted != true && p.SysK == SysK))
                        {
                            p.Deleted = true;
                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_product",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", p.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK

                            });
                        }
                    }

                    if (dto.Sizes.Any())
                    {
                        var sizeIds = dto.Sizes.Select(x => x.SizeId).ToList();
                        var sizes = Db.tbl_sizes.Where(x => sizeIds.Contains(x.Id) && x.IsDeleted != true && x.SysK == SysK).Select(x => new { x.Id, Name = x.SizeName }).ToList();


                        foreach (var s in dto.Sizes)
                        {
                            var prod = existing.FirstOrDefault(x => x.size_Id == s.SizeId);

                            if (prod == null)
                            {
                                var sizeName = sizes.FirstOrDefault(x => x.Id == s.SizeId).Name;
                                prod = new tbl_product
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    SysK = SysK,
                                    parent_Id = parent.Id,
                                    size_Id = s.SizeId,
                                    Name = $"{parent.Name} {sizeName}",
                                    No = ++no,
                                    OpenBalance = 0,
                                    Deleted = false,
                                    Category_Id = parent.CategoryId,
                                    UnitId = dto.UnitId,
                                    StockTypeIndex = dto.StockTypeIndex,
                                    Barcode = s.Barcode,
                                    PriceList = s.Price,

                                };
                                Db.tbl_product.Add(prod);

                                serverChanges.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Insert,
                                    tableName = "tbl_product",
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", prod.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK

                                });
                            }
                            else
                            {
                                // تحديث البيانات الموجودة
                                prod.Barcode = s.Barcode;
                                prod.PriceList = s.Price;

                                serverChanges.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Update,
                                    tableName = "tbl_product",
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", prod.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK

                                });
                            }
                        }
                    }


                    await Db.SaveChangesAsync();

                    tr.Commit();

                    f.InsertIntoLog(
                                     "tbl_products_parents",
                                     "شاشة المنتجات",
                                     isNew ? "إضافة" : "تعديل",
                                     $"تم {(isNew ? "إضافة" : "تعديل")} المجموعة {parent.Name}",
                                     null,
                                     null,
                                     parent.Id,
                                     UserId,
                                     null,
                                     SysK
                                 );


                    // إرسال server changes بعد التأكيد
                    foreach (var sc in serverChanges)
                    {
                        ServerChanges.SaveServerChanges(sc);
                    }

                    return parent;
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