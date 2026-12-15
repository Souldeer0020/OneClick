using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace OneClickData.Services
{
    public static class ReportService
    {
        private static readonly string _basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rpt");
        private static readonly string _connectionString = ConfigurationManager.ConnectionStrings["Entities"].ConnectionString;
        public static string GeneratePdf(
            string reportName,
            string query,
            string title,
            string userId,
            string userName,
            string sysK,
            Dictionary<string, object> parameters = null,
            object dataSource = null,
            List<SqlParameter> sqlParameters = null)
        {
            try
            {
                using (ReportDocument report = new ReportDocument())
                {
                    string reportPath = Path.Combine(_basePath, reportName);

                    if (!File.Exists(reportPath))
                    {
                        throw new Exception("Report not found: " + reportPath);
                    }

                    report.Load(reportPath);

                    if (dataSource != null)
                    {
                        report.SetDataSource(dataSource);
                    }
                    else if (!string.IsNullOrWhiteSpace(query))
                    {
                        DataTable dtReport = GetDataTable(query, _connectionString,sqlParameters);
                        report.SetDataSource(dtReport);
                    }
                    string Date = DateTime.Now.ToLongDateString();

                    DataTable dtCompany = GetDataTable($"SELECT TOP 1 * FROM tbl_company Where SysK = '{sysK}'", _connectionString);

                    if (dtCompany.Rows.Count > 0)
                    {
                        var row = dtCompany.Rows[0];

                        TrySetParameter(report, "CompanyName", row["branch_name"].ToString());
                        TrySetParameter(report, "CompanyPhone", $"{row["branch_phone"]} - {row["branch_mobile"]}");
                        TrySetParameter(report, "ImageUrl", row["LogoUrl"] == DBNull.Value ? "" : row["LogoUrl"].ToString());
                        TrySetParameter(report, "HeaderSlideUrl", row["HeaderSlideUrl"]);
                        TrySetParameter(report, "CompanyAddress", row["branch_address"]);
                        TrySetParameter(report, "Title", title);
                    }

                    TrySetParameter(report, "ReportDate", Date);
                    TrySetParameter(report, "UserName", userName);

                    if (parameters != null)
                    {
                        foreach (var item in parameters)
                        {
                            TrySetParameter(report, item.Key, item.Value);
                        }
                    }

                    using (var stream = report.ExportToStream(ExportFormatType.PortableDocFormat))
                    {
                        string userIdEncrypted = Functions.Encrypt(userId.ToString())
                            .Replace("=", "_").Replace("/", "_").Replace("\\", "_").Replace("+", "_");
                        string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "PDFReports");

                        Directory.CreateDirectory(folderPath);

                        string fileName = $"{userIdEncrypted}{Guid.NewGuid()}.pdf";

                        string fullPath = Path.Combine(folderPath, fileName);

                        using (FileStream fs = new FileStream(fullPath, FileMode.Create))
                        {
                            stream.CopyTo(fs);
                        }

                        return "/Reports/PDFReports/" + fileName;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("حدث خطأ أثناء إنشاء التقرير", ex);
            }
        }

        private static DataTable GetDataTable(
            string query,
            string connectionString,
            List<SqlParameter> parameters = null)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters?.Any() == true)
                    cmd.Parameters.AddRange(parameters.ToArray());

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private static void TrySetParameter(ReportDocument report, string name, object value)
        {
            if (value == null || value == DBNull.Value)
                value = "";


            bool parameterExists = report.DataDefinition.ParameterFields
                .Cast<ParameterFieldDefinition>()
                .Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (parameterExists)
            {
                report.SetParameterValue(name, value);
            }
        }
    }
}
