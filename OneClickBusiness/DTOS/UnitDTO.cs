using OneClickData.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class UnitDTO
    {
        public string ParentUnitId { get; set; }
        public string Name { get; set; }
        public decimal QuantityFromParent { get; set; }

    }
}
