using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.SearchModel;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Common;
using OneClickPOS.FrmReports;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using System.Windows.Forms;
using OneClickData.Models;
using System.Data.OleDb;
using OneClickPOS.Data;
using OneClickData;
using System.Data;
using System.Linq;
using Extensions;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Customrs
{
    public partial class FrmCustomersManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        Functions f;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmCustomersManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(uow.CS);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            panel1.BackColor = ImportantFunctions.color;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            dtpFrom.Value = DateTime.Now;
            dtpTo.Value = DateTime.Now;

            #region Load DropDowns

            LoadBranches();

            #endregion

            ShowData(currentPageNumber);
        }

        #region Events

        private void FrmCustomersManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", " سجل العملاء", "عرض", "عرض سجل العملاء", null, null, null);
        }

        #endregion

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmCustomersAddEdit().ShowDialog();
                ShowData(currentPageNumber);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                frmCustomersAddEdit f = new frmCustomersAddEdit((s));
                f.ShowDialog();
                ShowData(currentPageNumber);
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmDeleteClient,
                Messages.Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string clientId = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            try
            {
                var clientBusiness = CreateClientsBusiness();
                await clientBusiness.DeleteClientAsync(clientId);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.DeletedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            try
            {
                var sm = new ClientSM();

                if (cbDatefromAddeddate.Checked)
                    sm.AddedFrom = dtpAddedDate.Value.Date;

                if (cbDatetoAddedDate.Checked)
                    sm.AddedTo = dtptoAddeddate.Value.Date;

                if (CBDateFrom.Checked)
                    sm.LastBillFrom = dtpFrom.Value.Date;

                if (CBDateTo.Checked)
                    sm.LastBillTo = dtpTo.Value.Date;

                var clientBusiness = CreateClientsBusiness();
                var data = clientBusiness.GetClientsReport(sm);

                string reportName = "Client_AR.rpt";
                string reportTitle = Messages.ClientsReport;

                if (POSLanguageHelper.IsEnglish) 
                {
                    reportName= "Client_EN.rpt";
                }

                var pairs = new Dictionary<string, object>
                {
                    { "CompanyName", data.CompanyName },
                    { "BranchAddress", data.BranchAddress },
                    { "BranchMobile", data.BranchMobile },
                    { "PrintDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm") }
                };

                PrepareReport.ViewReport(
                    null,
                    reportName,
                    reportTitle,
                    pairs,
                    data.Rows.ToArray()
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLastOrderDetails_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                tbl_clients cl = uow.db.tbl_clients.FirstOrDefault(p => p.Id == s);
                frmCustomerOrders frm = new frmCustomerOrders(cl);
                frm.Show();
            }
            else
            {
                frmCustomerOrders frm = new frmCustomerOrders();
                frm.Show();
            }
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void btnViewExcelFile_Click(object sender, EventArgs e)
        {
            try
            {
                var folderBrowserDialog1 = new FolderBrowserDialog();

                // Show the FolderBrowserDialog.
                DialogResult result = folderBrowserDialog1.ShowDialog();
                string Path = "";
                if (result == DialogResult.OK)
                {
                    string folderName = folderBrowserDialog1.SelectedPath;
                    Path = folderName;
                }

                if (!string.IsNullOrEmpty(Path))
                {
                    Path = Path + $"\\Clients_Sheet_{DateTime.Now.ToString("hhmmss")}.xlsx";
                    DataTable dt = new DataTable();
                    dt.Columns.Add(Messages.SerialNo, typeof(int));
                    dt.Columns.Add(Messages.ClientName, typeof(string));
                    dt.Columns.Add(Messages.MobileNumber, typeof(string));
                    dt.Columns.Add(Messages.Address, typeof(string));
                    dt.Columns.Add(Messages.Creditor, typeof(decimal));
                    //dt.Columns.Add(Messages.Debtor, typeof(decimal));
                    dt.ExportToExcel(Path);
                    System.Diagnostics.Process.Start(Path);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message));
            }
        }

        private async void btnImportExcelFile_Click(object sender, EventArgs e)
        {
            await ImportClientsAsync();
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

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData(currentPageNumber);
            }
        }

        #endregion

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new ClientSM();

                // 📅 فلترة تاريخ الإضافة
                if (cbDatefromAddeddate.Checked)
                    sm.AddedFrom = dtpAddedDate.Value.Date;

                if (cbDatetoAddedDate.Checked)
                    sm.AddedTo = dtptoAddeddate.Value.Date;

                // 📅 فلترة آخر فاتورة
                if (CBDateFrom.Checked)
                    sm.LastBillFrom = dtpFrom.Value.Date;

                if (CBDateTo.Checked)
                    sm.LastBillTo = dtpTo.Value.Date;

                // 🧾 نوع الطلب
                if (CBType.Checked && !string.IsNullOrEmpty(cmbType.Text))
                {
                    // لو عندك Enum → حوله هنا
                    sm.OrderTypeId = (OrderType?)Helper.FromArabic(cmbType.Text);
                }

                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    sm.BranchId = Convert.ToInt32(cmbBranches.SelectedValue);
                }
                else
                {
                    sm.BranchId = null;
                }

                var clientBusiness = CreateClientsBusiness();
                var result = await clientBusiness.GetClientsAsync(dto, sm);

                // Binding
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                // Pagination
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                // 🔹 Buttons
                btnFirst.Enabled = currentPageNumber > 1;
                btnPrevious.Enabled = currentPageNumber > 1;
                btnNext.Enabled = currentPageNumber < totalPagesNumber;
                btnLastPage.Enabled = currentPageNumber < totalPagesNumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranches.Enabled = hasAccess;
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private async Task ImportClientsAsync()
        {
            OpenFileDialog openFileDialogBrowse = new OpenFileDialog();
            openFileDialogBrowse.Filter = "Excel Files|*.xlsx";
            if (openFileDialogBrowse.ShowDialog() != DialogResult.OK)
                return;

            string Path = openFileDialogBrowse.FileName;
            string constr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={Path};Extended Properties=\"Excel 12.0 Xml;IMEX=1;HDR=yes;\"";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(constr))
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    OleDbDataAdapter command = new OleDbDataAdapter("Select * from [Sheet1$]", conn);
                    DataTable table = new DataTable();
                    command.Fill(table);
                    if (conn.State == ConnectionState.Open) conn.Close();

                    using (var transaction = uow.db.Database.BeginTransaction())
                    {
                        try
                        {
                            List<tbl_clients> clientsBatch = new List<tbl_clients>();
                            List<ClientPhone> phonesBatch = new List<ClientPhone>();
                            List<ClientAddress> addressesBatch = new List<ClientAddress>();
                            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

                            foreach (DataRow row in table.Rows)
                            {
                                int client_No = Convert.ToInt32(row[0]);
                                string client_name = row[1].ToString();
                                client_name = client_name.Length > 99 ? client_name.Substring(0, 99) : client_name;
                                string client_phone = row[2].ToString();
                                string client_address = row[3].ToString();

                                decimal openedcreditor = 0;
                                decimal.TryParse(row[4].ToString(), out openedcreditor);

                                // 1️⃣ إضافة العميل
                                var client = new tbl_clients
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    client_no = client_No,
                                    client_name = client_name,
                                    client_phone = client_phone,
                                    client_email = "",
                                    client_address = client_address,
                                    client_resident = "",
                                    Is_customer = true,
                                    Is_vendor = false,
                                    trade_no = null,
                                    description = "",
                                    branch_id = Program.currentBranch.Id,
                                    Is_Deleted = false,
                                    OpenBalance = openedcreditor,
                                    AddDate = DateTime.Now,
                                    IsDeleted = false,
                                    CreatedDate = DateTime.Now,
                                    CreatedUserId = Program.CurrentUser.Id,
                                    SysK = Program.SysK
                                };
                                clientsBatch.Add(client);

                                // 2️⃣ إضافة رقم الهاتف
                                if (!string.IsNullOrWhiteSpace(client_phone))
                                {
                                    phonesBatch.Add(new ClientPhone
                                    {
                                        Id = Guid.NewGuid().ToString(),
                                        ClientId = client.Id,
                                        PhoneNo = client_phone,
                                        IsDeleted = false,
                                        CreatedDate = DateTime.Now,
                                        CreatedUserId = Program.CurrentUser.Id,
                                        SysK = Program.SysK
                                    });
                                }

                                // 3️⃣ إضافة العنوان
                                if (!string.IsNullOrWhiteSpace(client_address))
                                {
                                    addressesBatch.Add(new ClientAddress
                                    {
                                        Id = Guid.NewGuid().ToString(),
                                        ClientId = client.Id,
                                        Address = client_address,
                                        IsDeleted = false,
                                        CreatedDate = DateTime.Now,
                                        CreatedUserId = Program.CurrentUser.Id,
                                        SysK = Program.SysK
                                    });
                                }

                                // 4️⃣ ServerChange لكل client
                                serverChangeDTOs.Add(new ServerChangeDTO
                                {
                                    connectionStr = uow.CS,
                                    action = ServerAction.Insert,
                                    tableName = "tbl_clients",
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", client.Id) },
                                    machineId = uow.MachineId,
                                    synchronization = uow.sync,
                                    pos = uow.pos,
                                    SysK = uow.SysK
                                });

                                // إدخال كل 1000 صف أو آخر صف
                                if (clientsBatch.Count == 1000 || table.Rows.IndexOf(row) == table.Rows.Count - 1)
                                {
                                    uow.db.tbl_clients.AddRange(clientsBatch);
                                    uow.db.ClientPhones.AddRange(phonesBatch);
                                    uow.db.ClientAddresses.AddRange(addressesBatch);
                                    await uow.db.SaveChangesAsync();

                                    clientsBatch.Clear();
                                    phonesBatch.Clear();
                                    addressesBatch.Clear();
                                }
                            }

                            // Commit Transaction
                            transaction.Commit();

                            // Insert Log بعد Commit
                            f.InsertIntoLog(
                                "tbl_clients",
                                "استيراد العملاء",
                                "إضافة",
                                $"تم استيراد {table.Rows.Count} عميل من ملف Excel",
                                null,
                                null,
                                null,
                                Program.Casher_Id,
                                (string)Program.Session_Id,
                                uow.SysK
                            );

                            // تنفيذ ServerChanges بعد Commit
                            foreach (var sc in serverChangeDTOs)
                                ServerChanges.SaveServerChanges(sc);

                            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.OperationSuccess, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.InnerException != null ? ex.InnerException.Message : ex.Message,
                    "Error!!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private DataTable GridToDataTable(DataGridView dgv, string branchName)
        {
            DataTable dt = new DataTable();

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.Visible)
                    dt.Columns.Add(col.Name, typeof(string));
            }

            if (!dt.Columns.Contains("branch_name"))
                dt.Columns.Add("branch_name", typeof(string));

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow)
                {
                    DataRow dr = dt.NewRow();
                    foreach (DataColumn col in dt.Columns)
                    {
                        if (col.ColumnName == "branch_name")
                            dr[col.ColumnName] = branchName;
                        else
                            dr[col.ColumnName] = row.Cells[col.ColumnName].Value?.ToString() ?? "";
                    }
                    dt.Rows.Add(dr);
                }
            }

            return dt;
        }

        private ClientsBusiness CreateClientsBusiness()
        {
            return new ClientsBusiness(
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
