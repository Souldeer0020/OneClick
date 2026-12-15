using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickData.Extentions;
using OneClickData.Models;
using OneClickPOS.Data;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmReservationTableAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmReservationTableAddEdit(string id = null,string TableId=null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            cmbTableNo.DisplayMember = "Name";
            cmbTableNo.ValueMember = "Id";
            cmbTableNo.DataSource = dropDownBusiness.LoadAllTables();

            cmbClientName.DisplayMember = "Name";
            cmbClientName.ValueMember = "Id";
            cmbClientName.DataSource = dropDownBusiness.LoadAllClients();


          

            txtMoneyPaid.KeyPress += ImportantFunctions.textBox1_KeyPress;

            if (id != null)
            {
                lblId.Text = id.ToString();
            }
            if (lblId.Text != "")
            {
                lblState.Text = Messages.EditReservationData;
            }
            else
            {
                lblState.Text = Messages.AddReservationData;
                if (uow.db.tbl_TablesReservations.Count() > 0)
                {
                    numReservationNo.Value = uow.db.tbl_TablesReservations.Max(p => p.No).Value + 1;
                }
                if (TableId!=null)
                {
                    cmbTableNo.SelectedValue = TableId;
                    cmbTableNo.Enabled = false;
                }
            }
            if (lblState.Text.Contains(Messages.EditKeyword))
            {
                GetData();
            }
        }

        private async void butnSave_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (!ImportantFunctions.CheckValid(panel2))
                return;

            try
            {
                bool isEdit = lblState.Text.Contains(Messages.EditKeyword);

                var dto = new TableReservationDTO
                {
                    Id = isEdit ? lblId.Text : null,
                    FromDate = dtpReservationTable.Value,
                    FromTime = dtpTime.Value.TimeOfDay,
                    No = (int)numReservationNo.Value,
                    MoneyPaid = Convert.ToDecimal(txtMoneyPaid.Text).removeZeros(),
                    TableId = cmbTableNo.SelectedValue?.ToString(),
                    ClientId = cmbClientName.SelectedValue?.ToString(),
                    BranchId = Program.currentBranch.Id
                };

                TableBusiness bus = new TableBusiness(uow);
                var result = await bus.AddEditReservationAsync(dto, isEdit);

                if (result == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.ReservationNotFound,
                        Messages.Warning,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    isEdit ? Messages.DataUpdatedSuccessfully : Messages.ReservationAddedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ImportantFunctions.emptyTextBoxes(this);
                reset();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public void reset()
        {
           
            if (uow.db.tbl_TablesReservations.Count() > 0)
            {
                numReservationNo.Value = uow.db.tbl_TablesReservations.Max(p => p.No).Value + 1;
            }
            ImportantFunctions.emptyTextBoxes(panel2);
            Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string strUrl = "https://www.facebook.com/Zahran4it";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string strUrl = "https://www.instagram.com/zahran.it/";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string strUrl = "https://twitter.com/zahran_it";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        }

        private void linkLabel1_Click(object sender, EventArgs e)
        {
            string strUrl = "https://www.facebook.com/Zahran4it";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        }

        private void linkLabel3_Click(object sender, EventArgs e)
        {
            string strUrl = "https://www.instagram.com/zahran.it/";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        }

        private void linkLabel2_Click(object sender, EventArgs e)
        {
            string strUrl = "https://twitter.com/zahran_it";
            Process proc = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo(strUrl);
            proc.StartInfo = startInfo;
            proc.Start();
        
        }        

        private void GetData()
        {
            string id = lblId.Text;
            tbl_TablesReservations cl = uow.db.tbl_TablesReservations.Single(p => p.Id == id);
            numReservationNo.Value = cl.No.Value;            
            dtpTime.Text = cl.FromTime.ToString();
            dtpReservationTable.Value = cl.FromDate.Value;
            txtMoneyPaid.Text = cl.MoneyPaid.Value.removeZeros().ToString();
            cmbTableNo.SelectedValue = cl.TableId;
            cmbClientName.SelectedValue = cl.ClientId;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmTablesViewerNew().ShowDialog();

            cmbTableNo.DisplayMember = "Name";
            cmbTableNo.ValueMember = "Id";
            cmbTableNo.DataSource = dropDownBusiness.LoadAllTables();

           
        }

        private void btnShowClient_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new Customrs.FrmCustomersManager().ShowDialog();

            cmbClientName.DisplayMember = "Name";
            cmbClientName.ValueMember = "Id";
            cmbClientName.DataSource = dropDownBusiness.LoadAllClients();

        }
    }    
 }
