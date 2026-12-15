using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;

namespace OneClickBusiness
{
    public class DeleteDBAsync
    {
        private static readonly List<string> targetTables = new List<string>
        {
            // الفواتير
            "tbl_stock_permissions_info",
            "tbl_stock_permissions",
            "tbl_sale_bill_transactions",
            "tbl_SaleBills",
            "tbl_Purchase_Bill_Transactions",
            "tbl_purchase_bills",

            // الأصناف
            "tbl_stock_open_balance",
            "tbl_product_components",
            "tbl_products_parents",
            "tbl_product",
            "tbl_categories",

            // الخامات
            "tbl_ComponentCategories",
            "tbl_component",

            // الورديات والخصومات المرتبطة بها
            "VendorsDiscounts",
            "tbl_box_inout",
            "tbl_expences",
            "tbl_expences_sides",
            "tbl_casher_sessions",

            // الموظفين
            "tbl_employee_advences",
            "tbl_employees_payments",
            "tbl_prizes_punishments",
            "tbl_employees",
            "tbl_employees_consumption_details",
            "tbl_employees_consumptions"
        };

        public static void ExecuteDeleteForConnectionString(string connectionString, object sysKValue)
        {
            string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DeleteLog.txt");

            try
            {
                File.AppendAllText(logFilePath, $"--- بدء عملية التصفير بتاريخ: {DateTime.Now} القيمة المستهدفة SysK = {sysKValue} ---\r\n");

                using (Entities db = new Entities(connectionString))
                {
                    if (db.Database.Connection.State != System.Data.ConnectionState.Open)
                    {
                        db.Database.Connection.Open();
                    }

                    try
                    {
                        db.Database.ExecuteSqlCommand("EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'");

                        foreach (var tableName in targetTables)
                        {
                            try
                            {
                                string sql = $"DELETE FROM [{tableName}] WHERE [SysK] = @p0";
                                int affectedRows = db.Database.ExecuteSqlCommand(sql, sysKValue);

                                string successMsg = $"[نجاح] تم تصفير الجدول: {tableName} (عدد السجلات المحذوفة: {affectedRows})\r\n";
                                System.Diagnostics.Debug.WriteLine(successMsg);
                                File.AppendAllText(logFilePath, successMsg);
                            }
                            catch (Exception exTable)
                            {
                                string errorMsg = $"[خطأ في الجدول] {tableName}: {exTable.Message}\r\n";
                                System.Diagnostics.Debug.WriteLine(errorMsg);
                                File.AppendAllText(logFilePath, errorMsg);
                            }
                        }
                    }
                    finally
                    {
                        try
                        {
                            db.Database.ExecuteSqlCommand("EXEC sp_MSforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL'");
                            File.AppendAllText(logFilePath, $"[نجاح] تمت إعادة تفعيل جميع القيود بنجاح.\r\n");
                        }
                        catch (Exception exConstraint)
                        {
                            File.AppendAllText(logFilePath, $"[تحذير قيود] لم يتم تفعيل بعض القيود تلقائياً: {exConstraint.Message}\r\n");
                        }
                    }

                    File.AppendAllText(logFilePath, $"[اكتمل] تمت عملية تصفير الجداول بنجاح تام.\r\n");
                }

                File.AppendAllText(logFilePath, $"--- انتهاء عملية التصفير ---\r\n\r\n");
            }
            catch (Exception exGeneral)
            {
                File.AppendAllText(logFilePath, $"[خطأ عام] {exGeneral.Message}\r\n\r\n");
            }
        }
    }
}