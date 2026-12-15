using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class PaginationDTO
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public string Search { get; set; }
    }

}
