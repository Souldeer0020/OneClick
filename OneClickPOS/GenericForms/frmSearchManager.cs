using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraBars;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using System.IO;
using System.Drawing.Imaging;

namespace  SmartWF.Forms.GenericForms
{
    public partial class FrmSearchManager : XtraForm
    {
        //public TableName table;


        public FrmSearchManager(/*TableName name*/)
        {
            InitializeComponent();


        }

        private void btnPrintStudentBarcode_ItemClick(object sender, ItemClickEventArgs e)
        {

        }
        /*كمل 
private void LoadData(TableName name)
{
   if (name == TableName.Years)
   {
       this.Text = "ادارة السنوات الدراسية ";
       EduManagement.Model.Entities dbContext = new EduManagement.Model.Entities();
       dbContext.Years.Where(p => p.IsDeleted != true).Load();
       var lst = dbContext.Years.Local.Select(x => new SearchModels.YearSM
       {
           Id = x.Id,
           Year=x.Year1??2023,


       }).ToList();
       var dataSource = new BindingList<SearchModels.YearSM>(lst);
       gridControl.DataSource = dataSource;



       bsiRecordsCount.Caption = "عدد السجلات : " + dataSource.Count;

   }

   if (name == TableName.Students)
   {
       this.Text = "ادارة الطلاب ";
       EduManagement.Model.Entities dbContext = new EduManagement.Model.Entities();
       dbContext.Students.Where(p => p.IsDeleted != true).Load();
       var lst = dbContext.Students.Local.Where(p=> (txtSearch.Text.Trim()=="") || (p.Name.Contains(txtSearch.Text) || p.Barcode==txtSearch.Text ||p.Barcode==txtSearch.Text ||p.Mobile1==txtSearch.Text  )).Select(x => new SearchModels.StudentsSM
       {
           Id = x.Id,
           Barcode = x.Barcode,
           Name = x.Name,
           Address = x.Address,
           Mobile1 = x.Mobile1,

       }).ToList();
       var dataSource = new BindingList<SearchModels.StudentsSM>(lst);
       gridControl.DataSource = dataSource;

       bsiRecordsCount.Caption = "عدد السجلات : " + dataSource.Count;

   }
   if (name == TableName.Semesters)
   {
       this.Text = "ادارة الفصول الدراسية";
       EduManagement.Model.Entities dbContext = new EduManagement.Model.Entities();
       dbContext.Semesters.Where(p => p.IsDeleted != true).Load();
       var lst = dbContext.Semesters.Local.Select(x => new SearchModels.SemestersSM
       {
           Id = x.Id,
           Name = x.Name,
           Year = x.Year.Year1.Value


       }).ToList();
       var dataSource = new BindingList<SearchModels.SemestersSM>(lst);
       gridControl.DataSource = dataSource;

       bsiRecordsCount.Caption = "عدد السجلات : " + dataSource.Count;

   }
   if (name == TableName.Subjects)
   {
       this.Text = "ادارة المواد الدراسية";
       EduManagement.Model.Entities dbContext = new EduManagement.Model.Entities();
       dbContext.Subjects.Where(p => p.IsDeleted != true).Load();
       var lst = dbContext.Subjects.Local.Select(x => new SearchModels.SubjectsSM
       {
           Id = x.Id,
           Name = x.Name,
       }).ToList();
       var dataSource = new BindingList<SearchModels.SubjectsSM>(lst);
       gridControl.DataSource = dataSource;

       bsiRecordsCount.Caption = "عدد السجلات : " + dataSource.Count;

   }
   if (name == TableName.Teachers)
   {
       this.Text = "ادارة المعلمين";
       EduManagement.Model.Entities dbContext = new EduManagement.Model.Entities();
       dbContext.Teachers.Where(p => p.IsDeleted != true).Load();
       var lst = dbContext.Teachers.Local.Select(x => new SearchModels.TeachersSM
       {
           Id = x.Id,
           Name = x.Name,
           Address = x.Address,
           Mobile1 = x.Mobile1,
           Mobile2 = x.Mobile2,
           Phone = x.Phone,

       }).ToList();
       var dataSource = new BindingList<SearchModels.TeachersSM>(lst);
       gridControl.DataSource = dataSource;

       bsiRecordsCount.Caption = "عدد السجلات : " + dataSource.Count;

   }
   if (name == TableName.EGroups)
   {
       this.Text = "ادارة المجموعات الدراسية";
       EduManagement.Model.Entities dbContext = new EduManagement.Model.Entities();
       dbContext.EGroups.Where(p => p.IsDeleted != true).Load();
       var lst = dbContext.EGroups.Local.Select(x => new SearchModels.GroupsSM
       {
           Id = x.Id,
           Name = x.Name,
           IsActive=x.IsActive??false,
           MaxNo=x.MaxNo??0,
           Year=x.Year.Year1.Value,
           MonthValue=x.MonthValue,
           PaymentSideName=x.PaymentSide.Name,
           PeriodValue=x.PeriodValue,
           SemesterName=x.Semester.Name,
           SubjectName=x.Subject.Name,
           TeacherName=x.Teacher.Name,
           StartDate=x.StartDate

       }).ToList();
       var dataSource = new BindingList<SearchModels.GroupsSM>(lst);
       gridControl.DataSource = dataSource;

       bsiRecordsCount.Caption = "عدد السجلات : " + dataSource.Count;

   }
   if (name == TableName.Classrooms)
   {
       this.Text = "ادارة قاعات التدريس";
       EduManagement.Model.Entities dbContext = new EduManagement.Model.Entities();
       dbContext.Classrooms.Where(p => p.IsDeleted != true).Load();
       var lst = dbContext.Classrooms.Local.Select(x => new SearchModels.ClassroomsSM
       {
           Id = x.Id,
           Name = x.Name,
           Address = x.Address,
           MaxNo=x.MaxNo??0

       }).ToList();
       var dataSource = new BindingList<SearchModels.ClassroomsSM>(lst);
       gridControl.DataSource = dataSource;

       bsiRecordsCount.Caption = "عدد السجلات : " + dataSource.Count;

   }
   SetGridFont(this.gridView, new Font("Calibri", 12, FontStyle.Bold));
   this.gridControl.Refresh();
}

void bbiPrintPreview_ItemClick(object sender, ItemClickEventArgs e)
{
   gridControl.ShowRibbonPrintPreview();
}
void SetGridFont(GridView view, Font font)
{
   foreach (AppearanceObject ap in view.Appearance)
   {
       ap.Font = font;
   }

   if (view.FormatConditions.Count > 0)
   {
       for (int i = 0; i < view.FormatConditions.Count; i++)
       {
           view.FormatConditions[i].Appearance.Font = new Font(font.FontFamily, font.Size, view.FormatConditions[i].Appearance.Font.Style);
       }
   }
}

private void bbiEdit_ItemClick(object sender, ItemClickEventArgs e)
{
   if (table == TableName.Years)
   {
       GridView gridView = gridControl.FocusedView as GridView;
       var row =(SearchModels.YearSM) gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           new MainCodes.frmYearsAddEdit(row.Id).ShowDialog();
       }
   }
   else if (table == TableName.Semesters)
   {
       GridView gridView = gridControl.FocusedView as GridView;
       var row = (SearchModels.SemestersSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           new MainCodes.frmSemesterAddEdit(row.Id).ShowDialog();
       }
   }
   else if (table == TableName.Subjects)
   {
       GridView gridView = gridControl.FocusedView as GridView;
       var row = (SearchModels.SubjectsSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           new MainCodes.frmSubjectAddEdit(row.Id).ShowDialog();
       }
   }
   else if (table == TableName.Teachers)
   {
       GridView gridView = gridControl.FocusedView as GridView;
       var row = (SearchModels.TeachersSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           new MainCodes.frmTeacherAddEdit(row.Id).ShowDialog();
       }
   }
   else if (table == TableName.Students)
   {
       GridView gridView = gridControl.FocusedView as GridView;
       var row = (SearchModels.TeachersSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           new MainCodes.frmTeacherAddEdit(row.Id).ShowDialog();
       }
   }
   else if (table == TableName.Classrooms)
   {
       GridView gridView = gridControl.FocusedView as GridView;
       var row = (SearchModels.ClassroomsSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           new MainCodes.frmClassroomsAddEdit(row.Id).ShowDialog();
       }
   }
   else if (table == TableName.EGroups)
   {
       GridView gridView = gridControl.FocusedView as GridView;
       var row = (SearchModels.GroupsSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           new MainCodes.frmEGroupAddEdit(row.Id).ShowDialog();
       }
   }
}

private void bbiNew_ItemClick(object sender, ItemClickEventArgs e)
{

   switch (table)
   {
       case TableName.Years:
           {
               new MainCodes.frmYearsAddEdit().ShowDialog();
               break;
           }
       case TableName.Semesters:
           {
               new MainCodes.frmSemesterAddEdit().ShowDialog();
               break;
           }
       case TableName.Subjects:
           {
               new MainCodes.frmSubjectAddEdit().ShowDialog();
               break;
           }
       case TableName.Teachers:
           {
               new MainCodes.frmTeacherAddEdit().ShowDialog();
               break;
           }
       case TableName.Students:
           {
               new MainCodes.frmStudentAddEdit().ShowDialog();
               break;
           }
       case TableName.Classrooms:
           {
               new MainCodes.frmClassroomsAddEdit().ShowDialog();
               break;
           }
       case TableName.EGroups:
           {
               new MainCodes.frmEGroupAddEdit().ShowDialog();
               break;
           }
   }
}

private void bbiDelete_ItemClick(object sender, ItemClickEventArgs e)
{
   GridView gridView = gridControl.FocusedView as GridView;

   if (table == TableName.Years)
   {
       var row = (SearchModels.YearSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           if (MessageBox.Show("هل تريد حذف العنصر ؟", "تنبيه !", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
           {
               if (d.NonQuery($"Update  Years set IsDeleted=1 where Id={row.Id}"))
               {
                   MessageBox.Show("تم الحذف", "تنبيه !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   LoadData(TableName.Years);
               }
               else
               {
                   MessageBox.Show("لم يتم الحذف ربما تكون بيانات مرتبطة بهذا القيد ويجب حذفها اولا");
               }
           }
       }
   }

   if (table == TableName.Semesters)
   {
       var row = (SearchModels.SemestersSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           if (MessageBox.Show("هل تريد حذف العنصر ؟", "تنبيه !", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
           {
               if (d.NonQuery($"Update  Semesters set IsDeleted=1 where Id={row.Id}"))
               {
                   MessageBox.Show("تم الحذف", "تنبيه !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   LoadData(TableName.Semesters);
               }
               else
               {
                   MessageBox.Show("لم يتم الحذف ربما تكون بيانات مرتبطة بهذا القيد ويجب حذفها اولا");
               }
           }
       }
   }

   if (table == TableName.Subjects)
   {
       var row = (SearchModels.SubjectsSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           if (MessageBox.Show("هل تريد حذف العنصر ؟", "تنبيه !", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
           {
               if (d.NonQuery($"Update  Subjects set IsDeleted=1 where Id={row.Id}"))
               {
                   MessageBox.Show("تم الحذف", "تنبيه !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   LoadData(TableName.Subjects);
               }
               else
               {
                   MessageBox.Show("لم يتم الحذف ربما تكون بيانات مرتبطة بهذا القيد ويجب حذفها اولا");
               }
           }
       }
   }

   if (table == TableName.Teachers)
   {
       var row = (SearchModels.TeachersSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           if (MessageBox.Show("هل تريد حذف العنصر ؟", "تنبيه !", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
           {
               if (d.NonQuery($"Update  Teachers set IsDeleted=1 where Id={row.Id}"))
               {
                   MessageBox.Show("تم الحذف", "تنبيه !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   LoadData(TableName.Teachers);
               }
               else
               {
                   MessageBox.Show("لم يتم الحذف ربما تكون بيانات مرتبطة بهذا القيد ويجب حذفها اولا");
               }
           }
       }
   }

   if (table == TableName.Students)
   {
       var row = (SearchModels.StudentsSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           if (MessageBox.Show("هل تريد حذف العنصر ؟", "تنبيه !", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
           {
               if (d.NonQuery($"Update  Students set IsDeleted=1 where Id={row.Id}"))
               {
                   MessageBox.Show("تم الحذف", "تنبيه !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   LoadData(TableName.Teachers);
               }
               else
               {
                   MessageBox.Show("لم يتم الحذف ربما تكون بيانات مرتبطة بهذا القيد ويجب حذفها اولا");
               }
           }
       }
   }

   if (table == TableName.EGroups)
   {
       var row = (SearchModels.GroupsSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           if (MessageBox.Show("هل تريد حذف العنصر ؟", "تنبيه !", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
           {
               if (d.NonQuery($"Update  EGroups set IsDeleted=1 where Id={row.Id}"))
               {
                   MessageBox.Show("تم الحذف", "تنبيه !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   LoadData(TableName.EGroups);
               }
               else
               {
                   MessageBox.Show("لم يتم الحذف ربما تكون بيانات مرتبطة بهذا القيد ويجب حذفها اولا");
               }
           }
       }
   }
   if (table == TableName.Classrooms)
   {
       var row = (SearchModels.ClassroomsSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           if (MessageBox.Show("هل تريد حذف العنصر ؟", "تنبيه !", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
           {
               if (d.NonQuery($"Update  Classrooms set IsDeleted=1 where Id={row.Id}"))
               {
                   MessageBox.Show("تم الحذف", "تنبيه !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   LoadData(TableName.EGroups);
               }
               else
               {
                   MessageBox.Show("لم يتم الحذف ربما تكون بيانات مرتبطة بهذا القيد ويجب حذفها اولا");
               }
           }
       }
   }
}

private void bbiRefresh_ItemClick(object sender, ItemClickEventArgs e)
{
   LoadData(table);
}

private void btnPrintStudentBarcode_ItemClick(object sender, ItemClickEventArgs e)
{
   var row = (SearchModels.StudentsSM)gridView.GetRow(gridView.FocusedRowHandle);
   if (row != null)
   {
       var barcodeObj = new BarcodeData
       {
           Barcode = row.Barcode,
           Name = row.Name,
           Copies = 1,

       };
       BarcodeWriter writer = new BarcodeWriter()
       {
           Format = BarcodeFormat.CODE_128,
           Options = new ZXing.Common.EncodingOptions
           {
               PureBarcode = true,
           }
       };
       Image img = writer.Write(barcodeObj.Barcode);
       string result = Path.GetTempPath();
       barcodeObj.ImagePath = result + Guid.NewGuid().ToString() + ".jpg";
       img.Save(barcodeObj.ImagePath, ImageFormat.Jpeg);
       ReportMaker.PrepareReport.PrintBarcode(barcodeObj);
   }
}

private void barButtonItem6_ItemClick(object sender, ItemClickEventArgs e)
{
   var row = (SearchModels.GroupsSM)gridView.GetRow(gridView.FocusedRowHandle);
   if (row != null)
   {
       new MainCodes.frmPrepareEGroupTimeTables(row.Id).ShowDialog();
   }
}

private void frmSearchManager_Load(object sender, EventArgs e)
{

}

private void gridView_RowClick(object sender, RowClickEventArgs e)
{
}

private void gridView_DoubleClick(object sender, EventArgs e)
{
   if (table == TableName.Students)
   {
       var row = (SearchModels.StudentsSM)gridView.GetRow(gridView.FocusedRowHandle);
       if (row != null)
       {
           Program.SearchId = row.Id;
           this.Close();
       }
   }
}

private void txtSearch_KeyDown(object sender, KeyEventArgs e)
{
   if (e.KeyCode == Keys.Enter)
   {
       LoadData(this.table);

   }
}*/
    }

}