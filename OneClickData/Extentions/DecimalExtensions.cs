using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickData.Extentions
{
    public static class DecimalExtensions
    {
        public static object ExecuteScalar(this string query, string CS = null)
        {
            using (SqlConnection con = new SqlConnection(CS))
            {
                SqlCommand command = new SqlCommand(query, con);
                con.Open();
                var value = command.ExecuteScalar();
                if (value != System.DBNull.Value && value != null)
                {
                    return value;
                }
                else
                {
                    return null;
                }
            }
        }

        public static decimal removeZeros(this decimal num)
        {
            try
            {
                decimal newNum = decimal.Parse(num.ToString("G29"));
                return newNum;
            }
            catch
            {
                return 0;
            }
        }

        public static string removeZerosToStr(this decimal num)
        {
            try
            {
                return num.ToString("G29");
            }
            catch
            {
                return "0";
            }
        }

        public static string showThousandSeperatorToStr(this decimal num)
        {
            try
            {
                var d = num.ToString("N");
                return d;
            }
            catch
            {
                return "0";
            }
        }
        public static DataTable GetDataTable(this string query, string ConStr)
        {
            using (SqlConnection con = new SqlConnection(ConStr))
            {
                DataTable dt = new DataTable();
                SqlCommand command = new SqlCommand(query, con);
                con.Open();
                SqlDataReader sdr = command.ExecuteReader();
                dt.Load(sdr);
                con.Close();
                return dt;
            }
        }
        public static List<object> ExcuteMultiValueQuery(this string query, string ConStr, List<string> columnName = null)
        {
            using (SqlConnection con = new SqlConnection(ConStr))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                if (dr != null && dr.HasRows)
                {
                    if (dr.Read())
                    {
                        if (columnName != null)
                        {
                            List<object> output = new List<object> { };
                            columnName.ForEach(p =>
                            {
                                if (dr[p] == DBNull.Value)
                                    output.Add(null);
                                else
                                    output.Add(dr[p]);
                            });
                            return output;
                        }
                        return null;
                    }
                }
                return null;
            }
        }
    }
}
