using OneClickData.Attributes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OneClickData.Extentions
{
    public static class DataTableExtensions
    { 
        public static List<T> DataTableToList<T>(DataTable dt) where T : new()
        {
            var list = new List<T>();
            var props = typeof(T).GetProperties();

            foreach (DataRow row in dt.Rows)
            {
                T obj = new T();

                foreach (var prop in props)
                {
                    var columnName = prop.GetCustomAttribute<ColumnNameAttribute>()?.Name ?? prop.Name;

                    if (!dt.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                        continue;

                    var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    var safeValue = Convert.ChangeType(row[columnName], type);

                    prop.SetValue(obj, safeValue);
                }

                list.Add(obj);
            }

            return list;
        }
    }
}
