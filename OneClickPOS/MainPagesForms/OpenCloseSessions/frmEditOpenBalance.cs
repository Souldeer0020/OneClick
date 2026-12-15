using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickData.Extentions;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmEditOpenBalance : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string SessionId = null;
       
        public frmEditOpenBalance(string _sessionId)
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            this.SessionId = _sessionId;
        }
        
        private void frmEditOpenBalance_Load(object sender, EventArgs e)
        {
            var session = uow.db.tbl_casher_sessions.FirstOrDefault(p => p.Id == SessionId && p.SysK == uow.SysK);
            if (session != null)
            {
                btnSave.Visible = true;
                txtOld.Text = session.PreBalance.Value.ToString();
                dtpFrom.Value = session.DateFrom ?? DateTime.Now;
                if (session.DateTo == null)
                    dtpTo.Enabled = false;
            }
        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var bus = CreateSessionBusiness();

                bool result = await bus.UpdateOpeningBalanceAsync(
                    SessionId,
                    decimal.Parse(txtNew.Text),
                    dtpFrom.Value,
                    dtpTo.Enabled ? dtpTo.Value : (DateTime?)null
                );

                if (result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.OpeningBalanceSavedRecalculating, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);


                    this.Close();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        #endregion

        #region Methods

        private SessionBusiness CreateSessionBusiness()
        {
            return new SessionBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        #endregion

    }
}
