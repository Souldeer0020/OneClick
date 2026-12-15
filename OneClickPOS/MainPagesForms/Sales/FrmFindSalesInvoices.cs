using System;
using System.Data;
using System.Linq;
using OneClickPOS.Data;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Windows.Forms;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using OneClickData.Extentions;
using OneClickBusiness.Business;
using System.Collections.Generic;
using OneClickBusiness.SearchModel;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Resources;
using OneClickPOS.Sales;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmFindSalesInvoices : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;
        private ReportFunctions reportFunctions;
        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public FrmFindSalesInvoices()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            reportFunctions = new ReportFunctions(uow);
            d = new ImportantFunctions(uow);

            if (ImportantFunctions.CheckPermission(215, false, false) || ImportantFunctions.IsAdmin())
            {
                btnYesterDayDelivery.Visible = true;
                btnShowBillForTwoDay.Visible = true;
                btnPrintReport.Visible = true;
                panel5.Visible = true;
            }
            else
            {
                btnYesterDayDelivery.Visible = false;
                btnShowBillForTwoDay.Visible = false;
                btnPrintReport.Visible = false;
                panel5.Visible = false;
            }

            panel1.BackColor = ImportantFunctions.color;
            pnlFillters.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            btnEditSaleBill.Visible = true;

            #region Load DropDowns

            cmbBillType.SelectedIndex = 0;

            LoadBranches();

            var usersList = dropDownBusiness.LoadUsers();
            if (usersList != null && usersList.Any())
            {
                cmbCasher.DisplayMember = "Name";
                cmbCasher.ValueMember = "Id";
                cmbCasher.DataSource = usersList;
                cmbCasher.SelectedIndex = 0;
            }
            else
            {
                cmbCasher.DataSource = null;
                cmbCasher.SelectedIndex = -1;
            }

            var deliveryList = dropDownBusiness.LoadDeliveryMen();
            if (deliveryList != null && deliveryList.Any())
            {
                cmbDeliver.DisplayMember = "Name";
                cmbDeliver.ValueMember = "Id";
                cmbDeliver.DataSource = deliveryList;
                cmbDeliver.SelectedIndex = 0;
            }
            else
            {
                cmbDeliver.DataSource = null;
                cmbDeliver.SelectedIndex = -1;
            }

            var captainsList = dropDownBusiness.LoadAllCaptains();
            if (captainsList != null && captainsList.Any())
            {
                cmbSalaCaptin.DisplayMember = "Name";
                cmbSalaCaptin.ValueMember = "Id";
                cmbSalaCaptin.DataSource = captainsList;
                cmbSalaCaptin.SelectedIndex = 0;
            }
            else
            {
                cmbSalaCaptin.DataSource = null;
                cmbSalaCaptin.SelectedIndex = -1;
            }

            cmbType.DisplayMember = "Display";
            cmbType.ValueMember = "Value";

            #endregion

            if (Program.currentBranch.Locale == "مصري")
            {
                cmbType.Items.Clear();
                cmbType.Items.Add(new BillTypeItem { Value = "تيك اواي", Display = "تيك اواي" });
                cmbType.Items.Add(new BillTypeItem { Value = "دليفري", Display = "دليفري" });
                cmbType.Items.Add(new BillTypeItem { Value = "صالة", Display = "صالة" });
            }
            else
            {
                cmbType.Items.Clear();
                cmbType.Items.Add(new BillTypeItem { Value = "تيك اواي", Display = Messages.Safary });
                cmbType.Items.Add(new BillTypeItem { Value = "دليفري", Display = Messages.Delivery });
                cmbType.Items.Add(new BillTypeItem { Value = "صالة", Display = Messages.Hall });
            }

            cbEMenuBillsOnly.Visible = Program.currentCompany.EMenuId != null;

            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceNumber,
                Width = 100,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Name = "bill_no",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceDate,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 190,
                Name = "DateString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ClientPhone,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "client_phone",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ClientName,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "client_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Address,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 150,
                Name = "client_address",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CashierName,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 250,
                Name = "Casher_Id",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DeliveryDriverName,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 250,
                Name = "de_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TableNumber,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 250,
                Name = "TableNo",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TimeDuration,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 250,
                Name = "timeduration",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.HallCaptainName,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 250,
                Name = "sc_Name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceLocation,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "type",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceType,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "billType",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.PaymentType,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "PaymentType",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Total,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "Total",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DiscountPercentage,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "DiscountPercent",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DiscountValue,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "DiscountValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalAfterDiscount,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "TotalAfterDiscount",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ServiceValue,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "Service",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalAfterService,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "TotalAfterService",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TaxPercentage,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "VatPercent",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TaxValue,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "VatValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalAfterTax,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "TotalAfterVat",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DeliveryService,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "ChargingCost",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.FinalValue,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "FinalValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Paid,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "CashPaid",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Remaining,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "Rest",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.SafeName,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "SafeName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            // أول اليوم 00:00:00
            dtpFrom.Value = DateTime.Today;

            // آخر اليوم 23:59:59
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
            CBDateFrom.Checked = true;
            CBDateTo.Checked = true;

            if (Program.currentBranch.Locale == "مصري")
            {
                label9.Text = "عدد فواتير الصالة";
                label6.Text = "عدد فواتير الديلفري";
                label10.Text = "عدد فواتير التيك اواي";

                btnChangeDelivery.Text = "تغيير الطيار";
                btnYesterDayDelivery.Text = "عرض فواتير الدليفري امس";

                tabPage5.Text = "بحث بإسم الطيار";
                tabPage6.Text = "بحث بإسم كابتن الصالة";

                CBDeliver.Text = "إسم الطيار";
                CBSalaCaptin.Text = "إسم كابتن الصالة";
                CBType.Text = "نوع الأوردر";

                dgvDetails.Columns["sc_Name"].HeaderText = "كابتن الصالة";
                dgvDetails.Columns["de_name"].HeaderText = "إسم الطيار";
            }
            else
            {
                label9.Text = Messages.TakeawayInvoicesCount;
                label6.Text = Messages.DeliveryInvoicesCount;
                label10.Text = Messages.LocalInvoicesCount;

                btnChangeDelivery.Text = Messages.ChangeDeliveryDriver;
                btnYesterDayDelivery.Text = Messages.ShowYesterdayDeliveryInvoices;

                tabPage5.Text = Messages.SearchByDeliveryDriverName;
                tabPage6.Text = Messages.SearchByLocalCaptainName;

                CBDeliver.Text = Messages.DeliveryDriverName;
                CBSalaCaptin.Text = Messages.LocalCaptainName;
                CBType.Text = Messages.OrderType;

                dgvDetails.Columns["sc_Name"].HeaderText = Messages.LocalCaptain;
                dgvDetails.Columns["de_name"].HeaderText = Messages.DriverName;
            }
        }

        private void FrmFindSalesInvoices_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", " سجل بحث المبيعات", "عرض", "عرض سجل بحث المبيعات", null, null, null);

            lblHideTotal.Visible = false;

            if (Program.CurrentUser.Is_Admin == false)
            {
                if (Program.currentBranch.ShowSessionTotal == false)
                {
                    lblHideTotal.Visible = true;
                    btnCurrentSessionBills_Click(null, null);
                }
            }
            else
            {
                ShowData(currentPageNumber);
            }

            this.dgvDetails.SelectionChanged += new System.EventHandler(this.dgvDetails_SelectionChanged);
        }

        #region Helpers

        private int? GetSelectedBranchId()
        {
            if (cbBranch.Checked && cmbBranch.SelectedValue != null &&
                int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
            {
                return branchId;
            }
            return null;
        }

        #endregion

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                DevExpress.XtraSplashScreen.SplashScreenManager.ShowDefaultWaitForm(Messages.Searching, Messages.PleaseWait);

                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text?.Trim()
                };

                var sm = BuildSearchModel();

                var billBusiness = CreateBillBusiness();
                var result = await billBusiness.GetSaleBillsAsync(dto, sm);

                FillPagination(result);

                FillGrid(result.Data, GetSelectedBranch());

                FillTotals(result.Summary);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (DevExpress.XtraSplashScreen.SplashScreenManager.Default != null)
                {
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();
                }
            }
        }

        private void FillGrid(List<SaleBillVM> data, tbl_branches branch)
        {
            dgvDetails.Rows.Clear();

            var ids = data.Select(x => x.BillId).ToList();

            var extraData = uow.db.tbl_SaleBills
                .Where(x => ids.Contains(x.Id) && x.SysK == uow.SysK && x.IsDeleted != true)
                .Select(x => new
                {
                    x.Id,
                    x.CountPerSession,
                    bill_rest = x.Bill_Rest ?? 0,
                    x.paymentTypeId,
                    x.Is_Cash
                })
                .ToList();

            var safeNames = uow.db.tbl_MoneySafeTrxs
                .Where(x => ids.Contains(x.BillId) &&
                            x.SysK == uow.SysK &&
                            x.IsDeleted != true)
                .Select(x => new
                {
                    x.BillId,
                    SafeName = x.tbl_MoneySafes.Name
                })
                .ToList()
                .GroupBy(x => x.BillId)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(" , ", g.Select(s => s.SafeName))
                );

            foreach (var item in data)
            {
                var ex = extraData.FirstOrDefault(x => x.Id == item.BillId);

                int billNo =
                    (branch != null && branch.IsCountPerSession == true)
                    ? (ex?.CountPerSession ?? item.No)
                    : item.No;

                var names = new List<string>();

                if ((item.CashPaid ?? 0) > 0)
                {
                    names.Add(Messages.Drawer);
                }

                if (safeNames.ContainsKey(item.BillId))
                {
                    names.Add(safeNames[item.BillId]);
                }

                string safeName = names.Count > 0
                    ? string.Join(" , ", names)
                    : Messages.Drawer;

                dgvDetails.Rows.Add(
                    item.BillId,
                    billNo,
                    item.Date + " " + item.Time,
                    item.ClientPhone,
                    item.ClientName,
                    item.ClientAddress,
                    item.CasherName,
                    item.DeliveryManName,
                    item.TableNo,
                    item.TimeDuration,
                    item.CaptainName,
                    item.Type,
                    item.BillType,
                    item.PaymentType,
                    (item.Total ?? 0).removeZeros(),
                    (item.DiscountPercent ?? 0).removeZeros(),
                    (item.DiscountValue ?? 0).removeZeros(),
                    (item.TotalAfterDiscount ?? 0).removeZeros(),
                    (item.Service ?? 0).removeZeros(),
                    (item.TotalAfterService ?? 0).removeZeros(),
                    (item.TaxPercent ?? 0).removeZeros(),
                    (item.TaxValue ?? 0).removeZeros(),
                    (item.TotalAfterTax ?? 0).removeZeros(),
                    (item.ChargingCost ?? 0).removeZeros(),
                    (item.FinalValue ?? 0).removeZeros(),
                    (item.BillPaid ?? 0).removeZeros(),
                    (ex?.bill_rest ?? 0).removeZeros(),
                    safeName
                );
            }

            dgvDetails.Refresh();
        }

        private void FillTotals(SaleBillSummary summary)
        {
            txtTotalFinal.Text = summary.TotalFinal.removeZeros().ToString();
            txtTotalPaidCash.Text = summary.TotalPaidCash.removeZeros().ToString();
            txtTotalPaidVisa.Text = summary.TotalPaidVisa.removeZeros().ToString();
            txtService.Text = summary.TotalService.removeZeros().ToString();
            txtDisVal.Text = summary.TotalDisValue.removeZeros().ToString();
            txtVatValue.Text = summary.TotalTaxValue.removeZeros().ToString();
            txtChargingCost.Text = summary.TotalChargingCost.removeZeros().ToString();
            txtSalaCaptinCount.Text = summary.SalaCaptinCount;
            txtDeliveryCount.Text = summary.DeliveryCount;
            txtTakeAwayCount.Text = summary.TakeAwayCount;
        }

        private void FillPagination(dynamic result)
        {
            currentPageNumber = result.PageNumber;
            totalPagesNumber = result.TotalPages;
            lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
            lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
            btnFirst.Enabled = currentPageNumber > 1;
            btnPrevious.Enabled = currentPageNumber > 1;
            btnNext.Enabled = currentPageNumber < totalPagesNumber;
            btnLastPage.Enabled = currentPageNumber < totalPagesNumber;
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
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private void LoadClientsForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var clientsList = dropDownBusiness.LoadAllClients(branchId)?.ToList();

                    if (clientsList != null && clientsList.Any())
                    {
                        cmbClient.DisplayMember = "Name";
                        cmbClient.ValueMember = "Id";
                        cmbClient.DataSource = clientsList;
                        cmbClient.SelectedIndex = -1;
                    }
                    else
                    {
                        cmbClient.DataSource = null;
                        cmbClient.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbClient.DataSource = null;
                    cmbClient.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingClients, ex.Message));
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
                            Text = string.Format(Messages.SessionHeaderDateFormat, x.DateFrom, x.UserName)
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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingShifts, ex.Message));
            }
        }

        private void LoadDeliveryMenForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var deliveryList = dropDownBusiness.LoadDeliveryMen(false, branchId)?.ToList();

                    if (deliveryList != null && deliveryList.Any())
                    {
                        cmbDeliver.DisplayMember = "Name";
                        cmbDeliver.ValueMember = "Id";
                        cmbDeliver.DataSource = deliveryList;
                        cmbDeliver.SelectedIndex = -1;
                    }
                    else
                    {
                        cmbDeliver.DataSource = null;
                        cmbDeliver.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbDeliver.DataSource = null;
                    cmbDeliver.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingDeliveryDrivers, ex.Message));
            }
        }

        private void LoadCaptainsForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var captainsList = dropDownBusiness.LoadAllCaptains(false, branchId)?.ToList();

                    if (captainsList != null && captainsList.Any())
                    {
                        cmbSalaCaptin.DisplayMember = "Name";
                        cmbSalaCaptin.ValueMember = "Id";
                        cmbSalaCaptin.DataSource = captainsList;
                        cmbSalaCaptin.SelectedIndex = -1;
                    }
                    else
                    {
                        cmbSalaCaptin.DataSource = null;
                        cmbSalaCaptin.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbSalaCaptin.DataSource = null;
                    cmbSalaCaptin.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingHallCaptains, ex.Message));
            }
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (cbBranch.Checked && cmbBranch.SelectedValue != null)
            {
                LoadStoresForSelectedBranch();
                LoadClientsForSelectedBranch();
                LoadSessionsForSelectedBranch();
                LoadDeliveryMenForSelectedBranch();
                LoadCaptainsForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

        private void InitializeDropDowns()
        {
            // المخازن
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

            // العملاء
            var clientsList = dropDownBusiness.LoadAllClients()?.ToList();
            if (clientsList != null && clientsList.Any())
            {
                cmbClient.DisplayMember = "Name";
                cmbClient.ValueMember = "Id";
                cmbClient.DataSource = clientsList;
                cmbClient.SelectedIndex = -1;
            }
            else
            {
                cmbClient.DataSource = null;
                cmbClient.SelectedIndex = -1;
            }

            // الورديات
            var sessions = uow.db.tbl_casher_sessions
                .Where(p => p.SysK == uow.SysK && p.IsDeleted != true)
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
                    Text = string.Format(Messages.SessionHeaderDateFormat, x.DateFrom, x.UserName)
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

            // الطيارين
            var deliveryList = dropDownBusiness.LoadDeliveryMen()?.ToList();
            if (deliveryList != null && deliveryList.Any())
            {
                cmbDeliver.DisplayMember = "Name";
                cmbDeliver.ValueMember = "Id";
                cmbDeliver.DataSource = deliveryList;
                cmbDeliver.SelectedIndex = -1;
            }
            else
            {
                cmbDeliver.DataSource = null;
                cmbDeliver.SelectedIndex = -1;
            }

            // كباتن الصالة
            var captainsList = dropDownBusiness.LoadAllCaptains()?.ToList();
            if (captainsList != null && captainsList.Any())
            {
                cmbSalaCaptin.DisplayMember = "Name";
                cmbSalaCaptin.ValueMember = "Id";
                cmbSalaCaptin.DataSource = captainsList;
                cmbSalaCaptin.SelectedIndex = -1;
            }
            else
            {
                cmbSalaCaptin.DataSource = null;
                cmbSalaCaptin.SelectedIndex = -1;
            }
        }

        private SaleBillsSM BuildSearchModel()
        {
            SaleBillsSM sm = new SaleBillsSM();

            sm.BranchId = GetSelectedBranchId();

            if (CBCasher.Checked && cmbCasher.SelectedIndex != -1 && cmbCasher.SelectedValue != null)
                sm.CasherId = cmbCasher.SelectedValue.ToString();

            var selectedType = cmbType.SelectedItem as BillTypeItem;
            if (CBType.Checked && selectedType != null)
            {
                if (selectedType.Value == "تيك اواي")
                    sm.OrderTypeId = 0;
                else if (selectedType.Value == "دليفري")
                    sm.OrderTypeId = 1;
                else if (selectedType.Value == "صالة")
                    sm.OrderTypeId = 2;
            }

            if (CBClient.Checked && cmbClient.SelectedIndex != -1 && cmbClient.SelectedValue != null)
                sm.ClientId = cmbClient.SelectedValue.ToString();

            if (CBSession.Checked && cmbSessions.SelectedIndex != -1 && cmbSessions.SelectedValue != null)
                sm.SessionId = cmbSessions.SelectedValue.ToString();

            if (CBDeliver.Checked && cmbDeliver.SelectedIndex != -1 && cmbDeliver.SelectedValue != null)
                sm.DeliveryId = cmbDeliver.SelectedValue.ToString();

            if (CBSalaCaptin.Checked && cmbSalaCaptin.SelectedIndex != -1 && cmbSalaCaptin.SelectedValue != null)
                sm.SalaCaptainId = cmbSalaCaptin.SelectedValue.ToString();

            if (CBStore.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null)
                sm.StoreId = cmbStores.SelectedValue.ToString();

            if (CBBillType.Checked)
                sm.IsRefund = cmbBillType.SelectedIndex == 1;

            if (cBPayType.Checked)
            {
                switch (cmbPayType.SelectedIndex)
                {
                    case 0:
                        sm.PaymentType = 1;
                        break;
                    case 1:
                        sm.PaymentType = 2;
                        break;
                }
            }

            if (cbEMenuBillsOnly.Checked)
                sm.ShowEMenuBillsOnly = true;

            if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text) && int.TryParse(numNoFrom.Text, out int fromNum))
                sm.FromNum = fromNum;

            if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text) && int.TryParse(numNoTo.Text, out int toNum))
                sm.ToNum = toNum;

            if (CBDateFrom.Checked)
                sm.FromDate = dtpFrom.Value;

            if (CBDateTo.Checked)
                sm.ToDate = dtpTo.Value;

            if (cbWay.Checked)
            {
                if (cmbWay.SelectedIndex == 0)
                    sm.IsVisaPayment = false;
                else
                    sm.IsVisaPayment = true;
            }

            return sm;
        }

        private tbl_branches GetSelectedBranch()
        {
            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id && p.SysK == uow.SysK);

            int? branchId = GetSelectedBranchId();
            if (branchId.HasValue)
            {
                branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == branchId.Value && p.SysK == uow.SysK);
            }

            return branch;
        }

        private BillBusiness CreateBillBusiness()
        {
            return new BillBusiness(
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
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoice, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmDeleteInvoice,
                Messages.Confirm,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                string billId = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

                var billBusiness = CreateBillBusiness();
                await billBusiness.DeleteSaleBillAsync(billId);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.DeletedSuccessfully,
                    Messages.Delete,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ShowData(currentPageNumber);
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

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                FrmInvoiceDetail f = new FrmInvoiceDetail(s);
                f.ShowDialog();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoice, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            var billBusiness = CreateBillBusiness();

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoiceToPrint, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string billId = dgvDetails.CurrentRow.Cells["Id"].Value?.ToString();
            if (string.IsNullOrEmpty(billId))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvalidInvoiceNumber);
                return;
            }

            var bill = billBusiness.GetSaleBillById(billId);
            if (bill == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvoiceNotFound);
                return;
            }

            string recieptPrinter = ImportantFunctions.GetDataTable(
            $"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id = {Program.Machine.Id} and SysK='{Program.SysK}'")
            .Rows[0][0]
            .ToString();

            var data = await reportFunctions.PrintSaleBillReport(bill.Id);

            if (data != null)
            {
                FrmReports.PrepareReport.PrintAutomatic(
                    data.Query,
                    recieptPrinter,
                    data.ReportName,
                    data.ReportTitle,
                    data.Pairs,
                    null);
            }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            new FrmReports.frmSaleBillsReports().ShowDialog();
        }

        private async void btnCurrentSessionBills_Click(object sender, EventArgs e)
        {
            try
            {
                DevExpress.XtraSplashScreen.SplashScreenManager.ShowDefaultWaitForm(Messages.Loading, Messages.PleaseWait);

                var billBusiness = CreateBillBusiness();

                var dto = new PaginationDTO
                {
                    Page = 1,
                    PageSize = 100000
                };

                var sm = new SaleBillsSM
                {
                    SessionId = Program.Session_Id
                };

                var result = await billBusiness.GetSaleBillsAsync(dto, sm);

                FillGrid(result.Data, GetSelectedBranch());

                FillTotals(result.Summary);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (DevExpress.XtraSplashScreen.SplashScreenManager.Default != null)
                {
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();
                }
            }
        }

        private void btnChangeDelivery_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                string Id = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                new FrmChangeDelivery(Id).ShowDialog();
            }
        }

        private async void btnYesterDayDelivery_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ImportantFunctions.CheckPermission(sender))
                    return;

                DevExpress.XtraSplashScreen.SplashScreenManager.ShowDefaultWaitForm(Messages.Loading, Messages.PleaseWait);

                DateTime from = DateTime.Now.AddDays(-1).Date;
                DateTime to = DateTime.Now.Date;

                var billBusiness = CreateBillBusiness();
                var result = await billBusiness.GetBillsByDateRangeAsync(from, to, true);

                FillGrid(result.Data, GetSelectedBranch());

                FillTotals(result.Summary);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
            finally
            {
                if (DevExpress.XtraSplashScreen.SplashScreenManager.Default != null)
                {
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();
                }
            }
        }

        private void btnClientSearch_Click(object sender, EventArgs e)
        {
            new Customrs.frmAllClients(true).ShowDialog().ToString();
            if (Program.ClientId != null)
            {
                if (uow.db.tbl_clients.Any(p => p.Id == Program.ClientId && p.Is_Deleted != true && p.SysK == uow.SysK))
                {
                    cmbClient.SelectedValue = Program.ClientId;
                }
                Program.ClientId = null;
            }
        }

        private void btnEditSaleBill_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                if (dgvDetails.CurrentRow.Cells["billType"].Value.ToString().Contains(Messages.ReturnKeyword))
                {
                    string sr = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                    frmMakeOrder1026 frm = new frmMakeOrder1026(true, null, sr, null);
                    frm.ShowDialog();
                }
                else
                {
                    string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                    frmMakeOrder1026 frm = new frmMakeOrder1026(false, null, s, null);
                    frm.ShowDialog();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoice, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnShowBillForTwoDay_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ImportantFunctions.CheckPermission(sender))
                    return;

                DevExpress.XtraSplashScreen.SplashScreenManager.ShowDefaultWaitForm(Messages.Loading, Messages.PleaseWait);

                DateTime from = DateTime.Now.Date.AddDays(-2);
                DateTime to = DateTime.Now;

                var billBusiness = CreateBillBusiness();
                var result = await billBusiness.GetBillsByDateRangeAsync(from, to);

                FillGrid(result.Data, GetSelectedBranch());

                FillTotals(result.Summary);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
            finally
            {
                if (DevExpress.XtraSplashScreen.SplashScreenManager.Default != null)
                {
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseDefaultWaitForm();
                }
            }
        }

        private void btnBillRefund_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                string Id = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                new frmMakeOrder1026(true, null, Id, null, null, true).ShowDialog();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoice, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoiceFirst);
                return;
            }

            var typeCell = dgvDetails.CurrentRow.Cells["type"].Value;
            var idCell = dgvDetails.CurrentRow.Cells["Id"].Value;

            if (typeCell == null || idCell == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.IncompleteInvoiceData);
                return;
            }

            string billId = idCell.ToString();

            var billBusiness = CreateBillBusiness();
            var saleBill = billBusiness.GetSaleBillById(billId);

            if (saleBill == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvoiceNotFound);
                return;
            }

            bool isDelivery = typeCell.ToString() == "دليفري";
            if (isDelivery)
            {
                using (var chooseDeliveryForm = new FrmChooseDelivery(saleBill.Id, true))
                {
                    chooseDeliveryForm.ShowDialog();
                }
                return;
            }

            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ProcessedSuccessfully);
        }

        private void btnBillSetting_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            btnYesterDayDelivery.Visible = true;
            btnShowBillForTwoDay.Visible = true;
            btnPrintReport.Visible = true;
            panel5.Visible = true;
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentPageNumber > 1)
            {
                currentPageNumber--;
                ShowData(currentPageNumber);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPageNumber < totalPagesNumber)
            {
                currentPageNumber++;
                ShowData(currentPageNumber);
            }
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            currentPageNumber = totalPagesNumber;
            ShowData(currentPageNumber);
        }

        #endregion

        #region Events

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                currentPageNumber = 1;
                ShowData(currentPageNumber);
            }
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void dgvDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                FrmInvoiceDetail f = new FrmInvoiceDetail(s);
                f.ShowDialog();

                ShowData(currentPageNumber);
            }
        }

        private void dgvDetails_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow == null)
                return;

            if (dgvDetails.CurrentRow.Cells["Id"].Value == null)
                return;

            string Id = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

            if (uow.db.tbl_SaleBills.Any(p => p.Id == Id && p.is_refund == false && p.SysK == uow.SysK))
            {
                btnBillRefund.Visible = true;
            }
            else
            {
                btnBillRefund.Visible = false;
            }

            bool isDelivery = dgvDetails.CurrentRow.Cells["type"].Value != null && dgvDetails.CurrentRow.Cells["type"].Value.ToString() == "دليفري";
            if (isDelivery)
            {
                btnChangeDelivery.Visible = true;
            }
            else
            {
                btnChangeDelivery.Visible = false;
            }

            if (uow.db.tbl_SaleBills.Any(p => p.Id == Id && p.IsDone == false && p.SysK == uow.SysK))
            {
                btnDone.Visible = true;
            }
            else
            {
                btnDone.Visible = false;
            }
        }

        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectInvoiceFirst);
                return;
            }

            string id = dgvDetails.CurrentRow.Cells["Id"].Value?.ToString();

            if (!string.IsNullOrEmpty(id))
            {
                frmSaleInvoiceDetailsVersions f = new frmSaleInvoiceDetailsVersions(id, false);
                f.ShowDialog();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvalidInvoiceId);
            }
        }
    }

    public class BillTypeItem
    {
        public string Value { get; set; }
        public string Display { get; set; }
    }
}