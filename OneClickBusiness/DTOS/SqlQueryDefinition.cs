using System.Collections.Generic;
using System.Data.SqlClient;

namespace OneClickBusiness.DTOS
{
    public class SqlQueryDefinition 
    {
        public string Query { get; set; }
        public List<SqlParameter> Parameters { get; set; }
    }

}
