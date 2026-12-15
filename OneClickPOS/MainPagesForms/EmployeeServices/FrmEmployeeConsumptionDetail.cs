using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class FrmEmployeeConsumptionDetail : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Functions f;
        string id = null;
        
        public FrmEmployeeConsumptionDetail(string ConsumptionId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            panel1.BackColor = ImportantFunctions.color;
            panel3.BackColor = ImportantFunctions.color;
            panel5.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
            label5.ForeColor = ImportantFunctions.foreColor;
            label12.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            id = ConsumptionId;

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Number,
                Width = 150,
                Name = "No",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ItemName,
                Width = 150,
                Name = "Product_Name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Quantity,
                Width = 100,
                Name = "Quantiy",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Unit,
                Width = 100,
                Name = "UnitName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.UnitPrice,
                Width = 100,
                Name = "UnitPrice",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalPrice,
                Width = 100,
                Name = "TotalPrice",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowData();
        }

        private void FrmEmployeeConsumptionDetail_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employees_consumption_details", " سجل بيان استهلاك الموظفين", "عرض", "عرض سجل بيان استهلاك الموظفين الموردين", null, null, null);
        }
        
        #region Methods

        private void ShowData()
        {
            var business = CreateEmployeesBusiness();
            var data = business.GetEmployeeConsumptionById(id);

            if (data == null)
                return;

            lblCasherName.Text = data.CasherName;
            lblEmployeeName.Text = data.EmployeeName;
            lblConsumptionTime.Text = data.Time;
            lblConsumptionDate.Text = data.Date;
            lblNo.Text = data.No.ToString();
            lblNotes.Text = data.Notes;

            dataGridView1.Rows.Clear();

            foreach (var item in data.Details)
            {
                dataGridView1.Rows.Add(
                    item.ItemId,
                    item.RowNo,
                    item.ItemName,
                    item.Quantity,
                    item.UnitName,
                    item.Price,
                    item.TotalPrice);
            }

            lblRowCount.Text = dataGridView1.Rows.Count.ToString();
        }

        private EmployeesBusiness CreateEmployeesBusiness()
        {
            return new EmployeesBusiness(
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
