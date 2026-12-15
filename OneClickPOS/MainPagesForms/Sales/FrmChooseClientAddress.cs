using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using OneClickBusiness.Base;
using OneClickPOS.Data;
using OneClickBusiness.Business;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmChooseClientAddress : DevExpress.XtraEditors.XtraForm
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        DropDownBusiness dropDownBusiness;

        public FrmChooseClientAddress(string ClientId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            GetAddresses(ClientId);
        }


        private void GetAddresses(string clientId)
        {
            // جلب أول 3 عناوين
            var addresses = uow.db.ClientAddresses
                .Where(p => p.IsDeleted != true && p.ClientId == clientId)
                .Take(3)
                .Select(p => p.Address)
                .ToList();

            // تعبئة الحقول حسب الترتيب
            if (addresses.Count > 0) txtAddress1.Text = addresses[0];
            if (addresses.Count > 1) txtAddress2.Text = addresses[1];
            if (addresses.Count > 2) txtAddress3.Text = addresses[2];
        }



        private void gunaButton3_Click_1(object sender, EventArgs e)
        {
            if (Address1.Checked)
            {
                frmMakeOrder1026.ClientAddress = txtAddress1.Text;
                this.Close();
            }
            else if (Address2.Checked)
            {
                frmMakeOrder1026.ClientAddress = txtAddress2.Text;
                this.Close();
            }
            else
            {
                frmMakeOrder1026.ClientAddress = txtAddress3.Text;
                this.Close();
            }
        }

        private void FrmChooseClientAddress_Load(object sender, EventArgs e)
        {

        }
    }
}