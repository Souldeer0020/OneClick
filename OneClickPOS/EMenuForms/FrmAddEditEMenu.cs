using Newtonsoft.Json;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using OneClickPOS.Data.EMenuData;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace OneClickPOS.EMenuForms
{
    public partial class FrmAddEditEMenu : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        ApiService service = new ApiService();

        public FrmAddEditEMenu()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            webBrowser1.ScriptErrorsSuppressed = true;
            Program.SetWebBrowserIE11();
            string localPath = Path.Combine(Directory.GetCurrentDirectory(), "rpt", "map.html");
            webBrowser1.Navigate(new Uri(localPath).AbsoluteUri);
        }

        private async void FrmSetting_Load(object sender, EventArgs e)
        {
            await LoadGovernments();
            await CheckAndGet();
            picInitialLoading.Visible = false;
        }

        private async Task CheckAndGet()
        {
            //toPoint:
            if (Program.EMenuUser == null)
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
                        txtAddress.Text = address?.address;
                        if(Program.currentCompany.EMenuId != null)
                        {
                            EMenuServices menuSer = new EMenuServices();
                            await menuSer.GetMenu(Program.currentCompany.EMenuId);
                        }
                    }
                }
            }
            
            txtMenuName.Text = Program.EMenu?.clientName ?? string.Empty;
            txtAddress.Text = Program.EMenu.address ?? string.Empty;
            tpFrom.EditValue = Convert.ToDateTime(Program.EMenu?.fromTime).TimeOfDay;
            tpTo.EditValue = Convert.ToDateTime(Program.EMenu?.toTime).TimeOfDay;
            txtLat.Text = Program.EMenu.latitude?.ToString();
            txtLng.Text = Program.EMenu.longitude?.ToString();

            if (Program.EMenu?.governmentId != null)
                cmbGovernments.SelectedValue = Program.EMenu?.governmentId;
        }

        private void btnCansel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSaveData_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckValid(this))
            {
                EMenuServices menuSer = new EMenuServices();
                var res =    await menuSer.EditMenu(Program.EMenu.id.Value, txtMenuName.Text, Convert.ToInt32(cmbGovernments.SelectedValue), Convert.ToInt32(cmbCities.SelectedValue?.ToString()), 1, tpFrom.TimeSpan, tpTo.TimeSpan, txtAddress.Text, Convert.ToDecimal(txtLat.Text), Convert.ToDecimal(txtLng.Text));
                if(res != null)
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EMenuUpdatedSuccessfully);
            }
        }
        
        public async Task<object> LoadGovernments()
        {
            try
            {
                var url = $"{Constants.baseUrl}/CommonData/FillGovernmentsDropdown";
                var responseString = await service.GetDataAsync(url);
                List<DropDownItem> Governments = JsonConvert.DeserializeObject<List<DropDownItem>>(responseString);
                cmbGovernments.DataSource = Governments;
                cmbGovernments.ValueMember = "id";
                cmbGovernments.DisplayMember = "name";
                if (Program.EMenu?.governmentId != null)
                    cmbGovernments.SelectedValue = Program.EMenu?.governmentId;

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
                List<DropDownItem> Governments = JsonConvert.DeserializeObject<List<DropDownItem>>(responseString);
                cmbCities.ValueMember = "id";
                cmbCities.DisplayMember = "name";
                cmbCities.DataSource = Governments;
                if (Program.EMenu?.cityId != null)
                    cmbCities.SelectedValue = Program.EMenu?.cityId;
            }
            catch (Exception ex)
            {
                //DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
                //return ex.Message;
            }
        }

        private async void btnUpdateMenu_Click(object sender, EventArgs e)
        {
            btnSaveData.Enabled = false;
            picInitialLoading.Visible = true;
            await service.publish();
            EMenuServices menuSer = new EMenuServices();
            await menuSer.UpdateMyMenu();

            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EMenuItemsUpdatedSuccessfully);
            btnSaveData.Enabled = true;
            picInitialLoading.Visible = false;
            
             
        }

        

        private void btnPicLocation_Click(object sender, EventArgs e)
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
}
