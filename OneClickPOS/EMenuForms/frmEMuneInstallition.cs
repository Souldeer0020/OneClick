using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using OneClickPOS.Data.EMenuData;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.EMenuForms
{
    public partial class frmEMuneInstallition : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        ApiService service = new ApiService();
  

        public frmEMuneInstallition()
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            lblCompanyLink.Click += ImportantFunctions.btnCompanyClick;

            hideAll();
            LoadGovernments();
            WelcomPanel.Visible = true;

            webBrowser1.ScriptErrorsSuppressed = true;
            Program.SetWebBrowserIE11();
            string localPath = Path.Combine(Directory.GetCurrentDirectory(), "rpt", "map.html");
            webBrowser1.Navigate(new Uri(localPath).AbsoluteUri);
        }

        private async void frmEmuneInstallition_Load(object sender, EventArgs e)
        {
            if(Program.currentCompany.EMenuUserId != null)
            {
                if (Program.currentBranch.EMenuUsername != null && Program.currentBranch.EMenuPassword != null)
                {
                    AuthServices auth = new AuthServices();
                    EMenuUser user = await auth.Login(ImportantFunctions.Decrypt(Program.currentBranch.EMenuUsername), ImportantFunctions.Decrypt(Program.currentBranch.EMenuPassword));
                    if (user != null)
                    {
                        Program.EMenuToken = user.token;
                        UserServices userSer = new UserServices();
                        UserAddress address = await userSer.GetUserAddress();
                        txtAddress.Text = txtBrAddres.Text = address.address;
                        txtClientName.Text = user.fullName;
                        cmbGovernments.SelectedValue = user.governmentId;
                        cmbCities.SelectedValue = user.cityId;
                        cmbGovernments1.SelectedValue = user.governmentId;
                        cmbCities1.SelectedValue = user.cityId;


                        hideAll();
                        EMenuInfoPanel.Visible = true;
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmUninstall, Messages.Question, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void hideAll()
        {
            WelcomPanel.Visible = false;
            UserInfoPanel.Visible = false;
            EMenuInfoPanel.Visible = false;
        }

        private void btnGotoCompanyInfo_Click(object sender, EventArgs e)
        {
            hideAll();
            UserInfoPanel.Visible = true;
        }

        private void btnGoToWelcom_Click(object sender, EventArgs e)
        {
            hideAll();
            WelcomPanel.Visible = true;
        }

        private void btnGoToBranches_Click(object sender, EventArgs e)
        {
            try
            {
                AddUser();                             
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }
        
        private void btnBackToBranches_Click(object sender, EventArgs e)
        {
            hideAll();
            EMenuInfoPanel.Visible = true;
        }

        private void btnGoToStores_Click(object sender, EventArgs e)
        {
            try
            {
                AddEMenu();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private async void AddUser()
        {
            try
            {

                if (string.IsNullOrWhiteSpace(txtClientName.Text))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterClientName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClientName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMobile.Text))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterFirstMobileNumber, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMobile.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterEmailAddress, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword1.Text) || txtPassword1.Text.Length < 8)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PasswordMinLength, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword1.Focus();
                    return;
                }

                if (cmbGovernments.SelectedValue == null || !int.TryParse(cmbGovernments.SelectedValue.ToString(), out int govId))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectGovernment, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbGovernments.Focus();
                    return;
                }

                if (cmbCities.SelectedValue == null || !int.TryParse(cmbCities.SelectedValue.ToString(), out int cityId))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectCity, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCities.Focus();
                    return;
                }

                // 3. التحقق من الفحص العام للفورم إذا وجد
                if (!ImportantFunctions.CheckValid(UserInfoPanel))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CompleteRequiredFields, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 4. استدعاء السيرفر وتسجيل المستخدم
                AuthServices auth = new AuthServices();
                EMenuUser user = await auth.Register(
              FullName: txtClientName.Text.Trim(),
              Mobile1: txtMobile.Text.Trim(),
              Mobile2: txtMobile2.Text.Trim(),
              Email: txtEmail.Text.Trim(),
             Pass: txtPassword1.Text,
             CityId: cityId,
             GovernmentId: govId,
             Address: txtAddress.Text.Trim());

                if (user != null)
                {
                    var company = uow.db.tbl_Company.Find(Program.currentCompany.Id, Program.SysK);
                    if (company != null)
                    {
                        company.EMenuUserId = user.uId;
                        Program.currentCompany.EMenuUserId = user.uId;
                        Program.EMenuToken = user.token;
                        uow.db.SaveChanges();
                    }

                    hideAll();
                    EMenuInfoPanel.Visible = true;
                    service.publish();
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.RegistrationFailed, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;

                try
                {
                    var obj = JObject.Parse(msg);
                    if (obj["message"] != null)
                    {
                        msg = obj["message"].ToString();
                    }
                }
                catch
                {
                   
                }

                DevExpress.XtraEditors.XtraMessageBox.Show(msg, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void AddEMenu()
        {
            if (ImportantFunctions.CheckValid(EMenuInfoPanel))
            {
                decimal lat =decimal.Parse(txtLat.Text);
                decimal lng =decimal.Parse(txtLng.Text);
                if (!(lat >= -180 && lat <= 180))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvalidLongitude);
                    return;
                }
                else if (!(lng >= -90 && lng <= 90))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvalidLatitude);
                    return;
                }

                EMenuServices menu = new EMenuServices();
                picLoading.Visible = true;
                label20.Visible = true;
                EMenu e_Menu = await menu.AddMenu(MenuName: txtMenuName.Text,
                    Address: txtBrAddres.Text,
                    GovernmentId: Convert.ToInt32(cmbGovernments.SelectedValue),
                    CityId: Convert.ToInt32(cmbCities.SelectedValue),
                    FieldId: 1,
                    start: tpFrom.TimeSpan,
                    end: tpTo.TimeSpan,
                    lat: decimal.Parse(txtLat.Text),
                    lng: decimal.Parse(txtLng.Text));
                if (e_Menu != null)
                {
                    var company = uow.db.tbl_Company.Find(Program.currentCompany.Id, Program.SysK);
                    Program.EMenuSerial = e_Menu.serial;
                    company.EMenuId = e_Menu.id?.ToString();
                    Program.currentCompany.EMenuId = e_Menu.id?.ToString();
                    uow.db.SaveChanges();
                    await menu.UpdateMyMenu();
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.WelcomeToMenuhat);
                    this.Close();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterMenuName, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        public async Task<object> LoadGovernments()
        {
            try
            {
                var url = $"{Constants.baseUrl}/CommonData/FillGovernmentsDropdown";
                var responseString = await service.GetDataAsync(url);
                List<DropDownItem> Governments = JsonConvert.DeserializeObject<List<DropDownItem>>(responseString);
                cmbGovernments.ValueMember = cmbGovernments1.ValueMember = "id";
                cmbGovernments.DisplayMember = cmbGovernments1.DisplayMember = "name";
                cmbGovernments.DataSource = cmbGovernments1.DataSource = Governments;
                cmbGovernments.SelectedValue = cmbGovernments1.SelectedValue = Program.EMenu?.governmentId ?? cmbGovernments.SelectedValue;
                return string.Empty;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
                return ex.Message;
            }
        }

        private async void cmbGovernments_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(cmbGovernments.SelectedValue);
                var url = $"{Constants.baseUrl}/CommonData/FillCitiesDropdown/{id}";
                var responseString = await service.GetDataAsync(url);
                List<DropDownItem> Cities = JsonConvert.DeserializeObject<List<DropDownItem>>(responseString);
                cmbCities.ValueMember = cmbCities1.ValueMember = "id";
                cmbCities.DisplayMember = cmbCities1.DisplayMember = "name";
                cmbCities.DataSource = cmbCities1.DataSource = Cities;
                cmbCities.SelectedValue = cmbCities1.SelectedValue = Program.EMenu?.cityId ?? cmbCities.SelectedValue;
            }
            catch (Exception ex)
            {
                //DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
                //return ex.Message;
            }
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {
            txtBrAddres.Text = txtAddress.Text;
        }

        private void btnSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                var lat = webBrowser1.Document.InvokeScript("getLat");
                var lng = webBrowser1.Document.InvokeScript("getLng");

                if (lat != null && lng != null)
                {
                    txtLat.Text = lat.ToString();
                    txtLng.Text = lng.ToString();
                }
                else
                    MessageBox.Show("Please click on the map to select a location.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void gunaAdvenceButton1_Click(object sender, EventArgs e)
        {
            using (var frm = new EMenuForms.frmMap())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string _lat = frm.SelectedLat;
                    string _long = frm.SelectedLng;
                    if (_lat != null && _long != null)
                    {
                        txtLat.Text = _lat.ToString();
                        txtLng.Text = _long.ToString();
                    }
                }
            }
        }
    }

    public class DropDownItem
    {
        public int id { get; set; }
        public string name { get; set; }
    }
}
