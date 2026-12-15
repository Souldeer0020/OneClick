using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickData.Models;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmChooseClient : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        DropDownBusiness dropDownBusiness;

        public frmChooseClient(string BillId=null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            ImportantFunctions.setAutoCompleteTextBox( textBox1, "PhoneNo", "ClientPhones", "(IsDeleted<>1 or IsDeleted is null)", "PhoneNo");
           
      
            if (BillId != null)
            {
                var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == BillId);
                if (bill.Client_Id != null)
                {
                    textBox1.Text = bill.tbl_clients.client_phone;
                    textBox2.Text = bill.tbl_clients.client_name;
                }
            }
        }
     

        private void textBox1_Leave(object sender, EventArgs e)
        {
          
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            string phone = textBox1.Text.Trim();
            string name = textBox2.Text.Trim();

            // التحقق من البيانات
            if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(name))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorRecordingData);
                return;
            }

            try
            {
                // حفظ العميل
                tbl_clients client = await SaveClientAsync(name, phone, "");

                if (client == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorRecordingData);
                    return;
                }

                // استخدام الـ Id
                frmMakeOrder1026.ClientId = client.Id;

                this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public async Task<tbl_clients> SaveClientAsync(string name, string phone, string address = "")
        {
            var serverChanges = new List<ServerChangeDTO>();

            // جلب العميل إذا موجود مسبقاً
            var client = await uow.db.tbl_clients.FirstOrDefaultAsync(p => p.client_phone == phone);
            if (client != null)
            {
                return client; // العميل موجود
            }

            // التحقق من الصلاحيات
            if (!ImportantFunctions.CheckPermission(new Button { AccessibleName = "34" }, false, false))
                return null;

            using (var transaction = uow.db.Database.BeginTransaction())
            {
                try
                {
                    int? lastClientNo = await uow.db.tbl_clients.AnyAsync()
                                         ? await uow.db.tbl_clients.MaxAsync(p => p.client_no)
                                         : 0;

                    // التأكد من أن SysK ليست فارغة لتفادي الخطأ
                    string currentSysK = string.IsNullOrEmpty(uow.SysK) ? Guid.NewGuid().ToString() : uow.SysK;

                    // 1️⃣ إنشاء العميل الجديد
                    client = new tbl_clients
                    {
                        Id = Guid.NewGuid().ToString(),
                        AddDate = DateTime.Now,
                        client_name = name,
                        branch_id = Program.currentBranch.Id,
                        client_address = address,
                        client_no = lastClientNo + 1,
                        client_email = "",
                        client_phone = phone,
                        Is_customer = true,
                        description = "",
                        Is_vendor = false,
                        trade_no = null,
                        Is_Deleted = false,
                        SysK = currentSysK,
                        CreatedUserId = uow.UserId,
                        CreatedDate = DateTime.Now,
                    };

                    uow.db.tbl_clients.Add(client);

                    // متغيرات لتخزين الـ ID الخاص بالهاتف والعنوان لاستخدامها في ServerChanges
                    string phoneId = null;
                    string addressId = null;

                    // 2️⃣ إضافة رقم الهاتف
                    if (!string.IsNullOrWhiteSpace(phone))
                    {
                        phoneId = Guid.NewGuid().ToString();
                        uow.db.ClientPhones.Add(new ClientPhone
                        {
                            Id = phoneId,
                            ClientId = client.Id,
                            PhoneNo = phone,
                            IsDeleted = false,
                            InsertDate = DateTime.Now,
                            SysK = currentSysK, // تم استخدام المتغير المخصص
                            CreatedUserId = uow.UserId,
                            CreatedDate = DateTime.Now,
                        });
                    }

                    // 3️⃣ إضافة العنوان
                    if (!string.IsNullOrWhiteSpace(address))
                    {
                        addressId = Guid.NewGuid().ToString();
                        uow.db.ClientAddresses.Add(new ClientAddress
                        {
                            Id = addressId,
                            ClientId = client.Id,
                            Address = address,
                            IsDeleted = false,
                            InsertDate = DateTime.Now,
                            SysK = currentSysK, // تم استخدام المتغير المخصص
                            CreatedUserId = uow.UserId,
                            CreatedDate = DateTime.Now,
                        });
                    }

                    // 4️⃣ حفظ التغييرات على السيرفر المحلي
                    await uow.db.SaveChangesAsync();

                    // 5️⃣ Commit للـ Transaction
                    transaction.Commit();

                    // 6️⃣ تسجيل ServerChanges بعد Commit
                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Insert,
                        tableName = "tbl_clients",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", client.Id)
                },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = currentSysK
                    });

                    // إضافة رقم الهاتف كـ ServerChanges (تم تصحيح الـ Id)
                    if (!string.IsNullOrWhiteSpace(phone))
                    {
                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = uow.CS,
                            action = ServerAction.Insert,
                            tableName = "ClientPhones",
                            keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", phoneId) // تم التصحيح هنا
                    },
                            machineId = uow.MachineId,
                            synchronization = uow.sync,
                            pos = uow.pos,
                            SysK = currentSysK
                        });
                    }

                    // إضافة العنوان كـ ServerChanges (تم تصحيح الـ Id)
                    if (!string.IsNullOrWhiteSpace(address))
                    {
                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = uow.CS,
                            action = ServerAction.Insert,
                            tableName = "ClientAddresses",
                            keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", addressId) // تم التصحيح هنا
                    },
                            machineId = uow.MachineId,
                            synchronization = uow.sync,
                            pos = uow.pos,
                            SysK = currentSysK
                        });
                    }

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    // 7️⃣ تسجيل اللوج بعد Commit
                    d.InsertIntoLog(
                        "tbl_clients",
                        "اضافه عميل",
                        "اضافة عميل",
                        name + " اضافة عميل",
                        null,
                        null,
                        client.Id
                    );

                    return client;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception(string.Format(Messages.ErrorSavingClient, ex.Message), ex);
                }
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Focused == true)
            {
                if (textBox1.Text.Length > 0)
                {
                    var clientId = uow.db.ClientPhones.FirstOrDefault(p => p.IsDeleted != true && p.PhoneNo == textBox1.Text)?.ClientId;
                    var client = uow.db.tbl_clients.FirstOrDefault(p => p.Id == clientId);

                    if (client != null)
                    {

                        textBox2.Text = client.client_name;
                        textBox2.Enabled = false;


                    }
                    else
                    {
                        textBox2.Text = "";
                        textBox2.Enabled = true;
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClientSearch_Click(object sender, EventArgs e)
        {
            Customrs.frmAllClients frm = new Customrs.frmAllClients(true);
            frm.ShowDialog();
            if (frm.selectedId != null)
            {
                var clients = uow.db.tbl_clients.FirstOrDefault(p => p.Id == frm.selectedId);
                textBox1.Text = clients.client_phone;
                textBox2.Text = clients.client_name;
                frm.selectedId = null;
                frm.Dispose();
            }
        }

        private void frmChooseClient_Load(object sender, EventArgs e)
        {

        }
    }
}
