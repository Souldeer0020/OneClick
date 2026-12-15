using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Helpers;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData;
using System;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.Business
{
    public class LogBusiness : BaseService
    {
        Functions f;

        public LogBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<LogVM>> GetAllAsync(PaginationDTO dto, LogSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new LogSM();

            sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
            sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);

            var query = Db.tbl_Log.Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(sm.UserId))
                query = query.Where(x => x.User_Id == sm.UserId);

            if (sm.FromDate.HasValue)
            {
                query = query.Where(x => x.Date >= sm.FromDate);
            }

            if (sm.ToDate.HasValue)
            {
                query = query.Where(x => x.Date <= sm.ToDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p =>
                     (p.Discription != null && p.Discription.Contains(search)) ||
                     (p.Action != null && p.Action.Contains(search)) ||
                     (p.Form != null && p.Form.Contains(search)) ||
                     (p.tbl_users != null && p.tbl_users.user_name.Contains(search)));
            }

            var totalCounts = await query.CountAsync();

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("Form", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Form", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Action", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Action", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Date", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Description", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Discription", sortingDto.Dir);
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
                query = query.OrderByDescending(p => p.Date);
            }

            var rawData = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize).ToListAsync();

            var data = rawData.Select(p => new LogVM
            {
                Form = p.Form,
                Action = p.Action,
                Date = p.Date.HasValue ? p.Date.Value.ToString("yyyy-MM-dd") : "",
                Time = p.Date.HasValue ? p.Date.Value.ToString("hh:mm tt") : "",
                Description = p.Discription,
                UserName = p.tbl_users?.user_name
            }).ToList();

            return PagedResponse<LogVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }
    }
}
