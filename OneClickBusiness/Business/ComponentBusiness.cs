using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Auto_Mapper;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.Runtime.Remoting;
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
    public class ComponentBusiness : BaseService
    {
        Functions f;
        List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

        public ComponentBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.db);
        }

        public int GetNextNo()
        {
            var query = Db.tbl_component
                .Where(p => p.SysK == SysK);

            if (!query.Any())
                return 1;

            return (query.Max(p => p.No) ?? 0) + 1;
        }

        public async Task<PagedResponse<ComponentVM>> GetAllAsync(PaginationDTO dto, ComponentSM sm, SortingDto sortingDto = null)
        {
            if (dto == null) dto = new PaginationDTO();
            if (sm == null) sm = new ComponentSM();

            var query = Db.tbl_component
                .Where(p => p.IsDeleted != true && p.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.Name.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(sm.CategoryId))
            {
                query = query.Where(p => p.CategoryId == sm.CategoryId);
            }

            if (sm.PriceFrom != null)
                query = query.Where(p => p.Price >= sm.PriceFrom);

            if (sm.PriceTo != null)
                query = query.Where(p => p.Price <= sm.PriceTo);

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("ComponentName", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Name", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("CategoryName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_ComponentCategories.Name)
                        : query.OrderByDescending(p => p.tbl_ComponentCategories.Name);
                }
                else if (sortingDto.ColumnName.Equals("UnitName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_units.Name)
                        : query.OrderByDescending(p => p.tbl_units.Name);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(o => o.No);
            }

            var data = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new ComponentVM
                {
                    Id = p.Id,
                    No = p.No,
                    Price = Math.Round(p.Price ?? 0m, 2),
                    MinQuantity = p.MinQuantity,
                    PurchasePrice = Math.Round(p.PurchasePrice ?? 0m, 2),
                    ComponentName = p.Name ?? "---",
                    CategoryName = p.tbl_ComponentCategories.Name,
                    UnitId = p.UnitId,
                    UnitName = p.tbl_units.Name,
                    Barcode = p.Barcode,
                })
                .ToListAsync();

            var componentIds = data.Select(d => d.Id).ToList();

            var balances = await Db.tbl_stock_open_balance
                .Where(p => componentIds.Contains(p.ComponentId)
                            && p.SysK == SysK
                            && p.IsDeleted != true)
                .Select(p => new
                {
                    p.ComponentId,
                    p.StoreId,
                    p.Quantity,
                    StoreName = p.tbl_stores.store_name
                })
                .ToListAsync();

            var groupedBalances = balances
                .GroupBy(b => b.ComponentId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var item in data)
            {
                if (groupedBalances.ContainsKey(item.Id))
                {
                    item.addOpenBalances = groupedBalances[item.Id]
                        .Select(b => new OpenBalancesVM
                        {
                            StoreId = b.StoreId,
                            OpenBalance = b.Quantity,
                            StoreName = b.StoreName
                        }).ToList();
                }
            }

            return PagedResponse<ComponentVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<ComponentVM> GetByIdAsync(string id)
        {
            ComponentVM addition = await Db.tbl_component
                .Where(p => p.Id == id &&
                            p.IsDeleted != true &&
                            p.SysK == SysK)
                .Select(p => new ComponentVM
                {
                    Id = p.Id,
                    No = p.No,
                    Price = Math.Round(p.Price ?? 0m, 2),
                    MinQuantity = p.MinQuantity,
                    PurchasePrice = Math.Round(p.PurchasePrice ?? 0m, 2),
                    ComponentName = p.Name,
                    CategoryId = p.CategoryId,
                    CategoryName = p.tbl_ComponentCategories.Name,
                    UnitId = p.UnitId,
                    UnitName = p.tbl_units.Name,
                    Barcode = p.Barcode,
                    ImagePath = p.ImagePath
                })
                .FirstOrDefaultAsync();

            if (addition == null)
                throw new NotFoundException(Messages.ItemNotFound);

            var existingBalances = await Db.tbl_stock_open_balance
                .Where(p => p.ComponentId == id &&
                            p.SysK == SysK &&
                            p.IsDeleted != true)
                .ToListAsync();

            foreach (var item in existingBalances)
            {
                addition.addOpenBalances.Add(new OpenBalancesVM
                {
                    StoreId = item.StoreId,
                    OpenBalance = item.Quantity,
                    StoreName = item.tbl_stores.store_name
                });
            }

            return addition;
        }

        public async Task<ComponentVM> AddEditComponentAsync(ComponentDTO dto, string id = null)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException(Messages.NameRequired);

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_component component;
                    bool isNew = string.IsNullOrWhiteSpace(id);

                    // إضافة
                    if (isNew)
                    {
                        if (await ExistsByNameAsync(dto.Name))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        if (Db.tbl_component.Any(p => p.IsDeleted != true && p.SysK == SysK && p.Barcode == dto.Barcode))
                            throw new ConflictException(Messages.BarcodeAlreadyExists);

                        int No = 1;
                        if (Db.tbl_component.Any(p => p.IsDeleted != true && p.SysK == SysK))
                            No += Db.tbl_component.Where(p => p.IsDeleted != true && p.SysK == SysK).Max(p => p.No) ?? 0;

                        component = new tbl_component
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = GetNextNo(),
                            Name = dto.Name,
                            Barcode = dto.Barcode,
                            Price = dto.Price,
                            PurchasePrice = dto.PurchasePrice,
                            UnitId = dto.UnitId,
                            CategoryId = dto.CategoryId,
                            ImagePath = dto.ImagePath,
                            IsDeleted = false,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK,
                            OpenBalance = 0,
                            MinQuantity = dto.MinQuantity,
                        };
                        Db.tbl_component.Add(component);
                    }
                    // تعديل
                    else
                    {
                        component = await Db.tbl_component.FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);
                        if (component == null)
                            throw new NotFoundException(Messages.ItemNotFound);

                        if (await ExistsByNameAsync(dto.Name, id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        component.Name = dto.Name;
                        component.Price = dto.Price;
                        component.PurchasePrice = dto.PurchasePrice;
                        component.UnitId = dto.UnitId;
                        component.CategoryId = dto.CategoryId;
                        component.Barcode = dto.Barcode;
                        component.MinQuantity = dto.MinQuantity;
                        component.LastActionUserId = UserId;
                        component.ImagePath = dto.ImagePath;
                        component.LastModifiedDate = DateTime.Now;
                        component.IsDeleted = false;
                    }

                    // التعامل مع OpenBalances
                    var serverChangeDTOs = new List<ServerChangeDTO>();

                    if (dto.OpenBalances != null)
                    {
                        var existingBalances = Db.tbl_stock_open_balance
                            .Where(p => p.ComponentId == component.Id && p.SysK == SysK && p.IsDeleted != true)
                            .ToList();

                        var dtoStores = dto.OpenBalances.Select(x => x.StoreId).ToList();

                        if (dto.OpenBalances.Any())
                        {
                            // تعديل الموجود وحذف الغير موجود
                            foreach (var bal in existingBalances)
                            {
                                if (dtoStores.Contains(bal.StoreId))
                                {
                                    var dtoBal = dto.OpenBalances.First(x => x.StoreId == bal.StoreId);
                                    bal.Quantity = dtoBal.OpenBalance;
                                    bal.LastModifiedDate = DateTime.Now;
                                    bal.LastActionUserId = UserId;
                                    serverChangeDTOs.Add(new ServerChangeDTO
                                    {
                                        connectionStr = Uow.CS,
                                        action = ServerAction.Update,
                                        tableName = "tbl_stock_open_balance",
                                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bal.Id) },
                                        machineId = Uow.MachineId,
                                        synchronization = Uow.sync,
                                        pos = Uow.pos,
                                        SysK = SysK
                                    });
                                }
                                else
                                {
                                    bal.IsDeleted = true;
                                    bal.LastModifiedDate = DateTime.Now;
                                    bal.LastActionUserId = UserId;
                                    serverChangeDTOs.Add(new ServerChangeDTO
                                    {
                                        connectionStr = Uow.CS,
                                        action = ServerAction.Update,
                                        tableName = "tbl_stock_open_balance",
                                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bal.Id) },
                                        machineId = Uow.MachineId,
                                        synchronization = Uow.sync,
                                        pos = Uow.pos,
                                        SysK = SysK
                                    });
                                }
                            }

                            // إضافة الجديد
                            foreach (var dtoBal in dto.OpenBalances)
                            {
                                if (!existingBalances.Any(x => x.StoreId == dtoBal.StoreId))
                                {
                                    var openBalance = new tbl_stock_open_balance
                                    {
                                        SysK = SysK,
                                        Id = Guid.NewGuid().ToString(),
                                        No = component.No,
                                        ComponentId = component.Id,
                                        ProductId = null,
                                        Quantity = dtoBal.OpenBalance,
                                        StoreId = dtoBal.StoreId,
                                        UnitId = component.UnitId,
                                        CreatedDate = DateTime.Now,
                                        CreatedUserId = UserId
                                    };
                                    Db.tbl_stock_open_balance.Add(openBalance);

                                    serverChangeDTOs.Add(new ServerChangeDTO
                                    {
                                        connectionStr = Uow.CS,
                                        action = ServerAction.Insert,
                                        tableName = "tbl_stock_open_balance",
                                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", openBalance.Id) },
                                        machineId = Uow.MachineId,
                                        synchronization = Uow.sync,
                                        pos = Uow.pos,
                                        SysK = SysK
                                    });
                                }
                            }
                        }
                        else
                        {
                            // القائمة فارغة → حذف كل القديم
                            foreach (var bal in Db.tbl_stock_open_balance.Where(p => p.ComponentId == component.Id && p.SysK == SysK && p.IsDeleted != true))
                            {
                                bal.IsDeleted = true;
                                bal.LastModifiedDate = DateTime.Now;
                                bal.LastActionUserId = UserId;

                                serverChangeDTOs.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Update,
                                    tableName = "tbl_stock_open_balance",
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bal.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                        }
                    }

                    // حفظ التغييرات
                    await Db.SaveChangesAsync();

                    // Commit
                    transaction.Commit();

                    // بعد commit: تنفيذ ServerChanges
                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    // بعد commit: ServerChanges
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "tbl_component",
                        keysValues = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>("Id", component.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // Log داخلي
                    f.InsertIntoLog(
                        "tbl_component",
                        "شاشة المواد الخام",
                        isNew ? "إضافة" : "تعديل",
                        $"{(isNew ? "تم إضافة" : "تم تعديل")} مادة: {component.Name}",
                        null,
                        null,
                        component.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    return AutoMapperConfig._mapper.Map<ComponentVM>(component);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var component = await Db.tbl_component
                .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);

            if (component == null)
                throw new NotFoundException(Messages.ItemNotFound);

            // check relations
            bool existItems = Db.tbl_product_components
                .Any(p => p.Component_Id == id && p.IsDeleted != true && p.SysK == SysK);

            if (existItems)
                throw new NotFoundException(Messages.CannotDeleteDueToLinkedItems);

            using (var tx = Db.Database.BeginTransaction())
            {
                try
                {
                    // حذف الـ component
                    component.IsDeleted = true;
                    component.LastActionUserId = UserId;
                    component.LastModifiedDate = DateTime.Now;

                    // حذف الـ OpenBalances المرتبطة
                    var balances = Db.tbl_stock_open_balance
                        .Where(p => p.ComponentId == component.Id && p.SysK == SysK && p.IsDeleted != true)
                        .ToList();

                    foreach (var bal in balances)
                    {
                        bal.IsDeleted = true;
                        bal.LastModifiedDate = DateTime.Now;
                        bal.LastActionUserId = UserId;
                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_stock_open_balance",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bal.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();

                    tx.Commit();

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    ServerChanges.SaveServerChanges(new ServerChangeDTO()
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_component",
                        keysValues = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>("Id", component.Id.ToString())
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    f.InsertIntoLog(
                        "tbl_component",
                        "شاشة الخامات",
                        "حذف",
                        $"تم حذف خامة بأسم: {component.Name}",
                        null,
                        null,
                        component.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    tx.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_component
                .AnyAsync(p => p.Name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        public async Task<List<tbl_units>> GetComponentUnitsAsync(tbl_component item = null, string itemId = null)
        {
            item = item ?? await Db.tbl_component.Where(p => p.Id == itemId && p.IsDeleted != true && p.SysK == SysK).FirstOrDefaultAsync();

            if (item == null)
                return new List<tbl_units>();

            string ITemUnitId = item.UnitId;
            string itemPArentId = item.tbl_units.ParentUnitId;
            if (itemPArentId == null)
            {
                itemPArentId = ITemUnitId;
            }
            var unitsId = Db.tbl_units.Where(p => p.IsDeleted != true && (p.ParentUnitId == itemPArentId || p.Id == itemPArentId) && p.SysK == SysK).Select(x => x.Id).ToList().Distinct();
            return await Db.tbl_units.Where(p => p.IsDeleted != true && unitsId.Contains(p.Id) && p.SysK == SysK).ToListAsync();
        }

        public ReportDTO GetComponentReport(int? fromNo, int? toNo, int langIndex)
        {
            string where = "";

            if (fromNo != null)
                where += $" AND tbl_component.No >= {fromNo}";

            if (toNo != null)
                where += $" AND tbl_component.No <= {toNo}";

            string query = $@"
                             SELECT 
                                   tbl_component.No,
                                   tbl_component.Name,
                                   tbl_component.Barcode,
                                   tbl_component.Price,
                                   tbl_component.IsDeleted,
                                   tbl_units.Name AS UnitName

                             FROM     tbl_component INNER JOIN 
                                      tbl_units ON tbl_component.UnitId = tbl_units.Id AND tbl_units.SysK = tbl_component.SysK
                             WHERE    tbl_component.IsDeleted = 0 AND tbl_component.SysK = '{SysK}' {where}
                             ORDER BY tbl_component.No";

            string reportName = "Component_AR.rpt";
            string reportTitle = "تقرير الخامات";

            if (langIndex == 1)
            {
                reportName = "Component_EN.rpt";
                reportTitle = "Component Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle
            };
        }
    }
}