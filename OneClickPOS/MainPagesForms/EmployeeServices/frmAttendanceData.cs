using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickPOS.Data;
using System;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.EmployeeServices 
{
    public partial class frmAttendanceData : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmAttendanceData(string id=null,string type=null)
        {
            
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel3.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;


            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();
           


            if (id != null)
            {
                lblId.Text = id.ToString();
            }

            if (lblId.Text != "" && type != null)
            {
                if (type.Contains("تعد"))
                {
                    lblState.Text = "تعديل بيانات حضور";
                }
                else
                {
                    lblState.Text = " تفاصيل عن حضور";
                }
            }
            else
            {
                lblState.Text = "اضافة حضور ";
                numericUpDown1.Value = 1;
                if (uow.db.tbl_attendance.Count() > 0)
                {
                    numericUpDown1.Value = uow.db.tbl_attendance.Max(p => p.No) + 1;
                }
            }
            if (lblState.Text.Contains("تعديل")) { GetDataDetails(); dtpAttend.Enabled = false;  }
            if (lblState.Text.Contains("تفا"))
            {
                GetDataDetails();
                btnSave.Visible = false;
                btnCancel.Visible = false; 
            }
        }
        
        private void GetDataDetails()
        {
            string id = lblId.Text;
            var advence = uow.db.tbl_attendance.FirstOrDefault(p => p.Id == id);
            cmbEmployees.SelectedValue = advence.EmployeeId;
            dtpDate.Text = advence.Date.ToString();
            numericUpDown1.Value = advence.No;
            dtpAttend.Text = advence.AttendTime.ToString();/*new DateTime(advence.Date.Value.Year, advence.Date.Value.Month, advence.Date.Value.Day, advence.AttendTime.Hours, advence.Date.Value.Minute, 0);*/
            if (advence.LeaveTime != null)
            {
                dtpAttend.Text = advence.AttendTime.ToString();/* new DateTime(advence.Date.Value.Year, advence.Date.Value.Month, advence.Date.Value.Day, advence.LeaveTime.Value.Hours, advence.LeaveTime.Value.Minutes, 0);*/
            }
            else
            {
                checkBox1.Checked = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void reset()
        {
            
            numericUpDown1.Value = 1;
            if (uow.db.tbl_attendance.Count() > 0)
            {
                numericUpDown1.Value = uow.db.tbl_attendance.Max(p => p.No) + 1;
            }
            ImportantFunctions.emptyTextBoxes(panel1);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // تجهيز DTO من البيانات الموجودة في الفورم
            var dto = new AttendanceDTO
            {
                No = (int)numericUpDown1.Value,
                EmployeeId = cmbEmployees.SelectedValue?.ToString(),
                Date = dtpDate.Value,
                AttendTime = dtpAttend.Value.TimeOfDay,
                LeaveTime = checkBox1.Checked ? (TimeSpan?)null : dtpLeave.Value.TimeOfDay,

                IsLeaveInNextDay = cbNextDay.Checked
            };

            bool isEdit = lblState.Text.Contains("تعديل");
            string id = isEdit ? lblId.Text : null;

            try
            {
                // استدعاء الفنكشن Async
                EmployeesBusiness bus = new EmployeesBusiness(uow);
                bool success = await bus.AddEditAttendanceAsync(id, dto);

                if (success)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        isEdit ? "تم تعديل البيانات بنجاح" : "تمت الإضافة بنجاح",
                        "الحفظ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    if (!isEdit)
                        reset(); // إعادة ضبط الحقول بعد الإضافة
                    else
                        this.Close(); // اغلاق الفورم بعد التعديل
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        isEdit ? "بيانات الحضور غير موجودة للتعديل" : "تم تسجيل حضور الموظف لهذا اليوم",
                        "تحذير",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    "حدث خطأ أثناء الحفظ: " + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();  
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            dtpLeave.Enabled = !checkBox1.Checked;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
