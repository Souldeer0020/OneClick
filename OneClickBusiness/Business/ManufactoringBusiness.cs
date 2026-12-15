using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Exceptions;
using System.Collections.Generic;
using OneClickBusiness.Resources;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.Sync;
using OneClickBusiness.DTOS;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class ManufactoringBusiness : BaseService
    {
        Functions f;
        public ManufactoringBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        Functions d = new Functions();

        public async Task<PagedResponse<ManufactoringVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_manufactoring.Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.tbl_branches.branch_name.Contains(search) || p.tbl_employees.EmpName.Contains(search) || p.tbl_users.user_name.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("No", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("DateTime", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("ManufactoringDate", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("EmployeeName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_employees.EmpName)
                        : query.OrderByDescending(p => p.tbl_employees.EmpName);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_branches.branch_name)
                        : query.OrderByDescending(p => p.tbl_branches.branch_name);
                }
                else if (sortingDto.ColumnName.Equals("UserName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_users.user_name)
                        : query.OrderByDescending(p => p.tbl_users.user_name);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.No);
            }

            var data = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize).Select(p => new ManufactoringVM
                {
                    Id = p.Id,
                    No = p.No,
                    DateTime = p.ManufactoringDate,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = p.tbl_employees.EmpName,
                    BranchId = p.BranchId.ToString(),
                    BranchName = p.tbl_branches.branch_name,
                    UserName = p.tbl_users.user_name
                }).ToListAsync();

            return PagedResponse<ManufactoringVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<ManufactoringVM> GetManufactoringByIdAsync(string id)
        {
            var manufacturing = await Db.tbl_manufactoring
                .Where(p => p.Id == id && (p.IsDeleted != true && p.Is_Deleted != true) && p.SysK == SysK)
                .Select(p => new
                {
                    p.Id,
                    p.No,
                    p.ManufactoringDate,
                    EmployeeName = p.tbl_employees.EmpName,
                    BranchName = p.tbl_branches.branch_name,
                    UserName = p.tbl_users.user_name,
                    p.BranchId,
                    p.EmployeeId
                })
                .FirstOrDefaultAsync();

            if (manufacturing == null)
                throw new NotFoundException(Messages.ManufacturingProcessNotFound);

            // ✅ StoreId
            var storeId = await Db.tbl_stock_permissions
                .Where(sp => sp.ConstraintRowId == id
                          && sp.SysK == SysK
                          && sp.IsDeleted != true
                          && (sp.ConstraintTypeId == 12 || sp.ConstraintTypeId == 13))
                .Select(sp => sp.store_id)
                .FirstOrDefaultAsync() ?? "";

            // ✅ Used Components
            var usedComponents = await Db.tbl_manufactoring_used_components
                .Where(u => u.ManufactoringId == id
                         && u.IsDeleted != true
                         && u.SysK == SysK)
                .Select(u => new ManufactoringComponentVM
                {
                    ComponentId = u.ComponentId,
                    ComponentName = u.tbl_component.Name,
                    UnitId = u.UnitId,
                    UnitName = u.tbl_units.Name,
                    Quantity = u.Quantity ?? 0m,
                    Cost = u.Cost ?? 0m,
                    TotalCost = u.TotalCost ?? 0m
                })
                .ToListAsync();

            // ✅ Produced Components
            var producedComponents = await Db.tbl_manufactoring_produced_components
                .Where(pc => pc.ManufactoringId == id
                          && pc.IsDeleted != true
                          && pc.SysK == SysK)
                .Select(pc => new ManufactoringComponentVM
                {
                    ComponentId = pc.ComponentId,
                    ComponentName = pc.tbl_component.Name,
                    UnitId = pc.UnitId,
                    UnitName = pc.tbl_units.Name,
                    Quantity = pc.Quantity ?? 0m,
                    Cost = pc.Cost ?? 0m,
                    TotalCost = pc.TotalCost ?? 0m
                })
                .ToListAsync();

            // ✅ Final VM
            return new ManufactoringVM
            {
                Id = manufacturing.Id,
                No = manufacturing.No,
                DateTime = manufacturing.ManufactoringDate,
                EmployeeName = manufacturing.EmployeeName,
                BranchName = manufacturing.BranchName,
                UserName = manufacturing.UserName,
                BranchId = manufacturing.BranchId?.ToString(),
                EmployeeId = manufacturing.EmployeeId,
                StoreId = storeId,
                UsedComponents = usedComponents,
                ProducedComponents = producedComponents
            };
        }

        public async Task<tbl_manufactoring> AddEditManufactoringAsync(ManufactoringDTO dto)
        {
            if (dto == null) throw new BadRequestException(nameof(dto));
            if (string.IsNullOrEmpty(dto.StoreId)) throw new BadRequestException(Messages.PleaseSelectStore);

            if ((dto.UsedComponents == null || dto.UsedComponents.Count == 0) &&
                (dto.ProducedComponents == null || dto.ProducedComponents.Count == 0))
                throw new BadRequestException(Messages.PleaseSelectRow);

            if (string.IsNullOrEmpty(dto.EmployeeId))
                throw new BadRequestException(Messages.EmployeeIdRequired);

            var unitIds = (dto.UsedComponents ?? Enumerable.Empty<ManufactoringUsedDTO>())
                .Select(x => x.UnitId)
                .Concat((dto.ProducedComponents ?? Enumerable.Empty<ManufactoringProducedDTO>())
                .Select(x => x.UnitId))
                .Distinct()
                .ToList();

            var unitFactors = await Db.tbl_units
                .Where(x => unitIds.Contains(x.Id) && x.SysK == SysK && x.IsDeleted != true)
                .ToDictionaryAsync(
                    x => x.Id,
                    x => (decimal?)x.QuantityFromParent ?? 1m
                );

            var serverChanges = new List<ServerChangeDTO>();

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    bool isNew = string.IsNullOrEmpty(dto.Id);

                    tbl_manufactoring manufactoring;

                    tbl_stock_permissions usedPerm = null;
                    tbl_stock_permissions producedPerm = null;

                    if (isNew)
                    {
                        int no = Db.tbl_manufactoring
                            .Where(p => p.BranchId == dto.BranchId &&
                                        p.SysK == SysK)
                            .Select(p => (int?)p.No)
                            .Max() ?? 0;

                        no++;

                        manufactoring = new tbl_manufactoring
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = SysK,
                            BranchId = dto.BranchId,
                            Date = DateTime.Now,
                            ManufactoringDate = dto.ManufactoringDate,
                            EmployeeId = dto.EmployeeId,
                            No = no,
                            UserId = UserId,
                            IsDeleted = false,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                        };

                        Db.tbl_manufactoring.Add(manufactoring);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_manufactoring",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", manufactoring.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        usedPerm = new tbl_stock_permissions
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = SysK,
                            No = Db.tbl_stock_permissions.Any(p => p.SysK == SysK)
                                ? Db.tbl_stock_permissions.Where(p => p.SysK == SysK).Max(p => p.No) + 1
                                : 1,
                            ConstraintRowId = manufactoring.Id,
                            ConstraintTypeId = 12,
                            type = "اذن صرف",
                            branch_id = dto.BranchId,
                            store_id = dto.StoreId,
                            date = dto.ManufactoringDate,
                            IsDeleted = false
                        };

                        producedPerm = new tbl_stock_permissions
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = SysK,
                            No = usedPerm.No + 1,
                            ConstraintRowId = manufactoring.Id,
                            ConstraintTypeId = 13,
                            type = "اذن استلام",
                            branch_id = dto.BranchId,
                            store_id = dto.StoreId,
                            date = dto.ManufactoringDate,
                            IsDeleted = false
                        };

                        Db.tbl_stock_permissions.Add(usedPerm);
                        Db.tbl_stock_permissions.Add(producedPerm);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", usedPerm.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", producedPerm.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }
                    else
                    {
                        manufactoring = Db.tbl_manufactoring
                            .FirstOrDefault(p =>
                                p.Id == dto.Id &&
                                p.IsDeleted != true &&
                                p.SysK == SysK);

                        if (manufactoring == null)
                            throw new NotFoundException(Messages.ManufacturingProcessNotFound);

                        bool branchChanged = manufactoring.BranchId != dto.BranchId;

                        if (branchChanged)
                            manufactoring.BranchId = dto.BranchId;

                        manufactoring.ManufactoringDate = dto.ManufactoringDate;
                        manufactoring.EmployeeId = dto.EmployeeId;
                        manufactoring.LastActionUserId = UserId;
                        manufactoring.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_manufactoring",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", manufactoring.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        usedPerm = Db.tbl_stock_permissions
                            .FirstOrDefault(p =>
                                p.ConstraintRowId == manufactoring.Id &&
                                p.ConstraintTypeId == 12 &&
                                p.SysK == SysK &&
                                p.IsDeleted != true);

                        producedPerm = Db.tbl_stock_permissions
                            .FirstOrDefault(p =>
                                p.ConstraintRowId == manufactoring.Id &&
                                p.ConstraintTypeId == 13 &&
                                p.SysK == SysK &&
                                p.IsDeleted != true);

                        if (usedPerm != null)
                        {
                            usedPerm.branch_id = dto.BranchId;
                            usedPerm.store_id = dto.StoreId;
                            usedPerm.date = dto.ManufactoringDate;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_stock_permissions",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", usedPerm.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                        if (producedPerm != null)
                        {
                            producedPerm.branch_id = dto.BranchId;
                            producedPerm.store_id = dto.StoreId;
                            producedPerm.date = dto.ManufactoringDate;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_stock_permissions",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", producedPerm.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                        var usedIds = dto.UsedComponents?
                        .Select(x => x.ComponentId)
                        .ToHashSet() ?? new HashSet<string>();

                        var deletedUsedRows = Db.tbl_manufactoring_used_components
                            .Where(x =>
                                x.ManufactoringId == manufactoring.Id &&
                                x.SysK == SysK &&
                                x.IsDeleted != true &&
                                !usedIds.Contains(x.ComponentId))
                            .ToList();

                        foreach (var row in deletedUsedRows)
                        {
                            row.IsDeleted = true;
                            row.LastModifiedDate = DateTime.Now;
                            row.LastActionUserId = UserId;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_manufactoring_used_components",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", row.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                        var deletedUsedPermInfo = Db.tbl_stock_permissions_info
                            .Where(x =>
                                x.stock_permission_id == usedPerm.Id &&
                                x.IsDeleted != true &&
                                x.SysK == SysK &&
                                !usedIds.Contains(x.component_Id))
                            .ToList();

                        foreach (var row in deletedUsedPermInfo)
                        {
                            row.IsDeleted = true;
                            row.LastModifiedDate = DateTime.Now;
                            row.LastActionUserId = UserId;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", row.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                        var producedIds = dto.ProducedComponents?
                            .Select(x => x.ComponentId)
                            .ToHashSet() ?? new HashSet<string>();

                        var deletedProducedRows = Db.tbl_manufactoring_produced_components
                            .Where(x =>
                                x.ManufactoringId == manufactoring.Id &&
                                x.SysK == SysK &&
                                x.IsDeleted != true &&
                                !producedIds.Contains(x.ComponentId))
                            .ToList();

                        foreach (var row in deletedProducedRows)
                        {
                            row.IsDeleted = true;
                            row.LastModifiedDate = DateTime.Now;
                            row.LastActionUserId = UserId;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_manufactoring_produced_components",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", row.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                        var deletedProducedPermInfo = Db.tbl_stock_permissions_info
                            .Where(x =>
                            x.stock_permission_id == producedPerm.Id &&
                            x.IsDeleted != true &&
                            x.SysK == SysK &&
                            !producedIds.Contains(x.component_Id))
                            .ToList();

                        foreach (var row in deletedProducedPermInfo)
                        {
                            row.IsDeleted = true;
                            row.LastModifiedDate = DateTime.Now;
                            row.LastActionUserId = UserId;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", row.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                    }

                    // ========================= USED COMPONENTS =========================

                    if (dto.UsedComponents?.Any(x => x.Quantity <= 0) == true)
                        throw new BadRequestException(Messages.QuantityMustBeGreaterThanZero);

                    foreach (var u in dto.UsedComponents ?? Enumerable.Empty<ManufactoringUsedDTO>())
                    {
                        var existing = Db.tbl_manufactoring_used_components
                            .FirstOrDefault(p =>
                                p.ComponentId == u.ComponentId &&
                                p.ManufactoringId == manufactoring.Id &&
                                p.SysK == SysK &&
                                p.IsDeleted != true);

                        if (existing != null)
                        {
                            existing.Quantity = u.Quantity;
                            existing.Cost = u.Cost;
                            existing.TotalCost = u.TotalCost;
                            existing.UnitId = u.UnitId;
                            existing.LastModifiedDate = DateTime.Now;
                            existing.LastActionUserId = UserId;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_manufactoring_used_components",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", existing.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                        else
                        {
                            var newUsed = new tbl_manufactoring_used_components
                            {
                                Id = Guid.NewGuid().ToString(),
                                SysK = SysK,
                                ComponentId = u.ComponentId,
                                ManufactoringId = manufactoring.Id,
                                UnitId = u.UnitId,
                                Quantity = u.Quantity,
                                Cost = u.Cost,
                                TotalCost = u.TotalCost,
                                No = 0,
                                IsDeleted = false,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId,
                            };

                            Db.tbl_manufactoring_used_components.Add(newUsed);

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_manufactoring_used_components",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", newUsed.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }

                        var permInfo = Db.tbl_stock_permissions_info
                            .FirstOrDefault(p =>
                                p.stock_permission_id == usedPerm.Id &&
                                p.component_Id == u.ComponentId &&
                                p.IsDeleted != true &&
                                p.SysK == SysK);
                       
                        var unitFactor = GetUnitFactor(unitFactors, u.UnitId);

                        if (permInfo != null)
                        {
                            permInfo.stock_out = (double?)(u.Quantity * unitFactor);
                            permInfo.stock_in = 0;
                            permInfo.TrxUnitId = u.UnitId;
                            permInfo.IsDeleted = false;
                            permInfo.LastModifiedDate = DateTime.Now;
                            permInfo.LastActionUserId = UserId;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", permInfo.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                        else
                        {
                            var newPermInfo = new tbl_stock_permissions_info
                            {
                                Id = Guid.NewGuid().ToString(),
                                SysK = SysK,
                                stock_permission_id = usedPerm.Id,
                                component_Id = u.ComponentId,
                                stock_out = (double?)(u.Quantity * unitFactor),
                                stock_in = 0,
                                TrxUnitId = u.UnitId,
                                IsDeleted = false,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId
                            };

                            Db.tbl_stock_permissions_info.Add(newPermInfo);

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", newPermInfo.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }

                    // ========================= PRODUCED COMPONENTS =========================

                    if (dto.ProducedComponents?.Any(x => x.Quantity <= 0) == true)
                        throw new BadRequestException(Messages.QuantityMustBeGreaterThanZero);

                    foreach (var p in dto.ProducedComponents ?? Enumerable.Empty<ManufactoringProducedDTO>())
                    {
                        var existing = Db.tbl_manufactoring_produced_components
                            .FirstOrDefault(x =>
                                x.ComponentId == p.ComponentId &&
                                x.ManufactoringId == manufactoring.Id &&
                                x.SysK == SysK &&
                                x.IsDeleted != true);

                        if (existing != null)
                        {
                            existing.Quantity = p.Quantity;
                            existing.TotalCost = p.TotalCost;
                            existing.Cost = p.TotalCost / p.Quantity;
                            existing.UnitId = p.UnitId;
                            existing.LastModifiedDate = DateTime.Now;
                            existing.LastActionUserId = UserId;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_manufactoring_produced_components",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", existing.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                        else
                        {
                            var newProd = new tbl_manufactoring_produced_components
                            {
                                Id = Guid.NewGuid().ToString(),
                                SysK = SysK,
                                ComponentId = p.ComponentId,
                                ManufactoringId = manufactoring.Id,
                                UnitId = p.UnitId,
                                Quantity = p.Quantity,
                                Cost = p.TotalCost / p.Quantity,
                                TotalCost = p.TotalCost,
                                No = 0,
                                IsDeleted = false,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId,
                            };

                            Db.tbl_manufactoring_produced_components.Add(newProd);

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_manufactoring_produced_components",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", newProd.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    
                        var unitFactor = GetUnitFactor(unitFactors, p.UnitId);

                        var permInfo = Db.tbl_stock_permissions_info
                            .FirstOrDefault(x =>
                                x.stock_permission_id == producedPerm.Id &&
                                x.component_Id == p.ComponentId &&
                                x.IsDeleted != true &&
                                x.SysK == SysK);

                        if (permInfo != null)
                        {
                            permInfo.stock_in = (double?)(p.Quantity * unitFactor);
                            permInfo.stock_out = 0;
                            permInfo.TrxUnitId = p.UnitId;
                            permInfo.IsDeleted = false;
                            permInfo.LastModifiedDate = DateTime.Now;
                            permInfo.LastActionUserId = UserId;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", permInfo.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                        else
                        {
                            var newPermInfo = new tbl_stock_permissions_info
                            {
                                Id = Guid.NewGuid().ToString(),
                                SysK = SysK,
                                stock_permission_id = producedPerm.Id,
                                component_Id = p.ComponentId,
                                stock_in = (double?)(p.Quantity * unitFactor),
                                stock_out = 0,
                                TrxUnitId = p.UnitId,
                                IsDeleted = false,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId
                            };

                            Db.tbl_stock_permissions_info.Add(newPermInfo);

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("Id", newPermInfo.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    f.InsertIntoLog(
                        "tbl_manufactoring",
                        "شاشة التصنيع",
                        isNew ? "إضافة" : "تعديل",
                        $"تم {(isNew ? "إضافة" : "تعديل")} عملية تصنيع رقم {manufactoring.No}",
                        null,
                        null,
                        manufactoring.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    return manufactoring;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteManufactoringAsync(string id)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var man = await Db.tbl_manufactoring
                        .FirstOrDefaultAsync(p =>
                            p.Id == id &&
                            p.SysK == SysK &&
                            p.IsDeleted != true);

                    if (man == null)
                        return false;

                    var serverChanges = new List<ServerChangeDTO>();

                    // ===== Produced Components =====
                    var producedComponents = Db.tbl_manufactoring_produced_components
                        .Where(x =>
                            x.ManufactoringId == man.Id &&
                            x.SysK == SysK &&
                            x.IsDeleted != true)
                        .ToList();

                    foreach (var prod in producedComponents)
                    {
                        prod.IsDeleted = true;
                        prod.Is_Deleted = true;
                        prod.LastActionUserId = UserId;
                        prod.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_manufactoring_produced_components",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", prod.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // ===== Used Components =====
                    var usedComponents = Db.tbl_manufactoring_used_components
                        .Where(x =>
                            x.ManufactoringId == man.Id &&
                            x.SysK == SysK &&
                            x.IsDeleted != true)
                        .ToList();

                    foreach (var used in usedComponents)
                    {
                        used.IsDeleted = true;
                        used.LastActionUserId = UserId;
                        used.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_manufactoring_used_components",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", used.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // ===== Stock Permissions =====
                    var permissions = Db.tbl_stock_permissions
                        .Where(p =>
                            p.ConstraintRowId == man.Id &&
                            p.SysK == SysK &&
                            p.IsDeleted != true &&
                            (p.ConstraintTypeId == 12 || p.ConstraintTypeId == 13))
                        .ToList();

                    foreach (var perm in permissions)
                    {
                        var infos = Db.tbl_stock_permissions_info
                            .Where(x =>
                                x.stock_permission_id == perm.Id &&
                                x.SysK == SysK &&
                                x.IsDeleted != true)
                            .ToList();

                        foreach (var info in infos)
                        {
                            info.IsDeleted = true;
                            info.LastActionUserId = UserId;
                            info.LastModifiedDate = DateTime.Now;

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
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
                        }

                        perm.IsDeleted = true;
                        perm.LastActionUserId = UserId;
                        perm.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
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
                    }

                    // ===== Manufactoring =====
                    man.IsDeleted = true;
                    man.LastActionUserId = UserId;
                    man.LastModifiedDate = DateTime.Now;

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_manufactoring",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", man.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    f.InsertIntoLog(
                        "tbl_manufactoring",
                        "شاشة التصنيع",
                        "حذف",
                        $"تم حذف عملية تصنيع رقم {man.No}",
                        null,
                        null,
                        man.Id,
                        UserId,
                        SessionId,
                        SysK);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw new ServerException(Messages.ErrorWhileDeleting);
                }
            }
        }
        #region Manufactoring Report
        public async Task<ReportDTO> GetManufactoringReportAsync(
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetAllAsync(dto, sortingDto);
            var rows = result?.Data?.Select(x => new
            {
                x.No,
                DateTime = x.DateTime.HasValue
                    ? x.DateTime.Value.ToString("dd/MM/yyyy hh:mm tt", System.Globalization.CultureInfo.InvariantCulture)
                    : "",
                x.EmployeeName,
                x.BranchName,
                x.UserName
            }).ToList();

            var pairs = new Dictionary<string, object>
    {
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalCount", (rows?.Count ?? 0).ToString() }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "ManufactoringReport_AR.rpt" : "ManufactoringReport_EN.rpt",
                ReportTitle = isArabic ? "تقرير عمليات التصنيع" : "Manufacturing Operations Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
        private decimal GetUnitFactor(Dictionary<string, decimal> unitFactors, string unitId)
        {
            return unitFactors.TryGetValue(unitId, out var factor)
                ? factor
                : 1m;
        }
    }
}