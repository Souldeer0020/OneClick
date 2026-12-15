using CrystalDecisions.CrystalReports.Engine;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System.IO;
using System;
using OneClickData.Models;
using OneClickBusiness.Resources;
using OneClickBusiness.DTOS;

namespace OneClickPOS.EmployeeServices
{
    public partial class FrmEmployeeStatment : Form
    {
        string EmpId = null;
        List<EmployeeAccount> rows = null;

        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        EmployeesBusiness employeesBusiness;
        ImportantFunctions d;

        public FrmEmployeeStatment(string empId = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            employeesBusiness = new EmployeesBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            LoadBranches();

            #endregion

            dtpFrom.Value = dtpTo.Value = DateTime.Now;

            EmpId = empId;
        }

        #region Methods

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Select(p => new { p.Id, p.branch_name })
                    .ToList();

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);
                cmbBranches.Enabled = hasAccess;
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadEmployeesForSelectedBranch()
        {
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                {
                    var employeesList = dropDownBusiness.LoadEmployessAsync(branchId);

                    if (employeesList != null && employeesList.Any())
                    {
                        cmbEmployees.DisplayMember = "Name";
                        cmbEmployees.ValueMember = "Id";
                        cmbEmployees.DataSource = employeesList;
                        cmbEmployees.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbEmployees.DataSource = null;
                        cmbEmployees.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbEmployees.DataSource = null;
                    cmbEmployees.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingEmployees, ex.Message));
            }
        }

        private void InitializeDropDowns()
        {
            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null)
            {
                LoadEmployeesForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

        public void print()
        {
            if (cmbEmployees.SelectedValue != null)
            {
                EmpId = cmbEmployees.SelectedValue.ToString();
                if (!string.IsNullOrEmpty(EmpId))
                {
                    DateTime? start = CBDateFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
                    DateTime? end = CBDateTo.Checked ? (DateTime?)dtpTo.Value.Date : null;

                    BeforPrint(start, end, true);
                }
            }
        }

        public void BeforPrint(DateTime? startDate, DateTime? endDate, bool? Print = false)
        {
            try
            {
                int langIndex = 0; // أو Helper.IsEnglish ? 1 : 0

                if (POSLanguageHelper.IsEnglish)
                {
                    langIndex = 1;
                }

                // 1. جلب التقرير والبرامترات والاستعلام من البيزنس
                ReportDTO reportDto = employeesBusiness.GetEmployeeStatementReport(
                    employeeId: EmpId,
                    fromDate: startDate,
                    toDate: endDate,
                    langIndex: langIndex,
                    imageBasePath: AppDomain.CurrentDomain.BaseDirectory
                );

                // 2. جلب البيانات من الاستعلام وتجهيز الرصيد التراكمي للجدول
                DataTable dt = ImportantFunctions.GetDataTable(reportDto.Query);

                rows = new List<EmployeeAccount>();
                decimal runningBalance = 0;

                foreach (DataRow row in dt.Rows)
                {
                    decimal dep = row["depitor"] != DBNull.Value ? Convert.ToDecimal(row["depitor"]) : 0;
                    decimal cred = row["creditor"] != DBNull.Value ? Convert.ToDecimal(row["creditor"]) : 0;
                    runningBalance += (dep - cred);

                    rows.Add(new EmployeeAccount
                    {
                        Id = row["Id"].ToString(),
                        Date = Convert.ToDateTime(row["Date"]),
                        OperationNo = row["OperationNo"]?.ToString() ?? "",
                        Statement = row["Statement"].ToString(),
                        depitor = Math.Round(dep, 2),
                        creditor = Math.Round(cred, 2),
                        balance = Math.Round(runningBalance, 2)
                    });
                }

                // 3. تحميل ملف التقرير وتمرير الصفوف
                string path = Path.Combine(Directory.GetCurrentDirectory(), "rpt", reportDto.ReportName);
                ReportDocument RepDoc = new ReportDocument();
                RepDoc.Load(path);
                RepDoc.SetDataSource(rows);

                // 4. ضبط البرامترات من الـ Pairs مباشرة بدون تكرار
                if (reportDto.Pairs != null)
                {
                    foreach (var param in reportDto.Pairs)
                    {
                        RepDoc.SetParameterValue(param.Key, param.Value ?? "");
                    }
                }

                CRSafeStatment.ReportSource = RepDoc;
                CRSafeStatment.Refresh();

                // 5. الطباعة التلقائية (اختياري)
                if (Print == true && !string.IsNullOrEmpty(Program.Machine.Reciept_Printer_Name))
                {
                    try
                    {
                        var p = new System.Drawing.Printing.PrinterSettings()
                        {
                            PrinterName = Program.Machine.Reciept_Printer_Name,
                            Copies = 1
                        };
                        var ps = new System.Drawing.Printing.PageSettings() { PrinterSettings = p };
                        RepDoc.PrintToPrinter(p, ps, false);
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorDisplayingReport, ex.Message));
            }
        }

        #endregion

        #region Buttons

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cmbEmployees.SelectedValue != null)
            {
                print();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cmbEmployees.SelectedValue != null)
            {
                EmpId = cmbEmployees.SelectedValue.ToString();
                if (!string.IsNullOrEmpty(EmpId))
                {
                    DateTime? start = CBDateFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
                    DateTime? end = CBDateTo.Checked ? (DateTime?)dtpTo.Value.Date : null;

                    BeforPrint(start, end, false);
                }
            }
        }

        #endregion

        #region Events

        private void FrmEmployeeStatment_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(EmpId))
            {
                cmbEmployees.SelectedValue = EmpId;
            }
        }

        private void frmClientStatment_Click(object sender, EventArgs e)
        {
            if (Program.Machine != null && !string.IsNullOrEmpty(Program.Machine.Reciept_Printer_Name))
            {
                System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
                p.PrinterName = Program.Machine.Reciept_Printer_Name;
                p.Copies = 1;
                System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
                {
                    PrinterSettings = p
                };
            }
        }

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        #endregion
    }

    public class EmployeeAccount
    {
        public DateTime Date { get; set; }
        public string Id { get; set; }
        public string OperationNo { get; set; }
        public string Statement { get; set; }
        public decimal depitor { get; set; }
        public decimal creditor { get; set; }
        public decimal balance { get; set; }
    }
}