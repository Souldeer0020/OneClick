using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickBusiness.Common;
using OneClickData.Extentions;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using System.Data.SqlClient;
using System.Globalization;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using OneClickData;
using System.Data;
using System.Linq;
using System.Text;
using System;
using OneClickBusiness.Helpers;

namespace OneClickBusiness.Business
{
    public class ClientsBusiness : BaseService
    {
        MoneySafeTransacionsBusiness moneyTrxBus = null;
        Functions f = new Functions();

        public ClientsBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            moneyTrxBus = new MoneySafeTransacionsBusiness(uow);
        }

        // ======================= العملاء =======================

        public async Task<decimal> GetCustomerDepits(string Id)
        {
            string query = $@"declare @ClientId nvarchar(50) = N'{Id}'
                        declare @SysK nvarchar(50) = N'{SysK}'
                        select ISNULL(sum(value), 0) from (
                        select OpenBalance As value from tbl_clients where Id = @ClientId And SysK = @SysK
                        union All
                        select Bill_Rest As value from tbl_SaleBills where is_refund <> 1 and (IsDeleted <> 1 or IsDeleted is null) and Client_Id = @ClientId And SysK = @SysK
                        union All
                        select -Bill_Rest As value from tbl_SaleBills where is_refund = 1 and (IsDeleted <> 1 or IsDeleted is null) and Client_Id = @ClientId And SysK = @SysK
                        union All
                        select -RecievedFrom As value from tbl_client_payments where (IsDeleted <> 1 or IsDeleted is null) and Client_Id = @ClientId And SysK = @SysK
                        union All
                        select Paidto As value from tbl_client_payments where (IsDeleted <> 1 or IsDeleted is null) and Client_Id = @ClientId And SysK = @SysK
                        union All
                        select -Value As value from ClientsDiscounts where (IsDeleted <> 1 or IsDeleted is null) and ClientId = @ClientId And SysK = @SysK
                        )x";

            decimal billsBalance = Convert.ToDecimal(query.ExecuteScalar(Uow.CS));

            decimal DepitsValue = billsBalance.removeZeros();
            return DepitsValue;
        }


        public async Task<ClientDTO> GetClientById(string id)
        {
            var client = await Db.tbl_clients.Where(c => c.Is_customer == true && (c.Is_Deleted ?? false) != true && c.SysK == SysK && c.Id == id).FirstOrDefaultAsync();
            if (client is null)
                throw new NotFoundException(Messages.ClientNotFound);

            string sql = $@" declare @ClientId nvarchar(50) = N'{client.Id}' 
                    select sum(value) as TotalDepits from (
                    select OpenBalance As value from tbl_clients where Id = @ClientId And SysK='{SysK}'
                    union All
                    select RestPaid As value from tbl_SaleBills where is_refund <> 1 and   IsDeleted <> 1 and Client_Id = @ClientId And SysK='{SysK}'
                    union All
                    select -RestPaid As value from tbl_SaleBills where is_refund = 1 and IsDeleted <> 1 and Client_Id = @ClientId And SysK='{SysK}'
                    union All
                    select -RecievedFrom As value from tbl_client_payments where IsDeleted <> 1 and Client_Id = @ClientId And SysK='{SysK}'
                    union All
                    select Paidto As value from tbl_client_payments where IsDeleted <> 1 and Client_Id = @ClientId And SysK='{SysK}'
                    union All
                    select -Value As value from ClientsDiscounts where IsDeleted <> 1 and ClientId = @ClientId And SysK='{SysK}')x";

            var clientDto = new ClientDTO()
            {
                Id = client.Id,
                ClientNo = client.client_no ?? 0,
                Name = client.client_name,
                Phone = client.client_phone,
                Address = client.client_address,
                OpenBalance = client.OpenBalance ?? 0,
                BranchId = client.branch_id,
                Notes = client.description,
                ClientAndVendor = client.Is_customer == true && client.Is_vendor == true
            };

            var Phones = client.ClientPhones.Where(cp => cp.IsDeleted != true && cp.SysK == SysK).Select(s => new ClientPhoneDTO
            {
                Id = s.Id,
                PhoneNo = s.PhoneNo
            }).ToList();

            var addresses = client.ClientAddresses.Where(cp => cp.IsDeleted != true && cp.SysK == SysK).Select(s => new ClientAddressDTO
            {
                Id = s.Id,
                Address = s.Address
            }).ToList();

            clientDto.Phones.AddRange(Phones);
            clientDto.Addresses.AddRange(addresses);

            return clientDto;
        }

        public async Task<PagedResponse<ClientVM>> GetClientsAsync(PaginationDTO dto, ClientSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new ClientSM();

            int skip = (dto.Page - 1) * dto.PageSize;

            var parameters = new List<SqlParameter>();
            var where = new StringBuilder();

            where.Append("c.Is_customer = 1 ");
            where.Append("AND ISNULL(c.Is_Deleted,0) <> 1 ");
            where.Append("AND c.SysK = @SysK ");
            parameters.Add(new SqlParameter("@SysK", SysK));

            #region Search

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                if (int.TryParse(dto.Search, out int no))
                {
                    where.Append(@" AND (c.client_name LIKE @filter
                  OR c.client_phone LIKE @filter
                  OR c.client_no = @no)");

                    parameters.Add(new SqlParameter("@filter", "%" + dto.Search + "%"));
                    parameters.Add(new SqlParameter("@no", no));
                }
                else
                {
                    where.Append(@" AND (c.client_name LIKE @filter
                  OR c.client_phone LIKE @filter)");

                    parameters.Add(new SqlParameter("@filter", "%" + dto.Search + "%"));
                }
            }

            #endregion

            if (sm.AddedFrom.HasValue)
            {
                sm.AddedFrom = DateFilterHelper.NormalizeFrom(sm.AddedFrom);
                where.Append(" AND c.AddDate >= @addedFrom");
                parameters.Add(new SqlParameter("@addedFrom", sm.AddedFrom.Value));
            }

            if (sm.AddedTo.HasValue)
            {
                sm.AddedTo = DateFilterHelper.NormalizeTo(sm.AddedTo);
                where.Append(" AND c.AddDate < @addedTo");
                parameters.Add(new SqlParameter("@addedTo", sm.AddedTo.Value));
            }

            if (sm.LastBillFrom.HasValue)
            {
                where.Append(" AND lb.LastBillDate >= @billFrom");
                parameters.Add(new SqlParameter("@billFrom", sm.LastBillFrom.Value));
            }

            if (sm.LastBillTo.HasValue)
            {
                sm.LastBillTo = DateFilterHelper.NormalizeTo(sm.LastBillTo);
                where.Append(" AND lb.LastBillDate < @billTo");
                parameters.Add(new SqlParameter("@billTo", sm.LastBillTo.Value));
            }
            if (sm.OrderTypeId != null)
            {
                string billType = Helper.ToArabic((OrderType)sm.OrderTypeId);
                where.Append(" AND lb.type = @billType");
                parameters.Add(new SqlParameter("@billType", billType));
            }
            if (sm.BranchId.HasValue)
            {
                where.Append(" AND c.branch_id = @BranchId ");
                parameters.Add(new SqlParameter("@BranchId", sm.BranchId.Value));
            }

            #region Count Query

            string countSql = $@"
               SELECT COUNT(*)
               FROM tbl_clients c
               LEFT JOIN (
                   SELECT sb.Client_Id,
                          MAX(sb.Date) AS LastBillDate,
                          MAX(sb.type) AS type
                   FROM tbl_SaleBills sb
                   GROUP BY sb.Client_Id
               ) lb ON lb.Client_Id = c.Id AND c.SysK = @SysK
               WHERE {where}";

            int total = await Db.Database.SqlQuery<int>(countSql, parameters.ToArray()).FirstOrDefaultAsync();

            #endregion

            #region Sorting

            string orderBy = "c.client_no DESC";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                switch (sortingDto.ColumnName.ToLower())
                {
                    case "no":
                        orderBy = $"c.client_no {dir}";
                        break;
                    case "name":
                        orderBy = $"c.client_name {dir}";
                        break;
                    case "phone":
                        orderBy = $"c.client_phone {dir}";
                        break;
                    case "adddate":
                        orderBy = $"c.AddDate {dir}";
                        break;
                    case "lastbilldate":
                        orderBy = $"lb.LastBillDate {dir}";
                        break;
                    default:
                        orderBy = "c.client_no DESC";
                        break;
                }
            }

            #endregion

            var parameters2 = parameters.Select(p => new SqlParameter(p.ParameterName, p.Value)).ToList();
            parameters2.Add(new SqlParameter("@offset", skip));
            parameters2.Add(new SqlParameter("@pageSize", dto.PageSize));

            #region Data Query

            string sql = $@"
                            SELECT 
                                c.Id,
                                c.client_no As No,
                                c.client_name As Name,
                                c.client_phone As Phone,
                                c.client_email As Email,
                                c.client_address As Address,
                                ISNULL(c.OpenBalance,0) AS OpenBalance,
                                c.AddDate,
                                lb.LastBillDate,
                                lb.type As Type,
	                        	tbl_branches.branch_name AS BranchName
                            FROM tbl_clients c INNER JOIN
                            tbl_branches ON c.branch_id = tbl_branches.Id AND c.SysK = tbl_branches.SysK
                            LEFT JOIN (
                                SELECT sb.Client_Id,
                                    CONVERT(varchar(10), MAX(sb.Date), 120) AS LastBillDate,
                                    MAX(sb.type) AS type
                                FROM tbl_SaleBills sb
                                GROUP BY sb.Client_Id
                            ) lb ON lb.Client_Id = c.Id 
                            WHERE {where}
                            ORDER BY {orderBy}
                            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

            var data = await Db.Database
                .SqlQuery<ClientVM>(sql, parameters2.ToArray())
                .ToListAsync();

            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            foreach (var item in data)
            {
                item.LastBillDate = item.LastBillDate?.ToString() ?? string.Empty;

                if (lang != "ar")
                {
                    item.Type = Helper.ToEnglish(item.Type) ?? string.Empty;
                }
            }

            #endregion

            return PagedResponse<ClientVM>.Create(data, dto.Page, dto.PageSize, total);
        }

        public async Task<bool> AddEditClientAsync(ClientDTO dto)
        {
            if (!string.IsNullOrEmpty(dto.Phone))
            {
                bool isPhoneExists = await Db.tbl_clients.AnyAsync(x =>
                    x.client_phone == dto.Phone &&
                    x.SysK == SysK &&
                    x.Is_customer == true &&
                    x.IsDeleted != true &&
                    x.Id != dto.Id);

                if (isPhoneExists)
                {
                    throw new ConflictException(Messages.PhoneNoExist);
                }
            }

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_clients client;
                    bool isEdit = !string.IsNullOrEmpty(dto.Id);

                    if (isEdit)
                    {
                        client = await Db.tbl_clients
                            .Include(x => x.ClientPhones)
                            .Include(x => x.ClientAddresses)
                            .FirstOrDefaultAsync(x => x.Id == dto.Id && x.SysK == SysK && x.IsDeleted != true);

                        if (client == null)
                            throw new Exception(Messages.ClientNotFound);

                        client.client_name = dto.Name;
                        client.client_phone = dto.Phone;
                        client.client_address = dto.Address;
                        client.description = dto.Notes;
                        client.OpenBalance = dto.OpenBalance;
                        client.LastModifiedDate = DateTime.Now;
                        client.LastActionUserId = UserId;
                        client.branch_id = dto.BranchId;
                        client.Is_customer = true;
                        client.Is_vendor = dto.ClientAndVendor == true;
                    }
                    else
                    {
                        client = new tbl_clients
                        {
                            Id = Guid.NewGuid().ToString(),
                            client_name = dto.Name,
                            client_phone = dto.Phone,
                            client_address = dto.Address,
                            client_email = "",
                            client_no = await GetClientNoAsync(),
                            OpenBalance = dto.OpenBalance,
                            Is_customer = true,
                            Is_vendor = dto.ClientAndVendor == true,
                            Is_Deleted = false,
                            IsDeleted = false,
                            description = dto.Notes,
                            branch_id = dto.BranchId,
                            AddDate = DateTime.Now,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK
                        };

                        Db.tbl_clients.Add(client);
                    }

                    await Db.SaveChangesAsync();

                    // ===== ServerChange للعميل =====
                    var scClient = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "tbl_clients",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", client.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(scClient);

                    // ===== Phones =====
                    var oldPhones = client.ClientPhones != null ? client.ClientPhones.Where(p => p.IsDeleted != true && p.SysK == SysK).ToList() : new List<ClientPhone>();

                    if (dto.Phones != null && dto.Phones.Any())
                    {
                        foreach (var p in dto.Phones)
                        {
                            if (string.IsNullOrEmpty(p.Id) || p.Id == "0")
                            {
                                var newPhone = new ClientPhone
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    ClientId = client.Id,
                                    PhoneNo = p.PhoneNo,
                                    IsDeleted = false,
                                    InsertDate = DateTime.Now,
                                    CreatedDate = DateTime.Now,
                                    CreatedUserId = UserId,
                                    SysK = SysK
                                };

                                if (client.ClientPhones == null)
                                    client.ClientPhones = new List<ClientPhone>();

                                client.ClientPhones.Add(newPhone);
                                await Db.SaveChangesAsync();

                                ServerChanges.SaveServerChanges(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    tableName = "ClientPhones",
                                    action = ServerAction.Insert,
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", newPhone.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                            else
                            {
                                var phone = oldPhones.FirstOrDefault(x => x.Id == p.Id);
                                if (phone != null)
                                {
                                    phone.PhoneNo = p.PhoneNo;
                                    phone.LastModifiedDate = DateTime.Now;
                                    phone.LastActionUserId = UserId;

                                    oldPhones.Remove(phone);
                                    await Db.SaveChangesAsync();

                                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                                    {
                                        connectionStr = Uow.CS,
                                        tableName = "ClientPhones",
                                        action = ServerAction.Update,
                                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", phone.Id) },
                                        machineId = Uow.MachineId,
                                        synchronization = Uow.sync,
                                        pos = Uow.pos,
                                        SysK = SysK
                                    });
                                }
                            }
                        }
                    }

                    foreach (var p in oldPhones)
                    {
                        p.IsDeleted = true;
                        p.LastModifiedDate = DateTime.Now;
                        p.LastActionUserId = UserId;
                        await Db.SaveChangesAsync();

                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            tableName = "ClientPhones",
                            action = ServerAction.Delete,
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", p.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // إضافة الهاتف الأساسي إذا لم يكن مضافاً مسبقاً
                    if (!string.IsNullOrEmpty(dto.Phone))
                    {
                        bool isMainPhoneExists = await Db.ClientPhones.AnyAsync(p =>
                            p.ClientId == client.Id &&
                            p.PhoneNo == dto.Phone &&
                            p.IsDeleted != true &&
                            p.SysK == SysK);

                        if (!isMainPhoneExists)
                        {
                            var mainClientPhone = new ClientPhone
                            {
                                Id = Guid.NewGuid().ToString(),
                                ClientId = client.Id,
                                PhoneNo = dto.Phone,
                                IsDeleted = false,
                                InsertDate = DateTime.Now,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId,
                                SysK = SysK
                            };

                            Db.ClientPhones.Add(mainClientPhone);
                            await Db.SaveChangesAsync();

                            ServerChanges.SaveServerChanges(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                tableName = "ClientPhones",
                                action = ServerAction.Insert,
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", mainClientPhone.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }

                    // ===== Addresses =====
                    var oldAddresses = client.ClientAddresses != null
                        ? client.ClientAddresses.Where(a => a.IsDeleted != true && a.SysK == SysK).ToList()
                        : new List<ClientAddress>();

                    if (dto.Addresses != null && dto.Addresses.Any())
                    {
                        foreach (var a in dto.Addresses)
                        {
                            if (string.IsNullOrEmpty(a.Id) || a.Id == "0")
                            {
                                var newAddr = new ClientAddress
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    ClientId = client.Id,
                                    Address = a.Address,
                                    IsDeleted = false,
                                    InsertDate = DateTime.Now,
                                    CreatedDate = DateTime.Now,
                                    CreatedUserId = UserId,
                                    SysK = SysK
                                };

                                if (client.ClientAddresses == null)
                                    client.ClientAddresses = new List<ClientAddress>();

                                client.ClientAddresses.Add(newAddr);
                                await Db.SaveChangesAsync();

                                ServerChanges.SaveServerChanges(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    tableName = "ClientAddresses",
                                    action = ServerAction.Insert,
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", newAddr.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                            else
                            {
                                var addr = oldAddresses.FirstOrDefault(x => x.Id == a.Id);
                                if (addr != null)
                                {
                                    addr.Address = a.Address;
                                    addr.LastModifiedDate = DateTime.Now;
                                    addr.LastActionUserId = UserId;

                                    oldAddresses.Remove(addr);
                                    await Db.SaveChangesAsync();

                                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                                    {
                                        connectionStr = Uow.CS,
                                        tableName = "ClientAddresses",
                                        action = ServerAction.Update,
                                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", addr.Id) },
                                        machineId = Uow.MachineId,
                                        synchronization = Uow.sync,
                                        pos = Uow.pos,
                                        SysK = SysK
                                    });
                                }
                            }
                        }
                    }

                    foreach (var a in oldAddresses)
                    {
                        a.IsDeleted = true;
                        a.LastModifiedDate = DateTime.Now;
                        a.LastActionUserId = UserId;
                        await Db.SaveChangesAsync();

                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            tableName = "ClientAddresses",
                            action = ServerAction.Delete,
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", a.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // إضافة العنوان الأساسي إذا لم يكن مضافاً مسبقاً
                    if (!string.IsNullOrEmpty(dto.Address))
                    {
                        bool isMainAddressExists = await Db.ClientAddresses.AnyAsync(a =>
                            a.ClientId == client.Id &&
                            a.Address == dto.Address &&
                            a.IsDeleted != true &&
                            a.SysK == SysK);

                        if (!isMainAddressExists)
                        {
                            var mainClientAddress = new ClientAddress
                            {
                                Id = Guid.NewGuid().ToString(),
                                ClientId = client.Id,
                                Address = dto.Address,
                                IsDeleted = false,
                                InsertDate = DateTime.Now,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId,
                                SysK = SysK
                            };

                            Db.ClientAddresses.Add(mainClientAddress);
                            await Db.SaveChangesAsync();

                            ServerChanges.SaveServerChanges(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                tableName = "ClientAddresses",
                                action = ServerAction.Insert,
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", mainClientAddress.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }

                    tr.Commit();

                    f.InsertIntoLog(
                        "tbl_clients",
                        isEdit ? "تعديل بيانات العميل" : "إضافة عميل",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit
                            ? $"تم تعديل بيانات العميل بإسم ({client.client_name}) ورقم العميل ({client.client_no})"
                            : $"تم إضافة عميل جديد بإسم ({client.client_name}) ورقم العميل ({client.client_no})",
                        null,
                        null,
                        client.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }
        public async Task<int> GetClientNoAsync()
        {
            return (await Db.tbl_clients
                    .Where(x =>
                        x.SysK == SysK &&
                        x.Is_customer == true)
                    .Select(x => (int?)x.client_no)
                    .MaxAsync() ?? 0) + 1;
        }
        public async Task DeleteClientAsync(string clientId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var cl = await Db.tbl_clients.SingleOrDefaultAsync(p => p.Id == clientId && p.SysK == SysK);
                    if (cl == null)
                        throw new Exception(Messages.ClientNotFound);

                    bool hasSaleBills = await Db.tbl_SaleBills
                        .AnyAsync(x =>
                            x.Client_Id == clientId &&
                            x.IsDeleted != true &&
                            x.SysK == SysK);

                    if (hasSaleBills)
                        throw new BadRequestException(Messages.CannotDeleteClientWithBills);

                    bool hasPayments = await Db.tbl_client_payments
                        .AnyAsync(x =>
                            x.Client_Id == clientId &&
                            x.IsDeleted != true &&
                            x.SysK == SysK);

                    if (hasPayments)
                        throw new BadRequestException(Messages.CannotDeleteClientWithPayments);

                    bool hasDiscounts = await Db.ClientsDiscounts
                        .AnyAsync(x =>
                            x.ClientId == clientId &&
                            x.IsDeleted != true &&
                            x.SysK == SysK);

                    if (hasDiscounts)
                        throw new BadRequestException(Messages.CannotDeleteClientWithDiscounts);

                    // تحديث بيانات الحذف
                    cl.Is_Deleted = true;
                    cl.IsDeleted = true;
                    cl.LastActionUserId = UserId;
                    cl.LastModifiedDate = DateTime.Now;

                    // حذف أرقام الهاتف
                    var phones = await Db.ClientPhones.Where(p => p.ClientId == cl.Id && p.IsDeleted != true && p.SysK == SysK).ToListAsync();
                    foreach (var phone in phones)
                    {
                        phone.IsDeleted = true;
                        phone.LastModifiedDate = DateTime.Now;
                        phone.LastActionUserId = UserId;
                    }

                    // حذف العناوين
                    var addresses = await Db.ClientAddresses.Where(p => p.ClientId == cl.Id && p.IsDeleted != true && p.SysK == SysK).ToListAsync();
                    foreach (var address in addresses)
                    {
                        address.IsDeleted = true;
                        address.LastModifiedDate = DateTime.Now;
                        address.LastActionUserId = UserId;
                    }

                    // حفظ التغييرات على السيرفر المحلي
                    await Db.SaveChangesAsync();

                    // ServerChanges (لو تستخدم)
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_clients",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", cl.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    foreach (var phone in phones)
                    {
                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "ClientPhones",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", phone.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    foreach (var address in addresses)
                    {
                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "ClientAddresses",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", address.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // Commit
                    transaction.Commit();

                    // Insert Log بعد Commit
                    f.InsertIntoLog(
                        "tbl_clients",
                        "سجل العملاء",
                        "حذف",
                        $"حذف بيان العميل باسم {cl.client_name} ورقم العميل {cl.client_no}",
                        null,
                        null,
                        cl.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    // تنفيذ ServerChanges بعد Commit
                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
        public async Task<bool> IsPhoneExists(string phone)
        {
            return await Db.tbl_clients
                .AnyAsync(p => p.client_phone == phone
                            && p.IsDeleted != true
                            && p.SysK == SysK);
        }
        public ClientsReportDTO GetClientsReport(ClientSM sm)
        {
            var company = Db.tbl_Company
                .FirstOrDefault(c => c.IsDeleted != true && c.SysK == SysK);

            var branch = Db.tbl_branches
                .FirstOrDefault(b => b.IsDeleted != true && b.Id == BranchId && b.SysK == SysK);

            var query = Db.tbl_clients
                .Where(x => x.IsDeleted != true
                    && x.SysK == SysK
                    && x.Is_customer == true);

            if (sm.FromNum != null)
                query = query.Where(x => x.client_no >= sm.FromNum);

            if (sm.ToNum != null)
                query = query.Where(x => x.client_no <= sm.ToNum);

            var branchName = branch?.branch_name ?? "";

            var data = query
                .OrderBy(x => x.client_no)
                .Select(x => new ClientsRowDTO
                {
                    ClientNo = x.client_no ?? 0,
                    ClientName = x.client_name ?? "",
                    Phone = x.client_phone ?? "",
                    Address = x.client_address ?? "",
                    OpenBalance = x.OpenBalance ?? 0,
                    BranchName = branchName
                })
                .ToList();

            return new ClientsReportDTO
            {
                CompanyName = company?.branch_name ?? "",
                BranchAddress = branch?.branch_address ?? "",
                BranchMobile = (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "",
                Rows = data
            };
        }
        public async Task<List<ClientAddressDTO>> GetClientAddresses(string id)
        {
            return await Db.ClientAddresses
                .Where(c => c.ClientId == id && c.SysK == SysK && c.IsDeleted != true)
                .Select(x => new ClientAddressDTO
                {
                    Id = x.Id,
                    Address = x.Address
                })
                .ToListAsync();
        }
        public async Task<bool> AddEditAddresses(string id, List<ClientAddressDTO> addresses)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var client = await Db.tbl_clients
                        .Include(c => c.ClientAddresses)
                        .FirstOrDefaultAsync(c => c.Id == id && c.SysK == SysK);

                    if (client == null)
                        return false;

                    var oldAddresses = client.ClientAddresses
                        .Where(a => a.IsDeleted != true && a.SysK == SysK)
                        .ToList();

                    var serverChanges = new List<ServerChangeDTO>();

                    foreach (var dto in addresses)
                    {
                        if (string.IsNullOrEmpty(dto.Id))
                        {
                            var newAddr = new ClientAddress
                            {
                                Id = Guid.NewGuid().ToString(),
                                ClientId = client.Id,
                                Address = dto.Address,
                                IsDeleted = false,
                                InsertDate = DateTime.Now,
                                CreatedDate = DateTime.Now,
                                CreatedUserId = UserId,
                                SysK = SysK
                            };

                            client.ClientAddresses.Add(newAddr);

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                tableName = "ClientAddresses",
                                action = ServerAction.Insert,
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", newAddr.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                        else
                        {
                            var addr = oldAddresses.FirstOrDefault(x => x.Id == dto.Id);

                            if (addr == null)
                                throw new NotFoundException(Messages.InvalidInputData);

                            addr.Address = dto.Address;
                            addr.LastModifiedDate = DateTime.Now;
                            addr.LastActionUserId = UserId;

                            oldAddresses.Remove(addr);

                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                tableName = "ClientAddresses",
                                action = ServerAction.Update,
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                                  new KeyValuePair<string, string>("Id", addr.Id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }

                    // Soft Delete
                    foreach (var a in oldAddresses)
                    {
                        a.IsDeleted = true;
                        a.LastModifiedDate = DateTime.Now;
                        a.LastActionUserId = UserId;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            tableName = "ClientAddresses",
                            action = ServerAction.Delete,
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                              new  KeyValuePair<string, string>("Id", a.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    tr.Commit();

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }
        public async Task<ClientDetailsVM> GetClientPreviousSaleBill(string id)
        {
            var client = await Db.tbl_clients.FirstOrDefaultAsync(x => x.Id == id && x.SysK == SysK);
            var result = new ClientDetailsVM
            {
                ClientNo = client.client_no.ToString(),
                AddDate = client.AddDate?.ToString("yyyy-MM-dd"),
                ClientName = client.client_name,
                Address = client.client_address,
                Email = client.client_email,
                OpenBalance = client.OpenBalance ?? 0
            };

            result.Bills = client.tbl_SaleBills
                .Where(p => p.IsDeleted != true && p.SysK == SysK)
                .OrderByDescending(p => p.Count)
                .Select(x => new ClientPreviousSaleBillVM
                {
                    Id = x.Id,
                    BillNo = x.Count,
                    CountPerSession = x.CountPerSession,
                    BillDate = x.Date,
                    DateString = x.Date.ToString("yyyy-MM-dd"),
                    BillTime = x.Date.ToShortTimeString(),

                    ClientName = x.Client_Name ?? "",

                    Total = Math.Round(x.Total ?? 0, 2),
                    DiscountPercent = Math.Round(x.DiscountPercent ?? 0, 2),
                    DiscountValue = Math.Round(x.DiscountValue ?? 0, 2),
                    TotalAfterDiscount = Math.Round(x.TotalAfterDiscount ?? 0, 2),

                    Service = Math.Round(x.Service ?? 0, 2),
                    TotalAfterService = Math.Round(x.TotalAfterService ?? 0, 2),

                    VatPercent = Math.Round(x.VatPercent ?? 0, 2),
                    VatValue = Math.Round(x.VatValue ?? 0, 2),
                    TotalAfterVat = Math.Round(x.TotalAfterVat ?? 0, 2),

                    ChargingCost = Math.Round(x.ChargingCost ?? 0, 2),
                    FinalValue = Math.Round(x.FinalValue ?? 0, 2),

                    Paid = x.Paid,
                    Rest = x.Rest,

                    CasherName = x.tbl_users != null ? x.tbl_users.user_name : "",
                    CasherId = x.tbl_casher_sessions != null ? x.tbl_casher_sessions.Casher_Id : "",

                    DeliveryManName = x.DeliveryManId != null ? x.tbl_deliverymen.de_name : "",
                    SalaCaptainName = x.SalaCaptinId != null ? x.tbl_SalaCaptain.sc_Name : "",

                    ClientPhone = x.Client_Phone,
                    ClientId = x.Client_Id,

                    Type = x.type,
                    BillType = x.is_refund == true ? Messages.SalesReturnInvoice : Messages.SaleInvoice
                }).ToList();

            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            foreach (var bill in result.Bills)
            {
                if (lang != "ar")
                {
                    bill.Type = Helper.ToEnglish(bill.Type);
                }
            }
            return result;
        }

        // ======================= سداد العملاء =======================

        public async Task<PagedResponse<ClientPaymentsVM, ClientPaymentsSummary>> GetPaymentCustomers(PaginationDTO dto, PaymentCustomersSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new PaymentCustomersSM();

            var parameters = new List<SqlParameter>();
            var where = new StringBuilder();

            where.Append("WHERE ISNULL(p.IsDeleted, 0) <> 1 ");
            where.Append("AND c.Is_customer = 1 ");
            where.Append("AND p.SysK = @SysK ");

            parameters.Add(new SqlParameter("@SysK", SysK));

            #region Search

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                int no;
                if (int.TryParse(dto.Search, out no))
                {
                    where.Append(" AND (c.client_name LIKE @Search OR p.No = @No) ");
                    parameters.Add(new SqlParameter("@Search", $"%{dto.Search}%"));
                    parameters.Add(new SqlParameter("@No", no));
                }
                else
                {
                    where.Append(" AND c.client_name LIKE @Search ");
                    parameters.Add(new SqlParameter("@Search", $"%{dto.Search}%"));
                }
            }

            #endregion

            #region Filters

            if (sm.FromNum != null)
            {
                where.Append(" AND p.No >= @FromNum ");
                parameters.Add(new SqlParameter("@FromNum", sm.FromNum));
            }

            if (sm.ToNum != null)
            {
                where.Append(" AND p.No <= @ToNum ");
                parameters.Add(new SqlParameter("@ToNum", sm.ToNum));
            }

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                where.Append(" AND p.Date_Time >= @FromDate ");
                parameters.Add(new SqlParameter("@FromDate", sm.FromDate));
            }

            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                where.Append(" AND p.Date_Time <= @ToDate ");
                parameters.Add(new SqlParameter("@ToDate", sm.ToDate));
            }

            if (!string.IsNullOrEmpty(sm.CasherId))
            {
                where.Append(" AND p.Casher_Id = @CasherId ");
                parameters.Add(new SqlParameter("@CasherId", sm.CasherId));
            }

            #endregion

            #region Sorting

            string orderBy = "p.No DESC";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                switch (sortingDto.ColumnName.ToLower())
                {
                    case "no":
                        orderBy = $"p.No {dir}";
                        break;
                    case "clientname":
                        orderBy = $"c.client_name {dir}";
                        break;
                    case "paidto":
                        orderBy = $"p.Paidto {dir}";
                        break;
                    case "recievedfrom":
                        orderBy = $"p.RecievedFrom {dir}";
                        break;
                    case "datetime":
                        orderBy = $"p.Date_Time {dir}";
                        break;
                    case "sessionno":
                        orderBy = $"s.No {dir}";
                        break;
                    default:
                        orderBy = "p.No DESC";
                        break;
                }
            }

            #endregion

            string sql = $@"
    SELECT 
        p.Id,
        p.No,
        c.Id As ClientId,
        c.client_name,
        ROUND(p.Paidto, 2) AS Paidto,
        ROUND(p.RecievedFrom, 2) AS RecievedFrom,
        cd.Value As DiscountValue,
        p.Date_Time,
        u.user_name,
        p.Casher_Id,
        s.No AS SessionNo,
        p.Notes,
        m.SafeId
    FROM tbl_client_payments AS p
    INNER JOIN tbl_clients AS c ON p.Client_Id = c.Id AND c.SysK = p.SysK
    LEFT JOIN tbl_users AS u ON p.Casher_Id = u.Id AND u.SysK = p.SysK
    LEFT JOIN tbl_casher_sessions AS s ON p.Session_Id = s.Id AND s.SysK = p.SysK
    LEFT JOIN tbl_MoneySafeTrxs AS m ON m.ClientPaymentId = p.Id And ISNULL(m.IsDeleted, 0) <> 1 AND m.SysK = p.SysK
    LEFT Join ClientsDiscounts As cd ON cd.ClientPaymentId = p.Id And ISNULL(cd.IsDeleted, 0) <> 1 And cd.SysK = p.SysK 
    {where}
    ORDER BY {orderBy}";

            DataTable dd = f.GetDataTable(sql, parameters);

            int totalCounts = dd.Rows.Count;

            var DataVMs = dd.AsEnumerable()
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(item => new ClientPaymentsVM
                {
                    Id = item["Id"].ToString(),
                    No = item["No"] == DBNull.Value ? (int?)null : Convert.ToInt32(item["No"]),
                    ClientId = item["ClientId"] == DBNull.Value ? null : item["ClientId"].ToString(),
                    ClientName = item["client_name"]?.ToString(),
                    Paidto = item["Paidto"] == DBNull.Value ? 0 : Convert.ToDouble(item["Paidto"]),
                    RecievedFrom = item["RecievedFrom"] == DBNull.Value ? 0 : Convert.ToDouble(item["RecievedFrom"]),
                    DiscountValue = item["DiscountValue"] == DBNull.Value ? 0 : Convert.ToDecimal(item["DiscountValue"]),
                    DateTime = item["Date_Time"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(item["Date_Time"]),
                    UserName = item["user_name"]?.ToString(),
                    SessionNo = item["SessionNo"] == DBNull.Value ? (int?)null : Convert.ToInt32(item["SessionNo"]),
                    Notes = item["Notes"]?.ToString(),
                    SafeId = item["SafeId"] == DBNull.Value ? null : item["SafeId"].ToString()
                }).ToList();

            double totalPaid = dd.AsEnumerable()
                .Sum(row => Convert.ToDouble(row["Paidto"] == DBNull.Value ? 0 : row["Paidto"]));

            double totalReceived = dd.AsEnumerable()
                .Sum(row => Convert.ToDouble(row["RecievedFrom"] == DBNull.Value ? 0 : row["RecievedFrom"]));

            var summary = new ClientPaymentsSummary
            {
                TotalPaid = totalPaid.ToString("0.00"),
                TotalReceived = totalReceived.ToString("0.00")
            };

            return PagedResponse<ClientPaymentsVM, ClientPaymentsSummary>
                .Create(DataVMs, dto.Page, dto.PageSize, totalCounts, summary);
        }
        public ClientPaymentDTO GetClientPaymentById(string id)
        {
            var payment = Db.tbl_client_payments.Where(c => c.SysK == SysK && c.Id == id && c.IsDeleted != true).FirstOrDefault();
            if (payment is null)
                throw new NotFoundException(Messages.PaymentStatementNotFound);

            decimal discountValue = Db.ClientsDiscounts.Where(x => x.ClientPaymentId == id && x.IsDeleted != true && x.SysK == SysK).Sum(x => (decimal?)x.Value) ?? 0;
            var safe = payment.tbl_MoneySafeTrxs.Where(x => x.ClientPaymentId == id && x.IsDeleted != true && x.SysK == SysK).Select(x => new SafesDTO { SafeId = x.SafeId, Notes = x.Notes }).ToList();

            var result = new ClientPaymentDTO
            {
                Id = payment.Id,
                No = payment.No.Value,
                Date = payment.Date_Time,
                ClientId = payment.Client_Id,
                RecievedFrom = payment.RecievedFrom,
                PaidTo = payment.Paidto,
                Notes = payment.Notes,
                SessionId = payment.Session_Id,
                DiscountValue = discountValue,
                CreatedUserId = payment.CreatedUserId,
                safes = safe
            };

            return result;
        }
        public async Task<int> GetPaymentNoAsync()
        {
            return (await Db.tbl_client_payments
                    .Where(x =>
                        x.SysK == SysK &&
                        x.tbl_clients.Is_customer == true)
                    .Select(x => (int?)x.No)
                    .MaxAsync() ?? 0) + 1;
        }
        public async Task<string> AddEditClientPaymentAsync(ClientPaymentDTO dto, bool isEdit)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_client_payments cp;
                    string actionText;

                    if (isEdit)
                    {
                        cp = await Db.tbl_client_payments
                            .FirstOrDefaultAsync(p => p.Id == dto.Id && p.IsDeleted != true && p.SysK == SysK);

                        if (cp == null)
                            throw new BadRequestException(Messages.PaymentStatementNotFound);

                        cp.Client_Id = dto.ClientId;

                        // ✅ التعديل هنا فقط (إلغاء خصم الخصم مرة تانية)
                        cp.RecievedFrom = dto.RecievedFrom;

                        cp.Paidto = dto.PaidTo;
                        cp.Notes = dto.Notes;
                        cp.Date_Time = dto.Date;

                        actionText = "تعديل";

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_client_payments",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", cp.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }
                    else
                    {
                        cp = new tbl_client_payments
                        {
                            Id = Guid.NewGuid().ToString(),
                            Casher_Id = dto.CreatedUserId,
                            No = await GetPaymentNoAsync(),
                            Client_Id = dto.ClientId,
                            Is_Cash = true,
                            IsDeleted = false,
                            Notes = dto.Notes,

                            // ✅ هنا برضه نفس التعديل
                            RecievedFrom = dto.RecievedFrom,

                            Paidto = dto.PaidTo,
                            Date_Time = dto.Date,
                            Session_Id = dto.SessionId,
                            CreatedUserId = dto.CreatedUserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };

                        Db.tbl_client_payments.Add(cp);

                        actionText = "إضافة";

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_client_payments",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", cp.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();

                    #region Money Safe Transactions

                    var clients = await Db.tbl_clients
                        .FirstOrDefaultAsync(x => x.Id == cp.Client_Id && x.SysK == SysK);

                    var oldSafes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.IsDeleted != true && p.ClientPaymentId == cp.Id && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var trx in oldSafes)
                    {
                        await moneyTrxBus.DeleteAsync(trx.Id);

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    if (dto.safes != null && dto.safes.Any())
                    {
                        int nextNo = (await Db.tbl_MoneySafeTrxs
                                        .Where(x => x.SysK == SysK)
                                        .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        foreach (var safe in dto.safes)
                        {
                            if (dto.RecievedFrom > 0)
                            {
                                var safeTrx = new tbl_MoneySafeTrxs
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = nextNo++,
                                    CasherMachineId = Uow.MachineId,
                                    ConstraintId = "1",
                                    SessionId = cp.Session_Id,
                                    Date = cp.Date_Time,
                                    MoneyIn = dto.RecievedFrom,
                                    MoneyOut = 0,
                                    SafeId = safe.SafeId,
                                    IsDeleted = false,
                                    InsertDate = DateTime.Now,
                                    ClientPaymentId = cp.Id,
                                    UserId = UserId,
                                    Notes = $"تسجيل سداد العميل {clients?.client_name} رقم {cp.No} إلى الخزينة مباشرة",
                                    SysK = SysK
                                };

                                Db.tbl_MoneySafeTrxs.Add(safeTrx);

                                serverChangeDTOs.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Insert,
                                    tableName = "tbl_MoneySafeTrxs",
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safeTrx.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }

                            if (dto.PaidTo > 0)
                            {
                                var safeTrxOut = new tbl_MoneySafeTrxs
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = nextNo++,
                                    CasherMachineId = Uow.MachineId,
                                    ConstraintId = "2",
                                    SessionId = cp.Session_Id,
                                    Date = cp.Date_Time,
                                    MoneyIn = 0,
                                    MoneyOut = dto.PaidTo,
                                    SafeId = safe.SafeId,
                                    IsDeleted = false,
                                    InsertDate = DateTime.Now,
                                    ClientPaymentId = cp.Id,
                                    UserId = UserId,
                                    Notes = $"صرف نقدية للعميل {clients?.client_name} رقم بيان {cp.No} من الخزينة مباشرة",
                                    SysK = SysK
                                };

                                Db.tbl_MoneySafeTrxs.Add(safeTrxOut);

                                serverChangeDTOs.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Insert,
                                    tableName = "tbl_MoneySafeTrxs",
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safeTrxOut.Id) },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                        }
                    }

                    #endregion

                    await Db.SaveChangesAsync();

                    var oldDiscounts = Db.ClientsDiscounts
                        .Where(x => x.ClientPaymentId == cp.Id && x.IsDeleted != true && x.SysK == SysK)
                        .ToList();

                    foreach (var d in oldDiscounts)
                    {
                        d.IsDeleted = true;
                        d.LastModifiedDate = DateTime.Now;

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "ClientsDiscounts",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", d.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    if (dto.DiscountValue > 0)
                    {
                        ClientsDiscount cd = new ClientsDiscount
                        {
                            Id = Guid.NewGuid().ToString(),
                            UserId = dto.CreatedUserId,
                            No = await GetDiscounNoAsync(),
                            ClientId = dto.ClientId,
                            IsDeleted = false,
                            Value = dto.DiscountValue,
                            Date = DateTime.Now,
                            InsertDate = DateTime.Now,
                            SessionId = dto.SessionId,
                            BranchId = dto.BranchId,
                            ClientPaymentId = cp.Id,
                            CreatedUserId = dto.CreatedUserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };

                        Db.ClientsDiscounts.Add(cd);

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "ClientsDiscounts",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", cd.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();

                    transaction.Commit();

                    f.InsertIntoLog(
                        "tbl_client_payments",
                        "شاشة سداد العملاء",
                        actionText,
                        isEdit
                            ? $"تم تعديل بيان سداد عميل رقم ({cp.No})"
                            : $"تم إضافة بيان سداد عميل رقم ({cp.No})",
                        null,
                        null,
                        cp.Id,
                        UserId,
                        dto.SessionId,
                        Uow.SysK
                    );

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    return cp.Id;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
        public async Task DeleteClientPaymentAsync(string paymentId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var payment = await Db.tbl_client_payments.SingleOrDefaultAsync(p => p.Id == paymentId && p.SysK == SysK);
                    if (payment == null)
                        throw new BadRequestException(Messages.PaymentStatementNotFound);
                    // 1️⃣ حذف بيان السداد
                    payment.IsDeleted = true;
                    payment.LastActionUserId = UserId;
                    payment.LastModifiedDate = DateTime.Now;

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_client_payments",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", payment.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    // 2️⃣ حذف الخصم المرتبط إذا موجود
                    var discount = await Db.ClientsDiscounts.FirstOrDefaultAsync(p => p.ClientPaymentId == paymentId && p.IsDeleted != true && p.SysK == SysK);
                    if (discount != null)
                    {
                        discount.IsDeleted = true;
                        discount.LastActionUserId = UserId;
                        discount.LastModifiedDate = DateTime.Now;

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "ClientsDiscounts",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", discount.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });

                    }

                    // حذف أي معاملات خزينة قديمة
                    var safe = await Db.tbl_MoneySafeTrxs.FirstOrDefaultAsync(p => p.ClientPaymentId == paymentId && p.IsDeleted != true && p.SysK == SysK);
                    if (safe != null)
                    {
                        await moneyTrxBus.DeleteAsync(safe.Id);

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safe.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }
                    await Db.SaveChangesAsync();

                    // 3️⃣ Commit Transaction
                    transaction.Commit();

                    // 4️⃣ Insert Log بعد Commit
                    f.InsertIntoLog(
                        "tbl_client_payments",
                        "سجل سداد الزبائن",
                        "حذف",
                        $"تم حذف بيان سداد زبون بإسم {payment.tbl_clients.client_name} ورقم السداد {payment.No}",
                        null,
                        null,
                        payment.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    // 5️⃣ تنفيذ ServerChanges بعد Commit
                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
        public PaymentReportDTO GetClientPaymentBoonReport(string id)
        {
            var obj = Db.tbl_client_payments
                .FirstOrDefault(p => p.Id == id && p.SysK == SysK);

            if (obj == null)
                throw new Exception(Messages.ClientPaymentNotFound);

            var cdobj = Db.ClientsDiscounts
                .FirstOrDefault(p => p.ClientPaymentId == id && p.IsDeleted != true && p.SysK == SysK);

            decimal disPercent = 0;

            if (cdobj != null && (obj.RecievedFrom + cdobj.Value) != 0)
            {
                disPercent = cdobj.Value / (obj.RecievedFrom + cdobj.Value) * 100;
            }

            var f = new Functions(Uow.CS);

            decimal lastBalance = f.GetCustomerDepits(obj.Client_Id, SysK).removeZeros();

            decimal clientBalance = lastBalance + obj.RecievedFrom - obj.Paidto + (cdobj?.Value ?? 0);
            decimal vendorBalance = lastBalance - obj.Paidto + obj.RecievedFrom;

            return new PaymentReportDTO
            {
                CustomerName = obj.tbl_clients?.client_name ?? "",
                No = obj.No,
                Date = obj.Date_Time.ToString(),

                RecievedFrom = obj.RecievedFrom,
                PaidTo = obj.Paidto,

                BalanceBefore = obj.tbl_clients?.Is_customer == true
                    ? clientBalance
                    : vendorBalance * -1,

                Balance = obj.tbl_clients?.Is_customer == true
                    ? lastBalance
                    : lastBalance * -1,

                DisPer = disPercent.removeZeros()
            };
        }
        public ClientPaymentsReportDTO GetClientPaymentsReport(PaymentCustomersSM sm)
        {
            var company = Db.tbl_Company
                .FirstOrDefault(c => c.IsDeleted != true && c.SysK == SysK);

            var branch = Db.tbl_branches
                .FirstOrDefault(b => b.IsDeleted != true && b.Id == BranchId && b.SysK == SysK);

            var query = Db.tbl_client_payments
                .Where(p => p.IsDeleted != true
                    && p.SysK == SysK
                    && p.tbl_clients.Is_vendor == false);

            // 🔍 Filters
            if (sm != null)
            {
                if (sm.FromNum != null)
                    query = query.Where(p => p.No >= sm.FromNum);

                if (sm.ToNum != null)
                    query = query.Where(p => p.No <= sm.ToNum);

                if (sm.FromDate != null)
                {
                    sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                    query = query.Where(p => p.Date_Time >= sm.FromDate);
                }

                if (sm.ToDate != null)
                {
                    sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                    query = query.Where(p => p.Date_Time <= sm.ToDate);
                }

                if (!string.IsNullOrEmpty(sm.ClientId))
                    query = query.Where(p => p.Client_Id == sm.ClientId);
            }

            var data = query
                .OrderBy(p => p.No)
                .Select(p => new ClientPaymentsRowDTO
                {
                    CustomerName = p.tbl_clients.client_name,
                    Date = p.Date_Time,
                    PaidTo = p.Paidto,
                    RecievedFrom = p.RecievedFrom,
                    UserName = p.tbl_users.user_name,
                    No = p.No ?? 0
                })
                .ToList();

            return new ClientPaymentsReportDTO
            {
                CompanyName = company?.branch_name ?? "",
                BranchName = branch?.branch_name ?? "",
                BranchAddress = branch?.branch_address ?? "",
                BranchMobile = (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "",
                Rows = data
            };
        }

        // =======================  خصم العملاء =======================
        public async Task<PagedResponse<ClientsDiscountVM>> GetClientsDiscounts(PaginationDTO dto, ClientsDiscountsSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new ClientsDiscountsSM();

            var parameters = new List<SqlParameter>();
            var where = new StringBuilder();

            parameters.Add(new SqlParameter("@SysK", SysK));

            #region Search

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                int no;
                if (int.TryParse(dto.Search, out no))
                {
                    where.Append(" AND (c.client_name LIKE @Search OR cd.No = @No) ");
                    parameters.Add(new SqlParameter("@Search", $"%{dto.Search}%"));
                    parameters.Add(new SqlParameter("@No", no));
                }
                else
                {
                    where.Append(" AND c.client_name LIKE @Search ");
                    parameters.Add(new SqlParameter("@Search", $"%{dto.Search}%"));
                }
            }

            #endregion

            #region Filters

            if (sm.FromNum != null)
            {
                where.Append(" AND cd.No >= @FromNum ");
                parameters.Add(new SqlParameter("@FromNum", sm.FromNum));
            }

            if (sm.ToNum != null)
            {
                where.Append(" AND cd.No <= @ToNum ");
                parameters.Add(new SqlParameter("@ToNum", sm.ToNum));
            }

            if (!string.IsNullOrEmpty(sm.CasherId))
            {
                where.Append(" AND cd.UserId = @CasherId ");
                parameters.Add(new SqlParameter("@CasherId", sm.CasherId));
            }

            if (sm.BranchId.HasValue)
            {
                where.Append(" AND cd.BranchId = @BranchId ");
                parameters.Add(new SqlParameter("@BranchId", sm.BranchId.Value));
            }

            #endregion

            #region Sorting

            string orderBy = "cd.No DESC";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                switch (sortingDto.ColumnName.ToLower())
                {
                    case "no":
                        orderBy = $"cd.No {dir}";
                        break;
                    case "clientname":
                        orderBy = $"c.client_name {dir}";
                        break;
                    case "value":
                        orderBy = $"cd.Value {dir}";
                        break;
                    case "date":
                        orderBy = $"cd.Date {dir}";
                        break;
                    default:
                        orderBy = "cd.No DESC";
                        break;
                }
            }

            #endregion

            string sql = $@"SELECT 
              cd.Id,
              cd.No,
              c.Id As ClientId,
              c.client_name,
              cd.Date,
              ROUND(cd.Value, 2) AS Value,
              format(cd.Date,'dd/MM/yyyy') AS DateString,
              format(cd.Date,'hh:mm tt') AS TimeString, 
              u.user_name,
              cd.UserId,
              cd.BranchId,
              cd.Notes,
              b.branch_name
        FROM  ClientsDiscounts AS cd
        INNER JOIN
              tbl_clients AS c
              ON cd.ClientId = c.Id
              AND c.SysK = cd.SysK
        INNER JOIN  
              tbl_users AS u 
              ON cd.UserId = u.Id
              AND u.SysK = cd.SysK
        LEFT JOIN tbl_branches AS b 
                      ON cd.BranchId = b.Id AND cd.SysK = b.SysK
        WHERE ISNULL(cd.IsDeleted, 0) <> 1 And cd.SysK = @SysK {where}
        ORDER BY {orderBy}";

            DataTable ddb = f.GetDataTable(sql, parameters);

            int totalCounts = ddb.Rows.Count;

            var DataVMs = ddb.AsEnumerable()
                             .Skip((dto.Page - 1) * dto.PageSize)
                             .Take(dto.PageSize).ToList()
                            .Select(item => new ClientsDiscountVM
                            {
                                Id = item["Id"].ToString(),
                                No = item["No"] == DBNull.Value ? (int?)null : Convert.ToInt32(item["No"]),
                                ClientId = item["ClientId"]?.ToString(),
                                ClientName = item["client_name"]?.ToString(),
                                UserName = item["user_name"]?.ToString(),
                                Date = item["Date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(item["Date"]),
                                Value = item["Value"] == DBNull.Value ? 0 : Convert.ToDecimal(item["Value"]),
                                DateString = item["DateString"] == DBNull.Value ? "" : item["DateString"]?.ToString(),
                                TimeString = item["TimeString"] == DBNull.Value ? "" : item["TimeString"]?.ToString(),
                                BranchName = item["branch_name"]?.ToString(),
                                Notes = item["Notes"].ToString(),
                            }).ToList();

            return PagedResponse<ClientsDiscountVM>.Create(DataVMs, dto.Page, dto.PageSize, totalCounts);
        }
        public async Task<int> GetDiscounNoAsync()
        {
            return (await Db.ClientsDiscounts
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }
        public ClientDiscountDTO GetClientDiscountById(string id)
        {
            var discount = Db.ClientsDiscounts.Where(c => c.SysK == SysK && c.Id == id && c.IsDeleted != true).FirstOrDefault();
            if (discount is null)
                throw new NotFoundException(Messages.ItemNotFound);

            var result = new ClientDiscountDTO
            {
                Id = discount.Id,
                Value = discount.Value,
                ClientId = discount.ClientId,
                UserId = discount.UserId,
                SessionId = discount.SessionId,
                BranchId = discount.BranchId,
                No = (int)discount.No,
                Notes = discount.Notes
            };

            return result;
        }
        public ClientDiscountDTO GetClientDiscountDataById(string id)
        {
            var discount = Db.ClientsDiscounts
                .FirstOrDefault(x => x.Id == id && x.IsDeleted != true && x.SysK == SysK);

            if (discount == null)
                throw new Exception(Messages.DiscountNotFound);

            decimal depits = new Functions(Uow.CS)
                .GetCustomerDepits(discount.ClientId, SysK)
                .removeZeros();

            return new ClientDiscountDTO
            {
                Id = discount.Id,
                ClientId = discount.ClientId,
                No = discount.No ?? 0,
                Value = discount.Value.removeZeros(),
                Depits = depits,
                Notes = discount.Notes,
                BranchId = discount.BranchId
            };
        }
        public async Task<ClientsDiscount> SaveClientDiscountAsync(ClientDiscountDTO dto)
        {
            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    ClientsDiscount entity;
                    bool isEdit = dto.IsEdit;

                    if (isEdit)
                    {
                        entity = await Db.ClientsDiscounts
                                         .FirstOrDefaultAsync(p => p.Id == dto.Id && p.IsDeleted != true && p.SysK == SysK);

                        if (entity == null)
                            throw new Exception(Messages.StatementNotFound);

                        entity.Value = dto.Value.removeZeros();
                        entity.LastModifiedDate = DateTime.Now;
                        entity.UserId = dto.UserId;
                        entity.BranchId = dto.BranchId;
                        entity.Notes = dto.Notes;
                    }
                    else
                    {
                        entity = new ClientsDiscount
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = await GetDiscounNoAsync(),
                            ClientId = dto.ClientId,
                            Value = dto.Value.removeZeros(),
                            Notes = dto.Notes,
                            Date = DateTime.Now,
                            InsertDate = DateTime.Now,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = dto.UserId,
                            UserId = dto.UserId,
                            BranchId = dto.BranchId,
                            SessionId = dto.SessionId,
                            IsDeleted = false,
                            SysK = SysK
                        };

                        Db.ClientsDiscounts.Add(entity);
                    }

                    await Db.SaveChangesAsync();
                    trans.Commit(); // ✅ Commit الأول

                    // 🔄 Server Changes (بعد Commit)
                    var sc = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        tableName = "ClientsDiscounts",
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", entity.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    ServerChanges.SaveServerChanges(sc);

                    // 📝 Insert Log (بعد Commit)
                    f.InsertIntoLog(
                        "ClientsDiscounts",
                        "شاشة خصومات العملاء",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit
                            ? $"تم تعديل خصم عميل رقم ({entity.No}) بقيمة {entity.Value}"
                            : $"تم إضافة خصم عميل رقم ({entity.No}) بقيمة {entity.Value}",
                        null,
                        null,
                        entity.Id,
                        dto.UserId,
                        dto.SessionId,
                        Uow.SysK
                    );

                    return entity;
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }
        public async Task DeleteClientDiscountAsync(string id, string currentUserId)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException(Messages.ItemSelectionRequired);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // استرجاع السجل
                    var cl = await Db.ClientsDiscounts.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);
                    if (cl == null)
                        throw new BadRequestException(Messages.DiscountNotFound);

                    // حذف لوجيكي
                    cl.IsDeleted = true;
                    cl.LastActionUserId = currentUserId;
                    cl.LastModifiedDate = DateTime.Now;

                    // حفظ التغييرات
                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // تسجيل ServerChange
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "ClientsDiscounts",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", cl.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    // تسجيل اللوج
                    f.InsertIntoLog(
                        "ClientsDiscounts",
                        "سجل خصم العملاء",
                        "حذف",
                        $"حذف بيان خصم العميل بإسم {cl.tbl_clients.client_name} رقم خصم العميل هو {cl.No}",
                        null,
                        null,
                        cl.Id,
                        currentUserId,
                        null,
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
        public async Task CollectCheckAsync(string checkId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();
            Functions f = new Functions();

            // 🔹 BeginTransaction بين قوسين باستخدام using
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var check = await Db.BankChecks.SingleOrDefaultAsync(p => p.Id == checkId && p.SysK == SysK);
                    if (check == null) throw new BadRequestException(Messages.CheckNotFound);

                    // 1️⃣ تحديث الشيك
                    check.Ended = true;

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "BankChecks",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", check.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    await Db.SaveChangesAsync();

                    // 2️⃣ إضافة للصندوق
                    tbl_box_inout tbl = new tbl_box_inout
                    {
                        Id = Guid.NewGuid().ToString(),
                        Date = DateTime.Now,
                        Is_In = true,
                        Session_Id = Uow.SessionId,
                        Side = $"تحصيل شيك رقم: {check.No} للعميل: {check.tbl_clients.client_name}",
                        Value = (decimal)check.Value,
                        SysK = SysK
                    };
                    Db.tbl_box_inout.Add(tbl);

                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "tbl_box_inout",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", tbl.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    await Db.SaveChangesAsync();

                    // 🔹 Commit
                    transaction.Commit();

                    // 3️⃣ Insert Log بعد Commit
                    f.InsertIntoLog(
                        "BankChecks",
                        "سجل الشيكات",
                        "تحصيل",
                        $"تم تحصيل شيك رقم {check.No}",
                        null,
                        null,
                        check.Id,
                        UserId,
                        SessionId,
                        Uow.SysK
                    );

                    // 4️⃣ تنفيذ ServerChanges بعد Commit
                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // =======================  خصم العملاء =======================

        public List<ClientSearchVM> GetClientsForSearch(bool isCustomer, string search)
        {
            var query = Db.tbl_clients.Where(x =>
                x.Is_Deleted != true &&
                x.SysK == SysK &&
                x.branch_id == BranchId);

            if (isCustomer)
                query = query.Where(x => x.Is_customer == true);
            else
                query = query.Where(x => x.Is_vendor == true);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.client_name.Contains(search) ||
                    x.client_phone.Contains(search) ||
                    x.client_address.Contains(search));
            }

            return query
                .OrderBy(x => x.client_name)
                .Select(x => new ClientSearchVM
                {
                    Id = x.Id,
                    No = x.client_no ?? 0,
                    Name = x.client_name,
                    Phone = x.client_phone,
                    Address = x.client_address,
                    BranchName = x.tbl_branches.branch_name
                })
                .ToList();
        }

        // =======================  كشف الحساب =======================

        //كشف حساب عميل محمع
        public async Task<PagedResponse<ClientAccountSummaryVM, ClientStatementsSummary>> GetClientStatementsSummary(PaginationDTO dto, ClientConsolidationSM sm, bool isClient = true)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new ClientConsolidationSM();

            decimal TotalBalance = 0;
            decimal balance = 0;
            decimal totalDepits = 0;
            decimal totalCredits = 0;
            decimal totalsales = 0;
            decimal totalRefundedsales = 0;

            List<ClientAccountSummaryVM> rows = new List<ClientAccountSummaryVM>();

            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            List<ClientAccountSum> Source = clientStatementInSummary(sm.ClientId, isClient, lang);
            Source = Source.Where(p => (sm.FromDate == null || p.Date >= sm.FromDate) && (sm.ToDate == null || p.Date <= sm.ToDate)).OrderBy(p => p.Date).ToList();

            totalsales = await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.IsDeleted != true && p.is_refund != true && p.Client_Id == sm.ClientId && (sm.FromDate == null || p.Date >= sm.FromDate) && (sm.ToDate == null || p.Date <= sm.ToDate)).OrderBy(p => p.Date).SumAsync(p => p.FinalValue) ?? 0;
            totalRefundedsales = await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.IsDeleted != true && p.is_refund == true && p.Client_Id == sm.ClientId && (sm.FromDate == null || p.Date >= sm.FromDate) && (sm.ToDate == null || p.Date <= sm.ToDate)).OrderBy(p => p.Date).SumAsync(p => p.FinalValue) ?? 0;

            int totalCounts = Source.Count;
            int counter = 0;
            foreach (var item in Source)
            {
                decimal TempBalance = isClient ? (Convert.ToDecimal(item.depitor) - Convert.ToDecimal(item.creditor)) : (Convert.ToDecimal(item.creditor) - Convert.ToDecimal(item.depitor));
                TotalBalance += TempBalance;
                totalDepits += Convert.ToDecimal(item.depitor);
                totalCredits += Convert.ToDecimal(item.creditor);
            }

            Source = Source.Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToList();

            foreach (var item in Source)
            {
                decimal TempBalance = isClient ? (Convert.ToDecimal(item.depitor) - Convert.ToDecimal(item.creditor)) : (Convert.ToDecimal(item.creditor) - Convert.ToDecimal(item.depitor));
                balance += TempBalance;



                ClientAccountSummaryVM ss = new ClientAccountSummaryVM()
                {
                    No = counter + 1,
                    Date = item.Date,
                    OperationNo = item.OperationNo == null ? "" : item.OperationNo.ToString(),
                    Statement = item.Statement == null ? "" : item.Statement,
                    Notes = item.Notes == null ? "" : item.Notes,
                    Creditor = Math.Round(item.creditor, 2).showThousandSeperatorToStr(),
                    Depitor = Math.Round(item.depitor, 2).showThousandSeperatorToStr(),
                    Balance = balance.showThousandSeperatorToStr()
                };
                rows.Add(ss);
                counter++;
            }
            ClientStatementsSummary summary = new ClientStatementsSummary
            {
                TotalSales = totalsales,
                TotalRefundedSales = totalRefundedsales,
                NetSales = totalsales - totalRefundedsales,
                Creditor = totalCredits,
                Depitor = totalDepits,
                Balance = isClient ? (totalDepits - totalCredits) : (totalCredits - totalDepits),

            };
            return PagedResponse<ClientAccountSummaryVM, ClientStatementsSummary>.Create(rows, dto.Page, dto.PageSize, totalCounts, summary);

        }

        //كشف حساب عميل مفصل    
        public async Task<PagedResponse<ClientAccount, ClientStatementsDetailed>> GetClientStatementsDetailed(PaginationDTO dto, CustomerStatementSM sm, bool isClient = true)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new CustomerStatementSM();


            List<ClientAccount> rows = new List<ClientAccount>();

            decimal balance = 0;
            decimal totalDepits = 0;
            decimal totalCredits = 0;

            decimal? NetSales = 0;

            var currentClient = await Db.tbl_clients.FindAsync(sm.ClientId, SysK);

            if (currentClient is null)
                throw new NotFoundException(Messages.ClientNotFound);
            string branchName = currentClient.tbl_branches.branch_name;

            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            List<ClientStatement> trxs = clientStatementInDetails(sm.ClientId, isClient, lang);

            trxs = trxs.OrderBy(p => p.Date).Where(p => (sm.FromDate == null || p.Date >= sm.FromDate) && (sm.ToDate == null || p.Date <= sm.ToDate)).OrderBy(p => p.Date).ToList();

            int totalCounts = trxs.Count;

            var totalsales = await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.IsDeleted != true && p.is_refund != true && p.Client_Id == sm.ClientId && (sm.FromDate == null || p.Date >= sm.FromDate) && (sm.ToDate == null || p.Date <= sm.ToDate)).OrderBy(p => p.Date).SumAsync(p => p.FinalValue) ?? 0;
            var totalRefundedsales = await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.IsDeleted != true && p.is_refund == true && p.Client_Id == sm.ClientId && (sm.FromDate == null || p.Date >= sm.FromDate) && (sm.ToDate == null || p.Date <= sm.ToDate)).OrderBy(p => p.Date).SumAsync(p => p.FinalValue) ?? 0;

            NetSales = totalsales - totalRefundedsales;

            foreach (var item in trxs)
            {
                decimal TempBalance = isClient ? (Convert.ToDecimal(item.depitor) - Convert.ToDecimal(item.creditor)) : (Convert.ToDecimal(item.creditor) - Convert.ToDecimal(item.depitor));
                balance += TempBalance;
                item.balance = balance;
                totalDepits += item.depitor ?? 0;
                totalCredits += item.creditor ?? 0;
            }

            rows = trxs
               .Skip((dto.Page - 1) * dto.PageSize)
               .Take(dto.PageSize)
               .ToList()
               .Select((item, index) => new ClientAccount
               {
                   No = index + 1,
                   Id = item.Id,
                   Date = item.Date,
                   OperationNo = item.OperationNo != null ? item.OperationNo.ToString() : "",
                   Statement = item.Statement,
                   UnitName = item.UnitName ?? "",
                   quantity = (item.quantity != null && item.quantity != 0) ? item.quantity.Value.removeZeros() : 0,
                   price = (item.price != null && item.price != 0) ? item.price.Value.removeZeros().ToString() : "",
                   depitor = item.depitor == null || item.depitor == 0 ? 0 : Math.Round((decimal)item.depitor, 2),
                   creditor = item.creditor == null || item.creditor == 0 ? 0 : Math.Round((decimal)item.creditor, 2),
                   balance = item.balance == null || item.balance == 0 ? "0" : Math.Round((decimal)item.balance, 2).removeZeros().ToString(),
               }).ToList();

            ClientStatementsDetailed summary = new ClientStatementsDetailed
            {
                TotalSales = totalsales,
                TotalRefundedSales = totalRefundedsales,
                NetSales = NetSales,
                TotalDepitor = totalDepits,
                TotalCreditor = totalCredits,
                TotalBalance = isClient ? (totalDepits - totalCredits) : (totalCredits - totalDepits),
                CompanyName = branchName,
                ClientNo = currentClient.client_no,
                ClientName = currentClient.client_name,
                ClientPhone = currentClient.client_phone,
                ClientAddress = currentClient.client_address

            };
            return PagedResponse<ClientAccount, ClientStatementsDetailed>.Create(rows, dto.Page, dto.PageSize, totalCounts, summary);

        }

        string clientStatementsQuery = $@"
                                union all
                                
                                select Id, AddDate as date, client_no as OperationNo, CASE WHEN @Lang = 'en' THEN N'Opening Balance' ELSE N'رصيد افتتاحي' END AS Statement, '' as UnitName, Notes = '', 0 as quantity, 0 as price, case when Is_vendor = 1 then 0 else convert(float, OpenBalance) end as depitor, case when Is_customer = 1 then 0 else convert(float, OpenBalance) end as creditor, balance = 0, Id AS ClientId
                                from tbl_clients
                                where (Is_Deleted <> 1 or Is_Deleted is null) and(Id = @ClientId or @ClientId is null) and OpenBalance > 0 And SysK = @SysK
                                
                                union all
                                
                                select Id, Date_Time as date, No as OperationNo,
                                CASE WHEN RecievedFrom > 0
                                     THEN CASE WHEN @Lang = 'en' THEN N'Customer Payment' ELSE N'سداد عميل' END
                                     ELSE CASE WHEN @Lang = 'en' THEN N'Supplier Payment' ELSE N'سداد مورد' END
                                END AS Statement,
                                '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, Paidto) as depitor, convert(float, RecievedFrom) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_client_payments
                                where (IsDeleted <> 1 or IsDeleted is null) and(Client_Id = @ClientId or @ClientId is null)  and (RecievedFrom > 0 or Paidto > 0) And SysK = @SysK
                                

                                union all

								select ClientsDiscounts.Id as Id ,Date as date, No as OperationNo, CASE WHEN @Lang = 'en' THEN N'(Customer Discount)' ELSE N'(خصم عميل)' END AS Statement,'' as UnitName, Notes = '', 0 as quantity, 0 as price,   convert(float,0) as depitor,  convert(float,value) as creditor, balance = 0, ClientId AS ClientId
                                from ClientsDiscounts
                                where  (IsDeleted<> 1 or IsDeleted is null) and (ClientId = @ClientId or @ClientId is null) And SysK = @SysK


                                union all

								select VendorsDiscounts.Id as Id ,Date as date, No as OperationNo, CASE WHEN @Lang = 'en' THEN N'(Vendor Discount)' ELSE N'(خصم مورد)' END AS Statement,'' as UnitName, Notes = '', 0 as quantity, 0 as price,   convert(float,value) as depitor,  convert(float,0) as creditor, balance = 0, VendorId AS ClientId
                                from VendorsDiscounts
                                where  (IsDeleted<> 1 or IsDeleted is null) and (VendorId = @ClientId or @ClientId is null) And SysK = @SysK";

        public string getClientQuery(bool isSummary = false, bool isCustomer = true)
        {
            string part = "";
            if (isSummary)
            {
                if (isCustomer)
                    part = @"select Id, Date as date, Count as OperationNo,
                        CASE
                            WHEN is_refund = 1
                                THEN CASE WHEN @Lang = 'en' THEN N'Sales Return' ELSE N'مرتجع بيع' END
                            ELSE
                                CASE WHEN @Lang = 'en' THEN N'Sales Invoice' ELSE N'فاتورة بيع' END
                        END AS Statement,
                         '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when is_refund = 1 then CashPaid + VisaPaid else FinalValue end) as depitor, convert(float, case when (is_refund <> 1 or is_refund is null) or is_refund is null then CashPaid + VisaPaid else FinalValue end) as creditor, balance = 0, Client_Id AS ClientId
                         from tbl_SaleBills
                         where (IsDeleted <> 1 or IsDeleted is null) and(Client_Id = @ClientId or @ClientId is null) And SysK = @SysK";
                else
                    part = @"select Id, Date as date, No as OperationNo,
                            CASE
                                WHEN is_refund = 1
                                    THEN CASE WHEN @Lang = 'en' THEN N'Purchase Return' ELSE N'مرتجع شراء' END
                                ELSE
                                    CASE WHEN @Lang = 'en' THEN N'Purchase Invoice' ELSE N'فاتورة شراء' END
                            END AS Statement,
                            '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when (is_refund <> 1 or is_refund is null) or is_refund is null then Paid else FinalValue end) as depitor, convert(float, case when is_refund = 1 then Paid else FinalValue end) as creditor, balance = 0, Client_Id AS ClientId
                         from tbl_purchase_bills
                         where (IsDeleted <> 1 or IsDeleted is null) and(Client_Id = @ClientId or @ClientId is null) And SysK = @SysK";
            }
            else
            {
                if (isCustomer)
                    part = @"   SELECT bill.Id ,bill.Date as date, bill.Count as OperationNo, tx.Name +
                                CASE
                                    WHEN bill.is_refund = 1
                                        THEN CASE WHEN @Lang = 'en' THEN N' (Sales Return)' ELSE N' (مرتجع بيع)' END
                                    ELSE
                                        CASE WHEN @Lang = 'en' THEN N' (Sale)' ELSE N' (بيع)' END
                                END AS Statement,
                                unit.Name as UnitName, Notes = '', Convert(float,tx.Quantity) as quantity, convert(float,case when tx.Quantity = 0 then 0 else tx.TotalPrice / tx.Quantity end) as price, convert(float ,case when is_refund = 1 then 0 else tx.TotalPrice end) as depitor, convert(float, case when (is_refund <> 1 or is_refund is null) then 0 else tx.TotalPrice end) as creditor, balance = 0, bill.Client_Id AS ClientId
                                FROM tbl_sale_bill_transactions as tx INNER JOIN tbl_SaleBills as bill ON tx.sale_bill_Id = bill.Id And tx.SysK = bill.SysK inner join tbl_units as unit on tx.UnitId = unit.Id And tx.SysK = unit.SysK
                                WHERE (tx.IsDeleted <> 1 or tx.IsDeleted is null) and (bill.Client_Id = @ClientId or @ClientId is null) And tx.SysK = @SysK
                                
                                union all                    
                                select Id ,Date as date, Count as OperationNo,
                                CASE
                                    WHEN is_refund = 1
                                        THEN CASE WHEN @Lang = 'en' THEN N'Sales Return Delivery Charges' ELSE N'مصاريف توصيل مرتجع بيع' END
                                    ELSE
                                        CASE WHEN @Lang = 'en' THEN N'Sales Invoice Delivery Charges' ELSE N'مصاريف توصيل فاتورة بيع' END
                                END AS Statement, 
                                '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when (is_refund <> 1 or is_refund is null) then ChargingCost else 0 end) as depitor, convert(float, case when is_refund = 1 then ChargingCost else 0 end) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_SaleBills
                                where (ChargingCost>0) and (IsDeleted <> 1 or IsDeleted is null) and (Client_Id = @ClientId or @ClientId is null) And SysK = @SysK
                                
                                union all                    
    
                                select Id ,Date as date, Count as OperationNo,
                                CASE
                                    WHEN is_refund = 1
                                        THEN CASE WHEN @Lang = 'en' THEN N'Sales Return Payment' ELSE N'دفعة مرتجع بيع' END
                                    ELSE
                                        CASE WHEN @Lang = 'en' THEN N'Sales Invoice Payment' ELSE N'دفعة فاتورة بيع' END
                                END AS Statement,
                                '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when is_refund = 1 then CashPaid + VisaPaid else 0 end) as depitor, convert(float, case when (is_refund <> 1 or is_refund is null) then CashPaid + VisaPaid else 0 end) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_SaleBills
                                where (CashPaid + VisaPaid > 0) and (IsDeleted <> 1 or IsDeleted is null) and (Client_Id = @ClientId or @ClientId is null) And SysK = @SysK ";

                else
                    part = @"SELECT                         
                            bill.Id,
                            bill.Date as date,
                            bill.No as OperationNo,
                            ISNULL(Product.Name, Component.Name) + 
                            CASE
                                WHEN bill.is_refund = 1
                                    THEN CASE WHEN @Lang = 'en' THEN N' (Purchase Return)' ELSE N' (مرتجع شراء)' END
                                ELSE
                                    CASE WHEN @Lang = 'en' THEN N' (Purchase)' ELSE N' (شراء)' END
                            END AS Statement,
                            unit.Name as UnitName,
                            Notes = '',
                            Convert(float, tx.Quantity) as quantity,
                            convert(float, CASE WHEN tx.Quantity = 0 THEN 0 ELSE tx.TotalPrice / tx.Quantity END) as price,
                            convert(float, CASE WHEN (is_refund <> 1 OR is_refund IS NULL) THEN 0 ELSE tx.TotalPrice END) as depitor,
                            convert(float, CASE WHEN is_refund = 1 THEN 0 ELSE tx.TotalPrice END) as creditor,
                            balance = 0,
                            bill.Client_Id AS ClientId
                        FROM 
                            tbl_Purchase_Bill_Transactions as tx 
                            INNER JOIN tbl_purchase_bills as bill ON tx.Bill_Id = bill.Id And tx.SysK = bill.SysK
                            LEFT JOIN tbl_product as Product ON Product.Id = tx.ItemId And Product.SysK = tx.SysK
                            LEFT JOIN tbl_component as Component ON Component.Id =  tx.Component_Id And Component.SysK = tx.SysK
                            INNER JOIN tbl_units as unit ON tx.UnitId = unit.Id And tx.SysK = unit.SysK
                        WHERE 
                            (bill.Client_Id = @ClientId OR @ClientId IS NULL) And tx.SysK = @SysK 

                                
                                union all                    
                                select Id , Date as date, No as OperationNo,
                                CASE
                                    WHEN is_refund = 1
                                        THEN CASE WHEN @Lang = 'en' THEN N'Purchase Return Delivery Charges' ELSE N'مصاريف توصيل مرتجع شراء' END
                                    ELSE
                                        CASE WHEN @Lang = 'en' THEN N'Purchase Invoice Delivery Charges' ELSE N'مصاريف توصيل فاتورة شراء' END
                                END AS Statement,
                                '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when is_refund = 1 then ChargingCost else 0 end) as depitor, convert(float, case when (is_refund <> 1 or is_refund is null) then ChargingCost else 0 end) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_purchase_bills
                                where (ChargingCost>0) and (IsDeleted <> 1 or IsDeleted is null) and (Client_Id = @ClientId or @ClientId is null) And SysK = @SysK
                                
                                union all                    
    
                                select Id, Date as date, No as OperationNo,
                                CASE
                                    WHEN is_refund = 1
                                        THEN CASE WHEN @Lang = 'en' THEN N'Purchase Return Payment' ELSE N'دفعة مرتجع شراء' END
                                    ELSE
                                        CASE WHEN @Lang = 'en' THEN N'Purchase Invoice Payment' ELSE N'دفعة فاتورة شراء' END
                                END AS Statement,
                                '' as UnitName, Notes = '', 0 as quantity, 0 as price, convert(float, case when (is_refund <> 1 or is_refund is null) then Paid else 0 end) as depitor, convert(float, case when is_refund = 1 then Paid else 0 end) as creditor, balance = 0, Client_Id AS ClientId
                                from tbl_purchase_bills
                                where (Paid > 0) and (IsDeleted <> 1 or IsDeleted is null) and (Client_Id = @ClientId or @ClientId is null) And SysK = @SysK ";
            }

            return part + clientStatementsQuery;
        }

        public List<ClientStatement> clientStatementInDetails(string clientId, bool isCustomer = true, string lang = null)
        {
            try
            {
                lang = lang == "en" ? "en" : "ar";

                string query = $@"
                    DECLARE @ClientId NVARCHAR(50) = N'{clientId}';
                    DECLARE @SysK NVARCHAR(50) = N'{SysK}';
                    DECLARE @Lang NVARCHAR(2) = N'{lang}';

                    {getClientQuery(false, isCustomer)}
                ";

                DataTable dt = query.GetDataTable(Uow.CS);
                List<ClientStatement> statements =
                    (from rw in dt.AsEnumerable()
                     select new ClientStatement()
                     {
                         Id = rw["Id"].ToString(),
                         Date = Convert.ToDateTime(rw["date"]),
                         OperationNo = (rw["OperationNo"] == DBNull.Value || rw["OperationNo"] == null) ? null : (int?)Convert.ToInt32(rw["OperationNo"]),
                         Statement = rw["Statement"].ToString(),
                         UnitName = rw["UnitName"].ToString(),
                         quantity = Convert.ToDecimal(rw["quantity"]),
                         price = Convert.ToDecimal(rw["price"]),
                         depitor = Convert.ToDecimal((rw["depitor"] == DBNull.Value || rw["depitor"] == null) ? 0 : rw["depitor"]),
                         creditor = Convert.ToDecimal((rw["creditor"] == DBNull.Value || rw["creditor"] == null) ? 0 : rw["creditor"]),
                         balance = 0,
                     }).ToList();

                return statements;
            }
            catch
            {
                return new List<ClientStatement>();
            }
        }

        public List<ClientAccountSum> clientStatementInSummary(string clientId, bool isClient = true, string lang = null)
        {
            lang = lang == "en" ? "en" : "ar";


            string query = $@"
                DECLARE @ClientId NVARCHAR(50) = N'{clientId}';
                DECLARE @SysK NVARCHAR(50) = N'{SysK}';
                DECLARE @Lang NVARCHAR(2) = N'{lang}';

                {getClientQuery(isSummary: true, isCustomer: isClient)}
            ";

            DataTable dt = query.GetDataTable(Uow.CS);
            List<ClientAccountSum> statements =
                (from rw in dt.AsEnumerable()
                 select new ClientAccountSum()
                 {
                     Date = Convert.ToDateTime(rw["date"]),
                     OperationNo = (rw["OperationNo"] == DBNull.Value || rw["OperationNo"] == null) ? null : (int?)Convert.ToInt32(rw["OperationNo"]),
                     Statement = rw["Statement"].ToString(),
                     //UnitName = rw["UnitName"].ToString(),
                     //quantity = Convert.ToDecimal(rw["quantity"]),
                     //price = Convert.ToDecimal(rw["price"]),
                     Notes = rw["Notes"].ToString(),
                     depitor = Convert.ToDecimal((rw["depitor"] == DBNull.Value || rw["depitor"] == null) ? 0 : rw["depitor"]),
                     creditor = Convert.ToDecimal((rw["creditor"] == DBNull.Value || rw["creditor"] == null) ? 0 : rw["creditor"]),
                     balance = 0,
                 }).ToList();

            return statements;
        }

        public decimal ClientBalance(string ClientId, bool isCustomer = true/*, DateTime? dateto = null*/, string clientBranchId = null)
        {
            string query = $@"declare @ClientId nvarchar(50) = N'{ClientId}',
                                        {(clientBranchId == null ? "@ClientBranchId nvarchar(50) = NULL" : $"@ClientBranchId nvarchar(50) = N'{clientBranchId}'")} 
                            select sum(x.depitor) as depitor, sum(x.creditor) as creditor
                            from({getClientQuery()}) x";


            List<object> val = query.ExcuteMultiValueQuery(Uow.CS, new List<string> { "depitor", "creditor" });
            decimal depitor = Convert.ToDecimal(val[0]);
            decimal creditor = Convert.ToDecimal(val[1]);

            if (isCustomer)
                return Math.Round(depitor - creditor, 2);

            else
                return Math.Round(creditor - depitor, 2);
        }

        // ======================= العملاء الغير نشطين =======================
        public async Task<PagedResponse<DeActiveClientVM>> GetDeActiveClients(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            DateTime date = DateTime.Now.AddDays(-7).Date;

            var query = Db.tbl_clients.Where(c => c.SysK == SysK && (c.Is_Deleted ?? false) != true && c.IsDeleted != true && (c.Is_customer ?? false) == true && !Db.tbl_SaleBills.Any(sb => (sb.IsDeleted ?? false) != true && sb.SysK == SysK && sb.Client_Id == c.Id && sb.Date >= date));

            if (!string.IsNullOrEmpty(dto.Search))
            {
                query = query.Where(p =>
                    p.client_name.Contains(dto.Search) ||
                    p.client_phone.Contains(dto.Search) ||
                    p.client_address.Contains(dto.Search));
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                switch (sortingDto.ColumnName)
                {
                    case "ClientNo":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.client_no)
                            : query.OrderByDescending(p => p.client_no);
                        break;

                    case "Name":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.client_name)
                            : query.OrderByDescending(p => p.client_name);
                        break;

                    case "Phone":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.client_phone)
                            : query.OrderByDescending(p => p.client_phone);
                        break;

                    case "LastBillDate":
                        query = sortingDto.Dir
                            ? query.OrderBy(p => Db.tbl_SaleBills
                                .Where(sb => (sb.IsDeleted ?? false) != true &&
                                             sb.SysK == SysK &&
                                             sb.Client_Id == p.Id)
                                .Max(sb => (DateTime?)sb.Date))
                            : query.OrderByDescending(p => Db.tbl_SaleBills
                                .Where(sb => (sb.IsDeleted ?? false) != true &&
                                             sb.SysK == SysK &&
                                             sb.Client_Id == p.Id)
                                .Max(sb => (DateTime?)sb.Date));
                        break;

                    default:
                        query = query.OrderByDescending(p => p.client_no);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.client_no);
            }

            var DataVMs = query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList()
                .Select((item, index) => new DeActiveClientVM
                {
                    No = ((dto.Page - 1) * dto.PageSize) + index + 1,
                    ClientNo = item.client_no,
                    Name = item.client_name,
                    Phone = item.client_phone,
                    Address = item.client_address,

                    LastBillDate = Db.tbl_SaleBills
                        .Where(sb =>
                            (sb.IsDeleted ?? false) != true &&
                            sb.SysK == SysK &&
                            sb.Client_Id == item.Id)
                        .OrderByDescending(sb => sb.Date)
                        .Select(sb => (DateTime?)sb.Date)
                        .FirstOrDefault()
                })
                .ToList();

            return PagedResponse<DeActiveClientVM>.Create(
                DataVMs,
                dto.Page,
                dto.PageSize,
                totalCounts);
        }
        public async Task<ReportDTO> GetDeActiveClientsReportAsync(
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

            var result = await GetDeActiveClients(dto, sortingDto);

            var rows = result.Data.Select(x => new
            {
                x.No,
                x.ClientNo,
                x.Name,
                x.Phone,
                x.Address,
                LastBillDate = x.LastBillDate
            }).ToList();

            var pairs = new Dictionary<string, object>
    {
        { "SearchText", search ?? "" },
        { "TotalCount", result.TotalCounts }
    };

            return new ReportDTO
            {
                ReportName = isArabic
                    ? "DeActiveClientsReport_AR.rpt"
                    : "DeActiveClientsReport_EN.rpt",

                ReportTitle = isArabic
                    ? "تقرير العملاء غير النشطين"
                    : "Inactive Clients Report",

                Pairs = pairs,

                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command")
            };
        }
        // ======================= كشف حساب عميل =======================
        public ClientStatementDTO GetClientStatement(string clientId, DateTime? startDate, DateTime? endDate, string lang = null)
        {
            var company = Db.tbl_Company.FirstOrDefault(c => c.IsDeleted != true && c.SysK == SysK);
            var branch = Db.tbl_branches.FirstOrDefault(b => b.IsDeleted != true && b.Id == BranchId && b.SysK == SysK);
            var client = Db.tbl_clients.FirstOrDefault(c => c.IsDeleted != true && c.Id == clientId && c.SysK == SysK);

            if (client is null)
                throw new NotFoundException(Messages.ClientNotFound);

            startDate = DateFilterHelper.NormalizeFrom(startDate);
            endDate = DateFilterHelper.NormalizeTo(endDate);

            var trxs = clientStatementInDetails(clientId, true, lang)
                .Where(p => (startDate == null || p.Date >= startDate) &&
                            (endDate == null || p.Date <= endDate))
                .OrderBy(p => p.Date)
                .ToList();

            decimal totalSales = Db.tbl_SaleBills
                .Where(p => p.IsDeleted != true && p.is_refund != true && p.Client_Id == clientId && p.SysK == SysK
                    && (startDate == null || p.Date >= startDate)
                    && (endDate == null || p.Date <= endDate))
                .Sum(p => (decimal?)p.FinalValue) ?? 0;

            decimal totalRefunds = Db.tbl_SaleBills
                .Where(p => p.IsDeleted != true && p.is_refund == true && p.Client_Id == clientId && p.SysK == SysK
                    && (startDate == null || p.Date >= startDate)
                    && (endDate == null || p.Date <= endDate))
                .Sum(p => (decimal?)p.FinalValue) ?? 0;

            decimal balance = 0;
            decimal totalDepits = 0;
            decimal totalCredits = 0;

            var rows = new List<ClientAccount>();

            foreach (var item in trxs)
            {
                decimal debit = item.depitor ?? 0;
                decimal credit = item.creditor ?? 0;

                balance += (debit - credit);

                totalDepits += debit;
                totalCredits += credit;

                rows.Add(new ClientAccount
                {
                    Id = item.Id,
                    Date = item.Date,
                    OperationNo = item.OperationNo?.ToString() ?? "",
                    Statement = item.Statement,
                    UnitName = item.UnitName ?? "",
                    quantity = item.quantity ?? 0,
                    price = item.price?.ToString() ?? "",

                    depitor = debit,
                    creditor = credit,
                    balance = Math.Round(balance, 2).ToString()
                });
            }

            return new ClientStatementDTO
            {
                CompanyName = company?.branch_name ?? "",
                BranchAddress = branch?.branch_address ?? "",
                BranchMobile = (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "",

                ClientName = client?.client_name ?? "",
                ClientPhone = client?.client_phone ?? "",
                ClientAddress = client?.client_address ?? "",
                ClientCode = client?.client_no ?? 0,

                StartDate = startDate?.ToLongDateString() ?? "",
                EndDate = endDate?.ToLongDateString() ?? "",
                ImageUrl = company?.LogoUrl ?? "",

                Rows = rows,

                TotalDepits = totalDepits,
                TotalCredits = totalCredits,
                Balance = balance,

                TotalSales = totalSales,
                TotalRefundedSales = totalRefunds,
                NetSales = totalSales - totalRefunds
            };
        }

        public ClientStatementSummaryDTO GetClientStatementSummary(string clientId, DateTime? startDate, DateTime? endDate, string lang = null)
        {
            var company = Db.tbl_Company.FirstOrDefault(c => c.IsDeleted != true && c.SysK == SysK);
            var branch = Db.tbl_branches.FirstOrDefault(b => b.IsDeleted != true && b.Id == BranchId && b.SysK == SysK);
            var client = Db.tbl_clients.FirstOrDefault(c => c.IsDeleted != true && c.Id == clientId && c.SysK == SysK);

            if (client is null)
                throw new NotFoundException(Messages.ClientNotFound);

            var source = clientStatementInSummary(clientId, lang: lang)
                .Where(p => (startDate == null || p.Date >= startDate) &&
                            (endDate == null || p.Date <= endDate))
                .OrderBy(p => p.Date)
                .ToList();

            decimal balance = 0;

            var rows = new List<ClientAccountSummery>();

            foreach (var item in source)
            {
                decimal temp = Convert.ToDecimal(item.depitor) - Convert.ToDecimal(item.creditor);
                balance += temp;

                rows.Add(new ClientAccountSummery
                {
                    Date = item.Date,
                    OperationNo = item.OperationNo?.ToString() ?? "",
                    Statement = item.Statement ?? "",
                    Notes = item.Notes ?? "",
                    depitor = Math.Round(item.depitor, 2).showThousandSeperatorToStr(),
                    creditor = Math.Round(item.creditor, 2).showThousandSeperatorToStr(),
                    balance = balance.showThousandSeperatorToStr()
                });
            }

            decimal totalSales = Db.tbl_SaleBills
                .Where(p => p.IsDeleted != true && p.is_refund != true && p.Client_Id == clientId && p.SysK == SysK
                    && (startDate == null || p.Date >= startDate)
                    && (endDate == null || p.Date <= endDate))
                .Sum(p => (decimal?)p.FinalValue) ?? 0;

            decimal totalRefunds = Db.tbl_SaleBills
                .Where(p => p.IsDeleted != true && p.is_refund == true && p.Client_Id == clientId && p.SysK == SysK
                    && (startDate == null || p.Date >= startDate)
                    && (endDate == null || p.Date <= endDate))
                .Sum(p => (decimal?)p.FinalValue) ?? 0;

            return new ClientStatementSummaryDTO
            {
                CompanyName = company?.branch_name ?? "",
                BranchAddress = branch?.branch_address ?? "",
                BranchMobile = (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "",

                ClientName = client?.client_name ?? "",
                ClientCode = client?.client_no ?? 0,
                ClientAddress = client?.client_address ?? "",
                ClientPhone = client?.client_phone ?? "",

                StartDate = startDate?.ToString("yyyy/MM/dd") ?? "",
                EndDate = endDate?.ToString("yyyy/MM/dd") ?? "",

                Rows = rows,

                TotalDepits = source.Sum(p => p.depitor),
                TotalCredits = source.Sum(p => p.creditor),
                TotalBalance = balance,

                TotalSales = totalSales,
                TotalRefundedSales = totalRefunds,
                NetSales = totalSales - totalRefunds
            };
        }
        #region Clients Discounts Report

        public async Task<ReportDTO> GetClientsDiscountReportAsync(
            ClientsDiscountsSM sm,
            string search,
            bool isArabic)
        {
            if (sm == null)
                sm = new ClientsDiscountsSM();

            // جلب كل النتائج بدون Pagination
            var pagination = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetClientsDiscounts(pagination, sm);

            var rows = result?.Data?.Select(x => new
            {
                x.No,
                ClientName = x.ClientName ?? "",
                Value = x.Value,
                Date = x.DateString ?? "",
                Time = x.TimeString ?? "",
                UserName = x.UserName ?? ""
            }).ToList();

            // اسم الكاشير المحدد في الفلاتر
            string casherName = isArabic ? "كل المستخدمين" : "All Users";

            if (!string.IsNullOrWhiteSpace(sm.CasherId))
            {
                var user = await Db.tbl_users
                    .FirstOrDefaultAsync(x =>
                        x.Id == sm.CasherId &&
                        x.SysK == SysK &&
                        x.IsDeleted != true);

                if (user != null)
                    casherName = user.user_name;
            }

            var pairs = new Dictionary<string, object>
    {
        {
            "CasherName",
            casherName
        },
        {
            "FromNum",
            sm.FromNum?.ToString() ?? (isArabic ? "الكل" : "All")
        },
        {
            "ToNum",
            sm.ToNum?.ToString() ?? (isArabic ? "الكل" : "All")
        },
        {
            "SearchText",
            string.IsNullOrWhiteSpace(search)
                ? (isArabic ? "الكل" : "All")
                : search.Trim()
        },
        {
            "TotalCount",
            (rows?.Count ?? 0).ToString()
        }
    };

            string reportName = isArabic
                ? "ClientDiscountReport_AR.rpt"
                : "ClientDiscountReport_EN.rpt";

            string reportTitle = isArabic
                ? "تقرير خصومات العملاء"
                : "Client Discounts Report";

            return new ReportDTO
            {
                ReportName = reportName,
                ReportTitle = reportTitle,
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }

        #endregion
    }

    public class ClientStatement
    {
        public DateTime Date { get; set; }
        public string Id { get; set; }
        public int? OperationNo { get; set; }
        public string Statement { get; set; }
        public string UnitName { get; set; }
        public decimal? quantity { get; set; }
        public decimal? price { get; set; }
        public decimal? depitor { get; set; }
        public decimal? creditor { get; set; }
        public decimal? balance { get; set; }
    }

    public class ClientAccountSum
    {
        public DateTime Date { get; set; }
        public int? OperationNo { get; set; }
        public string Statement { get; set; }
        public int ClientBranch { get; set; }
        public string Notes { get; set; }
        public decimal depitor { get; set; }
        public decimal creditor { get; set; }
        public decimal balance { get; set; }
    }

    public class ClientAccount
    {
        public int No { get; set; }

        public DateTime Date { get; set; }
        public string Id { get; set; }
        public string OperationNo { get; set; }
        public string Statement { get; set; }
        public string UnitName { get; set; }
        public decimal quantity { get; set; }
        public string price { get; set; }
        public decimal depitor { get; set; }
        public decimal creditor { get; set; }
        public string balance { get; set; }
    }
}
