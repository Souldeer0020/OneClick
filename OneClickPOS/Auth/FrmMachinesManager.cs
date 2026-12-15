using System;
using System.Linq;
using System.Drawing;
using OneClickPOS.Data;
using System.Windows.Forms;
using OneClickBusiness.Base;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using OneClickBusiness.Business;
using System.Collections.Generic;
using OneClickBusiness.Resources;

namespace OneClickPOS.Auth
{
    public partial class FrmMachinesManager : Form
    {
        private UnitOfWork uow;
        private ImportantFunctions d;
        AuthBusiness authBusiness;
        private static string SearchPlaceholder => Messages.SearchMachinesPlaceholder;

        private List<MachineViewModel> allMachinesList = new List<MachineViewModel>();

        public FrmMachinesManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            authBusiness = new AuthBusiness(uow);
            d = new ImportantFunctions(uow);

            SetupSearchBox();
            SetupGridColumns();
        }
        
        private async void FrmMachinesManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_cashier_machines", "سجل الأجهزة", "عرض", "عرض شاشة إدارة الأجهزة", null, null, null);
            await LoadMachinesDataAsync();
        }

        #region Setup UI & Grid Columns

        private void SetupGridColumns()
        {
            dgvMachines.AutoGenerateColumns = false;
            dgvMachines.Columns.Clear();

            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = Messages.Code,
                Width = 80
            });

            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                DataPropertyName = "Name",
                HeaderText = Messages.MachineOrCashierName,
                Width = 200
            });

            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BranchName",
                DataPropertyName = "BranchName",
                HeaderText = Messages.Branch,
                Width = 160
            });

            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RecieptPrinter",
                DataPropertyName = "RecieptPrinter",
                HeaderText = Messages.InvoicePrinter,
                Width = 180
            });

            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BarcodePrinter",
                DataPropertyName = "BarcodePrinter",
                HeaderText = Messages.BarcodePrinter,
                Width = 180
            });

            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "KitchenPrinter",
                DataPropertyName = "KitchenPrinter",
                HeaderText = Messages.KitchenPrinter,
                Width = 180
            });
        }

        private void SetupSearchBox()
        {
            txtSearch.Text = SearchPlaceholder;
            txtSearch.ForeColor = Color.FromArgb(148, 163, 184);

            txtSearch.Enter += (s, e) =>
            {
                if (txtSearch.Text == SearchPlaceholder)
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.FromArgb(30, 41, 59);
                }
            };

            txtSearch.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = SearchPlaceholder;
                    txtSearch.ForeColor = Color.FromArgb(148, 163, 184);
                }
            };
        }

        #endregion

        #region Methods

        private async Task LoadMachinesDataAsync()
        {
            try
            {
                // جلب الأجهزة النشطة المرتبطة بالفروع
                var query = await Task.Run(() =>
                {
                    return uow.db.tbl_cashier_machines
                        .Where(m => m.IsDeleted != true)
                        .Select(m => new MachineViewModel
                        {
                            Id = m.Id,
                            Name = m.Name,
                            BranchId = m.BranchId,
                            BranchName = m.tbl_branches != null ? m.tbl_branches.branch_name : Messages.NoBranch,
                            RecieptPrinter = m.Reciept_Printer_Name ?? "-",
                            BarcodePrinter = m.Barcode_Printer_Name ?? "-",
                            KitchenPrinter = m.KitchenPrinter ?? "-",
                            CreatedDate = m.CreatedDate
                        })
                        .OrderByDescending(m => m.Id)
                        .ToList();
                });

                allMachinesList = query;
                ApplyLocalSearch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingMachinesData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void ApplyLocalSearch()
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(search) || search == SearchPlaceholder)
            {
                dgvMachines.DataSource = allMachinesList.ToList();
            }
            else
            {
                var filtered = allMachinesList.Where(m =>
                    (m.Name != null && m.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (m.BranchName != null && m.BranchName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    m.Id.ToString().Contains(search)
                ).ToList();

                dgvMachines.DataSource = filtered;
            }

            lblStatusCount.Text = string.Format(Messages.TotalMachinesCount, dgvMachines.Rows.Count);
        }

        private AuthBusiness CreateMachineBusiness()
        {
            return new AuthBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id
                )
            );
        }

        #endregion

        #region Events

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyLocalSearch();
        }

        #endregion

        #region Buttons

        private async void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            var f = new FrmMachineAddEdit().ShowDialog();

            await LoadMachinesDataAsync();
        }

        private async void BtnEdit_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dgvMachines.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectMachineToEdit, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int machineId = Convert.ToInt32(dgvMachines.CurrentRow.Cells["Id"].Value);

            FrmMachineAddEdit f = new FrmMachineAddEdit(machineId);
            f.ShowDialog();
            await LoadMachinesDataAsync();
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dgvMachines.CurrentRow == null)
            {
                XtraMessageBox.Show(Messages.SelectMachineToDelete, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int machineId = Convert.ToInt32(dgvMachines.CurrentRow.Cells["Id"].Value);
            string machineName = dgvMachines.CurrentRow.Cells["Name"].Value?.ToString() ?? "";

            // التحقق من عدم حذف نفس الجهاز الحالي للجلسة
            if (Program.Machine != null && Program.Machine.Id == machineId)
            {
                XtraMessageBox.Show(Messages.CannotDeleteCurrentMachine, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show(
                string.Format(Messages.ConfirmDeleteMachine, machineName, machineId),
                Messages.ConfirmDelete,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // استدعاء دالة الحذف من طبقة الـ Business
                var bus = CreateMachineBusiness();
                bool isDeleted = await bus.DeleteMachineAsync(machineId);

                if (isDeleted)
                {
                    XtraMessageBox.Show(Messages.MachineDeletedSuccessfully, Messages.Deleted, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadMachinesDataAsync();
                }
                else
                {
                    XtraMessageBox.Show(Messages.MachineNotFoundOrCannotDelete, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.ErrorDuringDelete, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadMachinesDataAsync();
        }
        
        #endregion
        
    }

    public class MachineViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string RecieptPrinter { get; set; }
        public string BarcodePrinter { get; set; }
        public string KitchenPrinter { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}