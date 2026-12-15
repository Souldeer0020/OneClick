using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneClickPOS.FrmReports;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmCollectionComponentManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        public FrmCollectionComponentManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            LoadBranches();

            #endregion

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Number,
                Width = 100,
                Name = "No",
                DataPropertyName = "ComponentId",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ComponentName,
                Width = 120,
                Name = "ComponentName",
                DataPropertyName = "ComponentName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CategoryName,
                Width = 120,
                Name = "CategoryName",
                DataPropertyName = "CategoryName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Unit,
                Width = 120,
                Name = "Unit",
                DataPropertyName = "Unit",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.IncomingQuantity,
                Width = 120,
                Name = "NewInQuantity",
                DataPropertyName = "InQuantity",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.IncomingQuantitiesPrice,
                Width = 150,
                Name = "NewInQuantityTotal",
                DataPropertyName = "InTotal",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.OutgoingQuantity,
                Width = 120,
                Name = "NewOutQuantity",
                DataPropertyName = "OutQuantity",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.OutgoingQuantitiesPrice,
                Width = 120,
                Name = "NewOutQuantityTotal",
                DataPropertyName = "OutTotal",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowData();
        }

        private void FrmCollectionComponentManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "تجميع بالخامات", "عرض", "عرض سجل التجميع بالخامات", null, null, null);
        }

        #region Helpers

        private int? GetSelectedBranchId()
        {
            if (CBBranch.Checked && cmbBranch.SelectedValue != null &&
                int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
            {
                return branchId;
            }
            return null;
        }

        #endregion

        #region Methods

        private async void ShowData()
        {
            try
            {
                var business = CreateCollectionComponentsBusiness();

                var response = await business.GetCollectionSaleComponents(
                    new PaginationDTO
                    {
                        Page = 1,
                        PageSize = int.MaxValue,
                        Search = txtSearch.Text.Trim()
                    },
                    new CollectionSaleComponentsSM
                    {
                        BranchId = GetSelectedBranchId(),

                        SessionId = CBSession.Checked && cmbSessions.SelectedIndex != -1 && cmbSessions.SelectedValue != null
                            ? cmbSessions.SelectedValue.ToString()
                            : null,

                        FromDate = CBDateFrom.Checked
                            ? (DateTime?)dtpFrom.Value.Date
                            : null,

                        ToDate = CBDateTo.Checked
                            ? (DateTime?)dtpTo.Value.Date.AddDays(1)
                            : null,

                        StoreId = CBStore.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null
                            ? cmbStores.SelectedValue.ToString()
                            : null
                    });

                dataGridView1.SuspendLayout();
                dataGridView1.Rows.Clear();

                foreach (var item in response.Data)
                {
                    dataGridView1.Rows.Add(
                        item.ComponentId,
                        item.No,
                        item.ComponentName,
                        item.CategoryName,
                        item.UnitName,
                        (item.InQuantity ?? 0),
                        (item.InTotal ?? 0).removeZeros(),
                        (item.OutQuantity ?? 0),
                        (item.OutTotal ?? 0).removeZeros()
                    );
                }

                dataGridView1.ResumeLayout();
                dataGridView1.Refresh();

                lblInTotal.Text = response.Summary.InTotal;
                lblOutTotal.Text = response.Summary.OutTotal;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingData, ex.Message));
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranch.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();
                cmbBranch.DisplayMember = "branch_name";
                cmbBranch.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranch.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranch.Enabled = hasAccess;
                CBBranch.Enabled = hasAccess;
                CBBranch.Checked = true;

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var storesList = dropDownBusiness.LoadStores(branchId);

                    if (storesList != null && storesList.Any())
                    {
                        cmbStores.DisplayMember = "Name";
                        cmbStores.ValueMember = "Id";
                        cmbStores.DataSource = storesList;
                        cmbStores.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbStores.DataSource = null;
                        cmbStores.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbStores.DataSource = null;
                    cmbStores.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingStores, ex.Message));
            }
        }

        private void LoadSessionsForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var sessions = uow.db.tbl_casher_sessions
                        .Where(p =>
                            p.Branch_Id == branchId &&
                            p.SysK == uow.SysK &&
                            p.IsDeleted != true)
                        .OrderByDescending(p => p.No)
                        .Select(x => new
                        {
                            x.Id,
                            x.DateFrom,
                            UserName = x.tbl_users != null ? x.tbl_users.user_name : ""
                        })
                        .AsEnumerable()
                        .Select(x => new
                        {
                            x.Id,
                            Text = string.Format(Messages.ShiftHeaderText, x.DateFrom, x.UserName)
                        })
                        .ToList();

                    if (sessions != null && sessions.Any())
                    {
                        cmbSessions.DisplayMember = "Text";
                        cmbSessions.ValueMember = "Id";
                        cmbSessions.DataSource = sessions;
                        cmbSessions.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbSessions.DataSource = null;
                        cmbSessions.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbSessions.DataSource = null;
                    cmbSessions.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ أثناء تحميل الورديات: " + ex.Message);
            }
        }

        private void InitializeDropDowns()
        {
            var storesList = dropDownBusiness.LoadStores();
            if (storesList != null && storesList.Any())
            {
                cmbStores.DisplayMember = "Name";
                cmbStores.ValueMember = "Id";
                cmbStores.DataSource = storesList;
                cmbStores.SelectedIndex = 0;
            }
            else
            {
                cmbStores.DataSource = null;
                cmbStores.SelectedIndex = -1;
            }

            var sessions = uow.db.tbl_casher_sessions
                .Where(p =>
                    p.SysK == uow.SysK &&
                    p.IsDeleted != true)
                .OrderByDescending(p => p.No)
                .Select(x => new
                {
                    x.Id,
                    x.No,
                    x.DateFrom,
                    UserName = x.tbl_users != null ? x.tbl_users.user_name : ""
                })
                .AsEnumerable()
                .Select(x => new
                {
                    x.Id,
                    Text = string.Format(Messages.SessionHeaderFormat, x.No, x.DateFrom, x.UserName)
                })
                .ToList();

            if (sessions != null && sessions.Any())
            {
                cmbSessions.DisplayMember = "Text";
                cmbSessions.ValueMember = "Id";
                cmbSessions.DataSource = sessions;
                cmbSessions.SelectedIndex = 0;
            }
            else
            {
                cmbSessions.DataSource = null;
                cmbSessions.SelectedIndex = -1;
            }
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (CBBranch.Checked && cmbBranch.SelectedValue != null)
            {
                LoadStoresForSelectedBranch();
                LoadSessionsForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

        private CollectionComponentsBusiness CreateCollectionComponentsBusiness()
        {
            return new CollectionComponentsBusiness(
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

        #region Buttons

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        #endregion

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        #endregion

        #region Events

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void CBBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        #endregion

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                bool canUseAllBranches =
                    userBusiness.IsAdmin(Program.Casher_Id) ||
                    Program.CurrentUserPermissions.Contains(286);

                int? branchId = canUseAllBranches
                    ? GetSelectedBranchId()
                    : Program.currentBranch?.Id;

                var sm = new CollectionSaleComponentsSM
                {
                    BranchId = branchId,
                    SessionId = CBSession.Checked && cmbSessions.SelectedIndex != -1 && cmbSessions.SelectedValue != null
                        ? cmbSessions.SelectedValue.ToString()
                        : null,
                    FromDate = CBDateFrom.Checked
                        ? (DateTime?)dtpFrom.Value.Date
                        : null,
                    ToDate = CBDateTo.Checked
                        ? (DateTime?)dtpTo.Value.Date.AddDays(1)
                        : null,
                    StoreId = CBStore.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null
                        ? cmbStores.SelectedValue.ToString()
                        : null
                };

                string search = txtSearch?.Text?.Trim() ?? "";
                SortingDto sortingDto = null;
                bool isArabic = true;

                var business = CreateCollectionComponentsBusiness();
                var data = await business.GetCollectionSaleComponentsReportAsync(sm, search, sortingDto, isArabic);

                OneClickPOS.FrmReports.PrepareReport.ViewReport(
                    null,
                    data.ReportName,
                    data.ReportTitle,
                    data.Pairs ?? new Dictionary<string, object>(),
                    data.DataTable
                );
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }
    }
}