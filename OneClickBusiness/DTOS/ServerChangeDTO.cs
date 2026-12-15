using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.DTOS
{
    public class ServerChangeDTO
    {
        public string connectionStr { set; get; }
        public ServerAction action { set; get; }
        public string tableName { set; get; }
        public List<KeyValuePair<string, string>> keysValues { set; get; }
        public bool synchronization { set; get; }
        public bool pos { set; get; }
        public int machineId { set; get; }
        public string SysK { set; get; }
    }


}
