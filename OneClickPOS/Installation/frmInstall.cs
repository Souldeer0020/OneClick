using OneClickPOS.Data.EMenuData;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using Newtonsoft.Json;
using OneClickData;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Administration
{
    public partial class frmInstall : Form
    {
        Entities db = new Entities(Program.CS);
        Functions d = new Functions();
        private UnitOfWork uow;

        public bool isActivated = false;
        ApiService services = new ApiService();

        public frmInstall()
        {
            InitializeComponent();

            if (Program.SysK == null)
                Program.SysK = db.tbl_Company.FirstOrDefault().SysK;

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine?.Id ?? 0, Program.sync, Program.pos, Program.CurrentUser?.Id);
        }

        private void frmInstall_Load(object sender, EventArgs e)
        {
            foreach (var item in db.Logoes.Where(p => (p.LOGO1 == null || p.LOGO1 == "") && p.SysK == uow.SysK).ToList())
            {
                getDevice(item.DeviceId.Value);
            }

            string hddinfo = Data.ImportantFunctions.getHDDInfo().Trim();
            string mbSerial = Data.ImportantFunctions.GetMotherBoardSerial().Trim();
            string processorId = Data.ImportantFunctions.getProcessorID().Trim();

            foreach (Logo logo in db.Logoes.Where(p => p.LOGO1 != null).ToList())
            {
                int c = 0;
                var lic = Data.ImportantFunctions.decSerial(logo.LOGO1);
                if (lic.hdd == hddinfo)
                    c++;
                if (lic.mb == mbSerial)
                    c++;
                if (lic.processor == processorId)
                    c++;
                if (c >= 2)
                {
                    isActivated = true;
                    this.Close();
                }
            }
        }

        #region Methods

        async Task<object> PostNewDevice(NewDeviceDTO device)
        {
            try
            {
                var json = JsonConvert.SerializeObject(device);
                var url = "http://customers.zahran4it.com/api/NewDevice";

                var response = await services.PostDataAsync(url, json);
                if (response.IsSuccess)
                {
                    var result = JsonConvert.DeserializeObject<object>(response.Result);
                    int deviceId = 0;

                    int.TryParse(result.ToString(), out deviceId);
                    if (deviceId > 0)
                    {
                        // تعديل مهم: جلب الـ Max Id من جدول اللوجوهات نفسه لتجنب خطأ الـ Primary Key
                        // ملحوظة: إذا كان الحقل في الداتابيز Auto-Increment (Identity)، قم بإلغاء حقل الـ Id تماماً من الـ Add
                        var lastId = uow.db.Logoes.Select(p => (int?)p.Id).Max() ?? 0;

                        uow.db.Logoes.Add(new Logo
                        {
                            Id = lastId + 1,
                            CreatedDate = DateTime.Now,
                            IsDeleted = false,
                            DeviceId = deviceId,
                            SysK = uow.SysK
                        });
                        uow.db.SaveChanges();
                    }

                    DevExpress.XtraEditors.XtraMessageBox.Show("تم ارسال بيانات التفعيل بنجاح ✅");
                    return result;
                }
                else
                {
                    MessageBox.Show(response.Result);
                    return null;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
                return ex.Message;
            }
        }

        public async Task<object> PutNewDevice(int deviceId, NewDeviceDTO device)
        {
            try
            {
                var json = JsonConvert.SerializeObject(device);
                var url = $"http://customers.zahran4it.com/api/NewDevice/{deviceId}";

                var response = await services.NewPutDataAsync(url, json);

                if (response.IsSuccess)
                {
                    if (!string.IsNullOrWhiteSpace(response.Result) && response.Result != "{}")
                    {
                        int updatedDeviceId;
                        if (int.TryParse(response.Result, out updatedDeviceId) && updatedDeviceId > 0)
                        {
                            getDevice(updatedDeviceId);
                            DevExpress.XtraEditors.XtraMessageBox.Show("تم تحديث بيانات الجهاز بنجاح ✅");
                        }
                    }
                    else
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show("تم تحديث بيانات الجهاز بنجاح ✅");
                    }

                    return response.Result;
                }
                else
                {
                    MessageBox.Show($"فشل في التحديث: {response.Result}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("خطأ أثناء التحديث: " + ex.Message);
                return ex.Message;
            }
        }

        async void getDevice(int DeviceId)
        {
            var url = $"http://customers.zahran4it.com/api/NewDevice/GetDevice?id={DeviceId}&Key=OneClick";

            var responseString = await services.GetDataAsync(url);
            var result = JsonConvert.DeserializeObject<object>(responseString);

            if (result != null && result.ToString().Trim() != "")
            {
                Entities localDb = new Entities(Program.CS); // استخدام كائن محلي واحد للعملية كاملة
                var devices = localDb.Logoes.Where(p => p.DeviceId == DeviceId && p.SysK == uow.SysK).ToList();

                foreach (var device in devices)
                {
                    var dv = localDb.Logoes.Find(device.Id, device.SysK);
                    if (dv != null)
                    {
                        dv.LOGO1 = result.ToString();
                    }
                }
                localDb.SaveChanges();
                frmInstall_Load(null, null);
            }
        }

        #endregion

        #region Buttons

        // تعديل مهم: تحويل الدالة إلى async void لتتمكن من عمل await للـ PostNewDevice
        private async void btnActive_Click(object sender, EventArgs e)
        {
            try
            {
                btnActive.Enabled = false;

                var deviceInfo = new DeviceBusiness();
                var drives = deviceInfo.GetDrives();

                var dto = new NewDeviceDTO
                {
                    CustomerCode = textBox1.Text.Trim(),

                    HDDId = Data.ImportantFunctions.getHDDInfo().Trim(),
                    MBId = Data.ImportantFunctions.GetMotherBoardSerial().Trim(),
                    ProcessorId = Data.ImportantFunctions.getProcessorID().Trim(),

                    DeviceType = deviceInfo.GetDeviceType(),
                    CaseType = deviceInfo.GetCaseType(),
                    DeviceModel = deviceInfo.GetDeviceModel(),
                    ProcessorName = deviceInfo.GetProcessorName(),
                    MotherboardName = deviceInfo.GetMotherboardName(),
                    MacAddress = deviceInfo.GetMacAddress(),
                    RamSize = deviceInfo.GetRamSize(),

                    Drive1Model = drives.Length > 0 ? drives[0].Model : null,
                    Drive1Type = drives.Length > 0 ? drives[0].Type : null,
                    Drive1Serial = drives.Length > 0 ? drives[0].Serial : null,
                    Drive1Size = drives.Length > 0 ? drives[0].Size : null,

                    Drive2Model = drives.Length > 1 ? drives[1].Model : null,
                    Drive2Type = drives.Length > 1 ? drives[1].Type : null,
                    Drive2Serial = drives.Length > 1 ? drives[1].Serial : null,
                    Drive2Size = drives.Length > 1 ? drives[1].Size : null
                };

                // تعديل مهم: استخدام await لضمان عدم استمرار الكود إلا بعد انتهاء الحفظ الفعلي داخل الدالة
                var result = await PostNewDevice(dto);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorSendingData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnActive.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (Data.ImportantFunctions.isTrailExPaired())
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.TrialVersionExpiredContactDeveloper);
                Application.Exit();
            }
            else
            {
                this.Close();
            }
        }

        #endregion

        #region Model

        public class NewDeviceDTO
        {
            public string CustomerCode { get; set; }
            public string ProcessorId { get; set; }
            public string HDDId { get; set; }
            public string MBId { get; set; }

            public string DeviceType { get; set; }
            public string CaseType { get; set; }
            public string DeviceModel { get; set; }
            public string ProcessorName { get; set; }
            public string MotherboardName { get; set; }
            public string MacAddress { get; set; }
            public string RamSize { get; set; }

            public string Drive1Model { get; set; }
            public string Drive1Type { get; set; }
            public string Drive1Serial { get; set; }
            public string Drive1Size { get; set; }

            public string Drive2Model { get; set; }
            public string Drive2Type { get; set; }
            public string Drive2Serial { get; set; }
            public string Drive2Size { get; set; }
        }

        #endregion
    }
}