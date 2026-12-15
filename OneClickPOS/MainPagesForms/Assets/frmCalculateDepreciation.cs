using System;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;

namespace OneClickPOS.Assets
{
    public partial class frmCalculateDepreciation : Form
    {
        private UnitOfWork uow;
        private AssetsBusiness assetsBusiness;

        public frmCalculateDepreciation()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            assetsBusiness = new AssetsBusiness(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblTitle.ForeColor = ImportantFunctions.foreColor;

            numYear.Value = DateTime.Now.Year;

            var months = new[]
            {
                new { Id = 1, Name = $"{Messages.January} 1)" },
                new { Id = 2, Name = $"{Messages.February} 2)" },
                new { Id = 3, Name = $"{Messages.March} 3)" },
                new { Id = 4, Name = $"{Messages.April} 4)" },
                new { Id = 5, Name = $"{Messages.May} 5)" },
                new { Id = 6, Name = $"{Messages.June} 6)" },
                new { Id = 7, Name = $"{Messages.July} 7)" },
                new { Id = 8, Name = $"{Messages.August} 8)" },
                new { Id = 9, Name = $"{Messages.September} 9)" },
                new { Id = 10, Name = $"{Messages.October} 10)" },
                new { Id = 11, Name = $"{Messages.November} 11)" },
                new { Id = 12, Name = $"{Messages.December} 12)" }
            };

            cmbMonth.DataSource = months;
            cmbMonth.DisplayMember = "Name";
            cmbMonth.ValueMember = "Id";
            cmbMonth.SelectedValue = DateTime.Now.Month;
        }

        private async void btnCalculate_Click(object sender, EventArgs e)
        {
            int year = (int)numYear.Value;
            int month = (int)cmbMonth.SelectedValue;

            if (DevExpress.XtraEditors.XtraMessageBox.Show($"{Messages.sureCalculateAndGenerateDepreciation} {month} {Messages.forTheYear} {year}؟", Messages.Confirm, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int count = await assetsBusiness.CalculateMonthlyDepreciationAsync(year, month);
                DevExpress.XtraEditors.XtraMessageBox.Show($"{Messages.depreciationCalculatedSuccessfullyForANumberOf} ({count}) {Messages.assetForThisPeriod}", Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void frmCalculateDepreciation_Load(object sender, EventArgs e)
        {

        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}