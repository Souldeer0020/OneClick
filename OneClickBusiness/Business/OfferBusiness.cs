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
    public class OfferBusiness : BaseService
    {
        Functions f;
        public OfferBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<ProductOfferVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_product
                .Where(p =>
                    (p.Deleted != true && p.IsDeleted != true) &&
                    p.TypeId == 2 &&
                    p.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.Name.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("Price", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("PriceList", sortingDto.Dir);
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
                .Take(dto.PageSize)
                .Select(p => new
                {
                    p.Id,
                    p.No,
                    p.Name,
                    p.PriceList,
                    p.IfOfferSupportedCats,
                    CategoryName = p.tbl_categories.category_name,
                    p.Barcode
                })
                .ToListAsync();

            var categoriesLookup = await Db.tbl_categories
                .Where(c => c.SysK == SysK && c.IsDeleted != true)
                .Select(c => new
                {
                    c.Id,
                    c.category_name
                })
                .ToListAsync();

            var result = data.Select(p =>
            {
                var ids = (p.IfOfferSupportedCats ?? "")
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .ToList();

                var names = categoriesLookup
                    .Where(c => ids.Contains(c.Id))
                    .Select(c => c.category_name)
                    .ToList();

                return new ProductOfferVM
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.Name,
                    Price = p.PriceList,
                    Categories = names,
                    CategoryName = p.CategoryName,
                    Barcode = p.Barcode
                };
            }).ToList();

            return PagedResponse<ProductOfferVM>.Create(result, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<int> GetOfferMaxNoAsync()
        {
            return (await Db.tbl_product
                            .Where(x => x.SysK == SysK && x.TypeId == 2)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }

        public string GetDefaultCategoryId()
        {
            return Db.tbl_Company
                .Where(x => x.IsDeleted != true && x.SysK == SysK)
                .Select(x => x.DefaultCategoryId)
                .FirstOrDefault();
        }

        public async Task<ProductOfferVM> GetByIdAsync(string id)
        {
            var p = await Db.tbl_product
                .Where(x => x.Id == id && x.SysK == SysK && x.IsDeleted != true && x.Deleted != true)
                .FirstOrDefaultAsync();

            if (p == null) return null;

            return new ProductOfferVM
            {
                Id = p.Id,
                No = p.No,
                Name = p.Name,
                Price = p.PriceList,
                Categories = (p.IfOfferSupportedCats ?? "")
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .ToList()
            };
        }

        public async Task<tbl_product> AddEditOfferAsync(ProductOfferDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var serverChanges = new List<ServerChangeDTO>();

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    bool isNew = string.IsNullOrEmpty(dto.Id);

                    tbl_product offer;

                    if (isNew)
                    {
                        string barcode = Functions.RandomString(10);

                        offer = new tbl_product
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = await GetOfferMaxNoAsync(),
                            Name = dto.Name,
                            PriceList = dto.Price,
                            Barcode = string.IsNullOrEmpty(dto.Barcode) ? barcode : dto.Barcode,
                            Deleted = false,
                            IsDeleted = false,
                            Category_Id = dto.CategoryId,
                            TypeId = 2,
                            StockTypeIndex = 2,
                            IsAddition = false,
                            arrange = dto.No,
                            OpenBalance = 0,
                            UnitId = dto.UnitId ?? "1",
                            IfOfferSupportedCats = string.Join(",", dto.SupportedCategories ?? new List<string>()),
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK
                        };

                        Db.tbl_product.Add(offer);

                        // ===== ServerChange Insert =====
                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_product",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", offer.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }
                    else
                    {
                        offer = await Db.tbl_product.FirstOrDefaultAsync(x => x.Id == dto.Id && x.SysK == SysK && x.Deleted != true && x.IsDeleted != true);
                        if (offer == null)
                            throw new NotFoundException(Messages.OfferNotFoundForEdit);

                        //offer.No = dto.No;
                        offer.Name = dto.Name;
                        offer.PriceList = dto.Price;
                        //offer.arrange = dto.No;
                        offer.IfOfferSupportedCats = string.Join(",", dto.SupportedCategories ?? new List<string>());
                        offer.LastActionUserId = UserId;
                        offer.LastModifiedDate = DateTime.Now;

                        // ===== ServerChange Update =====
                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_product",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", offer.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // ===== Insert Log =====
                    f.InsertIntoLog(
                        "tbl_product",
                        "شاشة العروض",
                        isNew ? "إضافة" : "تعديل",
                        $"تم {(isNew ? "إضافة" : "تعديل")} عرض {offer.Name}",
                        null,
                        null,
                        offer.Id,
                        UserId,
                        null, // SessionId لو موجود تحطه هنا
                        SysK
                    );

                    // ===== حفظ ServerChanges =====
                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    return offer;
                }
                catch(Exception ex)
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<tbl_product> DeleteOfferAsync(string offerId)
        {
            if (string.IsNullOrEmpty(offerId))
                throw new ArgumentNullException(nameof(offerId));

            var serverChanges = new List<ServerChangeDTO>();

            var offer = Db.tbl_product.FirstOrDefault(p => p.Id == offerId && p.SysK == SysK && p.IsDeleted != true && p.Deleted != true);
            if (offer == null)
                throw new System.Exception(Messages.OfferNotFound);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    offer.Deleted = true;
                    offer.IsDeleted = true;

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_product",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", offer.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK

                    });

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    // ===== Insert Log =====
                    f.InsertIntoLog(
                        "tbl_product",
                        "شاشة العروض",
                        "حذف",
                        $"تم حذف العرض رقم {offer.No} - {offer.Name}",
                        null,
                        null,
                        offer.Id,
                        UserId,
                        null, // لو فيه sessionId ممكن تحطه هنا
                        SysK
                    );

                    return offer; // مهم علشان نستخدمه في اللوج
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