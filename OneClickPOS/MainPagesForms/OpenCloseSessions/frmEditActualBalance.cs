using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmEditActualBalance : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string SessionId = null;
        
        public frmEditActualBalance(string _sessionId)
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
                txtOld.Text = (session.CasherFinalValue ?? 0).ToString();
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

                bool result = await bus.UpdateCasherFinalValueAsync(
                    SessionId,
                    decimal.Parse(txtNew.Text),
                    dtpFrom.Value,
                    dtpTo.Enabled ? dtpTo.Value : (DateTime?)null
                );

                if (result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ActualAmountSavedRecalculating, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);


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
