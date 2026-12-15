using OneClickData.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Migrations;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace One_Click_Update
{
    public partial class FrmOneClickUpdate : Form
    {
        public static string Con = "";
        public FrmOneClickUpdate()
        {
            InitializeComponent();

            var appSet = ConfigurationManager.AppSettings;
            txtServerName.Text = appSet["Server"];
            rbKindTrue.Checked = appSet["Kind"] == "1" ? true : false;
            rbSameTrue.Checked = appSet["Same"] == "1" ? true : false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            refreshConnectionString();

            if (rbDatabase.Checked)
                updateDatabase();
            else
                updaeDefaultData();
        }

        private void refreshConnectionString()
        {
            string server = txtServerName.Text;
            string user = "";
            string sameFolder = "";
            bool same = rbSameTrue.Checked;
            bool kind = rbKindTrue.Checked;
            string CustomDbName = ConfigurationManager.AppSettings["CustomDbName"].ToString();
            string CustomUserId = ConfigurationManager.AppSettings["CustomUserId"].ToString();
            string CustomPassword = ConfigurationManager.AppSettings["CustomPassword"].ToString();

            CustomDbName = CustomDbName == "" ? "Restaurant" : CustomDbName;
            CustomUserId = CustomUserId == "" ? "zahran" : CustomUserId;
            CustomPassword = CustomPassword == "" ? "Zahran_1234" : CustomPassword;
            user = kind ? "integrated security=True;" : $"User Id = {CustomUserId}; Password = {CustomPassword};";
            sameFolder = same ? " AttachDbFilename=|DataDirectory|DB\\SmartPOS.mdf;" : "";

            Con = $"data source={server};{sameFolder} initial catalog={CustomDbName}; {user}";
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.AppSettings.Settings["Server"].Value = server;
            config.AppSettings.Settings["Kind"].Value = kind ? "1" : "0";
            config.AppSettings.Settings["Same"].Value = same ? "1" : "0";
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private void updateDatabase()
        {
            if (Program.onlinecon != null)
                Con = Program.onlinecon;
            try
            {
                SchemaFix fix = new SchemaFix(new SqlConnection(Con));

                MessageBox.Show("Database is up to Date.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " / inner / " + ex.InnerException?.Message ?? "" + " / inner source / " + ex.InnerException?.Source ?? "");
            }
        }

        private void updaeDefaultData()
        {
            try
            {
                Entities dbase = new Entities(Program.GetEntityConnectionString());
                
                #region update default units
                List<tbl_units> units = new List<tbl_units>
                    {
                        new tbl_units{Id = "1", Name = "قطعة", IsMainUnit = true, IsDeleted = false, QuantityFromParent = 1},
                        new tbl_units{Id = "2", Name = "جرام", IsMainUnit = true, IsDeleted = false, QuantityFromParent = 1},
                        new tbl_units{Id = "3", Name = "كيلو جرام", IsMainUnit = false, ParentUnitId = "2", IsDeleted = false, QuantityFromParent = 1000}
                    };
                var unitsIds = dbase.tbl_units.Select(x => x.Id).ToList();
                foreach (var item in units.Where(p => unitsIds.Contains(p.Id) == false))
                {
                    try
                    {
                        dbase.tbl_units.Add(item);
                        dbase.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        dbase = new Entities(Con);
                    }
                }
                #endregion

                #region update default sizes
                List<tbl_sizes> sizes = new List<tbl_sizes>
                {
                    new tbl_sizes{Id = "1", SizeName = "صغير"},
                    new tbl_sizes{Id = "2", SizeName = "وسط"},
                    new tbl_sizes{Id = "3", SizeName = "كبير"},
                    new tbl_sizes{Id = "4", SizeName = "عائلي"}
                };

                foreach (var item in sizes)
                {
                    try
                    {
                        dbase.tbl_sizes.Add(item);
                        dbase.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        dbase = new Entities(Con);
                    }
                }
                #endregion

                #region update Constraints Types
                var constraintsIds = dbase.tbl_constraint_types.Select(x => x.Id).ToList();
                List<tbl_constraint_types> stockTypes = new List<tbl_constraint_types>
                {
                    new tbl_constraint_types {
                        Id = 1,
                        Name = "فاتورة شراء",
                        Is_In = true,
                    },new tbl_constraint_types {
                        Id = 2,
                        Name = "فاتورة بيع",
                        Is_In = false,
                    },new tbl_constraint_types {
                        Id = 3,
                        Name = "مرتجع شراء",
                        Is_In = false,
                    },new tbl_constraint_types {
                        Id = 4,
                        Name = "مرتجع بيع",
                        Is_In = true,
                    },new tbl_constraint_types {
                        Id = 5,
                        Name = "امر تلف",
                        Is_In = false,
                    },new tbl_constraint_types {
                        Id = 6,
                        Name = "امر محروقات",
                        Is_In = false,
                    },new tbl_constraint_types {
                        Id = 7,
                        Name = "تحويل لمخزن",
                        Is_In = false,
                    },new tbl_constraint_types {
                        Id = 8,
                        Name = "محول من مخزن",
                        Is_In = true,
                    },new tbl_constraint_types {
                        Id = 9,
                        Name = "تسوية جرد",
                        Is_In = null,
                    },new tbl_constraint_types {
                        Id = 10,
                        Name = "رصيد افتتاحي",
                        Is_In = true,
                    },new tbl_constraint_types {
                        Id = 11,
                        Name = "إستهلاك عمال",
                        Is_In = false,
                    },new tbl_constraint_types {
                        Id = 12,
                        Name = "استهلاك تصنيع",
                        Is_In = false,
                    },new tbl_constraint_types {
                        Id = 13,
                        Name = "انتاج تصنيع",
                        Is_In = true,
                    }
                };
                foreach (var item in stockTypes.Where(p => constraintsIds.Contains(p.Id) == false))
                {
                    try
                    {
                        dbase = new Entities(Con);
                        dbase.tbl_constraint_types.Add(item);
                        dbase.SaveChanges();
                    }
                    catch (Exception ex) { }
                }
                #endregion

                #region update Safe Money Constraints Types
                var moneySafesconstraintsIds = dbase.tbl_MoneySafeConstraints.Select(x => x.Id).ToList();
                List<tbl_MoneySafeConstraints> consrianTypes = new List<tbl_MoneySafeConstraints>() {
                    new tbl_MoneySafeConstraints {
                        Id = 1,
                        Name = "تحويل من خزينة فرعية",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false
                    },
                    new tbl_MoneySafeConstraints {
                        Id = 2,
                        Name = "تحويل الي خزينة فرعية",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false
                    },
                    new tbl_MoneySafeConstraints {
                        Id = 3,
                        Name = "تحصيل فيزا من فاتورة بيع",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false
                    },
                    new tbl_MoneySafeConstraints {
                        Id = 4,
                        Name = "تحصيل تحويل بنكي من فاتورة بيع",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false
                    },
                    new tbl_MoneySafeConstraints {
                        Id = 5,
                        Name = "تحويل من الخزينة الي خارج السيستم",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false
                    },
                    new tbl_MoneySafeConstraints {
                        Id = 6,
                        Name = "تحويل من خارج السيستم الي الخزينة",
                        InsertDate = DateTime.Now,
                        IsDeleted  = false
                    }};
                foreach (var item in consrianTypes.Where(p => moneySafesconstraintsIds.Contains(p.Id) == false))
                {
                    try
                    {
                        dbase = new Entities(Con);
                        dbase.tbl_MoneySafeConstraints.Add(item);
                        dbase.SaveChanges();
                    }
                    catch (Exception ex) { }
                }
                #endregion

                #region update tbl_CategoriesGroup
                if (dbase.tbl_CategoriesGroup.Count() == 0 && dbase.tbl_CategoryPrinter.Count() > 0)
                {
                    var printers = dbase.tbl_CategoryPrinter.GroupBy(p => p.KitchenPrinterName).ToList();
                    foreach (var printer in printers)
                    {
                        var group = new tbl_CategoriesGroup();
                        group.Id = Guid.NewGuid().ToString();
                        group.Name = printer.First().KitchenPrinterName;
                        group.PrinterName = printer.First().KitchenPrinterName;
                        dbase.tbl_CategoriesGroup.Add(group);
                        dbase.SaveChanges();
                        foreach (var cat in printer.ToArray())
                        {
                            var groupItem = new tbl_CategoriesGroupItem()
                            {
                                Id = Guid.NewGuid().ToString(),
                                CategoryId = cat.CategoryId,
                                GroupId = group.Id
                            };
                            dbase.tbl_CategoriesGroupItem.Add(groupItem);
                            dbase.SaveChanges();
                        }
                    }
                }
                #endregion

                #region permissions
                List<Permission> permissions = new List<Permission>
                    {
                        new Permission{Id = 202, Name = "تسجيل الدفع اجل خلال عملية البيع", GroupId = 1},
                        new Permission{Id = 203, Name = "تغير قيمة الخدمة خلال عملية البيع", GroupId = 1},
                        new Permission{Id = 204, Name = "تغير قيمة الضريبة خلال عملية البيع", GroupId = 1},
                        new Permission{Id = 205, Name = "حذف صنف عند تعديل فاتورة", GroupId = 1},
                        new Permission{Id = 206, Name = "نقل صنف من فاتورة لفاتورة اخري", GroupId = 1},
                        new Permission{Id = 207, Name = "عمل فاتورة بيع تيك اوي", GroupId = 1},
                        new Permission{Id = 208, Name = "عمل فاتورة بيع ديليفيري", GroupId = 1},
                        new Permission{Id = 209, Name = "عمل فاتورة بيع صالة", GroupId = 1},
                        new Permission{Id = 210, Name = "تغير سعر المنتج خلال عملية البيع", GroupId = 1},
                        new Permission{Id = 211, Name = "تقليل الكمية عند التعديل علي فاتورة", GroupId = 1},
                        new Permission{Id = 212, Name = "طباعة فاتوره البيع", GroupId = 1},
                        new Permission{Id = 213, Name = "انهاء فاتوره البيع", GroupId = 1},
                        new Permission{Id = 214, Name = "تعديل سداد عميل", GroupId = 8},
                        new Permission{Id = 215, Name = "بحث عن فواتير", GroupId = 1},
                        new Permission{Id = 216, Name = "تعديل سداد مورد", GroupId = 9},
                        new Permission{Id = 217, Name = "عمل فاتورة بيع بالسيارة", GroupId = 1},
                        new Permission{Id = 218, Name = "فتح درج الكاشير", GroupId = 1},
                        new Permission{Id = 219, Name = "عرض تقارير المبيعات", GroupId = 10},
                        new Permission{Id = 220, Name = "التعديل في سداد العميل في المدفوع له", GroupId = 8},
                        new Permission{Id = 221, Name = "السماح بادخال مبلغ اكبر من المستحق في السداد", GroupId = 8},
                        new Permission{Id = 222, Name = "تغيير في قمية خدمة التوصيل", GroupId = 1},
                        new Permission{Id = 223, Name = "استخدام مناطق التوصيل لتحديد قيمة خدمة التوصيل", GroupId = 1},
                        new Permission{Id = 224, Name = "تعديل منطقه التوصيل عند تعديل الفاتوره", GroupId = 1},
                        //new Permission{Id = 213, Name = "إضافة عميل في شاشة البيع", GroupId = 1}
                    };
                foreach (var item in permissions)
                {
                    try
                    {
                        dbase.Permissions.AddOrUpdate(item);
                        dbase.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        dbase = new Entities(Con);
                    }
                }
                #endregion

                //#region Check if there is a client with client_phone
            
                //var clList = dbase.tbl_clients.ToList().Where(p => p.ClientPhones.Count == 0 ).ToList();

                //try
                //{
                //    foreach (var item in clList)
                //    {
                //        if (item.client_phone != null && item.client_phone != "")
                //        {


                //            var br = new ClientPhone()
                //            {
                //                Id = Guid.NewGuid().ToString(),
                //                ClientId = item.Id,
                //                PhoneNo = item.client_phone,
                //                IsDeleted = false,
                //                InsertDate = DateTime.Now
                //            };
                //            dbase.ClientPhones.Add(br);
                //            dbase.SaveChanges();
                //        }
                //    }
                //}
                //catch (Exception)
                //{

                //    throw;
                //}

                //#endregion

                //#region Check if there is a client with address

                //var claddressList = dbase.tbl_clients.ToList().Where(p => p.ClientAddresses.Count == 0).ToList();

                //try
                //{
                //    foreach (var item in claddressList)
                //    {
                //        if (item.client_address != null && item.client_address != "")
                //        {
                //            var br = new ClientAddress()
                //            {
                //                Id = Guid.NewGuid().ToString(),
                //                ClientId = item.Id,
                //                Address = item.client_address,
                //                IsDeleted = false,
                //                InsertDate = DateTime.Now
                //            };
                //            dbase.ClientAddresses.Add(br);
                //            dbase.SaveChanges();
                //        }
                //    }
                //}
                //catch (Exception)
                //{

                //    throw;
                //}

                //#endregion

                MessageBox.Show("Default Data setted.");
                Application.Exit();
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw;
            }
        }
    }
}
